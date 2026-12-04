// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

namespace BigPuzzleSDK {

// Chooses a random player and shows their three colours (head, body, feet) on three lights.
[PuzzleInfo("Picks a random player and shows their head, body and feet colours on three lights. Use it to decide who may go through a Gate: add the Gate(s) below and only the picked player can use them. Call PickRandomPlayer() to choose (again). By default anyone online can be picked; a script can narrow that with SetCandidates(). If the picked player leaves the game it picks someone else (or clears the pick, see Re-Pick If Disconnected). Host only.")]
[AddComponentMenu("")]   // hidden from Add Component: comes from the prefab
public class PuzzlePlayerPicker : MonoBehaviour {
    [Tooltip("Gates that only the picked player may use. Each is set to allow just them whenever the pick changes (and anyone while nobody is picked).")]
    [SerializeField] private List<PuzzleNoItemsGate> gates = new List<PuzzleNoItemsGate>();

    [Tooltip("On: if the picked player leaves the game, someone else is picked. Off: the pick is cleared instead.")]
    [SerializeField] private bool rerollIfDisconnected = true;

    [Tooltip("The picked player changed (including picking again, re-picking after a disconnect, or clearing). Host fires it. Read SelectedPlayer in a script to see who.")]
    [SerializeField] private UnityEvent onPlayerChanged;

    [Tooltip("The picked player left the game. Fires before anyone is re-picked, whether or not Re-Pick If Disconnected is on.")]
    [SerializeField] private UnityEvent onPlayerDisconnected;

    // Read-only for scripts: the picked player, or null (the same on every PC)
    public PuzzlePlayer SelectedPlayer => null;
    public bool HasSelection => false;

    // Host only. Picks a random player from the candidates (anyone online when there are none) and shows their colours.
    public void PickRandomPlayer() { }
    // Host only. Picks this player (they need not be a candidate).
    public void Pick(PuzzlePlayer player) { }
    // Host only. Nobody is picked: the lights go dark and the gates let anyone through.
    public void ClearPick() { }
    // Host only. Who PickRandomPlayer chooses from. Empty (or null) means anyone online.
    public void SetCandidates(IEnumerable<PuzzlePlayer> players) { }
    public void ClearCandidates() { }
}

}
