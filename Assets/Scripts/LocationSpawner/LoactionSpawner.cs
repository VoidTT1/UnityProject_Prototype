using System;
using System.Collections.Generic;
using UnityEngine;

public class LocationSpawner : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] private List<RandomLocation> locations = new();
    [SerializeField] private Transform startPoint;
    [SerializeField] private int spawnCount = 5;
    [SerializeField] private Transform parentForSpawned;

    [Header("Visibility")]
    [SerializeField] private Transform player;
    [SerializeField] private Vector2 visibleAreaSize = new Vector2(30f, 18f);
    [SerializeField, Range(0f, 1f)] private float visibleThreshold = 0.5f;

    private Transform currentAttachPoint;
    private readonly List<LocationPiece> spawnedPieces = new();

    private void Start()
    {
        SpawnChain();
        RefreshVisibility();
    }

    private void Update()
    {
        RefreshVisibility();
    }

    private void SpawnChain()
    {
        if (locations.Count == 0 || startPoint == null)
            return;

        spawnedPieces.Clear();

        GameObject firstPrefab = GetRandomPrefab();
        if (firstPrefab == null)
            return;

        LocationPiece firstPiece = SpawnAndAlignPiece(firstPrefab, startPoint.position);
        if (firstPiece == null)
            return;

        currentAttachPoint = firstPiece.ExitPoint;

        for (int i = 1; i < spawnCount; i++)
        {
            SpawnNextLocation();
        }
    }

    private void SpawnNextLocation()
    {
        if (currentAttachPoint == null)
            return;

        GameObject prefab = GetRandomPrefab();
        if (prefab == null)
            return;

        SpawnAndAlignPiece(prefab, currentAttachPoint.position);
    }

    private LocationPiece SpawnAndAlignPiece(GameObject prefab, Vector3 targetPosition)
    {
        GameObject pieceObj = Instantiate(prefab, Vector3.zero, Quaternion.identity, parentForSpawned);
        LocationPiece piece = pieceObj.GetComponent<LocationPiece>();

        if (piece == null || piece.EntryPoint == null || piece.ExitPoint == null)
        {
            Debug.LogWarning($"Prefab {prefab.name}: no points");
            Destroy(pieceObj);
            return null;
        }

        Vector3 offset = targetPosition - piece.EntryPoint.position;
        pieceObj.transform.position += offset;

        spawnedPieces.Add(piece);
        currentAttachPoint = piece.ExitPoint;

        return piece;
    }

    private void RefreshVisibility()
    {
        if (player == null)
            return;

        Rect viewRect = new Rect(
            player.position.x - visibleAreaSize.x * 0.5f,
            player.position.y - visibleAreaSize.y * 0.5f,
            visibleAreaSize.x,
            visibleAreaSize.y
        );

        foreach (var piece in spawnedPieces)
        {
            if (piece == null)
                continue;

            bool visible = IsPieceVisible(piece.gameObject, viewRect, visibleThreshold);
            SetPieceVisible(piece.gameObject, visible);
        }
    }

    private bool IsPieceVisible(GameObject pieceObj, Rect viewRect, float threshold)
    {
        if (!TryGetWorldBounds(pieceObj, out Bounds bounds))
            return true;

        float pieceArea = bounds.size.x * bounds.size.y;
        if (pieceArea <= 0.0001f)
            return true;

        float overlapArea = GetOverlapArea(bounds, viewRect);
        float ratio = overlapArea / pieceArea;

        return ratio >= threshold;
    }

    private float GetOverlapArea(Bounds bounds, Rect rect)
    {
        float xMin = Mathf.Max(bounds.min.x, rect.xMin);
        float xMax = Mathf.Min(bounds.max.x, rect.xMax);
        float yMin = Mathf.Max(bounds.min.y, rect.yMin);
        float yMax = Mathf.Min(bounds.max.y, rect.yMax);

        if (xMax <= xMin || yMax <= yMin)
            return 0f;

        return (xMax - xMin) * (yMax - yMin);
    }

    private bool TryGetWorldBounds(GameObject obj, out Bounds bounds)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length > 0)
        {
            bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            return true;
        }

        Collider2D[] colliders = obj.GetComponentsInChildren<Collider2D>(true);
        if (colliders.Length > 0)
        {
            bounds = colliders[0].bounds;
            for (int i = 1; i < colliders.Length; i++)
                bounds.Encapsulate(colliders[i].bounds);

            return true;
        }

        bounds = default;
        return false;
    }

    private void SetPieceVisible(GameObject obj, bool visible)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>(true);
        foreach (var r in renderers)
            r.enabled = visible;
    }

    private GameObject GetRandomPrefab()
    {
        if (locations.Count == 0)
            return null;

        float totalWeight = 0f;
        foreach (var item in locations)
        {
            if (item != null && item.prefab != null && item.weight > 0f)
                totalWeight += item.weight;
        }

        if (totalWeight <= 0f)
            return null;

        float roll = UnityEngine.Random.Range(0f, totalWeight);
        float current = 0f;

        foreach (var item in locations)
        {
            if (item == null || item.prefab == null || item.weight <= 0f)
                continue;

            current += item.weight;
            if (roll <= current)
                return item.prefab;
        }

        return null;
    }
    private void OnDrawGizmos()
    {
        if (player == null)
            return;

        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(
            player.position,
            new Vector3(visibleAreaSize.x, visibleAreaSize.y, 0f)
        );
    }
}

[Serializable]
public class RandomLocation
{
    public GameObject prefab;
    public float weight = 1f;
}