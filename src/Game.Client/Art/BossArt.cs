// What stands at the head of a great foe's bar (decision 0253; Ui/BossView.cs): a round of brass with its face on it, eleven pixels each way, and the tones the bar is filled with: its own colour, so that one knows at a glance whose it is.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static class BossArt
{
    /// <summary>How broad and high the round of brass is, in art pixels.</summary>
    public const int Medal = 17;

    static readonly Rgba[] red = Tones("#4a1420", "#8e2230", "#cf3a34", "#f0694a", "#ffb184"), rose = Tones("#55203f", "#a33c6c", "#e0709c", "#f7a3bf", "#ffdbe4"), green = Tones("#173a2c", "#2f7a44", "#5fb858", "#9fe07a", "#e4ffc0"),
        teal = Tones("#123440", "#1f6672", "#3fa7a5", "#86dccb", "#dcfff2"), violet = Tones("#241845", "#4b2f86", "#7f57c8", "#b592ee", "#e9dcff");

    static Rgba[] Tones(params string[] hex) => [.. hex.Select(Rgba.Hex)];

    /// <summary>What a bar is filled with, from its shade to the glint at its end: five tones.</summary>
    public static Rgba[] Fill(BossLook look) => look switch { BossLook.Queen => rose, BossLook.Gulp => green, BossLook.Skull => violet, BossLook.Stone => teal, _ => red };

    /// <summary>What the bar is empty of, and what has just gone from it, pale for a moment.</summary>
    public static readonly Rgba Empty = Rgba.Hex("#1b1122"), Gone = Rgba.Hex("#f6eedc"), GoneShade = Rgba.Hex("#d3c6b4");

    static (string[] Rows, (char, string)[] Tones) Face(BossLook look) => look switch
    {
        BossLook.Queen => (["..y..y..y..", "..yy.y.yy..", "..yyyyyyy..", ".ppppppppp.", "ppwpppppppp", "pwpppppppp.", "ppkkpppkkpp", "ppkkpppkkpp", "pppppppppPP", ".PpppppPPP.", "..PPPPPPP.."],
            [('y', "#f4c95a"), ('p', "#e0709c"), ('P', "#a33c6c"), ('w', "#ffdbe4"), ('k', "#3a1230")]),
        BossLook.Gulp => (["...ggggg...", "..gwggggg..", ".gwgggggggg", ".gggggggggG", "ggkkggkkggG", "ggkkggkkggG", "gggggggggGG", "ggbbbbbbbGG", "gGbyybyybGG", ".Gbbbbbbbb.", "..GGGGGGG.."],
            [('g', "#5fb858"), ('G', "#2f7a44"), ('w', "#e4ffc0"), ('k', "#10301f"), ('b', "#aa6a34"), ('y', "#f4c95a")]),
        BossLook.Raven => (["...kkkk....", "..kkKKKk...", ".kkKKKKkk..", ".kKKrrKkkk.", ".kKKrRKkbbb", ".kkKKKkbbb.", "..kkkkkbb..", "..kKkkkk...", ".kKKkkkkk..", "kKKkkkkkkk.", ".kkkkkkkk.."],
            [('k', "#3a3450"), ('K', "#5d5678"), ('r', "#f26a1c"), ('R', "#ffd95a"), ('b', "#d9a24a")]),
        BossLook.Goblin => (["h.........h", "hh..iii..hh", ".hhiIIIihh.", "..iIIIIIi..", "..iIIIIid..", "gg.iiidd.GG", ".ggggggggG.", "..gkkgkkG..", "..gyogyoG..", "...gggGG...", "...wGwG...."],
            [('h', "#e8d4a8"), ('i', "#8a93a0"), ('I', "#c8cec9"), ('d', "#5c6472"), ('g', "#8fae5e"), ('G', "#5f7a45"), ('k', "#26241f"), ('y', "#ffd257"), ('o', "#e8842a"), ('w', "#fff6dc")]),
        BossLook.Skull => (["..aaaaaaa..", ".aabbbbbca.", ".abbbbbbbc.", ".abbbbbbbc.", ".bkkbbbkkc.", ".bkkkbkkkc.", ".bbkbbbkbc.", "..bbbkbbc..", "...bbkbc...", "....bbc....", "....bc....."],
            [('a', "#f6eedc"), ('b', "#d3c6b4"), ('c', "#9a8c90"), ('k', "#241836")]),
        BossLook.King => (["y...y...y..", "yy.yyy.yy..", "yyyyyyyyy..", ".abbbbbbc..", ".bkkbbkkc..", ".bkkbbkkc..", ".bbbbbbbc..", "..bbkkbc...", "...bkkc....", "....bbc....", "....bc....."],
            [('y', "#f4c95a"), ('a', "#f6eedc"), ('b', "#d3c6b4"), ('c', "#9a8c90"), ('k', "#7f57c8")]),
        _ => (["..ssssssss.", ".sSSSSSSSsd", ".sSttSttSsd", ".sSttSttSsd", ".sSSSSSSSsd", ".sSStttSSsd", ".sSStTtSSsd", ".sSSSSSSSsd", "..sSSSSSsd.", "...sssssd..", "....ddd...."],
            [('s', "#8b7f9a"), ('S', "#b0a6b9"), ('d', "#655877"), ('t', "#86dccb"), ('T', "#dcfff2")]),
    };

    /// <summary>Paints the round of brass with somebody's face on it.</summary>
    public static PixelCanvas Paint(BossLook look)
    {
        var picture = new PixelCanvas(Medal, Medal);
        const double c = Medal / 2.0;
        for (int y = 0; y < Medal; y++)
            for (int x = 0; x < Medal; x++)
            {
                double far = Math.Sqrt((x + 0.5 - c) * (x + 0.5 - c) + (y + 0.5 - c) * (y + 0.5 - c));
                if (far > c) continue;
                bool lit = x - c + (y - c) < -2;
                picture.SetPixel(x, y, far > c - 0.8 && !lit ? OakArt.Brass[0] : far > c - 1.9 ? OakArt.Brass[lit ? 3 : 1] : Inside);
            }
        (string[] rows, (char, string)[] tones) = Face(look);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                foreach ((char letter, string tone) in tones)
                    if (rows[y][x] == letter) picture.SetPixel(x + (Medal - rows[y].Length) / 2, y + (Medal - rows.Length) / 2, Rgba.Hex(tone));
        return picture;
    }

    static readonly Rgba Inside = Rgba.Hex("#241a2c");
}
