using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;

public class CorridorsGen : MonoBehaviour
{
    [SerializeField] private GameObject[] corridors;
    public int minStraightLength = 2;
    public Vector2Int gridScale;
    public List<Vector3> pathCache;

    public void Generate(PhysicalRoom room1, PhysicalRoom room2, out bool sucess)
    {
        Debug.Log("Nearest room 1: " + room1.transform.position + "room 2: " + room2.transform.position);
        if (room1 == null || room2 == null)
        {
            sucess = false;
            return;
        }

        List<Vector3> path = new List<Vector3>();
        RoomExit roomExit1 = room1.GetNearestAvailableExit(room2.GetCenter());
        RoomExit roomExit2 = room2.GetNearestAvailableExit(room1.GetCenter());

        if (roomExit1 == null || roomExit2 == null)
        {
            sucess = false;
            return;
        }

        Vector3 pos = roomExit1.transform.position;

        Vector3 exitDirection = roomExit1.Direction;
        
        for(int i = 0; i < minStraightLength; i++)
        {
            path.Add(pos + exitDirection * i * gridScale.x);
        }

        pos = path[path.Count - 1];

        if (roomExit1.transform.position.x > roomExit2.transform.position.x)
        {
            while(pos.x > roomExit2.transform.position.x)
            {
                pos.x -= gridScale.x;
                path.Add(pos);
            }
        }

        else if (roomExit1.transform.position.x < roomExit2.transform.position.x)
        {
            while (pos.x < roomExit2.transform.position.x)
            {
                pos.x += gridScale.x;
                path.Add(pos);
            }
        }

        if (roomExit1.transform.position.z > roomExit2.transform.position.z)
        {
            while (pos.z > roomExit2.transform.position.z)
            {
                pos.z -= gridScale.y;
                path.Add(pos);
            }
        }

        else if (roomExit1.transform.position.z < roomExit2.transform.position.z)
        {
            while (pos.z < roomExit2.transform.position.z)
            {
                pos.z += gridScale.y;
                path.Add(pos);
            }
        }

        DrawCorridor3(path, roomExit1, roomExit2, out sucess, out Corridor generatedCorridor);

        if (sucess)
        {
            roomExit1.SetOccupied(true);
            roomExit1.connectedCorridor = generatedCorridor;
            roomExit1.connectedRoom = room2;

            roomExit2.SetOccupied(true);
            roomExit2.connectedCorridor = generatedCorridor;
            roomExit2.connectedRoom = room1;

            room1.AddConnectedRoom(room2);
            room2.AddConnectedRoom(room1);
        }
    }

    public void Generate(RoomExit roomExit1, RoomExit roomExit2, out bool sucess)
    {
        if (roomExit1 == null || roomExit2 == null)
        {
            sucess = false;
            return;
        }

        List<Vector3> path = new List<Vector3>();
        Vector3 pos = roomExit1.transform.position;

        Vector3 exitDirection = roomExit1.Direction;

        for (int i = 0; i < minStraightLength; i++)
        {
            path.Add(pos + exitDirection * i * gridScale.x);
        }

        pos = path[path.Count - 1];

        if (roomExit1.transform.position.x > roomExit2.transform.position.x)
        {
            while (pos.x > roomExit2.transform.position.x)
            {
                pos.x -= gridScale.x;
                path.Add(pos);
            }
        }

        else if (roomExit1.transform.position.x < roomExit2.transform.position.x)
        {
            while (pos.x < roomExit2.transform.position.x)
            {
                pos.x += gridScale.x;
                path.Add(pos);
            }
        }

        if (roomExit1.transform.position.z > roomExit2.transform.position.z)
        {
            while (pos.z > roomExit2.transform.position.z)
            {
                pos.z -= gridScale.y;
                path.Add(pos);
            }
        }

        else if (roomExit1.transform.position.z < roomExit2.transform.position.z)
        {
            while (pos.z < roomExit2.transform.position.z)
            {
                pos.z += gridScale.y;
                path.Add(pos);
            }
        }

        DrawCorridor3(path, roomExit1, roomExit2, out sucess, out Corridor generatedCorridor);

        if (sucess)
        {
            roomExit1.SetOccupied(true);
            roomExit1.connectedCorridor = generatedCorridor;

            roomExit2.SetOccupied(true);
            roomExit2.connectedCorridor = generatedCorridor;
        }
    }

