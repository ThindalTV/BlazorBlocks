using BlazorBlocks.Blocks.QuoteBlock;
using Bunit;

namespace BlazorBlocks.Tests.Model;

/// <summary>Removed editor parts must not stay subscribed to the editor's drag state, which outlives them (issue #57).</summary>
public class DragSubscriptionTests : TestContext
{
    public DragSubscriptionTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks();
    }

    private static int Subscribers(Action<bool>? handlers) => handlers?.GetInvocationList().Length ?? 0;

    [Fact]
    public void RemovingGroups_LeavesNoSubscribersBehind()
    {
        var model = new BlazorBlocksModel
        {
            Groups = [.. TestPages.With(new QuoteBlockModel()).Groups, .. TestPages.With().Groups],
        };
        var editor = RenderComponent<BlazorBlocksEditor>(p => p.Add(c => c.Model, model));
        var drag = editor.Instance.Drag;
        Assert.True(Subscribers(drag.DraggedBlockChanged) > 1);
        Assert.True(Subscribers(drag.DraggedGroupChanged) > 1);

        model.Groups.Clear();
        editor.Render();

        // Only the "Add group" control of the empty editor is left.
        Assert.Equal(1, Subscribers(drag.DraggedBlockChanged));
        Assert.Equal(1, Subscribers(drag.DraggedGroupChanged));
    }
}
