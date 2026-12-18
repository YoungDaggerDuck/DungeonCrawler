// The table of measures (docs/art/process.md says what each is for). Every measure is a number taken from a
// picture alone, so the same code measures our art and the owner's references, and the two can be compared.
//
// This file is the hub: the table. The measuring is in
//   Measures.Texture.cs   grain, specks, details, repeating: how a surface is made
//   Measures.Colour.cs    how bright, how strongly coloured and what hue the lit part of a surface is
//   Measures.Block.cs     a wall as a block: its height, its top, the lit edge above its face
//   Measures.Edge.cs      the edge of a wall's top: whether it runs in stones or in grit
//   Measures.Sprite.cs    a thing with a silhouette: its edge, its tones, its light
//   Measures.Scene.cs     a whole screen: how much is dark, how bright and how coloured the rest is
//   Measures.Interface.cs the hotbar: how far apart its slots are, and how dark they are inside (shown only)
//   Measures.Owner.cs     the owner's own pictures (decision 0077): the scale of a grass's texture, and how much of a
//                         screen is canopy and how much bloom
// A measure of two pictures, ours beside a part of the owner's, is a match, and is in Matches.cs.

namespace ArtLab;

public static partial class Measures
{
    // Grass and water out of doors (milestone 16) are surfaces of their own kinds, and trees things of their own, so the
    // references of each are a target for ours alone and move no other kind's.
    static readonly string[] Surfaces = ["floor", "face", "grass", "water"], Floors = ["floor", "grass", "water"], Faces = ["face"],
        Sprites = ["sprite", "tree"], Scenes = ["scene", "owner-scene"], OwnerGrass = ["owner-grass"], OwnerScenes = ["owner-scene"],
        Lights = ["owner-scene", "owner-edge", "study-ground", "study-edge"];

