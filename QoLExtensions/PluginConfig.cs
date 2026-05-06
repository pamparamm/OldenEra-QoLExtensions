using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP.UnityEngine;
using QoLExtensions.Common;

namespace QoLExtensions;

public class PluginConfig
{
    private readonly ConfigFile _config;

    public const string ObjectHightlighterSection = "QoLExtensions";

    public ConfigEntry<bool> ObjectHighlighterEnable { get; }
    public ConfigEntry<KeyCode> ObjectHighlighterKey { get; }

    public ConfigEntry<string> MapObjectNames { get; }
    public ConfigEntry<string> MapObjectPrefixes { get; }

    public PluginConfig(ConfigFile config)
    {
        _config = config;

        ObjectHighlighterEnable = _config.Bind(
            ObjectHightlighterSection,
            "Enable",
            true,
            "Enable Alternative Object Highlighter");
        ObjectHighlighterKey = _config.Bind(
            ObjectHightlighterSection,
            "Keybind",
            KeyCode.RightAlt,
            "Key that activates Alternative Object Highlighter"
        );

        MapObjectNames = _config.Bind(
            ObjectHightlighterSection,
            "MapObjectNames",
            ConfigUtils.DefaultValueKey,
            $"MapObject IDs to highlight. Uses '{ConfigUtils.Separator}' as a separator between each ID. " +
            $"Value '{ConfigUtils.DefaultValueKey}' highlights every weekly object (aside from Storage and Barracks variations)");
        MapObjectPrefixes = _config.Bind(
            ObjectHightlighterSection,
            "MapObjectPrefixes",
            ConfigUtils.DefaultValueKey,
            $"MapObject ID prefixes to highlight. Uses '{ConfigUtils.Separator}' as a separator between each prefix. " +
            $"Value '{ConfigUtils.DefaultValueKey}' highlights every variant of Storage and Barracks");
    }
}