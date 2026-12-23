#pragma warning disable CS1591

using HarmonyLib;
using MBMScripts;
using System;

namespace SystemExtensionLib.Patches;

[HarmonyPatch(typeof(SeqObjectPoolManager), nameof(SeqObjectPoolManager.Initialize))]
internal static class SeqObjectPoolManagerPatch
{
    internal static event Action? AfterGameInitialized;

    [HarmonyPostfix]
    internal static void InitializePostfix()
    {
        AfterGameInitialized?.Invoke();
    }
}