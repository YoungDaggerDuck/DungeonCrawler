// The island on foot, filmed in the real window (decisions 0160 to 0169): out of home by one of its gates and down the valley that begins there; under the rock, where nobody made a way; down another valley to the beach, and out into the sea. For the
// owner to judge ("a walk from the Hollows to the coast"): build/shots/island/film/<scene>/. In the suite it is thin and silent; made to be watched: SANDBOX_FILM=1, then tools/film.sh build/shots/island/film island.mp4.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class IslandFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void FromHomeToTheSea(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(1);
        session.Spawning.Quiet = true;
        using var film = new Film(renderer, session, false, ["island", "film"]);
        Hands h = film.Hands;
        World world = h.World;
        film.Cut();
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, i switch { 0 => new ItemStack(Items.StonePick, 1), 1 => new ItemStack(Items.StoneSword, 1), 2 => new ItemStack(Items.Torch, 18), _ => ItemStack.Empty });
        h.RestPointer();
        Plan plan = session.Generation.Plan!;
        Vales vales = plan.Vales!;
        Island island = plan.Map.Island!;

        // Set down at a place, with whoever roams there gone and the console's lines faded.
        void At(double x, double y)
        {
            film.Cut();
            h.LeftStick(0, 0).Say($"/go {(int)Math.Floor(x)} {(int)Math.Floor(y)}").For(11.5);
            h.RestPointer();
        }

        // Along a line of places, looking a little ahead as anybody does, until its end or for so long. It gives back how far that was, in tiles.
        double Along(IReadOnlyList<(double X, double Y)> line, double atMost)
        {
            int at = 0;
            double went = 0, was = h.Player.Body.X, wasY = h.Player.Body.Y;
            for (double t = 0; t < atMost && at < line.Count; t += h.FrameSeconds)
            {
                double px = h.Player.Body.X / TS, py = h.Player.Body.Y / TS;
                while (at < line.Count && Far(line[at].X, line[at].Y, px, py) < 1.6) at++;
                if (at == line.Count) break;
                double dx = line[at].X - px, dy = line[at].Y - py, far = Math.Max(0.01, Math.Sqrt(dx * dx + dy * dy));
                h.LeftStick(dx / far, dy / far).Frame();
                went += Far(h.Player.Body.X, h.Player.Body.Y, was, wasY) / TS;
                (was, wasY) = (h.Player.Body.X, h.Player.Body.Y);
            }
            h.LeftStick(0, 0);
            return went;
        }

        static double Far(double ax, double ay, double bx, double by) => Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));

        // A valley's middle line from one place on it to another, a tile at a time.
        List<(double X, double Y)> Line(IReadOnlyList<(double X, double Y, double Half)> of, int from, int to)
        {
            var line = new List<(double X, double Y)>();
            int step = to >= from ? 1 : -1;
            for (int k = from; k != to; k += step)
                for (double u = 0; u < 1; u += 0.25) line.Add((Num.Lerp(of[k].X, of[k + step].X, u), Num.Lerp(of[k].Y, of[k + step].Y, u)));
            return line;
        }

        // Out by the first gate, and down its valley.
        (int ex, int ey) = plan.Keys[0].End;
        IReadOnlyList<(double X, double Y, double Half)> gate = vales.Walked.First(w => Far(w[0].X, w[0].Y, ex + 0.5, ey + 0.5) < 0.01);
        At(ex, ey);
        film.Scene("01-out-of-home");
        h.For(0.6);
        Check.That(Along(Line(gate, 0, gate.Count - 1), 10) > 30, "The valley outside the gate is walked.");

        int middle = gate.Count / 2;
        At(gate[middle].X, gate[middle].Y);
        film.Scene("02-down-the-valley");
        Check.That(Along(Line(gate, middle, gate.Count - 1), 9) > 20, "And on down it.");

        // Under the rock of Mossdeep, wherever there is a way.
        film.Cut();
        h.Say("/go mossdeep").For(11.5);
        h.RestPointer();
        (int X, int Y) here = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
        List<(int X, int Y)>? way = Hands.WayTo(world, here, (x, y) => Math.Abs(x - here.X) + Math.Abs(y - here.Y) >= 40, furthest: 90);
        Check.That(way != null, "There is a way under the rock.");
        film.Scene("03-under-the-rock");
        Along([.. way!.Select(t => (t.X + 0.5, t.Y + 0.5))], 9);

        // Down another valley to the beach, and into the sea.
        int reach = island.Reach;
        for (int y = -reach; y <= reach; y += 128)
            for (int x = -reach; x <= reach; x += 128) vales.At(x, y);
        IReadOnlyList<(double X, double Y, double Half)>? sea = vales.Walked.FirstOrDefault(line => line.Count > 14 && !island.Home((int)line[^1].X, (int)line[^1].Y) && Ends(line));
        Check.That(sea != null, "A valley comes down to the sea.");
        bool Ends(IReadOnlyList<(double X, double Y, double Half)> line)
        {
            (int x, int y) = ((int)Math.Floor(line[^1].X), (int)Math.Floor(line[^1].Y));
            // (A far land and an isle have none: a line walked there is no valley, decision 0271.)
            return island.Shore(x, y) is > 0 and < 14 && island.Beach(x, y) > 4 && line.Skip(line.Count - 12).All(p => plan.Map.At((int)Math.Floor(p.X), (int)Math.Floor(p.Y)) is var at && (plan.Rules.Biomes[at.Biome].Vale != null || plan.Rules.Biomes[at.Biome].Kind.Name == "strand"));
        }
        int back = sea!.Count - 1;
        for (double off = 0; back > 0 && off < 38; back--) off += Far(sea[back].X, sea[back].Y, sea[back - 1].X, sea[back - 1].Y);
        At(sea[back].X, sea[back].Y);
        film.Scene("04-down-to-the-sea");
        Check.That(Along(Line(sea, back, sea.Count - 1), 10) > 20, "It is walked to its end.");
        here = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
        bool Out(int x, int y)
        {
            for (int oy = -2; oy <= 2; oy++)
                for (int ox = -2; ox <= 2; ox++)
                    if (world.GetTile(TileLayer.Ground, x + ox, y + oy) != Tiles.SeaShallows) return false;
            return true;
        }
        way = Hands.WayTo(world, here, Out, furthest: 80);
        Check.That(way != null, "And from there one comes to the water.");
        Along([.. way!.Select(t => (t.X + 0.5, t.Y + 0.5))], 10);
        h.For(3.5);
        Check.That(Tiles.IsWade[world.GetTile(TileLayer.Ground, Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt((h.Player.Body.Y + h.Player.Body.HalfH) / TS))], "They stand in the sea.");
        Console.WriteLine($"    {film.Pictures} pictures of the walk from home to the sea");
    }
}
