using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class TakeItems : MonoBehaviour
{
    [SerializeField] private bool _holdItem;
    [SerializeField] private float _distance = 1f;
    [SerializeField] private Transform StartPoint;
    [SerializeField] private LayerMask _itemLay;
    [SerializeField] private Inventory inventory;
    public GameObject _pickupHinit;

    Collider2D hit;  
    private void Update()
    {
        Physics2D.queriesStartInColliders = false;
        hit = Physics2D.OverlapCircle(StartPoint.position, _distance, _itemLay);
        WorldItem worldItem = null;


        if (hit != null)
        {
            worldItem = hit != null ? hit.GetComponentInParent<WorldItem>() : null;
        }

        if (_pickupHinit != null)
        {
            _pickupHinit.SetActive(worldItem != null); 
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (worldItem != null)
            {
                if(inventory.TryAddItem(worldItem.ItemData, worldItem.Amount))
                {
                    if (_pickupHinit != null)
                        _pickupHinit.SetActive(false);
                    Destroy(worldItem.gameObject);
                    hit = null;
                }
            }
                    
        }

        if (_holdItem && hit != null)
        {
            hit.gameObject.transform.position = StartPoint.position;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(StartPoint.position, _distance);
    }
}