// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;

namespace BigPuzzleSDK {

// Just the scope of the game's fixed telescope, not the stand or the swivel it turns on (add those as separate
// Vanilla Objects and parent the scope under the swivel). Players step up and look through it. With Invisible Ink View
// on it is the Invisible Ink challenge's scope, whose colour filter shows invisible peg tiles; off, it is a plain
// scope (the Optical Telegraph's).
[PuzzleInfo("Search BigPuzzleSDK/Objects for \"telescope\" for the pole and swivel")]
[AddComponentMenu("")]   // hidden from Add Component: comes from the prefab
public class PuzzleTelescope : MonoBehaviour {
    [Tooltip("On: the Invisible Ink challenge's colour filter, which shows peg tiles that have Invisible Ink View on. Off: a plain telescope.")]
    [SerializeField] private bool invisibleInkView;
}

}
