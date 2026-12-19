using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using BlazorBlocks.Customization;
using BlazorBlocks.Models;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace BlazorBlocks.Tests.Shared;

/// <summary>
/// What every block has to get right, whatever it does: saving, rendering, safe output, and an editor that is labelled and
/// reports every change. Each block has a class that derives from this one, and tests of its own for what only it does.
/// This file is shared by the test projects of the packages, so it only uses the public API.
/// </summary>
public abstract class BlockContractTests<TModel> : TestContext where TModel : BaseBlockModel, new()
{
    private readonly CancellationTokenSource _cts = new();
    private int _updates;

    protected BlockContractTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    /// <summary>Registers the configuration that has the block.</summary>
    protected virtual void Register(IServiceCollection services) => services.AddBlazorBlocks();

    /// <summary>A block with a value other than the default in every property.</summary>
    protected abstract TModel Filled();

    /// <summary>More blocks to check, for options that change which fields are shown or what is rendered.</summary>
    protected virtual IEnumerable<TModel> Variants() => [];

    /// <summary>True for a block that publishes HTML exactly as written, on purpose.</summary>
    protected virtual bool PublishesHtmlAsWritten => false;

    /// <summary>False for a block whose editor has no ordinary form fields.</summary>
    protected virtual bool HasFormFields => true;

    private static IEnumerable<PropertyInfo> SavedProperties =>
        typeof(TModel).GetProperties().Where(p => p.CanRead && p.SetMethod is { IsPublic: true });

    private BlazorBlocksService CreateService()
    {
        var services = new ServiceCollection();
        Register(services);
        return services.BuildServiceProvider().GetRequiredService<BlazorBlocksService>();
    }

    private static BlazorBlocksModel PageWith(params BaseBlockModel[] blocks) => new()
    {
        Groups =
        [
            new EditorGroupModel
            {
                LayoutId = "bb.one-column",
                Columns = [new EditorColumnModel { Width = 12, Blocks = [.. blocks.Select(b => new EditorBlockModel { Block = b })] }],
            },
        ],
    };

    private IRenderedComponent<BlazorBlocksEditor> RenderEditor(params BaseBlockModel[] blocks)
    {
        if (!Services.Any(d => d.ServiceType == typeof(BlazorBlocksService)))
        {
            Register(Services);
        }

        return RenderComponent<BlazorBlocksEditor>(p => p
            .Add(c => c.Model, PageWith(blocks))
            .Add(c => c.OnModelUpdated, EventCallback.Factory.Create(this, () => _updates++)));
    }

    private static List<IElement> Fields(IRenderedComponent<BlazorBlocksEditor> editor) =>
        [.. editor.FindAll("input, select, textarea")];

    [Fact]
    public void Filled_ChangesEveryProperty()
    {
        // Otherwise a property that is added later wouldn't be covered by the tests below.
        var filled = Filled();
        var untouched = new TModel();

        Assert.All(SavedProperties, p => Assert.False(
            Equals(p.GetValue(filled), p.GetValue(untouched)), $"Give {p.Name} another value than its default in Filled()."));
    }

    [Fact]
    public async Task ANewBlock_CanBeRendered() =>
        Assert.NotNull(await CreateService().GetHtml(new TModel(), _cts.Token));

    [Fact]
    public async Task AFilledBlock_IsShownOnThePage()
    {
        var service = CreateService();
        foreach (var block in Variants().Prepend(Filled()))
        {
            Assert.NotEqual("", (await service.GetHtml(block, _cts.Token)).Trim());
        }
    }

    [Fact]
    public void EveryProperty_SurvivesSavingAndLoading()
    {
        var service = CreateService();
        foreach (var block in Variants().Prepend(Filled()).Prepend(new TModel()))
        {
            var json = service.GetJson(PageWith(block));
            var page = service.Load(json);

            var loaded = Assert.IsType<TModel>(page.Groups[0].Columns[0].Blocks[0].Block);
            Assert.All(SavedProperties, p => Assert.Equal(p.GetValue(block), p.GetValue(loaded)));
            Assert.Equal(json, service.GetJson(page));
        }
    }

