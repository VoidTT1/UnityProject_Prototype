using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlotView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [SerializeField] private InventoryUI ui;
    [SerializeField] private int slotIndex;
    [SerializeField] private CanvasGroup canvasGroup;

    [SerializeField] private Inventory.SlotGroup group;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (ui == null)
            return;

        if (ui.BeginDrag(group, slotIndex) == false)
            return;

        if (canvasGroup != null)
            canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        ui?.Drag(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (canvasGroup != null)
            canvasGroup.blocksRaycasts = true;

        ui?.EndDrag();
    }

    public void OnDrop(PointerEventData eventData)
    {
        var source = eventData.pointerDrag != null ? eventData.pointerDrag.GetComponent<InventorySlotView>() : null;

        if (source == null || source == this || ui == null)
            return;

        ui.Drop(source.group, source.slotIndex, group, slotIndex);
    }
}