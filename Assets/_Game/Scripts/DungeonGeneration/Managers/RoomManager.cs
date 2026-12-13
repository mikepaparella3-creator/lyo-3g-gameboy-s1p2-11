using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [SerializeField] List<PhysicalRoom> rooms = new List<PhysicalRoom>();
    public List<PhysicalRoom> Rooms => rooms;
    public static RoomManager Instance;

    public PhysicalRoom playerSpawnRoom, exitRoom;

    private void Awake()
    {
        Instance = this;
    }

    public void AddRoom(PhysicalRoom room)
    {
        if(!rooms.Contains(room))
            rooms.Add(room);
    }

    public void RemoveRoom(PhysicalRoom room)=> rooms.Remove(room);
    public void AddRooms(List<PhysicalRoom> rooms)
    {
        this.rooms.AddRange(rooms);
    }

    public void CloseAllNotOccupiedExits()
    {
        foreach(PhysicalRoom room in rooms)
        {
            if(room)
                room.CloseNotOccupiedExits();
        }
    }

    public List<PhysicalRoom> GetRoomsByType(RoomType roomType)
    {
        List<PhysicalRoom> filteredRooms = new List<PhysicalRoom>();

        foreach (PhysicalRoom room in rooms)
        {
            if (room == null) continue;

            if (room.GetRoomType == roomType)
                filteredRooms.Add(room);
        }

        return filteredRooms;
    }

    public List<PhysicalRoom> GetRoomsAllowingPlayerSpawn()
    {
        List<PhysicalRoom> filteredRooms = new List<PhysicalRoom>();

        foreach (PhysicalRoom room in rooms)
        {
            if (room == null) continue;

            if(room.GetRoomConfig == null)
            {
                Debug.LogError("Room: " + room.name + " don't have room config");
                continue;
            }

            if (room.GetRoomConfig.allowPlayerSpawn)
                filteredRooms.Add(room);
        }

        return filteredRooms;
    }

    public List<PhysicalRoom> GetRoomsAllowingPlayerSpawn(List<PhysicalRoom> roomsToFilter)
    {
        List<PhysicalRoom> filteredRooms = new List<PhysicalRoom>();

        foreach (PhysicalRoom room in roomsToFilter)
        {
            if (room == null) continue;

            if (room.GetRoomConfig == null)
            {
                Debug.LogError("Room: " + room.name + " don't have room config");
                continue;
            }

            if (room.GetRoomConfig.allowPlayerSpawn)
                filteredRooms.Add(room);
        }

        return filteredRooms;
    }

    public List<PhysicalRoom> GetRoomsAllowingTreasureSpawn(List<PhysicalRoom> roomsToFilter)
    {
        List<PhysicalRoom> filteredRooms = new List<PhysicalRoom>();

        foreach (PhysicalRoom room in roomsToFilter)
        {
            if (room == null) continue;

            if (room.GetRoomConfig == null)
            {
                Debug.LogError("Room: " + room.name + " don't have room config");
                continue;
            }

            if (room.GetRoomConfig.allowTreasuresSpawn)
                filteredRooms.Add(room);
        }

        return filteredRooms;
    }
}
