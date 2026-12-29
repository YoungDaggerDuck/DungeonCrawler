// What is called with things from the shore (ItemKind.Calls; Shore.cs is the hub; decision 0168). A shell horn: whatever hunts the player within its reach stands still for a while. A gull whistle: three gulls come out of the sky, one after another, onto what is pointed at, or whatever of the kind is nearest to that. A sea chart: the coast round
// about goes on the player's map, row by row, as if somebody were drawing it.

using Engine;
using Game.Content;
using Game.Gen;

namespace Game.Sim;

public sealed partial class Shore
{
    /// <summary>How far a horn is heard, in tiles, and for how long what hears it stands still, in seconds.</summary>
    public const double HornReach = 10, HornHolds = 3.5;

    /// <summary>How many gulls come, after how many ticks the first strikes, how many ticks apart they are, for how long one is seen after it has struck; how far off the player they can be sent and how far from there they look for somebody, in tiles; and what one does.</summary>
    public const int Gulls = 3, GullsIn = 44, GullsApart = 13, GullLeaves = 46;
    public const double GullsReach = 12, GullsLook = 3.5, GullHarm = 13, GullPush = 120, GullRadius = 0.95;

    /// <summary>How far round it a chart shows the coast, in tiles, how wide a band of it, land and sea, and how many rows of it are drawn a tick.</summary>
    public const int ChartReach = 260, ChartLand = 16, ChartSea = 26, ChartRows = 3;

    readonly List<GullDive> gulls = [];
    ShoreChart? chart;

    /// <summary>The gulls in the air.</summary>
    public IReadOnlyList<GullDive> InTheAir => gulls;

    /// <summary>The player calls with what they hold. It says whether anything came of it.</summary>
    internal bool Calls(ItemKind held, double aimX, double aimY)
    {
        Player player = s.Player;
        switch (held.Calls)
        {
            case "horn":
                s.Sounds.At(Cues.HornBlown, player.Body.X, player.Body.Y);
                Told?.Invoke(ShoreMoment.HornBlown, player.Body.X, player.Body.Y, Tiles.None);
                double reach = HornReach * TS;
                foreach (Mob mob in s.Mobs.All)
                {
                    double dx = mob.Body.X - player.Body.X, dy = mob.Body.Y - player.Body.Y;
                    if (mob.Alive && Sides.Hostile(player.Side, mob.Side) && dx * dx + dy * dy <= reach * reach) mob.Held = Math.Max(mob.Held, HornHolds);
                }
                return true;
            case "gulls":
                double ax = aimX - player.Body.X, ay = aimY - player.Body.Y, far = Math.Sqrt(ax * ax + ay * ay), most = GullsReach * TS;
                if (far > most) (aimX, aimY) = (player.Body.X + ax / far * most, player.Body.Y + ay / far * most);
                s.Sounds.At(Cues.WhistleBlown, player.Body.X, player.Body.Y);
                Told?.Invoke(ShoreMoment.GullsCalled, aimX, aimY, Tiles.None);
                for (int k = 0; k < Gulls; k++) gulls.Add(new GullDive { X = aimX, Y = aimY, In = GullsIn + k * GullsApart, Way = k % 2 == 0 ? 1 : -1 });
                return true;
            case "chart":
                int x = Num.FloorToInt(player.Body.X / TS), y = Num.FloorToInt(player.Body.Y / TS);
                if (s.Generation.Plan?.Map.Island is not { } island || island.Home(x, y) || Math.Abs(island.Shore(x, y)) > ChartReach * 0.8)
                {
                    s.Note(new Note(NoteKind.Told, "There is no sea near here to hold it against"));
                    return false;
                }
                chart = new ShoreChart(x, y, -ChartReach);
                s.Sounds.At(Cues.ChartUnrolled, player.Body.X, player.Body.Y);
                Told?.Invoke(ShoreMoment.ChartUnrolled, player.Body.X, player.Body.Y, Tiles.None);
                player.Bag.Take(player.Slot, 1);
                return true;
            default: return false;
        }
    }

