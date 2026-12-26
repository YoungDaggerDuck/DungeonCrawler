// Things that grow and come back, played and looked at (decisions 0065 to 0067; engine guide §11: "for anything that
// moves, save frames and look at them in order"). In seed 1's start room, by the game's own table: two roots cut, two
// loose stones taken and six moss planted. Then twice over: once with the player standing by while time passes
// (/time pass), and once with the player gone to mossdeep and back, twice, so that the start's chunks were put away and
// caught up as they came back. What falls is taken up first, so that the stumps and chips lie bare. Every frame is drawn as the window draws it, with a caption counting what is there; the
// frames go to build/shots/growth/, with a sheet of each run (near.png, away.png), and the garden grown, uncaptioned
// (garden.png). The light stamps the first frame back made are printed (the plan's risk 11): a return is a jump, whose
// first frame lights the whole view afresh, as any jump's does (decision 0051 holds walking frames to 12).

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Ui;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class GrowthFilmTests
{
    // The field: two roots and two loose stones of the start room, and six earth tiles near the start to plant.
    static ((int X, int Y)[] Roots, (int X, int Y)[] Stones, (int X, int Y)[] Beds) Field(GameSession s)
    {
        (int sx, int sy) = (s.Generation.Plan!.Start.X, s.Generation.Plan.Start.Y);
        var near = new List<(int X, int Y)>();
        for (int r = 0; r <= 9; r++)
            for (int y = sy - r; y <= sy + r; y++)
                for (int x = sx - r; x <= sx + r; x++)
                    if (Math.Max(Math.Abs(x - sx), Math.Abs(y - sy)) == r) near.Add((x, y));
        (int X, int Y)[] roots = [.. near.Where(p => s.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.Roots).Take(2)];
        (int X, int Y)[] stones = [.. near.Where(p => s.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.LooseStones).Take(2)];
        (int X, int Y)[] beds = [.. near.Where(p => Math.Abs(p.X - sx) + Math.Abs(p.Y - sy) >= 2 && Math.Abs(p.Y - sy) <= 2 &&
            s.World.GetTile(TileLayer.Ground, p.X, p.Y) == Tiles.EarthGround && s.Building.CanPlace(Tiles.Of(Tiles.MossSprout), p.X, p.Y)).Take(6)];
        Check.That(roots.Length == 2 && stones.Length == 2 && beds.Length == 6, "The start room has roots and stones to take, and earth to plant on.");
        return (roots, stones, beds);
    }

    // Cuts, takes and plants: the roots with the pick, the stones by hand, the moss in the earth. Then the player walks
    // over what fell, as a player would, so that the stumps and chips lie bare, and back to the start.
    static void CutAndPlant(Hands hands, ((int X, int Y)[] Roots, (int X, int Y)[] Stones, (int X, int Y)[] Beds) f)
    {
        GameSession s = hands.Session;
        foreach (var (x, y) in f.Roots) Check.Equal(Strike.Broke, s.Digging.Strike(x, y, Items.Of(Items.WoodPick).Harm), "Roots are cut.");
        foreach (var (x, y) in f.Stones) Check.Equal(Strike.Broke, s.Digging.Strike(x, y, 2), "Stones are taken.");
        foreach (var (x, y) in f.Beds) Check.That(s.Building.Place(Tiles.Of(Tiles.MossSprout), x, y), "Moss is planted.");
        hands.For(1);
        for (int tries = 0; tries < 8 && s.Drops.All.Count > 0; tries++)
        {
            Drop drop = s.Drops.All.MinBy(d => Math.Abs(d.Body.X - s.Player.Body.X) + Math.Abs(d.Body.Y - s.Player.Body.Y))!;
            hands.WalkTo(drop.Body.X / World.TS, drop.Body.Y / World.TS);
            hands.For(0.3);
        }
        Check.That(s.Drops.All.Count == 0 && s.Player.Bag.CountOf(Items.Wood) >= 4 && s.Player.Bag.CountOf(Items.Stone) == 2, "What fell is taken up: the wood and the stone.");
        (int sx, int sy) = (s.Generation.Plan!.Start.X, s.Generation.Plan.Start.Y);
        hands.WalkTo(sx + 0.5, sy + 0.5);
        // The notes of what was taken up and learnt fade in real time, which /time pass lets little of go by: they are
        // let fade here, as a player who stood a moment would see, so that no frame after shows them (review 2, C).
        hands.For(Notes.Shown + Notes.Fades + 0.2);
        Check.Equal(0, hands.Interface.Notes.Lines.Count, "The notes have faded before the frames are taken.");
    }

    // What the field holds now, in words: the caption of a frame.
    static string Counted(GameSession s, ((int X, int Y)[] Roots, (int X, int Y)[] Stones, (int X, int Y)[] Beds) f, string when)
    {
        int Of((int X, int Y)[] at, ushort kind) => at.Count(p => s.World.GetTile(TileLayer.Object, p.X, p.Y) == kind);
        string moss = $"{Of(f.Beds, Tiles.MossSprout)} sprouts, {Of(f.Beds, Tiles.MossClump)} clumps, {Of(f.Beds, Tiles.Glowcap)} glowcaps";
        return $"{when}: {moss}; roots {Of(f.Roots, Tiles.Roots)}/2 back, stones {Of(f.Stones, Tiles.LooseStones)}/2 back";
    }

    static string Minutes(GameSession s, double from) => $"{(s.Clock - from) / 60:0.#} min";

    // Lets time pass at once, as the console does, until it is over.
    static void Pass(Hands hands, string span)
    {
        hands.Say($"/time pass {span}");
        Check.That(hands.Until(() => hands.Session.Passing == 0, 30), $"{span} passes.");
        hands.For(0.2);
    }

    static void Sheet(List<PixelCanvas> frames, string name)
    {
        var rows = new List<PixelCanvas>();
        for (int i = 0; i < frames.Count; i += 3)
            rows.Add(Pixels.Row(6, [.. frames.Skip(i).Take(3).Select(f => Pixels.Shrunk(f, 2))]));
        Console.WriteLine($"  growth: {frames.Count} frames; {Repo.SaveShot($"growth/{name}.png", Pixels.Column(6, [.. rows]))}");
    }

    [GpuTest]
    public static void ThingsGrowAndComeBackNearAndAway(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        string folder = Repo.PathOf("build", "shots", "growth");

        // Near: the player stands by, and time passes.
        {
            var hands = new Hands(NewGame.Start(1), art);
            GameSession s = hands.Session;
            s.Spawning.Quiet = true;
            using var shots = new WindowShots(renderer, art, hands, folder);
            var field = Field(s);
            hands.For(0.3);
            var frames = new List<PixelCanvas> { shots.Save("near-0", pointer: false, caption: "The start room: roots, loose stones, earth") };
            double from = s.Clock;
            CutAndPlant(hands, field);
            hands.For(0.2);
            frames.Add(shots.Save("near-1", pointer: false, caption: Counted(s, field, "In the start room, cut, taken up and planted")));
            foreach (string span in new[] { "150s", "3m", "3m", "4m" })
            {
                Pass(hands, span);
                frames.Add(shots.Save($"near-{frames.Count}", pointer: false, caption: Counted(s, field, "In the start room, " + Minutes(s, from) + " on")));
            }
            Check.That(field.Beds.All(p => s.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.Glowcap) &&
                       field.Roots.All(p => s.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.Roots) &&
                       field.Stones.All(p => s.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.LooseStones),
                "After 12½ minutes standing by: six glowcaps, and the roots and stones back.");
            Sheet(frames, "near");
            // The garden as the window shows it once the console's words have faded: the newest thing to see
            // (it was docs/shots/now/garden.png until milestone 16; it is kept as docs/shots/m15/garden.png).
            hands.For(12);
            shots.Save("garden", pointer: false);
        }

        // Away: the player goes to mossdeep while time passes, and comes back, twice.
        {
            var hands = new Hands(NewGame.Start(1), art);
            GameSession s = hands.Session;
            s.Spawning.Quiet = true;
            using var shots = new WindowShots(renderer, art, hands, folder);
            var field = Field(s);
            hands.For(0.3);
            double from = s.Clock;
            CutAndPlant(hands, field);
            hands.For(0.2);
            var frames = new List<PixelCanvas> { shots.Save("away-0", pointer: false, caption: Counted(s, field, "In the start room, cut, taken up and planted")) };
            foreach (string span in new[] { "5m", "7m" })
            {
                hands.Say("/go mossdeep").For(0.3);
                Check.That(s.World.GetChunk(Num.FloorDiv(field.Beds[0].X, Chunk.Size), Num.FloorDiv(field.Beds[0].Y, Chunk.Size)) == null, "In mossdeep, the start's chunks are put away.");
                Pass(hands, span);
                frames.Add(shots.Save($"away-{frames.Count}", pointer: false, caption: $"In mossdeep, far from the start, {Minutes(s, from)} on"));
                int caught = s.Growth.CaughtUp;
                hands.Say("/go start");
                int stamps = 0;
                for (int i = 0; i < 2; i++)
                {
                    shots.Draw(pointer: false);
                    if (i == 0) stamps = shots.World.StampsMade;
                    hands.Frame();
                }
                Console.WriteLine($"  growth: back at the start, {s.Growth.CaughtUp - caught} timers caught up; the first frame back made {stamps} light stamps");
                Check.That(s.Growth.CaughtUp > caught, "Back at the start, what came due while away was done as the chunks came back.");
                // The place's name settles on where the player is, before the frame.
                hands.For(PlaceName.Hold + 0.2);
                frames.Add(shots.Save($"away-{frames.Count}", pointer: false, caption: Counted(s, field, $"Back in the start room, {Minutes(s, from)} on")));
            }
            Check.That(field.Beds.All(p => s.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.Glowcap) &&
                       field.Roots.All(p => s.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.Roots) &&
                       field.Stones.All(p => s.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.LooseStones),
                "Back after 12½ minutes away: six glowcaps, and the roots and stones back, as near.");
            Sheet(frames, "away");
        }
    }
}
