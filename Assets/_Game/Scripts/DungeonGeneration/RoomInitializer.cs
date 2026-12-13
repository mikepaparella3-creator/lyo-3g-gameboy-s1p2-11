using System.Collections.Generic;
using UnityEngine;

public class RoomInitializer : MonoBehaviour
{
    public int safeRoomCount = 2;
    PhysicalRoom exitRoom;

    public void Init()
    {
        List<PhysicalRoom> avalaibleRooms = GetRoomsByConnectedRoomCount(RoomManager.Instance.Rooms, 1);

        InitGamePath(avalaibleRooms);
        InitSafeRooms(avalaibleRooms);
        SetLevelExit();


    }

    void InitGamePath(List<PhysicalRoom> rooms)
    {
        List<PhysicalRoom> avalaibleRoomsForPlayerSpawn = RoomManager.Instance.GetRoomsAllowingPlayerSpawn(rooms);
        PhysicalRoom playerSpawnRoom = GetRandomRoom(avalaibleRoomsForPlayerSpawn);

        avalaibleRoomsForPlayerSpawn.Remove(playerSpawnRoom);
        rooms.Remove(playerSpawnRoom);

        exitRoom = GetFarthestRoomFrom(rooms, playerSpawnRoom.center.position);

        RoomManager.Instance.playerSpawnRoom = playerSpawnRoom;
        RoomManager.Instance.exitRoom = exitRoom;

        playerSpawnRoom.SetRoomType(RoomType.PlayerSpawn);
        exitRoom.SetRoomType(RoomType.Exit);

        avalaibleRoomsForPlayerSpawn.Remove(exitRoom);
        rooms.Remove(exitRoom);
    }

    void InitSafeRooms(List<PhysicalRoom> avalaibleRooms)
    {
        List<PhysicalRoom> allowedRooms = RoomManager.Instance.GetRoomsAllowingTreasureSpawn(avalaibleRooms);
        for(int i = 0; i < safeRoomCount && avalaibleRooms.Count > 0; i++)
        {
            PhysicalRoom room = GetRandomRoom(allowedRooms);

            if(!room)
            {
                Debug.LogWarning("No avalaible safe rooms");
                continue;
            }

            room.SetRoomType(RoomType.SafeRoom);
            allowedRooms.Remove(room);
            avalaibleRooms.Remove(room);
        }
    }

    public void SetLevelExit()
    {
        if(!exitRoom)
        {
            Debug.LogError("No exit room setted");
            return;
        }

        exitRoom.SetLevelExit();
    }

    public PhysicalRoom GetRandomRoom(List<PhysicalRoom> rooms)
    {
        if (rooms.Count == 0)
            return null;

        int index = Random.Range(0, rooms.Count);
        return rooms[index];
    }
    public PhysicalRoom GetRandomRoom(List<PhysicalRoom> rooms, int connectedRoomsCount)
    {
        List<PhysicalRoom> avalaibleRooms = GetRoomsByConnectedRoomCount(rooms, connectedRoomsCount);

        if (avalaibleRooms.Count == 0)
            return null;

        int index = Random.Range(0, avalaibleRooms.Count);
        return avalaibleRooms[index];
    }

    public List<PhysicalRoom> GetRoomsByConnectedRoomCount(List<PhysicalRoom> rooms, int connectedRoomsCount)
    {
        List<PhysicalRoom> validRooms = new List<PhysicalRoom>();

        foreach(PhysicalRoom room in rooms)
        {
            if (room && room.connectedRooms.Count == connectedRoomsCount)
                validRooms.Add(room);
        }

        return validRooms;
    }

    public PhysicalRoom GetFarthestRoomFrom(List<PhysicalRoom> rooms, Vector3 point)
    {
        PhysicalRoom farthestRoom = null;
        float maxSqrDistance = -1f;

        foreach (PhysicalRoom room in rooms)
        {
            if (room == null || room.center == null)
                continue;

            float sqrDistance = (room.center.position - point).sqrMagnitude;

            if (sqrDistance > maxSqrDistance)
            {
                maxSqrDistance = sqrDistance;
                farthestRoom = room;
            }
        }

        return farthestRoom;
    }
}
