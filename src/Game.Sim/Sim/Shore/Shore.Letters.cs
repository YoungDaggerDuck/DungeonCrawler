// The letters that come in bottles, the crosses they tell of, and what the captain's compass points to (Shore.cs is the hub; decision 0168). A letter tells of the nearest cross nobody has dug at and no letter has told of yet, wherever on the island it lies; it goes with the map, which shows that cross from then on. The compass knows every find that is worth
// a walk, but only what lies within a screen or a few.

using Engine;
using Game.Content;
using Game.Gen;

namespace Game.Sim;

public sealed partial class Shore
{
    /// <summary>How many squares of the shore each way a letter looks for a cross in, and how many a compass knows of.</summary>
    const int LetterSquares = 90, CompassSquares = 7;

    readonly List<(int X, int Y)> crosses = [];

    /// <summary>The crosses the player has been told of and has not dug at, in tiles, the first told first: what their map shows.</summary>
    public IReadOnlyList<(int X, int Y)> Crosses => crosses;

    static readonly string[] winds = ["east", "south-east", "south", "south-west", "west", "north-west", "north", "north-east"];

    void ReadsLetter(double fx, double fy)
    {
        s.Sounds.At(Cues.LetterTaken, fx, fy);
        Told?.Invoke(ShoreMoment.LetterTaken, fx, fy, Tiles.LetterBottle);
        int x = Num.FloorToInt(fx / TS), y = Num.FloorToInt(fy / TS);
        if (s.Generation.Plan?.Washed?.Nearest(x, y, LetterSquares, static k => k.Name == "cross", f => Lies(f) && !crosses.Contains((f.X, f.Y))) is not { } cross)
        {
            // Every cross there is has been told of: what is in the bottle then is a chart.
            Gives(Items.SeaChart, fx, fy - 6);
            return;
        }
        crosses.Add((cross.X, cross.Y));
        s.Giving.Give(Items.SeaLetter, fx, fy - 6);
        double dx = cross.X - x, dy = cross.Y - y;
        int far = (int)Math.Round(Math.Sqrt(dx * dx + dy * dy) / 10) * 10, way = ((int)Math.Round(StableMath.Atan2(dy, dx) / (Math.PI / 4)) % 8 + 8) % 8;
        s.Note(new Note(NoteKind.Told, $"The cross lies {Math.Max(10, far)} steps {winds[way]} of here"));
    }

    // Whether a find still lies where generation, or the sea since, has put it.
    bool Lies(Find f) => !taken.TryGetValue((Num.FloorDiv(f.X, Washed.Across), Num.FloorDiv(f.Y, Washed.Across), f.Kind.Lies), out ShoreTaken? t) || (t.Back && s.Generation.Plan!.Washed!.Again(t.X, t.Y, t.Times) == f);

    /// <summary>The nearest thing on the shore that is worth looking for and that nobody has found (FindKind.Sought), from a tile, as far as a compass knows of any: where it is, in tiles. It decides nothing.</summary>
    public (int X, int Y)? Seek(int x, int y)
    {
        (int X, int Y)? best = s.Generation.Plan?.Washed?.Nearest(x, y, CompassSquares, static k => k.Sought, Lies) is { } f ? (f.X, f.Y) : null;
        if (s.Generation.Plan?.Grottos?.Nearest(x, y, CompassSquares * Washed.Across / Grottos.Across + 1, Unopened) is not { } grotto) return best;
        return best is not { } b || Far(grotto.Chest) < Far(b) ? grotto.Chest : best;

        long Far((int X, int Y) at) => (long)(at.X - x) * (at.X - x) + (long)(at.Y - y) * (at.Y - y);
    }

    bool Unopened(Grotto grotto)
    {
        (int gx, int gy) = Grottos.SquareOf(grotto.Chest.X, grotto.Chest.Y);
        return !taken.ContainsKey((gx, gy, FindLies.Grotto));
    }
}
