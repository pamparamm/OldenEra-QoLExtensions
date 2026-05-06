using HarmonyLib;
using Hex;
using QoLExtensions.ObjectHighlighter.Behaviours;

// ReSharper disable InconsistentNaming

namespace QoLExtensions.ObjectHighlighter.Patches;

[HarmonyPatch(typeof(BhWorldCamera))]
public class WorldCameraPatch
{
    [HarmonyPatch(nameof(BhWorldCamera.Awake))]
    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    private static void Awake(BhWorldCamera __instance)
    {
        __instance.gameObject.AddComponent<ObjectHighlighterController>();
    }
}