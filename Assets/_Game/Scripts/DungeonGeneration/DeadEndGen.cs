using System.Collections;
using UnityEngine;

public class DeadEndGen : MonoBehaviour
{
    [SerializeField] GameObject wall;
    [SerializeField] Transform checkPos;
    [SerializeField] float checkRadius = 0.5f;
    [SerializeField] float checkDelay = 1;
    [SerializeField] LayerMask detectionMask;

    IEnumerator Start()
    {
        wall.SetActive(false);

        yield return new WaitForSecondsRealtime(checkDelay);

        TryGen();
    }

    void TryGen()
    {
        wall.SetActive(!IsOverlapping());
    }

    bool IsOverlapping()
    {
        Collider[] colliders = Physics.OverlapSphere(
            checkPos.position,
            checkRadius,
            detectionMask,
            QueryTriggerInteraction.Collide
        );

        foreach (Collider col in colliders)
        {
            // Ignora i collider appartenenti a questo oggetto
            if (col.transform.IsChildOf(transform))
                continue;

            return true;
        }

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        if (checkPos == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(checkPos.position, checkRadius);
    }
}
