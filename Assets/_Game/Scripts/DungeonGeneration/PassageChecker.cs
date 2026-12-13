using UnityEngine;

public class PassageChecker : MonoBehaviour
{
    [SerializeField] Transform center;
    public Vector3[] directions;
    public float rayDistance;
    [SerializeField] LayerMask layerMask;

    public bool IsPassageFree()
    {
        foreach(Vector3 direction in directions)
        {
            if(Physics.Raycast(center.position, direction, rayDistance, layerMask))
            {
                return false;
            }
        }

        return true;
    }
}
