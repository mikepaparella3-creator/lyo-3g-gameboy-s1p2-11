using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InacessibleRoomsCleaner : MonoBehaviour
{
    [SerializeField] List<RoomsNetwork> roomsNetworks;
    public void Clean()
    {
        StartCoroutine(CleanCo());
        
    }

    IEnumerator CleanCo()
    {
        CleanNonAcessibleRooms();
        yield return new WaitForSecondsRealtime(0.2f);
        CleanBadConnectedRooms2();
        yield return new WaitForSecondsRealtime(0.2f);
        CleanNonAcessibleRooms();
        yield return new WaitForSecondsRealtime(0.2f);
        CorridorManager.Instance.DestroyInvalidCorridors();
    }

    public void CleanNonAcessibleRooms()
    {
        roomsNetworks = CorridorGenManager.Instance.ParseConnectedRooms();
        int largestSize = 0;
        RoomsNetwork largestRoomNetowrk = null;

        foreach(RoomsNetwork rn in roomsNetworks)
        {
            if (rn == null)
                continue;

            if(rn.Size > largestSize)
            {
                largestSize = rn.Size;
                largestRoomNetowrk = rn;
            }
        }

        List<RoomsNetwork> rnToClean = new List<RoomsNetwork>(roomsNetworks);
        rnToClean.Remove(largestRoomNetowrk);

        foreach(RoomsNetwork rn in rnToClean)
        {
            rn.DestroyRooms();
        }
    }

    public void CleanBadConnectedRooms2()
    {
        List<PhysicalRoom> rooms = RoomManager.Instance.Rooms;

        foreach (PhysicalRoom room in rooms)
        {
            if (room)
            {
                room.RemoveBadConections();
            }
        }
    }
}
