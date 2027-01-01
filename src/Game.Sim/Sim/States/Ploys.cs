// What a creature does between its blows (decision 0171), by its manner (Game.Content's Manners): it goes round whoever it is after, so far off as it has a mind to; now and then it changes its mind, and goes the other way about, or nearer, or stands and looks at them; when it is rested and has its turn it comes in; after its blow it gets away, some way or a long
// way, backwards or with its tail turned. All of that is drawn from the session's chances a mind at a time, never each tick, so that it does what it does for a while and never trembles; and each of a kind does it a little faster, farther off or longer than the next, by its number (Mob.Own).
//
// Where all of that takes it is told as a way towards whoever it is after and a way round them; what is in its way turns it about. Out of each other's way they keep by themselves (Crowd.cs).

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Ploys
{
    /// <summary>The chance that it goes a good deal farther off than it mostly does; how near another ahead of it may come as it goes round before it turns about, in quarters of the way round, and how much more room there has to be behind it.</summary>
    const double Farther = 0.2, Ahead = 0.55, Behind = 0.5;

    /// <summary>How fast one goes that is impatient, in art pixels a second: a little slower than the player.</summary>
    const double Hurries = 66;

    /// <summary>How long it stands and looks, how long it takes getting away at the most, and how long it runs when it slinks off to lie in wait: in seconds.</summary>
    const double LooksFrom = 0.35, LooksTo = 0.95, BacksFor = 1.5, SlinksFor = 2.4;

    /// <summary>How far it goes when it runs, in tiles; and for how long it springs back, in seconds, and how fast, in art pixels a second: some two tiles.</summary>
    const double RunsTo = 4.8;
    public const double SpringsFor = 0.27;
    const double SpringsAt = 142;

    /// <summary>How much surer one is to strike back for each blow it has taken since its own last one.</summary>
    const double MoreEach = 0.3;

    /// <summary>How long before it is ready one that goes round turns its eyes on them, in seconds: whoever watches it sees it coming.</summary>
    const double LooksUp = 0.4;

    /// <summary>How long one is dazed that was struck out of its blow, in seconds, after the moment any hit costs it.</summary>
    public const double DazedFor = 0.7;

    /// <summary>For how long one stands and laughs that has hit somebody and got away, in seconds; and how near they may come before it has had enough of that, in tiles.</summary>
    public const double JeersFor = 1.05;
    const double JeersUntil = 1.5;

    /// <summary>As it notices somebody: what it is at first, and how long it waits before its first blow.</summary>
    internal static void Notices(Mob mob, GameSession s)
    {
        MannerKind m = mob.Manner;
        (mob.Struck, mob.Taken, mob.Met, mob.Heels, mob.Roused) = (0, 0, false, false, false);
        mob.Mind = (Ploy.Comes, 0, (mob.Id & 1) == 0 ? 1 : -1, 0);
        if (!m.Thinks) return;
        if (m.FirstTo > 0)
        {
            // From when it is there: the way to them is added.
            Body to = s.Company.QuarryOf(mob, out _).Body;
            double far = Math.Sqrt((to.X - mob.Body.X) * (to.X - mob.Body.X) + (to.Y - mob.Body.Y) * (to.Y - mob.Body.Y)) - m.To * World.TS;
            mob.Rest = Math.Max(mob.Rest, s.Random.Between(m.FirstFrom, m.FirstTo) + Math.Max(0, far) / mob.Kind.Speed);
        }
        Changes(mob, m, s, mayLook: false);
    }

    // It changes its mind: it stands and looks, or goes round, one way or the other, so far off and for so long.
    static void Changes(Mob mob, MannerKind m, GameSession s, bool mayLook = true)
    {
        int way = Way(mob, m, s, 0.62);
        double off = Off(m.From, m.To, s) * (1 + 0.1 * mob.Own(1));
        bool looks = mayLook && s.Random.Chance(m.Looks);
        mob.Mind = looks ? (Ploy.Looks, s.Random.Between(LooksFrom, LooksTo), way, off) : (Ploy.Rounds, s.Random.Between(m.MindFrom, m.MindTo), way, off);
    }

    // Which way about: to where nobody is, if there is a good deal more room one way than the other; or else the way it goes, at such a chance, or the other.
    static int Way(Mob mob, MannerKind m, GameSession s, double same)
    {
        int way = s.Random.Chance(same) ? mob.Mind.Way : -mob.Mind.Way;
        (double plus, double minus) = Crowd.Room(mob, s.Company.QuarryOf(mob, out _).Body, s);
        return Math.Abs(plus - minus) > 0.3 && s.Random.Chance(m.Spreads) ? plus > minus ? 1 : -1 : way;
    }

    // So far off, between two numbers; and one time in five a good deal farther, so that nobody can count on it.
    static double Off(double from, double to, GameSession s) => s.Random.Between(from, to) * (s.Random.Chance(Farther) ? s.Random.Between(1.2, 1.6) : 1);

    /// <summary>Somebody near swings something its way: it may spring aside.</summary>
    internal static void Swung(Mob mob, MannerKind m, GameSession s)
    {
        if (mob.Mind.Is is Ploy.Springs or Ploy.Flees or Ploy.Dazed || !s.Random.Chance(m.Dodges)) return;
        mob.Mind = (Ploy.Springs, SpringsFor, Way(mob, m, s, 0.5), RunsTo);
    }

    /// <summary>One tick of it. (ux, uy) is the way to whoever it is after and `far` how far they are, in tiles; `means`: it is rested and has its turn.</summary>
    internal static MobState Step(Mob mob, CreatureKind kind, GameSession s, double ux, double uy, double far, bool sees, bool means, double dt)
    {
        MannerKind m = mob.Manner;
        bool hops = kind.Hops != null, onTheGround = !hops || mob.Hop.For < 0;
        if (!m.Thinks)
        {
            // Straight on.
            Go(mob, kind, s, ux, uy, far > kind.KeepsOff ? 1 : 0, 0, 1, towards: true);
            return MobState.Chase;
        }

        mob.Mind.For -= dt;
        switch (mob.Mind.Is)
        {
            case Ploy.Dazed:
                if (mob.Mind.For > 0) return MobState.Chase;
                Changes(mob, m, s, mayLook: false);
                break;
            case Ploy.Backs or Ploy.Flees:
                if (mob.Blind) break;
                if (mob.Mind.For > 0 && far < mob.Mind.Off) break;
                // Far enough. One that lies in wait lies down again where it is, once it is down.
                if (m.Slinks && mob.Mind.Is == Ploy.Flees)
                {
                    if (onTheGround) return MobState.Idle;
                    break;
                }
                // It has got away with it.
                if (m.Jeers > 0 && mob.Met && sees)
                {
                    mob.Met = false;
                    if (s.Random.Chance(m.Jeers))
                    {
                        (mob.Mind, mob.Rest) = ((Ploy.Jeers, JeersFor, mob.Mind.Way, mob.Mind.Off), Math.Max(mob.Rest, JeersFor + 0.15));
                        s.Sounds.At(kind.Laughs, mob.Body.X, mob.Body.Y);
                        break;
                    }
                }
                // One that has what it shot back again goes about a while first, or it would shoot from the same place for ever.
                if (m.FleesBlind) mob.Rest = Math.Max(mob.Rest, s.Random.Between(0.3, 1.1));
                Changes(mob, m, s);
                break;
            case Ploy.Springs:
                if (mob.Mind.For <= 0 && onTheGround) Changes(mob, m, s);
                break;
            case Ploy.Jeers:
                if (mob.Mind.For <= 0 || far < JeersUntil) Changes(mob, m, s, mayLook: false);
                break;
            default:
                if (mob.Blind) mob.Mind = (Ploy.Flees, 1, mob.Mind.Way, RunsTo);
                else if (means || !sees)
                {
                    // As it comes in it goes from one side to the other, a while each; one that hops does so with each hop.
                    bool turns = hops ? mob.Hop.For < 0 : mob.Mind.For <= 0 || mob.Mind.Is != Ploy.Comes;
                    // (As it sets out it may mean only to pretend: then it is told how near it goes.)
                    double only = mob.Mind.Is == Ploy.Comes ? mob.Mind.Off : means && m.Feints > 0 && mob.Itches == 0 && far > mob.StrikesWithin && s.Random.Chance(m.Feints) ? mob.StrikesWithin * 0.85 : 0;
                    if (mob.Mind.Is != Ploy.Comes || turns) mob.Mind = (Ploy.Comes, hops ? 0 : 0.4 + 0.12 * mob.Own(4), turns ? -mob.Mind.Way : mob.Mind.Way, only);
                    if (only > 0 && far <= only && onTheGround)
                    {
                        mob.Rest = s.Random.Between(0.2, 0.5);
                        mob.Mind = (Ploy.Springs, SpringsFor, mob.Mind.Way, RunsTo);
                    }
                }
                else if (mob.Mind.Is == Ploy.Comes || mob.Mind.For <= 0) Changes(mob, m, s);
                break;
        }

        double wild = mob.Wild ? 1.18 : 1;
        switch (mob.Mind.Is)
        {
            case Ploy.Comes:
                // (Impatient, it no longer weaves, and goes as fast as they do, near enough.)
                double itches = mob.Itches, hurried = Math.Max(m.Comes, Hurries / kind.Speed);
                Go(mob, kind, s, ux, uy, far > kind.KeepsOff ? 1 : 0, far > kind.KeepsOff + 0.4 && sees ? m.Weaves * (1 - itches) : 0, (sees ? m.Comes + (hurried - m.Comes) * itches : 1) * wild, towards: hops || m.Weaves < 0.3 || far < 3.8);
                break;
            case Ploy.Rounds:
                // Nearer or farther first, and then round: the further from where it means to be, the less of the one and the more of the other.
                // (One that goes round nobody gives no ground either.)
                double wrong = Math.Clamp((far - mob.Mind.Off) / 0.7, m.Rounds > 0 ? -m.Yields : 0, 1);
                double much = Math.Abs(wrong), haste = 0;
                if (m.Rounds > 0)
                {
                    // Another of them right ahead, and more room behind: the other way about. And crowded from behind, it makes haste to where there is room.
                    (double plus, double minus) = Crowd.Room(mob, s.Company.QuarryOf(mob, out _).Body, s);
                    (double ahead, double behind) = mob.Mind.Way > 0 ? (plus, minus) : (minus, plus);
                    if (ahead < Ahead && behind > ahead + Behind && mob.SinceTurn > 0.6) (mob.Mind.Way, ahead, behind) = (-mob.Mind.Way, behind, ahead);
                    haste = Math.Clamp(ahead - behind, 0, 1);
                }
                Go(mob, kind, s, ux, uy, wrong, m.Rounds > 0 ? 1 - 0.7 * much * (1 - 0.7 * haste) : 0, (m.Rounds > 0 ? m.Rounds + (Math.Max(1.1, m.Rounds) - m.Rounds) * Math.Max(much, haste) : 1) * wild, towards: hops || m.Rounds == 0 || mob.Rest < LooksUp);
                break;
            case Ploy.Looks:
                // It gives ground if they walk up to it.
                Go(mob, kind, s, ux, uy, m.BacksTo > 0 && far < Math.Min(mob.Mind.Off, m.From) - 0.5 ? -0.8 : 0, 0, 1, towards: true);
                break;
            case Ploy.Jeers:
                Go(mob, kind, s, ux, uy, 0, 0, 1, towards: true);
                break;
            case Ploy.Backs:
                // (One that hops goes no farther with its last hop than it has to, or it would always be as far off as so many hops are long.)
                double hop = kind.Hops is { } one ? Math.Clamp((mob.Mind.Off - far + 0.3) * World.TS / (kind.Speed * one.Whole * m.Backs), 0.3, 1) : 1;
                Go(mob, kind, s, ux, uy, -hop, 0.6 * hop, m.Backs * wild, towards: true);
                break;
            case Ploy.Flees:
                // (One that is blind goes no farther than it has to.)
                bool there = mob.Blind && far > RunsTo + 1.5;
                Go(mob, kind, s, ux, uy, there ? 0 : -1, there ? 0 : 0.5, (hops ? 1.25 : m.Runs) * wild, towards: hops);
                break;
            case Ploy.Springs:
                // One that hops goes back in one long hop.
                Go(mob, kind, s, ux, uy, -1, 0.6, hops ? 1.7 : SpringsAt / kind.Speed, towards: true);
                break;
        }
        return MobState.Chase;
    }

    // Goes on (1) or back (-1) and round, at a share of its speed; `towards`: with its face to whoever it is after, or else to where it goes.
    static void Go(Mob mob, CreatureKind kind, GameSession s, double ux, double uy, double on, double round, double pace, bool towards)
    {
        int way = mob.Mind.Way;
        double wx = ux * on - uy * round * way, wy = uy * on + ux * round * way;
        // Something is in its way as it goes round or back: the other way about; and if that is no better it stands and looks a while. (Coming on, it slides along what is in its way, as every body does.)
        if ((round != 0 || on < 0) && mob.Manner.Thinks && mob.Mind.Is != Ploy.Comes && Barred(mob, kind, s, wx, wy))
        {
            (wx, wy) = (ux * on + uy * round * way, uy * on - ux * round * way);
            mob.Mind.Way = -way;
            if (Barred(mob, kind, s, wx, wy))
            {
                (wx, wy) = (0, 0);
                if (!mob.Blind) mob.Mind = (Ploy.Looks, 0.5 + 0.2 * mob.Own(5), -way, mob.Mind.Off);
            }
        }
        double much = Math.Sqrt(wx * wx + wy * wy);
        if (much > 1) (wx, wy) = (wx / much, wy / much);
        double fast = kind.Speed * pace * (mob.Manner.Thinks ? 1 + 0.07 * mob.Own(2) : 1) * Body.Drag;
        (mob.PushX, mob.PushY) = (wx * fast, wy * fast);
        // A beast looks where it goes, and so does whoever runs away; all others have their eyes on whoever they are after (Gaze).
        if (!towards && much >= 0.05 && (!mob.Manner.Eyes || mob.Mind.Is == Ploy.Flees)) mob.Looks = (wx, wy);
    }

    // No room that way: as far as its next hop, or half a tile for one that walks.
    static bool Barred(Mob mob, CreatureKind kind, GameSession s, double wx, double wy)
    {
        double much = Math.Sqrt(wx * wx + wy * wy);
        if (much < 1e-6) return false;
        double ahead = (kind.Hops is { } hops ? kind.Speed * hops.Whole * 0.7 : 8) / much;
        return mob.Body.Overlaps(s.World, mob.Body.X + wx * ahead, mob.Body.Y + wy * ahead);
    }

    /// <summary>Its blow has landed, or missed: whether it means to strike again on the heels of it. One beside itself always does.</summary>
    internal static void Decides(Mob mob, CreatureKind kind, GameSession s)
    {
        MannerKind m = mob.Manner;
        int again = m.Again + (mob.Wild ? 1 : 0);
        mob.Heels = !mob.Once && again > mob.Struck && !(m.AgainIfMissed && mob.Met) && (mob.Wild || s.Random.Chance(m.AgainChance));
    }

    /// <summary>
    /// Its blow is over: it strikes again on the heels of it, or shuts itself up, or rests and gets away. It gives back the state it is in next.
    /// </summary>
    internal static MobState After(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        MannerKind m = mob.Manner;
        if (m.ShutsAfter > 0 && mob.Taken >= m.ShutsAfter) return Shell.Shuts(mob, kind, s);
        if (mob.Heels && !mob.Stunned)
        {
            mob.Heels = false;
            Body to = s.Company.QuarryOf(mob, out bool sees).Body;
            double dx = to.X - mob.Body.X, dy = to.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (sees && far > 1e-6 && far <= (mob.StrikesWithin + 1.5) * World.TS && mob.Blow is { } blow)
            {
                // It wheels round, and does not warn for as long as the first time.
                mob.Struck++;
                mob.Met = false;
                mob.Strike = (dx / far, dy / far, false, false);
                mob.Mind.Off = far / World.TS + blow.Past;
                s.Sounds.At(blow.Warns, mob.Body.X, mob.Body.Y);
                mob.StateTime = blow.Windup * (blow.Runs > 0.5 ? 0.35 : 1 - m.AgainWarns) - dt;
                return MobState.Attack;
            }
        }
        (mob.Struck, mob.Roused) = (0, false);
        bool glides = Glide.Begins(mob, kind, s), fetches = mob.Met && Shots.Named(mob.Shoots) is { Hauls: true };
        ((double from, double to_), double dazed) = (mob.Rests, mob.Stunned ? mob.Blow?.Stuns ?? 0 : mob.DazedAfter);
        mob.Stunned = false;
        Repertoire.Over(mob);
        mob.Rest = s.Random.Between(from, to_) * (m.Thinks ? (1 + 0.15 * mob.Own(3)) * (mob.Wild ? 0.6 : 1) : 1) * (mob.Perched ? Camps.TowerRests : 1);
        if (glides) return MobState.Glides;
        if (fetches)
        {
            mob.Met = false;
            Fetched(mob, s);
            return MobState.Chase;
        }
        if (!m.Thinks) return MobState.Chase;
        if (dazed > 0)
        {
            // Its head goes round: it is worth going up to it now.
            (mob.Mind, mob.Rest) = ((Ploy.Dazed, dazed, mob.Mind.Way, 0), Math.Max(mob.Rest, dazed + 0.25));
            return MobState.Chase;
        }
        if (m.Slinks && !mob.Met) mob.Mind = (Ploy.Flees, SlinksFor * (1 + 0.2 * mob.Own(6)), mob.Mind.Way, RunsTo);
        else if (m.BacksTo > 0) mob.Mind = (m.TurnsTail ? Ploy.Flees : Ploy.Backs, BacksFor, Way(mob, m, s, 0.5), Off(m.BacksFrom, m.BacksTo, s));
        else Changes(mob, m, s);
        return MobState.Chase;
    }

    /// <summary>Its thread has somebody: it stays where it is until they are there, and bites them, the first thing on its list.</summary>
    internal static void Fetches(Mob mob, GameSession s)
    {
        s.Sounds.At(Cues.WeaverHauls, mob.Body.X, mob.Body.Y);
        // (She is still at the throw: it is seen to once that is over, in After.)
        if (mob.State == MobState.Attack && mob.Shoots.Length > 0)
        {
            mob.Met = true;
            return;
        }
        Fetched(mob, s);
    }

    static void Fetched(Mob mob, GameSession s)
    {
        Repertoire.Over(mob);
        // (As they get there, and not before: farther off she would think of something else to do.)
        double gets = s.Player.Going is { Kind: GoingKind.Drawn } going ? going.Lasts - going.Since : 0;
        (mob.Move, mob.Rest, mob.Mind) = (mob.Kind.Moves.Length > 0 ? 0 : -1, Math.Max(0.02, gets), (Ploy.Comes, gets + 0.5, mob.Mind.Way, 0));
    }

    /// <summary>It has been struck, and it or its like take it as they do: one of a pack runs, and all of them as one falls; one with a shell counts, and shuts it.</summary>
    internal static void WasStruck(Mob mob, GameSession s, in Hit hit)
    {
        MannerKind m = mob.Manner;
        if (!m.Thinks || hit.Slight || mob.Dazed) return;
        if (!mob.Alive)
        {
            if (m.Scatters <= 0) return;
            IReadOnlyList<Mob> all = s.Mobs.All;
            for (int i = 0; i < all.Count; i++)
                if (all[i] is { Alive: true, State: MobState.Chase } other && other.Kind == mob.Kind && Crowd.Far2(other, mob) < 8 * World.TS * 8 * World.TS) Runs(other, m, s, 1.3);
            return;
        }
        if (m.ShutsAfter > 0 && !mob.ShutUp)
        {
            mob.Taken++;
            if (mob.Taken >= m.ShutsAfter && mob.State != MobState.Attack) mob.Enter(Shell.Shuts(mob, mob.Kind, s));
        }
        // (A cloak that is struck again and again lets go of itself.)
        else if (m.SlipsAfter > 0 && mob.State != MobState.Sinks && ++mob.Taken >= m.SlipsAfter && mob.Held <= 0 && mob.BoundFor <= 0)
        {
            (mob.Taken, mob.Roused) = (0, false);
            Repertoire.Slips(mob);
            mob.Enter(MobState.Sinks);
        }
        else if (mob.State == MobState.Attack) mob.Taken += m.SlipsAfter > 0 ? 0 : 1;
        else if (mob.State == MobState.Stagger && m.Springs + m.Answers + m.Scatters > 0)
        {
            // Struck again and again before it has struck itself, it has had enough: the oftener, the surer it strikes back.
            double what = s.Random.Next(), answers = m.Answers > 0 ? m.Answers + MoreEach * mob.Taken : 0;
            mob.Taken++;
            if (what < answers) (mob.Rest, mob.Roused, mob.Mind) = (0, true, (Ploy.Comes, 0, mob.Mind.Way, 0));
            else if (what < answers + m.Springs) mob.Mind = (Ploy.Springs, SpringsFor, Way(mob, m, s, 0.5), RunsTo);
            else if (m.Scatters > 0) Runs(mob, m, s, 1);
        }
    }

    static void Runs(Mob mob, MannerKind m, GameSession s, double times)
    {
        // It is soon back.
        mob.Rest = Math.Min(mob.Rest, s.Random.Between(0.4, 1.1));
        mob.Mind = (Ploy.Flees, m.Scatters * times * s.Random.Between(0.7, 1.3), Way(mob, m, s, 0.5), RunsTo);
    }
}
