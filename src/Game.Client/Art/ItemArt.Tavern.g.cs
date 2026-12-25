// What is bought, found and given at the tavern (decision 0146), as it lies in a slot of the bag. Written by tools/mockups/export_wares.py. Never edited by hand.
// ItemArt.cs is the hub.

#nullable enable

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ItemArt
{
    internal static PixelCanvas Coin() => Sprites.Sprite(
    [
        "................",
        "................",
        "................",
        ".....aaaab......",
        "...aaaaaaaabb...",
        "...aaaaaaaabbb..",
        "..aacccccaaadd..",
        "..acccccccaaddd.",
        ".aacceefeeeabdd.",
        ".aaccfffffeabdd.",
        ".caaceffffaabdd.",
        "..aaceffffaabdd.",
        "..aaaccccaaaddd.",
        "..eaaaaaaaaddd..",
        "...eaaaaaaddd...",
        "....eeccefdd....",
    ], new Pal { { 'a', "#fff098" }, { 'b', "#8a5228" }, { 'c', "#fcd35c" }, { 'd', "#5a2f2a" }, { 'e', "#e6ad3c" }, { 'f', "#bd7d2c" } });

    internal static PixelCanvas Lantern() => Sprites.Sprite(
    [
        ".....aa..bc.....",
        "......dddd......",
        ".....dbbddc.....",
        "....bbbbbddc....",
        "....bbbbbbdc....",
        "....bbbbbddc....",
        "....dbbbddde....",
        "....fagfffch....",
        "....gaiggfej....",
        "....aiiiggge....",
        "....aiiiggfe....",
        "....aggggffe....",
        "...ddaggfface...",
        "...addbbddace...",
        "....adbdddae....",
        ".....aaaace.....",
    ], new Pal { { 'a', "#62687e" }, { 'b', "#adb4c4" }, { 'c', "#44485e" }, { 'd', "#878ea2" }, { 'e', "#2f3044" }, { 'f', "#ffb13a" }, { 'g', "#ffd25e" }, { 'h', "#b1431e" }, { 'i', "#ffeb96" }, { 'j', "#d9661f" } });

    internal static PixelCanvas FryingPan() => Sprites.Sprite(
    [
        "...............a",
        "..............ba",
        "......cd.....bbe",
        "....cccccd..bbe.",
        "...ccdddccdbbe..",
        "..cdddddddbbe...",
        ".ccddddddfag....",
        ".ccddddddfhhh...",
        ".cddddddddddh...",
        ".cdddddddddch...",
        ".ccdddddddcch...",
        ".dcddddddccc....",
        "..ccddddccch....",
        "..fccccccch.....",
        "...fccccch......",
        ".....hfh........",
    ], new Pal { { 'a', "#ca9252" }, { 'b', "#e6b872" }, { 'c', "#d0d6e0" }, { 'd', "#adb4c4" }, { 'e', "#825034" }, { 'f', "#878ea2" }, { 'g', "#a87040" }, { 'h', "#62687e" } });

    internal static PixelCanvas Cheese() => Sprites.Sprite(
    [
        "................",
        "................",
        "................",
        "................",
        "................",
        "....aaaabbab....",
        "...aaaaaabaab...",
        "..caaaaaaaabbd..",
        "..aaaeebbccccd..",
        "..faaeeccccccd..",
        "..ffaaadcccccd..",
        "..ffffaddccccg..",
        "..fffffdddddg...",
        "..fffffddh......",
        "..cffffd........",
        "...ccccd........",
    ], new Pal { { 'a', "#ffec98" }, { 'b', "#fbd968" }, { 'c', "#da4c44" }, { 'd', "#b33440" }, { 'e', "#f3bf42" }, { 'f', "#f06f54" }, { 'g', "#86243c" }, { 'h', "#5b1b38" } });

    internal static PixelCanvas RedPepper() => Sprites.Sprite(
    [
        "....aa..........",
        ".....ab.........",
        "....acaade......",
        "....accadde.....",
        ".....aadddfe....",
        ".....ggdddffg...",
        "......ggddffg...",
        ".......gffffg...",
        "........fffeg...",
        "........gffeg...",
        ".........ffeg...",
        ".........feeh...",
        ".........feh....",
        ".........hh.....",
        ".........h......",
        "................",
    ], new Pal { { 'a', "#8fb263" }, { 'b', "#6b9450" }, { 'c', "#b8cf80" }, { 'd', "#fb9a72" }, { 'e', "#da4c44" }, { 'f', "#f06f54" }, { 'g', "#b33440" }, { 'h', "#86243c" } });

    internal static PixelCanvas PlumJug() => Sprites.Sprite(
    [
        "................",
        "................",
        ".......ab.......",
        "......ccad......",
        ".....eaaabf.....",
        ".....ggbbhhhgg..",
        "....gggggeeegee.",
        "...iiiiggeeef.eh",
        "...iiiiigggef.eh",
        "...giiiiiggef.ef",
        "...giiiijeeehhf.",
        "...gggkklhhhhm..",
        "...ggekknhhhh...",
        "...hgennnhhhm...",
        "....henoohhm....",
        ".....ffmffm.....",
    ], new Pal { { 'a', "#e6b872" }, { 'b', "#ca9252" }, { 'c', "#f8dca4" }, { 'd', "#a87040" }, { 'e', "#c87a4e" }, { 'f', "#74393a" }, { 'g', "#e6a268" }, { 'h', "#a0553f" }, { 'i', "#f8cc92" }, { 'j', "#b8cf80" }, { 'k', "#d0aedc" }, { 'l', "#8fb263" }, { 'm', "#4a2430" }, { 'n', "#b086c2" }, { 'o', "#8e62a4" } });

    internal static PixelCanvas GlowRing() => Sprites.Sprite(
    [
        "................",
        "................",
        ".......ab.......",
        "......aaac......",
        ".....daabbe.....",
        "....fdbbbcge....",
        "....ddhiihgg....",
        "...fde....ejg...",
        "...dj......jg...",
        "...dj......dg...",
        "...jdg....fde...",
        "....dd....dd....",
        "....gddfffde....",
        ".....gjjjje.....",
        "................",
        "................",
    ], new Pal { { 'a', "#d2f5e0" }, { 'b', "#a2e2c8" }, { 'c', "#6fc8b2" }, { 'd', "#fcd35c" }, { 'e', "#8a5228" }, { 'f', "#fff098" }, { 'g', "#bd7d2c" }, { 'h', "#5a2f2a" }, { 'i', "#44a598" }, { 'j', "#e6ad3c" } });

    internal static PixelCanvas OldBoot() => Sprites.Sprite(
    [
        "....abbcde......",
        "....fbbcde......",
        "....ffffae......",
        "....dfaaag......",
        "....dcdhhi......",
        "....dcddhi......",
        "....dcddhi......",
        "....dcaaag......",
        "....dcdhhg......",
        "....dcaaag......",
        "....hcddhhccd...",
        ".....ddddccbbd..",
        ".....dccccbbbdh.",
        ".....hhccccccdi.",
        "......hhhhhddi..",
        "...........ig...",
    ], new Pal { { 'a', "#f2e4c6" }, { 'b', "#e6b872" }, { 'c', "#ca9252" }, { 'd', "#a87040" }, { 'e', "#e0cbab" }, { 'f', "#fdf4de" }, { 'g', "#3a2028" }, { 'h', "#825034" }, { 'i', "#5c332c" } });

    internal static PixelCanvas WoolBall() => Sprites.Sprite(
    [
        "................",
        ".aa..........bc.",
        "..ca........bc..",
        "...cc......bc...",
        ".....adeedba....",
        "....deeeeeff....",
        "...ddggegeddh...",
        "...eggeegeddf...",
        "...eegegeeeif...",
        "..feeeggeeeiij..",
        "...eeeeeeeiii...",
        "...eeeedeiiii...",
        "...ieeeddiijj...",
        "....ffddiiij....",
        ".....fiiiij.....",
        "......hhhj......",
    ], new Pal { { 'a', "#ca9252" }, { 'b', "#e6b872" }, { 'c', "#a87040" }, { 'd', "#f06f54" }, { 'e', "#fb9a72" }, { 'f', "#b33440" }, { 'g', "#ffcaa0" }, { 'h', "#86243c" }, { 'i', "#da4c44" }, { 'j', "#5b1b38" } });

    internal static PixelCanvas MusicBox() => Sprites.Sprite(
    [
        "................",
        ".......ab.......",
        ".......ac.......",
        ".......ac.......",
        "...dedaabfggf...",
        "..deeghabigggf..",
        "..deejjhhkgddf..",
        "..deejjhhkeedf.l",
        "..deeeeeeeeedgml",
        "..gddddddddddgnn",
        "...ggggggggggonn",
        "...ffffffffffooo",
        "...fffffffffp...",
        "...fffffffffp...",
        "...fffffffffp...",
        "...pppppppppq...",
    ], new Pal { { 'a', "#f4eeec" }, { 'b', "#e4dde2" }, { 'c', "#c9c2d0" }, { 'd', "#e6b872" }, { 'e', "#f8dca4" }, { 'f', "#a87040" }, { 'g', "#ca9252" }, { 'h', "#fb9a72" }, { 'i', "#da4c44" }, { 'j', "#ffcaa0" }, { 'k', "#f06f54" }, { 'l', "#e6ad3c" }, { 'm', "#fcd35c" }, { 'n', "#bd7d2c" }, { 'o', "#5a2f2a" }, { 'p', "#825034" }, { 'q', "#5c332c" } });

    internal static PixelCanvas RavenCloak() => Sprites.Sprite(
    [
        "................",
        "......aaab......",
        "....caaaaaad....",
        "...efaabbabgf...",
        "..eebaaaabbhfd..",
        ".eeebbaabbbheed.",
        ".eeeibbjjibklmd.",
        ".ennenoppphmlmq.",
        "ecnnennpppemmprg",
        "ccneenejppecdrrg",
        ".nneneejpjecfrq.",
        ".nnsneejjneckcq.",
        ".iekeecjjeechcq.",
        ".iiieeoppocchhs.",
        ".bbbbojppoohhhs.",
        ".bibbkjjjokkhhs.",
    ], new Pal { { 'a', "#7c74ae" }, { 'b', "#5d5494" }, { 'c', "#546a90" }, { 'd', "#3a4268" }, { 'e', "#6484a2" }, { 'f', "#445480" }, { 'g', "#33385a" }, { 'h', "#433b6c" }, { 'i', "#4e467e" }, { 'j', "#432e50" }, { 'k', "#3a335c" }, { 'l', "#ffffff" }, { 'm', "#fffaf4" }, { 'n', "#8caabe" }, { 'o', "#3c2a48" }, { 'p', "#4c3458" }, { 'q', "#e4dde2" }, { 'r', "#f4eeec" }, { 's', "#35304f" } });

    internal static PixelCanvas MoleDie() => Sprites.Sprite(
    [
        "................",
        "...aaaaaaaaaa...",
        "..abbbccccbbba..",
        ".abbbcddccccbba.",
        ".abbcddccccccba.",
        ".abccecccceccba.",
        ".abcccfggfcccba.",
        ".abfcffffffcfba.",
        ".abbfbfccfbfbba.",
        ".haaaaaaaaaaaah.",
        ".hiiijjiiijjiik.",
        ".hiiiiiijjiiiik.",
        ".hiiijjiiijjiik.",
        ".hkkkkkkkkkkkkl.",
        "..klllllllllll..",
        "................",
    ], new Pal { { 'a', "#fdf5e2" }, { 'b', "#f3e5ca" }, { 'c', "#54455f" }, { 'd', "#7a6886" }, { 'e', "#1f1626" }, { 'f', "#ee8f9c" }, { 'g', "#ffd8d8" }, { 'h', "#e0ccb0" }, { 'i', "#c4ad98" }, { 'j', "#2c2036" }, { 'k', "#a08a80" }, { 'l', "#7d6a6c" } });

    /// <summary>The same as large as a card shows them, or null for what has no such picture.</summary>
    internal static PixelCanvas? Large(ushort item) => item switch
    {
        Items.Coin => PackedPicture.Of("7dTBUcQwDAXQSIqkVnYyzNAAVXBkaIUGqIAmtgSq4EIFnClgZxZZtpM4VjZw558yyct37CTW6/fb5eP56/xwvXy+v9y9Pp6e7qdpmIb//D3gQaRDN+aYZsuhy9YkkYSwtqX4gQgxSwyxxq2IcE/B+7ClEFEohbDEpKoa1Q2E1uWoWm0gIZQiuh0bIqm/lF0prMZGotWkNqVYnjL1EhLPq2Cn21LMg1MJ+4ukLGUjUyUWxHYl3WCn0uI3Eqrk9FLEpR055VCaYu91z7QnwT+J/AgiscQqfSZF8i2JXCL5Huzmzmk9/f+p0CT6hHakl4onzTBY+WH5knKlDVz+Ee1kKYX5kw9fZh6+zxjIgSGgMzySYWXdZlqIQaWVMjTPOmbYVzqF1RayDytd9qUCVfuNKVFYdifNiXc7kfrX4R6Zo74T6aG7nR8="u8),
        Items.Lantern => PackedPicture.Of("jdQ7TsNAEAZg7+wr6/gM0FClgZqWFJwiBQXiFLRIFJQ5AD1FJI7AARAFEh09DTcwsxmvX/hfe6pE/jTrGc9O9fL6dnN3//D0vL3evX9+n19s68Pl4eqk/tj9Pp593Z7WP/tNsSmGoRS1PzUVmVguKT43RKawSpucLHQMImutcllIpBUHQ62dm8moJDQZg2lSEfIrEMwqht/wKMViaa3IZNHZ1nZSqJvupV0sF+Y0E6eD8vWwomOjDDpd9RsauwSaTz0lEPUzfSPdSjhNfpxzBWAIzjkekSYn/ynXQFZE3vsyRV5WIQTfREYGlhwJO7dGUmBnmc7Jxhoky/9yBe/bWOKbGTo4J9uIFUFJPelFOnDZeSQG0ACq4oj3YImkjmtjLCf3CA8nL5glkieeS1IqyTjyQGqR/VFGslt06W5OSzOEmZyStAv4miNKUhD+nEOZ29+UMGWXd1MZOvcP"u8),
        Items.FryingPan => PackedPicture.Of("vdStTgQxEAfwfux1rtdtnwFJLiSQgEIhTiAJmiBQSMIDIDA4BI9AEBgcggdAoVAoBAqNQJyk2+5lt53ZvSr+cvO7me5tZ9z3y+XjxcHb3fHy8+H6aO/94+vp+fVkd+vm9n5/Y/Pnd7m9szg7v1ocns7ZnBWGc1EKuSyDVVUmG1gkAyw5Z4R8kj1WTQC3ltMpYirFFFRpdCmMZccgQI+2UCIIq7SyinA2w1Br3dkIhRAJNBn0FDgBg0yc/9UwhAR6yTFsZA6D9LDOoMl7+1gphXC5DKeELEJMnNV2XfNQ1QdLAjYH0olsjwl0ymR3pdZKk0ow4Y0K5NC/FCTYEqkISbcPFRIJdNFQEhz68AoVjTcsH3LTG41eSZWVZJqgcZQcQ5vDGJXYOFgOSd3NcH82ocZbSiscDwlJ0AHImLWZI3u31CbOjaxUa7vbXtfj69euUrP/yR8="u8),
        Items.Cheese => PackedPicture.Of("7dOxDcIwEAVQx7lznBloqSJKCgoKhCgp6ViAji2YgY4hGIA5QGIDCiRKCogTktxd7CQD8Btb8tPZJ+vSz+P4vu5el+VtvTpPF8/95n6aHMbz7WiWqUz9849LVEUPY3HchSGKiCxthD1Q60q2qaHQUa1/WzBdkAWAyYBytYE+wJj6QDANwGVxuWsjSbgCKeuOC0mZlKaRMVN+6WrlEmS4bJpH7JJApO2TjW0VZZJSK2lbVhaRW58sNQoaksagoGEJSGy+2l6JwFVIWmtTz2RI6VUemabB6RWyY85xsFQ4WCoYLCntkcr/eyRf"u8),
        Items.RedPepper => PackedPicture.Of("zdShUkMxEAXQTfKS0Lz8ARZVjUBUVHRQFQhcZWUFMwwfgKqtQaHQyGL6DRg8ConEI2CTNm0qklwcV5+52c1k4lfr+ebtfvFwNb27/Lq5fp9Ovh9vPz6ff16fXs7Hy7PR7PRiSEM6REiOIiSKpcBoJzgdRKPsOgyGKG3qUMYEaq01bRksS13pVfKEc5AVKmWEUgysrbeqNOdWMnXV+xTKpmjdl2ivODaTpky1tkeyTF1Gddi/OGqgCTck7aWOKR9Pzu1oU0aaXG2lNCok6Ug6rNQ0JOWyfryDJeXSE1LarCQy2EJJBghJE6UHO00L7uf0TQlX7uZ0HvjM/igRSM2nmUuokWWPNfIbQeG/yy8="u8),
        Items.PlumJug => PackedPicture.Of("1dSvT8NAFAfwbu3dvb1u69ruT0BNITBgQCEQhJDwD4BBIAhBoQghSEj2FxAyQRCEoNAEQQgJKNQEakFMIOfgfq3cdbt2lq9a1k/e6+vLXfulu3m9vzJ4OBj1e89H62tz84Or3cPFpZONhcut5dFr92f49Pl18/B2fHG/M/z4fr/t3509nm/39lZPO17H+8+pVGdzfhD4/iw2EJmF+lqWv0GgUi5JkNWkhZAZEqBYVnyRSqVWK5GcilSrNUQuQx7mkNxWhSOEALBQhUzOw3S4I7zoWDLigkxCRC71H5hrnT3QEuXPCala/XWXWMwvPeahbbmkik6VGZacqgEMKWG9Xp+oDGpUW9YNGZrSGom4JFWrs2XokCy0JAmnjgQAREgwpDF8o9EkCqKUjEFuk7pgg8umdOLbI7GgsXPGmjwR6oUCIrXgWGKrFcdRFAHq8PbWORlLCeMkzSBC7jyhkiQWME4Mmpf6PWMVU1KvQCZcpk6JmUySYqloopNm3anrXI5hJqedYMq/FElTwdK0XVBSUoLKtVVJ6rqbANROAEqgRzOjt+i+7sAKLbwXgW9PZWKLvw=="u8),
        Items.GlowRing => PackedPicture.Of("5dQxTsMwFAbg2HGe/Z5DLsGCIqRegJETMFaIK3ACYOcEnZEYWdjZO8PCiBiYWehUKfilbWgd2/XA1n9JZH36Y8VPbl5/Ph4+54tucT1/Pn+cLd8u7y9Ouu/Zy83p19PZ5O52OmmPp1fd8r0t2uIgIoSQWa4sS2dVFmQqq3+TGyikqjIkw30SxDosdQIaIweoKsQENCClYz3USBiHBpRcQ1dJpOOVoKtKuVhbs6QEdC/W2iP30CwxKrcXuBRTlUNipSy95agEypfalxCSMJaULwEgJGEkIS5x/Jmw9AtMWPabQv8PU11klLIMDhOXAqWOd6d0sKZp/InZOpIVNX0YUnCXG2r+Eh15j44PYpfi6vv9Nur01cCD7upI6/2XnUaX+hCu/18="u8),
        Items.OldBoot => PackedPicture.Of("zZQxTgQxDEUTe5wNjA9BiVZ0UFFxBERFQU2JEBcA7RGg4QgrcQFqCgq4A6JAHADRIhEnm2FGJDGIht+t9Mbe7/8V/nh/enu5f7g8eL09W57uPT/e3C2vFvs7J4fH1+cXuxubR9tbczM3I1kAxK5DRAJrnanKBrITBZLCj5lOCqqQFjCB6DXSWhTF5RqZBQBrVdJNQFcHjQEYgU3Sh5UQFzvn1hugIfLORczN+r5Jynk8z3pm9ipJYXCUSg7svyYpKRyA2yRJPkKyRmJMKWaqXj4MjDC4H5CyvXftmX7kqO3dUzIkjlQyG7LadsyGAHRSxC44aqG8qh1JP6NYKWiuqMdUhPL6fCgRYnpRqGR+IGVYl98eX/6jAR5h6ZXiSkOn4O/I6vpv2wvZfpEDLSa5dPxof8KHkVzMaXTOFUjlYsUgaSKuhRrKwczDFyH9Zq/kC07SuL/oEw=="u8),
        Items.WoolBall => PackedPicture.Of("ldUtUsNAFAfwbHbz3n7dAIuqrkAgKpAIhsFxCJgeAcEBKlEIBB7DGXoEBo1GMoOAbN4m2e1+EJ5pJ/n1//Yrqf16f9rvLj9et8+3m7uL9dv52efN1ct68/2wvT8+/dk/Xh+drJpV879i7WLJ63S+3fIqZUFPUaOMCdEsoQ52zQLKehlfKVDGuu7wWk9Tm4MBBUCoQaIc0JcsQ5+qfKFknHelpdNt25pRci5EwQH0wJA0CrEV2ualQ2aSCqGvLEQzFEHjQhFB56CKpKIVyNFQ+kiVlUggau7GqnVNmkn2c0qkmiV9UGQqUc00lmCTJRoH6JPdb3MSIhnCRKp5MrGUBZn0TiUG20PTKcqJHsBDKQcaQXRPCcjk5LmnguiwORSJfWSyRzACpC8AvnkiJc40hDI99hjSGcr0fMqQ1iIddXOgk16Frj+MttLblbUU5aUsRro3A92vt/ZUy6msrf87aCr7l6Px6kWsXL8="u8),
        Items.MusicBox => PackedPicture.Of("E//y7s3/X1+e3H108tCFpXO3/Liz5NmOohUFDqcmBX3ID9ls4tAUYPJ7VtH/Uwtu+bj8/zDjz+WYZ2tt9tbqdAVpROlrxRjrWCloaDFoMVAGGIlUxwQEzNRVCVLIyMxChEpmsEpWovzDyMhMnDtBColTyQICRFoOVEmMOxmZQNbjVskGA+wgrwNDiYMTBjiwq2RnBANmFhaCKrnACplZuHk4ODjwqGTn5eXj4+Xl5eLiByrFZyZQHUwlPzdYJTs7JzaVnHxQlUClXPwcQGXsOFSCjYQp5eeHasdqOx9cKdBQNnwq2ZDMZENSKSAgiBHyUIW8cIVQlQJC6CoxAVSlMHEqBQWFqKkSHJ5CgkIiUJXsuAEPSCXcSAZO3ACkUhihkgMn4OERERYmSiWHqDBYJcydHJz4VQoLixJWySMqAgSiDIRViqGmkFGVxKjkwR2b4mhFGA8uIEZ6LQUA"u8),
        Items.RavenCloak => PackedPicture.Of("vdStbxRBFADwezs3b2dmZ3dvv7r9G04QkkJCShUlpIIA4kRDwBBEQwgKSQgCiUCgKwgKwZ+AQEEwaBIQBElQVRh4bz62e+UuVPHUXeZ372tvdvPu05ePHr65vXjx6vDjs9dvF/eev//89fLiybUrj7e3bm1duLl78f72pYPzZ6/vnrnxm+LX0dVz+0c/f+zv3NmZ7x3sPfj+5duHd5/mk/nkvwRAkiTiFDDhmE6nSSIB1iEJAbIkCoirYZoCcmERs4o1kqDr0Euy9BnVBFdACYpOtfaQvVBK/d2slFIl3J12OTmzECbLAPAkRBSCJ5kKF6y1NSRBnciY5yLQaahPUmcZ4lgCyYxcpFM/mtbakszzJUiSFxO27jNaqy1NmudqpYyVXViWUqnjJhExFRH5urQDTstJVKTIkaZpwaUTW7owwsliNqsqFTtF6WBaFNSAtTUHS6FhxlFVTRa7dFICn9qybtuWqNVaDtInBQkupUSjqamubjeY0tyyirLPXW164F4WkgYFkhtkS/pZ5WHf9ypzxZ2UUMggPSUJFUVbs8xdcZbSSQpA6rMNsiHY1uVm7iRBloAmyLLmoVrNJ03T12XTBKlCcZcTnHTzW7oeed/TQF7Sf8VLNzmldJJoSR/pLG94SywV+sm9DCl59zypUogsM559kk1YUpvWpVRlhPylQF5A0/uHJF1K9G1iV4+lAV5A009GMg5UjiUaQ/0M0lcNctxmkNBEqb2EVVIZ5K0GKehnlBKWRwfw0tCuBkkX2xhr/dmSVFYbjsIX538lhfBnI4ks6YawjZKvjWsiLqmuO/eELF+7sXQvDcFn9RAMjV6SyfB6UV15LMtOGeuv8iCTIBOzLPnVsFoK+w+pTyHDmtbK+MoJkLNqvwDTdeUQXWesDw//AA=="u8),
        Items.MoleDie => PackedPicture.Of("4/789NTfr48enNkQ4hpfldEmL6b2rn/O/xs3jqydYaphv6CrQYtBi2EUDDXAiALwKGRiQlHJTD2VLCBAjEoWVlaoWgIqYQqJUMnCxgLGhFSCTGPnYAcbSlAlOwgQVsnIzs7Iws4CogiqBAcTmMankpHYkEdTyIlbJTMqwKeSExVQRyUXFxdUFYhFb9uJVclJE5UofufGkzm5UcBoqUZLAAA="u8),
        _ => null,
    };
}
