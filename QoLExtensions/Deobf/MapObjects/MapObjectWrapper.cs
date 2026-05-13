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
        .bvml;

    public MapObjectConfigHolder ConfigHolder => Instance
        .bvmo;

    public MapObjectRenderer Renderer => Behaviour
        .bvmn;

    public Map Map => Instance.bvmv;

    public string Name => Instance.bvna.name;

    public void Rotate(MapObjectDirection direction) =>
        Instance.omv((byte)direction);
}