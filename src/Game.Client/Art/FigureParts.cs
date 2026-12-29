// The player, laid together from their layers (decisions 0144 and 0177): face, hair, hat, body and all the rest are pictures of their own in everything there is of each, from four sides in everything they do; each pixel is told with how near us it lies, and of two in one place the nearer is seen. So an arm goes up behind the hair and comes down
// before the coat, whatever is worn, no list says what lies over what, and what there is to wear adds up and never multiplies. tools/mockups/export_figure.py writes them from the sculpture (FigureDrawings.g.cs).
//
// Layers that were sculpted together are a family: the legs', the body's, the head's, and a cloak. What is on the head says how the hair under it lies and how low the face sits. What the explorer was sculpted in as one looks as it was sculpted, to the pixel: a touch puts right the few pixels where one layer shades another (its sets). In
// anything else that is worn together, what lies behind another layer right beside it is a tone darker, as it is between two families.

using System.Buffers.Text;
using System.IO.Compression;
using Engine.Graphics;
using Game.Sim;

namespace Game.Art;

public sealed class FigureParts
{
    // What a figure is laid together on, and where its feet are there. The pieces' own numbers are from the feet.
    internal const int Wide = 56, High = 60, FeetX = 28, FeetY = 50;
    const int Field = Wide * High;

    // Its families, in the order they are laid; and what the script writes of poses' sides, tones, and of what is not there.
    const int LegsOnes = 0, BodyOnes = 1, HeadOnes = 2, CloakOnes = 3, Families = 4, Layers = 9, Ways = 4, Tones = 7, None = 0xFFFF;
    static readonly byte[] familyOf = [LegsOnes, LegsOnes, BodyOnes, BodyOnes, BodyOnes, HeadOnes, HeadOnes, HeadOnes, CloakOnes];

    readonly record struct Piece(int Left, int Top, int Wide, int High, int At);

    // Pieces that were sculpted as one: whose family they are, and the number of each layer's, 255 for a layer that is not there.
    readonly record struct Set(byte Family, byte[] Of);

    readonly byte[] raw;
    readonly Rgba[] tones;
    readonly bool[] ofHand, bare;

