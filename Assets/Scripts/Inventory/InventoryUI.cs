using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [System.Serializable]
    public class SlotUI
    {
        public Button button;
        public Image icon;
        public TextMeshProUGUI amountText;
    }

    [SerializeField] private Inventory inventory;
    [SerializeField] private Inventory.SlotGroup slotGroup = Inventory.SlotGroup.Main;
    [SerializeField] private List<SlotUI> slots = new();

    [SerializeField] private SlotUI moneySlotUI;
    [SerializeField] private SlotUI expSlotUI;

    [Header("Drag icon (separate UI object)")]
    [SerializeField] private RectTransform dragIcon;
    [SerializeField] private Image dragIconImage;

    private bool isDragging;
    private Inventory.SlotGroup draggedGroup;
    private int draggedIndex = -1;

    private void Awake()
    {
        if (dragIcon != null)
            dragIcon.gameObject.SetActive(false);

        if (dragIconImage != null)
        {
            dragIconImage.enabled = false;
            dragIconImage.raycastTarget = false;
        }

        foreach (var s in slots)
        {
            if (s.icon != null)
                s.icon.raycastTarget = false;

            if (s.amountText != null)
                s.amountText.raycastTarget = false;
        }
    }

    private void OnEnable()
    {
        if (inventory != null)
            inventory.OnChanged += Refresh;
    }

    private void OnDisable()
    {
        if (inventory != null)
            inventory.OnChanged -= Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    public bool BeginDrag(Inventory.SlotGroup group, int index)
    {
        if (inventory == null)
            return false;

        InventorySlot slot = inventory.GetSlot(group, index);
        if (slot == null || slot.isEmpty)
            return false;

        isDragging = true;
        draggedGroup = group;
        draggedIndex = index;

        if (dragIconImage != null)
        {
            dragIconImage.sprite = slot.item.icon;
            dragIconImage.enabled = true;
        }

        if (dragIcon != null)
        {
            dragIcon.gameObject.SetActive(true);
            dragIcon.SetAsLastSibling();
        }

        return true;
    }

    public void Drag(Vector2 screenPos)
    {
        if (!isDragging || dragIcon == null)
            return;

        dragIcon.position = screenPos;
    }

    public void EndDrag()
    {
        isDragging = false;
        draggedIndex = -1;

        if (dragIcon != null)
            dragIcon.gameObject.SetActive(false);

        if (dragIconImage != null)
            dragIconImage.enabled = false;
    }

    public void Drop(Inventory.SlotGroup fromGroup, int fromIndex, Inventory.SlotGroup toGroup, int toIndex)
    {
        if (!isDragging || inventory == null)
        {
            EndDrag();
            return;
        }

        if (inventory.MoveSlot(fromGroup, fromIndex, toGroup, toIndex))
            Refresh();

        EndDrag();
    }

    private void RefreshSpecialSlot(SlotUI ui, InventorySlot slot)
    {
        if (ui == null)
            return;

        if (slot == null || slot.isEmpty)
        {
            if (ui.icon != null)
            {
                ui.icon.sprite = null;
                ui.icon.enabled = false;
            }

            if (ui.amountText != null)
                ui.amountText.text = "";

            return;
        }

        if (ui.icon != null)
        {
            ui.icon.sprite = slot.item.icon;
            ui.icon.enabled = true;
        }

        if (ui.amountText != null)
            ui.amountText.text = slot.count > 1 ? slot.count.ToString() : "";
    }

    public void Refresh()
    {
        if (inventory == null)
            return;

        IReadOnlyList<InventorySlot> invSlots =
            slotGroup == Inventory.SlotGroup.Hotbar ? inventory.HotbarSlots : inventory.MainSlots;

        for (int i = 0; i < slots.Count; i++)
        {
            if (i < invSlots.Count && !invSlots[i].isEmpty)
            {
                if (slots[i].icon != null)
                {
                    slots[i].icon.sprite = invSlots[i].item.icon;
                    slots[i].icon.enabled = true;
                }

                if (slots[i].amountText != null)
                    slots[i].amountText.text = invSlots[i].count > 1 ? invSlots[i].count.ToString() : "";
            }
            else
            {
                if (slots[i].icon != null)
                {
                    slots[i].icon.sprite = null;
                    slots[i].icon.enabled = false;
                }

                if (slots[i].amountText != null)
                    slots[i].amountText.text = "";
            }
        }

        RefreshSpecialSlot(moneySlotUI, inventory.MoneySlot);
        RefreshSpecialSlot(expSlotUI, inventory.ExpSlot);
    }
}