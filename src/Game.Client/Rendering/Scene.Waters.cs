// The pools and springs near the player (decision 0128; Scene.cs is the hub): found by their tiles four times a second, made a row at a time, moved on by the clock, and let go once they are far. What touches them is here: whoever walks along
// their very edge, and a drop now and then. Nothing here decides anything.

using Engine;
using Game.Art.Terrain;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>The waters near the player that move: read by the renderer.</summary>
    public List<OpenWater> Waters { get; } = [];

    /// <summary>The open sea of the world that is shown (decision 0162): kept round the player here, painted by the renderer.</summary>
    public OpenSea? Sea { get; private set; }

    // How far off a water is looked for, and past which it is let go, in tiles across and down; and how many there are at once, the nearest.
    const int WatersFrom = Rings.Ready, WatersTo = Rings.Leaves;
    public const int WatersMost = 20;

    readonly WaterScratch waterRoom = new();

    /// <summary>How many rows of whoever stands at a place are under the water there, up from their feet: none on dry land nor on boards laid over the water, more the farther in, to the shins; in the open sea (decision 0162), and in a spring one walks into (decision 0237).</summary>
    public int Wades(double x, double y)
    {
        double out_ = Sea?.Out(x, y - 1) ?? 0;
        for (int k = 0; k < Waters.Count && out_ <= 0; k++)
            if (Waters[k].Wades && Waters[k].Holds(Num.FloorToInt(x / World.TS), Num.FloorToInt((y - 1) / World.TS))) out_ = Waters[k].Deep(x, y - 1);
        return Math.Clamp((int)(out_ / 3), 0, WadesTo);
    }

    /// <summary>How deep anybody wades, in rows of their picture; and how much lower they stand for each two of those.</summary>
    public const int WadesTo = 4;

    // Whether a rectangle of the world, in its art pixels, is seen in this frame or may be in the next second: a water where nobody looks need not go on (its waves are taken up again as it comes near), which is a millisecond a frame where there are many.
    const double SoonSeen = 5 * World.TS;

    bool Watching(double left, double top, double wide, double high) =>
        left < PlayerX + seenX + SoonSeen && left + wide > PlayerX - seenX - SoonSeen && top < PlayerY + seenY + SoonSeen && top + high > PlayerY - seenY - SoonSeen;

    World? seaOf;

    // The open sea of the world that is shown, kept round the player: before anybody is put into the frame, since whoever stands in it is seen in it.
    void KeepSea(GameSession session)
    {
        if (seaOf != session.World)
        {
            Sea?.Leave();
            (Sea, seaOf) = (new OpenSea(session.World, TerrainLooks.HomeWater), session.World);
        }
        Sea!.Prepare(Num.FloorToInt(PlayerX / World.TS), Num.FloorToInt(PlayerY / World.TS));
    }

    double watersLook;
    readonly Mulberry32 waterChance = new(0x3A7E);
    World? watersOf;

    void AddWaters(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        if (watersOf != session.World)
        {
            Waters.Clear();
            if (watersOf != null) watersOf.TileChanged -= OnWaterChanged;
            (watersOf, watersLook) = (session.World, double.NegativeInfinity);
            watersOf.TileChanged += OnWaterChanged;
        }
        if (session.Clock >= watersLook || session.Clock < watersLook - 1)
        {
            watersLook = session.Clock + 0.25;
            FindWaters(session);
        }
        foreach (OpenWater water in Waters)
        {
            if (!water.Ready)
            {
                water.Make();
                break;
            }
            if (Watching(water.Left, water.Top, water.Wide, water.High)) water.Surface!.Step(clock * water.Pace);
        }
        Stirs(session);
        AddShoreLife(session, clock);
        // Something falls in now and then, or comes up from below (not in a sea, that has waves enough): a drop to every forty tiles each four seconds or so.
        foreach (OpenWater water in Waters)
            if (water.Ready && !water.HasSurf && !water.Thick && waterChance.Below(60 * 4 * 40) < water.Tiled)
            {
                double x = water.Left + waterChance.Between(0.0, 1.0) * water.Wide, y = water.Top + waterChance.Between(0.0, 1.0) * water.High;
                if (water.Wet(x, y)) water.Surface!.Drop(clock * water.Pace, x, y, waterChance.Between(0.4, 0.8), 3);
            }
    }

    // Where a water is, or right beside it, the ground has become another: it is looked for afresh, as it is now.
    void OnWaterChanged(TileChange change)
    {
        if (change.Layer != TileLayer.Ground) return;
        for (int k = Waters.Count - 1; k >= 0; k--)
        {
            OpenWater water = Waters[k];
            if (!water.Holds(change.X, change.Y) && !water.Holds(change.X - 1, change.Y) && !water.Holds(change.X + 1, change.Y) && !water.Holds(change.X, change.Y - 1) && !water.Holds(change.X, change.Y + 1)) continue;
            Waters.RemoveAt(k);
            watersLook = double.NegativeInfinity;
        }
    }

    // Whoever walks in a spring pushes its water before them: every sixth tick or so while they do.
    long stirredAt;

    void Stirs(GameSession session)
    {
        Player player = session.Player;
        double x = player.Body.X, y = player.Body.Y + player.Body.HalfH - 2;
        if (session.TickNo / 6 == stirredAt || !player.Alive || player.Body.VX * player.Body.VX + player.Body.VY * player.Body.VY < 100) return;
        stirredAt = session.TickNo / 6;
        for (int k = 0; k < Waters.Count; k++)
            if (Waters[k].Wades && Waters[k].Ready && Waters[k].Wet(x, y)) Waters[k].Surface!.Press(x, y, 0.75, 4);
    }

    // Waters that are not all in the world yet, by the tiles found of them, and how many chunks had come when they were looked at: they are tried again only when another has.
    readonly List<(int X0, int Y0, int X1, int Y1)> notWhole = [];
    int notWholeAt = -1;

    void FindWaters(GameSession session)
    {
        World world = session.World;
        int px = Num.FloorToInt(PlayerX / World.TS), py = Num.FloorToInt(PlayerY / World.TS), come = session.Generation.Made + session.Keeping.BroughtBack;
        for (int k = Waters.Count - 1; k >= 0; k--)
            if (Waters[k].Away(px, py) > WatersTo) Waters.RemoveAt(k);
        foreach (OpenWater water in Waters) if (water.Ready) water.Look();
        if (come != notWholeAt) notWhole.Clear();
        notWholeAt = come;
        // Ring by ring outwards, so that the nearest is made first; every other tile each way: no water is narrower than two (decision 0089).
        for (int ring = 0; ring <= WatersFrom; ring += 2)
            for (int ty = py - ring; ty <= py + ring; ty += 2)
                for (int tx = px - ring; tx <= px + ring; tx += Math.Abs(ty - py) == ring ? 2 : Math.Max(2, 2 * ring))
                {
                    if (OpenWater.LivingAt(world, tx, ty) == null || Known(tx, ty)) continue;
                    if (Waters.Count >= WatersMost)
                    {
                        // The farthest makes room for one that is nearer.
                        int far = 0;
                        for (int k = 1; k < Waters.Count; k++)
                            if (Waters[k].Away(px, py) > Waters[far].Away(px, py)) far = k;
                        if (Waters[far].Away(px, py) <= ring) return;
                        Waters.RemoveAt(far);
                    }
                    if (OpenWater.Of(world, art, tx, ty, out var found, waterRoom) is { } water) Waters.Add(water);
                    else notWhole.Add(found);
                }
    }

    bool Known(int tx, int ty)
    {
        foreach (OpenWater water in Waters) if (water.Owns(tx, ty)) return true;
        foreach ((int x0, int y0, int x1, int y1) in notWhole) if (tx >= x0 && ty >= y0 && tx <= x1 && ty <= y1) return true;
        return false;
    }
}
