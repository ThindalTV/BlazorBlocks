using System.Reflection;
using BlazorBlocks.Internals.Components;
using BlazorBlocks.Internals.Containers;
using BlazorBlocks.Internals.Models;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace BlazorBlocks.Tests.Model;

/// <summary>
/// Moving, deleting and dialogs, with the mouse and with buttons: the resulting order, the focus,
/// what is announced, and that the host is told exactly once (issues #34 and #45).
/// </summary>
public class EditorFlowTests : TestContext
{
    private int _updates;
    private readonly BlazorBlocksModel _model = new();

    public EditorFlowTests()
    {
        TestRegistration.EnsureRegistered();
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddBlazorBlocks(includeDefaultGroups: false, includeDefaultBlocks: false);
    }

    /// <summary>Renders groups given as columns of block names, e.g. [["A", "B"], []] for a group with two columns.</summary>
    private IRenderedComponent<BlazorBlocksEditor> Render(params string[][][] groups)
    {
        static string Block(string quote) => """{"Block":{"$modelType":"QuoteBlockModel","Quote":"#"}}""".Replace("#", quote);
        static string Column(string[] blocks) => """{"Blocks":[#]}""".Replace("#", string.Join(",", blocks.Select(Block)));
        static string Group(string[][] columns, int index) =>
            """{"GroupTypeName":"G@","Columns":[#]}""".Replace("@", $"{index + 1}").Replace("#", string.Join(",", columns.Select(Column)));

        _model.Load("""{"Groups":[#]}""".Replace("#", string.Join(",", groups.Select(Group))));

        return RenderComponent<BlazorBlocksEditor>(p => p
            .Add(c => c.Model, _model)
            .Add(c => c.OnModelUpdated, EventCallback.Factory.Create(this, () => _updates++)));
    }

    /// <summary>The blocks as they are on screen, e.g. "A B | C" for two columns. Groups are separated by "/".</summary>
    private static string Shown(IRenderedComponent<BlazorBlocksEditor> editor) =>
        string.Join(" / ", editor.FindAll(".bb-editor__group").Select(group =>
            string.Join(" | ", group.QuerySelectorAll(".bb-editor__column").Select(column =>
                string.Join(" ", column.QuerySelectorAll("input[type=text]").Select(i => i.GetAttribute("value")))))));

    /// <summary>The blocks as they would be saved, in the same form as <see cref="Shown"/>.</summary>
    private string Saved() =>
        string.Join(" / ", _model.Groups.Select(group =>
            string.Join(" | ", group.Columns.Select(column =>
                string.Join(" ", column.Blocks.Select(b => ((Blocks.QuoteBlock.QuoteBlockModel)b.Block).Quote))))));

    private void AssertDocument(string expected, IRenderedComponent<BlazorBlocksEditor> editor)
    {
        Assert.Equal(expected, Saved());
        Assert.Equal(expected, Shown(editor));
        Assert.All(_model.Groups.SelectMany(g => g.Columns), c => Assert.All(c.Blocks, b => Assert.Same(c, b.ParentModel)));
    }

    private static string Announced(IRenderedComponent<BlazorBlocksEditor> editor) =>
        editor.Find("[role=status]").TextContent.Trim();

    /// <summary>Clicks the only button with this accessible name.</summary>
    private static void Click(IRenderedComponent<BlazorBlocksEditor> editor, string name) =>
        Button(editor, name).Click();

    private static AngleSharp.Dom.IElement Button(IRenderedComponent<BlazorBlocksEditor> editor, string name) =>
        Assert.Single(editor.FindAll("button"), b => b.GetAttribute("aria-label") == name);

