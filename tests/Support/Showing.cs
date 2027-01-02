// One thing after another as it is used, for a film (decision 0285): for each a ground that is swept clear, somebody who comes, and whoever plays does with it what one does with it. FightStage.cs sweeps the ground, Film.cs takes the pictures of the game's own window.
//
// SANDBOX_SCENES=02,05 makes the scenes whose names begin so, and those alone.

using Engine.Graphics;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests;

public sealed class Showing(GameSession session, Film film)
{
    const int TS = World.TS;

    readonly Hands h = film.Hands;

    /// <summary>The ground that is swept clear; its middle is where places are told from, in tiles.</summary>
    public FightStage Stage { get; } = new(film, session);

    /// <summary>How much health whoever comes has, where there is more to see than that they fall; 0 for their own. Every scene begins with their own.</summary>
    public double Stands { get; set; }

    /// <summary>Whether a scene of this name is asked for.</summary>
    public static bool Rolls(string scene) => Environment.GetEnvironmentVariable("SANDBOX_SCENES") is not { } only || only.Split(',').Any(b => scene == b || scene.StartsWith(b + "-", StringComparison.Ordinal));

    static ushort Tile(string name) => name.Length == 0 ? Tiles.None : Tiles.Named(name)!.Id;

    /// <summary>A scene: the ground is made, nobody is left of the last, the player whole and with arrows and bullets; then it is played.</summary>
    public void Scene(string name, string go, string ground, string wall, string grows, Action plays)
    {
        if (!Rolls(name)) return;
        // (One who falls wakes at home, and `/go` is not heard from there.)
        foreach (Mob mob in session.Mobs.All.ToArray()) session.Mobs.LetGo(mob);
        // (And what lies about of it lies where nothing is filmed.)
        foreach (Drop drop in session.Drops.All) (drop.Body.X, drop.Body.Y, drop.PreviousX, drop.PreviousY) = (0, 0, 0, 0);
        h.Player.Health = h.Player.MaxHealth;
        Stage.Hollow(go, Tile(ground), Tile(wall), Tile(grows));
        h.Player.Bag.Put(Bag.FirstGear + 3, default);
        h.Player.Bag.Put(1, default);
        Loaded(Items.Arrow, Items.Bullets);
        Stands = 0;
        if (wall.Length > 0)
            foreach ((int x, int y) in new[] { (-4, -3), (3, -3), (-2, 4), (4, 3), (8, 0), (-8, 1) }) session.World.SetTile(TileLayer.Object, Stage.X + x, Stage.Y + y, Tiles.Torch);
        Stage.Stand(0, 0);
        plays();
    }

    /// <summary>In rock, lit by torches; and under the open sky of a land.</summary>
    public void Cave(string name, Action plays) => Scene(name, "/go mossdeep", "loam", "mossrock-wall", "glowcap", plays);
    public void Open(string name, string land, string ground, Action plays) => Scene(name, "/go " + land, ground, "", "", plays);

    /// <summary>From here on it is filmed.</summary>
    public void Films(string name) => film.Scene(name);

    /// <summary>What is in the hand, what is worn, and what is in the small slots for what is shot.</summary>
    public void Has(ushort item, int count = 1) => h.Player.Bag.Put(0, new ItemStack(item, count));
    public void Wears(ushort item)
    {
        h.Player.Bag.Put(0, default);
        h.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(item, 1));
    }
    public void Loaded(params ushort[] loads)
    {
        for (int i = Bag.FirstLoad; i < Bag.FirstCoin; i++) h.Player.Bag.Put(i, default);
        for (int k = 0; k < loads.Length; k++) h.Player.Bag.Put(Bag.FirstLoad + k, new ItemStack(loads[k], 60));
    }

    /// <summary>Whoever plays stands there, and somebody comes.</summary>
    public void Stand(double x, double y) => Stage.Stand(x, y);
    public void Come(string who, params (double X, double Y)[] at)
    {
        foreach ((double x, double y) in at)
        {
            Stage.Bring(Creatures.Named(who)!.Id, x, y);
            if (Stands > 0) session.Mobs.All[^1].Health = Stands;
        }
    }

    /// <summary>Pointing at whoever is nearest and at it, for so long: backing off from whoever comes nearer than `keeps`, or going up to them within so many tiles if it is under nothing.</summary>
    public void Fights(double seconds, double keeps = 0)
    {
        for (int k = 0; k < seconds * 60; k++)
        {
            Mob? at = session.Mobs.All.Where(static m => m.Alive).OrderBy(m => Math.Abs(m.Body.X - h.Player.Body.X) + Math.Abs(m.Body.Y - h.Player.Body.Y)).FirstOrDefault();
            h.Up(Keys.A, Keys.D, Keys.W, Keys.S);
            if (at == null)
            {
                h.Button(false).Frame();
                continue;
            }
            double dx = at.Body.X - h.Player.Body.X, dy = at.Body.Y - h.Player.Body.Y, off = Math.Sqrt(dx * dx + dy * dy) / TS;
            if (keeps > 0 && off < keeps) h.Down(dx > 0 ? Keys.A : Keys.D);
            else if (keeps < 0 && off > -keeps) h.Down(Math.Abs(dx) > Math.Abs(dy) ? dx > 0 ? Keys.D : Keys.A : dy > 0 ? Keys.S : Keys.W);
            Lives();
            h.PointAt(at.Body.X / TS, at.Body.Y / TS).Button(true).Frame();
        }
        h.Up(Keys.A, Keys.D, Keys.W, Keys.S).Button(false).For(0.6);
    }

    /// <summary>Pointing at a place and at it, for so long.</summary>
    public void Uses(double x, double y, double seconds)
    {
        for (int k = 0; k < seconds * 60; k++)
        {
            Lives();
            h.PointAt(Stage.X + x, Stage.Y + y).Button(true).Frame();
        }
        h.Button(false).For(0.6);
    }

    public void Goes(params (Keys Key, double For)[] ways)
    {
        foreach ((Keys key, double time) in ways)
        {
            h.Down(key);
            for (int k = 0; k < time * 60; k++)
            {
                Lives();
                h.Frame();
            }
            h.Up(key);
        }
    }

    public void Stays(double seconds)
    {
        for (int k = 0; k < seconds * 60; k++)
        {
            Lives();
            h.Frame();
        }
    }

    /// <summary>A block of rock, from one place to another.</summary>
    public void Rock(string wall, int x0, int y0, int x1, int y1)
    {
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                session.World.SetTile(TileLayer.Object, Stage.X + x, Stage.Y + y, Tiles.None);
                session.World.SetTile(TileLayer.Wall, Stage.X + x, Stage.Y + y, Tile(wall));
            }
    }

    // Nobody falls in a film.
    void Lives() => h.Player.Health = Math.Max(h.Player.Health, 60);
}