    // What is only a colour: which of the colours each skin, each hair and each pair of eyes changes, and what to.
    readonly int[] skinned, haired, eyed;
    readonly Rgba[][] skins, hairs, eyes;
    readonly Dictionary<(byte Skin, byte Hair, byte Eyes), Rgba[]> toned = [];
    readonly int stuffs, poses, forms, kinds;
    readonly (byte Face, byte Form)[] under;
    readonly Set[] sets;
    readonly int[] from = new int[Layers + 1];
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
        bool[] Some()
        {
            var some = new bool[stuffs];
            for (int left = raw[at++]; left > 0; left--) some[raw[at++]] = true;
            return some;
        }
        (ofHand, bare) = (Some(), Some());
        int face = raw[at], skin = raw[at + 1], hair = raw[at + 2], blushes = raw[at + 3];
        at += 4;
        int[] Ramp(int stuff) => [.. Enumerable.Range(1 + stuff * Tones, Tones)];
        int[] Alone(int count) { int[] some = [.. raw[at..(at + count)].Select(k => 1 + stuffs * Tones + k)]; at += count; return some; }
        Rgba[] Some3(int count) { Rgba[] some = [.. Enumerable.Range(0, count).Select(k => new Rgba(raw[at + 3 * k], raw[at + 3 * k + 1], raw[at + 3 * k + 2]))]; at += 3 * count; return some; }
        (int[] blush, eyed, haired) = (Alone(blushes), Alone(2), Ramp(hair));
        skinned = [.. Ramp(face), .. Ramp(skin), .. blush];
        skins = [.. FigureDrawings.Skins.Select(_ => Some3(Tones) is var ramp ? (Rgba[])[.. ramp, .. ramp, .. Some3(blushes)] : [])];
        hairs = [.. FigureDrawings.Hairs.Select(_ => Some3(Tones))];
        eyes = [.. FigureDrawings.Eyes.Select(_ => Some3(2))];
        // How many forms hair has, and what each thing on the head makes of the face and the hair under it.
        forms = raw[at++];
        under = new (byte, byte)[FigureDrawings.Names[(int)FigureLayer.Hat].Length];
        for (int k = 0; k < under.Length; k++, at += 2) under[k] = (raw[at], raw[at + 1]);
        sets = new Set[raw[at++]];
        for (int k = 0; k < sets.Length; k++, at += 1 + Layers) sets[k] = new Set(raw[at], raw[(at + 1)..(at + 1 + Layers)]);
        for (int layer = 0; layer < Layers; layer++) from[layer + 1] = from[layer] + FigureDrawings.Names[layer].Length;
        kinds = from[Layers] + sets.Length;
        pieces = new Piece[Two()];
        int first = 0;
        for (int k = 0; k < pieces.Length; k++, at += 4)
        {
            pieces[k] = new Piece((sbyte)raw[at], (sbyte)raw[at + 1], raw[at + 2], raw[at + 3], first);
            first += 3 * pieces[k].Wide * pieces[k].High;
        }
        poses = raw[at++];
        which = new ushort[Ways * poses * kinds];
        hands = new (int, int, bool)[Ways * poses];
        for (int k = 0; k < hands.Length; k++)
        {
            for (int n = 0; n < kinds; n++) which[k * kinds + n] = (ushort)Two();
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
        Span<ushort> seen = stackalloc ushort[Field];
        Span<byte> near = stackalloc byte[Field], part = stackalloc byte[Field];
        Lay(seen, near, part, look, heading, pose, legs, up);
        return Cut(seen, look);
    }

    /// <summary>Their head alone, and how low its chin is: whoever lies in a bed.</summary>
    public Picture Head(FigureLook look, Heading heading, FigurePose pose)
    {
        Span<ushort> seen = stackalloc ushort[Field];
        Span<byte> near = stackalloc byte[Field], part = stackalloc byte[Field];
        Lay(HeadOnes, seen, near, part, look, At(heading, pose), 0);
        return Cut(seen, look);
    }

    /// <summary>The hand that uses something, alone: it is laid once more over what it holds, so that it is closed round it. Null if nothing is seen of it.</summary>
    public Picture? Fist(FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up = 0)
    {
        Span<ushort> seen = stackalloc ushort[Field];
        Span<byte> near = stackalloc byte[Field], part = stackalloc byte[Field];
        Lay(seen, near, part, look, heading, pose, legs, up);
        (int handX, int handY, _) = Hand(heading, pose);
        (double X, double Y)? atString = ToolArt.StringHand(heading, pose);
        bool any = false;
        for (int i = 0; i < seen.Length; i++)
        {
            double dx = i % Wide - FeetX - handX, dy = i / Wide - FeetY - handY + up;
            bool near_ = dx * dx + dy * dy <= 8.5;
            // With a bow the other one too, at its string.
            if (!near_ && atString is { } at) near_ = (dx - at.X) * (dx - at.X) + (dy - at.Y) * (dy - at.Y) <= 8.5;
            bool own = near_ && seen[i] != 0 && seen[i] <= stuffs * Tones && ofHand[(seen[i] - 1) / Tones];
            if (own) any = true;
            else seen[i] = 0;
        }
        return any ? Cut(seen, look) : null;
    }

    // How broad they stand, to either side of the middle of their feet, and how low over their feet what counts as reaching out begins: over what the top of a block before them hides.
    const int Half = 3, Low = 7;

