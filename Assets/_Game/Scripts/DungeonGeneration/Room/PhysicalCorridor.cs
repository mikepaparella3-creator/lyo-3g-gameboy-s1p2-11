using UnityEngine;

public class DeadEndStatus : MonoBehaviour
{
    public GameObject[] deadEndWalls;

    public bool IsClosed()
    {
        foreach(GameObject deadEndWall in deadEndWalls)
        {
            if (deadEndWall && deadEndWall.activeSelf)
                return true;
        }

        return false;
    }
}
