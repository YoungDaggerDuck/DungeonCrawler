// Slimes (decision 0114), after the mock-ups the owner chose five of (tools/mockups/slimes.py, which this follows pixel for
// pixel). One body does them all: a dome, a drop or a leap seen from the side, of any width and height, painted in six tones
// of its kind in large clusters, the light from the upper left, a light rim low on the right where it shines through, its edge
// the darkest tone of its own colour all round. A kind adds what it carries: a sprout or a flower on its head, bubbles in it, a
// skull, or cracks with fire in them.
//
// This file is the hub: the kinds, the poses and what is asked for. SlimeArt.Body.cs paints the body, SlimeArt.Face.cs what is
// on it, SlimeArt.Strewn.cs what is about a slime: a puddle that is one, drops of it, fire, its skull in the air, a blast.
// Nothing here is higher off the ground than it is drawn: a hop's height is the scene's.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class SlimeArt
{
    /// <summary>The pictures a pose has for what stirs on a slime (a sprout, bubbles, flames), one after another.</summary>
    public const int Ticks = 4;

    // Dark (of what is drawn on it), shade, body, light, gloss, the light that shines through it; and, worked out from the first two, what lies deepest in its shade.
    static readonly Rgba[] MossTones = Jelly("#1f5a4c", "#2f8a5e", "#4fb873", "#90e08e", "#e8ffc6", "#74e6cc");
    static readonly Rgba[] PetalTones = Jelly("#8c3062", "#c25086", "#ec82a8", "#ffb6c8", "#fff2f4", "#ffcfa6");
    static readonly Rgba[] PuddleTones = Jelly("#20407c", "#3069b2", "#509ce2", "#92d2fa", "#f0fdff", "#7eeef0");
    static readonly Rgba[] EmberTones = Jelly("#3e252b", "#4d3032", "#66423d", "#8a5e50", "#b88a6c", "#c8481e");
    static readonly Rgba[] BoneTones = Jelly("#3b2c68", "#5b47a2", "#826ace", "#b29cf0", "#f0e8ff", "#d48ef2");

    // As what they came off (tools/mockups/gulp.py, decision 0218).
    static readonly Rgba[] GulpTones = Jelly("#12586a", "#1c7f8c", "#34a8a6", "#66d0ba", "#eafff2", "#a8efd2");

    static Rgba[] Tones(params string[] hex) => [.. hex.Select(Rgba.Hex)];
    static Rgba[] Jelly(params string[] hex) => [.. Tones(hex), Rgba.Lerp(Rgba.Hex(hex[0]), Rgba.Hex(hex[1]), 128)];

    enum Sort { Moss, Petal, Puddle, Ember, Bone, Gulp }

    static Sort SortOf(ushort kind) => kind switch
    {
        Creatures.MossSlime => Sort.Moss,
        Creatures.PetalSlime or Creatures.SmallPetalSlime or Creatures.PetalQueen => Sort.Petal,
        Creatures.PuddleSlime => Sort.Puddle,
        Creatures.Slimelet => Sort.Gulp,
        Creatures.EmberSlime => Sort.Ember,
        Creatures.BoneSlime => Sort.Bone,
        _ => throw new ArgumentException($"The creature '{Creatures.Of(kind).Name}' is no slime."),
    };

    static Rgba[] TonesOf(Sort sort) => sort switch
    {
        Sort.Moss => MossTones, Sort.Petal => PetalTones, Sort.Puddle => PuddleTones, Sort.Ember => EmberTones, Sort.Gulp => GulpTones, _ => BoneTones,
    };

    /// <summary>True for a creature that is drawn here.</summary>
    public static bool Draws(ushort kind) => Creatures.Of(kind).Family == "slime";

    /// <summary>One tone of a slime, by its number: its edge, shade, body, light, gloss and rim.</summary>
    public static Rgba Tone(ushort kind, int which) => TonesOf(SortOf(kind))[which];

    static bool IsSmall(ushort kind) => kind is Creatures.SmallPetalSlime or Creatures.Slimelet;

    // The queen of the petal slimes (decision 0158): one of her own kind, nearly twice as broad, with the petal that is her crown and a face to go with it (SlimeArt.Queen.cs).
    static bool IsQueen(ushort kind) => kind == Creatures.PetalQueen;

    /// <summary>
    /// How wide and high a slime's body is in a pose, in pixels. A small one's body gives by less.
    /// </summary>
    public static (int Wide, int High) SizeOf(ushort kind, SlimePose pose, bool sideways)
    {
        (int w, int h) = IsSmall(kind) ? (12, 9) : IsQueen(kind) ? (34, 23) : (16, 13);
        double give = IsSmall(kind) ? 0.7 : IsQueen(kind) ? 1.6 : 1;
        int By(double d) => (int)Math.Round(d * give);
        return pose switch
        {
            SlimePose.Tall => (w, h + 1),
            SlimePose.Wide => (w + 2, h - 1),
            SlimePose.Squat => (w + By(2), h - By(2)),
            SlimePose.Crouch => (w + By(4), h - By(5)),
            SlimePose.Launch => sideways ? (w, h + By(4)) : (w - By(3), h + By(4)),
            SlimePose.Rise => sideways ? (w, h + By(3)) : (w - By(2), h + By(3)),
            SlimePose.Fall => sideways ? (w, h + 1) : (w - 1, h + 1),
            SlimePose.Splat => (w + By(7), Math.Max(4, h - By(7))),
            SlimePose.Gather => (w + By(3), h - By(3)),
            SlimePose.Hurt => (w + By(2), h - By(2)),
            SlimePose.Wells => (24, 6),
            SlimePose.Stands => (20, 9),
            SlimePose.Holds => (24, 30),
            SlimePose.HoldsWide => (26, 29),
            SlimePose.Swells => (18, 15),
            SlimePose.SwellsMore => (20, 17),
            SlimePose.SwellsMost => (22, 19),
            SlimePose.SwellsFull => (25, 21),
            SlimePose.Gapes => (20, 16),
            SlimePose.Spits => (20, 11),
            _ => (w, h),
        };
    }

    /// <summary>
    /// A slime, in one of its facings, in a pose, with a face, at one of the ticks of what stirs on it. Its origin is the ground
    /// under its middle. The glint in its eyes is its glow, so that they are what is seen of it in the dark; the ember's fire is.
    /// </summary>
    public static Picture Paint(ushort kind, Facing facing, SlimePose pose, SlimeMood mood, int tick)
    {
        if ((uint)tick >= Ticks) throw new ArgumentOutOfRangeException(nameof(tick), $"A slime has {Ticks} ticks to a pose.");
        (int wide, int high) = SizeOf(kind, pose, facing == Facing.Side);
        if (pose is SlimePose.Holds or SlimePose.HoldsWide) mood = SlimeMood.None;
        if (pose is SlimePose.Blink or SlimePose.Hurt && mood != SlimeMood.None) mood = SlimeMood.Shut;
        if (pose is SlimePose.Gapes or SlimePose.Spits) mood = SlimeMood.Gape;
        var easel = new Easel(SortOf(kind), wide, high, facing, mood, tick * 2, pose switch
        {
            SlimePose.Launch or SlimePose.Rise => Foot.Drop,
            _ => Foot.Dome,
        }, facing == Facing.Side && !IsQueen(kind) && (pose is SlimePose.Launch or SlimePose.Rise or SlimePose.Fall) ? pose : null);
        easel.PaintBody();
        if (IsQueen(kind)) easel.PaintQueen();
        else
        {
            easel.PaintCarried();
            easel.PaintFace();
        }
        return easel.Done(Math.Max(6, wide + 1));
    }
}
