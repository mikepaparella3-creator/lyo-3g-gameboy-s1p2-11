using UnityEngine;
using Unity.Cinemachine;

public class CinemachineManager : MonoBehaviour
{
    [SerializeField] CinemachineCamera cinemachineCamera;
    public static CinemachineManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void SetTarget(Transform target)
    {
        cinemachineCamera.Follow = target;
    }
}