    /// <summary>
    /// Checks which button was focused last. Reads the element reference from the component,
    /// since bUnit leaves it out of the markup once an element has been rendered again.
    /// </summary>
    private void AssertFocused(IRenderedComponent<BlazorBlocksEditor> editor, string name)
    {
        IComponent button = editor.FindComponents<ActionButton>()
            .Select(c => (Component: (IComponent)c.Instance, Button: c.Find("button")))
            .Concat(editor.FindComponents<AddBlockRow>().Select(c => (Component: (IComponent)c.Instance, Button: c.Find("button"))))
            .Single(c => c.Button.GetAttribute("aria-label") == name).Component;
        var reference = (ElementReference)button.GetType().GetField("_button", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(button)!;

        var focused = (ElementReference)JSInterop.Invocations["Blazor._internal.domWrapper.focus"][^1].Arguments[0]!;
        Assert.Equal(reference.Id, focused.Id);
    }

    private void Drag(IRenderedComponent<BlazorBlocksEditor> editor, string handle, string target)
    {
        editor.Find(handle).TriggerEvent("ondragstart", new DragEventArgs());
        editor.Find(target).TriggerEvent("ondrop", new DragEventArgs());
    }

    private static string GroupHandle(int group) => $"[role=group][aria-label^='group {group} '] > .bb-draggable__sidebar .bb-draggable__handle";

    private static string BlockHandle(int group, int column, int block) =>
        $"[aria-label^='group {group} '] [aria-label='Column {column}'] [aria-label='Quote (block {block})'] .bb-draggable__handle";

    private static string GroupGap(int position) => $".bb-editor__add-row:has([aria-label='Add group at position {position}'])";

    private static string BlockGap(int group, int column, int position) =>
        $".bb-editor__add-row:has([aria-label='Add block to group {group}, column {column}, position {position}'])";

    // ---- Move buttons ----

    [Fact]
    public void MovingABlockDownAndUp_WithTheButtons()
    {
        var editor = Render([["A", "B", "C"]]);

        Click(editor, "Move Quote (block 1) down");
        AssertDocument("B A C", editor);
        Assert.Equal(1, _updates);
        Assert.Equal("Quote moved to position 2 of 3", Announced(editor));
        AssertFocused(editor, "Move Quote (block 2) down");

        Click(editor, "Move Quote (block 2) down");
        AssertDocument("B C A", editor);
        Assert.Equal(2, _updates);

        // At the end the button can't move it further, but it keeps the focus.
        AssertFocused(editor, "Move Quote (block 3) down");
        Assert.Equal("true", Button(editor, "Move Quote (block 3) down").GetAttribute("aria-disabled"));

        Click(editor, "Move Quote (block 3) up");
        AssertDocument("B A C", editor);
        Assert.Equal(3, _updates);
        AssertFocused(editor, "Move Quote (block 2) up");
    }

    [Fact]
    public void MovingAGroupDownAndUp_WithTheButtons()
    {
        var editor = Render([["A"]], [["B"]], [["C"]]);

        Click(editor, "Move group 1 (G1) down");
        AssertDocument("B / A / C", editor);
        Assert.Equal(1, _updates);
        Assert.Equal("Group (G1) moved to position 2 of 3", Announced(editor));
        AssertFocused(editor, "Move group 2 (G1) down");

        Click(editor, "Move group 3 (G3) up");
        AssertDocument("B / C / A", editor);
        Assert.Equal(2, _updates);
        AssertFocused(editor, "Move group 2 (G3) up");
    }

    [Theory]
    [InlineData("Move Quote (block 1) up")]
    [InlineData("Move Quote (block 2) down")]
    public void ImpossibleMoves_DoNothing(string button)
    {
        var editor = Render([["A", "B"]]);

        Click(editor, button);

        AssertDocument("A B", editor);
        Assert.Equal(0, _updates);
        Assert.Equal("", Announced(editor));
    }

    [Fact]
    public void ASingleGroupWithASingleBlock_HasNoMoveButtons()
    {
        var editor = Render([["A"]]);

        Assert.DoesNotContain(editor.FindAll("button"), b => b.GetAttribute("aria-label")?.StartsWith("Move ") == true);
    }

    [Fact]
    public void RepeatingAMove_IsAnnouncedAgain()
    {
        var editor = Render([["A", "B"]]);

        Click(editor, "Move Quote (block 1) down");
        var first = editor.Find("[role=status]").TextContent;
        Click(editor, "Move Quote (block 1) down");
        var second = editor.Find("[role=status]").TextContent;

        Assert.Equal(first.Trim(), second.Trim());
        Assert.NotEqual(first, second);
    }

    [Theory]
    [InlineData("Column 2 in group 1 (G1)", "| C A / B", "group 1, column 2, position 2 of 2")]
    [InlineData("Column 1 in group 2 (G2)", "| C / B A", "group 2, column 1, position 2 of 2")]
    public void MovingABlockToAnotherColumn_WithTheDialog(string target, string expected, string announced)
    {
        var editor = Render([["A"], ["C"]], [["B"]]);
        _model.Groups[1].Collapsed = true;
        var block = _model.Groups[0].Columns[0].Blocks[0];

        editor.Find(".bb-draggable__move-to-column").Click();
        var targets = editor.FindAll("button.bb-dialog-tile").Where(b => b.TextContent.Contains(" in group ")).ToList();
        Assert.Equal(2, targets.Count); // not the column it is already in
        targets.Single(t => t.TextContent.Trim() == target).Click();

        AssertDocument(" " + expected, editor);
        Assert.Equal(1, _updates);
        Assert.Equal($"Quote moved to {announced}", Announced(editor));

        // The focus follows the block, so its group must not stay collapsed, and the dialog has to be closed first.
        Assert.False(_model.Groups.Single(g => g.Columns.Contains((EditorColumnModel)block.ParentModel!)).Collapsed);
        Assert.Equal("Blazor._internal.domWrapper.focus", JSInterop.Invocations.Last().Identifier);
        Assert.Contains(JSInterop.Invocations, i => i.Identifier == "close");
    }

    // ---- Dragging ----

    [Theory]
    [InlineData(1, 4, "B / C / A")]
    [InlineData(1, 3, "B / A / C")]
    [InlineData(3, 1, "C / A / B")]
    [InlineData(3, 2, "A / C / B")]
    public void DraggingAGroup_PutsItWhereItIsDropped(int group, int gap, string expected)
    {
        var editor = Render([["A"]], [["B"]], [["C"]]);

        Drag(editor, GroupHandle(group), GroupGap(gap));

        AssertDocument(expected, editor);
        Assert.Equal(1, _updates);
    }

    [Theory]
    [InlineData(1, 1, 4, "B C A | D")]
    [InlineData(1, 1, 3, "B A C | D")]
    [InlineData(3, 1, 1, "C A B | D")]
    [InlineData(1, 2, 1, "B C | A D")]
    [InlineData(2, 2, 2, "A C | D B")]
    public void DraggingABlock_PutsItWhereItIsDropped(int block, int column, int gap, string expected)
    {
        var editor = Render([["A", "B", "C"], ["D"]]);

        Drag(editor, BlockHandle(1, 1, block), BlockGap(1, column, gap));

        AssertDocument(expected, editor);
        Assert.Equal(1, _updates);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    public void DroppingABlockNextToItself_ChangesNothing(int gap)
    {
        var editor = Render([["A", "B", "C"]]);

        Drag(editor, BlockHandle(1, 1, 2), BlockGap(1, 1, gap));

        AssertDocument("A B C", editor);
        Assert.Equal(0, _updates);
    }

    [Fact]
    public void Dropping_EndsTheDrag()
    {
        var editor = Render([["A"], []]);

        // The dragged element is removed from its column, so the browser never raises dragend on it.
        Drag(editor, BlockHandle(1, 1, 1), BlockGap(1, 2, 1));

        Assert.Empty(editor.FindAll(".bb-editor__add-row--dragging"));
    }

    // ---- Deleting ----

    [Fact]
    public void CancellingADelete_KeepsTheBlock()
    {
        var editor = Render([["A", "B"]]);

        Click(editor, "Delete Quote (block 1)");
        JSInterop.VerifyInvoke("showModal");
        editor.FindAll("dialog button").First(b => b.TextContent == "Cancel").Click();

        JSInterop.VerifyInvoke("close");
        AssertDocument("A B", editor);
        Assert.Equal(0, _updates);
    }

    [Fact]
    public void ConfirmingADelete_RemovesOnlyThatBlock_AndMovesTheFocusToItsPlace()
    {
        var editor = Render([["A", "B", "C"]]);

        Click(editor, "Delete Quote (block 2)");
        editor.FindAll(".bb-draggable--block + dialog").Skip(1).First().QuerySelector(".bb-button--primary")!.Click();

        AssertDocument("A C", editor);
        Assert.Equal(1, _updates);
        Assert.Equal("Quote deleted", Announced(editor));
        AssertFocused(editor, "Add block to group 1, column 1, position 2");
    }

    [Fact]
    public void ConfirmingAGroupDelete_RemovesOnlyThatGroup_AndMovesTheFocusToItsPlace()
    {
        var editor = Render([["A"]], [["B"]]);

        Click(editor, "Delete group 2 (G2)");
        editor.FindAll(".bb-draggable--group + dialog").Skip(1).First().QuerySelector(".bb-button--primary")!.Click();

        AssertDocument("A", editor);
        Assert.Equal(1, _updates);
        AssertFocused(editor, "Add group at position 2");
    }

    // ---- Dialogs ----

    [Fact]
    public void ADialogClosedWithEscape_CanBeOpenedAgain()
    {
        var editor = Render();

        Click(editor, "Add group at position 1");
        JSInterop.VerifyInvoke("showModal", 1);

        // The browser closes the dialog itself on Escape and then raises close.
        editor.Find("dialog").TriggerEvent("onclose", EventArgs.Empty);
        Click(editor, "Add group at position 1");
        JSInterop.VerifyInvoke("showModal", 2);

        editor.FindAll("button.bb-dialog-tile").First(b => b.TextContent.Contains("1 column")).Click();
        Assert.Single(_model.Groups);
    }

    // ---- Names and state ----

    [Fact]
    public void CollapseButtons_SayWhatTheyControlAndItsState()
    {
        var editor = Render([["A"]]);
        var button = Button(editor, "Toggle Quote (block 1)");

        Assert.Equal("true", button.GetAttribute("aria-expanded"));
        Assert.NotNull(editor.Find("#" + button.GetAttribute("aria-controls")).QuerySelector("input"));

        button.Click();
        Assert.Equal("false", Button(editor, "Toggle Quote (block 1)").GetAttribute("aria-expanded"));
    }

    [Fact]
    public void EveryEditorButton_HasANameThatIsUniqueInItsColumn()
    {
        var editor = Render([["A", "B"], ["C"]], [["D"]]);

        var buttons = editor.FindAll(".bb-editor button").Where(b => b.Closest("dialog") is null).ToList();
        Assert.All(buttons, b => Assert.Equal("button", b.GetAttribute("type")));

        var names = buttons.Select(b => (b.GetAttribute("aria-label"), b.Closest(".bb-editor__column"))).ToList();
        Assert.All(names, n => Assert.False(string.IsNullOrWhiteSpace(n.Item1)));
        Assert.Equal(names.Count, names.Distinct().Count());
    }
}
