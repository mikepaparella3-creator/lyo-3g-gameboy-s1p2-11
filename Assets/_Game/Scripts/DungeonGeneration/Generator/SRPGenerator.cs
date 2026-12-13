using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SRPGenerator : MonoBehaviour
{
    [SerializeField] MapConfig mapConfig;
    [SerializeField] RoomConfig[] roomConfigs;
    public List<PhysicalRoom> rooms = new List<PhysicalRoom>();
    public List<PhysicalRoom> Rooms => rooms;

    int roomCount;

    [ContextMenu("GenerateRooms")]


    public void Generate()
    {
        StartCoroutine(GenerateCo2());
    }

    IEnumerator GenerateCo2()
    {
       GenerateRooms();
        yield return new WaitForSecondsRealtime(0.5f);
        Debug.Log("Should play remove overlapping");
        RemoveOverlappingRooms();
    }
    void GenerateRooms()
    {
        Debug.Log("Is generating");
        ClearRooms();
        roomCount = mapConfig.GetRoomCount();

        for (int i = 0; i < roomCount; i++)
        {
            Vector3Int pos = mapConfig.GetRandomPos();
            RoomConfig roomConfig = GetRandomRoomConfig();

            GameObject roomClone = Instantiate(roomConfig.roomPrefab, pos, Quaternion.identity);
            PhysicalRoom room = roomClone.GetComponent<PhysicalRoom>();
            rooms.Add(room);
        }

        Debug.Log("GENERATE ROOMS FINISHED");
    }

    void RemoveOverlappingRooms()
    {
        Debug.Log("Room count: " + rooms.Count);
        for (int i = 0; i < rooms.Count; i++)
        {
            PhysicalRoom room1 = rooms[i];

            for (int j = i + 1; j < rooms.Count; j++)
            {
                PhysicalRoom room2 = rooms[j];

                if (room1.IsOverlapping(room2))
                {
                    rooms.RemoveAt(j);
                    room2.DestroyRoom();
                    Debug.LogWarning("Room destroyed");
                    j--;
                }
            }
        }

        rooms.RemoveAll(room => room == null);
    }

    RoomConfig GetRandomRoomConfig()
    {
        if(roomConfigs == null || roomConfigs.Length == 0)
        {
            return null;
        }

        int index = Random.Range(0, roomConfigs.Length);
        return roomConfigs[index];
    }

    [ContextMenu("ClearRooms")]
    void ClearRooms()
    {
        foreach(PhysicalRoom room in rooms)
        {
            if (room)
                DestroyImmediate(room.gameObject);
        }

        rooms.Clear();
    }
}
