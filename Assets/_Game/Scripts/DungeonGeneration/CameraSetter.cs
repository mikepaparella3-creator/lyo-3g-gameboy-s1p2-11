using UnityEngine;

public class CameraSetter : MonoBehaviour
{
    [SerializeField] Transform playerTransform;
    private void Start()
    {
        CinemachineManager.Instance.SetTarget(playerTransform);
    }
}
