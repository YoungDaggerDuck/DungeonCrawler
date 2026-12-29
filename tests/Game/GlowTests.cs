// Glow, the player's second store (decision 0033): it fills back by itself and no further than full, the
// console says and sets it, and it is saved and hashed; and the hearts and the droplets show health and Glow
// as the owner asked, each part full as much as it is (VitalsView).

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Ui;
using Game.Worlds;

namespace Tests.Game;

public static class GlowTests
{
    static readonly TextMap Room = new(
        "########",
        "#......#",
        "#..@...#",
        "#......#",
        "########");

    [Test]
    public static void GlowFillsBackByItselfAndNoFurtherThanFull()
    {
        var play = new Play(Room);
        Check.Equal(GlowStore.Most, play.Player.Glow, "A new player's Glow is full.");
        // The command is carried out at the start of its tick, and the tick's own refill follows it.
        double aTick = GlowStore.RefillPerSecond * GameSession.Tick;
        play.Command("/glow 0");
        Check.Near(aTick, play.Player.Glow, 1e-12, "Set to nothing, it has filled by a tick's worth when the tick is over.");
        play.Step(10);
        Check.Near(GlowStore.RefillPerSecond * 10 + aTick, play.Player.Glow, aTick * 1.5, "In ten seconds more it fills by ten seconds' worth.");
        play.Step(GlowStore.Most / GlowStore.RefillPerSecond);
        Check.Equal(GlowStore.Most, play.Player.Glow, "Given long enough it is full, and goes no further.");
    }

    [Test]
    public static void TheConsoleSaysAndSetsGlow()
    {
        var play = new Play(Room);
        string command = "/" + GlowStore.Name.ToLowerInvariant();
        Check.Equal($"{GlowStore.Name} is 40 of 40.", play.Command(command).Text, "Alone, the command says how much there is.");
        double aTick = GlowStore.RefillPerSecond * GameSession.Tick;
        Note set = play.Command(command + " 12.5");
        Check.That(set.Kind == NoteKind.Reply && Math.Abs(play.Player.Glow - (12.5 + aTick)) < 1e-12, "With an amount it sets it (and the tick fills it on a little).");
        foreach (string wrong in new[] { " 41", " -1", " some", " 1 2", " NaN", " Infinity", " 1e3" })
        {
            double before = play.Player.Glow;
            Note refused = play.Command(command + wrong);
            Check.That(refused.Kind == NoteKind.Refused && Math.Abs(play.Player.Glow - Math.Min(GlowStore.Most, before + aTick)) < 1e-12, $"'{command + wrong}' is refused, and Glow is left as it was.");
        }
    }

    [Test]
    public static void GlowIsSavedAndHashed()
    {
        var full = new Play(Room);
        var spent = new Play(Room);
        spent.Command("/glow 3");
        full.Command("/glow");
        Check.That(full.Session.Hash() != spent.Session.Hash(), "Glow is in the session's hash.");
        SavedWorld saved = WorldJson.Read(WorldJson.Write(spent.Session, 1, Plan.GenVersion, "a test"));
        Check.Equal(spent.Player.Glow, saved.Player.Glow, "It is saved to the bit.");
    }

    [Test]
    public static void EachHeartAndDropletShowsItsShareAndHowFullItIs()
    {
        double per = VitalsView.PerHeart(Player.MostHealth);
        Check.Equal(10.0, per, "Each heart is a tenth of a new player's most health.");
        Check.Equal(10, VitalsView.HeartsFor(Player.MostHealth), "Which is ten hearts.");
        Check.That(VitalsView.HeartsFor(50) == 5 && VitalsView.PerHeart(50) == 10, "A most of 50 is five hearts of 10.");
        Check.That(VitalsView.HeartsFor(110) == 11 && VitalsView.PerHeart(110) == 10, "One more heart given is one more heart shown (decision 0138).");
        Check.That(VitalsView.HeartsFor(180) == 18 && VitalsView.PerHeart(180) == 10, "Eighteen are shown in two rows (decision 0205).");
        Check.That(VitalsView.HeartsFor(300) == 24 && VitalsView.PerHeart(300) == 12.5, "Past two rows' worth a heart's share grows: a most of 300 is twenty-four hearts of 12.5.");
        Check.That(Enumerable.Range(0, 10).All(i => VitalsView.Fill(150, 15, i) == 1), "So at 150 of 150 all ten are full: nothing of it goes unshown.");
        Check.That(VitalsView.Fill(75, 15, 4) == 1 && VitalsView.Fill(75, 15, 5) == 0, "And at 75 of 150, five are.");
        double[] hearts = [.. Enumerable.Range(0, Layout.VitalsCount).Select(i => VitalsView.Fill(73, per, i))];
        Check.That(hearts.Take(7).All(f => f == 1), "With 73 of 100, seven hearts are full.");
        Check.Near(0.3, hearts[7], 1e-9, "The eighth is three tenths full.");
        Check.That(hearts.Skip(8).All(f => f == 0), "And the last two are empty.");
        double[] droplets = [.. Enumerable.Range(0, Layout.VitalsCount).Select(i => VitalsView.Fill(13, GlowStore.PerDroplet, i))];
        Check.That(droplets.Take(3).All(f => f == 1) && Math.Abs(droplets[3] - 0.25) < 1e-9 && droplets.Skip(4).All(f => f == 0),
            "With 13 Glow, three droplets are full, the fourth a quarter, the rest empty.");
    }

