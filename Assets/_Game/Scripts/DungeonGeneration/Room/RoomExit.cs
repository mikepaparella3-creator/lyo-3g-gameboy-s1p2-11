using System.Collections.Generic;
using UnityEngine;

public class RoomExit : MonoBehaviour
{
    [SerializeField] PhysicalRoom mainRoom;
    public PhysicalRoom MainRoom => mainRoom;
    [SerializeField] GameObject deadEndWall;
    [SerializeField] Vector3Int direction;
    public Vector3Int Direction => direction;
    public bool IsOccupied => connectedRoom != null; 
    public Corridor connectedCorridor = null;
    public PhysicalRoom connectedRoom = null;
    [SerializeField] LayerMask layerMask;

    public void SetOccupied(bool occupied)
    {
        //IsOccupied = occupied;
    }

    public List<Vector3> GeStraightPath(int length)
    {
        List<Vector3> results = new List<Vector3>();

        for(int l = 0; l < length; l++)
        {
            Vector3 pos = transform.position + direction * l;
            results.Add(pos);
        }

        return results;
    }

    public void CloseIfNotOccupied()
    {
        if(!deadEndWall)
        {
            Debug.LogError("No dead end wall in exit");
            return;
        }

        deadEndWall.SetActive(!IsOccupied);
    }

    public bool IsBadlyConnected()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, 0.2f, layerMask);
        return colliders.Length == 0 && IsOccupied;
    }

    public bool IsBadlyConnected2()
    {
        if (connectedCorridor == null)
            return false;

        return !connectedCorridor.IsValid();
    }

    public void RemoveConnection()
    {
        //IsOccupied = false;
        connectedCorridor.Disconnect();
        connectedCorridor = null;
    }

    public bool CanSetExit()
    {
        Vector3 rayPos = transform.position + Vector3.up * 0.5f;
        return !Physics.Raycast(rayPos, direction, 1f, layerMask);
    }

    public void EnableWall(bool value) => deadEndWall.SetActive(value);

    public void SetExitCorridor()
    {
        deadEndWall.SetActive(false);
        GameObject corridor = CorridorsDatabase.Instance.GetExitCorridor(direction, direction);
        GameObject corridorCl = Instantiate(corridor, transform.position, Quaternion.identity);
        ExitCorridor exitCorridorComp = corridorCl.GetComponent<ExitCorridor>();
        exitCorridorComp.SetExit(direction);
    }
}

public enum PathLimit
{
    X,
    Z
}