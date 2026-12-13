using UnityEngine;

public class InteractionSystem : MonoBehaviour
{
    [HideInInspector] public Interactable _target;
    public void Interact()
    {
        if (_target != null)
        {
            _target.Interact();
        }
    }
}
