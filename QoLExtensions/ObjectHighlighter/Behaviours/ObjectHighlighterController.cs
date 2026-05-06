using System.Collections.Generic;
using System.Linq;
using BepInEx.Unity.IL2CPP.UnityEngine;
using QoLExtensions.Common;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace QoLExtensions.ObjectHighlighter.Behaviours;

public class ObjectHighlighterController : MonoBehaviour
{
    public const string BehaviourName = nameof(ObjectHighlighterController);

    private Scene _scene;
    private readonly KeyState _highlightState = new();

    private void Awake()
    {
        Plugin.Log.LogInfo($"{BehaviourName} initialized");

        _scene = gameObject.scene;
    }

    private void Update()
    {
        if (!Plugin.PluginConfig.ObjectHighlighterEnable.Value)
            return;

        HandleInput();
        if (_highlightState.JustPressed)
        {
            Plugin.Log.LogInfo($"{BehaviourName}: Highlight on");
            foreach (var renderer in GetRenderers())
                renderer.sortingLayerID = 420839103;
        }

        if (_highlightState.JustReleased)
        {
            Plugin.Log.LogInfo($"{BehaviourName}: Highlight off");
            foreach (var renderer in GetRenderers())
                renderer.sortingLayerID = 0;
        }
    }

    private void OnDestroy()
    {
        Plugin.Log.LogInfo($"{BehaviourName} destroyed");
    }

    private void HandleInput() =>
        _highlightState.SwitchState(Input.GetKeyInt(Plugin.PluginConfig.ObjectHighlighterKey.Value));

    private List<Renderer> GetRenderers()
    {
        var result = new List<Renderer>();
        var roots = _scene
            .GetRootGameObjects()
            .Where(o => o.name.Contains("Section Root:"))
            .ToArray();

        var nameSet = ConfigUtils.StringToArray(
                Plugin.PluginConfig.MapObjectNames.Value,
                MapObjects.WeeklyObjectNames)
            .ToHashSet();
        var prefixSet = ConfigUtils.StringToArray(
                Plugin.PluginConfig.MapObjectPrefixes.Value,
                MapObjects.WeeklyObjectPrefixes)
            .ToHashSet();

        foreach (var root in roots)
        {
            for (var i = 0; i < root.transform.childCount; i++)
            {
                var mapObject = root.transform.GetChild(i).gameObject;
                var mapObjectName = mapObject.name;
                var mapObjectPrefix = mapObject.name.Split('_')[0];

                if (nameSet.Contains(mapObjectName) ||
                    prefixSet.Contains(mapObjectPrefix))
                {
                    var renderers = mapObject.GetComponentsInChildren<Renderer>().ToArray();
                    result.AddRange(renderers);
                }
            }
        }

        return result;
    }
}