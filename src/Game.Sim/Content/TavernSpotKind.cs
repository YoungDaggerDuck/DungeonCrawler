// What a place in Amberhollow is for (milestone 21, decision 0140): where somebody can sit, stand, work or sleep. AmberhollowPlan.Spots lists them, written from the mock-up (tools/mockups/tavern.py, spots); Sim/Tavern says who goes
// to which, when and what for. The numbers are never saved: a spot is saved by its place in the list.

namespace Game.Content;

public enum TavernSpotKind
{
    // In the house: to sit and eat, drink, play.
    Bar, Bench, Table, Dice, Cards, Board, Arm, Seat, Home, Rest, Write, Desk, Reading,

    // The table in the dark end of the hall: his place at it, and the chair before it that nobody takes.
    Alone, Dare,

    // To stand and do something, or look on.
    Listen, Dance, Hearth, Mole, Notices, Slate, Shelf, Cue, Darts, Wash,

    // Work.
    Tap, Fetch, Cook, Stove, Oven, Dresser, Pantry, Carve, Kettle, Vat, Casks, Malt, Boiler,

    // Music, sleep, a bath.
    Piano, Bard, Bed, Tub,

    // Out of doors: to sit.
    TreeBench, DoorBench, Rocker, Fire,

    // To stand.
    Barrel, Stall, Browse, Well, Donkey, Trough, Grain, Straw, Pumpkins, Archery, Dummy, Easel, Rake, Chop, Garden, Lamp,

    /// <summary>Where one comes in and goes out: the foot of the road.</summary>
    Road,
}
