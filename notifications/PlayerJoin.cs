using HarmonyLib;
using CinnamonMenu.Notifications;
using UnityEngine;

namespace CinnamonMenu.Patches
{
    [HarmonyPatch(typeof(NetworkSystem), "PlayerJoined")]
    public class JoinPatch : MonoBehaviour
    {
        private static void Prefix(NetPlayer netPlayer)
        {
            if (netPlayer == null || netPlayer.IsLocal)
                return;

            NotifiLib.SendNotification("<color=grey>[</color><color=green>JOIN</color><color=grey>] </color><color=white>Name: " + netPlayer.NickName + "</color>");
        }
    }
}

