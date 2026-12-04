using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace BigPuzzleSDK {

// Runtime (mod) version of the SDK's PuzzleReverbZone: while the listener (the local player's
// ears) is inside this object's collider(s), the room's echo is set by hand instead of measured.
//
// How the game does it: AudioDynamicReverb (on the audio listener) measures the room around the
// player with rays and turns it into four values, all 0 to 1: room size, outdoorness, reverb
// time and diffusion. A ReverbZone the listener is in overrides any of them. The game has the
// class but uses none in the world, so this drives one itself: the zone object is never woken
// (so its own start-up code can't fail), and this component tells the reverb when the listener
// enters and leaves. It's local to each PC; nothing is sent over the network.
public class PuzzleReverbZone : MonoBehaviour {
    public PuzzleReverbZone(IntPtr ptr) : base(ptr) { }

    // Set in the Inspector; the names must match the Unity-side fields
    internal bool overrideRoomSize;
    internal float roomSize;          // 0 = tiny room, 1 = huge hall
    internal bool overrideOutdoorness;
    internal float outdoorness;       // 0 = fully enclosed, 1 = open air (no echo)
    internal bool overrideReverbTime;
    internal float reverbTime;        // 0 = dead, 1 = very long tail
    internal bool overrideDiffusion;
    internal float diffusion;         // 0 = distinct echoes, 1 = smooth wash
    internal PuzzleAmbientSound ambientSound;   // a looping game ambience that plays while the listener is inside

    private Collider[] colliders;
    private ReverbZone zone;
    private AudioDynamicReverb reverb;
    private bool inside;
    private AudioPlayer soundPlayer;
    private bool soundNight;        // which version (day or night) the playing land sound is
    private bool soundWarned;
    private static int scale;       // how the game's ReverbZone stores its values: 1 (0..1) or 100 (percent); 0 = not known yet

    private void Awake() {
        colliders = GetComponents<Collider>();
        if (colliders.Length == 0) {
            Plugin.log.LogWarning($"[PuzzleReverbZone] '{name}' has no collider, so it covers nothing. Add a Box (or other) Collider sized to the room.");
            return;
        }
        foreach (Collider c in colliders) c.isTrigger = true;   // never in anyone's way
        gameObject.layer = LayerHelper.PlayerZoneLayer;              // and never in the way of a click
        Renderer r = GetComponent<Renderer>();
        if (r != null) r.enabled = false;

        // The game's zone object, kept asleep: only its values are used
        var holder = new GameObject("ReverbZoneValues");
        holder.SetActive(false);
        holder.transform.SetParent(transform, false);
        zone = holder.AddComponent<ReverbZone>();
        ApplyValues();
    }

    private void ApplyValues() {
        if (zone == null) return;
        try {
            if (scale == 0) {
                // Find out how the game stores the values: write 50, read it back
                zone._reverbTime = 50;
                float read = zone.ReverbTime;
                scale = Mathf.Abs(read - 0.5f) < 0.01f ? 100 : 1;
            }
            zone._roomSize = Stored(overrideRoomSize, roomSize);
            zone._outdoorness = Stored(overrideOutdoorness, outdoorness);
            zone._reverbTime = Stored(overrideReverbTime, reverbTime);
            zone._diffusion = Stored(overrideDiffusion, diffusion);
        } catch (Exception ex) {
            Plugin.log.LogWarning($"[PuzzleReverbZone] '{name}' could not set its values: {ex.GetType().Name}: {ex.Message}");
        }
    }

    // -1 = no override (the game measures it as usual)
    private static int Stored(bool use, float value) => use ? Mathf.RoundToInt(Mathf.Clamp01(value) * scale) : -1;

    private void Update() {
        if (zone == null) return;
        if (reverb == null) {
            foreach (UnityEngine.Object o in Resources.FindObjectsOfTypeAll(Il2CppType.Of<AudioDynamicReverb>())) {
                AudioDynamicReverb r = o.TryCast<AudioDynamicReverb>();
                if (r != null && r.gameObject.scene.IsValid() && r.isActiveAndEnabled) { reverb = r; break; }
            }
            if (reverb == null) return;
        }
        Vector3 ears = reverb.transform.position;
        bool now = false;
        foreach (Collider c in colliders)
            if (c != null && c.enabled && (c.ClosestPoint(ears) - ears).sqrMagnitude < 0.0001f) { now = true; break; }
        if (inside && soundPlayer != null) soundPlayer.transform.position = ears;   // the sound is with the listener while they are in the zone
        if (inside && AmbientSounds.HasDayNight(ambientSound) && AmbientSounds.IsNight() != soundNight) { RemoveSound(); StartSound(ears); }   // dusk or dawn
        if (now == inside) return;
        inside = now;
        if (inside) StartSound(ears); else StopSound();
        try {
            if (inside) {
                ApplyValues();   // pick up changes made while the puzzle runs
                reverb.EnterReverbZone(zone);
            } else {
                reverb.ExitReverbZone(zone);
            }
        } catch (Exception ex) {
            Plugin.log.LogWarning($"[PuzzleReverbZone] '{name}' could not {(inside ? "enter" : "leave")} the reverb zone: {ex.GetType().Name}: {ex.Message}");
        }
    }

    // The game's own looping ambience (a bed, wind or water), played at the listener while they are inside
    private void StartSound(Vector3 ears) {
        if (ambientSound == PuzzleAmbientSound.None) return;
        try {
            if (soundPlayer == null) {
                soundNight = AmbientSounds.IsNight();
                PuzzleAmbientSound which = AmbientSounds.Version(ambientSound, soundNight);
                AudioAsset asset = AmbientSounds.Find(which);
                if (asset == null) {
                    if (!soundWarned) { soundWarned = true; Plugin.log.LogWarning($"[PuzzleReverbZone] '{name}': the game's sound '{AmbientSounds.CueName(which)}' isn't loaded, so there is no ambient sound."); }
                    return;
                }
                var go = new GameObject("AmbientSound");
                go.SetActive(false);   // so the sound is set before it wakes
                go.transform.SetParent(transform, false);
                soundPlayer = go.AddComponent<AudioPlayer>();
                soundPlayer.Asset = asset;
                soundPlayer.PlayOnEnable = false;
                soundPlayer.FollowTransform = true;
                go.SetActive(true);
            }
            soundPlayer.transform.position = ears;
            soundPlayer.Play();
        } catch (Exception ex) {
            Plugin.log.LogWarning($"[PuzzleReverbZone] '{name}' could not play its ambient sound: {ex.GetType().Name}: {ex.Message}");
        }
    }

    // Takes the playing sound away (the next start makes the other version)
    private void RemoveSound() {
        try { if (soundPlayer != null) { soundPlayer.Stop(); UnityEngine.Object.Destroy(soundPlayer.gameObject); } } catch (Exception) { }
        soundPlayer = null;
    }

    private void StopSound() {
        try { if (soundPlayer != null) soundPlayer.Stop(); } catch (Exception) { }
    }

    private void OnDisable() {
        StopSound();
        if (!inside) return;
        inside = false;
        try { if (reverb != null && zone != null) reverb.ExitReverbZone(zone); } catch (Exception) { }
    }

}

// The ambient sounds a Sound Zone can play (the game's own looping ambience); the order matches the Unity-side list
public enum PuzzleAmbientSound {
    None, Wind, StrongWind, Stream, GurglingStream, TricklingWater, OceanRumble, Garden,
    ForestDay, ForestNight, RainforestDay, RainforestNight, HeathlandDay, HeathlandNight, MarshDay, MarshNight, DunesDay, DunesNight,
}

internal static class AmbientSounds {
    private static readonly string[] Cues = {
        null,
        "amb_wind_elevation_low_01_cue", "amb_wind_elevation_high_01_cue",
        "ambSpot_river_lp_cue", "ambSpot_river_gurgle_lp_cue", "ambSpot_river_trickly_int00_lp_cue",
        "amb_beach_rumble_lp_cue", "amb_garden_cue",
        "amb_woodland_eucalyptus_day_01_cue", "amb_woodland_eucalyptus_night_01_cue",
        "amb_woodland_rainforest_day_01_cue", "amb_woodland_rainforest_night_01_cue",
        "amb_heathland_day_lp_01_cue", "amb_heathland_night_lp_01_cue",
        "amb_saltmarsh_day_01_cue", "amb_saltmarsh_night_01_cue",
        "amb_coastal_dunes_day_01_cue", "amb_coastal_dunes_night_01_cue",
    };

    private static Dictionary<string, AudioAsset> byName;

    // The land sounds (forest and the rest) come as a day and a night version, one after the other in the list. What the Unity side saves is the
    // day one (a puzzle from before the night versions were hidden may hold the night one): either way the zone plays whichever suits the time.
    internal static bool HasDayNight(PuzzleAmbientSound sound) { return (int)sound >= (int)PuzzleAmbientSound.ForestDay; }

    internal static PuzzleAmbientSound Version(PuzzleAmbientSound sound, bool night) {
        if (!HasDayNight(sound)) return sound;
        int day = (int)sound & ~1;   // the day version has the even number
        return (PuzzleAmbientSound)(night ? day + 1 : day);
    }

    // Night by the game's own clock (Enviro's day / night switch)
    internal static bool IsNight() {
        try {
            Enviro.EnviroManager m = Enviro.EnviroManager.instance;
            return m != null && m.isNight;
        } catch (Exception) { return false; }
    }

    // The game's audio asset for a sound, or null if it isn't loaded
    internal static AudioAsset Find(PuzzleAmbientSound sound) {
        int i = (int)sound;
        if (i <= 0 || i >= Cues.Length) return null;
        if (byName == null) byName = new Dictionary<string, AudioAsset>();
        string cue = Cues[i];
        if (byName.TryGetValue(cue, out AudioAsset known) && known != null) return known;
        foreach (UnityEngine.Object o in Resources.FindObjectsOfTypeAll(Il2CppType.Of<AudioAsset>())) {
            if (o == null || o.name != cue) continue;
            AudioAsset a = o.TryCast<AudioAsset>();
            if (a != null) { byName[cue] = a; return a; }
        }
        return null;
    }

    internal static string CueName(PuzzleAmbientSound sound) { int i = (int)sound; return i > 0 && i < Cues.Length ? Cues[i] : null; }
}

} // namespace BigPuzzleSDK
