using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Attributes;
using Mirror;
using UnityEngine;

namespace BigPuzzleSDK {

// Runtime (mod) version of the SDK's PuzzlePlayerPicker: the host picks a player and everyone sees their colours on the
// three lights. The pick travels as the player's id (a SyncedString), so it reaches every PC and late joiners.
public class PuzzlePlayerPicker : MonoBehaviour {
    public PuzzlePlayerPicker(IntPtr ptr) : base(ptr) { }

    // The three flaps of the built-in sign (found in SetupPicker): head, body, feet from top to bottom
    private readonly SplitFlapGlyph[] glyphs = new SplitFlapGlyph[3];
    private bool built;

    // Set in the Inspector (filled in by the loader); the names must match the Unity-side fields
    private List<PuzzleNoItemsGate> gates = new List<PuzzleNoItemsGate>();
    private bool rerollIfDisconnected = true;
    private PuzzleEvent onPlayerChanged;
    private PuzzleEvent onPlayerDisconnected;

    private readonly SyncedString selectedId = new SyncedString("picked player");
    private readonly List<string> candidates = new List<string>();   // host only; empty = anyone online
    private string shown = "";
    private float nextWatch;

    public bool HasSelection => !string.IsNullOrEmpty(selectedId.Value);

    public PuzzlePlayer SelectedPlayer {
        [HideFromIl2Cpp]
        get { return Find(selectedId.Value); }
    }

    private static PuzzlePlayer Find(string id) {
        if (string.IsNullOrEmpty(id)) return null;
        foreach (PuzzlePlayer p in PlayerRoster.View) if (p.id == id) return p;
        return null;
    }

    // The game's sign from the ending gate: the yellow split-flap frame with three flaps that flip to show colour circles.
    // It is the game's own sign, copied whole, so the flipping and its sound come with it.
    private const string LightPath = "LandmarksNonChallenge/GoodbyeGate/Positioner/BasicTurnstile PlayerSpecific/Spot Light";
    private const string FramePath = "LandmarksNonChallenge/GoodbyeGate/Positioner/BasicTurnstile PlayerSpecific/MasterSequenceSplitFlap3Slot";

    // Called by the loader. Always builds the whole sign here; nothing needs to be set up in the Inspector.
    // The sign stands upright (head on top), faces the picker's forward (blue) axis and is centred on the picker.
    internal void SetupPicker() {
        if (built) return;
        built = true;
        GameObject frameT = Templates.Find(FramePath);
        if (frameT == null) { Plugin.log.LogWarning($"[PuzzlePlayerPicker] '{name}': the game's sign wasn't found, so there is no display."); return; }
        Vector3 templateScale = frameT.transform.lossyScale;

        GameObject frame = Templates.Clone(frameT, transform);
        frame.name = "PlayerSign";
        frame.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        Vector3 ps = transform.lossyScale;
        frame.transform.localScale = new Vector3(
            Mathf.Approximately(ps.x, 0f) ? templateScale.x : templateScale.x / ps.x,
            Mathf.Approximately(ps.y, 0f) ? templateScale.y : templateScale.y / ps.y,
            Mathf.Approximately(ps.z, 0f) ? templateScale.z : templateScale.z / ps.z);
        frame.transform.localPosition = new Vector3(0f, 0.5f * frame.transform.localScale.y, 0f);   // the game's frame hangs off to one side
        frame.SetActive(true);
        foreach (Transform t in frame.GetComponentsInChildren<Transform>(true)) t.gameObject.SetActive(true);
        // The game switches off the renderers of signs the player is far from, and the copy inherits that: switch them back on for good
        foreach (Component rc in frame.GetComponentsInChildren(Il2CppType.Of<Renderer>(), true)) {
            Renderer rr = rc != null ? rc.TryCast<Renderer>() : null;
            if (rr != null) rr.enabled = true;
        }

        foreach (Component c in frame.GetComponentsInChildren(Il2CppType.Of<SplitFlapGlyph>(), true)) {
            SplitFlapGlyph g = c != null ? c.TryCast<SplitFlapGlyph>() : null;
            if (g == null) continue;
            string n = g.gameObject.name;
            int slot = n == "SplitFlapGlyph" ? 0 : n == "SplitFlapGlyph (1)" ? 1 : n == "SplitFlapGlyph (2)" ? 2 : -1;
            if (slot >= 0) glyphs[slot] = g;   // turned upright, slot 0 is on top
        }
        // The game lights each flap with a small spot light just in front of it: that is what makes the circles glow and shine
        GameObject lightT = Templates.Find(LightPath);
        if (lightT != null) {
            for (int i = 0; i < 3; i++) {
                GameObject lamp = Templates.Clone(lightT, transform);
                lamp.name = "PlayerLight" + (i + 1);
                foreach (Component lc in lamp.GetComponentsInChildren(Il2CppType.Of<HouseLight>(), true)) {
                    if (lc != null) UnityEngine.Object.Destroy(lc);   // the game's culling for its own lights
                }
                lamp.transform.localPosition = new Vector3(0f, (0.5f - 0.5f * i) * frame.transform.localScale.y, 0.08f * frame.transform.localScale.z);
                lamp.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                lamp.SetActive(true);
                Light light = lamp.GetComponent<Light>();
                if (light != null) light.enabled = true;
            }
        }
        Renderer placeholder = GetComponent<Renderer>();
        if (placeholder != null) placeholder.enabled = false;
        Refresh();
    }

