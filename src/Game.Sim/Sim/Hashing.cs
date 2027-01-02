// Numbers for comparing runs of the simulation (GameSession.Hash, IChunkKeeper.Hash): the whole state of each
// thing that decides what happens next, mixed into one number. Two sessions that should be the same, such as
// one played straight through and one saved, loaded and played on, are compared by them.
//
// What is only for drawing (where a thing was a tick ago, the tile aimed at, whether the player walks) is
// worked out afresh each tick, and is left out.

using Game.Content;

namespace Game.Sim;

public static class Hashing
{
    public static ulong Mix(ulong h, ulong v) => (h ^ v) * 1099511628211UL + (h >> 29);

    public static ulong Mix(ulong h, double v) => Mix(h, BitConverter.DoubleToUInt64Bits(v));

    /// <summary>A creature's whole state: its body, its health and timers, its state and that state's own record, whether it roams and how long it has been far.</summary>
    public static ulong Mob(ulong h, Mob mob)
    {
        h = Mix(h, ((ulong)(uint)mob.Id << 32) | ((ulong)mob.Kind.Id << 8) | (uint)mob.State);
        h = Body(h, mob);
        h = Mix(h, mob.StateTime);
        h = Mix(h, mob.Rest);
        h = Mix(h, mob.Wander.X);
        h = Mix(h, mob.Wander.Y);
        h = Mix(h, mob.Wander.For);
        h = Mix(h, mob.Unseen);
        h = Mix(h, mob.Strike.X);
        h = Mix(h, mob.Strike.Y);
        h = Mix(h, (ulong)(uint)mob.FarFor);
        if (mob.Lived > 0) h = Mix(h, mob.Lived);
        if (mob.Held > 0) h = Mix(h, mob.Held);
        if (mob.Leafy > 0) h = Mix(h, (mob.Iced ? -340 : -300) - mob.Leafy);
        if (mob.VenomedFor > 0) h = Mix(h, -2300 - mob.VenomedFor);
        if (mob.Fury > 0) h = Mix(h, -900 - mob.Fury);
        if (mob.StungFor > 0) h = Mix(h, -600 - mob.StungFor - 10 * mob.Stings);
        if (mob.BoundFor > 0) h = Mix(h, -700 - mob.BoundFor);
        if (mob.ChilledFor > 0) h = Mix(h, -1900 - mob.ChilledFor);
        if (mob.BlinkRest > 0) h = Mix(h, -1100 - mob.BlinkRest);
        if (mob.Slipping > 0) h = Mix(h, -1500 - mob.Slipping);
        if (mob.OfWater) h = Mix(h, 0xE3BF);
        if (mob.Upward) h = Mix(h, 0x5A21);
        if (mob.Out > 0) h = Mix(h, -1300 - mob.Out);
        if (mob.Stunned) h = Mix(h, 0x57A1);
        if (mob.Kind.Tether > 0 || mob.Kind.Sinks || mob.Kind.Fancies != Fancy.None) h = Mix(Mix(h, mob.Root.X), mob.Root.Y);
        if (mob.Kind.Moves.Length > 0) h = Mix(h, 0x3E50UL << 32 | (ulong)(uint)(mob.Move + 1) | (ulong)(uint)(mob.Before + 1) << 8 | (ulong)(uint)mob.Mustered << 16);
        if (mob.Kind.Heaps | mob.Kind.Mends | mob.Kind.Horn && (mob.State == MobState.Fallen || mob.Spent || mob.CalledBy != 0 || mob.Calling != 0))
            h = Mix(Mix(h, mob.Up), 0xB04EUL | (mob.Lit ? 1UL << 20 : 0) | (mob.Spent ? 1UL << 21 : 0) | (ulong)(uint)(mob.CalledBy ^ mob.Calling << 9) << 24);
        if (mob.Camp > 0) h = Mix(h, (ulong)(uint)mob.Camp | (ulong)(uint)mob.Post << 16 | (mob.Asleep ? 1UL << 24 : 0) | (mob.Inside ? 1UL << 25 : 0) | (mob.Perched ? 1UL << 26 : 0) | (ulong)(uint)mob.Purse << 32);
        if (!mob.Kind.Critter)
        {
            h = Mix(h, mob.Mind.For);
            h = Mix(h, mob.Mind.Off);
            h = Mix(h, mob.SinceTurn);
            h = Mix(h, (ulong)(uint)mob.Mind.Is | (mob.Mind.Way > 0 ? 16UL : 0) | (mob.Met ? 32UL : 0) | (mob.Heels ? 64UL : 0) | (mob.Roused ? 128UL : 0) | (ulong)(uint)mob.Struck << 8 | (ulong)(uint)mob.Taken << 24);
        }
        if (mob.Kind.Hops != null)
        {
            h = Mix(h, mob.Hop.For);
            h = Mix(h, mob.Hop.X);
            h = Mix(h, mob.Hop.Y);
            if (mob.Zig != 1) h = Mix(h, 0x216UL);
            h = Mix(h, (ulong)(uint)mob.Grip);
        }
        return Mix(h, (mob.Strike.Lunged ? 1UL : 0) | (mob.Strike.Landed ? 2UL : 0) | (mob.Roaming ? 4UL : 0));
    }

