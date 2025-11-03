using UnityEngine;
using UnityEngine.EventSystems;

public class TileDropTarget : MonoBehaviour, IDropHandler
{
    [Header("Grid")]
    public int lane = 0;
    public int col = 0;

    [Header("Refs")]
    public BoardManager board;

    public void OnDrop(PointerEventData e)
    {
        var drag = e.pointerDrag ? e.pointerDrag.GetComponent<SummonDragHandler>() : null;
        if (!drag) return;
        drag.TryDropOn(lane, col);
    }
}