    // Each gull has eyes for somebody of its own as long as there are enough of them; it goes with whoever it is after, and strikes whatever is where it comes down.
    void StepGulls()
    {
        for (int k = gulls.Count - 1; k >= 0; k--)
        {
            GullDive g = gulls[k];
            g.In--;
            if (g.In < -GullLeaves)
            {
                gulls.RemoveAt(k);
                continue;
            }
            if (g.In < 0) continue;
            Mob? after = g.After == 0 ? null : s.Mobs.All.FirstOrDefault(m => m.Id == g.After && m.Alive);
            if (after == null && Prey(g) is { } found) (after, g.After) = (found, found.Id);
            if (after != null) (g.X, g.Y) = (after.Body.X, after.Body.Y);
            if (g.In > 0) continue;
            double reach = GullRadius * TS;
            foreach (Being target in s.Fighting.Near(g.X - reach, g.Y - reach, g.X + reach, g.Y + reach).ToArray())
            {
                if (!Sides.Hostile(s.Player.Side, target.Side)) continue;
                double dx = target.Body.X - g.X, dy = target.Body.Y - g.Y;
                if (Math.Sqrt(dx * dx + dy * dy) > reach + target.HurtRadius) continue;
                if (s.Fighting.Land(target, new Hit(GullHarm * s.Player.Times(Skill.Ranged) * (1 + s.Player.Bag.FromRings(RingGift.Ranged)), g.Way * GullPush, GullPush * 0.3, s.Player))) s.Player.Train(Skill.Ranged, Skills.RangedExperience);
            }
            s.Sounds.At(Cues.GullStrikes, g.X, g.Y);
            Told?.Invoke(ShoreMoment.GullStrikes, g.X, g.Y, Tiles.None);
        }
    }

    // Whom a gull goes for: the nearest to where it was sent that no other is after; or, if there is none such, the nearest.
    Mob? Prey(GullDive g)
    {
        Mob? best = null;
        double least = double.MaxValue, look = GullsLook * TS;
        foreach (Mob mob in s.Mobs.All)
        {
            if (!mob.Alive || !Sides.Hostile(s.Player.Side, mob.Side)) continue;
            double dx = mob.Body.X - g.X, dy = mob.Body.Y - g.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > look) continue;
            foreach (GullDive other in gulls)
                if (other != g && other.In > 0 && other.After == mob.Id) far += look;
            if (far < least) (least, best) = (far, mob);
        }
        return best;
    }

    // The next rows of a chart: the band of the coast in them, wherever the player has seen nothing themselves.
    void StepChart()
    {
        if (chart is not { } c) return;
        if (s.Generation.Plan is not { } plan || plan.Map.Island is not { } island || c.Row > ChartReach)
        {
            chart = null;
            return;
        }
        for (int row = c.Row; row < c.Row + ChartRows && row <= ChartReach; row++)
        {
            int half = (int)Math.Sqrt((double)ChartReach * ChartReach - (double)row * row);
            for (int x = c.X - half; x <= c.X + half; x++)
            {
                int y = c.Y + row;
                if (s.Chart.At(x, y) != Tiles.None || island.Home(x, y)) continue;
                double far = island.Shore(x, y);
                if (far > ChartLand || far < -ChartSea) continue;
                BiomeAt at = plan.Map.At(x, y);
                // The sand and the sea by their own grounds; on the land behind them the coast's rock, and nothing of what lies in it.
                ushort shown = plan.Rules.Biomes[at.Biome].Kind.Flat ? plan.Rules.Biomes[at.Biome].Ground : at.Coast != 0 ? Tiles.SaltstoneWall : Tiles.None;
                if (shown != Tiles.None) s.Chart.Draw(x, y, shown);
            }
        }
        chart = c with { Row = c.Row + ChartRows };
    }
}
