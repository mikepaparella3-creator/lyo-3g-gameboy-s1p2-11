using System.Collections.Generic;
using UnityEngine;

public class Utility
{
    public static Vector3Int Vector3ToInt(Vector3 vector)
    {
        Vector3Int result = new Vector3Int((int)vector.x, (int)vector.y, (int)vector.z);
        return result;
    }

    public static Vector3Int Vector3ToIntRounded(Vector3 vector)
    {
        Vector3Int result = new Vector3Int(Mathf.RoundToInt(vector.x), Mathf.RoundToInt(vector.y), Mathf.RoundToInt(vector.z));
        return result;
    }

    public static void DestroyGameObjects(List<GameObject> gameObjects)
    {
        if (gameObjects == null) return;

        foreach (GameObject obj in gameObjects)
        {
            if (obj != null)
                UnityEngine.Object.Destroy(obj);
        }

        gameObjects.Clear();
    }

    public static bool GetProbability(float prob)
    {
        float p = Random.Range(0f, 1f);
        return p < prob;
    }

    public static List<Transform> GetTransformsInParent(Transform parent)
    {
        List<Transform> transforms = new List<Transform>();

        if (parent == null)
            return transforms;

        foreach (Transform child in parent)
        {
            if (child != null)
                transforms.Add(child);
        }

        return transforms;
    }
}

