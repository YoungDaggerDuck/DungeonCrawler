// The pools and springs near the player (decision 0128; Scene.cs is the hub): found by their tiles four times a second, made a row at a time, moved on by the clock, and let go once they are far. What touches them is here: whoever walks along
// their very edge, and a drop now and then. Nothing here decides anything.

using Engine;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>The waters near the player that move: read by the renderer.</summary>
    public List<OpenWater> Waters { get; } = [];

    // How far off a water is looked for, and past which it is let go, in tiles across and down.
    const int WatersFrom = 30, WatersTo = 44;

    double watersLook;
    readonly Mulberry32 waterChance = new(0x3A7E);
    World? watersOf;

    void AddWaters(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        if (watersOf != session.World)
        {
            Waters.Clear();
            (watersOf, watersLook) = (session.World, double.NegativeInfinity);
        }
        if (session.Clock >= watersLook || session.Clock < watersLook - 1)
        {
            watersLook = session.Clock + 0.25;
            FindWaters(session.World);
        }
        foreach (OpenWater water in Waters)
        {
            if (!water.Ready)
            {
                water.Make();
                break;
            }
            water.Surface!.Step(clock);
        }
        AddShoreLife(session, clock);
        // Something falls in now and then, or comes up from below (not in a sea, that has waves enough): a drop to every forty tiles each four seconds or so.
        foreach (OpenWater water in Waters)
            if (water.Ready && !water.HasSurf && waterChance.Below(60 * 4 * 40) < water.Tiled)
            {
                double x = water.Left + waterChance.Between(0.0, 1.0) * water.Wide, y = water.Top + waterChance.Between(0.0, 1.0) * water.High;
                if (water.Wet(x, y)) water.Surface!.Drop(clock, x, y, waterChance.Between(0.4, 0.8), 3);
            }
    }

    void FindWaters(World world)
    {
        int px = Num.FloorToInt(PlayerX / World.TS), py = Num.FloorToInt(PlayerY / World.TS);
        Waters.RemoveAll(w => px < w.TileX - WatersTo || py < w.TileY - WatersTo || px > w.TileX + w.TilesWide + WatersTo || py > w.TileY + w.TilesHigh + WatersTo);
        foreach (OpenWater water in Waters) if (water.Ready) water.Look();
        // Every other tile each way: no water is narrower than two (decision 0089).
        for (int ty = py - WatersFrom; ty <= py + WatersFrom; ty += 2)
            for (int tx = px - WatersFrom; tx <= px + WatersFrom; tx += 2)
            {
                if (Waters.Count >= 8 || OpenWater.LivingAt(world, tx, ty) == null || Known(tx, ty)) continue;
                if (OpenWater.Of(world, art, tx, ty) is { } water) Waters.Add(water);
            }
    }

    bool Known(int tx, int ty)
    {
        foreach (OpenWater water in Waters) if (water.Holds(tx, ty)) return true;
        return false;
    }
}
