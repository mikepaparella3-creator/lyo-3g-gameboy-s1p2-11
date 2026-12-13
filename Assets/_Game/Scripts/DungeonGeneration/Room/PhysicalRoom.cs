using System.Collections.Generic;
using UnityEngine;

public class PhysicalRoom : MonoBehaviour
{
    [SerializeField] RoomConfig roomConfig;
    public RoomConfig GetRoomConfig => roomConfig;
    public Transform exitsParent;
    [SerializeField] Transform enemySpawnsParent;
    [SerializeField] Transform playerSpawn;
    [SerializeField] GameObject treasureTable;
    public Transform center;
    List<RoomExit> roomExits;
    public List<PhysicalRoom> connectedRooms = new List<PhysicalRoom>();
    public int ConnectedRoomsCount => connectedRooms.Count;

    [SerializeField] RoomType roomType;
    public RoomType GetRoomType => roomType;
    public void SetRoomType(RoomType roomType)
    {
        this.roomType = roomType;

        if(roomType == RoomType.SafeRoom)
        {
            SpawnTreasure();
        }
    }
    private void Awake()
    {       
        roomExits = GetRoomExitsComponent();
    }

    public void AddConnectedRoom(PhysicalRoom room)
    {
        connectedRooms.RemoveAll(room => room == null);
        if (!connectedRooms.Contains(room))
            connectedRooms.Add(room);
    }

    public void RemoveConnectedRoom(PhysicalRoom room) => connectedRooms.Remove(room);

    public PhysicalRoom GetBestConnectedRoom(PhysicalRoom roomToExclude = null)
    {
        int connections = 0;
        PhysicalRoom bestRoom = null;

        foreach(PhysicalRoom room in connectedRooms)
        {
            if(room != roomToExclude && room.ConnectedRoomsCount > connections)
            {
                connections = room.ConnectedRoomsCount;
                bestRoom = room;
            }
        }

        return bestRoom;
    }
    public List<RoomExit> GetRoomExitsComponent()
    {
        List<RoomExit> roomExits = new List<RoomExit>();

        foreach(Transform exit in exitsParent)
        {
            if(exit.TryGetComponent(out RoomExit roomExit))
                roomExits.Add(roomExit);
        }

        return roomExits;
    }

    public void CloseNotOccupiedExits()
    {
        foreach(RoomExit re in roomExits)
        {
            if(re)
                re.CloseIfNotOccupied();
        }
    }

    public void DestroyConnectedCorridors()
    {
        List<Corridor> corridors = GetConnectedCorridors();

        foreach(Corridor corridor in corridors)
        {
            if(corridor == null)
            {
                Debug.LogError("Corridor is null");
                continue;
            }

            corridor.DestroyElements();
        }
    }

    public List<Corridor> GetConnectedCorridors()
    {
        List<Corridor> corridors = new List<Corridor>();

        foreach (RoomExit roomExit in roomExits)
        {
            if(!roomExit)
            {
                Debug.LogError("Room exit is null");
                continue;
            }

            if(roomExit.connectedCorridor != null)
                corridors.Add(roomExit.connectedCorridor);
        }

        return corridors;
    }

    public List<RoomExit> GetOccupiedExits()
    {
        List<RoomExit> occupiedExits = new List<RoomExit>();

        foreach(RoomExit re in roomExits)
        {
            if (re != null && re.IsOccupied)
                occupiedExits.Add(re);
        }

        return occupiedExits;
    }

    public List<RoomExit> GetNotOccupiedExits()
    {
        List<RoomExit> notOccupiedExits = new List<RoomExit>();

        foreach (RoomExit re in roomExits)
        {
            if (re != null && !re.IsOccupied)
                notOccupiedExits.Add(re);
        }

        return notOccupiedExits;
    }

    public bool IsBadlyConnected()
    {
        List<RoomExit> occupiedExits = GetOccupiedExits();
        int badConnectionCount = 0;

        foreach(RoomExit re in occupiedExits)
        {
            if(re && re.IsBadlyConnected())
            {
                badConnectionCount++;
            }
        }

        return badConnectionCount == occupiedExits.Count;
    }

    public void RemoveBadConections()
    {
        List<RoomExit> occupiedExits = GetOccupiedExits();

        foreach (RoomExit re in occupiedExits)
        {
            if(re && re.IsBadlyConnected())
            {
                re.RemoveConnection();
            }
        }
    }

    /*public void RemoveBadConections2()
    {
        List<RoomExit> occupiedExits = GetOccupiedExits();

        foreach (RoomExit re in occupiedExits)
        {
            if (re && re.connectedCorridor != null && re.connectedCorridor.)
            {
                re.RemoveConnection();
            }
        }
    }*/

