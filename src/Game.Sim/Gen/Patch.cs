// Another ground in a biome's floor (Content's GroundPatch), resolved for generation (BiomeRules.cs): its tile, its field, and how far across a piece of it may be. Where it lies is a function of the place alone.

using Engine;

namespace Game.Gen;

public sealed record Patch(ushort Ground, Field Where, bool Under, int Within, int Past = 0, double Thins = 0)
{
    /// <summary>How far from the middle of a neck of land between two pieces of a water the land goes, in tiles; and how far such a neck winds.</summary>
    const double Neck = 1.25, Winds = 7;

    /// <summary>True where it lies at a tile: with three more in a square of four, so that no patch of it is a tile broad anywhere, and no water a hole in the ground.</summary>
    public bool Lies(int x, int y, int seed, double harder = 0)
    {
        if (!Has(x, y, seed, harder)) return false;
        bool west = Has(x - 1, y, seed, harder), east = Has(x + 1, y, seed, harder);
        if (!west && !east) return false;
        return Has(x, y - 1, seed, harder) && (west && Has(x - 1, y - 1, seed, harder) || east && Has(x + 1, y - 1, seed, harder)) || Has(x, y + 1, seed, harder) && (west && Has(x - 1, y + 1, seed, harder) || east && Has(x + 1, y + 1, seed, harder));
    }

    /// <summary>The same on a beach, so many tiles from its water (BiomeAt.Inside): none nearer than Past, and little of it there (GroundPatch.Thins).</summary>
    public bool LiesAshore(int x, int y, int seed, int inside) => inside >= Past && Lies(x, y, seed, Thins * Num.Clamp(1 - (inside - Past) / Thinned, 0, 1));

    const double Thinned = 8;

    bool Has(int x, int y, int seed, double harder)
    {
        if (Under ? Where.At(x, y, seed) >= Where.Threshold - harder : Where.At(x, y, seed) <= Where.Threshold + harder) return false;
        if (Within == 0) return true;
        // Necks of land, one in so many tiles across and down, each winding.
        double across = x + Winds * 2 * (Noise.VNoise(x / 11.0, y / 9.0, seed ^ Parts.Necks) - 0.5), down = y + Winds * 2 * (Noise.VNoise(x / 9.0, y / 11.0, seed ^ Parts.NecksDown) - 0.5);
        return Off(across) > Neck && Off(down) > Neck;
    }

    // How far a place lies from the middle of the nearest neck.
    double Off(double at)
    {
        double in_ = at - Math.Floor(at / Within) * Within;
        return Math.Min(in_, Within - in_);
    }
}
