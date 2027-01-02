// What is left of a great foe, shown at the head of the window while somebody fights it (decision 0253; the owner, 30 December 2026: "Bosses should generally have health bars!"). A great foe is a creature whose line says so (CreatureKind.Boss), from when it is roused, or one of the fights that are a system of
// their own: the waking stone, the slime that ate a chest, the Stranger and what he turns into. Whoever looks at a bar sees how much is left, what the last blow took, pale for a moment, and where the fight changes, a line across it.
//
// It is the interface's alone: read from the session each frame, kept here, and saved nowhere. Two at the most are shown, the nearer first.

using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed class BossBars
{
    /// <summary>The most that are shown at once.</summary>
    public const int Most = 2;

    /// <summary>How far off a creature may be, in tiles, and its bar still be shown; how long what a blow took stays pale, how fast it goes then (a share of the bar a second), and how long a bar takes to come or to go.</summary>
    const double Within = 24, StaysPale = 0.4, PaleGoes = 0.8, Comes = 0.25, StaysAfter = 0.7;

    // The fights there is one of have numbers below nought, creatures their own.
    const int TheStone = -1, TheGulp = -2, TheStranger = -3, TheKing = -4;

    readonly BossBar[] bars = [new(), new()];

    /// <summary>How many are shown, and each of them, from the head of the window down.</summary>
    public int Count => bars[0].Key == 0 ? 0 : bars[1].Key == 0 ? 1 : 2;
    public BossBar this[int i] => bars[i];

    /// <summary>Forgets all of them: in another world.</summary>
    public void Clear()
    {
        foreach (BossBar bar in bars) bar.Clear();
    }

    /// <summary>Reads who is there, a frame of so many seconds on.</summary>
    public void Read(GameSession s, double seconds)
    {
        foreach (BossBar bar in bars) bar.Here = false;
        ReadStone(s);
        ReadStranger(s);
        ReadGulp(s);
        ReadCreatures(s);
        foreach (BossBar bar in bars)
        {
            if (bar.Key == 0) continue;
            bar.GoneFor = bar.Here ? 0 : bar.GoneFor + seconds;
            bar.Seen = Math.Clamp(bar.Seen + (bar.GoneFor <= StaysAfter ? seconds : -seconds) / Comes, 0, 1);
            bar.Quiet += seconds;
            for (int k = 0; k < bar.Parts; k++)
            {
                if (bar.Pale[k] < bar.Left[k]) bar.Pale[k] = bar.Left[k];
                else if (bar.Quiet > StaysPale) bar.Pale[k] = Math.Max(bar.Left[k], bar.Pale[k] - PaleGoes * seconds);
            }
            if (bar.Seen == 0 && !bar.Here) bar.Clear();
        }
        // What is left stands at the head.
        if (bars[0].Key == 0 && bars[1].Key != 0) (bars[0], bars[1]) = (bars[1], bars[0]);
    }

    // The bar of a foe that is there: the one it has, or a new one, its whole length there from the first; nothing if there is no room for another.
    BossBar? Of(int key, string name, BossLook look, int parts)
    {
        BossBar? bar = bars[0].Key == key ? bars[0] : bars[1].Key == key ? bars[1] : bars[0].Key == 0 ? bars[0] : bars[1].Key == 0 ? bars[1] : null;
        if (bar == null) return null;
        if (bar.Key != key || bar.Parts != parts)
        {
            bar.Clear();
            (bar.Key, bar.Parts) = (key, parts);
            for (int k = 0; k < parts; k++) (bar.Weight[k], bar.Left[k], bar.Pale[k]) = (1.0 / parts, 0, 0);
        }
        (bar.Name, bar.Look, bar.Here, bar.Marks) = (name, look, true, 0);
        return bar;
    }

    static void Set(BossBar bar, int part, double left)
    {
        left = Math.Clamp(left, 0, 1);
        if (left < bar.Left[part] - 1e-9) bar.Quiet = 0;
        bar.Left[part] = left;
    }

    static void Mark(BossBar bar, double at)
    {
        if (at is > 0.01 and < 0.99 && bar.Marks < BossBar.MostMarks) bar.At[bar.Marks++] = at;
    }

    // The waking stone is freed and never hurt (decision 0122): its bar is what binds it, a cuff, the mask and a cuff, each as much of it as it holds.
    void ReadStone(GameSession s)
    {
        if (s.Waking is not { Awake: true, State: { } st } || Of(TheStone, "The waking stone", BossLook.Stone, 3) is not { } bar) return;
        const double mask = Waking.Pieces * Waking.PieceHolds, all = mask + 2 * Waking.CuffHolds;
        (bar.Weight[0], bar.Weight[1], bar.Weight[2]) = (Waking.CuffHolds / all, mask / all, Waking.CuffHolds / all);
        Set(bar, 0, st.Hands[0].Cuff / Waking.CuffHolds);
        Set(bar, 1, st.Mask / mask);
        Set(bar, 2, st.Hands[1].Cuff / Waking.CuffHolds);
    }

    // The Stranger (decision 0149), in three thirds; and when he is not done after all, what he has turned into, in two (0152).
    void ReadStranger(GameSession s)
    {
        if (s.Dare is not { On: true, State: { Act: not DareAct.Leaves } st }) return;
        bool crowned = Dare.IsCrowned(st);
        (int from, int to) = crowned ? (Dare.Crowned, Dare.Parts) : (0, Dare.Crowned);
        if (Of(crowned ? TheKing : TheStranger, crowned ? "The raven king" : "The Stranger", crowned ? BossLook.King : BossLook.Skull, 1) is not { } bar) return;
        double least = Dare.LeftAfter(to - 1), all = Dare.LeftAfter(from) + Dare.HoldsIn(from) - least;
        Set(bar, 0, Dare.Beaten(st) ? 0 : (st.Him.Health - least) / all);
        for (int part = from; part < to - 1; part++) Mark(bar, (Dare.LeftAfter(part) - least) / all);
    }

    // The slime that ate a chest (decision 0218): the line is where it tears loose (0223).
    void ReadGulp(GameSession s)
    {
        if (s.Gulps is not { State: { } st } || st.Act == GulpAct.Sleeps || Of(TheGulp, "The slime that ate a chest", BossLook.Gulp, 1) is not { } bar) return;
        Set(bar, 0, st.Self.Alive ? st.Self.Health / Gulps.Holds : 0);
        Mark(bar, Gulps.LooseFrom);
    }

    void ReadCreatures(GameSession s)
    {
        // Those that have a bar already keep it; then the nearest of the others, for as long as there is room.
        // (By number: a walk through them as a list would make something new each frame.)
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
            if (all[i] is var mob && mob.Kind.Boss && (bars[0].Key == mob.Id || bars[1].Key == mob.Id) && Shown(s, mob)) Read(mob);
        while (Count < Most)
        {
            Mob? nearest = null;
            double least = double.PositiveInfinity;
            for (int i = 0; i < all.Count; i++)
            {
                Mob mob = all[i];
                if (!mob.Kind.Boss || !mob.Alive || mob.Id == bars[0].Key || mob.Id == bars[1].Key || !Shown(s, mob)) continue;
                double far = Far(s, mob);
                if (far < least) (nearest, least) = (mob, far);
            }
            if (nearest == null) break;
            Read(nearest);
        }
    }

    void Read(Mob mob)
    {
        if (Of(mob.Id, mob.Kind.Title, mob.Kind.Id == Creatures.PetalQueen ? BossLook.Queen : mob.Kind.Id == Creatures.GoblinChief ? BossLook.Goblin : BossLook.Raven, 1) is not { } bar) return;
        Set(bar, 0, mob.Alive ? mob.Health / mob.MaxHealth : 0);
        // (Where it calls others to its help.)
        for (int k = 0; k < mob.Kind.Musters.Length; k++) Mark(bar, mob.Kind.Musters[k]);
    }

    // Roused, or hurt already, and not far off.
    static bool Shown(GameSession s, Mob mob) => Far(s, mob) <= Within * Worlds.World.TS && (mob.State is not MobState.Idle || mob.Health < mob.MaxHealth);

    static double Far(GameSession s, Mob mob) => Math.Sqrt((mob.Body.X - s.Player.Body.X) * (mob.Body.X - s.Player.Body.X) + (mob.Body.Y - s.Player.Body.Y) * (mob.Body.Y - s.Player.Body.Y));
}
