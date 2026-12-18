using System.Collections.Generic;
using UnityEngine;

// slippery area - size the box over the part of the map, the hammer and pot use this friction inside it
// 0 = ice, 0.15 = really slippery, 1 = normal rock
[RequireComponent(typeof(BoxCollider))]
public class SlipperyZone : MonoBehaviour
{
    [Range(0f, 1f)] public float friction = 0.15f;

    static readonly List<SlipperyZone> zones = new List<SlipperyZone>();
    BoxCollider box;

    void Reset() { GetComponent<BoxCollider>().isTrigger = true; }
    void OnEnable() { box = GetComponent<BoxCollider>(); box.isTrigger = true; zones.Add(this); }
    void OnDisable() { zones.Remove(this); }

    public static SlipperyZone At(Vector3 p)
    {
        foreach (var z in zones) if (z && z.box && z.box.bounds.Contains(p)) return z;
        return null;
    }

    void OnDrawGizmos()
    {
        var b = GetComponent<BoxCollider>(); if (!b) return;
        Gizmos.color = new Color(0.4f, 0.8f, 1f, 0.25f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(b.center, b.size);
    }
}
