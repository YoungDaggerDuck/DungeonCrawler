// What rain does where it falls (decision 0269): a small cloud's, as it goes along over somebody, and the one out of a bottle. Torches in it go out, and light again by themselves once they are dry (Growths); a fire on the ground is gone; whoever burns does not any more; fish bite sooner; and what grows there
// is the sooner grown.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Rain(GameSession s)
{
    /// <summary>How often it is seen to what it does, in ticks; and how many ticks' growth each of those is worth.</summary>
    public const int Every = 12, Grows = 12 * 11;

    /// <summary>How much sooner fish bite in it.</summary>
    public const double BitesSooner = 0.8;

    // How often the sound of it begins again, in ticks: a little before the last has gone.
    const int Sounds = 84;

    public void Step()
    {
        if (s.TickNo % Sounds == 0) Heard();
        if (s.TickNo % Every != 0) return;
        foreach (Mob mob in s.Mobs.All)
            if (mob.Kind.Rains > 0 && mob.Alive && mob.State != MobState.Idle) Falls(mob.Body.X, mob.Body.Y + mob.Body.HalfH, mob.Kind.Rains);
        for (int i = 0; i < s.Clouds.All.Count; i++)
            if (s.Clouds.All[i] is { Kind.Rains: true, Bites: true } cloud) Falls(cloud.X, cloud.Y, cloud.Kind.ReachAt(cloud.Age));
    }

    void Heard()
    {
        foreach (Mob mob in s.Mobs.All)
            if (mob.Kind.Rains > 0 && mob.Alive && mob.State != MobState.Idle) s.Sounds.At(Cues.RainFalls, mob.Body.X, mob.Body.Y, 0.55);
        for (int i = 0; i < s.Clouds.All.Count; i++)
            if (s.Clouds.All[i] is { Kind.Rains: true, Bites: true } cloud) s.Sounds.At(Cues.RainFalls, cloud.X, cloud.Y, 0.8);
    }

    /// <summary>Whether it rains at a place.</summary>
    public bool At(double x, double y)
    {
        foreach (Mob mob in s.Mobs.All)
            if (mob.Kind.Rains > 0 && mob.Alive && mob.State != MobState.Idle && Within(mob.Body.X, mob.Body.Y + mob.Body.HalfH, mob.Kind.Rains, x, y)) return true;
        for (int i = 0; i < s.Clouds.All.Count; i++)
            if (s.Clouds.All[i] is { Kind.Rains: true, Bites: true } cloud && Within(cloud.X, cloud.Y, cloud.Kind.ReachAt(cloud.Age), x, y)) return true;
        return false;
    }

    static bool Within(double atX, double atY, double reach, double x, double y) => (x - atX) * (x - atX) + (y - atY) * (y - atY) * 1.5 < reach * World.TS * reach * World.TS;

    void Falls(double x, double y, double reach)
    {
        s.Fires.Douses(x, y, reach);
        if (Within(x, y, reach, s.Player.Body.X, s.Player.Body.Y + s.Player.Body.HalfH)) s.Player.Doused();
        int x0 = Num.FloorToInt(x / World.TS - reach), x1 = Num.FloorToInt(x / World.TS + reach), y0 = Num.FloorToInt(y / World.TS - reach), y1 = Num.FloorToInt(y / World.TS + reach);
        for (int ty = y0; ty <= y1; ty++)
            for (int tx = x0; tx <= x1; tx++)
            {
                if (!Within(x, y, reach, (tx + 0.5) * World.TS, (ty + 0.5) * World.TS)) continue;
                if (s.World.GetTile(TileLayer.Object, tx, ty) == Tiles.Torch)
                {
                    s.World.SetTile(TileLayer.Object, tx, ty, Tiles.WetTorch);
                    s.Sounds.At(Cues.FireHisses, (tx + 0.5) * World.TS, (ty + 0.5) * World.TS);
                }
                else s.Growth.Hastens(tx, ty, Grows);
            }
    }
}
