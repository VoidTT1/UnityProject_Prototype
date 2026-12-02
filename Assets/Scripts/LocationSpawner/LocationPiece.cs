using UnityEngine;

public class LocationPiece : MonoBehaviour
{
    [SerializeField] private Transform entryPoint;
    [SerializeField] private Transform exitPoint;

    public Transform EntryPoint => entryPoint;
    public Transform ExitPoint => exitPoint;
}