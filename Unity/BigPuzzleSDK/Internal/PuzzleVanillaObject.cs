// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;

namespace BigPuzzleSDK {

// One of the game's plain scenery objects (a wall, a rock, a table...). Only the name is saved: the
// game's own model is shown in the editor from your copy of the game, and in the game the real object is used.
[PuzzleInfo("A plain object from the game's world. It has no behaviour of its own. The game's model is only shown here in the editor, it is never saved into your puzzle.")]
[AddComponentMenu("")]   // hidden from Add Component: comes from the prefabs in Objects
public class PuzzleVanillaObject : MonoBehaviour {
    [HideInInspector]
    [SerializeField] private string objectKind;
}

}
