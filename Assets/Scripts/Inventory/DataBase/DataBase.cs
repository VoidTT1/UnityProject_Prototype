using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item Data")]
public class DataBase : ScriptableObject
{
    public int id;
    public Sprite icon;
    [Min(1)] public int maxStack = 64;
    public GameObject IPrefab;
    public float damage;
    public float range;

    public float damageLevel = 2f;

    public Category category;
    public float sellprice;
    public float updatePrice;

    public RegularItems itemType = RegularItems.Regular;

}
[System.Serializable]
public class BoostValue
{
    public string weaponId;
    public int level;
    public float bonusDamage;
    public float bonusRange;
}
public enum RegularItems
{
    Regular,
    Money,
}
public enum Category
{
    Regular,
    Money,
    Weapon
}