using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static Shop;







[System.Serializable]
public class ShopSellSlot
{
    public DataBase item;
    public int count;

    public bool IsEmpty => item == null || count <= 0;

    public void Clear()
    {
        item = null;
        count = 0;
    }
}



[RequireComponent (typeof(BoxCollider2D))]
public class Shop : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    //[SerializeField] private HotbarController hotbar;
    [SerializeField] private StandWeapon _standWeapon;

    [Header("other")]
    [SerializeField] private Transform _point;
    [SerializeField] private LayerMask _layer;
    [SerializeField] private float _radius = 5f;
    [SerializeField] private GameObject _openHinit;
    [SerializeField] private GameObject background;

    [SerializeField] private float _updateCount = 2f;
    [SerializeField] private float _updatePrice = 0f;

    [SerializeField] private ShopSellSlot sellSlot = new();

    private UIManager uiManager;

    public ShopSellSlot SellSlot => sellSlot;
    private ShopUI shopUI;

    Collider2D cl;
    private bool isOpenShop;

    private void Awake()
    {
        GameObject uimanagerObj = GameObject.FindGameObjectWithTag("UIManager");
        uiManager = uimanagerObj.GetComponent<UIManager>();
    }

    private void Update()
    {
        Physics2D.queriesStartInColliders = false;
        cl = Physics2D.OverlapCircle(_point.position, _radius, _layer);

        _openHinit.SetActive(cl != null && !isOpenShop && !background.activeSelf);
        
        if (cl == null)
            background.SetActive(false);
        
        if (cl != null && Input.GetKeyDown(KeyCode.R))
        {

                if (uiManager.IsAnyUIOpen)
                    uiManager.CloseCurrent();

                else
                    uiManager.TryOpen(background);
        }




        }


    public void UpdateWeapon()
    {
        //if (hotbar == null)
        //    return;

        //DataBase item = hotbar.CurrentItem;
        //IUpgradeableWeapon weapon = hotbar.CurrentWeapon;

        //if (item == null || weapon == null)
        //    return;

        //if (item.category != Category.Weapon)
        //    return;

        //if (inventory.MoneySlot.count < item.updatePrice)
        //    return;

        //inventory.MoneySlot.count -= (int)item.updatePrice;
        //weapon.UpgradeDamage();

        if (_standWeapon == null)
            return;

        if (inventory.MoneySlot.count < _updatePrice)
            return;

        inventory.MoneySlot.count -= (int)_updatePrice;
        _standWeapon._damage += _updateCount;



    }

    public void SellWeapon()
    {
        if (sellSlot.IsEmpty)
            return;

        int money = Mathf.RoundToInt(
            sellSlot.item.sellprice * sellSlot.count);

        inventory.AddMoney(money);

        sellSlot.Clear();

        shopUI.Refresh();
        inventory.NotifyChanged();
    }

   


    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere (_point.position, _radius);
    }
}
