// The small pictures on the player's map (decision 0155): one for every kind of place there is to find, by its name in Structures.cs, one for where they began, and two pins, red for a mark of their own and gold for where something they promised leads. Drawn as
// a hand would draw them on the map itself, in ink and a few colours, some fifteen pixels each way.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class MapArt
{
    static readonly (char, string)[] tones = [('i', "#4c3428"), ('I', "#8a6a4c"), ('w', "#fbf3da"), ('r', "#b8402c"), ('R', "#ea7a54"), ('o', "#d98f28"), ('y', "#f6d267"), ('g', "#5f8f3e"), ('G', "#94bf57"), ('d', "#3c6b3f"), ('b', "#4c8290"), ('B', "#a9d2cc"), ('p', "#cf6a8e"), ('P', "#f6b6c6"), ('s', "#8f897f"), ('S', "#cfc7b8"), ('t', "#7a5036"), ('T', "#b07f50"), ('v', "#5a4f94"), ('V', "#a99ad0"), ('k', "#2f2430"),
        ('n', "#26304f"), ('N', "#3d4f86"), ('M', "#5468a6"), ('m', "#9aa3c9"), ('q', "#a5506f")];

    static readonly IReadOnlyDictionary<string, string[]> rows = WithTheSites(new Dictionary<string, string[]>
    {
        ["start"] =
        [
            ".i.............",
            ".iii...........",
            ".irriii........",
            ".irRRrri.......",
            ".irRRRRrii.....",
            ".irRRRrri......",
            ".irrrii........",
            ".iiii..........",
            ".i.............",
            ".i.............",
            ".i.............",
            "iii............",
        ],
        ["amberhollow"] =
        [
            "...........II..",
            "......i....I...",
            ".....iri..iIi..",
            "....irRri.iTi..",
            "...irRRrriiti..",
            "..irRRRrrrrti..",
            ".irRRRrrrrrrri.",
            "iiiiiiiiiiiiiii",
            ".iTTTTTTTTTTTi.",
            ".iTyyTiiiTyyTi.",
            ".iTyyTitiTyyTi.",
            ".iTTTTitiTTTTi.",
            ".iiiiiiiiiiiii.",
        ],
        ["blushgrove"] =
        [
            ".....iiiii.....",
            "...iiPPPPpii...",
            "..iPPPPPPpppi..",
            ".iPPPPPPppPPpi.",
            ".iPPPpPPPPPppi.",
            ".ippPPPPPPpppi.",
            "..ippPPppppii..",
            "...iiptppiti...",
            ".....iitit.....",
            "......ittI.....",
            "......itTi.....",
            ".....iitti.P...",
            "...P..iii......",
        ],
        ["temple"] =
        [
            "iiiiiiiiiiiii..",
            "iSSSSSSSSSSSi..",
            ".isssssssssi...",
            "..iSi.iSi.ii...",
            "..iSi.iSi......",
            "..iSi.iSi.iii..",
            "..iSi.iSi.iSi..",
            "..iSi.iSi.iSi..",
            "..isi.isi.isi..",
            ".iGGiiGGiiGGi..",
            "iSSSSSSSSSSSSi.",
            "iiiiiiiiiiiiii.",
        ],
        ["starwell"] =
        [
            "..ii.......ii..",
            ".ivVi.....iVvi.",
            "iVVVvi...ivVVVi",
            ".ivVVVi.iVVVvi.",
            "..iivVVVVVvii..",
            "....ivVVVvi....",
            ".....ivVvi.....",
            ".....ivVvi.....",
            "..BB.ivVvi.BB..",
            ".BbbBivvviBbbB.",
            "BbB..BbbbB..BbB",
            "....BB...BB....",
        ],
        ["keepers"] =
        [
            ".....iiiii.....",
            "...iiSSSSSii...",
            "..iSSiiiiiSSi..",
            ".iSSi.....iSSi.",
            ".iSi..yyy..iSi.",
            ".iSi.yywyy.iSi.",
            ".isi..yyy..isi.",
            ".iSi.......iSi.",
            ".iSi.......iSi.",
            ".isi.......isi.",
            ".isi.......isi.",
            "iiiiii...iiiiii",
        ],
        ["beach"] =
        [
            "......iii......",
            "....iiwSwii....",
            "...iwwSwwSwi...",
            "..iwSwwSwwSwi..",
            "..iwSwwSwwSwi..",
            ".iwwSwwSwwSwwi.",
            ".iwwwSwSwSwwwi.",
            "..iwwSwSwSwwi..",
            "...iwwSSSwwi...",
            "....iiwwwii....",
            "...iTTiiiTTi...",
            "....iiiiiii....",
        ],
        ["forest"] =
        [
            "....i..........",
            "...idi....i....",
            "..idGdi..idi...",
            "..iddGi.idGdi..",
            ".idGddiiddddi..",
            ".iddGddidGddi..",
            "idGdddiidddGdi.",
            "iiditiiidGdddi.",
            "...iti.iiditii.",
            "...iii...iti...",
            ".........iii...",
        ],
        ["glade"] =
        [
            "...o...o...o...",
            "....o..o..o....",
            ".....yyyyy.....",
            "ooo.yywwwyy.ooo",
            "....ywwwwwy....",
            ".....yyyyy.....",
            "....o.....o....",
            "...o..i.i..o...",
            "..G..iGiG...G..",
            ".GgG.GgGgG.GgG.",
            "GgggGggggGGgggG",
        ],
        ["pond"] =
        [
            "....iiiiiii....",
            "..iiBBBBBBBii..",
            ".iBBbBBBBBBBBi.",
            "iBBBBBPPBBbBBBi",
            "iBbBBPPPPBBBBBi",
            "iBBBGGGGGGBbBBi",
            ".iBBBgggGBBBBi.",
            "..iiBBBBBBBii..",
            "....iiiiiii....",
        ],
        ["meadow"] =
        [
            ".....www.......",
            "....wwyww......",
            ".....www..PP...",
            "......g..PPyPP.",
            "......g...PPP..",
            ".oo..Gg....g...",
            "oyyo..gG..Gg...",
            ".oo...g...gG...",
            "..g.G.g.G.g.G..",
            ".GgGgGgGgGgGgG.",
        ],
        ["grove"] =
        [
            "....iiii.......",
            "...iPPPpi......",
            "..iPPPPppi.iii.",
            "..iPPPppPiiPPpi",
            ".iPPpPPppiPPppi",
            "..ippPpppiPpppi",
            "..iipppiiippppi",
            "....iti..iippi.",
            "....iti...iti..",
            "..P.iTi.P.iti..",
            "...iiiii.iiii..",
        ],
        // An old tree whose leaves are embers, in grass gone silver; and warm water that steams, on black sand.
        ["silverlea"] =
        [
            ".....iiiii.....",
            "...iioRooRii...",
            "..ioRooyoooRi..",
            ".iroooRoooyori.",
            ".irrooooRoorri.",
            "..irrrooorrri..",
            "...iiirtiiii...",
            ".....iTti......",
            "...V.iTti..V...",
            "..VSVSTttSSVSV.",
            ".SSBSSiiiSSBSS.",
            "..SSwSSSSSwSS..",
            "....SSSSSSS....",
        ],
        ["warmwater"] =
        [
            "....w....w.....",
            "...w...w..w....",
            "....w...w..w...",
            "...w...w..w....",
            "....iiiiiiii...",
            "..iikBBwBBBkii.",
            ".ikBBwBBBBwBBki",
            ".ikBBBbbbBBBBki",
            ".ikBbbbkkbbBBki",
            ".ikBBbbkGbbBki.",
            "..iikBBbbbBkii.",
            "....iikkkkii...",
            "......iiii.....",
        ],
        // What lies in the harder rock (decision 0182): a tree of stone with leaves of opal and a snail with a light under it; crystals and flowers of stone; and marble, a boulder of each colour, with a glint on it.
        ["stone-forest"] =
        [
            "...B.....V.....",
            "..BwB...VwVi...",
            "...BiB.iVViVwV.",
            ".V..iSi.iSi.V..",
            "VwVi.iSiSsi.B..",
            ".ViSiiSSsiiBwB.",
            "...iSSSssiSiB..",
            "....iiSSsiii...",
            ".....iSSsi.....",
            ".....iSssi..o..",
            ".....iSssi.iyi.",
            "....iSSssi.iTi.",
            "...iiSisisi.i..",
            "....ii.i.ii....",
        ],
        ["stone-garden"] =
        [
            "......i........",
            ".....iwi.......",
            ".....iVi...i...",
            "..i..iVvi.iwi..",
            ".iwi.iVvi.iPi..",
            ".iBbiiVviiiPpi.",
            ".iBbiiVviiPPpi.",
            "..iBbiVviiPpi..",
            "..iBbiVvipPpi..",
            ".w.iiiiiiiii...",
            "wVw..BwB..wPw..",
            ".w..BwbwB..w...",
            ".....BwB.......",
        ],
        ["white-marble-hall"] =
        [
            "............w..",
            "....iiiiii.w.w.",
            "...iwwwwmwi.w..",
            "..iwwwwmwwwi...",
            ".iwwmmmwwwwwi..",
            ".imwwwwwwmmwwi.",
            "iwwwwwmmmwwwwi.",
            "iSwwmmwwwwwwsi.",
            "iSSwwwwwwwwssi.",
            "iSSmSwwwwsssmi.",
            "iSmSSSSssssmsi.",
            ".iSSSSSssssmi..",
            "..iiiiiiiiii...",
        ],
        ["rose-marble-hall"] =
        [
            "............w..",
            "....iiiiii.w.w.",
            "...iPPPPqPi.w..",
            "..iPPPPqPPPi...",
            ".iPPqqqPPPPPi..",
            ".iqPPPPPPqqPPi.",
            "iPPPPPqqqPPPPi.",
            "ipPPqqPPPPPPqi.",
            "ippPPPPPPPPqqi.",
            "ippqpPPPPqqqqi.",
            "ipqppppqqqqqqi.",
            ".ipppppqqqqqi..",
            "..iiiiiiiiii...",
        ],
        ["navy-marble-hall"] =
        [
            "............w..",
            "....iiiiii.w.w.",
            "...iNNNNBNi.w..",
            "..iNNNNBNNNi...",
            ".iNNBBBNNNNNi..",
            ".iBNNNNNNBBNNi.",
            "iNNNNNBBBNNNNi.",
            "iMNNBBNNNNNNni.",
            "iMMNNNNNNNNnni.",
            "iMMBMNNNNnnnBi.",
            "iMBMMMMnnnnBni.",
            ".iMMMMMnnnnBi..",
            "..iiiiiiiiii...",
        ],
        ["skywell"] =
        [
            "...ii...ii.....",
            "..igGi.iGgi....",
            ".igGGgigGGgi...",
            ".igiiGgGiigi...",
            "..i.iggTi.i....",
            ".....iTii......",
            ".....iTi.......",
            "....iTTi.......",
            "...yyTTyyyy....",
            "..yyyyyyyyyyy..",
            ".iBBbBBBBbBBBi.",
            "..iiBBBbBBBii..",
            "....iiiiiii....",
        ],
        ["warren"] =
        [
            "....iiiiiii....",
            "..iiTTTTTTTii..",
            ".iTTTiiiiiTTTi.",
            ".iTTikkkkkiTTi.",
            "iTTikRkkkRkiTTi",
            "iTTikkkkkkkiTTi",
            "iTtikkkkkkkitTi",
            "iTttkkkkkkkttTi",
            "iiiiiiiiiiiiiii",
        ],
        ["barrow"] =
        [
            "....iiiiii.....",
            "...iwwwwwwi....",
            "..iwwwwwwwwi...",
            "..iwiiwwiiwi...",
            "..iwiiwwiiwi...",
            "..iwwwiiwwwi...",
            "...iwwwwwwi....",
            "...iwiwiwii....",
            "....iiiiii.....",
            ".is.......si...",
            "..is.ii.si.....",
            "...isSSsi......",
        ],
        ["shrine"] =
        [
            ".....oo........",
            ".....oyo.......",
            "....oyyo.......",
            ".....yy........",
            "...iiiiiii.....",
            "...iSSSSsi.....",
            "....iSSsi......",
            "....iSssi......",
            "...iSSSssi.....",
            "..iiiiiiiii....",
        ],
        ["mark"] =
        [
            "...iii...",
            "..irRri..",
            ".irRwRri.",
            ".irRRRri.",
            ".irrRrri.",
            "..irrri..",
            "...iri...",
            "...iri...",
            "....i....",
        ],
        // Two strokes of a broad pen, in red.
        ["cross"] =
        [
            ".Rr......rR",
            "RRRr....rRR",
            "rRRRr..rRRr",
            ".rRRRrrRRr.",
            "...rRRRRr..",
            "...rRRRr...",
            "..rRRRRRr..",
            ".rRRr.rRRr.",
            "rRRr...rRRr",
            "RRr.....RRR",
            ".r.......r.",
        ],
        // What was left where somebody fell (decision 0210): a rucksack, a red blanket on it.
        ["pack"] =
        [
            ".iiiiiiiii.",
            "irRrRRrRRri",
            "irrirrrirri",
            ".iiiiiiiii.",
            ".iIoIIIoIi.",
            "iIIiIIIiIIi",
            "iIIoIIIoIIi",
            "iIIIIIIIIIi",
            ".iIIIIIIIi.",
            "..iiiiiii..",
            "....iii....",
            ".....i.....",
        ],
        ["wish"] =
        [
            "...iii...",
            "..ioyoi..",
            ".ioywyoi.",
            ".ioyyyoi.",
            ".iooyooi.",
            "..ioooi..",
            "...ioi...",
            "...ioi...",
            "....i....",
        ],
    });

    /// <summary>The rose of the winds, by the name its picture is asked for.</summary>
    public const string Rose = "rose";

    // What each kind of place is called, as Structures.cs has it; and where they began.
    static readonly IReadOnlyDictionary<string, string> titles = Structures.All.ToDictionary(static k => k.Name, static k => k.Title);
    public static string TitleOf(string name) => name == EmptyCamp ? "Empty clearing" : name == "raven-camp" ? "Raven camp" : name == "goblin-camp" ? "Goblin camp" : titles.TryGetValue(name, out string? title) ? title : "Where you began";

    /// <summary>What there are pictures of.</summary>
    public static IEnumerable<string> Names => rows.Keys;

    /// <summary>True if a kind of place has a picture; those that have none (a gate) are not marked.</summary>
    public static bool Has(string name) => rows.ContainsKey(name);

    /// <summary>One of them, painted.</summary>
    public static PixelCanvas Paint(string name)
    {
        if (name == Rose) return PaintRose();
        // Round it a pixel of bare paper, so that it stands out from what is drawn under it.
        string[] of = rows[name];
        var picture = new PixelCanvas(of.Max(static r => r.Length) + 2, of.Length + 2);
        for (int y = -1; y <= of.Length; y++)
            for (int x = -1; x < picture.Width - 1; x++)
            {
                if (At(x, y) is { } tone) picture.SetPixel(x + 1, y + 1, tone);
                else if (At(x - 1, y) != null || At(x + 1, y) != null || At(x, y - 1) != null || At(x, y + 1) != null) picture.SetPixel(x + 1, y + 1, MapInks.Paper);
            }
        return picture;

        Rgba? At(int x, int y)
        {
            if ((uint)y >= (uint)of.Length || (uint)x >= (uint)of[y].Length) return null;
            foreach ((char letter, string tone) in tones)
                if (of[y][x] == letter) return Rgba.Hex(tone);
            return null;
        }
    }

    // A star of eight points, the four winds longer than those between, each point dark on one side and light on the other, in a thin ring; and an N over it.
    static PixelCanvas PaintRose()
    {
        const int side = 33, mid = 16;
        var picture = new PixelCanvas(side, side + 7);
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                double dx = x - mid, dy = y - mid, far = Math.Sqrt(dx * dx + dy * dy), way = Math.Atan2(dy, dx) / (Math.PI / 4);
                int point = (int)Math.Round(way);
                double off = (way - point) * (Math.PI / 4), along = far * Math.Cos(off), across = far * Math.Sin(off), length = (point & 1) == 0 ? 15.4 : 9.4, broad = (point & 1) == 0 ? 3.7 : 2.9;
                if (along < length && Math.Abs(across) < broad * (1 - along / length)) picture.SetPixel(x, y + 7, across > 0 ? MapInks.Ink : (point & 1) == 0 && point != -2 ? MapInks.PaperEdge : point == -2 ? MapInks.Red : MapInks.InkFaint);
                else if (Math.Abs(far - 11.2) < 0.55) picture.SetPixel(x, y + 7, MapInks.InkLight);
            }
        string[] north = ["#..#", "##.#", "#.##", "#..#", "#..#"];
        for (int y = 0; y < north.Length; y++)
            for (int x = 0; x < 4; x++)
                if (north[y][x] == '#') picture.SetPixel(mid - 2 + x + (x > 1 ? 0 : 0), y, MapInks.Ink);
        return picture;
    }
}
