// The blade itself of a sword there is only one of, as it goes round (decision 0238; Scene.Feats.cs is the hub): where it is, what it leaves in the air behind it (BladeWake.cs), what falls off it, and its light. Scene.Player.cs says each frame where the blade is; what it leaves is seen for a
// moment longer than the sword is.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>One of them in the hand just now: which, where the hand and the end of the blade are (on the ground, and how high), and how long since the stroke began.</summary>
    (ushort Item, double HandX, double HandY, double HandH, double TipX, double TipY, double TipH, double Since)? blade;
    double bladeDustAt;

    // A stroke whose wake is seen: with what, how it goes, when it began, and where the hand was last beside whoever strikes.
    record struct Stroke_(ushort Item, BlowKind Blow, Heading Heading, double Began, double Seen, double HandX, double HandUp, double Depth, int Number);

    Stroke_? stroke, strokeBefore;
    readonly BladeWake[] wakes = [new(), new()];
    int strokes;
    double stabbedAt = double.NegativeInfinity;

    // The figure's own part of it: where the blade is, as it is laid down this frame.
    void SeesBlade(Player player, ushort item, BlowKind blow, double turn, double x, double y, double h, double front, double since, double now, bool straight)
    {
        (double sin, double cos) = Math.SinCos(turn);
        double reach = RelicArt.Reach(item);
        blade = (item, x, y, h, x + cos * reach, y, h - sin * reach, since);
        double began = now - since;
        if (Items.Of(item).Feat == Feat.Sting && began - stabbedAt is > 0.03 or < -0.03)
        {
            // A thrust is a line, there and gone, past where the point comes to.
            stabbedAt = began;
            double foot = y - h, far = reach + 34;
            slashes.Add(new Slash(x + cos * 14, foot + sin * 14, x + cos * far, foot + sin * far, now, 0.15, 2.2, BeeTrail[0]));
        }
        if (straight || BladeWake.Hangs(Items.Of(item).Feat) <= 0) return;
        if (stroke is not { } was || was.Item != item || began - was.Began > 0.03 || began < was.Began - 0.03) (strokeBefore, stroke, strokes) = (stroke, null, strokes + 1);
        // Toward us it goes over whatever stands before them; any other way it is behind them.
        double depth = player.Heading == Heading.South ? front + 0.05 : y - 0.05;
        stroke = new Stroke_(item, blow, player.Heading, stroke?.Began ?? began, SwingSeen(Items.Of(item), player.UseLasts), x - PlayerX, h - (y - PlayerY), depth - PlayerY, strokes);
    }

    void AddWakes(double clock)
    {
        if (stroke is { } now && !AddWake(now, clock)) stroke = null;
        if (strokeBefore is { } then && !AddWake(then, clock)) strokeBefore = null;
    }

    // What a stroke has left that is yet to be seen; false once there is no more of it.
    bool AddWake(in Stroke_ s, double clock)
    {
        Feat feat = Items.Of(s.Item).Feat;
        double since = clock - s.Began, hangs = BladeWake.Hangs(feat);
        if (since > s.Seen + hangs || since < -0.5) return false;
        // How far round it is, and how far it was as long ago as is seen.
        double head = FigureArt.Turn(s.Heading, PlaceIn(s.Blow, s.Seen, Math.Min(since, s.Seen))), tail = FigureArt.Turn(s.Heading, PlaceIn(s.Blow, s.Seen, Math.Max(Begins(s.Blow), Math.Min(since - hangs, s.Seen))));
        if (since <= Begins(s.Blow)) return true;
        const double A = Math.Tau / ToolArt.Ways;
        BladeWake wake = wakes[s.Number & 1];
        double x = PlayerX + s.HandX, up = PlayerY - s.HandUp;
        wake.Paint(feat, tail * A, head * A, RelicArt.Reach(s.Item), clock, s.Number, (int)Math.Round(x) - BladeWake.Far, (int)Math.Round(up) - BladeWake.Far);
        double foot = PlayerY + 6;
        Movers.Add(new Mover
        {
            Picture = wake.Picture, Glow = wake.Picture, Dims = BladeWake.Dims(feat), Clear = 0.25f, OriginX = BladeWake.Far, OriginY = BladeWake.Far, X = x, Y = foot, H = foot - up, Depth = PlayerY + s.Depth,
            Order = WorldRenderer.PlayerOrder - 1, Id = 7_700_000 + (s.Number & 1),
        });
        return true;
    }

    // From when a stroke goes the way it strikes: a hammer is lifted first.
    static double Begins(BlowKind blow) => blow.Stroke == BlowStroke.Slam ? blow.LandsAt - HammerFalls : 0;

    // What falls off a blade as it goes round: a little of what it is made of, along its outer half.
    void AddBladeDust(GameSession session, double clock)
    {
        Player player = session.Player;
        if (!player.Held.IsEmpty && Items.Of(player.Held.Item).Feat is var feat && feat != Feat.None)
        {
            // The watchers' gives light as long as it is chosen; the ember glows by how many of its coals are alight.
            if (FeatKinds.Of(feat) is { Lights: > 0 } lamp) Lights.Add(new MovingLight { X = PlayerX, Y = PlayerY, Reach = lamp.Lights, Colour = WardenLight, Strength = 0.80 + 0.03 * Math.Sin(clock * 5.1) });
            if (feat == Feat.Fire && session.Feats.With == player.Held.Item && session.Feats.Count > 0) AddCoals(session.Feats.Count, clock);
            if (feat == Feat.Whale) oldWhale ??= new StarWhale(66, 1.25);
        }
        if (blade is not { } b) return;
        blade = null;
        if (Items.Of(b.Item).Feat is var of && b.Since > 0.42) return;
        double u = fishChance.Between(0.62, 1.0), x = Num.Lerp(b.HandX, b.TipX, u), y = b.HandY, h = Num.Lerp(b.HandH, b.TipH, u);
        // (Its light goes with it.)
        Rgba? tone = of switch { Feat.Fire => EmberLight_, Feat.Stars => FallenLight, Feat.Light => WardenLight, Feat.Splinters => GeodePink, Feat.Feathers => InkLight, Feat.Fangs => StoneSign, Feat.Cart => GhostLight, Feat.Tide or Feat.Whale => OldWhaleLight, Feat.Jelly => BlobLight, _ => null };
        if (tone is { } light) Lights.Add(new MovingLight { X = Num.Lerp(b.HandX, b.TipX, 0.6), Y = b.HandY - Num.Lerp(b.HandH, b.TipH, 0.6) + 8, Reach = of is Feat.Fire or Feat.Light or Feat.Stars ? 3.2 : 2.2, Colour = light, Strength = 0.5 });
        if (clock - bladeDustAt is < 0.030 and >= 0) return;
        bladeDustAt = clock;
        void Falls(Rgba[] tones, double weight, bool shines, double lasts, int most = 2) => Temple.Dust.Add(new Dust.Speck
        {
            X = x, Y = y, H = h, VX = fishChance.Between(-5.0, 5.0), VY = 0, VH = fishChance.Between(-4.0, 8.0), Lasts = lasts * fishChance.Between(0.6, 1.2), Colour = tones[fishChance.Below(tones.Length)], Size = 1 + fishChance.Below(most), Weight = weight, Shines = shines,
        });
        switch (of)
        {
            case Feat.Fire: Falls(FireDust, -30, true, 0.5); break;
            case Feat.Stars: Falls(StarDust, 20, true, 0.6); break;
            case Feat.Light: Falls(LampDust, 0, true, 0.35, 1); break;
            case Feat.Splinters: Falls(GeodeDust, 90, true, 0.4); break;
            case Feat.Feathers: Falls(InkDrops, 160, false, 0.45); break;
            case Feat.Jelly: Falls(JellyDrops, 200, false, 0.5); break;
            case Feat.Tide: Falls(SeaDust, 220, true, 0.45); break;
            case Feat.Whale: Falls(SeaDust, 160, true, 0.5); break;
            case Feat.Fangs: Falls(StoneBits, 240, false, 0.5); break;
            case Feat.Cart: Falls(CartSparks, 260, true, 0.35, 1); break;
            case Feat.Sting: if (fishChance.Below(2) == 0) Falls(HoneyDrops, 170, false, 0.5); break;
            case Feat.Petals:
                int k = fishChance.Below(3);
                Temple.Dust.Leaf(x, y, h, fishChance.Between(-12.0, 12.0), fishChance.Between(-5.0, 5.0), fishChance.Between(-4.0, 14.0), fishChance.Between(0.5, 0.9), RosePetals[k], RosePetals[k + 1], 1, 1);
                break;
        }
    }
}