    /// <summary>
    /// What of them reaches out past their own breadth as they use something: a sleeve, a hand, the edge of a cloak; to the side they face, or to both seen from before and behind. The scene lays it once more over a block close beside them, under what they hold, so that no arm ends at a wall. Null if
    /// nothing does.
    /// </summary>
    public Picture? Reach(FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up = 0)
    {
        Span<ushort> seen = stackalloc ushort[Field];
        Span<byte> near = stackalloc byte[Field], part = stackalloc byte[Field];
        Lay(seen, near, part, look, heading, pose, legs, up);
        bool any = false;
        for (int i = 0; i < seen.Length; i++)
        {
            if (seen[i] == 0) continue;
            int dx = i % Wide - FeetX, dy = i / Wide - FeetY + up, mark = part[i] - 1, family = mark < Families ? mark : familyOf[mark - Families];
            bool out_ = dx >= Half && heading != Heading.West || dx < -Half && heading != Heading.East;
            if (out_ && dy < -Low && family is (BodyOnes or CloakOnes)) any = true;
            else seen[i] = 0;
        }
        return any ? Cut(seen, look) : null;
    }

    /// <summary>Tells what settling needs to know of them (SettleField.cs): how light each pixel is, whose it is and how near it lies. Nothing lies on legs, which shake it off, on a face, on hands, or on what shines; and what lies on them goes where their head goes.</summary>
    public void Fill(SettleField field, in FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up = 0)
    {
        field.Clear();
        Span<ushort> seen = stackalloc ushort[Field];
        Lay(seen, field.Near, field.Part, look, heading, pose, legs, up);
        for (int i = 0; i < Field; i++)
        {
            if (seen[i] == 0) continue;
            int mark = field.Part[i] - 1, family = mark < Families ? mark : familyOf[mark - Families];
            field.Part[i] = (byte)(1 + family);
            if (family != LegsOnes && seen[i] <= stuffs * Tones && !bare[(seen[i] - 1) / Tones]) field.Light[i] = (byte)(1 + (seen[i] - 1) % Tones);
        }
        field.Deep = true;
        if (which[At(heading, pose) * kinds + from[(int)FigureLayer.Face] + Of(FigureLayer.Face, look)] is var face and not None) (field.AnchorX, field.AnchorY) = (pieces[face].Left, pieces[face].Top - up);
    }

    int At(Heading heading, FigurePose pose) => heading switch { Heading.South => 0, Heading.East => 1, Heading.West => 2, _ => 3 } * poses + (int)pose;

    // The number of the piece of a layer that is seen in a look, or 255 for none of it.
    byte Of(FigureLayer layer, in FigureLook look) => layer switch
    {
        FigureLayer.Feet => look.Feet,
        FigureLayer.Legs => look.Legs,
        FigureLayer.Body => look.Body,
        // Under a cloak neither pack nor scarf is seen (the owner, 25 December 2026).
        FigureLayer.Neck => look.Cloak > 0 ? FigureLook.None : look.Neck,
        FigureLayer.Pack => look.Cloak > 0 ? FigureLook.None : look.Pack,
        FigureLayer.Face => look.Hat == FigureLook.None ? (byte)0 : under[look.Hat].Face,
        FigureLayer.Hair => look.Hair == FigureLook.None ? FigureLook.None : (byte)(look.Hair * forms + (look.Hat == FigureLook.None ? 0 : under[look.Hat].Form)),
        FigureLayer.Hat => look.Hat,
        _ => look.Cloak > 0 ? (byte)(look.Cloak - 1) : FigureLook.None,
    };

    // The set a family is worn in, or -1 if nobody sculpted these pieces as one. A body is another under a cloak.
    int SetOf(int family, in FigureLook look)
    {
        for (int k = 0; k < sets.Length; k++)
        {
            if (sets[k].Family != family) continue;
            bool same = true;
            for (int layer = 0; layer < Layers && same; layer++)
                if (familyOf[layer] == family || family == BodyOnes && familyOf[layer] == CloakOnes) same = sets[k].Of[layer] == Of((FigureLayer)layer, look);
            if (same) return k;
        }
        return -1;
    }