    /// <summary>What every being has: where it is and how fast it goes, which way it faces, its health and what follows a hit.</summary>
    public static ulong Body(ulong h, Being being)
    {
        h = Mix(h, being.Body.X);
        h = Mix(h, being.Body.Y);
        h = Mix(h, being.Body.VX);
        h = Mix(h, being.Body.VY);
        h = Mix(h, (ulong)being.Heading);
        h = Mix(h, being.Health);
        h = Mix(h, being.SafeFor);
        return Mix(h, being.FlashFor);
    }

    /// <summary>The player's whole state (PlayerState), and where they wake.</summary>
    public static ulong Player(ulong h, PlayerState p, (double X, double Y) wake)
    {
        h = Mix(h, p.X);
        h = Mix(h, p.Y);
        h = Mix(h, p.VX);
        h = Mix(h, p.VY);
        h = Mix(h, (ulong)p.Heading);
        h = Mix(h, p.Health);
        h = Mix(h, p.SafeFor);
        h = Mix(h, p.FlashFor);
        h = Mix(h, ((ulong)(uint)p.Slot << 32) | (uint)p.Deaths);
        h = Mix(h, p.Wait);
        h = Mix(h, p.SinceUse);
        h = Mix(h, p.DeadFor);
        h = Mix(h, wake.X);
        h = Mix(h, wake.Y);
        foreach (ItemStack stack in p.Slots) h = Mix(h, ((ulong)stack.Item << 32) | (uint)stack.Count);
        h = Mix(h, ((ulong)p.Lifted.Item << 48) | ((ulong)(ushort)(short)p.LiftedFrom << 32) | (uint)p.Lifted.Count);
        h = Mix(h, p.Glow);
        foreach (int xp in p.Experience) h = Mix(h, (ulong)(uint)xp);
        h = Mix(h, p.Walked);
        // No hold is 0, and a hold its tick and one more: a tick is never negative, so the two never meet.
        h = Mix(h, p.HeldSince is { } since ? (ulong)since + 1 : 0);
        if (p.HeldFloor) h = Mix(h, 0xF100);
        if (p.InRow != 0) h = Mix(h, (ulong)(0x20244 + p.InRow * 65536 + p.RowOf));
        if (p.HeldSpent) h = Mix(h, 0x59E47);
        if (p.DrawnFor != 0) h = Mix(h, -500 - p.DrawnFor);
        if (p.Hearts != 0) h = Mix(h, 0x4EA27UL + (ulong)(uint)p.Hearts);
        if (p.Mending != 0) h = Mix(h, p.Mending);
        if (p.RingMending != 0) h = Mix(h, -2 - p.RingMending);
        if (p.Home is { } home) h = Mix(Mix(h, home.X), home.Y);
        if (p.Fed != 0) h = Mix(h, -1 - p.Fed);
        if (p.Quick != 0) h = Mix(h, -9000 - p.Quick);
        if (p.Sore != 0) h = Mix(h, p.Sore);
        if (p.MealFor != 0) h = Mix(Mix(h, 0x3EA1UL + (ulong)(uint)p.Meal), p.MealFor);
        if (p.Draughts is { } drunk)
            for (int k = 0; k < drunk.Length; k++)
                if (drunk[k] > 0) h = Mix(Mix(h, 0xD4A6UL + (ulong)k), drunk[k]);
        if (p.Ailing is { } ailing)
            for (int k = 0; k < ailing.Length; k++)
                if (ailing[k] > 0) h = Mix(Mix(h, 0xA117UL + (ulong)k), ailing[k]);
        if (p.StillFor != 0) h = Mix(h, -150 - p.StillFor);
        if (p.RunFor != 0) h = Mix(h, -170 - p.RunFor);
        if (p.LastDry is { } dry) h = Mix(Mix(h, dry.X), dry.Y);
        if (p.RavensRest != 0) h = Mix(h, -90000 - p.RavensRest);
        if (p.RavensSince is { } ravens)
            foreach (double v in (ReadOnlySpan<double>)[ravens, p.RavensFrom.X, p.RavensFrom.Y, p.RavensTo.X, p.RavensTo.Y]) h = Mix(h, v);
        if (p.GoingRest != 0) h = Mix(h, -70000 - p.GoingRest);
        if (p.Going is { Kind: not GoingKind.None } g)
        {
            h = Mix(h, 0x601UL + (ulong)g.Kind);
            foreach (double v in (ReadOnlySpan<double>)[g.Since, g.Lasts, g.FromX, g.FromY, g.ToX, g.ToY, g.AtX, g.AtY]) h = Mix(h, v);
        }
        if (p.Second is { Kind: not GoingKind.None } line)
        {
            h = Mix(h, 0x611UL + (ulong)line.Kind);
            foreach (double v in (ReadOnlySpan<double>)[line.Since, line.Lasts, line.FromX, line.FromY, line.ToX, line.ToY, line.AtX, line.AtY]) h = Mix(h, v);
        }
        if (p.SwallowedBy != 0) h = Mix(h, 0x5A110UL + (ulong)(uint)p.SwallowedBy);
        if (p.Swing is not { } swing) return Mix(h, 0x5A1UL);
        h = Mix(h, (ulong)Array.IndexOf(Blows.All, swing.Blow) + 1);
        h = Mix(h, (ulong)(uint)swing.Harm);
        h = Mix(h, swing.DirX);
        h = Mix(h, swing.DirY);
        h = Mix(h, swing.Tile is { } tile ? ((ulong)(uint)tile.X << 32) | (uint)tile.Y : 0x7E11UL);
        h = Mix(h, swing.In);
        h = Mix(h, swing.Met);
        h = Mix(h, (ulong)(uint)swing.Side << 1 | (swing.Came ? 1UL : 0));
        foreach (int hit in swing.Hits ?? []) h = Mix(h, (ulong)(uint)hit);
        return h;
    }