    private void Start() {
        selectedId.Changed += _ => Refresh();
        Refresh();
    }

    // ---- Host only ----
    public void PickRandomPlayer() {
        if (!PuzzleSDK.IsHost) return;
        var pool = new List<PuzzlePlayer>();
        foreach (PuzzlePlayer p in PlayerRoster.View) {
            if (!p.isOnline) continue;
            if (candidates.Count == 0 || candidates.Contains(p.id)) pool.Add(p);
        }
        if (pool.Count == 0) { Plugin.log.LogWarning($"[PuzzlePlayerPicker] '{name}': nobody to pick from."); Change(""); return; }
        Change(pool[UnityEngine.Random.Range(0, pool.Count)].id);
    }

    [HideFromIl2Cpp] public void Pick(PuzzlePlayer player) { if (PuzzleSDK.IsHost && player != null) Change(player.id); }
    public void ClearPick() { if (PuzzleSDK.IsHost) Change(""); }

    [HideFromIl2Cpp]
    public void SetCandidates(IEnumerable<PuzzlePlayer> players) {
        if (!PuzzleSDK.IsHost) return;
        candidates.Clear();
        if (players != null) foreach (PuzzlePlayer p in players) if (p != null && !candidates.Contains(p.id)) candidates.Add(p.id);
    }
    public void ClearCandidates() { if (PuzzleSDK.IsHost) candidates.Clear(); }

    private void Change(string id) {
        selectedId.Set(id);
        ApplyGates();
        Refresh();
        if (onPlayerChanged != null) onPlayerChanged.Invoke();
    }

    private void ApplyGates() {
        PuzzlePlayer who = Find(selectedId.Value);
        foreach (PuzzleNoItemsGate gate in gates) if (gate != null) gate.AllowOnly(who);
    }

    // The picked player left: tell the puzzle, then pick again or clear
    private void Update() {
        if (!PuzzleSDK.IsHost || Time.unscaledTime < nextWatch) return;
        nextWatch = Time.unscaledTime + 0.5f;
        if (!HasSelection) return;
        PuzzlePlayer who = Find(selectedId.Value);
        if (who != null && who.isOnline) return;
        if (onPlayerDisconnected != null) onPlayerDisconnected.Invoke();
        if (rerollIfDisconnected) PickRandomPlayer(); else Change("");
    }

    // ---- Every PC: the three lights ----
    private void Refresh() {
        PuzzlePlayer who = Find(selectedId.Value);
        shown = selectedId.Value;
        Show(0, who != null ? (Color?)who.colorHead : null);
        Show(1, who != null ? (Color?)who.colorBody : null);
        Show(2, who != null ? (Color?)who.colorFeet : null);
    }

    // The game's colour number for a colour: the one with that colour, or a new one added to the game's list (the flaps only know numbers)
    private static int LookFor(Color color) {
        try {
            NetworkIdentity me = NetworkClient.localPlayer;
            PlayerCharacter pc = me != null ? me.GetComponent<PlayerCharacter>() : null;
            PlayerLookSet set = pc != null && pc.looks != null ? pc.looks.lookSet : null;
            return set != null ? PuzzlePaintSwatch.PaletteId(set, color, false) : -1;
        } catch (Exception ex) { PlayerRoster.Warn("pickerlook", $"[PuzzlePlayerPicker] could not find a colour number: {ex.GetType().Name}: {ex.Message}"); return -1; }
    }

    // Flips a flap to the colour circle of this colour (blank when nobody is picked)
    private void Show(int slot, Color? color) {
        SplitFlapGlyph g = glyphs[slot];
        if (g == null) return;
        int look = color.HasValue ? LookFor(color.Value) : -1;
        try {
            g.SetAimColor(look >= 0 ? new Il2CppSystem.Nullable<int>(look) : new Il2CppSystem.Nullable<int>());
        } catch (Exception ex) { PlayerRoster.Warn("pickerflap", $"[PuzzlePlayerPicker] could not flip a flap: {ex.GetType().Name}: {ex.Message}"); }
    }
}

}
