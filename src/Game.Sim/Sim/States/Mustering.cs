// Mustering: a chief that has had enough of it calls the others (decision 0263): it throws its head back and roars. Whoever stands by is thrown back by that, though it hurts nobody; and in a moment others of its folk are there (Camps.Musters says from where). It does so once at each of the shares of its health its line names
// (CreatureKind.Musters), and nothing puts it off. While it roars it can be struck as ever.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Mustering
{
    /// <summary>How long it takes, when in it whoever is near is thrown back, and when the others come, in seconds.</summary>
    public const double Lasts = 1.5, Throws = 0.42, Come = 0.85;

    /// <summary>How near one must stand to be thrown back, in tiles, and how hard, in art pixels a second.</summary>
    public const double Within = 3.4;
    const double Push = 330;

    /// <summary>Whether it calls them now.</summary>
    internal static bool Wants(Mob mob) => mob.Mustered < mob.Kind.Musters.Length && mob.Health <= mob.Kind.Musters[mob.Mustered] * mob.MaxHealth && mob.Held <= 0;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        double t = mob.StateTime;
        if (t == 0) s.Sounds.At(Cues.GoblinRoars, mob.Body.X, mob.Body.Y);
        if (t < Throws && t + dt >= Throws)
        {
            Player player = s.Player;
            double dx = player.Body.X - mob.Body.X, dy = player.Body.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy), much = 1 - 0.5 * far / (Within * World.TS);
            if (player.Alive && far < Within * World.TS && far > 1e-6 && !player.Bag.Firm) (player.Body.VX, player.Body.VY) = (player.Body.VX + dx / far * Push * much, player.Body.VY + dy / far * Push * much);
        }
        if (t < Come && t + dt >= Come)
        {
            int many = kind.MustersMany.Length == 0 ? 2 : kind.MustersMany[Math.Min(mob.Mustered, kind.MustersMany.Length - 1)];
            mob.Mustered++;
            s.Camps.Musters(mob, many);
        }
        if (t < Lasts) return MobState.Calls;
        mob.Rest = Math.Max(mob.Rest, 0.3);
        return MobState.Chase;
    }
}
