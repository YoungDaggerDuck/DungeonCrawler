// Those a goblin chief calls to its help (Camps.cs is the hub; decision 0263; States/Mustering.cs says when): they come out at the doors of the huts that still stand, one after another, whoever slept through all that; and with no hut left, out of the dark round the clearing. They are no part of the camp: nobody waits for them to come back, and
// they are let go as any goblin is that roams. So whoever breaks the huts first has them come from farther off, and later.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Camps
{
    /// <summary>How far off they come from where there is no hut, in tiles, nearest and farthest; and in how many ways they are looked for.</summary>
    const double DarkFrom = 6, DarkTo = 9;
    const int DarkWays = 16;

    /// <summary>So many of its folk come to somebody's help.</summary>
    internal void Musters(Mob chief, int many)
    {
        Camp? c = Of(chief.Camp);
        CreatureKind kind = Creatures.Named(c?.Setting.Posts[0].WhoIn(c.Land) ?? "goblin")!;
        double half = kind.Radius * TS - 1;
        int homes = 0, first = s.Random.Below(DarkWays);
        for (int k = 0; c != null && k < c.Setting.Homes.Length; k++)
            if (HomeUp(c, k)) homes++;
        for (int n = 0; n < many; n++)
        {
            (double x, double y)? at = null;
            if (homes > 0)
            {
                int left = n % homes;
                for (int k = 0; k < c!.Setting.Homes.Length; k++)
                {
                    if (!HomeUp(c, k) || left-- > 0) continue;
                    (double dx, double dy) = DoorOf(c, k);
                    if (Wayfinding.Open(s.World, Num.FloorToInt(dx / TS), Num.FloorToInt(dy / TS))) at = (dx + 5 * (n / homes) - 2, dy);
                    break;
                }
            }
            for (int k = 0; at == null && k < DarkWays; k++)
            {
                double turn = (first + n * 5 + k) % DarkWays * 2 * Math.PI / DarkWays, off = (DarkTo - (DarkTo - DarkFrom) * (k & 3) / 3) * TS, x = s.Player.Body.X + StableMath.Cos(turn) * off, y = s.Player.Body.Y + StableMath.Sin(turn) * off;
                if (Wayfinding.Open(s.World, Num.FloorToInt(x / TS), Num.FloorToInt(y / TS)) && Collision.Clear(s.World, s.Player.Body.X, s.Player.Body.Y, x, y)) at = (x, y);
            }
            if (at is not { } there) continue;
            Mob mob = s.Mobs.Spawn(kind.Id, there.x, there.y - half, roaming: true);
            mob.Enter(MobState.Chase);
            Ploys.Notices(mob, s);
            // (One after another.)
            (mob.Held, mob.Rest) = (0.25 + 0.3 * n, Math.Max(mob.Rest, 0.8 + 0.4 * n));
            Tell(CampMoment.ComesOut, there.x, there.y, mob.Id);
        }
    }
}