    [Test]
    public static void HeartsAndDropletsArePaintedFullAsFarAsTheyAre()
    {
        var art = new ArtLibrary();
        var play = new Play(Room);
        play.Command("/glow 13");
        play.Player.Health = 73;
        play.Player.Glow = 13;
        Layout layout = Layout.For(640, 360);
        int s = layout.Scale;
        var canvas = new PixelCanvas(640, 360);
        VitalsView.Draw(canvas, art, layout, play.Player);

        Rgba[] flame = Palette.Flame, cloth = Palette.Cloth;
        // The share of a cell's columns (or rows, for a droplet) that hold any pixel of the full picture's tones.
        double Full(Rect cell, Rgba[] tones, bool across)
        {
            int lines = across ? (int)cell.W / s : (int)cell.H / s, full = 0;
            for (int l = 0; l < lines; l++)
            {
                bool any = false;
                for (int k = 0; k < (across ? (int)cell.H / s : (int)cell.W / s) && !any; k++)
                {
                    int x = (int)cell.X + (across ? l : k) * s, y = (int)cell.Y + (across ? k : l) * s;
                    Rgba c = canvas.GetPixel(x, y);
                    any = tones.Any(t => t.R == c.R && t.G == c.G && t.B == c.B);
                }
                if (any) full++;
            }
            return full / (double)lines;
        }
        for (int i = 0; i < 7; i++) Check.That(Full(layout.Cell(layout.Hearts, i), flame, true) > 0.6, $"Heart {i + 1} is painted full.");
        double eighth = Full(layout.Cell(layout.Hearts, 7), flame, true);
        Check.That(eighth > 0.1 && eighth < 0.5, $"The eighth is painted part full, from the left ({eighth:0.00} of its columns).");
        Check.That(Full(layout.Cell(layout.Hearts, 9), flame, true) == 0, "The tenth is painted empty.");

        Check.That(Full(layout.Cell(layout.Droplets, 0), cloth, false) > 0.6, "The first droplet is painted full.");
        Rect fourth = layout.Cell(layout.Droplets, 3);
        double part = Full(fourth, cloth, false);
        Check.That(part > 0 && part < 0.5, $"The fourth is painted part full ({part:0.00} of its rows).");
        bool topEmpty = true;
        for (int x = (int)fourth.X; x < fourth.Right; x += s)
        {
            Rgba c = canvas.GetPixel(x, (int)fourth.Y + s);
            topEmpty &= !cloth.Any(t => t.R == c.R && t.G == c.G && t.B == c.B);
        }
        Check.That(topEmpty, "A droplet part full fills from the bottom, as a liquid does: its top is empty.");
        Check.That(Full(layout.Cell(layout.Droplets, 9), cloth, false) == 0, "The tenth droplet is painted empty.");

        // Past two rows' worth a heart's share grows (decisions 0033, 0138 and 0205): with a most of 300, each heart is 12.5, so
        // 175 is fourteen full hearts, two of them in the second row, and ten empty, where hearts of 10 would have shown seventeen and a half.
        var hardy = new Player(play.Session, 0, 0) { MaxHealth = 300, Health = 175 };
        canvas = new PixelCanvas(640, 360);
        layout.HeartsShown = VitalsView.HeartsFor(hardy.MaxHealth);
        VitalsView.Draw(canvas, art, layout, hardy);
        for (int i = 0; i < 14; i++) Check.That(Full(layout.HeartCell(i), flame, true) > 0.6, $"With 175 of 300, heart {i + 1} is painted full.");
        for (int i = 14; i < 24; i++) Check.That(Full(layout.HeartCell(i), flame, true) == 0, $"With 175 of 300, heart {i + 1} is painted empty.");
    }
}
