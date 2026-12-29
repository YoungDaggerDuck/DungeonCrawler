// What a line has on it, and what has been caught so far (Angling.cs is the hub). Mostly a fish of the water it lies in, that bites at this hour; now and then something that somebody has lost; and whatever an errand has the player fish for (Errands.Hangs), before anything else. The first of a kind is held up; the rest
// go into the bag with a word of how long they were.

using Game.Content;

namespace Game.Sim;

public sealed partial class Angling
{
    /// <summary>One time in so many it is no fish.</summary>
    public const int LostOneIn = 11;

    // How many of each kind have been caught, and the longest of it in centimetres: by the order of Fishes, and Grandfather last.
    readonly (int Count, int Best)[] log = new (int, int)[Fishes.All.Length + 1];

    /// <summary>What has been caught of a kind so far, and the longest of it.</summary>
    public (int Count, int Best) Caught(FishKind kind) => log[Place(kind)];

    /// <summary>How many kinds have been caught.</summary>
    public int Kinds
    {
        get
        {
            int many = 0;
            foreach ((int count, _) in log) many += count > 0 ? 1 : 0;
            return many;
        }
    }

    static int Place(FishKind kind) => kind == Fishes.Grandfather ? Fishes.All.Length : Fishes.IndexOf(kind.Name);

    /// <summary>Raised as a fish is out of the water and in the hand: which, how long it is, and whether it is the first of its kind, or the longest so far.</summary>
    public event Action<FishKind, int, bool, bool>? Landed;

    /// <summary>Puts back what a save says has been caught.</summary>
    public void Resume(FishKind kind, int count, int best) => log[Place(kind)] = (Math.Max(0, count), Math.Max(0, best));

    void Chooses(AnglingState st)
    {
        (st.Fish, st.Thing, st.Count, st.Long) = (null, Items.None, 0, 0);
        if (s.Errands.Hangs(st) is { } special)
        {
            (st.Fish, st.Thing, st.Count) = (special.Fish, special.Thing, 1);
            if (st.Fish is { } great) st.Long = great.Most;
            return;
        }
        if (st.Water != FishWater.Star && s.Random.Below(LostOneIn) == 0)
        {
            (st.Thing, st.Count) = s.Random.Below(5) switch { 0 => (Items.OldBoot, 1), 1 => (Items.Wood, s.Random.Between(1, 3)), 2 => (Items.Moss, s.Random.Between(1, 3)), _ => (Items.Coin, s.Random.Between(2, 7)) };
            return;
        }
        ItemKind rod = Items.Of(st.Rod);
        double hour = s.Tavern.Hour, luck = Luck(rod, Bubbles(st.X, st.Y)), all = 0;
        (bool deep, bool lit) = (FarOut(st.ToX, st.ToY, DeepWater), Lit(st.ToX, st.ToY));
        foreach (FishKind kind in Fishes.All) all += Often(kind, st, hour, luck, deep, lit);
        if (all <= 0) return;
        double at = s.Random.Next() * all;
        FishKind? chosen = null;
        foreach (FishKind kind in Fishes.All)
        {
            double often = Often(kind, st, hour, luck, deep, lit);
            if (often <= 0) continue;
            chosen = kind;
            if ((at -= often) < 0) break;
        }
        st.Fish = chosen;
        // Most are of a middling length; a long one is rare.
        double much = (s.Random.Next() + s.Random.Next() + s.Random.Next()) / 3;
        st.Long = Math.Round(chosen!.Least + (chosen.Most - chosen.Least) * much);
    }

    /// <summary>How many tiles of water there are round a float every way where it is deep; and within how many tiles of it no flame may burn for those that mind.</summary>
    public const int DeepWater = 4, Darkness = 6;

    /// <summary>How many times as often a fish bites that somebody has asked for.</summary>
    public const double Asked = 3;

    // How often a kind bites where the line lies now, beside the others.
    double Often(FishKind kind, AnglingState st, double hour, double luck, bool deep, bool lit) => Often(kind, st.Water, hour, luck, deep, lit) * (s.Errands.Wants(kind) ? Asked : 1);

