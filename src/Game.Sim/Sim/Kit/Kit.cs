// What the chests of the lands hold beside something to wear, once it is used (decision 0236; the items are Content's Items.Useful.cs, what is thrown of them Shots.cs, and what a draught does the player's own: Player.Draughts.cs).
//   Kit.Blasts.cs   bombs that lie and go off, jars of fire that burst, a berry that sticks where it was thrown
//   Kit.Straw.cs    the straw man, for whom they all go
//   Kit.Wren.cs     the wren, that fights beside whoever called it
//   Kit.Bridge.cs   a bridge that rolls out over water, or over nothing
//   Kit.Map.cs      the torn map, and the chest it tells of
//   Kit.Cranes.cs   three cranes of paper that go round whoever threw them up, and dive (decision 0247)
//
// It is one small state, saved and hashed, but for the bombs, which are only hashed.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Kit(GameSession session)
{
    const int TS = World.TS;

    readonly GameSession s = session;

    /// <summary>Raised for what is to be seen: what it was, where in art pixels, and a number that says more (KitMoment).</summary>
    public event Action<KitMoment, double, double, int>? Told;

    internal void Tell(KitMoment what, double x, double y, int more = 0)
    {
        if (CueOf(what) is { Length: > 0 } cue) s.Sounds.At(cue, x, y);
        Told?.Invoke(what, x, y, more);
    }

    static string CueOf(KitMoment what) => what switch
    {
        KitMoment.BombBursts => Cues.BombBursts, KitMoment.StrawUp => Cues.StrawUp, KitMoment.StrawFalls => Cues.StrawFalls,
        KitMoment.WrenComes => Cues.WrenComes, KitMoment.WrenPecks => Cues.WrenPecks, KitMoment.WrenGoes => Cues.WrenGoes,
        KitMoment.BridgeRolls => Cues.BridgeRolls, KitMoment.BridgeLies => Cues.BridgeLies, KitMoment.MapRead => Cues.MapRead,
        KitMoment.HatchetBursts => Cues.ColdGoesOut, KitMoment.PickBursts => Cues.BombBursts,
        KitMoment.LeavesCling => Cues.LeavesCling, KitMoment.LeavesFly => Cues.LeavesFly, KitMoment.WearsOff => Cues.DraughtFades, KitMoment.WoreOff => Cues.DraughtEnds, KitMoment.Sinks => Cues.WashedOut,
        KitMoment.CranesUp => Cues.CranesUp, KitMoment.CraneDives => Cues.CraneDives, KitMoment.CraneUnfolds => Cues.CraneUnfolds, KitMoment.CraneFolds => Cues.CraneFolds,
        _ => "",
    };

    /// <summary>Somebody has drunk one.</summary>
    internal void Drunk(Draught what)
    {
        s.Sounds.At(what switch { Draught.Stoneskin => Cues.DraughtStone, Draught.Berserk => Cues.DraughtRage, _ => Cues.DraughtDrunk }, s.Player.Body.X, s.Player.Body.Y);
        Told?.Invoke(KitMoment.Drunk, s.Player.Body.X, s.Player.Body.Y, (int)what);
    }

    /// <summary>One of them is used, pointed at a place. It says whether anything came of it.</summary>
    public bool Use(Trick trick, double aimX, double aimY) => trick switch
    {
        Trick.Draws => SetsUp(aimX, aimY),
        Trick.Wren => Calls(),
        Trick.Bridges => Rolls(aimX, aimY),
        Trick.Tells => Reads(),
        Trick.Cranes => ThrowsUp(),
        _ => false,
    };

    /// <summary>One tick.</summary>
    public void Step(double dt)
    {
        StepBombs(dt);
        StepStraw(dt);
        StepWren(dt);
        StepBridge(dt);
        StepMaps();
        StepCranes(dt);
    }

    // ---- what is kept ----

    public KitKept Keep() => new([.. straw.Select(static m => (m.Body.X, m.Body.Y, m.Health, m.Left))], Wren, Bridge, [.. buried]) { Cranes = [.. cranes], CranesRest = cranesRest };

    internal void Resume(KitKept kept)
    {
        straw.Clear();
        foreach ((double x, double y, double health, double left) in kept.Straw)
            straw.Add(new StrawMan(this, NextId++, x, y) { Health = health, Left = left });
        (Wren, Bridge) = (kept.Wren, kept.Bridge);
        buried.Clear();
        buried.AddRange(kept.Buried);
        cranes.Clear();
        cranes.AddRange(kept.Cranes);
        cranesRest = kept.CranesRest;
    }

    internal ulong Mixed(ulong h)
    {
        foreach (LitBomb bomb in bombs) h = Hashing.Mix(Hashing.Mix(Hashing.Mix(h, bomb.X), bomb.Y), bomb.Left);
        foreach (StrawMan man in straw) h = Hashing.Mix(Hashing.Mix(Hashing.Mix(Hashing.Mix(h, man.Body.X), man.Body.Y), man.Health), man.Left);
        if (Wren is { } w)
            foreach (double v in (ReadOnlySpan<double>)[w.X, w.Y, w.VX, w.VY, w.Left, w.Up, w.After, w.Since]) h = Hashing.Mix(h, v);
        if (Bridge is { } b) h = Hashing.Mix(Hashing.Mix(Hashing.Mix(h, ((ulong)(uint)b.X << 32) | (uint)b.Y), ((ulong)(uint)(b.WayX + 1) << 40) | ((ulong)(uint)(b.WayY + 1) << 32) | ((ulong)(uint)b.Laid << 16) | (uint)b.Long), b.Since);
        foreach (PaperCrane c in cranes)
            foreach (double v in (ReadOnlySpan<double>)[c.Place, c.X, c.Y, c.H, c.Since, c.Dives, c.After, c.FromX, c.FromY, c.FromH, c.ToX, c.ToY]) h = Hashing.Mix(h, v);
        if (cranesRest != 0) h = Hashing.Mix(h, cranesRest);
        foreach (BuriedAt at in buried) h = Hashing.Mix(h, ((ulong)(uint)at.X << 33) ^ ((ulong)(uint)at.Y << 1) ^ (at.Marked ? 1UL : 0));
        return h;
    }
}
