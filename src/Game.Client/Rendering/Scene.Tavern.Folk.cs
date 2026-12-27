// The people of the tavern as a frame shows them (decision 0142; Scene.Tavern.cs is the hub): where each is and what they are at comes from the session (Game.Sim's Guest); which picture that is, the clock says, and who they are, so that no two lift their mugs at once.
// Nothing here decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How long a mug is at their mouth.
    const double Sip = 1.5;

    /// <summary>How far one of the little folk goes in a walk of six steps, in pixels.</summary>
    public const double FolkStride = 19;

    void AddFolk(GameSession session)
    {
        if (session.Tavern.State is not { } st) return;
        Talks(session, st);
        foreach (Guest g in st.People)
        {
            folkAt[(int)g.Who] = (g.X, g.Y);
            if (Far(g.X, g.Y)) continue;
            FolkPictures own = art.Folk.Of(g.Who);
            if (g.Hide >= 0) AddHiding(session, st, g, own);
            else if (g.There && g.Spot >= 0) AddAt(session, st, g, own, in AmberhollowPlan.Spots[g.Spot]);
            else
            {
                // The foot in the air goes forward: the steps are drawn the other way round.
                FolkAct act = g.There || st.You.With == g.Who ? FolkAct.Stand : FolkAct.Walk + 5 - (int)(g.Walked / FolkStride * 6) % 6;
                SpotWay way = g.Way;
                if (st.You.With == g.Who) Answers(st, g, false, ref act, ref way);
                else if (session.Dare.State != null) Gapes(session, g, ref act, ref way, false);
                Stands(own, Blinks(g.Who, act), way, g.X, g.Y, g.Y, who: g.Who);
            }
        }
        Voices(session, st);
        AddBubbles(session, st);
    }

    // Somebody at a place of theirs.
    void AddAt(GameSession session, TavernState st, Guest g, FolkPictures own, in TavernSpot spot)
    {
        double now = placeNow + (int)g.Who * 3.71;
        switch (spot.Kind)
        {
            case TavernSpotKind.Bed or TavernSpotKind.Straw:
                Put(own.Asleep.Colour, null, own.Asleep.OriginX, own.Asleep.OriginY, spot.X, spot.Y, spot.Line, id: (int)g.Who);
                return;
            case TavernSpotKind.Tub:
                bool dozes = now % 11 < 5;
                FolkPictures.Look head = dozes ? own.Asleep : own.Awake;
                Put(head.Colour, null, head.OriginX, head.OriginY + (int)(now * 0.9) % 2, spot.X, spot.Y, spot.Line, id: (int)g.Who);
                return;
        }
        FolkAct act = ActOf(st, g, own, in spot, now, out double dx, out double dy, out SpotWay way);
        if (st.You.With == g.Who)
        {
            (dx, dy) = (0, 0);
            Answers(st, g, spot.Sits, ref act, ref way);
        }
        else if (session.Dare.State != null && Gapes(session, g, ref act, ref way, spot.Sits)) (dx, dy) = (0, 0);
        else if (Speaks(g, own, in spot, ref act, ref way)) (dx, dy) = (0, 0);
        folkAt[(int)g.Who] = (spot.X + dx, spot.Y + dy);
        if (spot.Kind == TavernSpotKind.Alone)
        {
            // All of him behind his table, and before it what of him is over its board.
            FolkAct over = act >= FolkAct.Own ? FolkAct.SitShut + (act - FolkAct.Own) : FolkAct.Sit;
            Stands(own, act, way, spot.X, spot.Y, spot.Line, false);
            Stands(own, over, way, spot.X, spot.Y, spot.Line + 17, false);
            return;
        }
        bool lifts = act is FolkAct.Drink or FolkAct.SitDrink or FolkAct.Hold or FolkAct.SitHold or FolkAct.Cheer or FolkAct.SitCheer;
        Stands(own, Blinks(g.Who, act), way, spot.X + dx, spot.Y + dy + (spot.Sits ? 3 : 0), spot.Line, !spot.Sits && spot.Kind != TavernSpotKind.Dare, g.Who);
        if (g.Before != TavernServed.None && spot.Tabled && !(lifts && g.Before is TavernServed.Mug or TavernServed.HalfMug or TavernServed.Tea))
        {
            Picture before = TavernOf.Tabled[(int)g.Before - 1];
            Put(before.Colour, before.Glow, before.OriginX, before.OriginY, spot.MugX, spot.MugY, spot.MugLine, id: 100 + (int)g.Who);
        }
    }

    // What somebody at a place is seen doing at this moment, how far off the place itself, and which way they look.
    FolkAct ActOf(TavernState st, Guest g, FolkPictures own, in TavernSpot spot, double now, out double dx, out double dy, out SpotWay way)
    {
        (dx, dy, way) = (0, 0, spot.Way);
        bool sits = spot.Sits;
        FolkAct Own(double pace) => FolkAct.Own + (int)(now * pace) % FolkPictures.OwnCount;
        // For so long out of every so long, each of them at a time of their own.
        bool For(double seconds, double of, double from = 0) => (now + from) % of < seconds;

        // The whole house drinks to whoever gave a round: up go the mugs, one a little after the other.
        if (st.You.CheersFor > 0 && spot.Kind != TavernSpotKind.Alone && st.You.CheersFor < Tavern.CheersLast - (int)g.Who % 5 * 0.12)
            return (st.You.CheersFor > 1.6 ? (int)(now * 3) % 4 == 3 ? FolkAct.Laugh : FolkAct.Cheer : FolkAct.Glad).Seated(sits);

        switch (spot.Kind)
        {
            case TavernSpotKind.Alone:
                double hour = now % 31;
                return hour < 1.3 ? FolkAct.Own : hour is > 9 and < 10.6 ? FolkAct.Own1 : hour is > 17 and < 18.6 ? FolkAct.Own3 : hour is > 23 and < 23.2 ? FolkAct.Own5 : FolkAct.Stand;
            case TavernSpotKind.Bard:
                return st.Plays ? Own(5) : FolkAct.Stand;
            case TavernSpotKind.Dance:
            {
                double beat = st.PlaysFor * 2.2;
                int turn = (int)(beat / 4);
                dx = 5 * Math.Sin(beat * Math.PI / 2);
                dy = -Math.Abs(Math.Sin(beat * Math.PI)) * 2;
                if (turn % 4 == 3) way = (SpotWay)(((int)beat + (int)spot.Way) % 4);
                return own.HasOwn && g.Who is Folk.Rosa or Folk.Mo ? FolkAct.Own + (int)(beat * 3) % 6 : FolkAct.Walk + (int)(beat * 3) % 6;
            }
            case TavernSpotKind.Listen:
                dy = For(3, 8) ? -Math.Abs(Math.Sin(st.PlaysFor * 2.2 * Math.PI)) : 0;
                return For(2.6, 9) ? FolkAct.Glad : For(1.4, 13, 5) ? FolkAct.Laugh : FolkAct.Stand;
            case TavernSpotKind.Tap:
                return g.Serves != Folk.None ? FolkAct.Point : own.HasOwn && !For(2.2, 7) ? Own(6) : FolkAct.Stand;
            case TavernSpotKind.Cook or TavernSpotKind.Stove or TavernSpotKind.Oven or TavernSpotKind.Dresser or TavernSpotKind.Pantry or TavernSpotKind.Carve:
                return For(1.4, 9) ? FolkAct.Stand : Own(6);
            case TavernSpotKind.Lamp:
                return Own(3.2);
            case TavernSpotKind.Stall:
                if (g.For < 2.4) return FolkAct.Point;
                return For(1.6, 12) ? FolkAct.Wave + (int)(now * 4) % 2 : For(1.2, 8, 4) ? FolkAct.Tell : FolkAct.Stand;
            case TavernSpotKind.Mole or TavernSpotKind.Donkey or TavernSpotKind.Trough or TavernSpotKind.Grain or TavernSpotKind.Pumpkins or TavernSpotKind.Garden or TavernSpotKind.Rake or TavernSpotKind.Chop or TavernSpotKind.Well or TavernSpotKind.Archery:
                return For(0.6, 1.3) ? FolkAct.Point : FolkAct.Stand;
            case TavernSpotKind.Dummy or TavernSpotKind.Darts or TavernSpotKind.Cue:
                return own.HasOwn && g.Who == Folk.Tilde ? Own(6) : For(0.5, 2.6) ? FolkAct.Point : FolkAct.Stand;
            case TavernSpotKind.Arm:
                dx = Math.Sin(now * 21) * 0.6 + 2 * Math.Sin(now * 1.7) * (spot.Way == SpotWay.East ? 1 : 1);
                return g.Who == Folk.Ulf ? Own(4) : FolkAct.SitPoint;
            case TavernSpotKind.Easel or TavernSpotKind.Desk or TavernSpotKind.Write:
                return own.HasOwn && g.Who is Folk.Lone or Folk.Edda ? Own(3) : (For(1.1, 3.4) ? FolkAct.Point : FolkAct.Stand).Seated(sits);
        }

        // What stands before them comes first; then what is only theirs; a game goes on by itself.
        if (g.Before is TavernServed.Mug or TavernServed.HalfMug or TavernServed.Tea)
        {
            double sip = now % (9 + (int)g.Who % 5);
            if (sip < Sip + 0.7) return (sip < Sip ? FolkAct.Drink : FolkAct.Hold).Seated(sits);
        }
        if (g.Who == Folk.Gudrun && spot.Sits) return Own(3);
        if (g.Who == Folk.Jonas && spot.Kind is TavernSpotKind.TreeBench or TavernSpotKind.Hearth) return Own(1.6);
        if (g.Who == Folk.Villads && For(3, 17)) return Own(4);
        if (spot.Kind is TavernSpotKind.Dice or TavernSpotKind.Cards or TavernSpotKind.Board)
        {
            if (own.HasOwn && g.Who is Folk.Frode or Folk.Agnete or Folk.Asta && For(2, 7)) return Own(3);
            if (For(0.8, 6.5, 2)) return FolkAct.SitPoint;
        }
        return (!sits && For(1.8, 19, 7) ? FolkAct.Glad : FolkAct.Stand).Seated(sits);
    }

    // Everybody shuts their eyes now and then, for a moment.
    FolkAct Blinks(Folk who, FolkAct act) => act is FolkAct.Stand or FolkAct.Sit && (placeNow + (int)who * 1.37) % (3.1 + (int)who % 7 * 0.4) < 0.13 ? act == FolkAct.Sit ? FolkAct.SitShut : FolkAct.Shut : act;

    void Stands(FolkPictures own, FolkAct act, SpotWay way, double x, double y, double line, bool shade = true, Folk who = Folk.None)
    {
        FolkPictures.Look look = own.Of(way, act);
        if (who != Folk.None) folkSeen[(int)who] = (look.Colour, look.OriginX, look.OriginY, x, y, line);
        Movers.Add(new Mover
        {
            Picture = look.Colour, OriginX = look.OriginX, OriginY = look.OriginY, X = placeLeft + x, Y = placeTop + y, Depth = placeTop + line, Order = 1, Id = 200, ShadowWidth = shade ? own.Wide + 1 : 0,
        });
    }
}
