// The table of the green book's flowers, in the order of its pages (FlowerKind.cs; decision 0158). What each does out in the world is Herbal's (Sim/Herbal), and where it grows is said by the errand that asks for it (ErrandLines.Agnete.cs).

namespace Game.Content;

public static class Flowers
{
    static readonly FlowerKind[] all =
    [
        new(Flower.Shybell, "shybell", "Shybell", "It shuts when anybody walks. So do not walk", "It rang, once, very softly"),
        new(Flower.Nightlamp, "nightlamp", "Nightlamp", "It opens where no flame is", "It has a lamp of its own and wants no other"),
        new(Flower.Emberwort, "emberwort", "Emberwort", "A coal with a root. Hold fire to it", "Still warm. It has singed page four"),
        new(Flower.Skypad, "skypad", "Skypad", "Out on the water. No hand will reach it", "It smells of noon"),
        new(Flower.QueensPetal, "queens-petal", "Queen's petal", "She wears it, and will not give it to you", "Older than the tavern, and she wants it back"),
        new(Flower.CrabThrift, "crab-thrift", "Crab-thrift", "It runs to the left and to the right", "The crab has planted a new one by now"),
        new(Flower.EchoLily, "echo-lily", "Echo lily", "It sings. Sing it back", "Shut the book gently, or it hums"),
        new(Flower.Rockheart, "rockheart", "Rockheart", "One hears it before one sees it", "It still beats, if one puts an ear to the page"),
    ];

    public static ReadOnlySpan<FlowerKind> All => all;

    /// <summary>A flower's line of the table.</summary>
    public static FlowerKind Of(Flower flower) => all[(int)flower - 1];

    /// <summary>Each as it is held up when it is found, the first with this id: what goes into the book, and never into a bag.</summary>
    internal static IEnumerable<ItemKind> Pressed(ushort first) => all.Select((kind, k) => new ItemKind { Id = (ushort)(first + k), Name = kind.Name, Title = kind.Title, Stack = 1, Booked = true, Says = kind.Says });

    /// <summary>One by its name; nothing if there is none of it.</summary>
    public static FlowerKind? Named(string name)
    {
        foreach (FlowerKind kind in all)
            if (kind.Name == name) return kind;
        return null;
    }
}
