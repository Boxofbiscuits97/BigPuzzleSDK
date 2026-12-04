// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;
using UnityEngine.Events;

namespace BigPuzzleSDK {

// Which big-key plinth: the ending gate's own, or the one in the wall (Normal keys always use the usual plinth)
public enum PuzzleKeyGoalType { Normal, Wall }

// The game's key plinth: only a fully cut key fits.
[PuzzleInfo("Recommended to put a plane with an image on the front to show what tower it belongs to, like the vanilla ones.")]
[AddComponentMenu("")]   // hidden from Add Component: comes from the prefab
public class PuzzleKeyGoal : MonoBehaviour {
    [Tooltip("The type of key this goal takes: set it to match the Key Dispenser's Key Type. Normal uses the usual plinth. Big uses the ending gate's plinth or the wall one (see Goal Type).")]
    [SerializeField] private PuzzleKeyType keyType = PuzzleKeyType.Normal;

    [Tooltip("Big keys only (hidden for Normal, which always uses the usual plinth): Normal is the ending gate's plinth, Wall is the one in the wall.")]
    [SerializeField] private PuzzleKeyGoalType goalType = PuzzleKeyGoalType.Normal;

    [Tooltip("A key was put in. Host fires it.")]
    [SerializeField] private UnityEvent onKeyInserted;

    // Read-only for scripts: a key is in the goal. The same on every player's PC, late joiners and a loaded save included.
    public bool HasKey => false;
}

}