    public void DrawCorridor3(List<Vector3> path, RoomExit exit1, RoomExit exit2, out bool sucess, out Corridor generatedCorridor)
    {
        sucess = false;
        pathCache = path;
        List<GameObject> corridorCache = new List<GameObject>();
        generatedCorridor = new Corridor();
        bool torchsEnabled = true;
        

        for (int i = 0; i < path.Count; i++)
        {
            if (IsOverlapping(path[i]))
            {
                Utility.DestroyGameObjects(corridorCache);
                return;
            }

            Vector3Int entry;
            Vector3Int exit;

            if (i - 1 < 0)
            {
                entry = exit1.Direction;
            }

            else
                entry = Utility.Vector3ToIntRounded((path[i] - path[i - 1]).normalized);


            if(i + 1 >= path.Count)
            {
                exit = -exit2.Direction;
            }

            else
                exit = Utility.Vector3ToIntRounded((path[i + 1] - path[i]).normalized);

            GameObject corridor = GetCorridor(entry, exit);

            if(corridor == null)
            {
                Debug.LogError("Path length: " + path.Count + "Entry: " + entry + " exit: " + exit + " index: " + i + " back: " + path[i - 1] + " center: " + path[i]);
                Utility.DestroyGameObjects(corridorCache);

                return;
            }

            GameObject corridorCl = Instantiate(corridor, path[i], Quaternion.identity);
            corridorCache.Add(corridorCl);
            generatedCorridor.AddCorridor(corridorCl);

            if (corridorCl.TryGetComponent(out TorchManager torchManager))
                torchManager.Enable(torchsEnabled);

            torchsEnabled = !torchsEnabled;

        }

        PassageChecker firstPassageChecker = corridorCache[0].GetComponent<PassageChecker>();
        PassageChecker lastPassageChecker = corridorCache[corridorCache.Count - 1].GetComponent<PassageChecker>();

        if((firstPassageChecker && !firstPassageChecker.IsPassageFree()) || (lastPassageChecker && !lastPassageChecker.IsPassageFree()))
        {
            sucess = false;
            return;
        }

        generatedCorridor.AddConnectedExit(exit1);
        generatedCorridor.AddConnectedExit(exit2);
        sucess = true;
    }

    bool IsOverlapping(Vector3 pos)
    {
        Collider[] colliders = Physics.OverlapSphere(pos, 0.5f);
        return colliders.Length > 0;
    }

    private GameObject GetCorridor(Vector3Int entry, Vector3Int exit)
    {
        foreach (GameObject prefab in corridors)
            if (prefab && prefab.TryGetComponent(out CorridorPrefabConfig cfg) && cfg.HasRightEndPoint(entry, exit))
                return prefab;
        return null;
    }

    
}

[System.Serializable]
public class Corridor
{
    List<GameObject> corridors = new List<GameObject>();
    List<RoomExit> connectedExits = new List<RoomExit>();
    public List<RoomExit> ConnectedExits => connectedExits;

    public Corridor()
    {
        if(CorridorManager.Instance)
            CorridorManager.Instance.AddCorridor(this);
    }

    public void AddCorridor(GameObject corridor)
    {
        if (!corridors.Contains(corridor))
            corridors.Add(corridor);
    }

    public void AddConnectedExit(RoomExit roomExit)
    {
        if (!connectedExits.Contains(roomExit))
            connectedExits.Add(roomExit);
    }

    public void RemoveConnectedExit(RoomExit roomExit)
    {
        connectedExits.Remove(roomExit);
    }

    public void DestroyElements()
    {
        Utility.DestroyGameObjects(corridors);
    }


    public void Disconnect()
    {
        if (connectedExits.Count == 2)
        {
            connectedExits[0].SetOccupied(false);
            connectedExits[1].SetOccupied(false);

            PhysicalRoom room1 = connectedExits[0].MainRoom;
            PhysicalRoom room2 = connectedExits[1].MainRoom;

            room1.RemoveConnectedRoom(room2);
            room2.RemoveConnectedRoom(room1);
        }

        else
            Debug.Log("Connected exits: " + connectedExits.Count);

        connectedExits.Clear();
        DestroyElements();
    }

    public bool IsValid()
    {
        foreach(GameObject corridor in corridors)
        {
            if(corridor && corridor.TryGetComponent(out DeadEndStatus deadEndStatus) && deadEndStatus.IsClosed())
            {
                return false;
            }
        }

        return true;
    }

    public bool HasConnectedExits()
    {
        foreach(RoomExit roomExit in connectedExits)
        {
            if (roomExit && roomExit.IsOccupied)
                return true;
        }

        return false;
    }

    public bool HasBothEndsClosed()
    {
        int closedWallCount = 0;
        foreach (GameObject corridor in corridors)
        {
            if (corridor && corridor.TryGetComponent(out DeadEndStatus deadEndStatus) && deadEndStatus.IsClosed())
            {
                closedWallCount++;
            }
        }

        return closedWallCount >= 2;
    }
}
