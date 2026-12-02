using Unity.VisualScripting;
using UnityEngine;


[RequireComponent(typeof(BoxCollider2D))]
public class ChestOpen : MonoBehaviour
{
    [SerializeField] private ChestLogic chestLogic;
    [SerializeField] private float _radius;
    [SerializeField] private LayerMask _layer;
    [SerializeField] private Transform _point;
    [SerializeField] private GameObject _openHinit;

    Collider2D cl;
    private bool isOpen;
    void Update()
    {
        Physics2D.queriesStartInColliders = false;
        cl = Physics2D.OverlapCircle(_point.position, _radius, _layer);

        bool canOpen = cl != null && !isOpen;

        if (_openHinit != null && _openHinit.activeSelf != canOpen)
        {
            _openHinit.SetActive(canOpen);
        }

        if (canOpen  && Input.GetKeyDown(KeyCode.E))
        {
            chestLogic.DropItem();
            isOpen = true;
        }

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(_point.position, _radius);
    }
}
