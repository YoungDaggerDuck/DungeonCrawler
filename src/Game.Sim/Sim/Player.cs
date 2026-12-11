// The player: a being that walks where the intents say, faces the way it goes or the way it works, and uses
// what it holds towards where it aims.
//   A thing that places a tile is put down on the tile aimed at, within reach (Building).
//   A bow looses a shot towards the aim point (Flight).
//   A tool or a weapon strikes a blow towards the aim point (Fighting). If the blow hits no creature and the
//   tool can dig, it strikes the tile aimed at, within reach (Digging).
// When its health is gone it lies where it fell for a moment, and then wakes where it started.
// What it carries is in its bag (Bag.cs), whose first row is the hotbar it holds from. A tile too hard for
// the tool held is told to the player as a note.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Player : Being
{
    /// <summary>Walking speed, in art pixels a second: four and a half tiles. Set by feel.</summary>
    public const double Speed = 72;

    /// <summary>How far from the middle of the body the middle of a tile may be and still be worked on, in art pixels.</summary>
    public const double Reach = 2.75 * World.TS;

    /// <summary>The seconds between putting one tile down and the next.</summary>
    public const double PlaceTime = 0.18;

    /// <summary>The speed a body is thrown back with when its tool is too weak for what it struck.</summary>
    public const double Recoil = 60;

    /// <summary>Seconds the player lies dead before waking, and seconds of safety once awake.</summary>
    public const double WakesAfter = 2.5, SafeOnWaking = 1.5;

    /// <summary>The player's health when whole.</summary>
    public const double MostHealth = 100;

    readonly GameSession s;
    readonly double startX, startY;

    // A blow that has begun and not yet landed.
    Swing? swing;

    /// <summary>Everything the player carries; the first row of its slots is the hotbar.</summary>
    public Bag Bag { get; } = new();

    /// <summary>The slot of the hotbar held, counted from 0.</summary>
    public int Slot { get; private set; }

    /// <summary>The tile aimed at, if it is within reach: what a use would work on. The client marks it.</summary>
    public (int X, int Y)? Target { get; private set; }

    /// <summary>Seconds until the next use.</summary>
    public double Wait { get; private set; }

    /// <summary>Seconds since the last strike, shot or placing: the client draws the swing from it.</summary>
    public double SinceUse { get; private set; } = 10;

    /// <summary>True while it is walking.</summary>
    public bool Walking { get; private set; }

    /// <summary>Seconds it has lain dead. 0 while it is alive.</summary>
    public double DeadFor { get; private set; }

    /// <summary>How many times it has died.</summary>
    public int Deaths { get; private set; }

    public Player(GameSession session, double x, double y)
    {
        s = session;
        (startX, startY) = (x, y);
        Id = 0;
        Side = Side.Player;
        MaxHealth = Health = MostHealth;
        HurtRadius = 5;
        Body = new Body { X = x, Y = y, HalfW = 4, HalfH = 3 }; // the feet: 8 wide and 6 deep
        (PreviousX, PreviousY) = (x, y);
    }

    public ItemStack Held => Bag[Slot];

    /// <summary>Where the player wakes after dying: where the session started them.</summary>
    public (double X, double Y) Wake => (startX, startY);

    /// <summary>The player's whole state that decides what happens next: what a save holds of them.</summary>
    public PlayerState Keep()
    {
        var slots = new ItemStack[Bag.Slots];
        for (int i = 0; i < slots.Length; i++) slots[i] = Bag[i];
        return new PlayerState
        {
            X = Body.X, Y = Body.Y, VX = Body.VX, VY = Body.VY, Heading = Heading, Health = Health,
            SafeFor = SafeFor, FlashFor = FlashFor, Slot = Slot, Wait = Wait, SinceUse = SinceUse,
            DeadFor = DeadFor, Deaths = Deaths, Slots = slots, Lifted = Bag.Lifted, LiftedFrom = Bag.LiftedFrom, Swing = swing,
        };
    }

    /// <summary>
    /// Puts the player back as they were kept: where they stand, how they are, what they carry, what they were
    /// doing. What a save could not say (a slot past the bag's end) is let go.
    /// </summary>
    public void Resume(PlayerState state)
    {
        Body.X = state.X;
        Body.Y = state.Y;
        Body.VX = state.VX;
        Body.VY = state.VY;
        Resume(state.Heading, state.SafeFor, state.FlashFor);
        Health = Math.Min(state.Health, MaxHealth);
        Slot = Bag.IsHotbar(state.Slot) ? state.Slot : 0;
        (Wait, SinceUse, DeadFor, Deaths, swing) = (state.Wait, state.SinceUse, state.DeadFor, state.Deaths, state.Swing);
        for (int i = 0; i < Bag.Slots; i++)
            Bag.Put(i, state.Slots != null && i < state.Slots.Length ? state.Slots[i] : ItemStack.Empty);
        Bag.Resume(state.Lifted, state.LiftedFrom);
    }

    /// <summary>Puts the player somewhere at once, standing still.</summary>
    public void StandAt(double x, double y)
    {
        (Body.X, Body.Y, Body.VX, Body.VY) = (x, y, 0, 0);
        (PreviousX, PreviousY) = (x, y);
    }

    public override void WasHit(in Hit hit)
    {
        if (Alive) return;
        // Killed: whatever it was doing stops.
        (DeadFor, Walking, Target, swing) = (0, false, null, null);
        Deaths++;
    }

    public void Step(in PlayerInput input, double dt)
    {
        (PreviousX, PreviousY) = (Body.X, Body.Y);
        StepHits(dt);
        if (!Alive)
        {
            // It lies where it fell, still pushed by what killed it, and then wakes where it started.
            Body.Step(s.World, 0, 0, Body.Drag, dt);
            DeadFor += dt;
            if (DeadFor < WakesAfter) return;
            StandAt(startX, startY);
            (Health, DeadFor, SafeFor, Heading) = (MaxHealth, 0, SafeOnWaking, Heading.South);
            s.Sound("wake", Body.X, Body.Y);
            return;
        }

        if (input.Slot is { } slot && Bag.IsHotbar(slot)) Slot = slot;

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
        if (input.UseHeld && Wait == 0) Use(input, tx, ty);

        // A blow that has begun lands when its time comes: at once for a tool, a moment in for a sword.
        if (swing is { } begun)
        {
            double left = begun.In - dt;
            if (left < dt / 2) Land(begun);
            else swing = begun with { In = left };
        }
    }

    void Use(in PlayerInput input, int tx, int ty)
    {
        ItemKind held = Held.IsEmpty ? Items.Of(Items.None) : Items.Of(Held.Item);
        double dirX = input.AimX - Body.X, dirY = input.AimY - Body.Y;

        if (held.Places.Length > 0)
        {
            if (Target != null && Tiles.Named(held.Places) is { } kind && s.Building.Place(kind, tx, ty))
            {
                Bag.Take(Slot, 1);
                Used(PlaceTime, dirX, dirY);
            }
            return;
        }
        if (Shots.Named(held.Shoots) is { } shot)
        {
            s.Flight.Loose(shot, this, Body.X, Body.Y, dirX, dirY);
            Used(held.Swing, dirX, dirY);
            return;
        }
        BlowKind? blow = Blows.Named(held.Blow);
        if (blow == null && held.Harm <= 0) return;
        // With nothing to dig within reach and nothing to strike with, there is nothing to do.
        if (blow == null && (Target == null || s.Digging.TargetAt(tx, ty) == null)) return;
        swing = new Swing(blow, held.Harm, dirX, dirY, Target, (blow?.LandsAt ?? 0) + GameSession.Tick);
        Used(held.Swing, dirX, dirY);
    }

    void Land(Swing begun)
    {
        swing = null;
        int hit = begun.Blow == null ? 0 : s.Fighting.Blow(this, begun.Blow, begun.DirX, begun.DirY);
        // The blow also strikes the tile aimed at, if it is within reach and no creature was hit.
        if (hit > 0 || begun.Harm <= 0 || begun.Tile is not { } tile) return;
        string? struck = s.Digging.TargetAt(tile.X, tile.Y)?.Kind.Title;
        if (s.Digging.Strike(tile.X, tile.Y, begun.Harm) != Strike.TooWeak) return;
        // The tool rings off it and the body is thrown back a little; the player is told why.
        string tool = Held.IsEmpty ? "bare hands" : Items.Of(Held.Item).Title.ToLowerInvariant();
        s.Note(new Note(NoteKind.TooHard, $"The {struck?.ToLowerInvariant()} is too hard for the {tool}.", Held.Item, X: tile.X, Y: tile.Y));
        double ax = (tile.X + 0.5) * World.TS - Body.X, ay = (tile.Y + 0.5) * World.TS - Body.Y, far = Math.Max(1, Math.Sqrt(ax * ax + ay * ay));
        Body.VX -= ax / far * Recoil;
        Body.VY -= ay / far * Recoil;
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
