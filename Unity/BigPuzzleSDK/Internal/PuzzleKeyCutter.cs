// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;

namespace BigPuzzleSDK {

// One of the towers' cutting stations. A key placed in it is cut once.
[PuzzleInfo("Point to the next Key Cutter or the Key Goal. You should have exactly 5 Key Cutters pointing to one Key Goal.")]
[AddComponentMenu("")]   // hidden from Add Component: comes from the prefab
public class PuzzleKeyCutter : MonoBehaviour {
    [Tooltip("The colour of the station's body (the red tower's red by default).")]
    [SerializeField] private Color baseColor = new Color(0.765f, 0.286f, 0.255f, 1f);

    [Tooltip("The cutter after this one on the key's way. Leave empty on the last cutter and set Key Goal instead.")]
    [SerializeField] private PuzzleKeyCutter nextCutter;

    [Tooltip("The last cutter only: the Key Goal the key goes to next (its arrow points there).")]
    [SerializeField] private PuzzleKeyGoal keyGoal;

    internal PuzzleKeyCutter Next { get { return nextCutter; } }
    internal bool HasGoal { get { return keyGoal != null; } }

    // A normal key is cut at exactly 5 cutters in a row, so the line from the 5th goes to the Key Goal. Green means the line is right, red
    // that it goes to a goal early or on to a sixth cutter (or past it). Cutters no dispenser leads to stay yellow.
    private void OnDrawGizmos() {
        var yellow = new Color(1f, 0.8f, 0.1f, 0.9f);
        Gizmos.color = yellow;
        Transform to = nextCutter != null ? nextCutter.transform : (keyGoal != null ? keyGoal.transform : null);
        if (to == null) return;
        int place = PlaceInChain();   // 1 = the first cutter
        if (place > 0) {
            bool toGoal = nextCutter == null;
            bool wrong = toGoal ? place != 5 : place >= 5;
            Gizmos.color = wrong ? new Color(1f, 0.15f, 0.15f, 0.95f) : new Color(0.2f, 0.9f, 0.3f, 0.95f);
        }
        Gizmos.DrawLine(transform.position, to.position);
    }

    // How far along a key's way this cutter is (counting from a dispenser's first cutter), or 0 if no dispenser leads here
    private int PlaceInChain() {
        foreach (PuzzleKeyDispenser d in Object.FindObjectsByType<PuzzleKeyDispenser>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)) {
            PuzzleKeyCutter at = d.FirstCutter;
            for (int i = 1; at != null && i <= 50; i++, at = at.Next) if (at == this) return i;
        }
        return 0;
    }
}

}
