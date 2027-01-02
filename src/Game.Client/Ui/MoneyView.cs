// An amount of money as every window shows it (decision 0250): how many of gold, of silver and of copper, those there are any of, each before a small coin of its metal. (Money.cs says what each is worth.)

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;

namespace Game.Ui;

public static class MoneyView
{
    // In the interface's art pixels: a small coin, how far it is after its number, how far the next number is after it, and how far over the foot of the letters its top is.
    const int Coin = 5, After = 1, Apart = 2, Over = 6;

    /// <summary>How broad an amount is, in window pixels.</summary>
    public static double Measure(Lettering lettering, int amount, int s)
    {
        (int gold, int silver, int copper) = Money.Parts(amount);
        double wide = Part(gold) + Part(silver) + (copper > 0 || amount <= 0 ? Part(Math.Max(copper, 0), any: true) : 0);
        return Math.Max(0, wide - Apart * s);

        double Part(int many, bool any = false) => many > 0 || any ? lettering.Measure(Figures.Of(many), s) + (After + Coin + Apart) * s : 0;
    }

    /// <summary>Writes an amount from a place on, on a line of letters. It gives back where it ends.</summary>
    public static double Draw(IPainter painter, Lettering lettering, ArtLibrary art, int amount, double x, double baseline, int s, Rgba colour, double strength = 1, bool ringed = true)
    {
        (int gold, int silver, int copper) = Money.Parts(amount);
        if (gold > 0) Part(gold, 0);
        if (silver > 0) Part(silver, 1);
        if (copper > 0 || amount <= 0) Part(Math.Max(copper, 0), 2);
        return x - Apart * s;

        void Part(int many, int kind)
        {
            string figures = Figures.Of(many);
            lettering.Write(painter, figures, x, baseline, s, colour, ringed: ringed);
            x += lettering.Measure(figures, s) + After * s;
            painter.Alpha = strength;
            painter.DrawImage(art.TinyCoin(kind), Math.Round(x / s) * s, Math.Round(baseline / s) * s - Over * s, Coin * s, Coin * s);
            painter.Alpha = 1;
            x += (Coin + Apart) * s;
        }
    }

    /// <summary>The same with its right end at a place.</summary>
    public static void DrawTo(IPainter painter, Lettering lettering, ArtLibrary art, int amount, double right, double baseline, int s, Rgba colour, double strength = 1) =>
        Draw(painter, lettering, art, amount, right - Measure(lettering, amount, s), baseline, s, colour, strength);
}
