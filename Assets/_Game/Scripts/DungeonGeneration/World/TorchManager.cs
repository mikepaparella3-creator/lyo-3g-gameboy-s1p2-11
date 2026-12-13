using UnityEngine;

public class TorchManager : MonoBehaviour
{
    public GameObject[] torchs;

    public void Enable(bool value)
    {
        foreach(GameObject torch in torchs)
        {
            if (torch)
                torch.SetActive(value);
        }
    }
}
