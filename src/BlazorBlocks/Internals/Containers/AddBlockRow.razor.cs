using BlazorBlocks.Internals.Models;
using BlazorBlocks.Internals.Support;
using Microsoft.AspNetCore.Components;

namespace BlazorBlocks.Internals.Containers;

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

    [Parameter, EditorRequired] public required int Index { get; set; }
    [Parameter, EditorRequired] public required DragObjectType ObjectType { get; set; }
    /// <summary>The column the blocks are added to, or null when adding groups.</summary>
    [Parameter] public EditorColumnModel? Column { get; set; }

    [CascadingParameter] public BlazorBlocksEditor? Editor { get; set; }

    [Parameter] public EventCallback<int> OnClicked { get; set; }
    [Parameter] public EventCallback<ObjectDroppedResult> OnDropped { get; set; }

    private string Label => Column is not null && Editor is not null
        ? $"{_text} to {DocumentOperations.ColumnName(Editor.Model, Column)}, position {Index + 1}"
        : $"{_text} at position {Index + 1}";

    protected override void OnInitialized()
    {
        _dragBlockChanged = (dragging) => DragChanged(dragging, DragObjectType.Block);
        _dragGroupChanged = (dragging) => DragChanged(dragging, DragObjectType.Group);

        DragService.DraggedGroupChanged += _dragGroupChanged;
        DragService.DraggedBlockChanged += _dragBlockChanged;

        (_cssClasses, _text) = ObjectType switch
        {
            DragObjectType.Group => ("bb-editor__add-row-button--group", "Add group"),
            DragObjectType.Block => ("bb-editor__add-row-button--block", "Add block"),
            _ => throw new ArgumentOutOfRangeException(nameof(ObjectType), ObjectType, null)
        };

        base.OnInitialized();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (Editor?.TakeFocusRequest(new FocusRequest(Column, EditorControl.Add, Index)) == true)
        {
            await _button.TryFocus(_disposal.Token);
        }
    }

    public void Dispose()
    {
        _disposal.Cancel();
        _disposal.Dispose();

        if (_dragGroupChanged is not null)
        {
            DragService.DraggedGroupChanged -= _dragGroupChanged;
        }
        if (_dragBlockChanged is not null)
        {
            DragService.DraggedBlockChanged -= _dragBlockChanged;
        }

        GC.SuppressFinalize(this);
    }

    private async Task AddClicked() => await OnClicked.InvokeAsync(Index);

    private bool CanDrop() => ObjectType == _draggedObjectType;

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
            var result = 
                new ObjectDroppedResult(
                    Index
                    , _draggedModel.ParentModel
                    , _draggedModel);

            // The dragged element may be removed by the move, and then it never gets a dragend event.
            DragService.EndDrag();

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
                DragObjectType.Group => DragService.DraggedGroup,
                DragObjectType.Block => DragService.DraggedBlock,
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