    [Theory]
    [InlineData("\"><script>alert(1)</script><img src=x onerror=alert(1)>")]
    [InlineData("' onmouseover='alert(1)")]
    [InlineData("</textarea></title></style><svg onload=alert(1)>")]
    [InlineData("javascript:alert(1)")]
    [InlineData("java\tscript:alert(1)")]
    public async Task HostileText_CannotRunScript(string hostile)
    {
        if (PublishesHtmlAsWritten)
        {
            return;
        }

        var service = CreateService();
        foreach (var property in SavedProperties.Where(p => p.PropertyType == typeof(string)))
        {
            foreach (var block in Variants().Prepend(Filled()))
            {
                property.SetValue(block, hostile);

                var html = await service.GetHtml(block, _cts.Token);

                var elements = new HtmlParser().ParseDocument($"<body>{html}</body>").Body!.QuerySelectorAll("*");
                Assert.DoesNotContain(elements, e => e.LocalName == "script");
                Assert.DoesNotContain(elements.SelectMany(e => e.Attributes), a => a.Name.StartsWith("on", StringComparison.OrdinalIgnoreCase));
                Assert.DoesNotContain(elements, e => new string([.. (e.GetAttribute("href") ?? "").Where(c => !char.IsControl(c))])
                    .Trim().StartsWith("javascript:", StringComparison.OrdinalIgnoreCase));
            }
        }
    }

    [Fact]
    public void EveryField_HasItsOwnLabel_AlsoWithTwoOfTheBlock()
    {
        foreach (var variant in Variants().Prepend(Filled()).Prepend(new TModel()))
        {
            var editor = RenderEditor(variant, Filled());
            var fields = Fields(editor);
            Assert.Equal(HasFormFields, fields.Count > 0);

            var labels = editor.FindAll("label").ToList();
            Assert.All(fields, f => Assert.Single(labels, l => l.GetAttribute("for") == f.Id && l.TextContent.Trim() != ""));
            Assert.Equal(fields.Count, fields.Select(f => f.Id).Distinct().Count());

            // Help texts have to exist, or screen readers don't read anything.
            foreach (var id in fields.SelectMany(f => (f.GetAttribute("aria-describedby") ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries)))
            {
                Assert.Single(editor.FindAll($"[id='{id}']"));
            }
        }
    }

    [Fact]
    public void ChangingAnyField_ChangesTheSavedPage_AndTellsTheApp()
    {
        var service = CreateService();
        Func<TModel>[] blocks = [Filled, .. Variants().Select((_, i) => (Func<TModel>)(() => Variants().ElementAt(i)))];
        foreach (var create in blocks)
        {
            var count = Fields(RenderEditor(create())).Count;
            for (var i = 0; i < count; i++)
            {
                var block = create();
                var field = Fields(RenderEditor(block))[i];
                if (field.GetAttribute("type") == "file")
                {
                    continue; // Needs a file. The blocks that have one test it themselves.
                }

                var before = service.GetJson(PageWith(block));
                _updates = 0;

                Change(field);

                Assert.True(_updates == 1, $"{field.Id} told the app {_updates} times.");
                Assert.True(before != service.GetJson(PageWith(block)), $"{field.Id} didn't change the page.");
            }
        }
    }

    private static void Change(IElement field)
    {
        switch (field.LocalName, field.GetAttribute("type"))
        {
            case ("select", _):
                field.Change(field.QuerySelectorAll("option").First(o => !o.HasAttribute("selected")).GetAttribute("value"));
                break;
            case (_, "checkbox"):
                field.Change(!field.HasAttribute("checked"));
                break;
            case (_, "number"):
                field.Change("77");
                break;
            case var _ when field.HasAttribute("blazor:oninput"):
                field.Input("changed");
                break;
            default:
                field.Change("changed");
                break;
        }
    }

    protected override void Dispose(bool disposing)
    {
        _cts.Dispose();
        base.Dispose(disposing);
    }
}
