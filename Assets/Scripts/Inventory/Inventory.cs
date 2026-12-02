using System.Collections.Generic;
using UnityEngine;
using System;



[System.Serializable]
public class InventorySlot
{
    public DataBase item;
    public int count = 0;

    public bool isEmpty => item == null || count <= 0;
}


public class Inventory : MonoBehaviour
{
    public enum SlotGroup { Main, Hotbar }
    [SerializeField, Min(1)] private int mainSlotCount = 20;
    [SerializeField, Min(1)] private int hotbarSlotCount = 4;

    [SerializeField] private List<InventorySlot> mainSlots = new();
    [SerializeField] private List<InventorySlot> hotbarSlots = new();

    public IReadOnlyList<InventorySlot> MainSlots => mainSlots;
    public IReadOnlyList<InventorySlot> HotbarSlots => hotbarSlots;


    //-------------------------------------

    [SerializeField] private DataBase moneyData;
    [SerializeField] private DataBase expData;

    [SerializeField] private InventorySlot moneySlot = new();
    [SerializeField] private InventorySlot expSlot = new();

    public event Action OnChanged;

    public InventorySlot MoneySlot => moneySlot;
    public InventorySlot ExpSlot => expSlot;

    private void Awake()
    {
        InitSlots(mainSlots, mainSlotCount);
        InitSlots(hotbarSlots, hotbarSlotCount);
    }

    public InventorySlot GetSlot(SlotGroup group, int index)
    {
        var list = GetList(group);

        if (index < 0 || index >= list.Count)
            return null;

        return list[index];
    }

    private List<InventorySlot> GetList(SlotGroup group)
    {
        return group == SlotGroup.Hotbar ? hotbarSlots : mainSlots;
    }

    public bool TryAddItem(DataBase item, int amount = 1)
    {
        if (item == null || amount <= 0)
            return false;
        if (item.itemType == RegularItems.Money || item == moneyData)
        {
            moneySlot.item = moneyData != null ? moneyData : item;
            moneySlot.count += amount;
            OnChanged?.Invoke();
            return true;
        }

        if (item == null || amount <= 0)
            return false;



        int remaining = amount;

        remaining = AddToSlots(hotbarSlots, item, remaining);
        if (remaining > 0)
            remaining = AddToSlots(mainSlots, item, remaining);

        if (remaining <= 0)
            OnChanged?.Invoke();

        return remaining <= 0;

    }
    public void AddMoney(int amount)
    {
        if (amount <= 0)
            return;

        moneySlot.item = moneyData;
        moneySlot.count += amount;

        OnChanged?.Invoke();
    }
    private int AddToSlots(List<InventorySlot> list, DataBase item, int amount)
    {
        int maxStack = Mathf.Max(1, item.maxStack);
        int remaining = amount;

        for (int i = 0; i < list.Count && remaining > 0; i++)
        {
            if (list[i].item == item && list[i].count < maxStack)
            {
                int add = Mathf.Min(maxStack - list[i].count, remaining);
                list[i].count += add;
                remaining -= add;
            }
        }

        for (int i = 0; i < list.Count && remaining > 0; i++)
        {
            if (list[i].isEmpty)
            {
                int add = Mathf.Min(maxStack, remaining);
                list[i].item = item;
                list[i].count = add;
                remaining -= add;
            }
        }

        return remaining;
    }

    public bool MoveSlot(SlotGroup fromGroup, int fromIndex, SlotGroup toGroup, int toIndex)
    {
        var fromList = GetList(fromGroup);
        var toList = GetList(toGroup);

        if (fromIndex < 0 || fromIndex >= fromList.Count) return false;
        if (toIndex < 0 || toIndex >= toList.Count) return false;
        if (fromGroup == toGroup && fromIndex == toIndex) return false;

        InventorySlot from = fromList[fromIndex];
        InventorySlot to = toList[toIndex];

        if (from.isEmpty) return false;

        if (to.isEmpty)
        {
            to.item = from.item;
            to.count = from.count;
            from.item = null;
            from.count = 0;
            OnChanged?.Invoke();
            return true;
        }

        if (from.item == to.item && to.count < to.item.maxStack)
        {
            int moved = Mathf.Min(from.count, to.item.maxStack - to.count);
            to.count += moved;
            from.count -= moved;

            if (from.count <= 0)
            {
                from.item = null;
                from.count = 0;
            }

            OnChanged?.Invoke();
            return true;
        }

        (from.item, to.item) = (to.item, from.item);
        (from.count, to.count) = (to.count, from.count);

        OnChanged?.Invoke();
        return true;
    }

    public void NotifyChanged()
    {
        OnChanged?.Invoke();
    }
    private void InitSlots(List<InventorySlot> list, int count)
    {
        if (list.Count == count) return;

        list.Clear();
        for (int i = 0; i < count; i++)
            list.Add(new InventorySlot());
    }
}