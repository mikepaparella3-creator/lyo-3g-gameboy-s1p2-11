using System;
using UnityEngine;

public static class PlayerTargetRegistry
{
    public static PlayerBrain CurrentPlayer { get; private set; }

    public static event Action<PlayerBrain> PlayerChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        CurrentPlayer = null;
        PlayerChanged = null;
    }

    public static void Register(PlayerBrain player)
    {
        if (player == null || CurrentPlayer == player)
            return;

        CurrentPlayer = player;
        PlayerChanged?.Invoke(CurrentPlayer);
    }

    public static void Unregister(PlayerBrain player)
    {
        if (CurrentPlayer != player)
            return;

        CurrentPlayer = null;
        PlayerChanged?.Invoke(null);
    }
}