    /// <summary>A shot's whole state, with its owner and what it has hit by their numbers.</summary>
    public static ulong Shot(ulong h, Shot shot)
    {
        h = Mix(h, ((ulong)(uint)shot.Id << 32) | (uint)Array.IndexOf(Shots.All, shot.Kind));
        h = Mix(h, shot.X);
        h = Mix(h, shot.Y);
        h = Mix(h, shot.DirX);
        h = Mix(h, shot.DirY);
        h = Mix(h, shot.Life);
        h = Mix(h, ((ulong)(uint)shot.BouncesLeft << 32) | (uint)shot.Bounced);
        h = Mix(h, (ulong)(uint)shot.Owner.Id);
        if (shot.Pace != 1 || shot.Bend != 0) h = Mix(Mix(h, shot.Pace), shot.Bend);
        if (shot.Kind.Leaps > 0)
        {
            h = Mix(h, (ulong)(uint)shot.Leapt);
            h = Mix(h, shot.LeapFor);
            h = Mix(h, shot.LeapLasts);
        }
        if (shot.Skipped != 0) h = Mix(h, 0x5C1BUL + (ulong)(uint)shot.Skipped);
        if (shot.Carried != 0) h = Mix(h, shot.Carried);
        if (shot.Caught is { } caught) h = Mix(h, 0xCA06UL + (ulong)(uint)caught.Id);
        foreach (Being struck in shot.Struck) h = Mix(h, (ulong)(uint)struck.Id);
        return h;
    }

    /// <summary>A drop's whole state.</summary>
    public static ulong Drop(ulong h, Drop drop)
    {
        h = Mix(h, ((ulong)(uint)drop.Id << 32) | drop.Item);
        h = Mix(h, (ulong)(uint)drop.Count);
        h = Mix(h, drop.Body.X);
        h = Mix(h, drop.Body.Y);
        h = Mix(h, drop.Body.VX);
        h = Mix(h, drop.Body.VY);
        h = Mix(h, drop.H);
        h = Mix(h, drop.VH);
        h = Mix(h, drop.TakenAfter);
        return Mix(h, drop.Age);
    }

    /// <summary>
    /// A chunk put away with what stood in it. Each holds its own place, so a keeper adds them up and needs no
    /// order.
    /// </summary>
    public static ulong Kept(KeptChunk kept)
    {
        ulong h = kept.Chunk.Hash();
        foreach (Mob mob in kept.Mobs) h = Mob(h, mob);
        h = Mix(h, 0xD509UL);
        foreach (Drop drop in kept.Drops) h = Drop(h, drop);
        return h * 0x9E3779B97F4A7C15UL;
    }
}
