using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class RandomItem
{
    public GameObject slots;
    public float weight = 25f;
}

public class ChestLogic : MonoBehaviour
{
    [SerializeField] private List <RandomItem> _randomItem = new();
    [SerializeField] private Transform _startPosition;

    private float totalWeight;


    public void DropItem()
    {
        //Instantiate(_randomItem[0].slots, _startPosition.position, _startPosition.rotation); для правильности нужно писать так*

        GameObject item = GetRandomItem();

        Instantiate(item, _startPosition.position, _startPosition.rotation);
    }



    private GameObject GetRandomItem()
    {
        if (_randomItem.Count == 0)
            return null;

        float roll = Random.Range(0f, totalWeight);
        float current = 0f;

        foreach (var item in _randomItem)
        {
            if (item != null && item.slots != null && item.weight > 0f)
                totalWeight += item.weight;
        }

        foreach (var item in _randomItem)
        {
            if (item == null || item.slots == null || item.weight <= 0f)
                continue;

            current += item.weight;
            if (roll <= current)
                return item.slots;
        }
        return null;
    }
}

