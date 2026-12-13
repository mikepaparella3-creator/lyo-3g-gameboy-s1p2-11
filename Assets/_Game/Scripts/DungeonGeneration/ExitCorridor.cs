using UnityEngine;

public class ExitCorridor : MonoBehaviour
{
    [SerializeField] ExitConfig[] exitConfigs;
    public void SetExit(Vector3Int direction)
    {
        foreach(ExitConfig exitConfig in exitConfigs)
        {
            if (exitConfig.exitDirection == direction)
                exitConfig.wall.SetActive(true);
        }
    }

    [System.Serializable]
    public class ExitConfig
    {
        public Vector3Int exitDirection;
        public GameObject wall;

    }
}