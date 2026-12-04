using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace BigPuzzleSDK {

    // Must stay identical, in the same order, to the enum in the Unity SDK
    public enum PuzzlePegRackSize { Normal, SemiWide, Wide }

    // Runtime (mod) version of the SDK's PuzzlePegRack: puts the listed peg tiles in the slots of the game's peg rack.
    // The slot spots were measured from the game's own racks (tiles resting in them). Each tile spawns where its placeholder
    // sits, so moving the placeholders before they wake lines the real tiles up. If the rack object has no collider yet, the game's
    // collision mesh for this size is added so the tiles have something to rest on.
    public class PuzzlePegRack : MonoBehaviour {
        public PuzzlePegRack(IntPtr ptr) : base(ptr) { }

        // Set in the Inspector (filled in by the loader); the names must match the Unity-side fields
        internal PuzzlePegRackSize size;
        internal List<PuzzlePegTile> tiles = new List<PuzzlePegTile>();

        // Must match the Unity side
        private static readonly float[] RowHeight  = { 1.349f, 0.837f, 0.345f };
        private static readonly float[] RowDepth   = { -0.115f, -0.302f, -0.510f };
        private static readonly float[] RowLean    = { 33.9f, 30.0f, 32.8f };
        private static readonly float[] WideHeight = { 1.856f, 1.344f, 0.839f, 0.345f };
        private static readonly float[] WideDepth  = { 0.064f, -0.109f, -0.303f, -0.510f };
        private static readonly float[] WideLean   = { 19.0f, 32.3f, 29.9f, 32.8f };

        private static int Columns(PuzzlePegRackSize s) { return s == PuzzlePegRackSize.Wide ? 9 : s == PuzzlePegRackSize.SemiWide ? 4 : 3; }

        // The game's collision mesh for each size (the lowest detail version of the rack mesh)
        private static string CollisionMesh(PuzzlePegRackSize s) {
            return s == PuzzlePegRackSize.Wide ? "PegtileRack_wide_LOD1" : s == PuzzlePegRackSize.SemiWide ? "PegtileRack_semiwide_meshCol" : "PegtileRack_LOD2";
        }

        // Called by the loader while the puzzle is still inactive: before any tile wakes
        internal void SetupRack() {
            var log = Plugin.log;
            try {
                int cols = Columns(size);
                int slots = cols * (size == PuzzlePegRackSize.Wide ? 4 : 3);
                float spacing = size == PuzzlePegRackSize.Normal ? 0.5f : 0.48f;
                bool wide = size == PuzzlePegRackSize.Wide;
                Quaternion toObject = Quaternion.Euler(90f, 0f, 0f);
                int placed = 0;
                for (int i = 0; i < tiles.Count; i++) {
                    PuzzlePegTile tile = tiles[i];
                    if (tile == null) continue;
                    if (i >= slots) { log.LogWarning($"[PuzzlePegRack] '{name}': tile '{tile.name}' is entry {i + 1} but this rack has {slots} slots; it was left where it is."); continue; }
                    int col = i % cols, row = i / cols;
                    float x = (col - (cols - 1) * 0.5f) * spacing;
                    float y = (wide ? WideHeight : RowHeight)[row];
                    float z = (wide ? WideDepth : RowDepth)[row];
                    float lean = (wide ? WideLean : RowLean)[row];
                    tile.transform.position = transform.TransformPoint(toObject * new Vector3(x, y, z));
                    tile.transform.rotation = transform.rotation * toObject * Quaternion.Euler(lean, 0f, 0f);
                    placed++;
                }
                AddCollider();
                log.LogInfo($"[PuzzlePegRack] '{name}': {placed} of {slots} slots filled ({size}).");
            } catch (Exception ex) {
                log.LogWarning($"[PuzzlePegRack] '{name}': could not set up the rack: {ex.GetType().Name}: {ex.Message}");
            }
        }

        // The game's racks hold their tiles on sloped shelves (each a slab plus a thin lip) in front of a
        // stepped back plate; these are separate box colliders on top of the collision mesh. The numbers are
        // copied from the game's own racks, so the tiles rest on them the same way.
        private void AddShelves() {
            bool wide = size == PuzzlePegRackSize.Wide;
            float shelfWidth = size == PuzzlePegRackSize.Normal ? 1.618f : size == PuzzlePegRackSize.SemiWide ? 2.04f : 4.44f;
            float backWidth = size == PuzzlePegRackSize.Normal ? 1.661f : size == PuzzlePegRackSize.SemiWide ? 2.04f : 4.44f;
            Quaternion toObject = Quaternion.Euler(90f, 0f, 0f);
            int shelves = wide ? 4 : 3;
            for (int i = 0; i < shelves; i++) {
                var shelf = NewPart("rackcollider " + i, toObject * new Vector3(0f, 0.5f * i, 0.2f * i), toObject * Quaternion.Euler(30f, 0f, 0f));
                AddBox(shelf, new Vector3(0.002f, 0.084f, -0.475f), new Vector3(shelfWidth, 0.581f, 0.125f));
                AddBox(shelf, new Vector3(0.002f, -0.201f, -0.576f), new Vector3(shelfWidth, 0.013f, 0.114f));
            }
            var back = NewPart("backcollider", Vector3.zero, toObject);
            AddBox(back, new Vector3(0.001f, 0.674f, 0.099f), new Vector3(backWidth, 1.359f, 0.202f));
            AddBox(back, new Vector3(0.001f, 0.401f, -0.100f), new Vector3(backWidth, 0.812f, 0.202f));
            AddBox(back, new Vector3(0.001f, 0.157f, -0.311f), new Vector3(backWidth, 0.324f, 0.219f));
            if (wide) AddBox(back, new Vector3(0.001f, 1.038f, 0.300f), new Vector3(backWidth, 2.086f, 0.202f));
        }

        private GameObject NewPart(string partName, Vector3 localPosition, Quaternion localRotation) {
            var part = new GameObject(partName);
            part.transform.SetParent(transform, false);
            part.layer = gameObject.layer;
            part.transform.localPosition = localPosition;
            part.transform.localRotation = localRotation;
            return part;
        }

        private static void AddBox(GameObject part, Vector3 center, Vector3 boxSize) {
            var box = part.AddComponent<BoxCollider>();
            box.center = center;
            box.size = boxSize;
        }

        private void AddCollider() {
            AddShelves();
            if (GetComponent<Collider>() != null) return;
            string wanted = CollisionMesh(size);
            Mesh found = null;
            foreach (UnityEngine.Object obj in Resources.FindObjectsOfTypeAll(Il2CppType.Of<Mesh>())) {
                Mesh m = obj != null ? obj.TryCast<Mesh>() : null;
                if (m != null && m.name == wanted) { found = m; break; }
            }
            if (found == null) { Plugin.log.LogWarning($"[PuzzlePegRack] '{name}': the game's '{wanted}' mesh wasn't found, so the rack has no collider; add one yourself."); return; }
            var collider = gameObject.AddComponent<MeshCollider>();
            collider.sharedMesh = found;
        }
    }
}
