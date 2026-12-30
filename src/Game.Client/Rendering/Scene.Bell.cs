// The great bell as a frame shows it (decision 0234; Scene.cs is the hub; Game.Sim's Sites.Bell.cs says when it was rung). It swings, and slower and slower comes to rest. Its note goes out as a ring of light over floor and rock alike; behind it, for a
// moment, every cave has an outline, seen through whatever lies between; and what answers it shines for some seconds in a colour of its own: ore as its metal, a chest as gold.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba BellLight = new(255, 226, 158), BellEcho = new(178, 206, 236), BellChest = new(255, 214, 96);

    // For how long a cave's outline is seen after the note has gone by, and for how long what answers shines, in seconds.
    const double EchoFor = 2.4, AnswersFor = 7;

    void AttachBell(GameSession session)
    {
        session.Sites.Told += (moment, x, y, _) =>
        {
            if (moment != SiteMoment.BellRings) return;
            (gulpShakes, gulpShakesBy) = (session.Clock, 1.3);
            for (int k = 0; k < 12; k++) Trickle(x + fishChance.Between(-90.0, 90.0), y + fishChance.Between(-60.0, 60.0), 5);
            bursts.Add((x, y - 18, session.Clock, 7, 1.1, BellLight));
            Listens(session, Num.FloorToInt(x / World.TS), Num.FloorToInt((y - 1) / World.TS));
        };
    }

    // What will answer: one of each kind to a patch of rock four tiles square, with how far off it is, in tiles; and how many of them have been heard.
    readonly List<(double X, double Y, double Far, Rgba Tone, double Note, bool Chest)> answers = [];
    int heard;

    void Listens(GameSession session, int bx, int by)
    {
        answers.Clear();
        heard = 0;
        var had = new HashSet<(int, int, int)>();
        World world = session.World;
        for (int dy = -Sites.BellHeard; dy <= Sites.BellHeard; dy++)
            for (int dx = -Sites.BellHeard; dx <= Sites.BellHeard; dx++)
            {
                double far = Math.Sqrt(dx * dx + dy * dy);
                if (far < 2 || far > Sites.BellHeard) continue;
                int tx = bx + dx, ty = by + dy;
                ushort wall = world.GetTile(TileLayer.Wall, tx, ty), thing = wall == Tiles.None ? world.GetTile(TileLayer.Object, tx, ty) : wall;
                if (!Sites.Answers(wall, thing, world.GetState(TileLayer.Object, tx, ty))) continue;
                bool chest = wall == Tiles.None && Tiles.IsHomeChest(thing);
                if (!had.Add((Num.FloorDiv(tx, 4), Num.FloorDiv(ty, 4), chest ? -1 : (int)Tiles.OreOf(thing)))) continue;
                answers.Add(((tx + 0.5) * World.TS, (ty + 0.5) * World.TS, far, chest ? BellChest : BellTone(thing), chest ? 1.335 : BellPitch(thing), chest));
            }
        answers.Sort(static (a, b) => a.Far.CompareTo(b.Far));
    }

    // They come back as they went out: a light each, on a straight way through the rock to the bell, the near ones first; and each is a small note as it comes home.
    void AddAnswers(SiteBell bell, double since)
    {
        double bx = (bell.X + 0.5) * World.TS, by = (bell.Y + 1) * World.TS - 20;
        for (int k = 0; k < answers.Count; k++)
        {
            (double x, double y, double far, Rgba tone, double note, bool chest) = answers[k];
            double takes = far / Sites.BellGoes, u = (since - takes) / takes;
            if (u < 0) break;
            if (u >= 1)
            {
                if (k < heard) continue;
                heard = k + 1;
                if (u > 1.2) continue;
                Said.Add((Cues.BellAnswers, bx, by, chest ? 1.0 : 0.7, note));
                Temple.Dust.Burst(bx, by + 20, chest ? 12 : 5, 40, 50, 0.6, [tone, White], chest ? 2 : 1, 18, shines: true);
                continue;
            }
            for (int back = 0; back < 14; back++)
            {
                double v = Math.Max(0, u - back * 0.42 / Math.Max(4, far)), px = Num.Lerp(x, bx, v), py = Num.Lerp(y, by, v) + 3 * Math.Sin(v * 9 + k);
                if (Math.Abs(px - PlayerX) > seenX + 8 || Math.Abs(py - PlayerY) > seenY + 8) continue;
                Temple.Lights.Add(new TempleView.Point(Math.Round(px), Math.Round(py), back == 0 ? White : tone, (1 - back / 14.0) * 0.95, back == 0 ? 3 : back < (chest ? 6 : 4) ? 2 : 1));
                if (back == 0) Shines_(px, py, chest ? 2.6 : 1.7, tone, 0.8);
            }
        }
    }

    static double BellPitch(ushort tile) => Tiles.OreOf(tile) switch
    {
        OreOf.Copper => 1.0, OreOf.Tin => 1.189, OreOf.Coal => 0.667, OreOf.Iron => 0.75, OreOf.Lodestone => 0.891, _ => 1.498,
    };

    void AddBells(GameSession session, double between)
    {
        int px = Num.FloorToInt(PlayerX / World.TS), py = Num.FloorToInt(PlayerY / World.TS);
        // (There is one in some thousand tiles: looked for by the place it hangs in, which is asked for chunk by chunk.)
        List<(int X, int Y)> hang = BellsNear(session, px, py);
        for (int k = 0; k < hang.Count; k++)
        {
            (int x, int y) = hang[k];
            double since = session.Sites.HumsFor(x, y) is >= 0 and var hums ? hums + between * GameSession.Tick : -1, swing = since < 0 || since > 11 ? 0 : 2.6 * Math.Sin(since * Math.Tau / 1.5) * Math.Exp(-since / 3.6);
            int way = Math.Clamp((int)Math.Round(swing), -2, 2);
            Picture look = art.GreatBells[way >= 0 ? way : 2 - way];
            PixelCanvas shade = art.Shadow(46);
            Movers.Add(new Mover
            {
                Picture = look.Colour, OriginX = look.OriginX, OriginY = look.OriginY, X = (x + 0.5) * World.TS, Y = (y + 1) * World.TS - 1, Order = 0, Id = 7_697_000 + (x & 0xFF), Cast = shade, CastX = -shade.Width / 2 + 3, CastY = -6 - shade.Height / 2,
            });
        }
        for (int k = 0; k < session.Sites.Bells.Count; k++)
        {
            SiteBell bell = session.Sites.Bells[k];
            double since = bell.For + between * GameSession.Tick;
            if (since > Sites.BellHeard / Sites.BellGoes + AnswersFor) continue;
            AddNote(session, bell, since);
            AddAnswers(bell, since);
        }
    }

    // Those near enough to be seen, looked for again when somebody has come into another chunk.
    readonly List<(int X, int Y)> bellsNear = [];
    (int, int)? bellsAt;

    List<(int X, int Y)> BellsNear(GameSession session, int px, int py)
    {
        (int, int) at = (Num.FloorDiv(px, 8), Num.FloorDiv(py, 8));
        if (bellsAt == at) return bellsNear;
        bellsAt = at;
        bellsNear.Clear();
        for (int y = py - Rings.Ready; y <= py + Rings.Ready; y++)
            for (int x = px - Rings.Ready; x <= px + Rings.Ready; x++)
                if (session.World.GetTile(TileLayer.Object, x, y) == Tiles.GreatBell) bellsNear.Add((x, y));
        return bellsNear;
    }

    // What its note does to what is in view.
    void AddNote(GameSession session, SiteBell bell, double since)
    {
        double bx = (bell.X + 0.5) * World.TS, by = (bell.Y + 0.4) * World.TS, r = since * Sites.BellGoes * World.TS;
        World world = session.World;
        // The ring itself, and a fainter one behind it.
        for (int k = 0; k < 2; k++)
        {
            double ring = r - 20 * k, much = (k == 0 ? 0.85 : 0.35) * Math.Clamp(1.15 - ring / (Sites.BellHeard * World.TS), 0, 1);
            if (ring < 6 || ring > Sites.BellHeard * World.TS) continue;
            int steps = (int)Math.Min(1400, ring * Math.Tau / 2.4);
            for (int n = 0; n < steps; n++)
            {
                (double sin, double cos) = Math.SinCos(n * Math.Tau / steps);
                double x = bx + cos * ring, y = by + sin * ring * 0.94;
                if (Math.Abs(x - PlayerX) > seenX + 24 || Math.Abs(y - PlayerY) > seenY + 24) continue;
                Temple.Lights.Add(new TempleView.Point(Math.Round(x), Math.Round(y), BellLight, much * (n % 3 == 0 ? 1 : 0.55), k == 0 ? 2 : 1));
            }
        }
        int x0 = Num.FloorToInt((PlayerX - seenX) / World.TS) - 1, x1 = Num.FloorToInt((PlayerX + seenX) / World.TS) + 1, y0 = Num.FloorToInt((PlayerY - seenY) / World.TS) - 1, y1 = Num.FloorToInt((PlayerY + seenY) / World.TS) + 1;
        for (int ty = y0; ty <= y1; ty++)
            for (int tx = x0; tx <= x1; tx++)
            {
                double dx = tx - bell.X, dy = ty - bell.Y, far = Math.Sqrt(dx * dx + dy * dy), ago = since - far / Sites.BellGoes;
                if (ago < 0 || ago > AnswersFor || far > Sites.BellHeard) continue;
                ushort wall = world.GetTile(TileLayer.Wall, tx, ty), thing = wall == Tiles.None ? world.GetTile(TileLayer.Object, tx, ty) : wall;
                if (ago < EchoFor && wall != Tiles.None) Outline(world, tx, ty, 0.9 * (1 - ago / EchoFor));
                if (!Sites.Answers(wall, thing, world.GetState(TileLayer.Object, tx, ty))) continue;
                // It flares up as the note comes to it, and glows on, breathing.
                double own = Hash.Hash2(tx, ty, 0xBE11), much = Math.Min(1, ago / 0.12) * Math.Pow(1 - ago / AnswersFor, 0.8) * (0.72 + 0.28 * Math.Sin(ago * 5 + own * 6.3));
                bool chest = wall == Tiles.None && Tiles.IsHomeChest(thing);
                if (chest && Tiles.PartOf(thing, world.GetState(TileLayer.Object, tx, ty)).East != 0) continue;
                Rgba tone = chest ? BellChest : BellTone(thing);
                double cx = (tx + (chest ? 1.0 : 0.5)) * World.TS + (chest ? 0 : Math.Round(5 * own - 2.5)), cy = (ty + 0.5) * World.TS - (wall != Tiles.None ? Look.TopRise + 1 : 5);
                Star(cx, cy, 1 + (int)Math.Round((chest ? 4 : 2.4) * much), tone, much);
                Shines_(cx, cy, (chest ? 2.6 : 1.5) * (0.6 + 0.4 * much), tone, 0.75 * much);
            }
    }

    // The line between rock and what is hollow, along the sides of a tile of rock.
    void Outline(World world, int tx, int ty, double much)
    {
        for (int side = 0; side < 4; side++)
        {
            (int ox, int oy) = side switch { 0 => (1, 0), 1 => (-1, 0), 2 => (0, 1), _ => (0, -1) };
            if (world.IsWall(tx + ox, ty + oy) || world.ChunkAt(tx + ox, ty + oy) == null) continue;
            for (int k = 0; k < World.TS; k++)
            {
                double x = tx * World.TS + (ox > 0 ? World.TS : ox < 0 ? 0 : k), y = ty * World.TS + (oy > 0 ? World.TS : oy < 0 ? 0 : k) - Look.TopRise;
                Temple.Lights.Add(new TempleView.Point(x, y, BellEcho, much * (k % 3 == 0 ? 1 : 0.6)));
            }
        }
    }

    static Rgba BellTone(ushort tile) => Tiles.OreOf(tile) switch
    {
        OreOf.Copper => new Rgba(255, 158, 92), OreOf.Tin => new Rgba(176, 214, 255), OreOf.Coal => new Rgba(206, 208, 228), OreOf.Iron => new Rgba(255, 196, 168), OreOf.Lodestone => new Rgba(134, 164, 255), _ => tile is >= Tiles.GemWallFirst and < Tiles.GemWallFirst + Gems.Count ? gemTones[tile - Tiles.GemWallFirst] : new Rgba(236, 156, 255),
    };

    // Of each gem, in the order of Gems: ruby, topaz, emerald, aquamarine, sapphire, amethyst, moonstone.
    static readonly Rgba[] gemTones = [new(255, 96, 104), new(255, 206, 92), new(104, 236, 128), new(112, 234, 226), new(108, 150, 255), new(206, 128, 255), new(226, 236, 255)];
}
