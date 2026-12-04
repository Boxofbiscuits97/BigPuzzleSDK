// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;

namespace BigPuzzleSDK {

// What a surface is made of, as the game hears it. The order must match the mod's list.
public enum PuzzleSurface {
    Concrete, Granite, Marble, Wood, Log, Metal, MetalGrate, Plastic, Glass,
    DrySand, WetSand, Dirt, Mud, Grass, Moss, Leaves, Detritus, Rainforest, Woodland, Saltmarsh, Silent,
}

// Sets what a surface sounds like: the footsteps on it, the sound your hands make sliding along it,
// and how much it blocks or reflects other sounds. Put it on an object with a collider (or on a parent
// of objects with colliders) and pick the material. It does not change how the surface looks.
[PuzzleInfo("Sets what a surface sounds like (footsteps, hands sliding on it, how it blocks sound): pick a material for the colliders on this object.")]
[AddComponentMenu("Big Puzzle SDK/Surface Material")]
public class PuzzleSurfaceMaterial : MonoBehaviour {
    [Tooltip("What the surface is made of. Decides the footstep sounds, the hand-slide sound and how much sound it blocks.")]
    [SerializeField] private PuzzleSurface surface = PuzzleSurface.Concrete;
    [Tooltip("Also apply it to the colliders on this object's children.")]
    [SerializeField] private bool includeChildren = true;
    [Tooltip("Also apply it to trigger colliders (these are not walked on, so this is rarely needed).")]
    [SerializeField] private bool includeTriggers = false;
}

}
