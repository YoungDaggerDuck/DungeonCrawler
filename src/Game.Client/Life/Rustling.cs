// Plants that give way to whoever walks through them, and swing back (decision 0192; the owner, 28 December 2026: "give all shrubs etc. a nice shake when player walks through"). Each is a spring: while a body is in it, it is pushed the way that goes, and let go it swings over and back, less and less, for a second.
// What a pick strikes shakes too, a tree by its crown. It is the client's own (decision 0101): moved by the game's clock, saved nowhere, deciding nothing. The renderer bends the picture (Art/Pliant.cs).

using System.Runtime.InteropServices;
using Engine;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Life;

public sealed class Rustling
{
    const int TS = World.TS;

    // The spring: how fast it swings, in radians a second, and how soon it is still; how far tall grass is pushed by somebody who walks, in art pixels, and by a pick; and what is no longer seen.
    const float Swings = 17f, Damps = 3.9f, Pushed = 4.3f, Struck = 85, Still = 0.12f;

    // How near a plant's foot a body is in it, across and down, and how fast it goes to push it, in art pixels a second.
    const double Across = 9, Before = 6, Behind = 13, Slowest = 9;

    struct Sprig
    {
        public float Bend, Speed, Toward;
    }

    readonly Dictionary<(int X, int Y), Sprig> sprigs = [];
    readonly Dictionary<(int X, int Y), double> health = [];
    readonly List<(TileLayer Layer, int X, int Y, double Left)> hurt = [];
    readonly List<(int X, int Y)> healed = [];
    double now = double.NaN;

    /// <summary>What somebody walked into since the last frame: its tile and how hard, for whoever wants to hear it.</summary>
    public List<(int X, int Y, float Hard)> Rustled { get; } = [];

    /// <summary>How many plants are moving because of somebody.</summary>
    public int Moving => sprigs.Count;

    /// <summary>How far a plant is bent by whoever was in it, in art pixels of its top for tall grass, over 0 to the east.</summary>
    public float BendOf(int x, int y) => sprigs.Count > 0 && sprigs.TryGetValue((x, y), out Sprig sprig) ? sprig.Bend : 0;

    /// <summary>Goes on to a moment of the game's clock: who is where, what was struck, and each spring a little further.</summary>
    public void Frame(GameSession session, double clock)
    {
        double past = double.IsNaN(now) ? 0 : Math.Clamp(clock - now, 0, 0.1);
        now = clock;
        Rustled.Clear();
        if (past <= 0) return;
        World world = session.World;
        foreach ((int, int) at in sprigs.Keys) CollectionsMarshal.GetValueRefOrNullRef(sprigs, at).Toward = 0;
        Player player = session.Player;
        if (player.Alive) Through(world, player.Body, 1);
        foreach (Mob mob in session.Mobs.All)
            if (mob.HopFor < 0) Through(world, mob.Body, (float)Math.Clamp(mob.Body.HalfW / 5, 0.6, 1.5));
        if (session.Company.With is { } friend) Through(world, friend.Body, 1);
        Strikes(session);
        // In steps no longer than a hundredth of a second, so that it swings alike however fast frames come.
        int steps = Math.Max(1, (int)Math.Ceiling(past / 0.01));
        float dt = (float)(past / steps);
        foreach ((int, int) at in sprigs.Keys)
        {
            ref Sprig sprig = ref CollectionsMarshal.GetValueRefOrNullRef(sprigs, at);
            for (int k = 0; k < steps; k++)
            {
                sprig.Speed += ((sprig.Toward - sprig.Bend) * Swings * Swings - 2 * Damps * sprig.Speed) * dt;
                sprig.Bend += sprig.Speed * dt;
            }
            if (sprig.Toward == 0 && Math.Abs(sprig.Bend) < Still && Math.Abs(sprig.Speed) < Still * Swings) sprigs.Remove(at);
        }
    }

    // A body among what grows: whatever it is in is pushed the way it goes; when it goes up or down the screen, to the side it is not on.
    void Through(World world, in Body body, float hard)
    {
        double speed = Math.Sqrt(body.VX * body.VX + body.VY * body.VY), feet = body.Y + body.HalfH;
        int x0 = Num.FloorToInt((body.X - Across - TS / 2) / TS), x1 = Num.FloorToInt((body.X + Across + TS / 2) / TS), y0 = Num.FloorToInt((feet - Before) / TS) - 1, y1 = Num.FloorToInt((feet + Behind) / TS);
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                double aside = (x + 0.5) * TS - body.X, down = (y + 1) * TS - feet;
                if (Math.Abs(aside) > Across || down < -Before || down > Behind || !ObjectArt.GivesWay(world.GetTile(TileLayer.Object, x, y))) continue;
                bool known = sprigs.ContainsKey((x, y));
                if (speed < Slowest && !known) continue;
                float way = Math.Abs(body.VX) > 0.4 * Math.Abs(body.VY) ? Math.Sign(body.VX) : aside != 0 ? Math.Sign(aside) : (x + y & 1) * 2 - 1;
                // Whoever stands still in it leaves it leaning a little.
                float share = (float)Math.Clamp(speed / 60, 0.25, 1) * hard;
                ref Sprig sprig = ref CollectionsMarshal.GetValueRefOrAddDefault(sprigs, (x, y), out _);
                sprig.Toward = way * Pushed * share;
                if (!known) Rustled.Add((x, y, share));
            }
    }

    // What has less health than it had was struck: it shakes, away from whoever struck it.
    void Strikes(GameSession session)
    {
        hurt.Clear();
        session.Digging.Hurt(hurt);
        foreach ((TileLayer layer, int x, int y, double left) in hurt)
        {
            if (layer != TileLayer.Object) continue;
            double was = health.TryGetValue((x, y), out double before) ? before : 1;
            health[(x, y)] = left;
            if (left >= was - 1e-6 || !ObjectArt.GivesWay(session.World.GetTile(TileLayer.Object, x, y))) continue;
            double aside = (x + 0.5) * TS - session.Player.Body.X;
            CollectionsMarshal.GetValueRefOrAddDefault(sprigs, (x, y), out _).Speed += (aside >= 0 ? 1 : -1) * Struck;
            Rustled.Add((x, y, 1.2f));
        }
        if (health.Count == 0) return;
        healed.Clear();
        foreach ((int X, int Y) at in health.Keys)
        {
            bool there = false;
            foreach ((TileLayer layer, int x, int y, _) in hurt) there |= layer == TileLayer.Object && (x, y) == at;
            if (!there) healed.Add(at);
        }
        foreach ((int, int) at in healed) health.Remove(at);
    }
}
