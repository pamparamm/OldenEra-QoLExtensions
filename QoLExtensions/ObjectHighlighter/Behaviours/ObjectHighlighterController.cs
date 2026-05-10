using BepInEx.Unity.IL2CPP.UnityEngine;
using Hex;
using QoLExtensions.Common;
using QoLExtensions.Deobf.MapObjects;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace QoLExtensions.ObjectHighlighter.Behaviours;

public class ObjectHighlighterController : MonoBehaviour
{
    public const string BehaviourName = nameof(ObjectHighlighterController);

    private Scene _scene;
    private BhWorldCamera _camera;

    private readonly KeyState _highlightState = new();

    private void Awake()
    {
        Plugin.Log.LogInfo($"{BehaviourName} initialized");

        _scene = gameObject.scene;
        _camera = gameObject.GetComponent<BhWorldCamera>();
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
                MapObjectConsts.WeeklyObjectNames)
            .ToHashSet();
        var prefixSet = ConfigUtils.StringToArray(
                Plugin.PluginConfig.MapObjectPrefixes.Value,
                MapObjectConsts.WeeklyObjectPrefixes)
            .ToHashSet();

        foreach (var root in roots)
        {
            for (var i = 0; i < root.transform.childCount; i++)
            {
                var mapObjectRoot = root.transform.GetChild(i).gameObject;
                var mapObject = MapObjectWrapper.FromMapObjectRoot(mapObjectRoot);

                if (mapObject == null)
                    continue;

                var mapObjectPrefix = mapObject.Name.Split('_')[0];

                if (nameSet.Contains(mapObject.Name) ||
                    prefixSet.Contains(mapObjectPrefix))
                {
                    var renderers = mapObject.Renderer.field_Private_List_1_Renderer_0.ToArray();
                    result.AddRange(renderers);
                }
            }
        }

        return result;
    }
}