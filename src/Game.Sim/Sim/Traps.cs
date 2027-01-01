// Jaws that somebody has laid out (decision 0266; off a snapper: "rarely its jaws, a trap to set"): whatever of the wild steps on them is bitten and held for a while, and then they are shut, and open again by themselves, as what was picked grows again (Growths.cs). Nothing that flies is caught, and a beast as heavy as a hill is held for half as long.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Traps
{
    public const double Harm = 42, Holds = 2.6;

    /// <summary>A creature has moved: are its feet on such a thing?</summary>
    internal static void Steps(Mob mob, GameSession s)
    {
        if (!mob.Alive || mob.Side != Side.Wild || mob.Airborne || mob.Kind.Flies || mob.Kind.Rooted) return;
        int tx = Num.FloorToInt(mob.Body.X / World.TS), ty = Num.FloorToInt((mob.Body.Y + mob.Body.HalfH - 1) / World.TS);
        if (s.World.GetTile(TileLayer.Object, tx, ty) != Tiles.SnapTrap) return;
        s.World.SetTile(TileLayer.Object, tx, ty, Tiles.SnapTrapShut);
        s.Sounds.At(Cues.TrapSnaps, mob.Body.X, mob.Body.Y);
        mob.SafeFor = 0;
        s.Fighting.Land(mob, new Hit(Harm, 0, 0, s.Player, Breaks: true));
        if (mob.Alive) mob.Held = Math.Max(mob.Held, mob.Kind.Steady ? Holds / 2 : Holds);
    }
}
