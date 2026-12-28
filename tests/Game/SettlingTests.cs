// What settles on whoever walks in the silver meadow (decision 0178): where it lies is worked out from the shape of whatever they wear, it comes and goes evenly with their steps, never lies on a face, and goes with them as they move. Saved to be looked at: build/shots/settles/.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Life;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class SettlingTests
{
    static readonly ushort[] Heads = [Items.None, Items.BlossomHat, Items.MossHood, Items.GlowcapCrown, Items.FishersHat, Items.FlowerWreath, Items.CaptainsHat];

    // Somebody with something settled on them.
    static void Put(PixelCanvas on, int x, int y, Picture who, PixelCanvas? over)
    {
        on.DrawImage(who.Colour, x - who.OriginX, y - who.OriginY);
        if (over != null) on.DrawImage(over, x - SettleField.FeetX, y - SettleField.FeetY);
    }

    [Test]
    public static void OnEverythingThereIsToWear()
    {
        var art = new ArtLibrary();
        (ushort Body, ushort Legs, bool Ravens)[] rest = [(Items.None, Items.None, false), (Items.BlossomRobe, Items.BlossomSandals, false), (Items.MossTunic, Items.MossLeggings, false), (Items.None, Items.Waders, true)];
        const int cell = 40, high = 48;
        int[] levels = [0, 5, 10, 15, 20];
        var sheet = new PixelCanvas((4 * levels.Length + 1) * cell, (Heads.Length + 3) * high);
        sheet.Fill(Rgba.Hex("#6f7a86"));
        for (int row = 0; row < Heads.Length + 3; row++)
        {
            (ushort body, ushort legs, bool ravens) = rest[row < Heads.Length ? row % 3 : row - Heads.Length + 1];
            FigureLook look = FigureLook.Wearing(row < Heads.Length ? Heads[row] : Items.None, body, legs, ravens);
            int column = 0;
            foreach (Heading heading in new[] { Heading.South, Heading.East, Heading.North, Heading.West })
                foreach (int level in levels)
                    Put(sheet, column++ * cell + cell / 2, row * high + high - 5, art.Figure(look, heading), level == 0 ? null : art.Settled(look, heading, FigurePose.Stand, FigurePose.Stand, 0, SettleKinds.Ash, level));
        }
        Repo.SaveShot("settles/ash.png", Pixels.Enlarged(sheet, 3));
    }

    [Test]
    public static void OnBeastsAndOfOtherKinds()
    {
        var art = new ArtLibrary();
        const int cell = 48, high = 52;
        ushort[] kinds = [Creatures.Mossback, Creatures.Stoneback, Creatures.Hornback, Creatures.Cinderback, Creatures.Emberback, Creatures.Turkey, Creatures.WhiteRabbit, Creatures.Fox];
        var sheet = new PixelCanvas(12 * cell, (kinds.Length + 4) * high);
        sheet.Fill(Rgba.Hex("#6f7a86"));
        for (int row = 0; row < kinds.Length; row++)
        {
            int column = 0;
            foreach (Heading heading in new[] { Heading.South, Heading.East, Heading.North })
                foreach (int level in new[] { 0, 8, 14, 20 })
                {
                    ushort kind = kinds[row];
                    Picture standing = BackArt.Draws(kind) ? art.Back(kind).Of(heading, BackPose.Stand) : art.Creature(kind, heading switch { Heading.South => Facing.Front, Heading.North => Facing.Back, _ => Facing.Side });
                    Put(sheet, column++ * cell + cell / 2, row * high + high - 8, standing, level == 0 ? null : art.Settled(standing, standing, SettleKinds.Ash, level));
                }
        }
        int line = kinds.Length;
        foreach (SettleKind kind in new[] { SettleKinds.Snow, SettleKinds.Petals, SettleKinds.Sand, SettleKinds.Pollen })
        {
            int column = 0;
            foreach (ushort head in new[] { Items.None, Items.BlossomHat, Items.MossHood, Items.CaptainsHat })
                foreach (int level in new[] { 8, 14, 20 })
                {
                    FigureLook look = FigureLook.Wearing(head, column % 2 == 0 ? Items.None : Items.MossTunic, Items.None);
                    Heading heading = column % 3 == 1 ? Heading.East : Heading.South;
                    Put(sheet, column++ * cell + cell / 2, line * high + high - 6, art.Figure(look, heading), art.Settled(look, heading, FigurePose.Stand, FigurePose.Stand, 0, kind, level));
                }
            line++;
        }
        Repo.SaveShot("settles/others.png", Pixels.Enlarged(sheet, 3));
    }

    [Test]
    public static void ItNeverLiesOnAFaceAndGoesWithThem()
    {
        // In whatever they wear and whatever they do, what has settled lies on them and nowhere else, on no face and no hand; and as they walk it goes with them, the same flakes on the same places: as many as there are, but for a few at an edge that comes and goes.
        var art = new ArtLibrary();
        var field = new SettleField();
        foreach (ushort head in Heads)
            foreach (ushort body in new[] { Items.None, Items.BlossomRobe, Items.MossTunic })
                foreach (Heading heading in Enum.GetValues<Heading>())
                {
                    FigureLook look = FigureLook.Wearing(head, body, Items.None);
                    var many = new List<int>();
                    foreach (FigurePose pose in (ReadOnlySpan<FigurePose>)[FigurePose.Stand, .. Enumerable.Range(0, 8).Select(k => FigurePose.Walk + k), FigurePose.Blow, FigurePose.Blow6, FigurePose.Out, FigurePose.Cheer])
                    {
                        FigurePose legs = pose is >= FigurePose.Walk and < FigurePose.Blow ? pose : FigurePose.Stand;
                        PixelCanvas over = art.Settled(look, heading, pose, legs, 0, SettleKinds.Ash, SettleArt.Levels);
                        art.Figures.Fill(field, look, heading, pose, legs);
                        int lies = 0;
                        for (int i = 0; i < over.Pixels.Length; i++)
                        {
                            if (over.Pixels[i] == 0) continue;
                            lies++;
                            Check.That(field.Light[i] != 0, $"In {Items.Of(head).Name} and {Items.Of(body).Name}, {pose} to the {heading}, it lies where something can lie.");
                        }
                        if (pose is >= FigurePose.Walk and < FigurePose.Blow) many.Add(lies);
                        Check.That(lies > 8, $"In {Items.Of(head).Name}, {pose} to the {heading}, some of it is seen ({lies} pixels).");
                    }
                    Check.That(many.Max() - many.Min() <= Math.Max(7, many.Max() * 0.22), $"In {Items.Of(head).Name} and {Items.Of(body).Name}, walking {heading}, there is as much of it at every step ({string.Join(", ", many)}).");
                }
    }

    [Test]
    public static void NoneOfItLiesUnderABrim()
    {
        var art = new ArtLibrary();
        // The hair under a straw hat and a captain's hat is clean, however much there is on the hat.
        foreach (ushort hat in new[] { Items.BlossomHat, Items.CaptainsHat, Items.FishersHat })
        {
            FigureLook look = FigureLook.Wearing(hat, Items.None, Items.None), bald = look with { Hair = FigureLook.None };
            PixelCanvas over = art.Settled(look, Heading.South, FigurePose.Stand, FigurePose.Stand, 0, SettleKinds.Snow, SettleArt.Levels);
            Picture with = art.Figure(look, Heading.South), without = art.Figure(bald, Heading.South);
            int hair = 0, covered = 0;
            for (int y = 0; y < SettleField.High; y++)
                for (int x = 0; x < SettleField.Wide; x++)
                {
                    int px = x - SettleField.FeetX, py = y - SettleField.FeetY;
                    if (with.Colour.GetPixel(px + with.OriginX, py + with.OriginY) == without.Colour.GetPixel(px + without.OriginX, py + without.OriginY)) continue;
                    hair++;
                    if (over.GetPixel(x, y).A > 0) covered++;
                }
            Check.That(hair > 10, $"Hair is seen under a {Items.Of(hat).Name} ({hair} pixels).");
            Check.That(covered <= hair / 8, $"And it is clean ({covered} of {hair} pixels are not).");
        }
    }

    // A field whose west is a silver meadow and whose east is earth.
    static (Hands H, Play Play) Meadow()
    {
        var play = new Play(new TextMap([new string('#', 64), .. Enumerable.Repeat("#" + new string('.', 62) + "#", 9), new string('#', 64)]));
        for (int y = 1; y < 10; y++)
            for (int x = 1; x < 26; x++) play.World.SetTile(TileLayer.Ground, x, y, Tiles.SilverGrass);
        play.Stand(4.5, 5.5);
        return (new Hands(play.Session), play);
    }

    [Test]
    public static void ItComesWithTheirStepsAndGoesInTwenty()
    {
        (Hands h, Play play) = Meadow();
        Settlings settlings = h.Playing.Scene.Settlings;
        int On() => settlings.On(Settlings.You).Level;
        h.For(1.0);
        Check.Equal(0, On(), "Nothing comes to whoever stands still.");
        h.Down(Keys.D);
        int last = 0;
        while (h.Player.Body.X < 24 * World.TS)
        {
            h.Frame();
            Check.That(On() >= last, "In the meadow it only comes.");
            last = On();
        }
        Check.Equal(SettleArt.Levels, last, "After a walk through the meadow there is as much on them as there is room for.");
        while (h.Player.Body.X < 26 * World.TS) h.Frame();
        double from = h.Player.Body.X;
        var seen = new List<int>();
        while (On() > 0)
        {
            h.Frame();
            Check.That(On() <= last, "Outside it only goes.");
            if (On() < last)
            {
                Check.Equal(last - 1, On(), "It goes a little at a time.");
                Check.That(h.Playing.Scene.Temple.Dust.Count > 0, "And what goes is seen to fall.");
            }
            last = On();
            Check.That(h.Player.Body.X < from + 30 * World.TS, "It is gone before they have gone thirty tiles.");
        }
        h.Up(Keys.D);
        double steps = (h.Player.Body.X - from) / World.TS;
        Check.That(steps is > 17 and < 23, $"It is gone after some twenty steps ({steps:0.0}).");
        Check.That(h.Playing.Scene.Movers.All(m => m.Order != WorldRenderer.PlayerOrder || m.Id == 0), "And nothing is laid over them any more.");
    }

    [Test]
    public static void ItStaysOnWhoeverStandsAndABlowShakesItOff()
    {
        (Hands h, Play play) = Meadow();
        Settlings settlings = h.Playing.Scene.Settlings;
        play.Stand(40.5, 5.5);
        h.For(0.3);
        settlings.Put(Settlings.You, SettleKinds.Ash, 1, h.Player.Body.X, h.Player.Body.Y, h.Session.Clock);
        h.For(5);
        Check.Equal(SettleArt.Levels, settlings.On(Settlings.You).Level, "Whoever stands still keeps what lies on them.");
        Check.That(h.Playing.Scene.Movers.Any(m => m.Order == WorldRenderer.PlayerOrder && m.Id > 1000), "It is seen on them.");
        h.Session.Fighting.Land(h.Player, new Hit(5, 0, 0, null));
        h.For(0.1);
        Check.That(settlings.On(Settlings.You).Level is > 10 and < SettleArt.Levels, $"A blow shakes some of it off ({settlings.On(Settlings.You).Level} of {SettleArt.Levels} are left).");
    }

    [Test]
    public static void OneThingLiesOnThemAtATime()
    {
        var settlings = new Settlings();
        double x = 0, clock = 0;
        Settlings.Lying Step(SettleKind? on) => settlings.Goes(7, x += World.TS, 0, on, clock += 0.2);
        Step(SettleKinds.Ash);
        for (int k = 0; k < 20; k++) Step(SettleKinds.Ash);
        Check.That(settlings.On(7) is { Kind.Name: "ash", Level: SettleArt.Levels }, "Ash lies on it.");
        int steps = 0;
        while (settlings.On(7).Kind != SettleKinds.Snow)
        {
            Step(SettleKinds.Snow);
            Check.That(++steps < 13, "In the snow the ash goes twice as fast.");
        }
        Check.That(steps > 8, "But not at once.");
        // A leap is no walk, and neither is being away.
        for (int k = 0; k < 60; k++) Step(SettleKinds.Snow);
        int before = settlings.On(7).Level;
        settlings.Goes(7, x += 400 * World.TS, 0, null, clock += 0.2);
        Check.Equal(before, settlings.On(7).Level, "A leap across the world takes nothing off.");
        settlings.Goes(7, x += 2 * World.TS, 0, null, clock += 60);
        Check.Equal(before, settlings.On(7).Level, "Nor does the way of somebody nobody saw.");
    }

    [Test]
    public static void ItTakesNoMoreRoomHoweverMuchThereIsToWear()
    {
        // Many outfits, one after another, with ash on: a handful of them is kept, and so many pictures of ash and no more; and a frame with nothing new in it makes nothing.
        var art = new ArtLibrary();
        var kept = new List<PixelCanvas>();
        for (int k = 0; k < 40; k++)
            for (int step = 0; step < 8; step++)
            {
                var look = new FigureLook(Hat: (byte)(k % 8), Body: (byte)(k % 3), HairColour: (byte)(k % 6), Skin: (byte)(k % 5));
                art.Figure(look, Heading.East, FigurePose.Walk + step);
                kept.Add(art.Settled(look, Heading.East, FigurePose.Walk + step, FigurePose.Walk + step, 0, SettleKinds.Ash, 12));
            }
        Check.That(kept.Distinct().Count() <= SettleArt.Kept, $"No more than {SettleArt.Kept} pictures of ash are kept ({kept.Distinct().Count()}).");
        var last = new FigureLook(Hat: 7, Body: 0, HairColour: 3, Skin: 4);
        for (int step = 0; step < 8; step++) art.Settled(last, Heading.East, FigurePose.Walk + step, FigurePose.Walk + step, 0, SettleKinds.Ash, 12);
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int k = 0; k < 400; k++) art.Settled(last, Heading.East, FigurePose.Walk + k % 8, FigurePose.Walk + k % 8, 0, SettleKinds.Ash, 12);
        Check.Equal(0L, GC.GetAllocatedBytesForCurrentThread() - before, "Asking again for what is there makes nothing new.");
        var watch = System.Diagnostics.Stopwatch.StartNew();
        for (int k = 0; k < 200; k++) art.Settled(last, Heading.East, FigurePose.Walk + k % 8, FigurePose.Walk + k % 8, 0, SettleKinds.Ash, 1 + k % 20);
        Console.WriteLine($"    a picture of ash is worked out in {watch.Elapsed.TotalMilliseconds / 200:0.000} ms");
    }
}
