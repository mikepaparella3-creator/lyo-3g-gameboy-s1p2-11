using UnityEngine;

public class ExitTrigger : MonoBehaviour
{
    bool _triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (_triggered)
            return;

        PlayerBrain player = other.GetComponentInParent<PlayerBrain>();
        if (player == null)
            player = other.transform.root.GetComponentInChildren<PlayerBrain>(true);

        if (player == null)
            return;

        _triggered = true;
        player.SetGameplayLocked(true);
        LevelManager.CompleteLevel();
    }
}
