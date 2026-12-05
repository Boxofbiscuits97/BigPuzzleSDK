// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;

namespace BigPuzzleSDK {

// The game's fixed radio: hold its microphone button to talk on the radio channel, heard by walkie-talkies in range.
[PuzzleInfo("A stationary radio with a microphone button. Hold the button to talk on the game's radio channel, heard by walkie-talkies in range.")]
[AddComponentMenu("")]   // hidden from Add Component: comes from the prefab
public class PuzzleRadioStation : MonoBehaviour {
    [Tooltip("The colour of the radio's wooden case and its microphone. The default brown is the game's own radio.")]
    [SerializeField] private Color color = new Color(0.365f, 0.275f, 0.204f, 1f);
}

}
