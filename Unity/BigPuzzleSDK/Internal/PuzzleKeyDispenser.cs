// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;
using UnityEngine.Serialization;

namespace BigPuzzleSDK {

// Which key the dispenser holds. Must match the mod's enum, in the same order.
public enum PuzzleKeyType { Normal, Big }

// What the key sits in. Must match the mod's enum, in the same order.
public enum PuzzleKeyHolder { Big, Small, Screw }

// The game's key stone: a big key held in a stone until Release() is called, then let out uncut.
[PuzzleInfo("Link a chain of 5 Key Cutters followed by a Key Goal for the Normal key type. The Big key type does not use cutters.")]
[AddComponentMenu("")]   // hidden from Add Component: comes from the prefab
public class PuzzleKeyDispenser : MonoBehaviour {
    [Tooltip("What the key is lodged in. Big: the big stone of the lookout towers. Small: the small stone of the black tower. Screw: the screw of the overflow monument, which unscrews when it releases the key.")]
    [SerializeField] private PuzzleKeyHolder holderType = PuzzleKeyHolder.Big;

    [Tooltip("Normal: the tower keys' look. It has to be cut at exactly 5 Key Cutters before it fits a Key Goal. Big: already cut, in the Key Color below.")]
    [FormerlySerializedAs("keyKind")]
    [SerializeField] private PuzzleKeyType keyType = PuzzleKeyType.Normal;

    [Tooltip("The colour of the key (Big type only).")]
    [FormerlySerializedAs("whiteKeyColor")]
    [SerializeField] private Color keyColor = Color.white;

    [Tooltip("The colour of the big stone's base (the Red Cone's red by default). Big holder only.")]
    [SerializeField] private Color baseColor = new Color(0.765f, 0.286f, 0.255f, 1f);

    [Tooltip("Big key only: the Key Goal this key belongs in (also what the save checks to see whether the key was turned in).")]
    [SerializeField] private PuzzleKeyGoal keyGoal;

    [Tooltip("Normal key only: the first Key Cutter on its way. That cutter links to the next, and so on, so every cutter gets its number (and its arrow) from this chain. Needs exactly 5 cutters.")]
    [SerializeField] private PuzzleKeyCutter firstCutter;

    // The key's way: a line from here to the first Key Cutter (the cutters draw the rest of it)
    internal PuzzleKeyCutter FirstCutter { get { return keyType == PuzzleKeyType.Normal ? firstCutter : null; } }

    // Exactly 5 cutters in a row, the last one leading to a Key Goal
    private bool ChainWorks() {
        PuzzleKeyCutter at = firstCutter;
        int count = 0;
        while (at != null && count <= 6) {
            count++;
            if (at.Next == null) return count == 5 && at.HasGoal;
            at = at.Next;
        }
        return false;
    }

    // Green: the key's way works. Red: it doesn't (not 5 cutters, or no goal at the end)
    private void OnDrawGizmos() {
        Color ok = new Color(0.2f, 0.9f, 0.3f, 0.95f), bad = new Color(1f, 0.15f, 0.15f, 0.95f);
        if (keyType == PuzzleKeyType.Normal && firstCutter != null) {
            Gizmos.color = ChainWorks() ? ok : bad;
            Gizmos.DrawLine(transform.position, firstCutter.transform.position);
        } else if (keyType == PuzzleKeyType.Big && keyGoal != null) {
            Gizmos.color = ok;
            Gizmos.DrawLine(transform.position, keyGoal.transform.position);
        }
    }

    // Host only: lets the key out of the stone (uncut)
    public void Release() { }
}

}
