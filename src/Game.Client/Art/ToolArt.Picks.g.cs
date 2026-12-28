// Written by tools/mockups/export_picks.py from the picks the owner saw on 28 December 2026 (tools/mockups/picks.py). Never edited by hand. ToolArt.cs is the hub.

namespace Game.Art;

public static partial class ToolArt
{
    static Pal CopperTones() => new() { { 'd', "#7a2f38" }, { 'm', "#b4512f" }, { 'l', "#ec8d4c" }, { 'w', "#ffe0a8" }, { 'p', "#1d3550" }, { 'r', "#2b7180" }, { 'o', "#4fb4a4" }, { 'y', "#b6f0cc" }, { 's', "#efe6d2" } };

    static readonly string[] CopperPickRows =
    [
        "................",
        ".....llllwww....",
        "...lllllllwww...",
        "..llllddm.......",
        "..llddmmr.......",
        ".llldmmpo.......",
        ".lldmmpr........",
        ".lldmpprr.......",
        ".llmro.prr......",
        ".wl.....pyy.....",
        ".ww......oyy....",
        ".ww.......orr...",
        "..w........plw..",
        "............mlw.",
        ".............ml.",
        "................",
    ];

    static Pal BronzeTones() => new() { { 'd', "#4d3024" }, { 'm', "#87592a" }, { 'l', "#c6963f" }, { 'w', "#f7e39c" }, { 'p', "#2c2038" }, { 'r', "#5a2f52" }, { 'o', "#94506a" }, { 'y', "#dd9a86" }, { 's', "#efe6d2" } };

    static readonly string[] BronzePickRows =
    [
        "................",
        "......lllwwww...",
        "....lllllllwww..",
        "...llllddm.ww...",
        "..lllddmmr......",
        ".llldmmmpo......",
        ".lldmmmpr.......",
        ".lldmmpprr......",
        "lllmro.prr......",
        "llw.....pyy.....",
        "lww......oyy....",
        "www.......orr...",
        ".w.........plw..",
        "............mlw.",
        ".............ml.",
        "................",
    ];

    static Pal IronTones() => new() { { 'd', "#333c57" }, { 'm', "#566c86" }, { 'l', "#94b0c2" }, { 'w', "#f4f4f4" }, { 'p', "#5d275d" }, { 'r', "#b13e53" }, { 'o', "#ef7d57" }, { 'y', "#ffcd75" }, { 's', "#efe6d2" } };

    static readonly string[] IronPickRows =
    [
        "................",
        ".lm..llllwwww...",
        ".mdlllllllww....",
        "..llllddm.......",
        "..llddmmro......",
        ".llldmmp........",
        ".lldmmpr........",
        ".lldmpprr.......",
        ".llmr..prr......",
        ".wl.o...pyy.....",
        ".ww......oyy....",
        ".ww.......orr...",
        ".w.........pmlw.",
        "............m.l.",
        "............dmm.",
        "................",
    ];
}
