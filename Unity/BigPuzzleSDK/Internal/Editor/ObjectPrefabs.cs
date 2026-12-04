using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace BigPuzzleSDK.GameAssets {

// One of the game's plain objects, as a prefab to be made: only a name, a folder and numbers (no game data)
internal struct ObjectEntry {
    public string name, folder;
    public float rx, ry, rz, rw, sx, sy, sz;   // the object's own turn and size, baked into the prefab's Transform
    public bool meshCollider;
    public ObjectEntry(string name, string folder, float rx, float ry, float rz, float rw, float sx, float sy, float sz, bool meshCollider) {
        this.name = name; this.folder = folder; this.rx = rx; this.ry = ry; this.rz = rz; this.rw = rw; this.sx = sx; this.sy = sy; this.sz = sz; this.meshCollider = meshCollider;
    }
}

// Makes the prefabs of the game's plain objects (BigPuzzleSDK/Objects and friends) when the models are imported.
// A prefab only holds the object's name; the model itself is shown from your copy of the game and never saved.
// Ones that already exist are left alone.
internal static class ObjectPrefabs {
    private const string ScriptGuid = "b7a3c5d1e9f24680a1b2c3d4e5f60718";   // PuzzleVanillaObject.cs.meta

    private static string Md5(string s) {
        using (var md5 = MD5.Create()) {
            var sb = new StringBuilder();
            foreach (byte b in md5.ComputeHash(Encoding.UTF8.GetBytes(s))) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
    // A stable 60-bit file id
    private static long Fid(string s) { return Convert.ToInt64(Md5(s).Substring(0, 15), 16) + 1000; }
    private static string F(float v) { return v.ToString("R", CultureInfo.InvariantCulture); }

    internal static int Generate() {
        string root = Path.GetDirectoryName(Application.dataPath);   // the Unity project
        string sdk = Path.Combine(Application.dataPath, "BigPuzzleSDK");
        int made = 0;
        var folders = new HashSet<string>();
        try {
            foreach (ObjectEntry e in PreviewTable.ObjectEntries) {
                string dir = Path.Combine(sdk, e.folder);
                string file = Path.Combine(dir, e.name + ".prefab");
                bool exists = File.Exists(file);
                if (exists && File.ReadAllText(file).Contains("MeshRenderer:")) continue;
                EnsureFolder(sdk, e.folder, folders);
                File.WriteAllText(file, Prefab(e));   // an older prefab without the Mesh Renderer is made again (same ids, so scenes keep their links)
                if (exists) { made++; continue; }
                File.WriteAllText(file + ".meta", "fileFormatVersion: 2\nguid: " + Md5("prefab:" + e.name) + "\nPrefabImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n");
                made++;
            }
        } catch (Exception ex) {
            Debug.LogWarning("[PuzzleSDK] Could not make the Objects prefabs: " + ex.Message);
        }
        if (made > 0) {
            AssetDatabase.Refresh();
            Debug.Log("[PuzzleSDK] Made " + made + " object prefabs in BigPuzzleSDK/Objects.");
        }
        return made;
    }

    private static void EnsureFolder(string sdk, string folder, HashSet<string> done) {
        string path = sdk;
        foreach (string part in folder.Split('/')) {
            path = Path.Combine(path, part);
            if (!done.Add(path)) continue;
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            string rel = path.Substring(sdk.Length + 1).Replace('\\', '/');
            string meta = path + ".meta";
            if (!File.Exists(meta))
                File.WriteAllText(meta, "fileFormatVersion: 2\nguid: " + Md5("folder:" + rel) + "\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n");
        }
    }

    private static string Prefab(ObjectEntry e) {
        long go = Fid(e.name + ":go"), tr = Fid(e.name + ":tr"), mb = Fid(e.name + ":mb"), mc = Fid(e.name + ":mc"), mr = Fid(e.name + ":mr");
        var sb = new StringBuilder();
        sb.Append("%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n");
        sb.Append("--- !u!1 &" + go + "\nGameObject:\n  m_ObjectHideFlags: 0\n  m_CorrespondingSourceObject: {fileID: 0}\n  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n  serializedVersion: 6\n  m_Component:\n");
        sb.Append("  - component: {fileID: " + tr + "}\n  - component: {fileID: " + mb + "}\n  - component: {fileID: " + mr + "}\n");
        if (e.meshCollider) sb.Append("  - component: {fileID: " + mc + "}\n");
        sb.Append("  m_Layer: 0\n  m_Name: " + e.name + "\n  m_TagString: Untagged\n  m_Icon: {fileID: 0}\n  m_NavMeshLayer: 0\n  m_StaticEditorFlags: 0\n  m_IsActive: 1\n");
        sb.Append("--- !u!4 &" + tr + "\nTransform:\n  m_ObjectHideFlags: 0\n  m_CorrespondingSourceObject: {fileID: 0}\n  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n  m_GameObject: {fileID: " + go + "}\n  serializedVersion: 2\n");
        sb.Append("  m_LocalRotation: {x: " + F(e.rx) + ", y: " + F(e.ry) + ", z: " + F(e.rz) + ", w: " + F(e.rw) + "}\n  m_LocalPosition: {x: 0, y: 0, z: 0}\n");
        sb.Append("  m_LocalScale: {x: " + F(e.sx) + ", y: " + F(e.sy) + ", z: " + F(e.sz) + "}\n  m_ConstrainProportionsScale: 0\n  m_Children: []\n  m_Father: {fileID: 0}\n  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}\n");
        sb.Append("--- !u!114 &" + mb + "\nMonoBehaviour:\n  m_ObjectHideFlags: 0\n  m_CorrespondingSourceObject: {fileID: 0}\n  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n  m_GameObject: {fileID: " + go + "}\n  m_Enabled: 1\n  m_EditorHideFlags: 0\n");
        sb.Append("  m_Script: {fileID: 11500000, guid: " + ScriptGuid + ", type: 3}\n  m_Name: \n  m_EditorClassIdentifier: BigPuzzleSDK::BigPuzzleSDK.PuzzleVanillaObject\n  objectKind: '" + e.name.Replace("'", "''") + "'\n");
        if (e.meshCollider)
            sb.Append("--- !u!64 &" + mc + "\nMeshCollider:\n  m_ObjectHideFlags: 0\n  m_CorrespondingSourceObject: {fileID: 0}\n  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n  m_GameObject: {fileID: " + go + "}\n  m_Material: {fileID: 0}\n  m_IncludeLayers:\n    serializedVersion: 2\n    m_Bits: 0\n  m_ExcludeLayers:\n    serializedVersion: 2\n    m_Bits: 0\n  m_LayerOverridePriority: 0\n  m_IsTrigger: 0\n  m_ProvidesContacts: 0\n  m_Enabled: 1\n  serializedVersion: 5\n  m_Convex: 0\n  m_CookingOptions: 30\n  m_Mesh: {fileID: 0}\n");
        // A Mesh Renderer with no mesh and no materials: it shows nothing, and the materials the creator puts in its slots replace the game's
        sb.Append("--- !u!23 &" + mr + "\nMeshRenderer:\n  m_ObjectHideFlags: 0\n  m_CorrespondingSourceObject: {fileID: 0}\n  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n  m_GameObject: {fileID: " + go + "}\n  m_Enabled: 1\n  m_CastShadows: 1\n  m_ReceiveShadows: 1\n  m_DynamicOccludee: 1\n  m_StaticShadowCaster: 0\n  m_MotionVectors: 1\n  m_LightProbeUsage: 1\n  m_ReflectionProbeUsage: 1\n  m_RayTracingMode: 2\n  m_RayTraceProcedural: 0\n  m_RenderingLayerMask: 1\n  m_RendererPriority: 0\n  m_Materials: []\n  m_StaticBatchInfo:\n    firstSubMesh: 0\n    subMeshCount: 0\n  m_StaticBatchRoot: {fileID: 0}\n  m_ProbeAnchor: {fileID: 0}\n  m_LightProbeVolumeOverride: {fileID: 0}\n  m_ScaleInLightmap: 1\n  m_ReceiveGI: 1\n  m_PreserveUVs: 0\n  m_IgnoreNormalsForChartDetection: 0\n  m_ImportantGI: 0\n  m_StitchLightmapSeams: 1\n  m_SelectedEditorRenderState: 3\n  m_MinimumChartSize: 4\n  m_AutoUVMaxDistance: 0.5\n  m_AutoUVMaxAngle: 89\n  m_LightmapParameters: {fileID: 0}\n  m_SortingLayerID: 0\n  m_SortingLayer: 0\n  m_SortingOrder: 0\n  m_AdditionalVertexStreams: {fileID: 0}\n");
        return sb.ToString();
    }
}

}
