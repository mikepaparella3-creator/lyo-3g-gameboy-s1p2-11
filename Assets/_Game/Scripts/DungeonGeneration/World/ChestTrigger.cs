using System.Collections.Generic;
using UnityEngine;

public class ChestTrigger : Interactable
{
    [SerializeField] Chest chest;
    [SerializeField] GameObject key;

    readonly HashSet<Collider> playerColliders = new();
    PlayerBrain playerInRange;

    void Awake()
    {
        SetKeyVisible(false);
    }

    public override void Interact()
    {
        if (chest == null || chest.IsOpen ||
            playerColliders.Count == 0 || playerInRange == null)
            return;

        if (chest.Open(playerInRange.transform.position))
            SetKeyVisible(false);
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerBrain player = other.transform.root.GetComponentInChildren<PlayerBrain>(true);
        if (player == null)
            return;

        playerInRange = player;
        playerColliders.Add(other);
        SetKeyVisible(chest != null && !chest.IsOpen);
    }

    void OnTriggerExit(Collider other)
    {
        if (!playerColliders.Remove(other))
            return;

        if (playerColliders.Count == 0)
        {
            playerInRange = null;
            SetKeyVisible(false);
        }
    }

    void OnDisable()
    {
        playerColliders.Clear();
        playerInRange = null;
        SetKeyVisible(false);
    }

    void SetKeyVisible(bool visible)
    {
        if (key != null)
            key.SetActive(visible);
    }
}
