// The raven thieves as a frame shows them (decision 0216; Scene.cs is the hub; the pictures are WildFolkPictures.cs's): which pose shows this moment, a mark over whoever has just seen somebody, letters of sleep over whoever sleeps, and what they say. All of it is read from the creature and its camp; nothing here decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // What each of them says, by its number; the talk by the fire that is going on: who answers, what, and when; and when there is to be another.
    readonly Dictionary<int, Speech> rookSays = [];
    readonly Dictionary<int, double> rookSaw = [];
    (int Who, string Words, double At) answer = (0, "", 0);
    double rooksTalk, rookClock = double.NaN, rookPassed;
    readonly Mulberry32 rookChance = new(0x0C0F);

    static readonly double[] RookVoices = [1.12, 1.0, 0.56, 0.8];
    static readonly string[] SawSign = [".oo.", "oYYo", "oYYo", "oYYo", "oYYo", ".oo.", "....", ".oo.", "oYYo", ".oo."];
    static readonly Rgba SawEdge = Rgba.Hex("#7a2a20"), SawHeart = Rgba.Hex("#ffd45c");

    static bool IsOfTheFire(CampAct? act) => act is CampAct.Sits or CampAct.Warms;

    Speech SpeechOf(int id)
    {
        if (!rookSays.TryGetValue(id, out Speech? speech)) rookSays[id] = speech = new Speech();
        return speech;
    }

    static string OneOf(Mulberry32 chance, string[] of) => of[chance.Below(of.Length)];

    void AttachRooks(GameSession session)
    {
        session.Camps.Told += (moment, x, y, number) =>
        {
            double now = session.Clock;
            switch (moment)
            {
                case CampMoment.Notices:
                    rookSaw[number] = now;
                    answer = (0, "", 0);
                    if (Find(session, number) is not { } saw) break;
                    // One caw for all of them, and one voice.
                    bool first = !rookSaw.Any(k => k.Key != number && now - k.Value is >= 0 and < 1.6), goblin = Creatures.IsGoblin(saw.Kind.Id);
                    if (first && !goblin) Said.Add((Cues.RookCaws, x, y, 0.8, 1));
                    if (saw.Perched) SpeechOf(number).Say(OneOf(rookChance, GoblinTalk.FromTheTower), now);
                    else if (first || saw.Kind.Id is Creatures.RavenCaptain or Creatures.GoblinChief) SpeechOf(number).Say(OneOf(rookChance, goblin ? GoblinTalk.Seen[GoblinTalk.LinesOf(saw.Kind.Id)] : CampTalk.Seen[saw.Kind.Id - Creatures.RavenThief]), now);
                    break;
                case CampMoment.Wakes or CampMoment.ComesOut when rookChance.Below(3) == 0: SpeechOf(number).Say(OneOf(rookChance, Find(session, number) is { } up && Creatures.IsGoblin(up.Kind.Id) ? GoblinTalk.Woken : CampTalk.Woken), now); break;
            }
        };
    }

    static Mob? Find(GameSession session, int id)
    {
        for (int k = 0; k < session.Mobs.All.Count; k++)
            if (session.Mobs.All[k].Id == id) return session.Mobs.All[k];
        return null;
    }

    void AddRook(Mob mob, GameSession session, double between)
    {
        if (mob.State == MobState.Dying && (int)(mob.StateTime * 30) % 2 == 1) return;
        if (mob.State == MobState.Blinks && mob.StateTime is >= Blink.Goes and < Blink.There) return;
        double clock = session.Clock + between * GameSession.Tick, t = mob.StateTime + between * GameSession.Tick;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between), feet = y + mob.Body.HalfH;
        WildFolkPictures own = art.Wild(WildFolk.Thief + (mob.Kind.Id - Creatures.RavenThief));
        SpotWay way = mob.Heading switch { Heading.North => SpotWay.North, Heading.East => SpotWay.East, Heading.West => SpotWay.West, _ => SpotWay.South };
        Speech speech = SpeechOf(mob.Id);
        bool says = AddSpeech(speech, x, feet, own.Top, RookVoices[mob.Kind.Id - Creatures.RavenThief], clock, rookPassed);
        WildPose pose = RookPoseOf(mob, session, x, y, clock, t, says);
        FolkPictures.Look look = own.Of(way, pose, mob.Upward);
        (PixelCanvas colour, PixelCanvas? glows) = Struck(look.Colour, null, StruckLeft(mob));
        double up = mob.Does == Ploy.Springs ? Math.Clamp(mob.MindFor / Ploys.SpringsFor, 0, 1) : 0, lift = 20 * up * (1 - up);
        int wades = Math.Min(Wades(x, feet), colour.Height / 4);
        if (mob is { State: MobState.Attack, Blow: { Glints: true } glints }) AddGlint(look.Colour, look.OriginX, look.OriginY, x, feet - lift, t - (glints.Windup - glints.SetFor));
        if (mob.State == MobState.Calls && mob.Kind.Musters.Length > 0) AddRoar(mob, x, feet, t);
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = look.OriginX, OriginY = look.OriginY, X = x, Y = feet + wades / 2, H = lift, Sunk = wades, Order = 3, Id = mob.Id, ShadowWidth = wades > 0 ? 0 : Math.Min(26, own.Wide - 2) });
        Stars(mob, x, feet, clock, own.Top + 2, 9);
        if (mob.Asleep) Snores(x + 5, feet - own.Top + 4, clock + mob.Id * 0.7);
        AddSawMark(mob, x, feet, own.Top, clock, speech);
    }

    // It has seen somebody: a mark that springs up over its head.
    void AddSawMark(Mob mob, double x, double feet, int height, double clock, Speech speech)
    {
        if (rookSaw.TryGetValue(mob.Id, out double saw) && clock - saw is >= 0 and < 0.9 and var since && !speech.Stands(clock))
        {
            double hop = since < 0.12 ? 1 - since / 0.12 : 0;
            int left = (int)Math.Round(x) - 2, top = (int)Math.Round(feet - height - 13 + 5 * hop);
            for (int r = 0; r < SawSign.Length; r++)
                for (int c = 0; c < SawSign[r].Length; c++)
                    if (SawSign[r][c] != '.') Temple.Lights.Add(new TempleView.Point(left + c, top + r, SawSign[r][c] == 'Y' ? SawHeart : SawEdge, 1, 1, true));
        }
    }

    WildPose RookPoseOf(Mob mob, GameSession session, double x, double y, double clock, double t, bool says)
    {
        CreatureKind kind = mob.Kind;
        if (mob.State == MobState.Dying) return WildPose.Down;
        // He has come up behind somebody with his blade drawn back already; and calls with his head up.
        if (mob.State == MobState.Blinks) return t < Blink.Goes ? WildPose.Ready : WildPose.Blow0;
        if (mob.State == MobState.Calls) return t is > 0.16 and < 1.2 ? WildPose.Talks : WildPose.Ready;
        if (mob.Asleep) return (clock + mob.Id * 0.7) % 3.2 < 1.5 ? WildPose.Down : WildPose.Down1;
        if (mob.State == MobState.Attack)
        {
            // A captain draws back and flings; a crossbow comes up, is held, kicks, and comes down again.
            if (mob.Shoots == "rook-feathers") return t < 0.10 ? WildPose.Ready : t < Attack.Aims ? WildPose.Blow0 : t < Attack.Aims + 0.06 ? WildPose.Blow1 : t < Attack.Aims + 0.24 ? WildPose.Blow2 : WildPose.Blow3;
            if (mob.Shoots.Length > 0) return t < 0.16 ? WildPose.Ready : t < 0.30 ? WildPose.Blow0 : t < Attack.Aims ? WildPose.Blow1 : t < Attack.Aims + 0.12 ? WildPose.Blow2 : WildPose.Blow3;
            BlowKind blow = mob.Blow!;
            double since = t - blow.Windup, lands = blow.Runs > 0 ? 0 : blow.LandsAt;
            if (since < 0) return t < 0.09 ? WildPose.Ready : WildPose.Blow0;
            if (blow.Runs > 0) return Charge.Running(mob) ? since < 0.06 ? WildPose.Blow1 : WildPose.Blow2 : since < blow.Runs + 0.14 ? WildPose.Blow2 : since < blow.Runs + 0.24 ? WildPose.Blow3 : WildPose.Ready;
            return since < lands * 0.6 ? WildPose.Blow1 : since < lands + 0.20 ? WildPose.Blow2 : since < lands + 0.40 ? WildPose.Blow3 : WildPose.Ready;
        }
        // (Not bent over what it holds, as it comes out of a blow: it would look at the floor, and not at whoever has struck it; decision 0259.)
        if (mob.State == MobState.Stagger || mob.Does == Ploy.Springs) return WildPose.Ready;
        double dx = mob.Body.X - mob.PreviousX, dy = mob.Body.Y - mob.PreviousY;
        if (dx * dx + dy * dy > 0.0004) return WildPose.Walk0 + RookStep(mob, x, y);
        if (mob.State == MobState.Chase) return WildPose.Ready;
        bool shut = (clock + mob.Id * 1.3) % 4.3 < 0.13;
        return session.Camps.Does(mob) switch
        {
            CampAct.Sits => WildPose.Sits,
            CampAct.Rummages => (clock + mob.Id) % 2.4 < 1.0 ? WildPose.Blow3 : WildPose.Ready,
            CampAct.Warms => WildPose.Ready,
            _ => says ? WildPose.Shut : shut ? WildPose.Shut : WildPose.Stand,
        };
    }

    // Which of its six steps it is at: by how far it has gone, as the enemies of the wide world are (Scene.Foes.cs).
    int RookStep(Mob mob, double x, double y) => Math.Min(5, (int)(WalkedOf(mob, x, y, mob.Kind.Id == Creatures.RavenBrute ? 24 : 20) * 6));

    // Letters of sleep that rise off somebody's head, as they do off a bed's (Scene.Rest.cs).
    void Snores(double x, double y, double clock)
    {
        for (int k = 0; k < 2; k++)
        {
            double v = (clock * 0.45 + k * 0.5) % 1, px = x + 8 * v + 2 * Math.Sin(v * 7 + k), py = y - 15 * v, much = Math.Sin(Math.PI * v);
            for (int r = 0; r < SnoreLetter.Length; r++)
                for (int c = 0; c < SnoreLetter[r].Length; c++)
                    if (SnoreLetter[r][c] == '#') Temple.Lights.Add(new TempleView.Point(Math.Round(px) + c, Math.Round(py) + r, SnoreTones[r < 2 ? 0 : 1], 0.85 * much, 1, true));
        }
    }

    // By the fire, while nobody disturbs them: somebody says something, and somebody answers.
    void AddRookTalk(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        rookPassed = double.IsNaN(rookClock) ? 0 : Math.Clamp(clock - rookClock, 0, 0.1);
        rookClock = clock;
        if (answer.Who != 0 && clock >= answer.At)
        {
            if (Find(session, answer.Who) is { State: MobState.Idle, Asleep: false }) SpeechOf(answer.Who).Say(answer.Words, clock);
            answer = (0, "", 0);
        }
        if (clock < rooksTalk && rooksTalk - clock < 30) return;
        rooksTalk = clock + rookChance.Between(9.0, 17.0);
        Camp? near = null;
        foreach (Camp c in session.Camps.All)
            if (c is { Here: true, Alive: not 0, Alarm: 0, Lured: 0 } && !NotSeen((c.X + c.Layout.Wide / 2.0) * World.TS, (c.Y + c.Layout.High / 2.0) * World.TS, -20)) near = c;
        if (near == null) return;
        // Two of them who are awake, the first of them by the fire if anybody is.
        Mob? one = null, other = null;
        for (int k = 0; k < session.Mobs.All.Count; k++)
        {
            Mob mob = session.Mobs.All[k];
            if (mob.Camp != near.Number || mob.Asleep || mob.State != MobState.Idle) continue;
            if (one == null || !IsOfTheFire(session.Camps.Does(one)) && IsOfTheFire(session.Camps.Does(mob))) (other, one) = (one ?? other, mob);
            else other ??= mob;
        }
        if (one == null) return;
        // Whoever wears a beak of their own is spoken to.
        double dx = PlayerX - one.Body.X, dy = PlayerY - one.Body.Y;
        if (!session.Camps.Minds(one) && dx * dx + dy * dy < 80 * 80)
        {
            SpeechOf(one.Id).Say(OneOf(rookChance, CampTalk.Masked), clock);
            return;
        }
        if (other == null) return;
        (string One, string Other)[] of = near.Folk == CampFolk.Goblins ? GoblinTalk.ByTheFire : near.Captive == 1 && rookChance.Below(3) == 0 ? CampTalk.OfThePostman : near.Captive == 2 && rookChance.Below(3) == 0 ? CampTalk.OfTheBeast : CampTalk.ByTheFire;
        (string first, string second) = of[rookChance.Below(of.Length)];
        if (rookChance.Below(2) == 0) (one, other) = (other, one);
        SpeechOf(one.Id).Say(first, clock);
        answer = (other.Id, second, clock + TavernTalk.Lasts(first) + 0.35);
    }
}
