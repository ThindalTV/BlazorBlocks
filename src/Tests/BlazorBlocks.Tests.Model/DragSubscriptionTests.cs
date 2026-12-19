using System.Reflection;
using BlazorBlocks.Internals.Editors;
using Bunit;

namespace BlazorBlocks.Tests.Model;

/// <summary>Removed editor parts must not stay subscribed to the drag service, which outlives them (issue #57).</summary>
public class DragSubscriptionTests : TestContext
{
    private const string TwoGroups = """
        {"Groups":[
          {"Columns":[{"Blocks":[{"Block":{"$modelType":"QuoteBlockModel","Quote":"q"}}]},{"Blocks":[]}],"GroupTypeName":"a"},
          {"Columns":[{"Blocks":[]}],"GroupTypeName":"b"}]}
        """;

    public DragSubscriptionTests()
    {
        TestRegistration.EnsureRegistered();
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks(includeDefaultGroups: false, includeDefaultBlocks: false);
    }

    /// <summary>The drag service is internal, so its subscribers are read with reflection.</summary>
    private Delegate[] Subscribers(string eventName)
    {
        var type = typeof(EditorColumn).Assembly.GetType("BlazorBlocks.Internals.Support.DragService", throwOnError: true)!;
        var service = Services.GetService(type)!;
        var handlers = (Delegate?)type.GetProperty(eventName, BindingFlags.Public | BindingFlags.Instance)!.GetValue(service);
        return handlers?.GetInvocationList() ?? [];
    }

    [Theory]
    [InlineData("DraggedBlockChanged")]
    [InlineData("DraggedGroupChanged")]
    public void RemovingGroups_LeavesNoSubscribersBehind(string eventName)
    {
        var model = new BlazorBlocksModel();
        model.Load(TwoGroups);
        var editor = RenderComponent<BlazorBlocksEditor>(p => p.Add(c => c.Model, model));
        Assert.True(Subscribers(eventName).Length > 1);

        model.Groups.Clear();
        editor.Render();

        // Only the "Add group" control of the empty editor is left.
        Assert.Single(Subscribers(eventName));
    }
}
