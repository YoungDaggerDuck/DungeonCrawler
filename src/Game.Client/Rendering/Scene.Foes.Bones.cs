// The dead (decision 0256; Scene.Foes.cs is the hub): how they walk and strike, how they fall apart in twelve pictures, lie there, tremble, and are put together again by the same twelve; the light of a candle, and of a hexer's staff; and what goes over the floor from that staff to whoever it calls.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba CandleLight = new(255, 178, 84);

    void AddBones(Mob mob, GameSession session, double between)
    {
        ushort kind = mob.Kind.Id;
        double clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), feet = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH;
        // (Whoever was called up has a hexer's light in its eyes.)
        FoePictures own = art.Foe(kind, called: mob.CalledBy != 0);
        bool heap = mob.State == MobState.Fallen;
        double aside = 0;
        if (heap) HeapLight(mob, x, feet);
        FoePose pose = heap ? HeapPose(mob, x, feet, t, out aside) : BonesPose(mob, x, feet - mob.Body.HalfH, t);
        // It crumbles before it is gone.
        if (heap && !mob.Lit && mob.Up < 0 && t > Heap.LiesFor - Heap.CrumblesFor && (int)(t * 30) % 2 == 1) return;

        Picture picture = own.Of(heap ? Heading.South : mob.Heading, pose, mob.Upward);
        double struck = StruckLeft(mob);
        (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, struck);
        double up = mob.Does == Ploy.Springs ? Math.Clamp(mob.MindFor / Ploys.SpringsFor, 0, 1) : 0;
        int wades = Math.Min(Wades(x, feet), colour.Height / 4);
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x + aside, Y = feet + wades / 2, H = 20 * up * (1 - up), Sunk = wades, Order = 3, Id = mob.Id, ShadowWidth = wades > 0 ? 0 : heap ? 24 : 15 });
        if (!heap) SettleOn(mob.Id, session.World, own.Of(mob.Heading, FoePose.Stand, mob.Upward), picture, session.Clock, shows: struck <= 0);
        Stars(mob, x, feet, clock, own.Top + 2, 9);

        // A candle burns as long as it means to get up again; and a hexer's staff glows, more while it calls.
        if (kind == Creatures.Candlebones && (mob.Lit || !heap)) Lights.Add(new MovingLight { X = x, Y = feet - (heap ? 4 : 9), Reach = 2.9, Colour = CandleLight, Strength = 0.80 + 0.07 * Math.Sin(clock * 9 + mob.Id) + 0.04 * Math.Sin(clock * 23) });
        if (kind == Creatures.Hexbones && !heap)
        {
            double calls = mob.State == MobState.Calls ? Math.Clamp(t / 0.3, 0, 1) : 0;
            Lights.Add(new MovingLight { X = x + (mob.Heading == Heading.West ? -6 : 6), Y = feet - 8, Reach = 1.8 + 1.4 * calls, Colour = HexLight, Strength = 0.55 + 0.35 * calls });
        }
    }

    FoePose BonesPose(Mob mob, double x, double y, double t)
    {
        CreatureKind kind = mob.Kind;
        if (mob.State == MobState.Calls) return t < 0.12 ? FoePose.Ready0 : t < Sim.Calling.HeardAt ? FoePose.Ready : FoePose.Strike1;
        if (mob.State == MobState.Attack)
        {
            // What it shoots comes up, is held, and is gone.
            if (mob.Shoots.Length > 0) return t < 0.13 ? FoePose.Ready0 : t < Attack.Aims ? FoePose.Ready : t < Attack.Aims + 0.14 ? FoePose.Strike1 : FoePose.Strike2;
            BlowKind blow = mob.Blow!;
            double since = t - blow.Windup;
            if (since < 0) return t < 0.12 ? FoePose.Ready0 : FoePose.Ready;
            return since < blow.LandsAt * 0.7 ? FoePose.Strike0 : since < blow.LandsAt + Gaze.LooksUpAfter ? FoePose.Strike1 : since < blow.LandsAt + Gaze.LooksUpAfter + 0.10 ? FoePose.Strike2 : FoePose.Stand;
        }
        if (mob.State == MobState.Stagger || mob.Does == Ploy.Springs) return FoePose.Hurt;
        return Goes(mob) ? FoeStep(mob, x, y, FoeWay) : FoePose.Stand;
    }

    // How a heap lies: on its way down; still; trembling; and on its way up, which is its fall backwards.
    FoePose HeapPose(Mob mob, double x, double feet, double t, out double aside)
    {
        aside = 0;
        int last = FoePictures.Falls - 1;
        if (mob.Up >= Heap.StirsFor) return FoePose.Down0 + Math.Clamp(last - (int)((mob.Up - Heap.StirsFor) / Heap.RisesFor * FoePictures.Falls), 0, last);
        if (mob.Up >= 0)
        {
            // It trembles first: that is what one sees coming.
            aside = (int)(mob.Up * 26) % 2 == 0 ? 0.5 : -0.5;
            if (fishChance.Below(mob.CalledBy != 0 ? 2 : 5) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-10.0, 10.0), Y = feet + fishChance.Between(-3.0, 4.0), H = 1, VX = 0, VY = 0, VH = 28, Lasts = 0.55, Colour = mob.CalledBy != 0 ? HexMotes[fishChance.Below(3)] : BoneChips[fishChance.Below(3)], Size = 1, Weight = -10, Shines = mob.CalledBy != 0 });
            return FoePose.Lies;
        }
        if (t < Heap.FallsFor)
        {
            // Dust, once, as it comes down.
            if (t > Heap.FallsFor * 0.72 && fishChance.Below(3) == 0) Temple.Dust.Burst(x, feet + 1, 2, 34, 16, 0.4, RockMotes, 2, 9);
            return FoePose.Down0 + Math.Clamp((int)(t / Heap.FallsFor * FoePictures.Falls), 0, last);
        }
        return mob.Lit ? FoePose.Lies : FoePose.Out;
    }

    // Whoever calls somebody up just now. (The view's lights are gathered after everybody who moves: Scene.Build.)
    void AddCalls(GameSession session, double between)
    {
        AddClangs(session.Clock + (between - 1) * GameSession.Tick);
        AddHelps(session, between);
        AddForks(session.Clock + (between - 1) * GameSession.Tick);
        AddBlinks(session, between);
        AddTaken(session, between);
        for (int i = 0; i < session.Mobs.All.Count; i++)
            if (session.Mobs.All[i] is { State: MobState.Calls } mob && !Creatures.IsGoblin(mob.Kind.Id))
                AddCall(session, mob, Num.Lerp(mob.PreviousX, mob.Body.X, between), Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH, session.Clock + (between - 1) * GameSession.Tick, mob.StateTime + (between - 1) * GameSession.Tick);
    }

    // What goes from its staff to whoever it calls: its light draws itself together, leaves the staff, and goes over the floor in a bow, a bright head with a tail behind it; and as it is there the heap has it (HeapLight).
    void AddCall(GameSession session, Mob mob, double x, double feet, double clock, double t)
    {
        double sx = x + (mob.Heading == Heading.West ? -8 : 8), sy = feet - 27;
        if (t < 0.34)
            for (int i = 0; i < 8; i++)
            {
                double far = 12 * (1 - t / 0.34), at = i * Math.PI / 4 + t * 5;
                Temple.Lights.Add(new TempleView.Point(Math.Round(sx + far * Math.Cos(at)), Math.Round(sy + far * Math.Sin(at)), HexMotes[i % 3], 0.9, i % 2 + 1));
            }
        if (Find(session, mob.Calling) is not { } heap) return;
        double hx = heap.Body.X, hy = heap.Body.Y + heap.Body.HalfH - 5, head = (t - 0.30) / (Sim.Calling.HeardAt - 0.30);
        if (head is <= 0 or > 1.25) return;
        for (int i = 11; i >= 0; i--)
        {
            double v = head - i * 0.032;
            if (v is <= 0 or >= 1) continue;
            double px = sx + (hx - sx) * v + 2.2 * Math.Sin(v * 11 + clock * 3), py = sy + (hy - sy) * v - 12 * Math.Sin(Math.PI * v);
            Temple.Lights.Add(new TempleView.Point(Math.Round(px) - (i < 2 ? 1 : 0), Math.Round(py) - (i < 2 ? 1 : 0), i == 0 ? Rgba.White : HexMotes[Math.Min(2, i / 4)], 1 - 0.06 * i, i < 2 ? 3 : i < 7 ? 2 : 1));
            if (i == 0) Lights.Add(new MovingLight { X = px, Y = py + 6, Reach = 2.0, Colour = HexLight, Strength = 0.7 });
        }
    }

    // A heap that somebody has called has that light in it, from the moment it hears it until it stands.
    void HeapLight(Mob mob, double x, double feet)
    {
        if (mob.CalledBy == 0 || mob.Up < 0) return;
        double u = Math.Clamp(mob.Up / 0.2, 0, 1) * Math.Clamp((Heap.StirsFor + Heap.RisesFor - mob.Up) / 0.3, 0, 1);
        Lights.Add(new MovingLight { X = x, Y = feet - 5, Reach = 2.4, Colour = HexLight, Strength = 0.8 * u });
    }
}
