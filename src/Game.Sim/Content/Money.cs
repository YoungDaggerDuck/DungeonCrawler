// What coins are worth (decision 0250; the owner, 31 December 2026: "have different types of coins for value"). Every amount in the tables, a price, a reward, a stake, is told in copper coins, the least there is; ten of them are a silver one, and ten of those a gold one. An amount is always paid out, and shown, in as few coins as make it.

namespace Game.Content;

public static class Money
{
    /// <summary>How many coppers a silver coin is worth, and a gold one.</summary>
    public const int Silver = 10, Gold = 100;

    /// <summary>The kinds of coin, the dearest first: the order of their slots beside the bag.</summary>
    public static readonly ushort[] Coins = [Items.GoldCoin, Items.SilverCoin, Items.Coin];

    /// <summary>What one of an item is worth, in coppers; 0 for what is no coin.</summary>
    public static int Of(ushort item) => item == Items.Coin ? 1 : item == Items.SilverCoin ? Silver : item == Items.GoldCoin ? Gold : 0;

    /// <summary>True for a coin.</summary>
    public static bool Is(ushort item) => Of(item) > 0;

    /// <summary>An amount in as few coins as make it: how many of gold, of silver and of copper.</summary>
    public static (int Gold, int Silver, int Copper) Parts(int amount) => (Math.Max(0, amount) / Gold, Math.Max(0, amount) % Gold / Silver, Math.Max(0, amount) % Silver);

    /// <summary>The same as stacks, the dearest first, of those there are any of.</summary>
    public static IEnumerable<(ushort Item, int Count)> Coined(int amount)
    {
        (int gold, int silver, int copper) = Parts(amount);
        if (gold > 0) yield return (Items.GoldCoin, gold);
        if (silver > 0) yield return (Items.SilverCoin, silver);
        if (copper > 0) yield return (Items.Coin, copper);
    }

    /// <summary>The same in words: "2 gold 4 silver", "5 copper"; "nothing" for none.</summary>
    public static string Says(int amount)
    {
        (int gold, int silver, int copper) = Parts(amount);
        return string.Join(' ', ((int Many, string Of)[])[(gold, "gold"), (silver, "silver"), (copper, "copper")] is var all && amount > 0 ? all.Where(static p => p.Many > 0).Select(static p => $"{p.Many} {p.Of}") : ["nothing"]);
    }
}
