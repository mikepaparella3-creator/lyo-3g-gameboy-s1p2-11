using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CorridorGenManager : MonoBehaviour
{
    [SerializeField] CorridorsGen CorridorsGen;
    public static CorridorGenManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void ConnectRooms()
    {
        StartCoroutine(ConnectRoomsCo());
    }

    IEnumerator ConnectRoomsCo()
    {
        ConnectToNearestRooms();
        yield return new WaitForSecondsRealtime(1f);
        ConnectRemainingRooms2();
    }
    public void ConnectToNearestRooms()
    {
        List<PhysicalRoom> rooms = RoomManager.Instance.Rooms;

        foreach (PhysicalRoom room in rooms)
        {
            PhysicalRoom nearestRoom = GetNearestRoomTo(rooms, room, true);

            if (!nearestRoom)
            {
                Debug.LogError("No nearby room");
                continue;
            }

            CorridorsGen.Generate(room, nearestRoom, out bool sucess);
        }
    }

    public void ConnectRemainingRooms()
    {
        List<PhysicalRoom> remainingRooms = RoomManager.Instance.Rooms;

        foreach(PhysicalRoom room in remainingRooms)
        {
            PhysicalRoom nearestRoom = GetNearestRoomTo(remainingRooms, room, false);
            ConnectRoomByAllMeans(room, nearestRoom, out bool sucess);
        }
    }

    public void ConnectRemainingRooms2()
    {
        List<RoomsNetwork> networks = ParseConnectedRooms();

        while (networks.Count > 1)
        {
            List<(PhysicalRoom r1, PhysicalRoom r2,
                  RoomsNetwork n1, RoomsNetwork n2, float distance)> candidates = new();

            // Trova tutte le possibili coppie tra reti differenti
            for (int i = 0; i < networks.Count; i++)
            {
                for (int j = i + 1; j < networks.Count; j++)
                {
                    RoomsNetwork n1 = networks[i];
                    RoomsNetwork n2 = networks[j];

                    foreach (PhysicalRoom r1 in n1.rooms)
                    {
                        if (r1 == null) continue;

                        foreach (PhysicalRoom r2 in n2.rooms)
                        {
                            if (r2 == null) continue;

                            float distance = (
                                r1.transform.position -
                                r2.transform.position
                            ).sqrMagnitude;

                            candidates.Add((r1, r2, n1, n2, distance));
                        }
                    }
                }
            }

            // Prima i collegamenti più corti
            candidates.Sort((a, b) => a.distance.CompareTo(b.distance));

            bool merged = false;

            foreach (var candidate in candidates)
            {
                CorridorsGen.Generate(
                    candidate.r1,
                    candidate.r2,
                    out bool success
                );

                if (!success)
                    continue;

                // Merge delle due reti
                foreach (PhysicalRoom room in candidate.n2.rooms)
                {
                    if (!candidate.n1.rooms.Contains(room))
                        candidate.n1.AddRoom(room);
                }

                networks.Remove(candidate.n2);

                merged = true;
                break;
            }

            // Nessun collegamento possibile
            if (!merged)
            {
                Debug.LogWarning(
                    $"Unable to connect all rooms. " +
                    $"{networks.Count} networks remaining."
                );

                break;
            }
        }

        if (networks.Count == 1)
            Debug.Log("All rooms successfully connected!");
    }

    void ConnectRoomByAllMeans(PhysicalRoom room1, PhysicalRoom room2, out bool sucess)
    {
        List<RoomExit> room1Exits = room1.GetRoomExitsComponent();
        List<RoomExit> room2Exits = room2.GetRoomExitsComponent();

        foreach(RoomExit exit1 in room1Exits)
        {
            foreach(RoomExit exit2 in room2Exits)
            {
                CorridorsGen.Generate(exit1, exit2, out sucess);
                if (sucess)
                    return;
            }
        }
        sucess = false;
    }

    public List<RoomsNetwork> ParseConnectedRooms()
    {
        List<RoomsNetwork> roomNetworks = new();
        HashSet<PhysicalRoom> visitedRooms = new();

        foreach (PhysicalRoom startRoom in RoomManager.Instance.Rooms)
        {
            if (startRoom == null || visitedRooms.Contains(startRoom))
                continue;

            RoomsNetwork network = new RoomsNetwork();
            Stack<PhysicalRoom> stack = new();

            stack.Push(startRoom);

            while (stack.Count > 0)
            {
                PhysicalRoom room = stack.Pop();

                if (room == null || !visitedRooms.Add(room))
                    continue;

                network.AddRoom(room);

                foreach (PhysicalRoom connectedRoom in room.connectedRooms)
                {
                    if (connectedRoom != null &&
                        !visitedRooms.Contains(connectedRoom))
                    {
                        stack.Push(connectedRoom);
                    }
                }
            }

            roomNetworks.Add(network);
        }

        return roomNetworks;
    }

    public PhysicalRoom GetNearestRoomTo(List<PhysicalRoom> rooms, PhysicalRoom targetRoom, bool discartConnectedOnes)
    {
        PhysicalRoom nearestRoom = null;
        float minDistance = float.MaxValue;

        foreach (PhysicalRoom room in rooms)
        {
            if (room == null || room == targetRoom) continue;
            if(discartConnectedOnes && room.HasOccupiedExit()) continue;

            float distance = (room.GetCenter() - targetRoom.GetCenter()).sqrMagnitude;

            if (distance < minDistance)
            {
                minDistance = distance;
                nearestRoom = room;
            }
        }

        return nearestRoom;
    }
}
