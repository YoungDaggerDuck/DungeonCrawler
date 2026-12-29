// The hermit's kettle (Hermit.cs is the hub; decision 0215): something out of the hand goes in with E, three things in all; it boils; and with E once more it is drunk. What a kettle looks like is its tile's state. It is used whether he is there or not, and he has a word to say to it if he is.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Hermit
{
    // From how far off he sees what somebody does at his kettle.
    const double Watches = 9 * TS;

    (int X, int Y) KettleTile(HermitState st) => (st.X + HermitPlan.KettleAt.X, st.Y + HermitPlan.KettleAt.Y);

    /// <summary>Uses the kettle on a tile.</summary>
    internal bool UsesKettle(int x, int y)
    {
        if (State is not { } st || KettleTile(st) != (x, y) || st.Boils > 0) return false;
        double px = (x + 0.5) * TS, py = (y + 1) * TS;
        if (st.Done)
        {
            Brew brew = Brews.Of(st.In[0], st.In[1], st.In[2]);
            st.In.Clear();
            Looks(x, y, Brews.Water);
            if (brew.Meal != MealKind.None) s.Player.Drinks(brew.Meal, brew.For);
            s.Sounds.At(Cues.Drinks, s.Player.Body.X, s.Player.Body.Y);
            Tell(HermitMoment.Drunk, px, py, brew.Look);
            Comments(st, brew.Says);
            return true;
        }
        ushort held = s.Player.Held.Item;
        MealKind savour = held == Items.None ? MealKind.None : Brews.Savour(held);
        if (savour == MealKind.None)
        {
            if (held != Items.None) Comments(st, HermitLines.NotThat);
            return held != Items.None;
        }
        s.Player.Bag.Take(s.Player.Slot, 1);
        st.In.Add(savour);
        Looks(x, y, (int)savour);
        s.Sounds.At(Cues.KettlePlop, px, py - 12);
        Tell(HermitMoment.Plops, px, py, (int)savour);
        if (st.In.Count < Brews.Holds) Comments(st, HermitLines.Goes[st.In.Count - 1]);
        else
        {
            st.Boils = Brews.Takes;
            s.Sounds.At(Cues.KettleBoils, px, py - 12);
            Tell(HermitMoment.Boils, px, py);
        }
        return true;
    }

    void StepKettle(HermitState st, double dt)
    {
        if (st.Boils <= 0) return;
        st.Boils = st.Boils - dt < dt / 2 ? 0 : st.Boils - dt;
        if (st.Boils > 0) return;
        (int x, int y) = KettleTile(st);
        int look = Brews.Of(st.In[0], st.In[1], st.In[2]).Look;
        Looks(x, y, look);
        s.Sounds.At(Cues.KettleDone, (x + 0.5) * TS, y * TS);
        Tell(HermitMoment.Done, (x + 0.5) * TS, (y + 1) * TS, look);
    }

    void Looks(int x, int y, int look)
    {
        if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.Kettle) s.World.SetTile(TileLayer.Object, x, y, Tiles.Kettle, (byte)look);
    }

    void Comments(HermitState st, string words)
    {
        double dx = st.Self.X - s.Player.Body.X, dy = st.Self.Y - s.Player.Body.Y;
        if (Asleep || dx * dx + dy * dy > Watches * Watches) return;
        st.Tells = Math.Max(st.Tells, 1.8);
        st.Self.Turn(-dx, -dy);
        Say(words);
    }
}
