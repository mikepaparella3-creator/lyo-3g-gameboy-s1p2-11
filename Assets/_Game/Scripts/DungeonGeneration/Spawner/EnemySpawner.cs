using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Nombre d'ennemis par salle")]
    [Min(0)]
    public int minPerRoom, maxPerRoom;

    [Header("Types d'ennemis")]
    [SerializeField] GameObject _meleeEnemy;
    [SerializeField] GameObject _rangedEnemy;
    [SerializeField, Range(0f, 1f)] float _rangedEnemyChance = 0.35f;

    public void StartSpawn()
    {
        FirstSpawn();
    }

    void FirstSpawn()
    {
        if (_meleeEnemy == null && _rangedEnemy == null)
        {
            Debug.LogError("EnemySpawner : aucun prefab d'ennemi n'est assigné.", this);
            return;
        }

        List<PhysicalRoom> rooms = RoomManager.Instance.GetRoomsByType(RoomType.Default);

        Debug.Log("Enemy room count: " + rooms.Count);
        foreach (PhysicalRoom room in rooms)
        {
            int count = GetEnemyCount();
            List<GameObject> enemiesToSpawn = new List<GameObject>(count);

            for (int index = 0; index < count; index++)
            {
                GameObject enemyPrefab = GetRandomEnemyPrefab();
                if (enemyPrefab != null)
                    enemiesToSpawn.Add(enemyPrefab);
            }

            room.SpawnEnemies(enemiesToSpawn);
        }
    }

    GameObject GetRandomEnemyPrefab()
    {
        if (_meleeEnemy == null)
            return _rangedEnemy;

        if (_rangedEnemy == null)
            return _meleeEnemy;

        return Random.value < _rangedEnemyChance
            ? _rangedEnemy
            : _meleeEnemy;
    }

    int GetEnemyCount()
    {
        return Random.Range(minPerRoom, maxPerRoom + 1);
    }

    void OnValidate()
    {
        minPerRoom = Mathf.Max(0, minPerRoom);
        maxPerRoom = Mathf.Max(minPerRoom, maxPerRoom);
    }
}
