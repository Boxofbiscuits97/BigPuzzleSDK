// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;

namespace BigPuzzleSDK {

// Paints Big Walk's own ground textures, reshapes the ground and plants its own trees, bushes, ferns and logs onto
// the world's terrain, inside a rectangle around this object, or (Standalone) makes a new terrain of its own there. The Inspector (and Scene view) has the paint tools; the paint is stored on
// this component and the mod applies it to the real terrain when the puzzle loads. The game's ground is left
// alone wherever nothing is painted, and everything is put back when the puzzle unloads.
[PuzzleInfo("Place above vanilla terrain to edit it. Select standalone to create a new terrain.")]
[AddComponentMenu("")]   // hidden from Add Component: comes from the prefab
public class PuzzleTerrainPatch : MonoBehaviour {
    [Tooltip("Width of the area in metres (east-west). The area starts at this object's position and extends in +X and +Z; the Scene view shows it.")]
    [SerializeField] private float sizeX = 60f;
    [Tooltip("Length of the area in metres (north-south).")]
    [SerializeField] private float sizeZ = 60f;
    [Tooltip("Remove the game's own trees and bushes inside the area, so yours replace them. Switch off to plant among them.")]
    [SerializeField] private bool clearGameTrees = true;
    [SerializeField, HideInInspector] private int paintRes = 128;
    [SerializeField, HideInInspector] private int paintLayers = 13;
    [SerializeField, HideInInspector] private string paint = "";
    [SerializeField, HideInInspector] private string baked = "";   // standalone: the finished ground map, made when the puzzle is exported
    [SerializeField, HideInInspector] private string trees = "";
    [Tooltip("Make a new terrain of its own (with its own shape) instead of reshaping the game's ground.")]
    [SerializeField] private bool standalone = false;
    [SerializeField, HideInInspector] private int baseLayer = 5;
    [SerializeField, HideInInspector] private int heightRes = 0;
    [SerializeField, HideInInspector] private string heights = "";

    public float SizeX => sizeX;
    public float SizeZ => sizeZ;
    public bool Standalone => standalone;
    public int BaseLayer => baseLayer;

    private void OnDrawGizmos() {
        Gizmos.color = standalone ? new Color(0.35f, 0.65f, 1f, 0.9f) : new Color(0.3f, 0.8f, 0.35f, 0.9f);
        Vector3 p = transform.position;
        Vector3 a = p, b = p + new Vector3(sizeX, 0f, 0f), c = p + new Vector3(sizeX, 0f, sizeZ), d = p + new Vector3(0f, 0f, sizeZ);
        Gizmos.DrawLine(a, b); Gizmos.DrawLine(b, c); Gizmos.DrawLine(c, d); Gizmos.DrawLine(d, a);
    }
}

}
