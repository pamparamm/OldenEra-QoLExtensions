using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace QoLExtensions;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
#pragma warning disable BepInEx002
public class Plugin : BasePlugin
{
    internal new static ManualLogSource Log;
    internal static PluginConfig PluginConfig;
    internal static readonly Harmony HarmonyInstance = new(MyPluginInfo.PLUGIN_GUID);
    internal static readonly Assembly ThisAssembly = Assembly.GetExecutingAssembly();

    public override void Load()
    {
        // Plugin startup logic
        Log = base.Log;
        PluginConfig = new PluginConfig(Config);

        HarmonyInstance.PatchAll(ThisAssembly);
        RegisterBehaviours();

        Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }

    private static void RegisterBehaviours()
    {
        var behaviourTypes = ThisAssembly
            .GetTypes()
            .Where(t => t.IsSubclassOf(typeof(MonoBehaviour)) && !t.IsAbstract);
        foreach (var behaviourType in behaviourTypes)
            ClassInjector.RegisterTypeInIl2Cpp(behaviourType);
    }
}