    /// <summary>How often a kind bites in a water at an hour, beside the others there: not at all where or when it does not live; what is rare oftener for whoever is lucky, the rarer the more.</summary>
    public static double Often(FishKind kind, FishWater water, double hour, double luck, bool deep, bool lit)
    {
        if ((kind.Waters & water) == 0 || !kind.BitesAt(hour) || kind.Deep > 0 && !deep || kind.Unlit && lit) return 0;
        double often = kind.Often;
        for (int k = (int)FishGrade.Uncommon; k < (int)kind.Grade; k++) often *= luck;
        return often;
    }

    /// <summary>How much oftener than at first something rare bites, 1 and more: by a silver hook, a rod and what is worn that has it in it, a good meal, bubbles, and a practised hand.</summary>
    public double Luck(ItemKind rod, bool bubbles) =>
        1 + (Has(Tackle.SilverHook) ? 0.25 : 0) + rod.FishLuck + s.Player.Bag.FishLuck + (s.Player.Ate(MealKind.Luck) ? Meals.Luck : 0) + (bubbles ? 0.1 : 0) + 0.25 * (s.Player.Times(Skill.Fishing) - 1);

    /// <summary>What has been tied on to the player's line for good.</summary>
    public Tackle Tackle { get; private set; }
    public bool Has(Tackle what) => (Tackle & what) != 0;
    public void Gain(Tackle what) => Tackle |= what;

    // Whether something burns near a place.
    bool Lit(double x, double y)
    {
        int tx = Engine.Num.FloorToInt(x / TS), ty = Engine.Num.FloorToInt(y / TS);
        for (int j = -Darkness; j <= Darkness; j++)
            for (int i = -Darkness; i <= Darkness; i++)
                if (i * i + j * j <= Darkness * Darkness && Tiles.IsFire[s.World.GetTile(TileLayer.Object, tx + i, ty + j)]) return true;
        return false;
    }

    // It is in the hand.
    void Take(AnglingState st)
    {
        // A whole chest: it stands on the shore then.
        if (st.Thing == Items.Sunken)
        {
            s.Sites.HaulsUp(st.ToX, st.ToY, st.BankX, st.BankY);
            s.Player.Train(Skill.Fishing, Skills.FishExperience * 4);
            return;
        }
        Player player = s.Player;
        if (st.Fish is { } fish)
        {
            ref (int Count, int Best) had = ref log[Place(fish)];
            int long_ = (int)st.Long;
            bool first = had.Count == 0, best = long_ > had.Best;
            had = (had.Count + 1, Math.Max(had.Best, long_));
            // The rarer it is, the more is learnt of it.
            player.Train(Skill.Fishing, Skills.FishExperience * (1 + (int)fish.Grade));
            Landed?.Invoke(fish, long_, first, best && !first);
            s.Errands.Caught(fish, long_);
            if (fish == Fishes.Grandfather)
            {
                s.Errands.Met();
                return;
            }
            // The one that got away is let go again (Errands.Waits.cs).
            if (s.Errands.Again(st))
            {
                s.Errands.MetAgain();
                return;
            }
            ItemKind item = Items.Named(fish.Name)!;
            // The first of a kind is held up; and one that is very rare every time.
            if (fish.Grade >= FishGrade.VeryRare) s.Sounds.At(Cues.RareCaught, player.Body.X, player.Body.Y);
            if (first || fish.Grade >= FishGrade.VeryRare) s.Giving.Give(item.Id, player.Body.X, player.Body.Y - 16);
            else
            {
                if (player.Bag.Add(item.Id, 1) > 0) s.Drops.Spawn(item.Id, 1, player.Body.X, player.Body.Y);
                Note($"{fish.Title}, {long_} cm{(best ? ": your longest" : "")}");
                s.Sounds.At(Cues.Pickup, player.Body.X, player.Body.Y);
            }
            return;
        }
        if (st.Thing == Items.None || s.Herbal.Fished(st.Thing)) return;
        ItemKind thing = Items.Of(st.Thing);
        if (thing.Stack == 1) s.Giving.Give(st.Thing, player.Body.X, player.Body.Y - 16);
        else
        {
            int over = player.Bag.Add(st.Thing, st.Count);
            if (over > 0) s.Drops.Spawn(st.Thing, over, player.Body.X, player.Body.Y);
            s.Note(new Note(NoteKind.Took, Item: st.Thing, Count: st.Count));
            s.Sounds.At(Cues.Pickup, player.Body.X, player.Body.Y);
        }
    }
}
