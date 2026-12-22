// Written by tools/mockups/export_tools.py from the owner's own drawing of tools (docs/art/licensed/09-tools.png, read in
// tools/mockups/owner_tools.py). Never edited by hand. ToolArt.cs is the hub.

namespace Game.Art;

public static partial class ToolArt
{
    static Pal WoodTones() => new() { { 'd', "#6b3a2c" }, { 'm', "#9c6234" }, { 'l', "#d09a50" }, { 'w', "#f6dc98" }, { 'p', "#43262c" }, { 'r', "#744434" }, { 'o', "#9a6240" }, { 'y', "#c4935a" }, { 's', "#efe6d2" } };

    static Pal StoneTones() => new() { { 'd', "#413c5c" }, { 'm', "#67658a" }, { 'l', "#9395b4" }, { 'w', "#dcdde8" }, { 'p', "#40263a" }, { 'r', "#84463a" }, { 'o', "#b87a48" }, { 'y', "#e4cb92" }, { 's', "#efe6d2" } };

    static readonly string[] WoodSwordRows =
    [
        "................",
        "................",
        "...lww..........",
        "...mllw.........",
        "...mlllw........",
        "....mlllw.......",
        ".....mlllw.o....",
        "......mlllrr....",
        ".......mllr.....",
        "........rpyy....",
        ".......or.orr...",
        "...........plw..",
        "............ml..",
        "................",
        "................",
        "................",
    ];

    static readonly string[] StoneSwordRows =
    [
        "................",
        ".lwww...........",
        ".mllww..........",
        ".mlllwl.........",
        "..mllll.........",
        "..mmlllww..o....",
        "...mmlllll.ro...",
        "....lmlllw.rr...",
        ".....mmlllwpr...",
        "......mmllrr....",
        ".......mmprr....",
        ".....orrpppyy...",
        "......orr..orr..",
        "............plw.",
        ".............ml.",
        "................",
    ];

    static readonly string[] WoodPickRows =
    [
        "................",
        "......lllww.....",
        "....llllllww....",
        "...llldd........",
        "...lldmmo.......",
        "..lldmmp........",
        "..lldmprr.......",
        "..ll.o.prr......",
        "..wl....pyy.....",
        "..ww.....oyy....",
        "...w......orr...",
        "...........prr..",
        "............plw.",
        ".............ml.",
        "................",
        "................",
    ];

    static readonly string[] StonePickRows =
    [
        "................",
        "......llllww....",
        "...lllmlllww....",
        "..mlllddm.......",
        "..llddmmr.......",
        ".llldmmpo.......",
        ".lldmmpr........",
        ".lldmpprr.......",
        ".llmro.prr......",
        ".wl.....pyy.....",
        ".lw......oyy....",
        ".ww.......orr...",
        "..w........plw..",
        "............mlw.",
        ".............ml.",
        "................",
    ];

    static readonly string[] WoodBowRows =
    [
        "................",
        "................",
        ".......orrrml...",
        ".....orrppp.s...",
        "....yyrp...s....",
        "...oyyp...s.....",
        "...rrp...s......",
        "..orp...s.......",
        "..rp...s........",
        "..rp..s.........",
        "..rp.s..........",
        "..m.s...........",
        "..ls............",
        "................",
        "................",
        "................",
    ];
}
