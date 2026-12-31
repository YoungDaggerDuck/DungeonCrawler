// The map's pictures of the sites (decision 0213; MapArt.cs is the hub, and says what they are): one for each, drawn in the same ink and the same few colours.

using Game.Content;
using Game.Sim;

namespace Game.Art;

public static partial class MapArt
{
    // (A function, since tables kept in two files of one class are made in no set order.)
    static Dictionary<string, string[]> WithTheSites(Dictionary<string, string[]> pictures)
    {
        var sites = new Dictionary<string, string[]>
        {
            ["drowned-room"] =
            [
                "iiiiiiiiiiiiiii",
                "isSsSsSsSsSsSsi",
                "iSbbbbbbbbbbbSi",
                "isbbBBBbBbbbbsi",
                "iSbBwBBBBbbbbSi",
                "isbbBBBbBbbbbsi",
                "iSbbbbBbBBBbbSi",
                "isbbbbBBBBwBbsi",
                "iSbbbbBbBBBbbSi",
                "isbbbbbbbbbbbsi",
                "iSsSsSsSsSsSsSi",
                "iiiiiiiiiiiiiii",
            ],
            ["old-shell"] =
            [
                "...iiiiii......",
                "..iGGgGGgi.....",
                ".iGGggGGggGi...",
                "iGgdgGGgdgGGi..",
                "iggGgggGggggiii",
                "igdggdggdggiTTi",
                "iiiiiiiiiiiTkTi",
                "iTTiTTTTTTTTTTi",
                ".iTTi...iTTiii.",
                ".iii....iiii...",
            ],
            ["geode"] =
            [
                "....iiiiiii....",
                "..iisssssssii..",
                ".isssiiiiisssi.",
                ".issiPPqPPissi.",
                "isSiPqPPPqPisSi",
                "isSiqPPwPPqisSi",
                "isSiPPwwwPPisSi",
                "issiqPPwPPqissi",
                ".issiPqPqPissi.",
                ".isssiiiiisssi.",
                "..iisssssssii..",
                "....iiiiiii....",
            ],
            ["hot-spring"] =
            [
                "....S...S...S..",
                "....S...S...S..",
                "...S...S...S...",
                "...S...S...S...",
                "....S...S...S..",
                "...iiiiiiiii...",
                ".iibBBBBBBBbii.",
                "ibBBwBBBBBBBBbi",
                "ibBBBBBBBwBBBbi",
                "ibbBBBwBBBBBbbi",
                ".iibbbbbbbbbii.",
                "...iiiiiiiii...",
            ],
            ["poppy-field"] =
            [
                "...ii.ii.......",
                "..iRRiRRi......",
                ".iRRyyyRRi.....",
                "..iRyoyRi..iii.",
                ".iRRyyyRRiiRRRi",
                "..iRRiRRiiRyyRi",
                "...iiGii..iRRi.",
                ".....g...ii.g..",
                "....ig..iRRiG..",
                "...Gig.iRyRig..",
                "....Gg..iiigg..",
                ".....g...ggg...",
            ],
            ["bees"] =
            [
                "......iii......",
                ".....iyyyi.....",
                "....iooooooi...",
                "...iyyyyyyyyi..",
                "...iooooooooi.y",
                "..iyyyyyyyyyyi.",
                ".yiooookkooooi.",
                "..iyyykkkkyyyi.",
                "..iooookkooooi.",
                "...iyyyyyyyyi.y",
                "...iiiiiiiiii..",
                ".....i....i....",
            ],
            ["mother-lode"] =
            [
                "......iii......",
                ".....iSSsi.....",
                "...iiSSssiii...",
                "..iRTSsnniTTi..",
                ".iTRTsnnnNRTti.",
                ".iTTtnnRTnNttii",
                "iSnnnnRRTtnNSSi",
                "iSSnNnTTttnNSsi",
                "isSnNNnttnnNnsi",
                ".iiinnNNnnnniii",
                "....iiiiiiii...",
            ],
            ["blind-lake"] =
            [
                "...iiiiiiiii...",
                ".iinnnnnnnnnii.",
                "innnnkkknnnnnni",
                "innkkkkkkkkknni",
                "inkkBkkkkwkkkni",
                "inkBwBkkkBkkkni",
                "inkkBkkBkkkBkni",
                "innkkkBwBkkkkni",
                ".innkkkBkkkknni",
                "..iinnnnnnnnii.",
                "....iiiiiiii...",
            ],
            ["chest-isle"] =
            [
                "...iiiiiiiii...",
                ".iibbBBBBBbbii.",
                "ibBBBiiiiiBBBbi",
                "ibBBiTTTTTiBBbi",
                "ibBGiyyoyyiGBbi",
                "ibBGiTToTTiGBbi",
                "ibBGiiiiiiiGBbi",
                "ibBBGGGGGGGBBbi",
                "ibBBBgggggBBwbi",
                ".ibBwBBBBBBBbi.",
                "..iibbBBBbbii..",
                "....iiiiiii....",
            ],
            ["chest-isle-ash"] =
            [
                "...iiiiiiiii...",
                ".iiwwwwwwwwwii.",
                "iwwBBBBBBBBBwwi",
                "iwBBiiiiiiiBBwi",
                "iwBBiTTTTTiBBwi",
                "ikBkiyyoyyiBBwi",
                "iwBBiTToTTiBBwi",
                "iwBBiiiiiiiBBwi",
                "iwBBBsssssBBBwi",
                ".iwwBBBwBBBwwi.",
                "..iiwwwwwwwii..",
                "....iiiiiii....",
            ],
            ["old-mine"] =
            [
                "....iiiiiii....",
                "..iiooRToRoii..",
                ".ioToRooToRooi.",
                "iiiiiiiiiiiiiii",
                "iSssssssssssssi",
                ".itTttTttTtTti.",
                ".ittTttTtTttti.",
                "..itttttttttti.",
                "..iiiiiiiiiii..",
                "..isi.....isi..",
                ".isSsi...isSsi.",
                "..isi.....isi..",
            ],
        ["hermit"] =
        [
            "......ii.......",
            "....iiRwii.....",
            "...iRwRRRRi....",
            "..iRRRRwRRri...",
            ".iRwRRRRRRrri..",
            ".irRRRwRRrrri..",
            ".iirrrrrrrrii..",
            "...iwiwwiwi....",
            "...iwwwwwwi..o.",
            "...iwwwwwwi.oyo",
            "....iwwwwi..iyi",
            ".....iiii....i.",
        ],
        ["told"] =
        [
            "...iiii...",
            "..iRRRRi..",
            ".iRRiiRRi.",
            ".iRi..iRi.",
            "..i..iRRi.",
            "....iRRi..",
            "....iRi...",
            "....iRi...",
            ".....i....",
            "....iRi...",
            ".....i....",
        ],
        ["raven-camp"] =
        [
            "......i.i......",
            ".......i.......",
            "......iki......",
            ".....inkki.....",
            "....innkkki....",
            "...innniikki...",
            "..innniRRikki..",
            ".innniRwwRikki.",
            ".irriiRwwRiiri.",
            "..iiiiiiiiiii..",
            ".T.T.T...T.T.T.",
            "iTiTiTi.iTiTiTi",
            "iIIIIIi.iIIIIIi",
        ],
        ["goblin-camp"] =
        [
            ".....i.i.i.....",
            "......iIi......",
            "....iiTItii....",
            "...iTItTTIti...",
            "..iTTItTTTIti..",
            ".wiTItTTTTtItw.",
            "wwiTItwwwtTItww",
            ".wwwwwkwkwwwww.",
            "..iTItwwwtTIti.",
            ".iTTItkwktTIti.",
            ".iTItikyyktTIti",
            "iSTItiyRykitISi",
            ".iiiiiiiiiiiii.",
        ],
        ["camp-empty"] =
        [
            "....iiiiiii....",
            "..iiSsiSsiSii..",
            ".iSsiikkkiisSi.",
            ".isikkIkkkkisi.",
            "iSikkIIkIkkkiSi",
            "isikkkIIIIkkisi",
            ".isikkkkkkkisi.",
            ".iSsiikkkiiSsi.",
            "..iisSiSsiSii..",
            "....iiiiiii....",
        ],
        ["gulp"] =
        [
            ".....iiiii.....",
            "...iibBBBbii...",
            "..ibBwwBBBBbi..",
            ".ibBwBiiiiBBbi.",
            ".ibBBiTTTTiBbi.",
            "ibBBBiTyyTiBBbi",
            "ibBBBiiiiiiBBbi",
            "ibBiBiBBBiBiBbi",
            "ibbBiBBBBBiBbbi",
            "iibbbbbbbbbbbii",
            ".iiiiiiiiiiiii.",
        ],
        };
        foreach ((string name, string[] rows) in sites) pictures[name] = rows;
        // A clearing has one of several shapes, and is shown as what it was when the player was there last (AsSeen).
        foreach (CampLayout layout in CampPlan.Layouts) pictures[layout.Name] = sites[EmptyCamp];
        return pictures;
    }

    /// <summary>A clearing nobody lives in, on the map: its cold fireplace.</summary>
    public const string EmptyCamp = "camp-empty";

    /// <summary>What a place on the map is shown as: what it is, but for a clearing in which nobody was when the player was there last.</summary>
    public static string AsSeen(GameSession session, ChartPlace place) => CampPlan.Of(place.Name) < 0 ? place.Name : session.Camps.At(place.X, place.Y) is { Stage: > 0 } camp ? CampPlan.NameOf(camp.Folk) : EmptyCamp;
}
