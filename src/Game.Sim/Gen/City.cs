// The ruined city of the isle of ruins (decision 0272; the owner, 31 December 2026: "One being like its own unique ruin land biome"): streets, and between them what stood there, as much of it as is left.
//
// Streets run in rows and files, no two of them as far apart as the next, every fourth a broad one; between four of them lies a lot, and its place says what it was: a great house with a floor of small stones, two lesser ones, a garden with cypresses, a court with columns round it, a square
// with a basin, a lawn where a great face lies, or nothing but grass. How much still stands is a field's (Left): most in the middle of the isle, less toward its shore, and there the land's own rock has come up through it.
//
// All of it is told by the tile, from the seed and the place, as everything the land is made of (ChunkGen.cs, after the pits and before what is laid as it is written): nothing is kept, and no plot is asked. What it puts down it puts down as written, so that nothing lies loose on it; its grass it
// leaves to the land, whose flowers grow there.

using Engine;
using Game.Content;

namespace Game.Gen;

public static class City
{
    // How far apart its streets run, across and down, in tiles, and how far each may lie from where it would; and every how many is a broad one.
    const int Across = 31, Down = 25, Strays = 5, BroadOne = 4;

    enum Lot { House, Two, Garden, Court, Square, Face, Wild }

    /// <summary>Lays the city at a tile of a biome that has one.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (cell.Biome.Zone == 0 || !plan.Rules.Biomes[cell.Biome.Biome].City || plan.Map.Island is not { } island) return;
        int seed = plan.Seed;
        // Right at the water there is none of it; and how much of it is left.
        double left = Left(plan, island, x, y);
        if (left <= 0.12) return;
        int k = Before(x, Across, 0, seed), j = Before(y, Down, 1, seed);
        // Off which of the four streets round it a tile lies, and how far.
        double rough = 1.7 * (Noise.VNoise(x / 2.7, y / 2.5, seed ^ Parts.CityRough) - 0.5);
        bool street = false, broad = false;
        foreach ((int line, bool down) in (ReadOnlySpan<(int, bool)>)[(k, false), (k + 1, false), (j, true), (j + 1, true)])
        {
            double half = Half(line, down), off = Math.Abs((down ? y : x) - Line(line, down ? Down : Across, down ? 1 : 0, seed)) - half;
            if (off + rough > 0) continue;
            street = true;
            broad |= half > 2;
        }
        if (street && GateAt(plan, island, x, y, k, j) is >= 0 and var part)
        {
            Put(ref cell, Tiles.CityPaving);
            Broad(ref cell, part == 1 ? Tiles.CityArch : Tiles.CityGate, part, 0);
            return;
        }
        if (street)
        {
            if (Hash.Hash2(x, y, seed ^ Parts.CityStones) > 0.55 + 0.45 * Num.Clamp(left * 1.6, 0, 1) || Noise.VNoise(x / 4.3, y / 4.1, seed ^ Parts.CityHoles) > 0.55 + 0.55 * left) Grass(ref cell, rules(plan, cell));
            else Put(ref cell, Tiles.CityPaving);
            return;
        }
        // The lot between them: its own rectangle, a verge of grass in from the streets.
        int x0 = Line(k, Across, 0, seed) + (int)Half(k, false) + 2, x1 = Line(k + 1, Across, 0, seed) - (int)Half(k + 1, false) - 2, y0 = Line(j, Down, 1, seed) + (int)Half(j, true) + 2, y1 = Line(j + 1, Down, 1, seed) - (int)Half(j + 1, true) - 2;
        int roll = Hash.Below(k, j, seed ^ Parts.CityLots, 100);
        Lot lot = roll < 32 ? Lot.House : roll < 52 ? Lot.Two : roll < 68 ? Lot.Garden : roll < 81 ? Lot.Court : roll < 88 ? Lot.Square : roll < 93 ? Lot.Face : Lot.Wild;
        if (left < 0.30 && lot != Lot.Wild && Hash.Below(j, k, seed ^ Parts.CityLots, 3) != 0) lot = Lot.Wild;
        if (lot == Lot.Wild || left < 0.2)
        {
            if (left > 0.42) Grass(ref cell, rules(plan, cell)); // (well inside the city no rock has come up)
            return;
        }
        if (x < x0 || x > x1 || y < y0 || y > y1)
        {
            Grass(ref cell, rules(plan, cell));
            return;
        }
        int own = Hash.Mix(seed ^ Parts.CityLots, (k * 73856093) ^ (j * 19349663));
        switch (lot)
        {
            case Lot.House: House(plan, x, y, x0, y0, x1, y1, left, own, ref cell); break;
            case Lot.Two:
                int parts = (x0 + x1) / 2 + Hash.Below(1, 2, own, 5) - 2;
                if (x < parts - 1) House(plan, x, y, x0, y0, parts - 2, y1, left, own ^ 1, ref cell);
                else if (x > parts + 1) House(plan, x, y, parts + 2, y0, x1, y1, left, own ^ 2, ref cell);
                else Grass(ref cell, rules(plan, cell));
                break;
            case Lot.Garden: Garden(plan, x, y, x0, y0, x1, y1, own, ref cell); break;
            case Lot.Court: Court(plan, x, y, x0, y0, x1, y1, left, own, ref cell); break;
            case Lot.Square: Square(plan, x, y, x0, y0, x1, y1, left, own, ref cell); break;
            default: Face(plan, x, y, x0, y0, x1, y1, own, ref cell); break;
        }
    }

    // How much of it is left at a place: most in the middle of the isle.
    static double Left(Plan plan, Island island, int x, int y) => Num.Clamp((island.Shore(x, y) - 10) / 60, 0, 1) * 0.75 + 0.5 * (Noise.Fbm(x / 26.0, y / 24.0, plan.Seed ^ Parts.CityLeft, 2) - 0.22);

    // A gate over a broad street that runs north and south, half way between two that cross it, over one stretch in three where enough of the city is left: which of its three tiles this is, or none. One walks through the middle of it, or round it.
    static int GateAt(Plan plan, Island island, int x, int y, int k, int j)
    {
        for (int line = k; line <= k + 1; line++)
        {
            int at = Line(line, Across, 0, plan.Seed), gate = (Line(j, Down, 1, plan.Seed) + Line(j + 1, Down, 1, plan.Seed)) / 2;
            if (Num.FloorMod(line, BroadOne) != 0 || Math.Abs(x - at) > 1 || y != gate) continue;
            return Hash.Below(line, j, plan.Seed ^ Parts.CityGates, 3) == 0 && Left(plan, island, at, gate) > 0.40 ? x - at + 1 : -1;
        }
        return -1;
    }

    static BiomeRule rules(Plan plan, in Cell cell) => plan.Rules.Biomes[cell.Biome.Biome];

    // ---- Streets ----

    // Where a street runs: so many tiles from the one before, give or take.
    static int Line(int line, int apart, int way, int seed) => line * apart + Hash.Below(line, way, seed ^ Parts.CityStreets, 2 * Strays + 1) - Strays;

    // The street at or before a place.
    static int Before(int at, int apart, int way, int seed)
    {
        int line = Num.FloorDiv(at, apart);
        if (Line(line, apart, way, seed) > at) return line - 1;
        return Line(line + 1, apart, way, seed) <= at ? line + 1 : line;
    }

    static double Half(int line, bool down) => Num.FloorMod(line, BroadOne) == 0 ? 2.6 : down ? 1.5 : 1.9;

    // ---- What stood between them ----

    // A house: four walls, a door in the middle of the south one and another somewhere else, one or two rooms, and what is left of all that.
    static void House(Plan plan, int x, int y, int x0, int y0, int x1, int y1, double left, int own, ref Cell cell)
    {
        (x0, x1, y0, y1) = (x0 + Hash.Below(3, 0, own, 3), x1 - Hash.Below(3, 1, own, 3), y0 + Hash.Below(3, 2, own, 3), y1 - Hash.Below(3, 3, own, 3));
        if (x1 - x0 < 7 || y1 - y0 < 6 || x < x0 || x > x1 || y < y0 || y > y1)
        {
            Grass(ref cell, rules(plan, cell));
            return;
        }
        int mid = (x0 + x1) / 2, side = Hash.Below(4, 0, own, 3), parted = x1 - x0 >= 14 ? x0 + 5 + Hash.Below(4, 1, own, x1 - x0 - 9) : -1000;
        bool rim = x == x0 || x == x1 || y == y0 || y == y1, door = y == y1 && Math.Abs(x - mid) <= 1 || side == 0 && y == y0 && Math.Abs(x - mid - 2) <= 1 || side == 1 && x == x0 && Math.Abs(y - (y0 + y1) / 2) <= 1 || side == 2 && x == x1 && Math.Abs(y - (y0 + y1) / 2) <= 1;
        bool within = x == parted && y > y0 && y < y1 && Math.Abs(y - y0 - 3) > 1;
        // A wall stands for a stretch and is gone for the next: the less of the city is left here, the shorter what stands.
        bool stands = Noise.VNoise(x / 3.6, y / 3.6, plan.Seed ^ Parts.CityWalls) < 0.36 + 0.52 * left;
        if ((rim && !door || within) && stands)
        {
            Put(ref cell, Tiles.CityPaving);
            (cell.Wall, cell.Open) = (Tiles.CityWall, false);
            return;
        }
        bool grown = Noise.VNoise(x / 3.3, y / 3.1, plan.Seed ^ Parts.CityHoles) > 0.60 + 0.40 * left || Hash.Hash2(x, y, plan.Seed ^ Parts.CityStones) > 0.97;
        if (grown)
        {
            Grass(ref cell, rules(plan, cell));
            return;
        }
        // The larger room has the floor of small stones, a hem of slabs round it.
        bool larger = parted < x0 || (x > parted) == (x1 - parted > parted - x0), hem = rim || x == x0 + 1 || x == x1 - 1 || y == y0 + 1 || y == y1 - 1 || Math.Abs(x - parted) <= 1;
        Put(ref cell, larger && !hem && Hash.Below(5, 0, own, 3) != 0 ? Tiles.Mosaic : Tiles.CityPaving);
        // Columns down both sides of a great room.
        if (!rim && larger && x1 - x0 >= 12 && (y == y0 + 2 || y == y1 - 2) && Num.FloorMod(x - x0, 4) == 2 && Math.Abs(x - parted) > 1) Column(plan, x, y, left, ref cell);
    }

    // A garden: cypresses along its sides, in pairs, with the land's flowers between.
    static void Garden(Plan plan, int x, int y, int x0, int y0, int x1, int y1, int own, ref Cell cell)
    {
        int mid = (x0 + x1) / 2;
        bool path = Math.Abs(x - mid) <= 1 || Math.Abs(y - (y0 + y1) / 2) <= 0;
        if (path && Hash.Hash2(x, y, plan.Seed ^ Parts.CityStones) < 0.72)
        {
            Put(ref cell, Tiles.CityPaving);
            return;
        }
        Grass(ref cell, rules(plan, cell));
        if ((Math.Abs(x - mid) == 4 || x == x0 + 1 || x == x1 - 1) && Num.FloorMod(y - y0, 4) == 1 && Hash.Below(x, y, own, 7) != 0) Thing(ref cell, Tiles.Cypress);
    }

    // A court, paved, with columns all round it.
    static void Court(Plan plan, int x, int y, int x0, int y0, int x1, int y1, double left, int own, ref Cell cell)
    {
        (x0, x1, y0, y1) = (x0 + 1, x1 - 1, y0 + 1, y1 - 1);
        if (x < x0 || x > x1 || y < y0 || y > y1 || Noise.VNoise(x / 3.3, y / 3.1, plan.Seed ^ Parts.CityHoles) > 0.66 + 0.34 * left)
        {
            Grass(ref cell, rules(plan, cell));
            return;
        }
        bool floor = x > x0 + 3 && x < x1 - 3 && y > y0 + 3 && y < y1 - 3 && Hash.Below(6, 0, own, 2) == 0;
        Put(ref cell, floor ? Tiles.Mosaic : Tiles.CityPaving);
        bool ends = (x - x0) % 3 == 1, rows = (y - y0) % 3 == 1;
        if (((y == y0 + 1 || y == y1 - 1) && ends && x < x1) || ((x == x0 + 1 || x == x1 - 1) && rows && y < y1)) Column(plan, x, y, left, ref cell);
    }

    // A square with a basin in its middle, a column at each corner.
    static void Square(Plan plan, int x, int y, int x0, int y0, int x1, int y1, double left, int own, ref Cell cell)
    {
        if (Noise.VNoise(x / 3.3, y / 3.1, plan.Seed ^ Parts.CityHoles) > 0.72 + 0.3 * left)
        {
            Grass(ref cell, rules(plan, cell));
            return;
        }
        Put(ref cell, Tiles.CityPaving);
        int bx = (x0 + x1) / 2 - 1, by = (y0 + y1) / 2;
        if (x >= bx && x < bx + 3 && (y == by || y == by - 1)) Broad(ref cell, Tiles.CityBasin, x - bx, by - y);
        else if ((x == x0 + 2 || x == x1 - 2) && (y == y0 + 2 || y == y1 - 2)) Column(plan, x, y, left, ref cell);
    }

    // A lawn, where a face as high as a house lies and looks up.
    static void Face(Plan plan, int x, int y, int x0, int y0, int x1, int y1, int own, ref Cell cell)
    {
        Grass(ref cell, rules(plan, cell));
        int fx = (x0 + x1) / 2 - 1, fy = (y0 + y1) / 2;
        if (x >= fx && x < fx + 3 && (y == fy || y == fy - 1))
        {
            cell.Laid = true;
            Broad(ref cell, Tiles.StoneFace, x - fx, fy - y);
        }
        else if (x >= fx - 1 && x <= fx + 3 && y >= fy - 1 && y <= fy + 1) cell.Laid = true; // (nothing grows right before it)
        else if ((x == x0 + 1 || x == x1 - 1) && Num.FloorMod(y - y0, 5) == 2 && Hash.Below(x, y, own, 5) != 0) Thing(ref cell, Tiles.Cypress);
    }

    // ---- Putting it down ----

    static void Put(ref Cell cell, ushort floor)
    {
        cell.OpenOnto(floor);
        (cell.Object, cell.Laid) = (Tiles.None, true);
    }

    static void Grass(ref Cell cell, BiomeRule of)
    {
        if (cell.Wall != Tiles.None || cell.Ground != of.Ground) cell.OpenOnto(of.Ground);
    }

    static void Thing(ref Cell cell, ushort thing) => (cell.Object, cell.Laid) = (thing, true);

    static void Broad(ref Cell cell, ushort thing, int east, int north) => (cell.Object, cell.ObjectState, cell.Laid) = (thing, Tiles.PartState(thing, east, north), true);

    // A column where one stood: whole, or broken off, or gone.
    static void Column(Plan plan, int x, int y, double left, ref Cell cell)
    {
        double roll = Hash.Hash2(x, y, plan.Seed ^ Parts.CityColumns);
        if (roll < 0.16 + 0.44 * left) cell.Object = Tiles.Column;
        else if (roll < 0.52 + 0.30 * left) cell.Object = Tiles.BrokenColumn;
    }
}
