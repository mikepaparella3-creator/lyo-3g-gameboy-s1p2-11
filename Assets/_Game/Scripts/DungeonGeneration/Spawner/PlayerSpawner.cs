using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] GameObject player;

    public void Spawn()
    {
        List<PhysicalRoom> playerSpawnRooms = RoomManager.Instance.GetRoomsByType(RoomType.PlayerSpawn);

        if(playerSpawnRooms.Count == 0)
        {
            Debug.LogError("No player spawn rooms");
            return;
        }

        else if(playerSpawnRooms.Count > 1)
        {
            Debug.LogWarning("There is more than 1 room for player spawn");
        }

        PhysicalRoom spawnRoom = playerSpawnRooms[0];
        spawnRoom.SpawnPlayer(player);
    }
}
