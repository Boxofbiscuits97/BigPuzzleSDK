// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;
using System.Collections.Generic;

namespace BigPuzzleSDK {

    // Must stay identical, in the same order, to the enum in the mod
    public enum PuzzlePegRackSize { Normal, SemiWide, Wide }

// Puts the peg tiles you list onto this rack, each in its own slot, lined up exactly like the game's racks.
// Put it on the rack object (one of the PegtileRack objects) and choose the size that matches that object.
// The tiles are filled in order, left to right, top row first. In the editor, press Snap Tiles to see them in place.
[PuzzleInfo("Holds the peg tiles in its list on this rack, lined up exactly like the game's racks. Choose the size that matches the rack object (Normal 9 slots, Semi Wide 12, Wide 36).")]
[AddComponentMenu("")]   // hidden from Add Component
public class PuzzlePegRack : MonoBehaviour {
    [Tooltip("Which rack this object is: Normal has 3 x 3 slots, Semi Wide 4 x 3, Wide 9 x 4.")]
    [SerializeField] private PuzzlePegRackSize size = PuzzlePegRackSize.Normal;

    [Tooltip("The tiles to hold, in slot order: left to right, top row first. Drag peg tiles from the scene into this list.")]
    [SerializeField] private List<PuzzlePegTile> tiles = new List<PuzzlePegTile>();

    // The slots (must match the mod): each is a position and a lean on the rack's own axes, x right, y up, z out of the front
    private static readonly float[] RowHeight   = { 1.349f, 0.837f, 0.345f };
    private static readonly float[] RowDepth    = { -0.115f, -0.302f, -0.510f };
    private static readonly float[] RowLean     = { 33.9f, 30.0f, 32.8f };
    private static readonly float[] WideHeight  = { 1.856f, 1.344f, 0.839f, 0.345f };
    private static readonly float[] WideDepth   = { 0.064f, -0.109f, -0.303f, -0.510f };
    private static readonly float[] WideLean    = { 19.0f, 32.3f, 29.9f, 32.8f };

    internal static int Columns(PuzzlePegRackSize s) { return s == PuzzlePegRackSize.Wide ? 9 : s == PuzzlePegRackSize.SemiWide ? 4 : 3; }
    internal static int Rows(PuzzlePegRackSize s) { return s == PuzzlePegRackSize.Wide ? 4 : 3; }
    internal static int Slots(PuzzlePegRackSize s) { return Columns(s) * Rows(s); }

    // Where slot i is, in this rack's object space (the PegtileRack objects carry a 90 degree turn)
    internal static void SlotPose(PuzzlePegRackSize s, int i, out Vector3 position, out Quaternion rotation) {
        int cols = Columns(s);
        int col = i % cols, row = i / cols;
        float spacing = s == PuzzlePegRackSize.Normal ? 0.5f : 0.48f;
        float x = (col - (cols - 1) * 0.5f) * spacing;
        bool wide = s == PuzzlePegRackSize.Wide;
        float y = (wide ? WideHeight : RowHeight)[row];
        float z = (wide ? WideDepth : RowDepth)[row];
        float lean = (wide ? WideLean : RowLean)[row];
        Quaternion toObject = Quaternion.Euler(90f, 0f, 0f);
        position = toObject * new Vector3(x, y, z);
        rotation = toObject * Quaternion.Euler(lean, 0f, 0f);
    }

    // Read-only for scripts
    public int SlotCount => Slots(size);
}

#if UNITY_EDITOR
[UnityEditor.CustomEditor(typeof(PuzzlePegRack))]
internal class PuzzlePegRackEditor : UnityEditor.Editor {
    public override void OnInspectorGUI() {
        PuzzleChecks.DrawInfo((Component)target);
        UnityEditor.EditorGUI.BeginChangeCheck();
        DrawDefaultInspector();
        bool changed = UnityEditor.EditorGUI.EndChangeCheck();
        var rack = (PuzzlePegRack)target;
        var so = new UnityEditor.SerializedObject(rack);
        var sizeProp = so.FindProperty("size");
        var list = so.FindProperty("tiles");
        var size = (PuzzlePegRackSize)sizeProp.enumValueIndex;
        int slots = PuzzlePegRack.Slots(size);

        UnityEditor.EditorGUILayout.HelpBox($"{list.arraySize} of {slots} slots filled.", UnityEditor.MessageType.Info);
        if (list.arraySize > slots)
            UnityEditor.EditorGUILayout.HelpBox($"The list has {list.arraySize - slots} more tile(s) than this rack has slots; the extra tiles stay where they are.", UnityEditor.MessageType.Warning);
        for (int i = 0; i < list.arraySize; i++) {
            if (list.GetArrayElementAtIndex(i).objectReferenceValue == null) {
                UnityEditor.EditorGUILayout.HelpBox("An empty entry in the list leaves its slot empty.", UnityEditor.MessageType.Warning);
                break;
            }
        }
        if (GUILayout.Button("Snap Tiles To Rack") || changed) Snap(rack, slots, size, list);
        PuzzleChecks.DrawHelpBoxes(rack);
    }

    private static void Snap(PuzzlePegRack rack, int slots, PuzzlePegRackSize size, UnityEditor.SerializedProperty list) {
        for (int i = 0; i < list.arraySize && i < slots; i++) {
            var tile = list.GetArrayElementAtIndex(i).objectReferenceValue as PuzzlePegTile;
            if (tile == null) continue;
            Vector3 p; Quaternion q;
            PuzzlePegRack.SlotPose(size, i, out p, out q);
            UnityEditor.Undo.RecordObject(tile.transform, "Snap peg tile to rack");
            tile.transform.position = rack.transform.TransformPoint(p);
            tile.transform.rotation = rack.transform.rotation * q;
        }
    }
}
#endif

}
