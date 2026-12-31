// How an old shell goes (OldShells.cs is the hub; decision 0229): at one pace, from corner to corner of the way it has thought out, thinking on when it comes to the end of it; the rock before it breaks, ore falls out of it, and behind it is a way three tiles high where there was none. It stands and waits while whoever woke it is far behind.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class OldShells
{
    /// <summary>How fast it goes, in art pixels a second; how far it goes in all of its six steps; and from how far behind it waits for whoever follows, and until they are how near, in tiles.</summary>
    public const double Pace = 41, Stride = 26, TooFar = 17, NearAgain = 9;

    // It stands: before it goes at all, or because somebody is behind.
    void Waits(OldShell o, double far)
    {
        Shoves(o);
        if (o.Since < StandsFor || !o.Ridden && far > NearAgain) return;
        if (o.Goal == null)
        {
            o.Goal = Knows(o);
            if (o.Goal is null)
            {
                // It knows none that its player does not: it lies down where it is, and is not full.
                s.Note(new Note(NoteKind.Told, "It looks about for a while. You have seen all that it knows"));
                LiesDown(o);
                o.Full = 0;
                return;
            }
        }
        if (o.Along >= o.Route.Count && !Thinks(o))
        {
            LiesDown(o);
            return;
        }
        Turns(o, ShellAct.Walks);
    }

    void Walks(OldShell o, double far, double dt)
    {
        if (!o.Ridden && far > TooFar)
        {
            Turns(o, ShellAct.Stands);
            return;
        }
        double left = Pace * Math.Min(1, 0.35 + o.Since) * dt, before = o.Walked;
        while (left > 0)
        {
            if (o.Along >= o.Route.Count)
            {
                if (Comes(o)) return;
                if (!Thinks(o))
                {
                    LiesDown(o);
                    return;
                }
            }
            (int cx, int cy) = o.Route[o.Along];
            double dx = cx * TS - o.AtX, dy = cy * TS - o.AtY, to = Math.Sqrt(dx * dx + dy * dy);
            if (to < 0.01)
            {
                o.Along++;
                continue;
            }
            // (It turns only when most of its way is another: on a slant it keeps the side it has.)
            if (Math.Abs(dx) > Math.Abs(dy) * 1.2 + 0.01) o.Way = dx > 0 ? Heading.East : Heading.West;
            else if (Math.Abs(dy) > Math.Abs(dx) * 1.2 + 0.01) o.Way = dy > 0 ? Heading.South : Heading.North;
            double by = Math.Min(left, to);
            (o.AtX, o.AtY) = (o.AtX + dx / to * by, o.AtY + dy / to * by);
            o.Walked += by;
            left -= by;
            Clears(o);
        }
        Shoves(o);
        // Its feet come down twice in a stride.
        if (Num.FloorToInt(o.Walked / (Stride / 2)) != Num.FloorToInt(before / (Stride / 2)))
        {
            s.Sounds.At(Cues.ShellSteps, o.AtX, o.AtY + 12);
            Tell(ShellMoment.Steps, o.AtX, o.AtY + 12, 0);
        }
    }

    // True once it is where it was going.
    bool Comes(OldShell o)
    {
        if (o.Goal is not { } goal || !Reached(o, goal)) return false;
        Tell(ShellMoment.Comes, o.AtX, o.AtY, 0);
        s.Sounds.At(Cues.ShellRises, o.AtX, o.AtY);
        LiesDown(o);
        o.Trips++;
        // The first time it has been somewhere a plate comes off its back as it lies down (decision 0247): there is one in a world.
        if (s.Shore.First(Items.Skimmer))
        {
            double dx = s.Player.Body.X - o.AtX, dy = s.Player.Body.Y - o.AtY, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
            Drop plate = s.Drops.Spawn(Items.Skimmer, 1, o.AtX + dx / far * (HalfWide - 4), o.AtY + dy / far * (HalfDeep + 2), dx / far * 70, dy / far * 70);
            (plate.H, plate.VH) = (BackHigh * 0.6, 60);
            s.Note(new Note(NoteKind.Told, "A plate has come off its back"));
        }
        return true;
    }

    // Down it goes, with room round it to walk by.
    void LiesDown(OldShell o)
    {
        if (o.Ridden) Down(o);
        (int cx, int cy) = o.Corner;
        (o.AtX, o.AtY) = (cx * TS, cy * TS);
        for (int y = cy - 3; y <= cy + 2; y++)
            for (int x = cx - 4; x <= cx + 3; x++)
                if (!((x == cx - 4 || x == cx + 3) && (y == cy - 3 || y == cy + 2))) Breaks(o, x, y);
        o.Goal = null;
        o.Route.Clear();
        o.Along = 0;
        Turns(o, ShellAct.Lies);
        Tell(ShellMoment.Lies, o.AtX, o.AtY, 0);
    }

    // What is in its way: four tiles across and three down, and a tile ahead of it.
    void Clears(OldShell o)
    {
        double ax = o.AtX + Ways[(int)o.Way].X * 9, ay = o.AtY + Ways[(int)o.Way].Y * 7;
        int x0 = Num.FloorToInt((Math.Min(o.AtX, ax) - HalfWide + 2) / TS), x1 = Num.FloorToInt((Math.Max(o.AtX, ax) + HalfWide - 2) / TS);
        int y0 = Num.FloorToInt((Math.Min(o.AtY, ay) - HalfDeep - 13) / TS), y1 = Num.FloorToInt((Math.Max(o.AtY, ay) + HalfDeep - 2) / TS);
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++) Breaks(o, x, y);
    }

    // A tile of rock before it is rubble; ore falls out of it; what stands there is pushed over. What it does not go through (Bars) it does not touch.
    void Breaks(OldShell o, int x, int y)
    {
        ushort wall = s.World.GetTile(TileLayer.Wall, x, y), thing = s.World.GetTile(TileLayer.Object, x, y);
        if (wall == Tiles.None && (thing == Tiles.None || !Tiles.Of(thing).Blocks) || Bars(x, y, o.Goal)) return;
        double cx = (x + 0.5) * TS, cy = (y + 0.5) * TS;
        if (wall != Tiles.None)
        {
            TileKind kind = Tiles.Of(wall);
            s.World.SetTile(TileLayer.Wall, x, y, Tiles.None);
            if (Tiles.OreOf(wall) != 0 && Items.Named(kind.Drops) is { } ore) s.Drops.Burst(ore.Id, Luck.Count(s.Random, kind.DropCount, Math.Max(kind.DropCount, kind.DropsUpTo)), cx, cy);
            // Some of it lies about afterwards, at the sides of the way.
            else if (thing == Tiles.None && Hash.Below(x, y, 0x9E71, 9) == 0 && s.World.GetTile(TileLayer.Object, x, y) == Tiles.None) s.World.SetTile(TileLayer.Object, x, y, Hash.Below(x, y, 0x9E72, 3) == 0 ? Tiles.LooseStones : Tiles.StoneChips);
            s.Sounds.At(Cues.ShellBreaks, cx, cy);
            Tell(ShellMoment.Breaks, cx, cy, wall);
        }
        if (thing != Tiles.None && thing != Tiles.OldShellSide && Tiles.Of(thing).Blocks) s.Digging.Strike(x, y, 9999);
    }
}
