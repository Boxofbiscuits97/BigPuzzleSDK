// The game's cracked swatch tiles: each is one submesh of the salon wall's combined mesh, cut back out like the other slices.
// (Made from the game's own numbers: the submesh each tile uses, and the matrix that takes its points back to the tile's own space.)
namespace BigPuzzleSDK.GameAssets {

internal static partial class PreviewTable {
    internal static Slice[] AllSlices {
        get { return System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Concat(Slices, SwatchSlices)); }
    }

    internal static readonly Slice[] SwatchSlices = {
        new Slice("SalonSwatchTile0", "Combined Mesh (root: scene) 9", 8997, 50, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -394.66373f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -64.40002f }),
        new Slice("SalonSwatchTile1", "Combined Mesh (root: scene) 9", 8997, 46, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -394.11374f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -64.40002f }),
        new Slice("SalonSwatchTile2", "Combined Mesh (root: scene) 9", 8997, 42, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -393.56372f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -64.40002f }),
        new Slice("SalonSwatchTile3", "Combined Mesh (root: scene) 9", 8997, 38, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -393.01373f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -64.40002f }),
        new Slice("SalonSwatchTile4", "Combined Mesh (root: scene) 9", 8997, 35, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -392.4637f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -64.40002f }),
        new Slice("SalonSwatchTile5", "Combined Mesh (root: scene) 9", 8997, 32, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -391.91373f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -64.40002f }),
        new Slice("SalonSwatchTile6", "Combined Mesh (root: scene) 9", 8997, 29, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -391.36374f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -64.40002f }),
        new Slice("SalonSwatchTile7", "Combined Mesh (root: scene) 9", 8997, 49, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -394.66373f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -63.85002f }),
        new Slice("SalonSwatchTile8", "Combined Mesh (root: scene) 9", 8997, 45, 1, new float[] { -0.34318376f, 0.000116441195f, 0.9392686f, 394.1059f, -0.93926835f, 1.7881393e-07f, -0.34318367f, -191.86386f, -4.0296352e-05f, -1f, 0.0001092469f, 63.895824f }),
        new Slice("SalonSwatchTile9", "Combined Mesh (root: scene) 9", 8997, 41, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -393.56372f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -63.85002f }),
        new Slice("SalonSwatchTile10", "Combined Mesh (root: scene) 9", 8997, 37, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -393.01373f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -63.85002f }),
        new Slice("SalonSwatchTile11", "Combined Mesh (root: scene) 9", 8997, 34, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -392.4637f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -63.85002f }),
        new Slice("SalonSwatchTile12", "Combined Mesh (root: scene) 9", 8997, 31, 1, new float[] { 0.00010731439f, -1f, -0.00029788224f, 63.725643f, -0.9392686f, 1.4305115e-06f, -0.3431831f, -191.8637f, 0.3431831f, 0.00031661987f, -0.9392686f, -391.93356f }),
        new Slice("SalonSwatchTile13", "Combined Mesh (root: scene) 9", 8997, 28, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -391.36374f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -63.85002f }),
        new Slice("SalonSwatchTile14", "Combined Mesh (root: scene) 9", 8997, 48, 1, new float[] { -0.3431836f, 0.00017658474f, 0.9392684f, 394.6521f, -0.9392684f, -4.7683716e-07f, -0.3431836f, -191.86378f, -6.0264672e-05f, -1f, 0.00016598335f, 63.36976f }),
        new Slice("SalonSwatchTile15", "Combined Mesh (root: scene) 9", 8997, 44, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -394.11374f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -63.30002f }),
        new Slice("SalonSwatchTile16", "Combined Mesh (root: scene) 9", 8997, 40, 1, new float[] { 0.34318155f, 7.75502e-05f, -0.9392692f, -393.56857f, -0.9392692f, 5.9604645e-08f, -0.34318155f, -191.86296f, -2.6557791e-05f, 1f, 7.286096e-05f, -63.269466f }),
        new Slice("SalonSwatchTile17", "Combined Mesh (root: scene) 9", 8997, 36, 1, new float[] { 0.0001332882f, 1f, -0.00036784227f, -63.453968f, -0.9392691f, -1.1920929e-06f, -0.34318197f, -191.86305f, -0.343182f, 0.0003913641f, 0.939269f, 392.9888f }),
        new Slice("SalonSwatchTile18", "Combined Mesh (root: scene) 9", 8997, 33, 1, new float[] { 8.6525455e-05f, -1f, -0.00024011561f, 63.19962f, -0.9392688f, 1.0728836e-06f, -0.34318247f, -191.8634f, 0.34318244f, 0.0002552867f, -0.9392688f, -392.47968f }),
        new Slice("SalonSwatchTile19", "Combined Mesh (root: scene) 9", 8997, 30, 1, new float[] { 0.3431813f, 0f, -0.93926924f, -391.91373f, -0.9392692f, -1.1920929e-07f, -0.34318128f, -191.86284f, -1.1196962e-07f, 0.99999994f, -4.09104e-08f, -63.30002f }),
        new Slice("SalonSwatchTile20", "Combined Mesh (root: scene) 9", 8997, 27, 1, new float[] { 0.00013282418f, 1f, -0.00036744066f, -63.453167f, -0.9392687f, -1.3113022e-06f, -0.3431828f, -191.8634f, -0.34318277f, 0.00039073825f, 0.9392687f, 391.33868f }),
    };

    internal static Template FindSwatch(string label) {
        foreach (Template t in SwatchTemplates) if (t.label == label) return t;
        return null;
    }

    internal static readonly Template[] SwatchTemplates = {
        new Template("PuzzlePaintSwatch Tile0", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile0", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile1", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile1", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile2", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile2", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile3", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile3", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile4", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile4", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile5", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile5", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile6", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile6", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile7", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile7", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile8", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile8", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile9", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile9", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile10", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile10", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile11", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile11", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile12", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile12", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile13", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile13", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile14", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile14", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile15", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile15", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile16", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile16", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile17", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile17", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile18", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile18", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile19", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile19", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
        new Template("PuzzlePaintSwatch Tile20", new V3(1f, 1f, 1f), new Part[] { new Part("SalonSwatchTile20", 0, new V3(0f, 0f, 0f), new Q(0f, 0f, 0f, 1f), new V3(1f, 1f, 1f), new[] { Kind.Tinted }) }),
    };
}

}
