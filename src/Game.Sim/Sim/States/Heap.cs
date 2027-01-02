// A heap of bones (decision 0256; the owner chose how it looks, 31 December 2026): one of bones that is struck down falls apart where it stands. What it had about it bursts out of it, and it lies there for a while; then it is dust.
//
// One whose light burns on gets up by itself, unless somebody strikes the heap once more. Any other lies still, until somebody calls it up (Calling.cs): its lights go on, it trembles first, so that one sees it coming, and then it stands, with half its health and nothing more to leave.

using Game.Content;

namespace Game.Sim;

public static class Heap
{
    /// <summary>How long it takes to fall; how long it trembles before it gets up, and how long that takes; how long it lies there at the most, and how much of that it crumbles for: in seconds.</summary>
    public const double FallsFor = 0.62, StirsFor = 0.5, RisesFor = 0.7, LiesFor = 26, CrumblesFor = 0.7;

    /// <summary>How much of its health one has that has got up again.</summary>
    public const double Again = 0.55;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        if (mob.StateTime == 0)
        {
            s.Sounds.At(Cues.BonesFall, mob.Body.X, mob.Body.Y);
            // All that it called up fall with it.
            if (kind.CallsUp)
                for (int i = 0; i < s.Mobs.All.Count; i++)
                    if (s.Mobs.All[i] is { } other && other.CalledBy == mob.Id && other != mob) other.Collapses();
        }
        if (!mob.Lit && mob.Up < 0 && !mob.Spent)
        {
            mob.Spent = true;
            Die.Leaves(mob, kind, s);
        }
        if (mob.Up >= 0)
        {
            mob.Up += dt;
            if (mob.Up < StirsFor + RisesFor) return MobState.Fallen;
            mob.Stands(mob.MaxHealth * Again);
            return MobState.Chase;
        }
        if (mob.Lit && mob.StateTime >= kind.GetsUpAfter) Stirs(mob, s);
        return MobState.Fallen;
    }

    /// <summary>It begins to get up.</summary>
    internal static void Stirs(Mob mob, GameSession s)
    {
        // (Struck as it gets up, it falls again.)
        (mob.Lit, mob.Up, mob.Health) = (true, 0, Math.Max(1, mob.Health));
        s.Sounds.At(Cues.BonesRise, mob.Body.X, mob.Body.Y);
    }

    /// <summary>True once it is dust.</summary>
    public static bool IsDust(Mob mob) => mob.State == MobState.Fallen && !mob.Lit && mob.Up < 0 && mob.StateTime >= LiesFor;

    /// <summary>True for one that somebody could call up now: it has fallen, lies still, and its light is out.</summary>
    public static bool Waits(Mob mob) => mob.State == MobState.Fallen && !mob.Lit && mob.Up < 0 && mob.StateTime is > FallsFor + 0.25 and < LiesFor - CrumblesFor && !mob.Kind.CallsUp;
}
