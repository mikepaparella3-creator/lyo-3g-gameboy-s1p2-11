using System.Collections.Generic;
using UnityEngine;

public class PlayerInteractionZone : MonoBehaviour
{
    [SerializeField] InteractionSystem _system;

    readonly Dictionary<Interactable, int> _overlaps = new();

    void OnTriggerEnter(Collider other)
    {
        if (_system == null)
        {
            return;
        }

        Interactable interactable = other.GetComponentInParent<Interactable>();
        if (interactable == null)
        {
            return;
        }

        _overlaps.TryGetValue(interactable, out int overlapCount);
        _overlaps[interactable] = overlapCount + 1;
        RefreshTarget();
    }

    void OnTriggerExit(Collider other)
    {
        if (_system == null)
        {
            return;
        }

        Interactable interactable = other.GetComponentInParent<Interactable>();
        if (interactable == null || !_overlaps.TryGetValue(interactable, out int overlapCount))
        {
            return;
        }

        if (overlapCount <= 1)
        {
            _overlaps.Remove(interactable);
        }
        else
        {
            _overlaps[interactable] = overlapCount - 1;
        }

        RefreshTarget();
    }

    void OnDisable()
    {
        _overlaps.Clear();

        if (_system != null)
        {
            _system._target = null;
        }
    }

    void RefreshTarget()
    {
        Interactable closest = null;
        float closestDistance = float.PositiveInfinity;
        List<Interactable> destroyedTargets = null;

        foreach (Interactable interactable in _overlaps.Keys)
        {
            if (interactable == null)
            {
                destroyedTargets ??= new List<Interactable>();
                destroyedTargets.Add(interactable);
                continue;
            }

            float distance = (interactable.transform.position - transform.position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = interactable;
            }
        }

        if (destroyedTargets != null)
        {
            foreach (Interactable destroyedTarget in destroyedTargets)
            {
                _overlaps.Remove(destroyedTarget);
            }
        }

        _system._target = closest;
    }
}
