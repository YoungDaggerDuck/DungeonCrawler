// What ails the player (Player.cs is the hub; decision 0256; the numbers are Content's Ailments.cs): they burn, are poisoned, or go slowly, each for a while, side by side. Each comes with a hit and is laid on afresh by the next, never on top of it.
//
// Its harm is slight, as a fire's is: it gives no moment of safety. Whoever goes into the water stops burning, and poison leaves them a little.

using Game.Content;

namespace Game.Sim;

public sealed partial class Player
{
    readonly double[] ailing = new double[Ailments.Count];

    /// <summary>For how many seconds yet something ails them; and whether it does.</summary>
    public double AilsFor(Ailment what) => ailing[(int)what];
    public bool Ails(Ailment what) => ailing[(int)what] > 0;

    /// <summary>Something is laid on them for so many seconds, or for longer, if it was on them already.</summary>
    public void Suffer(Ailment what, double seconds)
    {
        if (what == Ailment.None || !Alive || seconds <= 0 || what == Ailment.Burns && InWater) return;
        // (With silver on their wounds neither takes: decision 0286.)
        if (s.Trinkets.Clean > 0 && what is Ailment.Burns or Ailment.Poisoned) return;
        ailing[(int)what] = Math.Min(Ailments.Longest, Math.Max(ailing[(int)what], seconds));
    }

    /// <summary>All of it is gone.</summary>
    internal void Recovers() => Array.Clear(ailing);

    /// <summary>Silver is laid on: what burns and poisons them is over, and for so long nothing does (decision 0286).</summary>
    void Cleansed(double seconds)
    {
        (ailing[(int)Ailment.Burns], ailing[(int)Ailment.Poisoned]) = (0, 0);
        s.Trinkets.Cleans(seconds);
    }

    // How fast they go with it.
    double AilingPace => Ails(Ailment.Slowed) && !Bag.Has(Trick.Treads) ? Ailments.SlowPace : 1;

    /// <summary>It rains on them: they do not burn any more (decision 0269).</summary>
    internal void Doused() => ailing[(int)Ailment.Burns] = 0;

    void StepAilments(double dt)
    {
        if (Ails(Ailment.Burns) && InWater) ailing[(int)Ailment.Burns] = 0;
        for (int k = 1; k < ailing.Length && Alive; k++)
        {
            double was = ailing[k];
            if (was <= 0) continue;
            ailing[k] = was - dt < dt / 2 ? 0 : was - dt;
            (double harm, double every) = (Ailment)k switch { Ailment.Burns => (Ailments.BurnHarm, Ailments.BurnEvery), Ailment.Poisoned => (Ailments.PoisonHarm, Ailments.PoisonEvery), _ => (0, 1.0) };
            if (harm <= 0 || Math.Ceiling(was / every - 1e-9) == Math.Ceiling(ailing[k] / every - 1e-9)) continue;
            if (k == (int)Ailment.Poisoned) harm = Math.Min(harm, Health - Ailments.PoisonLeaves);
            if (harm > 0) s.Fighting.Land(this, new Hit(harm, 0, 0, null, Slight: true, Within: true));
        }
    }
}
