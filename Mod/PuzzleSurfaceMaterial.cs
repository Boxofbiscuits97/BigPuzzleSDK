using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace BigPuzzleSDK {

// What a surface is made of; the order matches the Unity-side list
public enum PuzzleSurface {
    Concrete, Granite, Marble, Wood, Log, Metal, MetalGrate, Plastic, Glass,
    DrySand, WetSand, Dirt, Mud, Grass, Moss, Leaves, Detritus, Rainforest, Woodland, Saltmarsh, Silent,
}

// Runtime (mod) version of the SDK's PuzzleSurfaceMaterial: gives the colliders on this object the game's own
// physics material for the chosen surface. The game picks footsteps, the hand-slide sound and how much the
// surface blocks or reflects sound from that material, so nothing else is needed.
//
// Static scenery from the pack: every PC does it on its own, nothing is sent over the network.
// The colliders' own materials are put back when the puzzle unloads.
public class PuzzleSurfaceMaterial : MonoBehaviour {
    public PuzzleSurfaceMaterial(IntPtr ptr) : base(ptr) { }

    // Set in the Inspector; the names must match the Unity-side fields
    internal PuzzleSurface surface = PuzzleSurface.Concrete;
    internal bool includeChildren = true;
    internal bool includeTriggers = false;

    private static readonly string[] MaterialNames = {
        "audio concrete", "audio granite", "audio marble", "audio plywood", "audio wood log", "audio metal", "audio grate", "audio plastic", "audio glass",
        "audio sands dry", "audio sands wet", "audio dirt", "audio mud", "audio grass", "audio moss", "audio leaves", "audio detritus", "audio rainforest", "audio woodland", "audio saltmarsh", "audio silent",
    };

    private static readonly Dictionary<string, PhysicsMaterial> found = new Dictionary<string, PhysicsMaterial>();
    private readonly List<(Collider collider, PhysicsMaterial original)> changed = new List<(Collider, PhysicsMaterial)>();
    private bool applied;
    private float nextTry;
    private int tries;
    private const int MaxTries = 30;

    private void Update() {
        if (applied || Time.unscaledTime < nextTry) return;
        nextTry = Time.unscaledTime + 1f;
        tries++;
        try {
            string wanted = (int)surface >= 0 && (int)surface < MaterialNames.Length ? MaterialNames[(int)surface] : null;
            if (wanted == null) { applied = true; return; }
            PhysicsMaterial mat = Find(wanted);
            if (mat == null) {
                if (tries >= MaxTries) { applied = true; Plugin.log.LogWarning($"[PuzzleSurfaceMaterial] '{name}': the game's material '{wanted}' was not found."); }
                return;
            }
            applied = true;
            Collider[] all = includeChildren ? GetComponentsInChildren<Collider>(true) : GetComponents<Collider>();
            foreach (Collider c in all) {
                if (c == null || (c.isTrigger && !includeTriggers)) continue;
                changed.Add((c, c.sharedMaterial));
                c.sharedMaterial = mat;
            }
            if (changed.Count == 0) Plugin.log.LogWarning($"[PuzzleSurfaceMaterial] '{name}' has no collider to change. Add a collider, or turn on Include Children.");
        } catch (Exception ex) {
            applied = true;
            Plugin.log.LogWarning($"[PuzzleSurfaceMaterial] '{name}' failed: {ex.GetType().Name}: {ex.Message}");
        }
    }

    internal static PhysicsMaterial Find(string materialName) {
        if (found.TryGetValue(materialName, out PhysicsMaterial known) && known != null) return known;
        foreach (UnityEngine.Object o in Resources.FindObjectsOfTypeAll(Il2CppType.Of<PhysicsMaterial>())) {
            if (o == null || o.name != materialName) continue;
            PhysicsMaterial m = o.TryCast<PhysicsMaterial>();
            if (m != null) { found[materialName] = m; return m; }
        }
        return null;
    }

    // What a Game Material sounds like when walked on, or null to leave the collider on the game's default (concrete) sound.
    // Carpet, cork, foam rubber and a few others have no match among the game's footstep materials.
    private static PuzzleSurface? SurfaceFor(GameMaterialType type) {
        switch (type) {
            case GameMaterialType.Painted: case GameMaterialType.Concrete: case GameMaterialType.ConcretePoured: case GameMaterialType.ConcreteGrid:
            case GameMaterialType.ConcreteYellow: case GameMaterialType.ConcreteRed: case GameMaterialType.ConcreteBlue: case GameMaterialType.ConcreteGreen: case GameMaterialType.ConcreteWarm:
                return PuzzleSurface.Concrete;
            case GameMaterialType.Rock: return PuzzleSurface.Granite;
            case GameMaterialType.Tile: return PuzzleSurface.Marble;
            case GameMaterialType.Wood: case GameMaterialType.Plywood: return PuzzleSurface.Wood;
            case GameMaterialType.Metal: case GameMaterialType.MetalPole: case GameMaterialType.PaintedMetal: case GameMaterialType.RustyMetal: return PuzzleSurface.Metal;
            case GameMaterialType.MetalGrate: case GameMaterialType.WireMesh: case GameMaterialType.SpeakerGrille: return PuzzleSurface.MetalGrate;
            case GameMaterialType.GlassWindow: case GameMaterialType.GlassRippled: case GameMaterialType.GlassClear: case GameMaterialType.OneWayMirror: return PuzzleSurface.Glass;
            default: return null;
        }
    }

    // Called by GameMaterials.ApplyTo: a collider on (or above) a renderer that uses a Game Material takes the surface of that material,
    // unless a Surface Material component is on it or above it, which always wins.
    internal static void AutoApply(List<(Renderer renderer, GameMaterialType type)> items) {
        int set = 0;
        var done = new HashSet<int>();
        try {
            foreach (var (renderer, type) in items) {
                if (renderer == null) continue;
                PuzzleSurface? surface = SurfaceFor(type);
                if (surface == null) continue;
                if (renderer.GetComponentInParent<PuzzleSurfaceMaterial>(true) != null) continue;
                Collider c = renderer.GetComponentInParent<Collider>(true);   // the puzzle is still inactive while it is built, so inactive objects count
                if (c == null || c.isTrigger || !done.Add(c.GetInstanceID())) continue;
                PhysicsMaterial mat = Find(MaterialNames[(int)surface.Value]);
                if (mat == null) { Plugin.log.LogWarning($"[PuzzleSurfaceMaterial] The game's material '{MaterialNames[(int)surface.Value]}' was not found, so '{c.name}' keeps its own sound."); continue; }
                c.sharedMaterial = mat;
                set++;
            }
        } catch (Exception ex) {
            Plugin.log.LogWarning($"[PuzzleSurfaceMaterial] Automatic surfaces failed: {ex.GetType().Name}: {ex.Message}");
        }
    }

    private void OnDestroy() {
        try {
            foreach (var (collider, original) in changed) if (collider != null) collider.sharedMaterial = original;
        } catch (Exception) { }
        changed.Clear();
    }
}

}
