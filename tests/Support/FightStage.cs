// Somewhere to fight in front of a film's camera (decisions 0114, 0170 and 0171): a hollow swept clear in a land's own rock, or an open place under the sky, lit and grown over along its rim; whoever is brought into it; and somebody who fights them with
// keys and the pointer, by what can be seen (BeastFighter). Used by the films of the backs and of the slimes.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests;

public sealed class FightStage
{
    const int TS = World.TS;

    readonly Film film;
    readonly Hands h;
    readonly GameSession session;

    /// <summary>How far from its middle whoever plays lets themselves be driven, in tiles, while they only keep off: what is filmed stays in the light. 0 for as far as there is ground.</summary>
    public double Keeps { get; set; }

    /// <summary>The middle of it, in tiles.</summary>
    public int X { get; private set; }
    public int Y { get; private set; }

    public FightStage(Film film, GameSession session)
    {
        (this.film, this.session, h) = (film, session, film.Hands);
        session.Spawning.Quiet = true;
        film.Cut();
        (ushort, int)[] carried = [(Items.StoneSword, 1), (Items.StonePick, 1), (Items.WoodBow, 1), (Items.Torch, 12), (Items.Moss, 14), (Items.Stone, 23)];
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, i < carried.Length ? new ItemStack(carried[i].Item1, carried[i].Item2) : ItemStack.Empty);
        h.Tap(Keys.D1).RestPointer();
    }

    /// <summary>A hollow where a line of the console leads, in rock of a kind, as uneven as they are, with something that grows along its rim; or, with no rock, an open place as it lies there, cleared of what stops feet.</summary>
    public void Hollow(string go, ushort ground, ushort wall, ushort grows)
    {
        film.Cut();
        if (go.Length > 0) h.Say(go);
        h.For(11.5);
        (X, Y) = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
        Alone();
        World w = h.World;
        if (wall == Tiles.None)
        {
            // Where there is most sky over it.
            (int most, int ax, int ay) = (0, X, Y);
            for (int cy = Y - 16; cy <= Y + 16; cy++)
                for (int cx = X - 20; cx <= X + 20; cx++)
                {
                    int sky = 0;
                    for (int y = -7; y <= 7; y++)
                        for (int x = -11; x <= 11; x++)
                            if (x * x / 121.0 + y * y / 49.0 <= 1 && Tiles.IsSky[w.GetTile(TileLayer.Ground, cx + x, cy + y)] && !w.IsWall(cx + x, cy + y)) sky++;
                    if (sky > most) (most, ax, ay) = (sky, cx, cy);
                }
            (X, Y) = (ax, ay);
        }
        for (int y = -9; y <= 9; y++)
            for (int x = -15; x <= 15; x++)
            {
                double far = Math.Sqrt(x * x / 121.0 + y * y / 36.0) + 0.16 * Math.Sin(x * 0.9 + y * 0.5) * Math.Cos(y * 0.8 - x * 0.3);
                if (far > (wall == Tiles.None ? 1 : 1.42)) continue;
                // (Under the sky what stops nobody's feet is left standing.)
                if (wall != Tiles.None || Collision.At(w, X + x, Y + y) != Layers.None) w.SetTile(TileLayer.Object, X + x, Y + y, Tiles.None);
                if (wall != Tiles.None || w.IsWall(X + x, Y + y) || Tiles.NoFooting(w.GetTile(TileLayer.Ground, X + x, Y + y))) w.SetTile(TileLayer.Ground, X + x, Y + y, ground);
                w.SetTile(TileLayer.Wall, X + x, Y + y, far > 1 ? wall : Tiles.None);
            }
        if (wall != Tiles.None)
            foreach ((int x, int y, ushort kind) in new[] { (-8, -3, Tiles.Torch), (-1, -5, Tiles.Torch), (7, -3, Tiles.Torch), (-6, 3, Tiles.Torch), (5, 4, Tiles.Torch), (-4, -4, grows), (3, -4, grows), (9, 2, grows), (-9, 1, grows), (0, 5, grows), (-3, 5, grows) })
                if (kind != Tiles.None && !w.IsWall(X + x, Y + y)) w.SetTile(TileLayer.Object, X + x, Y + y, kind);
        h.For(1);
    }

    /// <summary>The player whole, at a place told from its middle in tiles, and nobody else there. What is played until the next scene is not filmed.</summary>
    public void Stand(double x, double y)
    {
        film.Cut();
        h.Player.StandAt((X + x) * TS, (Y + y) * TS);
        h.Player.Health = h.Player.MaxHealth;
        Alone();
        h.RestPointer().For(1.6);
    }

    /// <summary>What they fight with from here on: for whom a stone sword would take all evening.</summary>
    public void Holds(ushort sword) => h.Player.Bag.Put(0, new ItemStack(sword, 1));

    public Mob Bring(ushort kind, double x, double y) => session.Mobs.Spawn(kind, (X + x) * TS, (Y + y) * TS);

    /// <summary>Somebody of a kind, or several, from wherever they stand; the player keeps off for so long, and then fights them until all are dead or the time is up.</summary>
    public void Meets(double wary, double atMost, params (ushort Kind, double X, double Y)[] them)
    {
        foreach ((ushort kind, double x, double y) in them) Bring(kind, x, y);
        Fights(atMost, wary);
    }

    public void Fights(double atMost, double wary = 0, Func<bool>? until = null)
    {
        var who = new BeastFighter(0.25);
        for (int tick = 0; tick < atMost * 60 && session.Mobs.All.Any(m => m.Alive && (tick < wary * 60 + 30 || m.State != MobState.Idle)) && !(until?.Invoke() ?? false); tick++)
        {
            who.Wary = tick < wary * 60;
            h.Player.Health = Math.Max(h.Player.Health, 45);
            // Taken in by one, there is nothing for it but to strike at it.
            bool held = h.Player.SwallowedBy != 0;
            (double x, double y, double ax, double ay, bool strikes) = who.Tick(session, 1 / 60.0);
            if (held) (x, y, strikes) = (0, 0, true);
            double outX = X * TS - h.Player.Body.X, outY = (Y + 0.5) * TS - h.Player.Body.Y, out_ = Math.Sqrt(outX * outX + 2.2 * outY * outY);
            if (Keeps > 0 && who.Wary && out_ > Keeps * TS && x * outX + y * outY <= 0) (x, y) = (outX / out_, outY / out_);
            foreach ((Keys key, bool down) in new[] { (Keys.D, x > 0.38), (Keys.A, x < -0.38), (Keys.S, y > 0.38), (Keys.W, y < -0.38) })
                if (down) h.Down(key); else h.Up(key);
            h.PointAt(ax / TS, ay / TS).Button(strikes);
            h.Frame();
        }
        foreach (Keys key in new[] { Keys.W, Keys.A, Keys.S, Keys.D }) h.Up(key);
        h.Button(false).RestPointer();
    }

    /// <summary>Somebody walks after the nearest of them for so long, and strikes nobody: what flees is seen to flee.</summary>
    public void WalksAfter(double seconds)
    {
        for (int tick = 0; tick < seconds * 60; tick++)
        {
            Mob? near = session.Mobs.All.Where(m => m.Alive).MinBy(m => Math.Pow(m.Body.X - h.Player.Body.X, 2) + Math.Pow(m.Body.Y - h.Player.Body.Y, 2));
            (double x, double y) = near == null ? (0, 0) : (near.Body.X - h.Player.Body.X, near.Body.Y - h.Player.Body.Y);
            double far = Math.Max(1, Math.Sqrt(x * x + y * y));
            if (far < 2.2 * TS) (x, y) = (0, 0);
            foreach ((Keys key, bool down) in new[] { (Keys.D, x / far > 0.38), (Keys.A, x / far < -0.38), (Keys.S, y / far > 0.38), (Keys.W, y / far < -0.38) })
                if (down) h.Down(key); else h.Up(key);
            h.Frame();
        }
        foreach (Keys key in new[] { Keys.W, Keys.A, Keys.S, Keys.D }) h.Up(key);
    }

    public void Alone()
    {
        foreach (Mob mob in session.Mobs.All.ToList()) session.Mobs.LetGo(mob);
    }
}
