using UnityEngine;
using NaughtyAttributes;

[CreateAssetMenu(fileName = "MapConfig", menuName = "Scriptable Objects/MapConfig")]
public class MapConfig : ScriptableObject
{
    public int width;
    public int height;
    [SerializeField] bool fixedRoomCount;
    bool notFixedRoomCount => !fixedRoomCount;

    [ShowIf("fixedRoomCount"), SerializeField] int roomCount;
    [ShowIf("notFixedRoomCount"), SerializeField] int minRoomCount, maxRoomCount;
    public int gridScale;
    public string[] bannedStyleIds;


    public int GetRoomCount()
    {
        if(fixedRoomCount)
            return roomCount;

        else
            return Random.Range(minRoomCount, maxRoomCount + 1);
    }
    public Vector3Int GetRandomPos()
    {
        int x = Random.Range(0, width);
        int z = Random.Range(0, height);

        return new Vector3Int(x, 0, z) * gridScale;
    }
}
