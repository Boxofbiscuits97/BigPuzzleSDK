using System;
using System.Collections.Generic;
using UnityEngine;
using WaveHarmonic.Crest.Splines;

namespace BigPuzzleSDK {

// Runtime (mod) version of the SDK's PuzzleShoreWaves: copies the game's own rolling-wave object
// (Ocean/BeachSplines/RollingWaves, which makes the waves along the vanilla coast) and gives the
// copy a new set of points, one per child of this object, so a shore you build gets the same
// breaking waves. The wave settings are the game's own; only the line they run along is new.
//
// Static scenery from the pack: every PC does it on its own, nothing is sent over the network.
// The copy is removed again when the puzzle unloads.
public class PuzzleShoreWaves : MonoBehaviour {
    public PuzzleShoreWaves(IntPtr ptr) : base(ptr) { }

    // Set in the Inspector; the names must match the Unity-side fields
    internal float width = 1f;

    private const string TemplatePath = "Ocean/BeachSplines/RollingWaves";
    private GameObject holder, copy;
    private bool built;
    private float nextTry;
    private int tries;
    private const int MaxTries = 30;

    private void Update() {
        if (built || Time.unscaledTime < nextTry) return;
        nextTry = Time.unscaledTime + 1f;
        tries++;
        try {
            GameObject template = GameObject.Find(TemplatePath);
            if (template == null) {
                if (tries >= MaxTries) { built = true; Plugin.log.LogWarning($"[PuzzleShoreWaves] '{name}': the game's wave object ({TemplatePath}) was not found."); }
                return;
            }
            built = true;
            Build(template);
        } catch (Exception ex) {
            built = true;
            Plugin.log.LogWarning($"[PuzzleShoreWaves] '{name}' failed: {ex.GetType().Name}: {ex.Message}");
        }
    }

    private void Build(GameObject template) {
        var points = new List<Vector3>();
        for (int i = 0; i < transform.childCount; i++) points.Add(transform.GetChild(i).position);
        if (points.Count < 2) {
            Plugin.log.LogWarning($"[PuzzleShoreWaves] '{name}' needs at least 2 child points (the line the waves follow), found {points.Count}.");
            return;
        }

        // Made inactive under a holder, so none of the copy's scripts start until the new points are in
        holder = new GameObject("ShoreWavesHolder");
        holder.SetActive(false);
        holder.transform.SetParent(template.transform.parent, false);
        copy = UnityEngine.Object.Instantiate(template, holder.transform);
        copy.name = "ShoreWaves (" + name + ")";
        for (int i = copy.transform.childCount - 1; i >= 0; i--)
            UnityEngine.Object.DestroyImmediate(copy.transform.GetChild(i).gameObject);

        for (int i = 0; i < points.Count; i++) {
            var go = new GameObject("SplinePoint");
            go.transform.SetParent(copy.transform, false);
            go.transform.position = new Vector3(points[i].x, 0f, points[i].z);   // the sea is at height 0
            SplinePoint sp = go.AddComponent<SplinePoint>();
            sp.RadiusMultiplier = width;
        }

        copy.transform.SetParent(template.transform.parent, true);
        holder.SetActive(true);
        Plugin.log.LogInfo($"[PuzzleShoreWaves] '{name}': {points.Count} points, width {width}, copy of {TemplatePath}.");
    }

    private void OnDestroy() {
        try {
            if (copy != null) UnityEngine.Object.Destroy(copy);
            if (holder != null) UnityEngine.Object.Destroy(holder);
        } catch (Exception) { }
    }
}

}
