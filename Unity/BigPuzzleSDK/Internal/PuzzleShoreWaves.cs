// Inspector fields here are read by the BigPuzzleSDK mod in-game, not by this script
#pragma warning disable 0414

using UnityEngine;

namespace BigPuzzleSDK {

// Makes breaking waves along a shore you build, like the ones on the game's own beaches. Add child
// objects to this one and put them along the water's edge, in order; the waves run along that line
// and break towards the land. The sea is at height 0, so the height of the points does not matter.
[PuzzleInfo("Breaking waves along a shore: put child objects along the water's edge, in order, and the game's own shore waves follow that line.")]
// (prototype: shown in Add Component for now)
public class PuzzleShoreWaves : MonoBehaviour {
    [Tooltip("How wide the band of waves is along the shore. 1 matches most of the game's own beaches.")]
    [Range(0.2f, 2f)]
    [SerializeField] private float width = 1f;

    private void OnDrawGizmos() {
        Gizmos.color = new Color(0.2f, 0.7f, 1f, 0.9f);
        for (int i = 0; i < transform.childCount; i++) {
            Vector3 p = transform.GetChild(i).position;
            Gizmos.DrawSphere(p, 0.5f);
            if (i > 0) Gizmos.DrawLine(transform.GetChild(i - 1).position, p);
        }
    }
}

}
