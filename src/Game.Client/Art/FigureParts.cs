// The player's parts, unpacked, and the player laid together from them (decision 0144). Legs, body, head and what hangs over the back are pictures of their own in everything there is to wear, from four sides in everything they do; each pixel is told with how near us it lies, and of
// two in one place the nearer is seen. So an arm goes up behind the hair and comes down before the coat, whatever is worn, and what lies behind another part right beside it is a tone darker, as it is within a part. tools/mockups/export_figure.py writes them
// from the sculpture (FigureDrawings.g.cs).

using System.Buffers.Text;
using System.IO.Compression;
using Engine.Graphics;
using Game.Sim;

namespace Game.Art;

public sealed class FigureParts
{
    // What a figure is laid together on, and where its feet are there. The parts' own numbers are from the feet.
    const int Wide = 56, High = 60, FeetX = 28, FeetY = 50;

    // What there is of each part, of poses and of sides, as the script writes them.
    const int Legs = 4, Bodies = 4, Heads = 8, Backs = 1, Under = Legs + Bodies + Heads + Backs, Kinds = Under + Bodies, Ways = 4, Tones = 7, None = 0xFFFF;

    readonly record struct Piece(int Left, int Top, int Wide, int High, int At);

    readonly byte[] raw;
    readonly Rgba[] tones;
    readonly bool[] ofHand, bare;
    readonly int stuffs, poses;
    readonly Piece[] pieces;
    readonly ushort[] which;
    readonly (int X, int Y, bool Beyond)[] hands;

    public FigureParts()
    {
        raw = Unpacked(FigureDrawings.Packed);
        int at = 0;
        // Its colours: seven tones of each stuff from its shade to its light, then those that are alone (eyes, a blossom).
        stuffs = raw[at++];
        var all = new List<Rgba> { Rgba.Clear };
        void Colours(int count) { for (int k = 0; k < count; k++, at += 3) all.Add(new Rgba(raw[at], raw[at + 1], raw[at + 2])); }
        Colours(stuffs * Tones);
        Colours(raw[at++]);
        tones = [.. all];
        ofHand = new bool[stuffs];
        for (int left = raw[at++]; left > 0; left--) ofHand[raw[at++]] = true;
        bare = new bool[stuffs];
        for (int left = raw[at++]; left > 0; left--) bare[raw[at++]] = true;
        pieces = new Piece[Two()];
        int from = 0;
        for (int k = 0; k < pieces.Length; k++, at += 4)
        {
            pieces[k] = new Piece((sbyte)raw[at], (sbyte)raw[at + 1], raw[at + 2], raw[at + 3], from);
            from += 3 * pieces[k].Wide * pieces[k].High;
        }
        poses = raw[at++];
        which = new ushort[Ways * poses * Kinds];
        hands = new (int, int, bool)[Ways * poses];
        for (int k = 0; k < hands.Length; k++)
        {
            for (int n = 0; n < Kinds; n++) which[k * Kinds + n] = (ushort)Two();
            hands[k] = ((sbyte)raw[at], (sbyte)raw[at + 1], raw[at + 2] != 0);
            at += 3;
        }
        for (int k = 0; k < pieces.Length; k++) pieces[k] = pieces[k] with { At = pieces[k].At + at };

        int Two() { at += 2; return raw[at - 2] | raw[at - 1] << 8; }
    }

    /// <summary>Where the hand is that uses something, from the feet, and whether it is beyond the figure.</summary>
    public (int X, int Y, bool Beyond) Hand(Heading heading, FigurePose pose) => hands[At(heading, pose)];

    /// <summary>The player in what they wear, doing one thing with body and head and another with their legs, the upper part so many pixels higher (as a step lifts it).</summary>
    public Picture Whole(FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up = 0)
    {
        Span<ushort> seen = stackalloc ushort[Wide * High];
        Lay(seen, look, heading, pose, legs, up);
        return Cut(seen);
    }

    /// <summary>Their head alone, and how low its chin is: whoever lies in a bed.</summary>
    public Picture Head(FigureLook look, Heading heading, FigurePose pose)
    {
        Span<ushort> seen = stackalloc ushort[Wide * High];
        Span<byte> near = stackalloc byte[Wide * High], part = stackalloc byte[Wide * High];
        Put(seen, near, part, which[At(heading, pose) * Kinds + Legs + Bodies + look.Head], 1, 0);
        return Cut(seen);
    }

