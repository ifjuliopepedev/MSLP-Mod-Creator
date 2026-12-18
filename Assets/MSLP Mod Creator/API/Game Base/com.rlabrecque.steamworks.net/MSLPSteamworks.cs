using Steamworks;
using UnityEngine;

public class MSLPSteamworks : MonoBehaviour
{
    public static MSLPSteamworks Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }
    public void UnlockAchievement(string id)
    {
        if (!SteamManager.Initialized) return;

        SteamUserStats.SetAchievement(id);
        SteamUserStats.StoreStats();
    }
}