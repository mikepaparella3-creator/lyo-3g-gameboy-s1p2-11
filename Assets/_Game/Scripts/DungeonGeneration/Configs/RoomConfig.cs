using UnityEngine;

[CreateAssetMenu(fileName = "RoomConfig", menuName = "Scriptable Objects/RoomConfig")]
public class RoomConfig : ScriptableObject
{
    public GameObject roomPrefab;
    public int width, height;
    public bool allowEnemySpawn = true;
    public bool allowPlayerSpawn = false;
    public bool allowTreasuresSpawn;
}
