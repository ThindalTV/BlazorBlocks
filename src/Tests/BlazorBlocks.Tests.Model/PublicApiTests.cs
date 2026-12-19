using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace BlazorBlocks.Tests.Model;

/// <summary>
/// Compares the public API of the BlazorBlocks assembly with <c>PublicApi.txt</c>, so it only changes on purpose (issue #41).
/// Types hidden with <see cref="EditorBrowsableAttribute"/> are not part of it. They are public only because Razor
/// components always are.
/// </summary>
public class PublicApiTests
{
    private const string UpdateVariable = "UPDATE_PUBLIC_API";

    private static readonly Assembly Library = typeof(BlazorBlocksEditor).Assembly;

    // Found from the output folder, since CI builds replace the source paths in the compiled code.
    private static string SnapshotPath()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (folder.EnumerateFiles("BlazorBlocks.Tests.Model.csproj").Any())
            {
                return Path.Combine(folder.FullName, "PublicApi.txt");
            }
        }

        throw new DirectoryNotFoundException("Could not find the BlazorBlocks.Tests.Model project folder.");
    }

    [Fact]
    public void PublicApi_MatchesTheSnapshot()
    {
        var actual = Describe(Library);
        if (Environment.GetEnvironmentVariable(UpdateVariable) == "1")
        {
            File.WriteAllText(SnapshotPath(), actual);
        }

        var expected = File.ReadAllText(SnapshotPath()).ReplaceLineEndings("\n");
        var before = expected.Split('\n');
        var after = actual.Split('\n');
        Assert.True(expected == actual,
            $"""
            The public API of BlazorBlocks has changed. If that is intended, run the tests once with the environment
            variable {UpdateVariable}=1 and commit PublicApi.txt.
            Removed:
            {string.Join('\n', before.Except(after))}
            Added:
            {string.Join('\n', after.Except(before))}
            """);
    }

    [Fact]
    public void PublicInternals_AreHidden() =>
        Assert.All(
            Library.GetExportedTypes().Where(t => t.Namespace!.StartsWith("BlazorBlocks.Internals", StringComparison.Ordinal)),
            t => Assert.True(IsHidden(t), $"{t.FullName} must be internal, or hidden with [EditorBrowsable] if a component needs it."));

    private static bool IsHidden(Type type) =>
        type.GetCustomAttribute<EditorBrowsableAttribute>()?.State == EditorBrowsableState.Never;

    private static string Describe(Assembly assembly)
    {
        var text = new StringBuilder();
        foreach (var type in assembly.GetExportedTypes()
                     .Where(t => !IsHidden(t) && t.Name != "_Imports" && t.GetCustomAttribute<CompilerGeneratedAttribute>() is null)
                     .OrderBy(t => t.FullName, StringComparer.Ordinal))
        {
            text.Append(Declaration(type)).Append('\n');
            foreach (var member in Members(type).Order(StringComparer.Ordinal))
            {
                text.Append("    ").Append(member).Append('\n');
            }

            text.Append('\n');
        }

        return text.ToString();
    }

    private static string Declaration(Type type)
    {
        var modifiers = type switch
        {
            { IsInterface: true } or { IsEnum: true } or { IsValueType: true } => "",
            { IsAbstract: true, IsSealed: true } => "static ",
            { IsAbstract: true } => "abstract ",
            { IsSealed: true } => "sealed ",
            _ => "",
        };
        var kind = type switch { { IsInterface: true } => "interface", { IsEnum: true } => "enum", { IsValueType: true } => "struct", _ => "class" };
        var bases = type.IsEnum ? [] : new[] { type.BaseType }.Concat(type.GetInterfaces().Except(type.BaseType?.GetInterfaces() ?? []))
            .Where(t => t is not null && t != typeof(object) && t != typeof(ValueType))
            .Select(t => Name(t!))
            .ToList();
        return $"{modifiers}{kind} {type.Namespace}.{Name(type)}{(bases.Count > 0 ? " : " + string.Join(", ", bases) : "")}{Constraints(type.GetGenericArguments())}";
    }

    private static IEnumerable<string> Members(Type type)
    {
        if (type.IsEnum)
        {
            return Enum.GetNames(type).Select(n => $"{n} = {Convert.ToInt64(Enum.Parse(type, n))}");
        }

        const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        var constructors = type.GetConstructors(Declared).Where(IsVisible)
            .Select(c => $"{Access(c)}{Name(type)}({Parameters(c)})");
        var fields = type.GetFields(Declared).Where(f => f.IsPublic || f.IsFamily || f.IsFamilyOrAssembly)
            .Select(f => f.IsLiteral
                ? $"const {Name(f.FieldType)} {f.Name} = {f.GetRawConstantValue()}"
                : $"{(f.IsPublic ? "" : "protected ")}{Name(f.FieldType)} {f.Name}");
        var properties = type.GetProperties(Declared).Where(p => p.GetAccessors(true).Any(IsVisible)).Select(Property);
        // Overrides of framework methods, such as BuildRenderTree, say nothing about our own API.
        var methods = type.GetMethods(Declared)
            .Where(m => IsVisible(m) && !m.IsSpecialName && m.GetCustomAttribute<CompilerGeneratedAttribute>() is null
                        && m.GetBaseDefinition().DeclaringType!.Assembly == type.Assembly)
            .Select(m => $"{Access(m)}{Modifiers(m)}{Name(m.ReturnType)} {m.Name}" +
                         $"{Generics(m.GetGenericArguments())}({Parameters(m)}){Constraints(m.GetGenericArguments())}");
        return constructors.Concat(fields).Concat(properties).Concat(methods);
    }

    private static string Property(PropertyInfo property)
    {
        var accessors = new[] { (property.GetMethod, "get"), (property.SetMethod, IsInit(property) ? "init" : "set") }
            .Where(a => a.Item1 is not null && IsVisible(a.Item1))
            .ToList();
        var access = accessors.Any(a => a.Item1!.IsPublic) ? "" : "protected ";
        var body = string.Concat(accessors.Select(a => $"{(access == "" && !a.Item1!.IsPublic ? "protected " : "")}{a.Item2}; "));
        var required = property.GetCustomAttribute<RequiredMemberAttribute>() is null ? "" : "required ";
        var attributes = string.Concat(property.GetCustomAttributes()
            .Select(a => a.GetType().Name)
            .Where(n => n is "ParameterAttribute" or "CascadingParameterAttribute")
            .Select(n => $"[{n.Replace("Attribute", "")}] "));
        return $"{attributes}{access}{Modifiers(accessors[0].Item1!)}{required}{Name(property.PropertyType)} {property.Name} {{ {body}}}";
    }

    private static bool IsInit(PropertyInfo property) =>
        property.SetMethod?.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit)) == true;

    private static bool IsVisible(MethodBase method) => method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly;

    private static string Access(MethodBase method) => method.IsPublic ? "" : "protected ";

    private static string Modifiers(MethodInfo method) => method switch
    {
        { IsStatic: true } => "static ",
        { IsAbstract: true } => "abstract ",
        { IsVirtual: true, IsFinal: false } => method.GetBaseDefinition() == method ? "virtual " : "override ",
        _ => "",
    };

    private static string Parameters(MethodBase method) => string.Join(", ", method.GetParameters().Select(p =>
        $"{(p.IsDefined(typeof(ParamCollectionAttribute)) || p.IsDefined(typeof(ParamArrayAttribute)) ? "params " : "")}" +
        $"{Name(p.ParameterType)} {p.Name}{(p.HasDefaultValue ? $" = {p.DefaultValue ?? "null"}" : "")}"));

    private static string Generics(Type[] arguments) =>
        arguments.Length == 0 ? "" : $"<{string.Join(", ", arguments.Select(Name))}>";

    private static string Constraints(Type[] arguments) => string.Concat(arguments
        .Where(a => a.IsGenericParameter)
        .Select(a => (a.Name, Types: a.GetGenericParameterConstraints().Select(Name)
            .Concat(a.GenericParameterAttributes.HasFlag(GenericParameterAttributes.DefaultConstructorConstraint) ? ["new()"] : [])
            .ToList()))
        .Where(a => a.Types.Count > 0)
        .Select(a => $" where {a.Name} : {string.Join(", ", a.Types)}"));

    private static string Name(Type type)
    {
        if (Nullable.GetUnderlyingType(type) is { } underlying)
        {
            return Name(underlying) + "?";
        }

        var name = type.Name.Split('`')[0];
        return (type.IsNested && !type.IsGenericParameter ? $"{Name(type.DeclaringType!)}.{name}" : name) + Generics(type.GetGenericArguments());
    }
}
