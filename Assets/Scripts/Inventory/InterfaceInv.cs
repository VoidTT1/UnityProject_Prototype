using System;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;


public class HotbarController : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Transform holdPoint;

    [SerializeField] private Player _player;
    [SerializeField] private Boosthelper boostStorage;


    [SerializeField] private Image[] hotbarIcons = new Image[4];
    [SerializeField] private Image[] hotbarBackgrounds = new Image[4];

    [SerializeField] private TMPro.TextMeshProUGUI[] hotbarAmounts = new TMPro.TextMeshProUGUI[4];

    [SerializeField, Min(1)] private int hotbarSize = 4;

    [SerializeField] private Color activeColor = Color.yellow;
    [SerializeField] private Color inactiveColor = Color.white;


    private int slotIndex = 0;
    private GameObject currentVisual;

    private DataBase curItem;
    private IUpgradeableWeapon curWeapon;


    public DataBase CurrentItem => curItem;
    public IUpgradeableWeapon CurrentWeapon => curWeapon;


    private void OnEnable()
    {
        if (inventory != null)
            inventory.OnChanged += RefreshAll;
    }

    private void OnDisable()
    {
        if (inventory != null)
            inventory.OnChanged -= RefreshAll;
    }

    private void Start()
    {
        SelectSlot(0);
        RefreshAll();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectSlot(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectSlot(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelectSlot(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SelectSlot(3);
    }

    private void SelectSlot(int index)
    {
        if (index < 0 || index >= hotbarSize)
            return;

        slotIndex = index;
        RefreshHotbarUI();
        RefreshHeldVisual();
    }

    private void RefreshAll()
    {
        RefreshHotbarUI();
        RefreshHeldVisual();
    }

    private void RefreshHotbarUI()
    {
        if (inventory == null)
            return;

        for (int i = 0; i < hotbarSize && i < hotbarIcons.Length; i++)
        {
            InventorySlot slot = inventory.GetSlot(Inventory.SlotGroup.Hotbar, i);

            if (slot != null && !slot.isEmpty)
            {
                if (hotbarIcons[i] != null)
                {
                    hotbarIcons[i].sprite = slot.item.icon;
                    hotbarIcons[i].enabled = true;
                }
            }
            else
            {
                if (hotbarIcons[i] != null)
                {
                    hotbarIcons[i].sprite = null;
                    hotbarIcons[i].enabled = false;
                }
            }

            if (hotbarAmounts != null && i < hotbarAmounts.Length && hotbarAmounts[i] != null)
            {
                hotbarBackgrounds[i].color = (i == slotIndex) ? activeColor : inactiveColor;
                if (slot != null && !slot.isEmpty && slot.count > 1)
                    hotbarAmounts[i].text = slot.count.ToString();
                else
                    hotbarAmounts[i].text = "";
            }
        }
    }

    private void RefreshHeldVisual()
    {


        if (inventory == null || holdPoint == null)
            return;

        InventorySlot slot = inventory.GetSlot(Inventory.SlotGroup.Hotbar, slotIndex);
        DataBase nextItem = (slot != null && !slot.isEmpty) ? slot.item : null;

        if (nextItem == curItem)
            return;

        curItem = nextItem;


        if (curWeapon != null)
        {

            curWeapon.IsTaken(false);
            _player._animator.SetBool("isHasStandart", false);
            curWeapon = null;

            _player.SetWeapon(null);
        }

        if (currentVisual != null)
        {

            Destroy(currentVisual);
            currentVisual = null;

        }


        if (curItem == null || curItem.IPrefab == null)
            return;


        currentVisual = Instantiate(curItem.IPrefab, holdPoint.position, holdPoint.rotation, holdPoint);
        HideWeaponVisual(currentVisual);

        curWeapon = currentVisual
            .GetComponentsInChildren<MonoBehaviour>(true)
            .OfType<IUpgradeableWeapon>()
            .FirstOrDefault();

        if (curWeapon != null && curItem != null)
        {
            BoostValue boost = boostStorage.GetOrCreate(curItem.id);
            curWeapon.ApplyUpgrade(boost);
        }
        if (curWeapon != null)
        {

            curWeapon.IsTaken(true);
            _player._animator.SetBool("isHasStandart", true);

            _player.SetWeapon(curWeapon);
        }

        currentVisual.transform.localPosition = Vector3.zero;
        currentVisual.transform.localRotation = Quaternion.identity;
        currentVisual.transform.localScale = Vector3.one;

        foreach (var col in currentVisual.GetComponentsInChildren<Collider2D>(true))
            col.enabled = false;

        foreach (var rb in currentVisual.GetComponentsInChildren<Rigidbody2D>(true))
            rb.simulated = false;
    }

    private void HideWeaponVisual(GameObject _object)
    {
        if (_object == null)
            return;

        foreach (var sr in _object.GetComponentsInChildren<SpriteRenderer>(true))
            sr.enabled = false;

        foreach (var renderer in _object.GetComponentsInChildren<Renderer>(true))
            renderer.enabled = false;

        var anim = _object.GetComponentInChildren<Animator>(true);
        if (anim != null)
            anim.enabled = false;
    }
}