// What somebody says, in a bubble over their head (decision 0143): letters of the game's own font on a pale ground, in as many lines as it takes, and a tail that points to who says it. A bubble is painted when its words are first said, and kept for a while.

using Engine.Graphics;
using Engine.Text;

namespace Game.Art;

public sealed class BubbleArt
{
    /// <summary>The widest a line may be, how high one is, and how many bubbles are kept before all are forgotten.</summary>
    const int Widest = 108, Line = 9, Kept = 96;

    static readonly Rgba ground = Rgba.Hex("#f6eedc"), lower = Rgba.Hex("#dccdb2"), edge = Rgba.Hex("#b79c80"), ink = Rgba.Hex("#54362f"), loud = Rgba.Hex("#b23a32");

    readonly Dictionary<(string, int), Picture> kept = [];

    // Over the head of somebody who has something to ask, and of one who waits for what the player has done (decision 0156): of the same paper as what they say.
    static readonly string[] asks = [".ggggggggg.", "gggggggggge", "gggggRoggge", "ggggRRoogge", "ggggRRoogge", "ggggRRoogge", "gggggRoggge", "ggggggggg.e", "gggggRoggge", "gggggRoggge", "gllllllllle", ".eelggggee.", "...egggge..", "....egge...", ".....ee...."],
        takes = [".ggggggggg.", "gggggggggge", "ggggggggGte", "gggggggGGte", "ggggggGGtge", "gGtgggGGtge", "gGGtgGGtgge", "ggGGGGtggge", "gggGGtgggge", "ggggtggggge", "gllllllllle", ".eelggggee.", "...egggge..", "....egge...", ".....ee...."];
    static readonly IReadOnlyDictionary<char, Rgba> paper = new Pal { { 'g', ground }, { 'l', lower }, { 'e', edge }, { 'R', "#e8622a" }, { 'o', "#b23a22" }, { 'G', "#62a43c" }, { 't', "#3c7434" }, { '.', Rgba.Clear } };
    Picture? asking, taking;

    /// <summary>The sign over somebody with an errand: that they have something to ask, or that they are waiting for what is done. Its place is the tip of its tail.</summary>
    public Picture Sign(bool done) => done ? taking ??= new Picture(Sprites.Sprite(takes, paper), 5, takes.Length - 1) : asking ??= new Picture(Sprites.Sprite(asks, paper), 5, asks.Length - 1);

    /// <summary>The bubble of some words; its place is the tip of its tail. leans: which side of whoever says it most of it is on, -1 to the left and 1 to the right.</summary>
    public Picture Of(Font letters, string words, bool isLoud = false, int leans = 0)
    {
        if (kept.TryGetValue((words, leans), out Picture? known)) return known;
        if (kept.Count >= Kept) kept.Clear();
        return kept[(words, leans)] = Painted(letters, words, isLoud, leans);
    }

    static Picture Painted(Font letters, string words, bool isLoud, int leans)
    {
        // As even as they can be: the fewest lines first, then as narrow as those lines allow.
        List<string> lines = Broken(letters, words, Widest);
        for (int w = Widest - 4; w > 24; w -= 4)
        {
            List<string> narrower = Broken(letters, words, w);
            if (narrower.Count > lines.Count) break;
            lines = narrower;
        }
        int wide = 0;
        foreach (string line in lines) wide = Math.Max(wide, (int)Math.Ceiling(letters.Measure(line, 8)));
        int width = wide + 9, body = lines.Count * Line + 5, height = body + 4, tail = leans == 0 ? width / 2 : Math.Clamp(leans < 0 ? width * 4 / 5 : width / 5, 7, width - 7);
        var picture = new PixelCanvas(width, height);
        for (int y = 0; y < body; y++)
            for (int x = 0; x < width; x++)
            {
                bool rim = x == 0 || y == 0 || x == width - 1 || y == body - 1, corner = (x is 0 or 1 || x >= width - 2) && (y is 0 or 1 || y >= body - 2) && (x == 0 || x == width - 1 || y == 0 || y == body - 1) && !(x is 1 && y is 1);
                if (corner && (x == 0 || x == width - 1) && (y == 0 || y == body - 1)) continue;
                picture.SetPixel(x, y, rim ? y == 0 || x == 0 ? ground : edge : y == body - 2 ? lower : ground);
            }
        for (int k = 0; k < 4; k++)
            for (int x = tail - 3 + k; x <= tail + 2 - k; x++) picture.SetPixel(x, body - 1 + k, k == 0 ? lower : x == tail + 2 - k ? edge : ground);
        for (int k = 0; k < lines.Count; k++) letters.Paint(picture, lines[k], 5, 2 + 7 + k * Line, 8, isLoud ? loud : ink);
        return new Picture(picture, tail, height - 1);
    }

    static List<string> Broken(Font letters, string words, double widest)
    {
        var lines = new List<string>();
        string line = "";
        foreach (string word in words.Split(' '))
        {
            string longer = line.Length == 0 ? word : line + " " + word;
            if (line.Length > 0 && letters.Measure(longer, 8) > widest)
            {
                lines.Add(line);
                line = word;
            }
            else line = longer;
        }
        lines.Add(line);
        return lines;
    }
}
