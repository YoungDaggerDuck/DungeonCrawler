// What can be reached (decision 0053, the owner's rule): every structure and every gate of a world is reached from the
// start by walking and digging only what a stone pick breaks, never through rimstone or deeprock but at a gate's seal;
// with the seals whole nothing past the band is; no passage is cut by what it crosses; before every door is its
// clearing, and every bay round a structure is open; and every tile of a natural place that feet stand on is walked to
// from its door's place to stand, digging nothing (decision 0070). Over many seeds, in whole worlds inside the great
// wall, made a few at a time side by side (each from a plan of its own) and then checked in order (Reach.cs is the
// search).

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class ReachTests
{
    /// <summary>
    /// How many seeds, from 1, the whole worlds are made for: 200, or more when the environment's REACH_SEEDS asks (as
    /// a run before a merge may); never fewer.
    /// </summary>
    static readonly int Seeds = Math.Max(200, int.TryParse(Environment.GetEnvironmentVariable("REACH_SEEDS"), out int asked) ? asked : 0);

    // What one world showed: the sentences it broke, and its figures.
    sealed class Seen
    {
        public readonly List<string> Broken = [];
        public int Structures, OnFoot, MostDug, Doors, Passages, Rounds, Bays, PlaceTiles, Shores, ShoresOnFoot, DugToShore;
        public double Around, LeastAround = 1;

        // By kind of structure: how many stood, and how many of them were walked to from the start, the seals broken.
        public readonly Dictionary<string, (int Stood, int Walked)> ByKind = [];
    }

    [Test]
    public static void EveryStructureIsReachedDiggingOnlyWhatAPickBreaks()
    {
        var seen = new Seen[Seeds];
        Parallel.For(1, Seeds + 1, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, seed => seen[seed - 1] = Look(seed, whole: seed <= WholeIslands));
        // (All that is wrong is said, not only the first of it: the test takes some minutes.)
        string[] broken = [.. seen.SelectMany(static s => s.Broken)];
        foreach (string sentence in broken.Take(40)) Console.WriteLine($"    {sentence}");
        Check.That(broken.Length == 0, $"{broken.Length} things are wrong, the first of them: {broken.FirstOrDefault()}");
        int structures = seen.Sum(s => s.Structures), rounds = seen.Sum(s => s.Rounds);
        double least = seen.Min(s => s.LeastAround);
        Console.WriteLine($"    {structures} structures in {Seeds} worlds: {seen.Sum(s => s.OnFoot)} walked to, the rest dug to, {seen.Max(s => s.MostDug)} tiles dug at most; " +
            $"{seen.Sum(s => s.Doors)} doors with their clearings, {seen.Sum(s => s.Bays)} bays open; open round a structure: {seen.Sum(s => s.Around) / rounds:0.00} on the mean, {least:0.00} at least (0.50 and 0.05 with caves alone); " +
            $"{seen.Sum(s => s.Passages)} passages walked.");
        Check.That(seen.Sum(s => s.Bays) >= structures, $"Structures have their bays ({seen.Sum(s => s.Bays)} open).");
        var kinds = seen.SelectMany(s => s.ByKind).GroupBy(p => p.Key).Select(g => $"{g.Key} {g.Sum(p => p.Value.Walked)} walked to, {g.Sum(p => p.Value.Stood - p.Value.Walked)} dug to");
        Console.WriteLine($"    by kind: {string.Join("; ", kinds)}; {seen.Sum(s => s.PlaceTiles)} tiles of natural places walked to from their doors.");
        Console.WriteLine($"    {seen.Sum(s => s.Shores)} whole islands: the sea is walked to from home on {seen.Sum(s => s.ShoresOnFoot)} of them, the seals broken, and dug to on the rest ({seen.Max(s => s.DugToShore)} tiles dug at most).");
        Check.Equal(WholeIslands, seen.Sum(s => s.Shores), "The first few worlds are looked over whole, out to their shores.");
    }

    // A place on the beach of each isle, from which feet can go.
    static IEnumerable<(int X, int Y)> Landings(Plan plan, World world)
    {
        Island island = plan.Map.Island!;
        for (int k = 0; k < island.Isles.Count; k++)
        {
            (int line, int mx, int my, int across) = island.Isles[k];
            (int X, int Y)? found = null;
            for (int b = 0; b < Bearing.Turn && found == null; b += Bearing.Turn / 32)
                for (int r = across / 5; r < across && found == null; r++)
                {
                    (int dx, int dy) = Bearing.Point(b, r);
                    (int x, int y) = (mx + dx, my + dy);
                    if (island.IsleAt(x, y) == line && plan.Rules.Biomes[plan.Map.At(x, y).Biome] is { Kind.Flat: true, Stands: true } && (Collision.At(world, x, y) & Layers.Feet) == 0 && island.Shore(x, y) > 1) found = (x, y);
                }
            yield return found ?? throw new InvalidOperationException($"Seed {plan.Seed}: one can land on the isle about ({mx}, {my}).");
        }
    }

    // Makes a seed's whole world and looks it over.
    /// <summary>
    /// How many of the worlds, from seed 1, are made whole, out to their shores (decision 0160): an island is some ten times
    /// the ground round home, so the rest are made as far as RoundHome.Far each way, which is all a world was before.
    /// </summary>
    const int WholeIslands = 4;

    static Seen Look(int seed, bool whole)
    {
        var seen = new Seen();
        void Must(bool ok, string sentence)
        {
            if (!ok) seen.Broken.Add(sentence);
        }

        // The world round home as a fresh plan makes it, a square of whole plots; or the whole island, past its shore.
        var plan = new Plan(seed);
        int far = whole ? plan.Map.Island!.Reach + 2 * Chunk.Size : RoundHome.Far + (int)WorldShape.Warp + Chunk.Size, half = (Plots.Of(far) + 1) * Plots.Size, chunks = half / Chunk.Size;
        var world = new World(seed);
        for (int cy = -chunks; cy < chunks; cy++)
            for (int cx = -chunks; cx < chunks; cx++)
                world.AddChunk(ChunkGen.Make(plan, cx, cy));
        // What stands wholly inside what was made, a tile from its edge: a place over two plots may lie half outside.
        List<Laid> ring = [.. plan.PlacedIn(-half, -half, half - 1, half - 1).Where(l => !plan.Placed.Contains(l) && l.X > -half + 1 && l.Y > -half + 1 && l.X + l.Width < half - 1 && l.Y + l.Height < half - 1)];
        string Name(Laid laid) => $"Seed {seed}: the {plan.Structures.All[laid.Kind].Kind.Name} at ({laid.X}, {laid.Y})";

        // True in a far land and on an isle.
        bool Lies(int x, int y) => plan.Map.Island!.IsleAt(x, y) >= 0 || plan.Rules.Biomes[plan.Map.At(x, y).Biome].Kind.Grounds.Length > 0;

        // No passage is cut: each is walked from its one end to its bend and its other end, near its own tiles.
        var passages = new List<Passage>(plan.Passages);
        for (int py = Plots.Of(-half); py <= Plots.Of(half - 1); py++)
            for (int px = Plots.Of(-half); px <= Plots.Of(half - 1); px++) passages.AddRange(plan.Plots.At(px, py).Passages);
        passages.AddRange(plan.Keys.Select(k => k.Way));
        foreach (Passage p in passages)
        {
            // (A far land and an isle lie open, and their waters, their lava and the walls of the old city lie where they will, over a passage too: nobody needs one there, and nobody is promised one. What stands there is reached all the same, below; decision 0271.)
            if (Lies(p.X0, p.Y0) || Lies(p.BendX, p.BendY) || Lies(p.X1, p.Y1)) continue;
            seen.Passages++;
            int x0 = Math.Min(p.X0, Math.Min(p.BendX, p.X1)) - 3, y0 = Math.Min(p.Y0, Math.Min(p.BendY, p.Y1)) - 3;
            int x1 = Math.Max(p.X0, Math.Max(p.BendX, p.X1)) + 3, y1 = Math.Max(p.Y0, Math.Max(p.BendY, p.Y1)) + 3;
            var walked = new Reach(world, (x0, y0, x1, y1), digs: false, (p.X0, p.Y0));
            Must(walked.Reached((p.BendX, p.BendY)) && walked.Reached((p.X1, p.Y1)),
                $"Seed {seed}: the passage ({p.X0}, {p.Y0}) to ({p.BendX}, {p.BendY}) to ({p.X1}, {p.Y1}) is walked end to end.");
        }

        // With the seals whole, digging only what a stone pick breaks: every structure of the first area and every gate's
        // hall, with each of its places for a creature, and nothing past the band.
        Reach sealedIn = Reach.Round(world, half, digs: true, plan.Start);
        foreach (Laid laid in plan.Placed)
        {
            Must(sealedIn.Reached(laid.Go), $"{Name(laid)} is reached from the start, digging only what a stone pick breaks.");
            foreach ((int x, int y) in laid.Creatures)
                Must(sealedIn.Reached((x, y)), $"{Name(laid)}: its place for a creature ({x}, {y}) is reached.");
        }
        foreach (Key key in plan.Keys)
            Must(!sealedIn.Reached(key.End), $"Seed {seed}: with its seals whole, the end of a gate's way ({key.End.X}, {key.End.Y}) is not reached from the start.");
        foreach (Laid laid in ring)
            Must(!sealedIn.Reached(laid.Go), $"{Name(laid)} is not reached from the start while the seals are whole.");

        // The seals broken: every structure of the ring, each of its places for a creature, and every gate's end.
        foreach (Key key in plan.Keys)
        {
            (int sx, int sy) = KeyPlaceTests.Seal(key);
            world.SetTile(TileLayer.Wall, sx, sy, Tiles.None);
        }
        // (The isles lie across the sea: whoever lands there begins at their beach, decision 0272.)
        (int X, int Y)[] from = [plan.Start, .. whole ? Landings(plan, world) : []];
        Reach dug = Reach.Round(world, half, digs: true, from), walkedIn = Reach.Round(world, half, digs: false, from);
        if (whole)
        {
            // The sea: its strand's place nearest home is reached, digging only what a pick breaks; on foot alone, on most islands.
            (int X, int Y) shore = plan.Map.MiddleOf(plan.Rules.IndexOf("strand"));
            seen.Shores++;
            Must(dug.Reached(shore), $"Seed {seed}: the island's strand at ({shore.X}, {shore.Y}) is reached from the start, the seals broken, digging only what a stone pick breaks.");
            if (dug.Reached(shore)) seen.DugToShore = dug.DugTo(shore);
            if (walkedIn.Reached(shore)) seen.ShoresOnFoot++;
        }
        foreach (Key key in plan.Keys)
            Must(dug.Reached(key.End), $"Seed {seed}: its seal broken, the end of a gate's way ({key.End.X}, {key.End.Y}) is reached from the start.");
        foreach (Laid laid in plan.Placed.Concat(ring))
        {
            seen.Structures++;
            Must(dug.Reached(laid.Go), $"{Name(laid)} is reached from the start, the seals broken, digging only what a stone pick breaks.");
            foreach ((int x, int y) in laid.Creatures)
                Must(dug.Reached((x, y)), $"{Name(laid)}: its place for a creature ({x}, {y}) is reached.");
            if (dug.Reached(laid.Go)) seen.MostDug = Math.Max(seen.MostDug, dug.DugTo(laid.Go));
            if (walkedIn.Reached(laid.Go)) seen.OnFoot++;
            string kind = plan.Structures.All[laid.Kind].Kind.Name;
            (int stood, int walked) = seen.ByKind.GetValueOrDefault(kind);
            seen.ByKind[kind] = (stood + 1, walked + (walkedIn.Reached(laid.Go) ? 1 : 0));

            // A natural place: every tile of it feet stand on is walked to from its place to stand, digging nothing.
            if (plan.Structures.All[laid.Kind].Kind.Form != StructureForm.Ringed) continue;
            var inside = new Reach(world, (laid.X - 1, laid.Y - 1, laid.X + laid.Width, laid.Y + laid.Height), digs: false, laid.Go);
            for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                for (int x = laid.X; x < laid.X + laid.Width; x++)
                {
                    if (laid.CutOff(x, y) || laid.At(x, y) is not { } written || written.Wall != Tiles.None || Tiles.NoFooting(written.Ground) || Tiles.Of(written.Object).Blocks) continue;
                    seen.PlaceTiles++;
                    Must(inside.Reached((x, y)), $"{Name(laid)}: its tile ({x}, {y}), which feet stand on, is walked to from its place to stand.");
                }
        }

        // Before every door, but the way out of a gate, its clearing; and open ground round every structure but a gate.
        bool Open(int x, int y) => world.GetTile(TileLayer.Wall, x, y) == Tiles.None && !Tiles.NoFooting(world.GetTile(TileLayer.Ground, x, y));
        foreach (Laid laid in plan.Placed.Concat(ring))
        {
            Key? key = plan.Keys.FirstOrDefault(k => k.Laid == laid);
            foreach (Door door in laid.Doors)
            {
                if (key != null && door == key.Outer) continue;
                seen.Doors++;
                (int mx, int my) = door.Out(Clearing.Step);
                // (In a far land its own water or its lava may lie there, and one goes round it: that no rock does is enough, for that the place is reached is asked above.)
                bool lies = Lies(mx, my);
                bool Clear(int x, int y) => lies ? world.GetTile(TileLayer.Wall, x, y) == Tiles.None : Open(x, y);
                bool clear = Enumerable.Range(1, Clearing.Step - 1).All(s => Clear(door.Out(s).X, door.Out(s).Y));
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++) clear &= Clear(mx + dx, my + dy);
                Must(clear, $"{Name(laid)}: before its door ({door.X}, {door.Y}) is its clearing, open {Clearing.Step} tiles out and round.");
            }
            if (key != null) continue;
            // Each of its bays whose middle is ground that opens there, off every structure and the start room, is open.
            foreach (Chamber bay in laid.Bays)
            {
                bool ground = plan.Map.At(bay.X, bay.Y) is { Zone: 0, Closing: false } ? !Plan.NearStart(bay.X, bay.Y, 0) : Plot.Ground(plan, bay.X, bay.Y);
                if (!ground || (Lies(bay.X, bay.Y) && Tiles.NoFooting(world.GetTile(TileLayer.Ground, bay.X, bay.Y))) || plan.PlacedIn(bay.X, bay.Y, bay.X, bay.Y).Any(l => l.Covers(bay.X, bay.Y))) continue;
                seen.Bays++;
                Must(Open(bay.X, bay.Y), $"{Name(laid)}: its bay at ({bay.X}, {bay.Y}) is open.");
            }
            // Of the tiles within two of what it writes, not written themselves, the share that are open: printed.
            int near = 0, open = 0;
            for (int y = laid.Y - 2; y < laid.Y + laid.Height + 2; y++)
                for (int x = laid.X - 2; x < laid.X + laid.Width + 2; x++)
                {
                    if (laid.At(x, y) != null || !laid.WritesNear(x, y, 2)) continue;
                    bool within = false;
                    for (int j = -2; j <= 2 && !within; j++)
                        for (int i = -2; i <= 2 && !within; i++) within = i * i + j * j <= 4 && laid.At(x + i, y + j) != null;
                    if (!within) continue;
                    near++;
                    if (Open(x, y)) open++;
                }
            double share = open / (double)near;
            seen.LeastAround = Math.Min(seen.LeastAround, share);
            seen.Around += share;
            seen.Rounds++;
        }
        return seen;
    }
}
