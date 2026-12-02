using System.Collections.Generic;
using UnityEngine;
using System;

public class WorldItem : MonoBehaviour
{
    [SerializeField] private DataBase itemData;
    [SerializeField,Min(1)] private int amount = 1;
    public Inventory inventory;

    public DataBase ItemData => itemData;
    public int Amount => amount;


    //всё что снизу можно удалить(и это тоже*)
    public void OnEnable()
    {
        if (!inventory)
            return;
        inventory.OnChanged += test;
    }
    private void test()
    {
        Debug.Log("TRTWFDSC");
    }
}