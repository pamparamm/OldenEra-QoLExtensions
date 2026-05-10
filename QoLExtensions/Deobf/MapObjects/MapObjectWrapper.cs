using Hex.Map;
using UnityEngine;

namespace QoLExtensions.Deobf.MapObjects;

public class MapObjectWrapper
{
    public MapObjectBehaviour Behaviour { get; }

    public MapObjectWrapper(MapObjectBehaviour behaviour)
    {
        Behaviour = behaviour;
    }

    public static MapObjectWrapper FromMapObjectRoot(GameObject mapObjectRoot)
    {
        if (mapObjectRoot.transform.childCount == 0)
            return null;

        var mapObjectChild = mapObjectRoot.transform.GetChild(0);
        var mapObjectBehaviour = mapObjectChild.gameObject.GetComponent<MapObjectBehaviour>();
        return mapObjectBehaviour != null
            ? new MapObjectWrapper(mapObjectBehaviour)
            : null;
    }

    public MapObjectInstance Instance => Behaviour
        .prop_ObjectPublicObInbvByInSiLi1MaLiUnique_0;

    public MapObjectConfigHolder ConfigHolder => Instance
        .prop_ObjectPublicObbvGaSpObBoLi1ReMeUnique_0;

    public MapObjectRenderer Renderer => Behaviour
        .prop_ObjectPublicGabsLi1ReMabsLi1InUnique_0;

    public Map Map => Instance.prop_Map_0;

    public string Name => Instance.prop_GameObject_0.name;

    public void Rotate(MapObjectDirection direction) =>
        Instance.Method_Public_Void_Byte_Boolean_0((byte)direction);
}