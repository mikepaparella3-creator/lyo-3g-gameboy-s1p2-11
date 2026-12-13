using UnityEngine;

public class CorridorPrefabConfig : MonoBehaviour
{
    public EndPointsConfig[] entryExitConfigs;

    public bool HasRightEndPoint(Vector3Int entry, Vector3Int exit)
    {
        foreach(EndPointsConfig endPoint in entryExitConfigs)
        {
            if (endPoint.Compare(entry, exit))
                return true;
        }

        return false;
    }
}

[System.Serializable]
public class EndPointsConfig
{
    public Vector3Int entry, exit;

    public bool Compare(Vector3Int entry, Vector3Int exit)
    {
        return this.entry == entry && this.exit == exit;
    }
}
