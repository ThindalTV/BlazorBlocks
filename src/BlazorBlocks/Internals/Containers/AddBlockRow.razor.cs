using BlazorBlocks.Models;
using BlazorBlocks.Internals.Support;
using Microsoft.AspNetCore.Components;

namespace BlazorBlocks.Internals.Containers;

/// <summary>The button between groups or blocks that adds a new one, and the place where a dragged item is dropped.</summary>
/// <remarks>Public only because the editor's Razor components are.</remarks>
public partial class AddBlockRow : IDisposable
{
    private readonly CancellationTokenSource _disposal = new();
    private ElementReference _button;
    private bool _beingDragged;
    private bool _beingHoveredOver = false;

    private BaseModel? _draggedModel;
    private DragObjectType _draggedObjectType;
    private string? _cssClasses;
    private string? _text;

    private bool _isDroppable = false;

    private Action<bool>? _dragGroupChanged;
    private Action<bool>? _dragBlockChanged;

    /// <summary>The position that a new or dropped item gets.</summary>
    [Parameter, EditorRequired] public required int Index { get; set; }
    /// <summary>Whether this row adds groups or blocks.</summary>
    [Parameter, EditorRequired] public required DragObjectType ObjectType { get; set; }
    /// <summary>The column the blocks are added to, or null when adding groups.</summary>
    [Parameter] public EditorColumnModel? Column { get; set; }

    /// <summary>The editor that the row is in.</summary>
    [CascadingParameter] public required BlazorBlocksEditor Editor { get; set; }

    /// <summary>Raised with <see cref="Index"/> when the add button is used.</summary>
    [Parameter] public EventCallback<int> OnClicked { get; set; }
    /// <summary>Raised when something is dropped on the row.</summary>
    [Parameter] public EventCallback<ObjectDroppedResult> OnDropped { get; set; }

    private string Label => Column is not null
        ? $"{_text} to {DocumentOperations.ColumnName(Editor.Model, Column)}, position {Index + 1}"
        : $"{_text} at position {Index + 1}";

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        _dragBlockChanged = (dragging) => DragChanged(dragging, DragObjectType.Block);
        _dragGroupChanged = (dragging) => DragChanged(dragging, DragObjectType.Group);

        Editor.Drag.DraggedGroupChanged += _dragGroupChanged;
        Editor.Drag.DraggedBlockChanged += _dragBlockChanged;

        (_cssClasses, _text) = ObjectType switch
        {
            DragObjectType.Group => ("bb-editor__add-row-button--group", "Add group"),
            DragObjectType.Block => ("bb-editor__add-row-button--block", "Add block"),
            _ => throw new ArgumentOutOfRangeException(nameof(ObjectType), ObjectType, null)
        };

        base.OnInitialized();
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (Editor.TakeFocusRequest(new FocusRequest(Column, EditorControl.Add, Index)))
        {
            await _button.TryFocus(_disposal.Token);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _disposal.Cancel();
        _disposal.Dispose();

        if (_dragGroupChanged is not null)
        {
            Editor.Drag.DraggedGroupChanged -= _dragGroupChanged;
        }
        if (_dragBlockChanged is not null)
        {
            Editor.Drag.DraggedBlockChanged -= _dragBlockChanged;
        }

        GC.SuppressFinalize(this);
    }

    private async Task AddClicked() => await OnClicked.InvokeAsync(Index);

    // Nothing is being dragged here when the drag started in another editor, or outside the page.
    private bool CanDrop() => _draggedModel is not null && ObjectType == _draggedObjectType;

    private void DropEntered()
    {
        if (CanDrop())
        {
            _beingHoveredOver = true;
        }
        else
        {
            _beingHoveredOver = false;
        }
    }

    private void DropExited()
    {
        _beingHoveredOver = false;
    }

    private async Task ObjectDropped()
    {
        if (CanDrop() && _draggedModel is not null)
        {
            _beingHoveredOver = false;
            var result = new ObjectDroppedResult(Index, _draggedModel);

            // The dragged element may be removed by the move, and then it never gets a dragend event.
            Editor.Drag.EndDrag();

            if (OnDropped.HasDelegate)
            {
                await OnDropped.InvokeAsync(result);
            }
        }
    }



    private void DragChanged(bool dragging, DragObjectType objectTypeBeingDragged)
    {
        // This method gets called when something is being dragged. Update the object type so we can verify if it's droppable here
        _draggedObjectType = objectTypeBeingDragged;

        if (ObjectType == objectTypeBeingDragged)
        {
            _beingDragged = dragging;
            _draggedModel = _draggedObjectType switch
            {
                DragObjectType.Group => Editor.Drag.DraggedGroup,
                DragObjectType.Block => Editor.Drag.DraggedBlock,
                _ => throw new ArgumentOutOfRangeException(nameof(objectTypeBeingDragged), objectTypeBeingDragged, null)
            };

            _isDroppable = true;

        }
        else
        {
            _isDroppable = false;
        }

        if (!dragging)
        {
            _isDroppable = false;
        }

        StateHasChanged();
    }
}