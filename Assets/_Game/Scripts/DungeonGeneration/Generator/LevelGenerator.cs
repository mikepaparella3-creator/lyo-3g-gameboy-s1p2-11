using System.Collections;
using UnityEngine;
using NaughtyAttributes;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] bool debugSeed;
    [SerializeField, ShowIf("debugSeed")] int seed;
    [SerializeField] SRPGenerator roomGenerator;
    [SerializeField] CorridorGenManager corridorGenManager;
    [SerializeField] InacessibleRoomsCleaner inacessibleRoomsCleaner;
    [SerializeField] RoomInitializer roomInitializer;
    [SerializeField] EnemySpawner enemySpawn;
    [SerializeField] PlayerSpawner playerSpawner;

    private void Awake()
    {
        if (!debugSeed)
            seed = LevelManager.EnsureSeed();

        Random.InitState(seed);
    }

    private void Start()
    {
        LevelManager.BeginGeneration();
        StartCoroutine(Generate());
    }

    IEnumerator Generate()
    {
        roomGenerator.Generate();
        yield return new WaitForSecondsRealtime(2);
        corridorGenManager.ConnectRooms();
        yield return new WaitForSecondsRealtime(1);
        inacessibleRoomsCleaner.Clean();
        yield return new WaitForSecondsRealtime(0.5f);
        RoomManager.Instance.CloseAllNotOccupiedExits();
        roomInitializer.Init();
        enemySpawn.StartSpawn();
        playerSpawner.Spawn();
        LevelManager.FinishGeneration();
    }
}
