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
            ["great-bell"] =
            [
                "......iii......",
                ".iiiiiiiiiiiii.",
                ".iTTTTTTTTTTTi.",
                ".iiiiiiiiiiiii.",
                "...ii.iyi.ii...",
                "...isiyyoisi...",
                "...isiywoisi...",
                "...isiyyoisi...",
                "...siyywooiS...",
                "...iiywyyooi...",
                "...iiiiiiiii...",
                "...is..i..Si...",
            ],
            ["watchers"] =
            [
                "......iii......",
                ".....iSSsi.....",
                "....iSSSssi....",
                "...iSSiiissi...",
                "...iSikkkisi...",
                "...iSkwkwksi...",
                "...iSikkkisi...",
                "..iSSSiiisssi..",
                "..iSSSSssSssi..",
                "..iSSSsSsSssi..",
                "..iSSSsSsSssi..",
                "..iiiiiiiiiii..",
            ],
            ["five-fires"] =
            [
                "......iri......",
                ".....irRri.....",
                ".....iRoRi.....",
                "....irRoyRi....",
                "....iRoyyRi....",
                "....iRyywRi....",
                "...iiiiiiiii...",
                "...isSSSSSsi...",
                "....isSSSsi....",
                ".y...isssi...y.",
                "iri.iisssii.iri",
                ".i..iiiiiii..i.",
            ],
            ["yesterday"] =
            [
                "......iii......",
                ".....i...i.....",
                ".....iiiii.....",
                "....iTTTTTi....",
                "....iiiiiii....",
                "....iyywyyi....",
                "....iywwwyi....",
                "....iyowoyi....",
                "....iyywyyi....",
                "....iiiiiii....",
                "....iTTTTTi....",
                "....iiiiiii....",
            ],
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
            ["glowcap-hollow"] =
            [
                "....iiiiiii....",
                "..iibBBBBBbii..",
                ".ibBBwwBBBBbbi.",
                "ibBBwBBBBwBBbbi",
                "ibBBBBBBBBBBbbi",
                "ibbBwBBBBBBbbbi",
                ".iiiiiiiiiiiii.",
                "....iSSwSi.....",
                "....iSSwSi..ii.",
                ".ii.iSSwSi.iBBi",
                "iBBiiSSwSiiiiii",
                "iiiiiSSwSiiiSi.",
                ".iS..iiii...ii.",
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
        // A clearing of the raven thieves has one of four shapes, and one picture.
        foreach (CampLayout layout in CampPlan.Layouts) pictures[layout.Name] = sites["raven-camp"];
        return pictures;
    }

    /// <summary>A clearing the raven thieves know and nobody lives in, on the map: its cold fireplace.</summary>
    public const string EmptyCamp = "camp-empty";

    /// <summary>What a place on the map is shown as: what it is, but for a clearing in which nobody was when the player was there last.</summary>
    public static string AsSeen(GameSession session, ChartPlace place) => CampPlan.Of(place.Name) >= 0 && session.Camps.At(place.X, place.Y) is not { Stage: > 0 } ? EmptyCamp : place.Name;
}