    public static readonly Measure[] All =
    [
        new("grain", "%", "How much a pixel differs in brightness from the four beside it, as a share of their brightness. Low is flat, high is noisy.", Surfaces, true, Grain),
        new("specks", "%", "The share of pixels that stand out from the eight round them by more than a twenty-fifth.", Floors, true, Specks),
        new("details", "%", "The share of pixels clearly darker than the ground round them: cracks, stones, the lines between lumps.", Surfaces, true, Details),
        new("repeat", "%", "How much more a surface looks like itself moved one tile along than moved by other distances. 0 is no repeat. Shown, never scored: a rule holds it down instead.", Surfaces, true, Repeat) { Sense = Sense.Shown },
        new("lit-brightness", "of 255", "How bright the brightest quarter of the surface is, under a torch.", Surfaces, false, LitBrightness),
        new("lit-colour", "%", "How strongly coloured that brightest quarter is.", Surfaces, false, LitColour),
        new("lit-hue", "degrees", "Its hue: 0 is red, 30 orange, 60 yellow, 240 blue. Shown, never scored: each material has its own.", Surfaces, false, LitHue) { Sense = Sense.Shown },
        new("face-to-floor", "ratio", "How bright a wall's face is against the floor at its foot. Under 1 the wall is the darker.", ["wall-and-floor"], false, FaceToFloor),
        new("lip-rows", "pixels", "How many rows of a wall's top show lit above its face: the block's front edge. With none, a wall is a flat face with nothing behind it.", ["wall-and-floor"], false, LipRows),
        new("block-height", "tiles", "How tall a block alone stands on the screen, its top and its face together, against its width.", ["block"], false, BlockHeight),
        new("top-share", "%", "How much of a block's height is its top, the rest being its face.", ["block"], false, TopShare),
        new("top-dark", "%", "The share of a block's top that is dark: its middle, inside the lit rim.", ["block"], false, TopDark),
        new("edge-run", "pixels", "How long a level stretch is of the line where the dark ends along a wall's top, before the line steps. Short is a line roughened pixel by pixel; long is one ruled straight.", ["rim"], false, EdgeRun),
        new("edge-bumps", "pixels", "How far that line wanders from its own slow drift: the size of its bumps.", ["rim"], false, EdgeBumps),
        new("edge-alone", "%", "The share of that line's pixels that stand alone, out of line with both the pixels beside them: grit.", ["rim"], false, EdgeAlone) { Sense = Sense.AtMost },

        new("colours", "count", "How many colours the thing is painted with.", Sprites, true, Colours),
        new("edge-black", "%", "The share of the silhouette's edge that is near black: an ink outline.", Sprites, true, EdgeBlack) { Sense = Sense.AtMost },
        new("edge-to-inside", "ratio", "How bright the silhouette's edge is against its inside. 1 is no darker edge at all.", Sprites, true, EdgeToInside),
        new("colour", "%", "How strongly coloured the thing is, on average.", Sprites, true, SpriteColour),
        new("contrast", "of 255", "From its dark tones to its light ones: the brightness 95 in 100 pixels are under, less the one 5 are under.", Sprites, true, Contrast),
        new("orphans", "%", "The share of pixels that match none of the four beside them: noise, in a small picture.", Sprites, true, Orphans) { Sense = Sense.AtMost },
        new("light-from-upper-left", "ratio", "How bright the upper-left half is against the lower-right half. Shown, never scored: a thing's own colours move it as much as its light does.", Sprites, true, LightFromUpperLeft) { Sense = Sense.Shown },

        new("slot-pitch", "pixels", "From one slot of the hotbar to the next. Shown, never scored: the interface is our own design.", ["hotbar"], true, SlotPitch) { Sense = Sense.Shown },
        new("well-dark", "of 255", "How bright the hotbar's slots are inside, by its middle brightness. Shown, never scored.", ["hotbar"], true, WellDarkness) { Sense = Sense.Shown },
        new("dark", "%", "The share of the screen that is black or nearly so.", Scenes, false, Dark),
        new("lit-brightness", "of 255", "The middle brightness of the part of the screen that is not dark.", Scenes, false, SceneBrightness),
        new("lit-colour", "%", "How strongly coloured that part is, on average.", Scenes, false, SceneColour),
        new("bright", "%", "The share of the screen that is bright: flames, glints, lit floor close to a light.", Scenes, false, Bright),

        // The owner's own pictures of a meadow (decision 0077). A screen of ours is of the kind 'owner-scene', so its
        // targets for the four measures above come from the owner's two screens alone.
        new("texture-scale", "pixels", "How far along a stretch of grass its brightness stays like itself: the distance at which its likeness to itself moved along falls to a half. Clover in leaves and drifts is like itself further than grain is. Shown: it is scored as the match texture-off, ours against the part whose form we follow, since any span wide enough for all three of the owner's stretches takes noise too.", OwnerGrass, false, TextureScale) { Sense = Sense.Shown },
        new("grain", "%", "As for a floor: how much a pixel differs in brightness from the four beside it. Shown, never scored: the owner's pictures have no pixel grid to take it from.", OwnerGrass, true, Grain) { Sense = Sense.Shown },
        new("repeat", "%", "As for a floor: how much more the grass looks like itself moved one tile along. Shown; a rule holds it down.", OwnerGrass, true, Repeat) { Sense = Sense.Shown },
        new("canopy-share", "%", "The share of a screen that is the dark and middle greens of trees and bushes: a green under 45 per cent bright. Shown: are there as many trees on a screen of ours as of the owner's?", OwnerScenes, false, CanopyShare) { Sense = Sense.Shown },
        new("broad-light", "ratio", "For a screen of meadow: how much its grass varies broadly against how much it varies finely. The grass's pixels (a lit green) are taken in blocks of two tiles by two; the spread of the blocks' mean brightness, over the mean spread within a block. A carpet of clover or of noise is all fine and no broad; the owner's meadows have pools of light and shade.", OwnerScenes, false, BroadLight),
        // The light (decision 0085): how uneven the lit ground is, and which way its shade's colour turns. Taken from a
        // screen and an edge of ours, the owner's screens and edges, and the study's parts (shown, never a target: a
        // kind's targets are its own kind's references, and no screen of ours is of the study's kinds).
        new("pool-contrast", "ratio", "How uneven the lit part is: its brightness at the 90th centile over its 10th. Pools of sun between shade are 1.9 and more; a flat day under 1.5. Shown.", Lights, false, PoolContrast) { Sense = Sense.Shown },
        new("shade-hue", "degrees", "The hue of the lit part's darkest quarter less that of its brightest: under 0 its shade turns towards yellow, over 0 towards blue. A deep green shade is a little over 0; a blue one 40 and more. Shown.", Lights, false, ShadeHue) { Sense = Sense.Shown },
        new("bloom-share", "%", "The share of a screen that is strongly coloured and not green, brown or teal: flowers. Shown: are there as many flowers on a screen of ours as of the owner's?", OwnerScenes, false, BloomShare) { Sense = Sense.Shown },
    ];

    /// <summary>The measures taken from a subject.</summary>
    public static IEnumerable<Measure> For(Subject subject) => All.Where(m => m.AppliesTo(subject));
}