    private void Start()
    {
        RoomManager.Instance.AddRoom(this);
    }

    private void OnDestroy()
    {
        RoomManager.Instance.RemoveRoom(this);
    }
    /*public RoomExit GetNearestExit(Vector3 point)
    {
        float nearestDistance = Mathf.Infinity;
        RoomExit bestExit = null;

        foreach(Transform exit in exitsParent)
        {
            if (!exit)
                continue;

            float distance = Vector3.Distance(point, exit.position);

            if(distance < nearestDistance)
            {
                nearestDistance = distance;
                bestExit = exit.GetComponent<RoomExit>();
            }

        }

        return bestExit;
    }*/

    public RoomExit GetNearestAvailableExit(Vector3 point)
    {
        float nearestDistance = Mathf.Infinity;
        RoomExit bestExit = null;

        foreach (Transform exit in exitsParent)
        {
            if (!exit)
                continue;

            float distance = Vector3.Distance(point, exit.position);

            if (distance < nearestDistance && exit.TryGetComponent(out RoomExit roomExitComp) && !roomExitComp.IsOccupied)
            {
                nearestDistance = distance;
                bestExit = roomExitComp;
            }

        }

        return bestExit;
    }

    public bool HasOccupiedExit()
    {
        foreach(RoomExit roomExit in roomExits)
        {
            if(roomExit.IsOccupied)
                return true;
        }

        return false;
    }

    public Vector3 GetCenter()
    {
        return center.position;
    }

    public Bounds GetRoomBounds()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
        {
            Debug.LogWarning(
                $"Room {name} has no renderers."
            );

            return new Bounds(transform.position, Vector3.zero);
        }

        Bounds bounds = renderers[0].bounds;

        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        return bounds;
    }

    public bool IsOverlapping(PhysicalRoom otherRoom)
    {
        Debug.Log("Other room is null: " + otherRoom == null + " other room is the same: " + otherRoom == this);
        if (otherRoom == null || otherRoom == this)
            return false;

        Bounds myBounds = GetRoomBounds();
        Bounds otherBounds = otherRoom.GetRoomBounds();

        return myBounds.Intersects(otherBounds);
    }

    public void SpawnEnemies(GameObject enemy, int count)
    {
        if (enemy == null || count <= 0)
            return;

        List<GameObject> enemies = new List<GameObject>(count);
        for (int index = 0; index < count; index++)
            enemies.Add(enemy);

        SpawnEnemies(enemies);
    }

    public void SpawnEnemies(IReadOnlyList<GameObject> enemies)
    {
        if (enemies == null || enemies.Count == 0)
            return;

        List<Transform> spawns = Utility.GetTransformsInParent(enemySpawnsParent);

        int count = Mathf.Min(enemies.Count, spawns.Count);

        for (int i = 0; i < count; i++)
        {
            int randomIndex = Random.Range(0, spawns.Count);
            Transform spawn = spawns[randomIndex];
            GameObject enemy = enemies[i];

            if (enemy != null)
                Instantiate(enemy, spawn.position, spawn.rotation);

            spawns.RemoveAt(randomIndex);
        }
    }

    public void SpawnPlayer(GameObject player)
    {
        Instantiate(player, playerSpawn.position, playerSpawn.rotation);
    }

    public void SpawnTreasure()
    {
        if(!treasureTable)
        {
            return;
        }

        treasureTable.SetActive(true);
    }
        

    public void DestroyRoom()
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        /*if (connectedRooms == null)
            return;*/

        switch (roomType)
        {
            case RoomType.PlayerSpawn:
                Gizmos.color = Color.blue;
                break;

            case RoomType.Exit:
                Gizmos.color = Color.green;
                break;

            case RoomType.SafeRoom:
                Gizmos.color = Color.yellow;
                break;

            default:
                Gizmos.color = Color.red;
                break;
        }

        Gizmos.DrawCube(center.position, Vector3.one * 3);


    }

    public void SetLevelExit()
    {
        List<RoomExit> avalaibleExits = GetNotOccupiedExits();

        if(avalaibleExits == null)
        {
            Debug.LogError("Avalaible exits is null");
            return;
        }

        avalaibleExits.RemoveAll(re => !re || !re.CanSetExit());

        if (avalaibleExits.Count == 0)
        {
            Debug.LogError("No avalaible exits");
            return;
        }

        int index = Random.Range(0, avalaibleExits.Count);
        RoomExit re = avalaibleExits[index];

        re.SetExitCorridor();
    }
}

public enum RoomType
{
    Default,
    PlayerSpawn,
    Exit,
    SafeRoom
}
