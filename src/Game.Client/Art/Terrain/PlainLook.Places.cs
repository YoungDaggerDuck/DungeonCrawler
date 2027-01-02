// The sheets of the small places' grounds (milestone 31; the hub is PlainLook.cs, the other hands are in PlainLook.Hands.cs): a field that has been turned, and leaves that have come down.

using Engine;

namespace Game.Art.Terrain;

public sealed partial class PlainLook
{
    // Ridges from side to side, eight pixels from one to the next, each wavering a little as a hand did it: dark between two, then the light on its upper side, and its back. Clods on it here and there, lit as it is.
    byte[] PaintPloughed()
    {
        var sheet = new byte[Across * Across];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                double way = y + 3.2 * (Field(x, y, 30, 11, 140) - 0.5) + 1.2 * (Field(x, y, 9, 141) - 0.5), at = way - 8 * Math.Floor(way / 8);
                double much = 0.72 + 0.55 * Field(x, y, 40, 26, 142), clod = Field(x, y, 6, 5, 143);
                double t = Body + 0.7 * (Field(x, y, 34, 20, 144) - 0.5);
                if (at < 1.3) t -= 2.7 * much;
                else if (at < 2.3) t -= 0.9 * much;
                else if (at < 3.9) t += 1.5 * much + (clod > 0.62 ? 1.1 : 0);
                else if (at < 5.9) t += 0.5 * much - (clod > 0.66 ? 0.9 : 0);
                else t -= 0.5 * much;
                sheet[y * Across + x] = Tone(t);
            }
        return sheet;
    }

    // Four leaves as they lie: a light, b as it is, c shaded, d its stalk.
    static readonly string[][] fallen = [["..ab.", ".abbc", "abbc.", ".cc.."], [".ab..", "abbb.", ".bbcd", "..cc."], ["ab...", "bbbc.", ".bcc.", "....d"], ["...a.", ".abb.", "abbc.", "dcc.."]];

    // Brown mould; on it leaves, one over another, close where the wind has laid them and a few where it has not; of each sort more in one place than in the next.
    byte[] PaintLitter()
    {
        var sheet = new byte[Across * Across];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++) sheet[y * Across + x] = Tone(Body - 1.2 + 1.6 * (Field(x, y, 9, 7, 150) - 0.5) + 0.8 * (Field(x, y, 30, 151) - 0.5));
        const double apart = Across / 110.0;
        for (int round = 0; round < 2; round++)
            for (int j = 0; j < 110; j++)
                for (int i = 0; i < 110; i++)
                {
                    int salt = Salt + 152 + 10 * round;
                    int left = (int)((i + 0.9 * (Hash.Hash2(i, j, salt) - 0.5)) * apart), top = (int)((j + 0.9 * (Hash.Hash2(i, j, salt + 1) - 0.5)) * apart);
                    double thick = 0.68 * Field(Wrap(left, Across), Wrap(top, Across), 46, 34, 156) + 0.32 * Field(Wrap(left, Across), Wrap(top, Across), 15, 157);
                    if (Hash.Hash2(i, j, salt + 2) > (round == 0 ? 0.24 + 1.0 * Smooth(0.36, 0.60, thick) : 0.05 + 0.34 * Smooth(0.42, 0.62, thick))) continue;
                    string[] leaf = fallen[Hash.Below(i, j, salt + 3, fallen.Length)];
                    double sort = Hash.Hash2(i, j, salt + 4) + 0.7 * (Field(Wrap(left, Across), Wrap(top, Across), 60, 158) - 0.5);
                    int bits = sort < 0.34 ? -1 : sort < 0.62 ? 0 : sort < 0.84 ? 3 : 6;
                    for (int v = 0; v < leaf.Length; v++)
                        for (int u = 0; u < leaf[0].Length; u++)
                        {
                            char c = leaf[v][u];
                            if (c == '.') continue;
                            int p = Wrap(top + v, Across) * Across + Wrap(left + u, Across);
                            sheet[p] = c == 'd' ? Tone(Body - 3.4) : bits < 0 ? Tone(Body + (c == 'a' ? 2.6 : c == 'b' ? 1.1 : -1.0)) : (byte)(Steps + bits + (c == 'a' ? 2 : c == 'b' ? 1 : 0));
                        }
                }
        return sheet;
    }
}
