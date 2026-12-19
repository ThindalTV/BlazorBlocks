using BlazorBlocks.Models;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace BlazorBlocks.Blocks.Wysiwyg.Tests;

/// <summary>The browser sends the rich text in parts, because SignalR limits the size of a message (issue #72).</summary>
public sealed class ReceivingContentTests : TestContext
{
    private const int PartLength = 8000;

    private readonly WysiwygBlockModel _model = new() { Content = "<p>old</p>" };
    private int _updates;

    public ReceivingContentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks().AddWysiwygBlock();
    }

    private IRenderedComponent<WysiwygBlockEditor> Render(Func<Task>? onUpdated = null)
    {
        var page = new BlazorBlocksModel
        {
            Groups = [new EditorGroupModel { LayoutId = "a", Columns = [new EditorColumnModel { Width = 12, Blocks = [new EditorBlockModel { Block = _model }] }] }],
        };
        return RenderComponent<BlazorBlocksEditor>(p => p
            .Add(c => c.Model, page)
            .Add(c => c.OnModelUpdated, EventCallback.Factory.Create(this, () =>
            {
                _updates++;
                return onUpdated?.Invoke() ?? Task.CompletedTask;
            }))).FindComponent<WysiwygBlockEditor>();
    }

    private static Task<bool> Send(IRenderedComponent<WysiwygBlockEditor> editor, string part, int index, int count) =>
        editor.InvokeAsync(() => editor.Instance.OnContentChanged(part, index, count));

    [Fact]
    public async Task Parts_ChangeThePageOnce_WhenTheLastOneIsThere()
    {
        var editor = Render();

        await Send(editor, "<p>a", 0, 3);
        await Send(editor, "b", 1, 3);
        Assert.Equal("<p>old</p>", _model.Content);
        Assert.Equal(0, _updates);

        Assert.True(await Send(editor, "c</p>", 2, 3));
        Assert.Equal("<p>abc</p>", _model.Content);
        Assert.Equal(1, _updates);
    }

    [Fact]
    public async Task SentAgain_DoesNotCountAsAChange()
    {
        var editor = Render();

        Assert.True(await Send(editor, "x", 0, 1));
        Assert.True(await Send(editor, "x", 0, 1));

        Assert.Equal(1, _updates);
    }

    [Fact]
    public async Task EmptyContent_IsAccepted()
    {
        Assert.True(await Send(Render(), "", 0, 1));
        Assert.Equal("", _model.Content);
    }

    [Fact]
    public async Task LostParts_AreReported_AndReplacedWhenEverythingIsSentAgain()
    {
        var editor = Render();

        // The connection was lost after the first part, so the rest never arrives.
        await Send(editor, "lost", 0, 3);
        await Send(editor, "a", 0, 2);
        Assert.True(await Send(editor, "b", 1, 2));
        Assert.Equal("ab", _model.Content);

        // A part in the middle is missing.
        await Send(editor, "c", 0, 3);
        Assert.False(await Send(editor, "e", 2, 3));
        Assert.Equal("ab", _model.Content);
    }

    [Fact]
    public async Task Content_IsInTheModel_BeforeTheAppHasHandledTheChange()
    {
        // A click on "Save" can arrive right behind the last part, and must not wait for, or miss, anything.
        var slowApp = new TaskCompletionSource();
        var editor = Render(() => slowApp.Task);

        var sending = Send(editor, "new", 0, 1);

        Assert.False(sending.IsCompleted);
        Assert.Equal("new", _model.Content);
        slowApp.SetResult();
        Assert.True(await sending);
    }

    [Fact]
    public async Task TooLongContent_IsRefusedWithAMessage_UntilItIsShorter()
    {
        var editor = Render();
        var part = new string('x', PartLength);
        var count = 10_000_000 / PartLength + 1;

        var last = false;
        for (var i = 0; i < count; i++)
        {
            last = await Send(editor, part, i, count);
        }

        Assert.True(last); // Sending it again wouldn't help.
        Assert.Equal("<p>old</p>", _model.Content);
        Assert.Contains("This text is too long", editor.Markup);

        await Send(editor, "short", 0, 1);
        Assert.Equal("short", _model.Content);
        Assert.DoesNotContain("This text is too long", editor.Markup);
    }
}
