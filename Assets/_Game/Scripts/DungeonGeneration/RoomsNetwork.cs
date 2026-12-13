using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RoomsNetwork
{
    public List<PhysicalRoom> rooms = new List<PhysicalRoom>();
    public int Size => rooms.Count;

    public void AddRoom(PhysicalRoom room)
    {
        if (!rooms.Contains(room))
            rooms.Add(room);
    }

    public void DestroyRooms()
    {
        foreach(PhysicalRoom room in rooms)
        {
            if(room)
            {
                room.DestroyConnectedCorridors();
                Object.Destroy(room.gameObject);
            }
        }
    }
}
