// What has slots of its own beside the bag (decision 0250; Items.cs is the hub): coins of three kinds (Money.cs), and what is shot out of something, by its sort (ItemKind.LoadFor): arrows, for any bow, and bullets.
//
// The owner, 31 December 2026: "regular bow shoots way too fast. And it should use arrows - this also allows for different types later - fire arrows, skeleton arrows, ice arrows, etc." So what flies is the arrow's own (ItemKind.Flies), and the bow says how hard and how fast (Pulls, PullsFaster): another
// kind of arrow is a line here, one in the table of shots, and a picture.

namespace Game.Content;

public static partial class Items
{
    /// <summary>The first of them.</summary>
    public static ushort FirstSmall => (ushort)(FirstShooter + ShooterKinds);

    /// <summary>A silver coin, and a gold one. (A copper one is Coin.)</summary>
    public static ushort SilverCoin => FirstSmall;
    public static ushort GoldCoin => (ushort)(FirstSmall + 1);

    /// <summary>An arrow of wood with a head of stone.</summary>
    public static ushort Arrow => (ushort)(FirstSmall + 2);

    /// <summary>The sorts of what is shot out of something.</summary>
    public const string Arrows = "arrows", Shot = "bullets";

    /// <summary>What goes into a thing that shoots (ItemKind.Loads), one kind of it: that item, or the plainest of that sort; none for what needs none.</summary>
    public static ushort LoadOf(string loads) => loads.Length == 0 ? None : Named(loads)?.Id ?? All.FirstOrDefault(i => i.LoadFor == loads)?.Id ?? None;

    static ItemKind[] Small() =>
    [
        new() { Id = SilverCoin, Name = "silver-coin", Title = "Silver coin", Stack = 100, Says = "Ten copper" },
        new() { Id = GoldCoin, Name = "gold-coin", Title = "Gold coin", Stack = 999, Says = "Ten silver" },
        new() { Id = Arrow, Name = "arrow", Title = "Arrow", Stack = 99, LoadFor = Arrows, Flies = "arrow", Says = "For any bow. One that misses may be found again" },
    ];
}
