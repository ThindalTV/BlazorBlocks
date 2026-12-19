using BlazorBlocks.Customization;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace BlazorBlocks.Tests.Model;

/// <summary>A host that saves on <c>OnModelUpdated</c> must see the values the model derives from an edit.</summary>
public sealed class ValuesChangedOrderTests : TestContext
{
    private sealed class DerivingModel : BaseBlockModel
    {
        public bool Derived { get; private set; }

        public override async Task OnValuesChanged(CancellationToken ct)
        {
            await Task.Yield();
            Derived = true;
        }
    }

    private sealed class DerivingEditor : BlockEditor<DerivingModel>
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "button");
            builder.AddAttribute(1, "class", "deriving");
            builder.AddAttribute(2, "onclick", EventCallback.Factory.Create(this, OnValuesChanged));
            builder.CloseElement();
        }
    }

    private sealed class DerivingRenderer : BlockRenderer<DerivingModel>;

    [Fact]
    public async Task TheModelIsUpToDate_WhenTheHostIsNotified()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks().AddBlock<DerivingModel, DerivingEditor, DerivingRenderer>("test.deriving", "Deriving");
        var model = new DerivingModel();
        bool? seenByHost = null;
        var editor = RenderComponent<BlazorBlocksEditor>(p => p
            .Add(c => c.Model, TestPages.With(model))
            .Add(c => c.OnModelUpdated, EventCallback.Factory.Create(this, () => seenByHost = model.Derived)));

        await editor.Find(".deriving").ClickAsync(new());

        Assert.True(seenByHost);
    }
}
