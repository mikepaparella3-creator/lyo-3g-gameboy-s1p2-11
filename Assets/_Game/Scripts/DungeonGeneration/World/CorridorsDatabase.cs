using UnityEngine;

public class CorridorsDatabase : MonoBehaviour
{
    [SerializeField] GameObject[] exitCorridors;
    public static CorridorsDatabase Instance;

    private void Awake()
    {
        Instance = this;
    }

    public GameObject GetExitCorridor(Vector3Int entry, Vector3Int exit)
    {
        return GetCorridor(exitCorridors, entry, exit);
    }

    public GameObject GetCorridor(GameObject[] corridors, Vector3Int entry, Vector3Int exit)
    {
        foreach (GameObject prefab in corridors)
            if (prefab && prefab.TryGetComponent(out CorridorPrefabConfig cfg) && cfg.HasRightEndPoint(entry, exit))
                return prefab;
        return null;
    }
}