    // Lays the layers on the field: what is seen in each place is the nearest, and beside something nearer of another family, or of another layer it was not sculpted with, it is a tone darker.
    void Lay(Span<ushort> seen, Span<byte> near, Span<byte> part, in FigureLook look, Heading heading, FigurePose pose, FigurePose legs, int up)
    {
        Lay(LegsOnes, seen, near, part, look, At(heading, legs), 0);
        for (int family = BodyOnes; family < Families; family++) Lay(family, seen, near, part, look, At(heading, pose), up);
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

    // One family: its layers together, put right if they were sculpted as one, and then among what is there.
    void Lay(int family, Span<ushort> seen, Span<byte> near, Span<byte> part, in FigureLook look, int at, int up)
    {
        Span<ushort> own = stackalloc ushort[Field];
        Span<byte> deep = stackalloc byte[Field], layerOf = stackalloc byte[Field];
        int set = SetOf(family, look);
        for (int layer = 0; layer < Layers; layer++)
            if (familyOf[layer] == family && Of((FigureLayer)layer, look) is var number and not FigureLook.None) Put(own, deep, layerOf, which[at * kinds + from[layer] + number], (byte)(set >= 0 ? 1 + family : 1 + Families + layer), up);
        if (set >= 0) Touch(own, deep, layerOf, which[at * kinds + from[Layers] + set], (byte)(1 + family), up);
        for (int i = 0; i < Field; i++)
        {
            if (own[i] == 0 || part[i] != 0 && deep[i] < near[i]) continue;
            (seen[i], near[i], part[i]) = (own[i], deep[i], layerOf[i]);
        }
    }

    // A piece is three fields: its colours, how near each pixel lies, and what of a colour's number is over 255.
    void Put(Span<ushort> seen, Span<byte> near, Span<byte> part, ushort piece, byte of, int up)
    {
        if (piece == None) return;
        Piece p = pieces[piece];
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

    // What puts a set right: each of its pixels takes the place of what is there, or takes it away.
    void Touch(Span<ushort> seen, Span<byte> near, Span<byte> part, ushort piece, byte of, int up)
    {
        if (piece == None) return;
        Piece p = pieces[piece];
        int depths = p.At + p.Wide * p.High, over = depths + p.Wide * p.High;
        for (int y = 0; y < p.High; y++)
        {
            int row = y + p.Top + FeetY - up;
            if ((uint)row >= High) continue;
            for (int x = 0; x < p.Wide; x++)
            {
                int column = x + p.Left + FeetX, from = y * p.Wide + x, i = row * Wide + column;
                ushort tone = (ushort)(raw[p.At + from] | raw[over + from] << 8);
                if (tone == 0 || (uint)column >= Wide) continue;
                (seen[i], near[i], part[i]) = tone == None ? ((ushort)0, (byte)0, (byte)0) : (tone, raw[depths + from], of);
            }
        }
    }

    // The colours of somebody: their own, or with the skin, the hair and the eyes a look gives them.
    Rgba[] Toned(in FigureLook look)
    {
        (byte, byte, byte) of = (look.Skin, look.HairColour, look.Eyes);
        if (of == default) return tones;
        lock (toned)
        {
            if (toned.TryGetValue(of, out Rgba[]? all)) return all;
            all = [.. tones];
            for (int k = 0; k < skinned.Length; k++) all[skinned[k]] = skins[look.Skin][k];
            for (int k = 0; k < haired.Length; k++) all[haired[k]] = hairs[look.HairColour][k];
            for (int k = 0; k < eyed.Length; k++) all[eyed[k]] = eyes[look.Eyes][k];
            return toned[of] = all;
        }
    }

    // The field's picture, cut to what is on it.
    Picture Cut(ReadOnlySpan<ushort> seen, in FigureLook look)
    {
        Rgba[] tones = Toned(look);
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
