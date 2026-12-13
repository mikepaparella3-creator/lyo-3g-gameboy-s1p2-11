using System.Collections.Generic;
using UnityEngine;

public class CorridorManager : MonoBehaviour
{
    public List<Corridor> corridors = new List<Corridor>();
    public static CorridorManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void AddCorridor(Corridor corridor)
    {
        corridors.RemoveAll(c => c == null);

        if (!corridors.Contains(corridor))
            corridors.Add(corridor);
    }

    public void RemoveCorridor(Corridor corridor) => corridors.Remove(corridor);

    public void DestroyInvalidCorridors()
    {
        foreach(Corridor corridor in corridors)
        {
            if (corridor != null && !corridor.HasConnectedExits())
            {
                corridor.Disconnect();
            }
        }
    }
}
