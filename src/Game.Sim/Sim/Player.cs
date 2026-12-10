// The player: a body that walks where the intents say, faces the way it goes or the way it works, and uses
// what it holds on the tile it aims at. A tool strikes (Digging); a thing that places a tile is put down
// (Building). Both only within reach.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Player
{
    /// <summary>Walking speed, in art pixels a second: four and a half tiles. Set by feel.</summary>
    public const double Speed = 72;

    /// <summary>How far from the middle of the body the middle of a tile may be and still be worked on, in art pixels.</summary>
    public const double Reach = 2.75 * World.TS;

    /// <summary>The seconds between putting one tile down and the next.</summary>
    public const double PlaceTime = 0.18;

    /// <summary>The speed a body is thrown back with when its tool is too weak for what it struck.</summary>
    public const double Recoil = 60;

    readonly GameSession s;

    /// <summary>The feet: 8 wide and 6 deep.</summary>
    public Body Body = new() { HalfW = 4, HalfH = 3 };

    /// <summary>Where the body was a tick ago, for the client to draw it between ticks.</summary>
    public double PreviousX { get; private set; }
    public double PreviousY { get; private set; }

    public Heading Heading { get; private set; } = Heading.South;

    public Hotbar Hotbar { get; } = new();

    /// <summary>The hotbar slot held, counted from 0.</summary>
    public int Slot { get; private set; }

    /// <summary>The tile aimed at, if it is within reach: what a use would work on. The client marks it.</summary>
    public (int X, int Y)? Target { get; private set; }

    /// <summary>Seconds until the next use.</summary>
    public double Wait { get; private set; }

    /// <summary>Seconds since the last strike or placing: the client draws the swing from it.</summary>
    public double SinceUse { get; private set; } = 10;

    /// <summary>True while it is walking.</summary>
    public bool Walking { get; private set; }

    public Player(GameSession session, double x, double y)
    {
        s = session;
        (Body.X, Body.Y) = (x, y);
        (PreviousX, PreviousY) = (x, y);
    }

    public ItemStack Held => Hotbar[Slot];

    /// <summary>Puts the player somewhere at once, standing still.</summary>
    public void StandAt(double x, double y)
    {
        (Body.X, Body.Y, Body.VX, Body.VY) = (x, y, 0, 0);
        (PreviousX, PreviousY) = (x, y);
    }

    public void Step(in PlayerInput input, double dt)
    {
        (PreviousX, PreviousY) = (Body.X, Body.Y);
        if (input.Slot is { } slot && slot >= 0 && slot < Hotbar.Slots) Slot = slot;

        // Walking is a push towards where the intents point, never more than full speed whichever way.
        double mx = input.MoveX, my = input.MoveY, length = Math.Sqrt(mx * mx + my * my);
        if (length > 1) (mx, my) = (mx / length, my / length);
        Walking = length > 0.1;
        if (Walking) Heading = Towards(mx, my, Heading);
        Body.Step(s.World, mx * Speed * Body.Drag, my * Speed * Body.Drag, Body.Drag, dt);

        // What is aimed at, if it is within reach.
        int tx = Num.FloorToInt(input.AimX / World.TS), ty = Num.FloorToInt(input.AimY / World.TS);
        double ax = (tx + 0.5) * World.TS - Body.X, ay = (ty + 0.5) * World.TS - Body.Y;
        Target = ax * ax + ay * ay <= Reach * Reach ? (tx, ty) : null;

        // A wait is over once less than half a tick of it is left, so that 0.35 seconds is 21 ticks and
        // never 22 by the last bit of a sum.
        Wait = Wait - dt < dt / 2 ? 0 : Wait - dt;
        SinceUse += dt;
        if (!input.UseHeld || Wait > 0 || Target == null) return;

        ItemKind held = Held.IsEmpty ? Items.Of(Items.None) : Items.Of(Held.Item);
        if (held.Places.Length > 0)
        {
            if (Tiles.Named(held.Places) is { } kind && s.Building.Place(kind, tx, ty))
            {
                Hotbar.Take(Slot, 1);
                Used(PlaceTime, ax, ay);
            }
            return;
        }

        int harm = Held.IsEmpty ? Items.BareHandHarm : held.Harm;
        if (harm <= 0) return;
        Strike strike = s.Digging.Strike(tx, ty, harm);
        if (strike == Strike.Nothing) return;
        Used(Held.IsEmpty ? Items.BareHandSwing : held.Swing, ax, ay);
        if (strike == Strike.TooWeak)
        {
            // The tool rings off it and the body is thrown back a little.
            double far = Math.Max(1, Math.Sqrt(ax * ax + ay * ay));
            Body.VX -= ax / far * Recoil;
            Body.VY -= ay / far * Recoil;
        }
    }

    void Used(double wait, double towardsX, double towardsY)
    {
        Wait = wait;
        SinceUse = 0;
        if (towardsX != 0 || towardsY != 0) Heading = Towards(towardsX, towardsY, Heading);
    }

    // The heading nearest a direction. Where it is as much one as another, the heading held is kept if it
    // is one of them, so that walking on a diagonal does not flicker between two.
    static Heading Towards(double x, double y, Heading now)
    {
        double across = Math.Abs(x), down = Math.Abs(y);
        Heading side = x > 0 ? Heading.East : Heading.West, front = y > 0 ? Heading.South : Heading.North;
        if (Math.Abs(across - down) < 1e-9) return now == side || now == front ? now : side;
        return across > down ? side : front;
    }
}
