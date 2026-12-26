// The slimes' pictures (SlimeArt.cs, decision 0114): every pose of each, in every facing and at every tick, has hard edges, an
// edge of its own colour that is not black, and stands on its place; and the sheets for the eye.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Tests.Game;

public static class SlimeArtTests
{
    static readonly ushort[] Kinds = [.. Creatures.All.Where(c => SlimeArt.Draws(c.Id)).Select(c => c.Id)];
    static readonly SlimePose[] Poses = Enum.GetValues<SlimePose>();

    // The poses a kind is ever seen in.
    static bool Has(ushort kind, SlimePose pose) => pose switch
    {
        SlimePose.Holds or SlimePose.HoldsWide or SlimePose.Wells or SlimePose.Stands => kind == Creatures.PuddleSlime,
        SlimePose.Swells or SlimePose.SwellsMore or SlimePose.SwellsMost or SlimePose.SwellsFull => kind == Creatures.EmberSlime,
        SlimePose.Gapes or SlimePose.Spits => kind == Creatures.BoneSlime,
        _ => true,
    };

    [Test]
    public static void EveryPoseOfASlimeHasHardEdgesAndStandsOnItsPlace()
    {
        foreach (ushort kind in Kinds)
            foreach (Facing facing in Enum.GetValues<Facing>())
                foreach (SlimePose pose in Poses.Where(p => Has(kind, p)))
                    foreach (SlimeMood mood in new[] { SlimeMood.Calm, SlimeMood.Angry, SlimeMood.None })
                        for (int tick = 0; tick < SlimeArt.Ticks; tick++)
                        {
                            Picture picture = SlimeArt.Paint(kind, facing, pose, mood, tick);
                            string which = $"The {Creatures.Of(kind).Name} ({facing}, {pose}, {mood}, {tick})";
                            Hard(picture, which);
                            Check.Equal(picture.Height, picture.OriginY, $"{which} stands on the ground: its lowest pixels are just above its place.");
                            Check.Equal(picture.Width, picture.OriginX * 2, $"{which} is as wide on either side of its middle.");
                        }
    }

