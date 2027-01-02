// What the rock of the layers looks like (milestone 25, decision 0180), wall and ground, as the owner chose each of many rounds of mock-ups on 28 December 2026: slate ("keep slate as is"), deeprock ("Cracked! Maybe some of the largest very dark cracks just a
// tiny bit lighter"), sandstone ("Sandstone is great!"), and the marbles ("Much much much better!"). The table's hub is TerrainLooks.cs; how such rock is painted is in TerrainPainter.Rock.cs and TerrainPainter.Slate.cs, what each is like in RockSheet.Hands.cs
// and SlateLook.cs, and their grounds in PlainLook.Rock.cs.
//
// A ground is one tone and a step or two about it. A wall is a step or two darker than its ground, marble's too, whose light is only on its edges.

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainLooks
{
    static Rgba[] Row(string hex) => Palette.Row(hex);

    static Rgba[] Mixed(Rgba[] a, Rgba[] b, double k) => [.. a.Select((c, i) => Palette.Between(c, b[i], k))];

    // A wall of rock that is one. The tones the rest of the game asks a wall for (a map, chips, dust) are its first stone's.
    static WallLook Whole(RockSheet rock) => Toned(rock.Rows[0], rock.Front) with { Rock = rock };

    static WallLook Toned(Rgba[] tones, double front)
    {
        int at = Math.Clamp((int)Math.Round(front), 2, 6);
        return new WallLook
        {
            Crack = tones[1], Shade = tones[at - 1], Mid = tones[at], Light = tones[at + 1], Glint = tones[Math.Min(8, at + 2)],
            RimDark = tones[at], RimLight = tones[at + 1], Rubble = tones[Math.Min(8, at + 3)],
        };
    }

    static GroundLook Marbled(int salt, string ramp, string bits, string edge, string shadow, string deep)
    {
        Rgba[] own = Row(ramp);
        return Plain(PlainHand.Marble, salt, own, own, own, edge, shadow, deep, [], bits: Row(bits));
    }

    // Marble's walls are of its own stone in two shades, a hint warmer the one, in large flat faces.
    static WallLook MarbleWall(int salt, string stone, string warmer, double top, double front, bool lightVeins = false) =>
        Whole(new RockSheet { Hand = RockHand.Shards, Salt = salt, Rows = [Row(stone), Row(warmer)], Top = top, Front = front, LightVeins = lightVeins });

    // The floors of the layers' rock.
    static IEnumerable<(ushort Kind, GroundLook Look)> LayerGrounds()
    {
        // Slate: a blue grey, in leaves.
        yield return (Tiles.SlateGround, Plain(PlainHand.Leaves, 0x9210, Row("#344b79 #3c5484 #445c8d #50699c #6179ab"), Row("#2c4170 #344a78 #3c5384 #476090 #5870a2"), Row("#374e7d #405787 #486091 #546da0 #657dae"), "#344b79", "#26375c", "#1b2744", []) with { Foot = (0.92f, 0.98f, 1.10f, 1) });

        // Deeprock: a dark red, polished by its own weight, with bands in it as in agate and flecks of gold.
        yield return (Tiles.DeeprockGround, Plain(PlainHand.Agate, 0x9220, Row("#38222f #432938 #4f3142 #5e3c4f #735064"), Row("#301c28 #39222f #432a38 #503344 #614256"), Row("#3b2432 #472c3c #533446 #624053 #785468"), "#3a2331", "#33202c", "#2b1a25", [], bits: Row("#d6a054 #9c6a42")));

        // Sandstone: plates, some a shade darker, some red; the wall in bands of ochre, cream and rose.
        yield return (Tiles.SandstoneGround, Plain(PlainHand.Plates, 0x9230, Row("#b88a60 #c79a6d #d5aa7c #e1bb8e #edcea5"), Row("#a67a53 #b58a60 #c49a6e #d1ab7f #dfbe94"), Row("#c0936a #cea277 #dbb086 #e6c096 #f1d4ae"), "#b88a60", "#96694a", "#754c38", [], PlainPatch.Tinted,
            tinted: Row("#b27b5e #c18b6c #cf9b7b #dbac8b #e7be9f"), whole: true) with { Foot = (1.16f, 0.94f, 0.90f, 0.74f), Sunless = OnSand });

        // Marble. Of a floor: the stone is the third tone; then its veins, faint, plain and dark, a speck and a white one.
        yield return (Tiles.WhiteMarble, Marbled(0x9241, "#c9c5d2 #dcd8e1 #ebe8ed #f5f3f7 #ffffff", "#d6d3e0 #b5b4cd #8788ae #dad7e2 #ffffff", "#dcd8e1", "#bdb9c9", "#9490a6") with { Foot = (0.97f, 0.96f, 1.10f, 0.60f) });
        yield return (Tiles.RoseMarble, Marbled(0x9242, "#d8b7b9 #e8cac9 #f4dcd9 #fcebe6 #fffaf5", "#e8c5c8 #d09dac #a96b8a #ebcccd #fffbf6", "#e8cac9", "#cba4ab", "#a67b88") with { Foot = (1.10f, 0.90f, 1.02f, 0.66f) });
        yield return (Tiles.NavyMarble, Marbled(0x9243, "#26284a #2e3154 #36395f #41456f #50568a", "#4c588a #7d8dbf #dbe2f6 #454b77 #b9c4e4", "#2e3154", "#23264a", "#1c1e3c"));
    }

    // Its walls. The same rock with a shell in its front (TerrainPainter.Walls.cs), or crystals that stand out of it, is the rock.
    static IEnumerable<(ushort Kind, WallLook Look)> LayerWalls()
    {
        // (Slate is never seen but by a flame's light, which takes a third of a stone's blue: so it is painted a little bluer than it is to look.)
        Rgba[] slate = Row("#0a101e #101a2f #1a2a49 #263b63 #325080 #41659c #577fba #759dd2 #9bbce6");
        yield return (Tiles.SlateWall, Toned(slate, 4) with
        {
            Slate = new SlateLook(slate, Row("#0e1026 #181a38 #262950 #353971 #454c8c #5860a6 #737cc0 #9299d4 #b6bbe6"), Row("#0a1826 #102736 #1a3a50 #265068 #326682 #427e9c #5a99b4 #7ab4ca #a0d0de"), Row("#13132a #20213e #323158 #454272 #58548a #706ca2 #8a87b6 #a8a4ca #c6c2dc")),
        });

        Rgba[] wine = Row("#0f0812 #1b0e1c #291528 #3a1c34 #4c2641 #623250 #7e4562 #a06077 #c78a98"), plum = Row("#0d0913 #17111f #231b30 #322741 #433554 #57466a #715d82 #907c9d #b4a4be"), rust = Row("#110809 #1f0f12 #31181c #462328 #5c3035 #754044 #935757 #b4756f #d49e92");
        yield return (Tiles.DeeprockWall, Whole(new RockSheet { Hand = RockHand.Cracked, Salt = 0x9310, Rows = [wine, Mixed(wine, plum, 0.45), Mixed(wine, rust, 0.45)], Top = 4.80, Front = 3.80 }));

        yield return (Tiles.SandstoneWall, Whole(new RockSheet
        {
            Hand = RockHand.Banded, Salt = 0x9320, Top = 4.45, Front = 3.15,
            Rows = [Row("#2c1912 #472a1a #65401f #86592f #a4733f #c08f55 #d8ac70 #ecca93 #f9e6bd"), Row("#30241a #4d3a28 #6c5438 #8d724c #aa8f63 #c5ac7d #dcc799 #eedebb #fbf2da"), Row("#2e1613 #4a241b #6a3524 #8b4a30 #a96140 #c47c56 #da9b73 #ecbd98 #f9debf")],
        }));

        yield return (Tiles.WhiteMarbleWall, MarbleWall(0x9331, "#2b2942 #45435f #66647f #8987a0 #aba9bd #c9c6d4 #dedbe4 #f0eef2 #ffffff", "#302a43 #4b435e #6c637d #90879d #b1a9b9 #cdc6cf #e1dce1 #f2efef #ffffff", 5.10, 3.70));
        yield return (Tiles.RoseMarbleWall, MarbleWall(0x9332, "#351a36 #562e4c #7d4a65 #a46d80 #c5939c #dcb3b5 #ecccc9 #f8e4dd #ffffff", "#3a1b32 #5e3245 #87505c #ae7577 #cd9b94 #e2baae #f0d2c4 #fae8db #ffffff", 5.05, 3.70));
        yield return (Tiles.NavyMarbleWall, MarbleWall(0x9333, "#0d0d1c #181931 #252748 #343a62 #495483 #6573a4 #8f9cc6 #c3cce8 #f4f6fd", "#100d1d #1c1733 #2c254b #403761 #585080 #7770a3 #9e9ac6 #cbc9e6 #f6f4fc", 3.30, 2.25, lightVeins: true));
    }

    // The rock that has something in its front, and which rock that is.
    static IEnumerable<(ushort Kind, ushort Of)> LayersOfAnother => [(Tiles.ShellWall, Tiles.SlateWall), (Tiles.OpalShellWall, Tiles.SlateWall), .. Enumerable.Range(0, Hues.Count).Select(k => ((ushort)(Tiles.CrystalWallFirst + k), Tiles.DeeprockWall)), .. Enumerable.Range(0, Hues.Count).Select(k => ((ushort)(Tiles.GeodeWallFirst + k), Tiles.DeeprockWall))];

    // Floors that are another's under another light: a hall's is its marble with light in it (Rendering/Daylight.cs), an oasis' bare stone its sandstone in the sun.
    static (ushort Kind, ushort Of)[] LayersInLight => [(Tiles.WhiteMarbleHall, Tiles.WhiteMarble), (Tiles.RoseMarbleHall, Tiles.RoseMarble), (Tiles.NavyMarbleHall, Tiles.NavyMarble), (Tiles.SkySandstone, Tiles.SandstoneGround)];

    // The pools of the rimstone lie in its own floor (TerrainPainter.Pans.cs).
    static PanLook RimstonePans() => new PanLook
    {
        Water = Row("#175a6a #1f8088 #34a9a4 #6cd0bc #b2eed6 #eafff0 #ffffff"), Stone = Row("#2c4e58 #41706f #669488 #97b99f #c4d8b6 #e6eecf #fbfdec"), Cut = Row("#1c3034 #294448 #3a5a5c #567a78"), Rim = Rgba.Hex("#a3d3bc"), Stain = Rgba.Hex("#96b2a0"),
    };
}
