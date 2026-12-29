// The map's pictures of the sites (decision 0213; MapArt.cs is the hub, and says what they are): one for each, drawn in the same ink and the same few colours.

namespace Game.Art;

public static partial class MapArt
{
    // (A function, since tables kept in two files of one class are made in no set order.)
    static Dictionary<string, string[]> WithTheSites(Dictionary<string, string[]> pictures)
    {
        var sites = new Dictionary<string, string[]>
        {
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
                "innnnnkkknnnnni",
                "innkkkkkkkkknni",
                "inkkkBBkkkkkkni",
                "inkkBwwBNNkkkni",
                "inkkkBBNNNNNkni",
                "innkkkkkNNkkkni",
                ".innkkkkkkkknni",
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
        };
        foreach ((string name, string[] rows) in sites) pictures[name] = rows;
        return pictures;
    }
}