    static void Hard(Picture picture, string which)
    {
        bool any = false;
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                Rgba c = picture.Colour.GetPixel(x, y);
                if (c.A == 0) continue;
                any = true;
                Check.Equal((byte)255, c.A, $"{which} has hard edges.");
                bool edge = x == 0 || y == 0 || x == picture.Width - 1 || y == picture.Height - 1 || picture.Colour.GetPixel(x - 1, y).A == 0 || picture.Colour.GetPixel(x + 1, y).A == 0
                    || picture.Colour.GetPixel(x, y - 1).A == 0 || picture.Colour.GetPixel(x, y + 1).A == 0;
                if (edge) Check.That(c.R + c.G + c.B > 110, $"{which} is edged in a dark tone of its own, never near black ({c}).");
            }
        Check.That(any, $"{which} is something.");
    }

    [Test]
    public static void WhatIsAboutASlimeHasHardEdgesToo()
    {
        for (int i = 0; i < SlimeArt.Ticks; i++) { Hard(SlimeArt.Lying(i, false), "A slime lying"); Hard(SlimeArt.Lying(i, true), "A slime lying and looking"); }
        for (int i = 0; i < 3; i++) { Check.That(SlimeArt.Fire(i, true).Glow != null && SlimeArt.Fire(i, false).Glow != null, "Burning ground is lit."); }
        for (int i = 0; i < SlimeArt.BurstFrames; i++) Check.That(SlimeArt.Burst(i).Glow != null, "A blast is lit.");
        PixelCanvas once = SlimeArt.SkullTurned(1), whole = SlimeArt.SkullTurned(4);
        Check.That(!once.SamePixels(SlimeArt.SkullTurned(0)), "A skull in the air turns.");
        Check.That(whole.SamePixels(SlimeArt.SkullTurned(0)), "And comes round.");
        Check.That(!SlimeArt.Lying(0, false).Colour.SamePixels(SlimeArt.Lying(0, true).Colour), "A puddle that looks has eyes.");
    }

    [Test]
    public static void TheSlimesOnSheets()
    {
        const int cell = 56, scale = 3;
        foreach (ushort kind in Kinds)
        {
            SlimePose[] poses = [.. Poses.Where(p => Has(kind, p))];
            var sheet = new PixelCanvas(poses.Length * cell, 4 * cell);
            sheet.Fill(Rgba.Hex("#3a3446"));
            for (int i = 0; i < poses.Length; i++)
            {
                SlimeMood mood = i is > 3 and < 7 ? SlimeMood.Angry : SlimeMood.Calm;
                Put(sheet, SlimeArt.Paint(kind, Facing.Side, poses[i], mood, i % SlimeArt.Ticks), i * cell + cell / 2, cell - 8);
                Put(sheet, SlimeArt.Paint(kind, Facing.Front, poses[i], mood, i % SlimeArt.Ticks), i * cell + cell / 2, cell * 2 - 8);
                Put(sheet, SlimeArt.Paint(kind, Facing.Back, poses[i], mood, i % SlimeArt.Ticks), i * cell + cell / 2, cell * 3 - 8);
                Put(sheet, SlimeArt.Paint(kind, Facing.Side, poses[i], i % 2 == 0 ? SlimeMood.Angry : SlimeMood.None, i % SlimeArt.Ticks), i * cell + cell / 2, cell * 4 - 8);
            }
            Repo.SaveShot($"slimes/{Creatures.Of(kind).Name}.png", Pixels.Enlarged(sheet, scale));
        }
        var about = new PixelCanvas(8 * 100, 5 * 72);
        var figures = new FigureParts();
        about.Fill(Rgba.Hex("#3a3446"));
        for (int i = 0; i < SlimeArt.BurstFrames; i++) Put(about, SlimeArt.Burst(i), i * 100 + 50, 56);
        for (int i = 0; i < SlimeArt.RingFrames; i++) { PixelCanvas ring = SlimeArt.Ring(Creatures.MossSlime, i); Put(about, new Picture(ring, ring.Width / 2, ring.Height / 2), i * 100 + 50, 72 + 36); }
        for (int i = 0; i < 4; i++) { Put(about, SlimeArt.Lying(i, i > 1), i * 40 + 20, 180); PixelCanvas skull = SlimeArt.SkullTurned(i); Put(about, new Picture(skull, 4, 4), i * 24 + 190, 180); }
        for (int i = 0; i < 3; i++) { Put(about, SlimeArt.Fire(i, false), i * 30 + 320, 184); Put(about, SlimeArt.Fire(i, true), i * 30 + 420, 184); }
        for (int i = 0; i < Kinds.Length; i++) { PixelCanvas large = SlimeArt.Drop(Kinds[i], true), small = SlimeArt.Drop(Kinds[i], false); Put(about, new Picture(large, 2, 4), i * 20 + 530, 184); Put(about, new Picture(small, 1, 2), i * 20 + 538, 184); }
        for (int i = 0; i < 4; i++)
        {
            SlimePose pose = i % 2 == 0 ? SlimePose.Holds : SlimePose.HoldsWide;
            Put(about, SlimeArt.Paint(Creatures.PuddleSlime, Facing.Front, pose, SlimeMood.None, i), i * 60 + 40, 270);
            Picture held = figures.Whole(FigureLook.Player, Heading.South, FigurePose.Stand, FigurePose.Stand);
            Put(about, held with { Colour = Sprites.Tinted(held.Colour, SlimeArt.Tone(Creatures.PuddleSlime, 2), 0.4) }, i * 60 + 40, 266);
            Put(about, SlimeArt.Front(Creatures.PuddleSlime, pose, i), i * 60 + 40, 270);
        }
        for (ushort i = 0; i < 12; i++) { PixelCanvas item = ItemArt.Paint(new[] { Items.Wood, Items.PalmWood, Items.CherryWood, Items.PineWood, Items.Stone, Items.Earth, Items.Moss, Items.Mushroom, Items.Bloom, Items.Blossom, Items.Gel, Items.Ember }[i]); Put(about, new Picture(item, 8, 16), i * 24 + 300, 260); }
        for (ushort i = 0; i < 5; i++) { PixelCanvas item = ItemArt.Paint(new[] { Items.MossHood, Items.MossTunic, Items.MossLeggings, Items.PebbleCharm, Items.Workbench }[i]); Put(about, new Picture(item, 8, 16), i * 24 + 300, 290); }
        Repo.SaveShot("slimes/about.png", Pixels.Enlarged(about, 3));
    }

    static void Put(PixelCanvas into, Picture picture, int x, int y)
    {
        for (int v = 0; v < picture.Height; v++)
            for (int u = 0; u < picture.Width; u++)
                if (picture.Colour.GetPixel(u, v) is { A: > 0 } c) into.SetPixel(x - picture.OriginX + u, y - picture.OriginY + v, c);
    }
}
