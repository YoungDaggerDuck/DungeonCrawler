// What draws somebody to each kind of place in Amberhollow, and for how long (decision 0141): the table. A kind that is nobody's to choose (a tap, a bed, a stall) has none; who goes there is told by their work.

using static Game.Content.TavernSpotKind;

namespace Game.Content;

public static class Pastimes
{
    static readonly TavernPastime[] by = Ordered(
        (Bar, new(55, 150, 0.6, 0.6, 3.0, 1.8)), (Bench, new(60, 160, 1.2, 0.6, 1.5, 0.6)), (Table, new(60, 170, 1.3, 0.6, 1.6, 0.7)), (Dice, new(80, 200, 0.2, 0.6, 1.4, 0.4)), (Cards, new(70, 180, 0, 0.6, 1.5, 0.9)),
        (Board, new(70, 170, 0.3, 0.9, 0.9, 0.2)), (Arm, new(35, 70, 0, 0.4, 1.1, 0.4)), (Seat, new(25, 70, 0.3, 0.5, 0.6, 0.2)), (Rest, new(40, 100, 0.3, 0.6, 0.2, 0)), (Write, new(50, 120, 0.5, 0.8, 0.2, 0)), (Desk, new(60, 150, 0.6, 1, 0.5, 0.1)), (Reading, new(60, 150, 0.7, 1.1, 0.6, 0.2)),
        (Listen, new(30, 90, 0, 0, 1.7, 1.2)), (Dance, new(35, 80, 0, 0, 3.4, 2.0)), (Hearth, new(18, 45, 0.6, 0.4, 1.9, 0.8)), (Mole, new(9, 16, 0.4, 0.5, 0.7, 0.1)), (Notices, new(8, 18, 0.7, 0.6, 0.5, 0)), (Slate, new(6, 12, 0.8, 0.5, 0.7, 0)), (Shelf, new(9, 18, 0.3, 0.6, 0.4, 0.1)),
        (Cue, new(40, 100, 0, 0.6, 1.1, 0.5)), (Darts, new(30, 80, 0, 0.6, 1.1, 0.4)), (Wash, new(8, 14, 1.6, 0.1, 0, 0)), (Tub, new(60, 150, 0.3, 0.8, 0.8, 0.2)), (Piano, new(30, 80, 0, 0.3, 0, 0)),
        (TreeBench, new(35, 100, 0.8, 1.3, 0.6, 0)), (DoorBench, new(30, 80, 0.8, 1.1, 0.6, 0)), (Rocker, new(35, 90, 0.7, 1.0, 0.6, 0)), (Fire, new(60, 150, 0.1, 0.4, 1.7, 0.8)), (Barrel, new(35, 100, 0.1, 0.6, 1.2, 0.5)),
        (Browse, new(14, 34, 0.6, 1.6, 0, 0)), (Well, new(7, 14, 0.9, 0.6, 0.1, 0)), (Donkey, new(12, 28, 0.6, 0.9, 0.3, 0)), (Pumpkins, new(9, 20, 0.3, 0.7, 0.1, 0)), (Archery, new(30, 70, 0.7, 1.0, 0.2, 0)), (Dummy, new(25, 60, 0.7, 1.0, 0.2, 0)), (Easel, new(80, 180, 0.5, 1.1, 0.1, 0)));

    static TavernPastime[] Ordered(params (TavernSpotKind Kind, TavernPastime What)[] lines)
    {
        var out_ = new TavernPastime[Enum.GetValues<TavernSpotKind>().Length];
        foreach ((TavernSpotKind kind, TavernPastime what) in lines) out_[(int)kind] = what;
        return out_;
    }

    public static ref readonly TavernPastime Of(TavernSpotKind kind) => ref by[(int)kind];

    /// <summary>True for one that is only for two together: nobody arm-wrestles alone.</summary>
    public static bool ForTwo(TavernSpotKind kind) => kind is Arm or Dance;

    /// <summary>True for one that only music calls to.</summary>
    public static bool ForMusic(TavernSpotKind kind) => kind is Listen or Dance;

    /// <summary>True for one under the open sky.</summary>
    public static bool Outside(TavernSpotKind kind) => kind >= TreeBench;
}
