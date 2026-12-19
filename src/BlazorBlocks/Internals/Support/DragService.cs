using BlazorBlocks.Internals.Models;

namespace BlazorBlocks.Internals.Support;
internal class DragService
{
    private EditorBlockModel? _draggedBlock;
    public Action<bool>? DraggedBlockChanged { get; set; }
    public EditorBlockModel? DraggedBlock
    {
        get => _draggedBlock;
        set { _draggedBlock = value; DraggedBlockChanged?.Invoke(value != null); }
    }

    private EditorGroupModel? _draggedGroup;
    public Action<bool>? DraggedGroupChanged { get; set; }

    public EditorGroupModel? DraggedGroup
    {
        get => _draggedGroup;
        set { _draggedGroup = value; DraggedGroupChanged?.Invoke(value != null); }
    }

    /// <summary>Forgets what was being dragged. Does nothing when no drag is in progress.</summary>
    public void EndDrag()
    {
        if (DraggedGroup is not null)
        {
            DraggedGroup = null;
        }

        if (DraggedBlock is not null)
        {
            DraggedBlock = null;
        }
    }
}
