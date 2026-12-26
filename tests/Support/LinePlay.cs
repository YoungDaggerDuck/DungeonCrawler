// A line of errands played at the tavern as it is talked over (decision 0156), for the tests that go through one from its first errand to its last: whoever has something to ask is gone to, tells it, is told yes, and lends what they lend; and once it is done out in the world whoever takes it is gone to, says their thanks, and
// everything they promised is really given.

using Engine.Testing;
using Game.Content;
using Game.Sim;
using Tests.Game;

namespace Tests;

public sealed class LinePlay
{
    public Hands Hands { get; }
    public ErrandState Line { get; }

    /// <summary>Every item that has been given so far, by its name.</summary>
    public HashSet<string> Given { get; } = [];

    readonly TavernState st;

    public LinePlay(string line, int seed = 1)
    {
        (Hands, st) = TavernYouTests.Evening(new Hands(NewGame.Start(seed)), 11.2, 0);
        Hands.Session.Spawning.Quiet = true;
        Line = Hands.Session.Errands[line];
    }

    /// <summary>One goes to whoever asks, hears what they have to say, and says yes.</summary>
    public void Asked()
    {
        Hands h = Hands;
        Tavern tavern = h.Session.Tavern;
        Errand now = Line.Now!;
        Folk who = Line.Line.Who;
        Check.That(now.Gives.Length + now.Coins > 0, $"There is something for {now.Name}.");
        Back(11.2);
        Check.Equal(ErrandMark.Asks, h.Session.Errands.MarkOf(who), $"{who} has {now.Name} to ask.");
        ErrandTests.TalkTo(h, who);
        ErrandTests.Say(h, TavernAnswer.Errand);
        while (tavern.Choices[0].Answer == TavernAnswer.On) ErrandTests.Say(h, TavernAnswer.On);
        Check.That(tavern.Offered == now, $"{now.Name}: it is said what is given for it.");
        ErrandTests.Say(h, TavernAnswer.Yes);
        Check.That(Line.Taken, $"{now.Name} is under way.");
        ErrandTests.Say(h, TavernAnswer.Bye);
        Check.That(h.Until(() => st.You.Gives.Count == 0 && h.Session.Giving.Now == null, 20), $"{now.Name}: what is lent is handed over.");
        foreach ((string item, int count) in now.Lends)
            Check.That(Items.Named(item)!.Booked || Carried(Items.Named(item)!.Id) >= count, $"{now.Name}: {item} is lent.");
    }

    /// <summary>It is done; one goes to whoever takes it, and has all that was promised.</summary>
    public void Told()
    {
        Hands h = Hands;
        GameSession s = h.Session;
        Errand now = Line.Now!;
        Check.That(s.Errands.Ready(Line), $"{now.Name} is done.");
        Folk taker = Line.Taker;
        Back(11.2);
        h.Until(() => st.You.Gives.Count == 0 && s.Giving.Now == null, 20);
        int coins = h.Player.Bag.CountInSlots(Items.Coin);
        int[] before = [.. now.Gives.Select(g => Carried(Items.Named(g.Item)!.Id))];
        Check.Equal(ErrandMark.Takes, s.Errands.MarkOf(taker), $"{now.Name}: {taker} waits to hear of it.");
        ErrandTests.TalkTo(h, taker);
        ErrandTests.Say(h, TavernAnswer.Hand);
        while (s.Tavern.Choices[0].Answer == TavernAnswer.On) ErrandTests.Say(h, TavernAnswer.On);
        ErrandTests.Say(h, TavernAnswer.Bye);
        Check.That(h.Until(() => st.You.Gives.Count == 0 && s.Giving.Now == null, 60), $"{now.Name}: all of it is given.");
        Check.Equal(coins + now.Coins, h.Player.Bag.CountInSlots(Items.Coin), $"{now.Name}: and the coins.");
        for (int k = 0; k < now.Gives.Length; k++)
        {
            ItemKind item = Items.Named(now.Gives[k].Item)!;
            Check.That(item.Tackle != Tackle.None ? s.Angling.Has(item.Tackle) : Carried(item.Id) >= before[k] + now.Gives[k].Count, $"{now.Name}: {now.Gives[k].Count} {item.Name} are had.");
            Given.Add(item.Name);
        }
        if (now.TakesBack) Check.That(now.Lends.All(l => Carried(Items.Named(l.Item)!.Id) == 0), $"{now.Name}: what was lent is taken back.");
        // (Room for what comes next: a bag is not what this is about.)
        foreach ((string item, _) in now.Gives) h.Player.Bag.TakeOut(Items.Named(item)!.Id, 99, h.Player.Slot);
    }

    /// <summary>At the tavern again, at an hour of the next day it comes; everybody has been about it for a while.</summary>
    public void Back(double hour)
    {
        GameSession s = Hands.Session;
        double x = (st.X + 26.5) * World_, y = (st.Y + 17.5) * World_;
        if (Math.Abs(Hands.Player.Body.X - x) + Math.Abs(Hands.Player.Body.Y - y) > 60 * World_)
        {
            s.Generation.EnsureAround(x, y);
            Hands.Player.StandAt(x, y);
        }
        TavernViewTests.Turn(s, hour);
        Hands.For(0.5);
    }

    const int World_ = global::Game.Worlds.World.TS;

    // In the slots or worn: what can be worn is put on as it is given, if there is room for it.
    int Carried(ushort item)
    {
        Bag bag = Hands.Player.Bag;
        int many = bag.CountOf(item);
        for (int g = 0; g < Bag.GearSlots; g++) many += !bag[Bag.FirstGear + g].IsEmpty && bag[Bag.FirstGear + g].Item == item ? 1 : 0;
        return many;
    }
}
