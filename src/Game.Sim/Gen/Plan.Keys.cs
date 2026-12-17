// The plan's key places (Plan.cs is the hub; decision 0054): fixed when the world is made, at bearings round the centre
// the seed chooses (engine guide §8.8 [model]), before the first area's other structures, which keep clear of them.
//
// Each key place of the tables stands so many times round the edge of its zone, at least so far apart, from a
// generator of its own (the seed, "keys", the structure's name): up to KeyTries bearings are drawn for each, then the
// bearings round the turn from the last drawn, KeyStep apart, and the first that fits is taken; if none does, the plan
// is refused with a sentence (it never is for the game's tables: a test says so). Its stamp is turned to face out (a quarter turn so many times, by the axis nearest the
// bearing) and set with its outer door KeyDoorPast tiles past the zone's edge, in the band beyond, on the bearing.
// It fits if it keeps from the start room, the chambers and the passages as the first area's sites do, and the
// clearing before its inner door is ground of the first area (Clearing.cs). Its way out runs from its outer door, a few
// steps out, then on the bearing to Beyond tiles past where the bearing first meets ground plots plan (and is on it
// there too), three tiles wide: the one way that cuts a band (Ways.cs). Its inner door is joined to the cave with the sites' doors.

using Engine;

namespace Game.Gen;

public sealed partial class Plan
{
    /// <summary>How many bearings a key place is drawn, the first that fits taken; then those round the turn from the last drawn.</summary>
    public const int KeyTries = 32;

    /// <summary>How many units of a bearing apart the bearings round the turn are tried, when none drawn fits.</summary>
    public const int KeyStep = Bearing.Turn / 512;

    /// <summary>How many tiles past its zone's edge a key place's outer door stands, in the band beyond: far enough that its seal is in the band too.</summary>
    public const int KeyDoorPast = 4;

    /// <summary>How wide a key place's way out is.</summary>
    public const int KeyWayWidth = 3;

    // Places the key places of the tables, in their order. Every one is placed: round the whole turn, a bearing that
    // fits is found, or the plan is refused with a sentence.
    void PlaceKeys(List<Laid> placed, List<Key> keys, IReadOnlyList<Chamber> chambers, IReadOnlyList<Passage> passages)
    {
        int parts = Hash.Mix(Seed, Parts.Keys);
        for (int k = 0; k < Structures.Keys.Count; k++)
        {
            KeyRule key = Structures.Keys[k];
            var random = new Mulberry32(Hash.Bits(parts, Hash.Text(key.Kind.Structure), k));
            var bearings = new List<int>();
            bool InZone(int x, int y)
            {
                BiomeAt at = Map.At(x, y);
                return at.Zone == key.Zone && !at.Closing;
            }
            bool Fits(int bearing)
            {
                if (bearings.Any(b => Math.Min((b - bearing) & (Bearing.Turn - 1), (bearing - b) & (Bearing.Turn - 1)) < key.ApartUnits)) return false;
                if (KeyAt(k, key, bearing) is not { } made) return false;
                Laid laid = made.Laid;
                (int ix, int iy) = made.Inner.Out(DoorStep);
                if (!Clearing.Fit(made.Inner, InZone) || NearStart(ix, iy, SitesFromStart)) return false;
                if (!SiteFits(-1, laid.X, laid.Y, laid.Width, laid.Height, chambers, passages, placed)) return false;
                placed.Add(laid);
                keys.Add(made);
                bearings.Add(bearing);
                return true;
            }
            for (int n = 0; n < key.Kind.Count; n++)
            {
                int drawn = 0;
                bool fits = false;
                for (int t = 0; t < KeyTries && !fits; t++) fits = Fits(drawn = random.Below(Bearing.Turn));
                for (int t = 1; t < Bearing.Turn / KeyStep && !fits; t++) fits = Fits((drawn + t * KeyStep) & (Bearing.Turn - 1));
                if (!fits)
                    throw new InvalidOperationException($"The key place '{key.Kind.Structure}' stands {key.Kind.Count} times round the zone '{key.Kind.Zone}', but no bearing round it fits number {n + 1}.");
            }
        }
    }

    // A key place at a bearing: its stamp turned to face out, set with its outer door past the zone's edge, and its way out.
    Key? KeyAt(int place, KeyRule key, int bearing)
    {
        StructureRule rule = Structures.All[key.Structure];
        ZoneRule zone = Rules.Zones[key.Zone];
        // The axis nearest the bearing: east, south, west, north; written facing north, a quarter turn clockwise for each.
        int axis = ((bearing + Bearing.Eighth) / Bearing.Quarter) & 3;
        (int dx, int dy) = axis switch { 0 => (1, 0), 1 => (0, 1), 2 => (-1, 0), _ => (0, -1) };
        string[] letters = Forms.Stamp.Turned(rule.Kind.Rows, (axis + 1) & 3);
        (int ox, int oy, _, _) = Door.In(letters).Single(d => d.Dx == dx && d.Dy == dy);
        (int px, int py) = Bearing.Point(bearing, zone.Outer + KeyDoorPast);
        int x = px - ox, y = py - oy;
        // Laid in the biome of the zone at its hall: the tile its inner door opens onto.
        (int ix, int iy, int idx, int idy) = Door.In(letters).Single(d => d.Dx == -dx && d.Dy == -dy);
        int biome = Map.At(x + ix - idx * DoorStep, y + iy - idy * DoorStep).Biome;
        var laid = new Laid(rule, letters, x, y, biome, Rules.Biomes[biome], Seed);
        Door outer = laid.Doors.Single(d => d.Dx == dx && d.Dy == dy), inner = laid.Doors.Single(d => d.Dx == -dx && d.Dy == -dy);

        // The way out: on the bearing to Beyond tiles past where it first meets ground plots plan.
        for (int r = zone.Outer; r < zone.Outer + 4 * Plots.Size; r++)
        {
            (int gx, int gy) = Bearing.Point(bearing, r);
            if (!Plot.Ground(this, gx, gy)) continue;
            (int ex, int ey) = Bearing.Point(bearing, r + key.Kind.Beyond);
            if (!Plot.Ground(this, ex, ey)) continue;
            (int sx, int sy) = outer.Out(DoorStep);
            return new Key(place, bearing, laid, outer, inner, new Passage(outer.X, outer.Y, sx, sy, ex, ey, KeyWayWidth), (ex, ey));
        }
        return null;
    }
}
