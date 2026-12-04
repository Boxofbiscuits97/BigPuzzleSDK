// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;

namespace BigPuzzleSDK {

public enum PuzzlePaintSwatchTile { Plain, Cracked1, Cracked2, Cracked3, Cracked4, Cracked5, Cracked6, Cracked7, Cracked8, Cracked9, Cracked10, Cracked11, Cracked12, Cracked13, Cracked14, Cracked15, Cracked16, Cracked17, Cracked18, Cracked19, Cracked20, Cracked21 }

// One of the game's colour swatches, on its own. Click it while holding a brush to dip the brush in its colour.
// Use a Vanilla Item with Item Type Paintbrush for the brush. Put several together (and a board behind them) to make a paint station.
[PuzzleInfo("One colour swatch. Click it while holding a paintbrush to change the brush's colour. The tile sticks out along this object's up (green) arrow, so turn it to stand it on a board or wall.")]
[AddComponentMenu("")]   // hidden from Add Component: comes from the prefab

public class PuzzlePaintSwatch : MonoBehaviour {
    [Tooltip("The swatch's colour. It starts as one of the game's own colours.")]
    [SerializeField] private Color color = new Color(1f, 0.638f, 0f, 1f);

    [Tooltip("A shiny colour, like the game's reward swatches. Off gives a plain matt colour.")]
    [SerializeField] private bool shiny = true;

    [Tooltip("The tile's shape. Plain is a simple bevelled tile; the Cracked ones are the game's own tiles, each with its own chips and cracks.")]
    [SerializeField] private PuzzlePaintSwatchTile tile = PuzzlePaintSwatchTile.Plain;

    private void OnDrawGizmos() {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = color;
        if (tile == PuzzlePaintSwatchTile.Plain) Gizmos.DrawCube(new Vector3(0f, 0.1f, 0f), new Vector3(0.462f, 0.26f, 0.462f));
    }
}

}