    /// <summary>The hand that uses something, alone: it is laid once more over what it holds, so that it is closed round it. Null if nothing is seen of it.</summary>
    public Picture? Fist(FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up = 0)
    {
        Span<ushort> seen = stackalloc ushort[Wide * High];
        Lay(seen, look, heading, pose, legs, up);
        (int handX, int handY, _) = Hand(heading, pose);
        bool any = false;
        for (int i = 0; i < seen.Length; i++)
        {
            double dx = i % Wide - FeetX - handX, dy = i / Wide - FeetY - handY + up;
            bool own = seen[i] != 0 && seen[i] <= stuffs * Tones && ofHand[(seen[i] - 1) / Tones] && dx * dx + dy * dy <= 8.5;
            if (own) any = true;
            else seen[i] = 0;
        }
        return any ? Cut(seen) : null;
    }

    int At(Heading heading, FigurePose pose) => heading switch { Heading.South => 0, Heading.East => 1, Heading.West => 2, _ => 3 } * poses + (int)pose;

    // Lays the parts on the field: what is seen in each place is the nearest, and beside something nearer of another part it is a tone darker.
    void Lay(Span<ushort> seen, FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up)
    {
        Span<byte> near = stackalloc byte[Wide * High], part = stackalloc byte[Wide * High];
        int own = At(heading, pose) * Kinds;
        Put(seen, near, part, which[At(heading, legs) * Kinds + look.Legs], 1, 0);
        // Under a cloak neither pack nor scarf is seen (the owner, 25 December 2026): each body is there once more without them.
        Put(seen, near, part, which[own + (look.Back > 0 && which[own + Under + look.Body] != None ? Under : Legs) + look.Body], 2, up);
        Put(seen, near, part, which[own + Legs + Bodies + look.Head], 3, up);
        if (look.Back > 0) Put(seen, near, part, which[own + Legs + Bodies + Heads + look.Back - 1], 4, up);
        for (int y = 1; y < High - 1; y++)
            for (int x = 1; x < Wide - 1; x++)
            {
                int i = y * Wide + x;
                if (seen[i] == 0 || seen[i] > stuffs * Tones || (seen[i] - 1) % Tones == 0) continue;
                byte mine = part[i], far = near[i];
                bool Before(int q, ReadOnlySpan<byte> near, ReadOnlySpan<byte> part) => part[q] != 0 && part[q] != mine && near[q] - far > 4;
                if (Before(i + Wide, near, part) || Before(i + 1, near, part) || Before(i - 1, near, part) || Before(i - Wide, near, part)) seen[i]--;
            }
    }

    void Put(Span<ushort> seen, Span<byte> near, Span<byte> part, ushort piece, byte of, int up)
    {
        if (piece == None) return;
        Piece p = pieces[piece];
        // A piece is three fields: its colours, how near each pixel lies, and what of a colour's number is over 255.
        int depths = p.At + p.Wide * p.High, over = depths + p.Wide * p.High;
        for (int y = 0; y < p.High; y++)
        {
            int row = y + p.Top + FeetY - up;
            if ((uint)row >= High) continue;
            for (int x = 0; x < p.Wide; x++)
            {
                int column = x + p.Left + FeetX, from = y * p.Wide + x, i = row * Wide + column;
                ushort tone = (ushort)(raw[p.At + from] | raw[over + from] << 8);
                if (tone == 0 || (uint)column >= Wide || part[i] != 0 && raw[depths + from] < near[i]) continue;
                (seen[i], near[i], part[i]) = (tone, raw[depths + from], of);
            }
        }
    }

    // The field's picture, cut to what is on it.
    Picture Cut(ReadOnlySpan<ushort> seen)
    {
        int left = Wide, top = High, right = -1, bottom = -1;
        for (int i = 0; i < seen.Length; i++)
        {
            if (seen[i] == 0) continue;
            (left, right) = (Math.Min(left, i % Wide), Math.Max(right, i % Wide));
            (top, bottom) = (Math.Min(top, i / Wide), Math.Max(bottom, i / Wide));
        }
        if (right < 0) return new Picture(new PixelCanvas(1, 1), 0, 0);
        var picture = new PixelCanvas(right - left + 1, bottom - top + 1);
        for (int y = top; y <= bottom; y++)
            for (int x = left; x <= right; x++)
                if (seen[y * Wide + x] != 0) picture.SetPixel(x - left, y - top, tones[seen[y * Wide + x]]);
        return new Picture(picture, FeetX - left, FeetY - top) { ShadowWidth = FigureArt.Shadow };
    }

    static byte[] Unpacked(ReadOnlySpan<byte> letters)
    {
        byte[] packed = new byte[Base64.GetMaxDecodedFromUtf8Length(letters.Length)];
        Base64.DecodeFromUtf8(letters, packed, out _, out int written);
        using var deflate = new DeflateStream(new MemoryStream(packed, 0, written), CompressionMode.Decompress);
        using var into = new MemoryStream();
        deflate.CopyTo(into);
        return into.ToArray();
    }
}
