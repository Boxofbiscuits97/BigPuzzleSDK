// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

namespace BigPuzzleSDK {

    // An event that passes the number of the slot (from 1). Unity only shows its "Dynamic int" functions for a concrete class like this one.
    [System.Serializable] public class PuzzleGourdPlacedEvent : UnityEvent<int> { }

    // Must stay identical, in the same order, to the enum in the mod
    public enum PuzzleGourdPlinthSize { One, Four, Five, Six }

// One slot of the game's gourd tower, or a whole tower with 4, 5 or 6 slots (pick the Size). Open its flaps and players can
// place gourds in it (a placed gourd can't be taken back out). Starts closed.
[PuzzleInfo("HoldToOpen() / HoldSlotOpen(slot) from a hold button stay open only while it's held. Size picks a single slot or a whole 4, 5 or 6 slot tower; slots are numbered from 1.")]
[AddComponentMenu("")]   // hidden from Add Component: comes from the prefab
public class PuzzleGourdPlinth : MonoBehaviour {
    [Tooltip("How many slots: One is a single plinth; Four, Five and Six are the game's whole towers (the tower, its flaps and slots, without the game's own buttons).")]
    [SerializeField] private PuzzleGourdPlinthSize size = PuzzleGourdPlinthSize.One;

    [Tooltip("The colour of the plinth's base. White keeps the game's own colour for the size.")]
    [SerializeField] private Color baseColor = Color.white;

    [Tooltip("A gourd was placed (once for each gourd on a tower). Pick a \"Dynamic int\" function to get the slot it went in, numbered from 1.")]
    [SerializeField] private PuzzleGourdPlacedEvent onGourdPlaced;

    [Tooltip("Every slot has a gourd now (on a tower with more than one slot).")]
    [SerializeField] private UnityEvent onFull;

    // Read-only for scripts. Slots are numbered from 1.
    public bool IsOpen => false;   // any slot open
    public bool HasGourd => false;   // every slot has a gourd
    public int SlotCount => 1;
    public int GourdCount => 0;
    public bool IsSlotOpen(int slot) { return false; }
    public bool IsSlotFilled(int slot) { return false; }

    internal static int SlotsFor(PuzzleGourdPlinthSize s) { return s == PuzzleGourdPlinthSize.Four ? 4 : s == PuzzleGourdPlinthSize.Five ? 5 : s == PuzzleGourdPlinthSize.Six ? 6 : 1; }

    // Host only. Opens every slot and keeps them open until Close().
    public void Open() { }

    // Host only. For a hold button's onPressed: opens every slot while the button is held, closed again when let go.
    public void HoldToOpen() { }

    // Host only
    public void Close() { }

    // Host only. The same for one slot of a tower, numbered from 1 (use 1 for a single plinth).
    public void OpenSlot(int slot) { }
    public void HoldSlotOpen(int slot) { }
    public void CloseSlot(int slot) { }
}

}
