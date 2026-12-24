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
        ".......aa.......",
        ".....aaabba.....",
        "....aaaaabac....",
        "....bbaaaaad....",
        "....bbbbbadd....",
        "....caabbddd....",
        "...ccaaeedffg...",
        "...caaaehdddg...",
        "...caaaacccdg...",
        "..daaaacccdddi..",
        "..dccaaaaccffi..",
        "..aaaaacccdddi..",
        ".caaaaaaaccdffg.",
        ".caaaaacccddddg.",
        ".faaaaaaaccdddg.",
        ".facccddddddddi.",
    ], new Pal { { 'a', "#86a4ba" }, { 'b', "#c4d8dc" }, { 'c', "#5c7698" }, { 'd', "#44547c" }, { 'e', "#f4eeec" }, { 'f', "#353c64" }, { 'g', "#2b2c4c" }, { 'h', "#e4dde2" }, { 'i', "#242242" } });

    /// <summary>The same as large as a card shows them, or null for what has no such picture.</summary>
    internal static PixelCanvas? Large(ushort item) => item switch
    {
        Items.Coin => Unpacked("7dTBUcQwDAXQSIqkVnYyzNAAVXBkaIUGqIAmtgSq4EIFnClgZxZZtpM4VjZw558yyct37CTW6/fb5eP56/xwvXy+v9y9Pp6e7qdpGv7z54AHkQ7dmGOaLYcuW5NEEsLaluIHIsQsMcQatyLCPQXvw5ZCRKEUwhKTqmpUNxBal6NqtYGEUIrodmyIpP5SdqWwGhuJVpPalGJ5ytRLSDyvgp1uSzEPTiXsL5KylI1MlVgQ25V0g51Ki99IqJLTSxGXduSUQ2mKvdc9054E/yTyI4jEEqv0mRTJtyRyieR7sJs7p/X0/6dCk+gT2pFeKp40w2Dlh+VLypU2cPlHtJOlFOZPPnyZefg+YyAHhoDO8EiGlXWbaSEGlVbK0DzrmGFf6RRWW8g+rHTZlwpU7TemRGHZnTQn3u1E6l+He2SO+k6kh+52fgA="u8),
        Items.Lantern => Unpacked("jdQ7TsNAEAZg78w+so7PAA1VGqhpScEpUlAgTkGLREGZA9BTROIIHABRINHR03ADM5v1+oX/tadK5E+znvHsVC+vbzd39w9Pz9vr3fvn9/nFtj5cHq5O6o/d7+PZ1+1p/bPfbIpBKEXtT6YiE8slheeaSBdGsc7JgkMQGWOUzUIiVhICma2dyahiMGmNaVIByisQzBqNvOFRRoulMVEmi842ppOR2ulemsVyYU49cToon4cVHRul0emq39DQJdB86qkIUT/TN+JWwmly45wrAL231sqINDnlT7kGsiJyzpUp8rLy3rsmMtKLlEjY2jWSEXZW6JxsrEay/C9X8L6NJb6ZvoNzso1QEZTUky5KCy67jMQAakBVGPEeLJHksDbGcnKPyHDKglkiZeKlJKWSDCMPJEfZH2Uku0WX7ua01EOYyRmTdgFfc0QpFoQ/51Dm9jclTNnl3VSGzv0D"u8),
        Items.FryingPan => Unpacked("vdStTgQxEAfwfux1rtdtnwFJLiSQgEIhTiAJmiBQSMIDIDA4BI9AEBgcggdAoVAoBAqNQJyk2+5lt53ZvSr+cvO7me5tZ9z3y+XjxcHb3fHy8+H6aO/94+vp+fVkd+vm9n5/Y/Pnd7m9szg7v1ocns7nrCyci1LIZRmsqjLZwCIZYMk5I+ST7LFqAri1nE4RUymmoEqjS2EsOwYBerSFEkFYpZVVhLMZhlrrzkYohEigyaCnwAkYZOL8r4YhJNBLjmEjcxikh3UGTd7bx0ophMtlOCVkEWLirLbrmoeqPlgSsDmQTmR7TKBTJrsrtVaaVIIJb1Qgh/6lIMGWSEVIun2okEigi4aS4NCHV6hovGH5kJveaPRKqqwk0wSNo+QY2hzGqMTGwXJI6m6G+7MJNd5SWuF4SEiCDkDGrM0c2bulNnFuZKVa2932uh5fv3aVmv1P/gA="u8),
        Items.Cheese => Unpacked("7dOxDcIwEAXQxLlznBloqSJKCgoKhCgp6ViAji2YgY4hGIA5QGIDCiRKCogTktxd7MQD8Btb8tPZJ+uyz+P4vu5el+VtvTpPF8/95n6aHMbz7WiW59E//xSJ66gwliR9GOKYyMrGOACVqmWXagotVeq3Bd0HWQCY9ChbG+gDtG4OBFMAXJaX2zbSlCuQsum4lJRJqVuZMOWWtlYhQYbLtnnEPglEmiHZ2k5RJik1knZlbRG5dclKo6A+qTUK6peAxBarGZQIXPmkMSZzTIaUTuWQWeadXiF75hyDZYTBMoJgSemAjNy/R/IF"u8),
        Items.RedPepper => Unpacked("zdShUkMxEAXQTfKSQF7+AIuqrqhAIBhUBQKHrEQww/ABVbU1VVXVSDB8AwaPQiLxCNikzSMVSS6uV5+52c1k4pdPs5e3+e3qavpw+XV3/T69+F7ff3w+/rxunsfni9Ozm5PJaERDhOQoQqJYCox2gtNBNMquw2CI0qYOZUyg1lrTlsGy1JVeJY84f7JCpYxQimNr660qzbmVTF31PoWyKVr3Jdorjs2kKVOt7Z4sU5dRHfYvjhpowg1Jg9Qx5ePJuR1tykiTq62URoUk7UmHlZqGpFzWj3ewpFx6QkqblUQGWyjJACFpovRgp2nBYU7flHDlbk7ngc/snxKB1HyauYQaWfZYI78RFB5cfgE="u8),
        Items.PlumJug => Unpacked("1dSvT8NAFAfwre3dvb1u69ruT0BNITBgQCEQhJDwD4BBIAhBoQghSEj2FxAyQRCEoNAEQQgJKNQEakFMIOfgfq3cdbt2lq9a1k/e6+vLXfulu3m9vzJ4OBj1e89H62tz84Or3cPFpZONhcut5dFr92f49Pl18/B2fHG/M/z4fr/t3509nm/39lZPO53KP07Vm835QeD7s9hAZBbqa1n+BoFKuSRBVpMWQmZIgGJZ9UWq1VqtRHIq4nk1RC5DHuaQ3HrCEUIAWKhCJudhOtwRXnQsGXFBJiEil/oPzLXOHmiJ8ueEVK3+ukss5pce89C2XFJFp8oMS07VAIaUsF6vT1QGNaot64YMTWmNRFySqtXZMnRIFlqShFNHAgAiJBjSGL7RaBIFUUrGILdJXbDBZVM68e2RWNDYOWNNngj1QgGRWnAssdWK4yiKAHV4e+ucjKWEcZJmECF3nlBJEgsYJwbNS/2esYopaaVAJlymTomZTJJiqWiik2bdqetcjmEmp51gyr8USVPB0rRdUFJSgsq1VUnqupsA1E4ASmCFZkZv0X3dgRVaeC8C357KxBZ/AQ=="u8),
        Items.GlowRing => Unpacked("5dQxTsMwFAbg2nGe/Z5DLsFSRUi9ACMnYKwQV+AEwM4JOiMxsnRn7wwLI2JgZqFTpeCXtqF1bNcDW/8lkfXpjxU/uX79+Xj8XCzb5c1ifvE0W71dPVyO2+/Zy+3Z1/P55P5uOmlOp9ft6r1pRscQIYTMckVROKuyIFNZ/pvcQiFVmSEZHpIgNmGpE9AY2UNVIiagASkd66BGwjg0oOQGukoiHa8EXZbKxdqKJSWge7HWnriHZolRubvApZiq7BMrZektRyVQvtS+hJCEoaR8CQAhCQMJcYnDz4SlX2DCstsU+n+YqlFGKcvgMHEpUOp490p7a+ran5idI1lT04UhBXe5peYv0ZH36PAg9imuv99to0pfDTzoro60PnzZaXSpjuH6/wU="u8),
        Items.OldBoot => Unpacked("zZQxTgQxDEUn9jgbGB+CEq3ooKLiCIiKgpoSIS4A4gjQcISVuAA1BQXcAVEgDoBokbCTzeyMyMQgGn630ht7v/9X+PPj+f314fHq4O3ubHG69/J0e7+4vtzfOTk8vjm/2N3YPNrems+blRwAYtsiIoFzvpmUE7JVCUnyY2aTihqkA0wgBot0DlVxuUVmAcDaJOlHoJ8GmwZgAFbJICshLvber1fAhih4HzE/67oqqecJPOuYOZgkyeAok+zZf01SkhyA6yRpPkqyRWJMKWZqXl4GRhj8D0jd3vn6zDBwVPceKBlSRyaZDTlrO2ZDADapYi+Oaigva0fazyg2CporGjAVobw+H0qFmF4UKpnvSR3W5rcnlP+owAMsvVI80dAx+Dtycv237YVsV2RPq0kuHT/aH/Eykos5Dc65BKlcrBgkjcRToUo5mLn/QtKv9kq/4CSL+4u+AA=="u8),
        Items.WoolBall => Unpacked("ldUtUsNAFAfwbnbz3n7dAIuqrkAgKpAIhsFxCJgeAcEBKlEIBB7DGXoEBo1GMoOAbN4m2c1+EJ5pJ/n1//Yrqf16fzrsLz9ed8+327uLzdv52efN1ctm+/2wuz8+/Tk8Xh+drNerfxVrFktep9PthlcpC3qKGmVMiNUS6mC7WkBZJ+MrBcpY286vdTS1ORhQAIQaJMoBfcky9KnKF0rGeVtaOt00jRkk50IUHEAHDEmjEBuhbV46ZEapELrKQjR9ETQuFBF0DqpIKlqBHA2lj1RZiQSi5m6sWtekGWU3p0SqSdIHRaYS1URjCTZZomGAPtn9NichkiFMpJomE0tZkEnvVGKwPTSdohzpDM6l7GkE0T0lIJOT554Kov3mUCR2kckewQCQvgD45omUONEQyvTYY0gnKNPzKUNai3TUzYFOehW6/jDYSm9X1lKUl7IY6d4MdL/e2lMtx7K2/u+gqexfjsarF7Fy/QI="u8),
        Items.MusicBox => Unpacked("E//y7s3/X1+e3H108tCFpXO3/Liz5NmOohUFDqcmBX3ID9ls4tAUYPJ7VtH/Uwtu+bj8/zDjz+WYZ2tt9tbqdAVpROlrxRjrWCloaGkxUAQYiVTHBATM1FUJUsjIzEKESmawSlai/MPIyEycO0EKiVPJAgJEWg5USYw7GZlA1uNWyQYD7CCvA0OJgxMGOLCrZGcEA2YWFoIqucAKmVm4eTg4OPCoZOfl5ePj5eXl4uIHKsVnJlAdTCU/N1glOzsnNpWcfFCVQKVc/BxAZew4VIKNhCnl54dqx2o7H1wp0FA2fCrZkMxkQ1IpICCIEfJQhbxwhVCVAkLoKjEBVKUwcSoFBYWoqRIcnkKCQiJQley4AQ9IJdxIBk7cAKRSGKGSAyfg4RERFiZKJYeoMFglzJ0cnPhVCguLElbJIyoCBKIMhFWKoaaQUZXEqOTBHZviaEUYDy4gRnotBQA="u8),
        Items.RavenCloak => Unpacked("jZQtTgRBEIWprerp/bkFQS1YHIogkUgkZ0ChOQMH4BRIgsEhEWAIkqBWYaD+Zrt7umeWSiAh8/Hq1auaWd3ePzy9vl1e351d3ByfXB3snx4enf/+bDbfX5/vH8+PL+v1Xl0wm8He7mLMCv7JSeEU6LUT5ZYFCzRBImYswCiYk8zCmKjIDMgwMXjWHgDDZESZzTGSZkUxiN0ISUNwnKSMYzDG2AY5FHMIyjEYQjdCApHNw1wIMVKTtHiI0CpwEYVWf36qG8L5fL5YLAUT2diSFCkmF1xLJg2s0bQbBVcsSVKxcoo+NesuGVSXUtVMPAj0ecsPyWhGdhUplW5Z/hKrVaRkzzBdvZDUJvWxQ2AOsDaaduPaqqhOQzk99SFZprIrBznQrjFQejNMWaMv2qMOBDgEdVHF7nubVuRn4uHnZEAqYrTMqd9S1p+SRZnYd+T/kN8zkN3R0KYuKSrp/bcfjgr19r1TaZly9yzJs/eRQvR7o1Jpy7gq94/+WuBWMN8RqdMBKR+5fEO9vBy0/naS/IYbpGXmPv3TkUi0eQTpSb+SQFDeur0c2R7SOeU7R5dVxuMqvgo8pN95ZgCpi3xPlvsf"u8),
        _ => null,
    };
}
