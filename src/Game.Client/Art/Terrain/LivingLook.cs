// How a water shows that moves as water does (decision 0128, the owner's choice of 23 December 2026, tools/mockups/oasis.py: "For the water in the oasis etc. I LOVE the new look of it", "Add physics so it reflects a tad"): WaterLook.Living
// holds one, and Rendering/Water/OpenWater.cs draws it over what the terrain painter painted. The terrain painter's own still water shows only in overviews and until the moving one is made.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record LivingLook
{
    /// <summary>For a clear water whose bottom is seen: its tones from its shore out, seven of them; and the ground that is its bottom. Nothing for a water that keeps the picture the terrain painter gives it.</summary>
    public Rgba[]? Tints { get; init; }
    public ushort Bottom { get; init; }

    /// <summary>How many pixels out from the shore it is at its deepest, and how much of its bottom is still seen there.</summary>
    public float Deepest { get; init; } = 50;
    public float Show { get; init; } = 0.34f;

    /// <summary>How it goes over from shallow to deep: under 1 faster near the shore, 1 evenly.</summary>
    public float Deepens { get; init; } = 0.8f;

    /// <summary>How much of its bottom is seen at its very shore, at the most: less for a water that is green, or milky.</summary>
    public float Seen { get; init; } = 0.9f;

    /// <summary>How high its waves go, beside those of a pool in the open: 1 for the same.</summary>
    public float Calm { get; init; } = 1;

    /// <summary>The line along its shore, soft and bright. Nothing for a water with banks.</summary>
    public Rgba? Rim { get; init; }
    public Rgba? RimLight { get; init; }

    /// <summary>For a water with one clear edge (decision 0176): the line of light a pixel and a half broad where it meets the land, which laps a little, and the fainter one within that. Nothing for any other.</summary>
    public Rgba? Edge { get; init; }
    public Rgba? EdgeWithin { get; init; }

    /// <summary>How broad that line is, in pixels, and how far in the fainter one goes: less for a water that is narrow itself.</summary>
    public float EdgeBroad { get; init; } = 1.5f;
    public float EdgeFar { get; init; } = 3.2f;

    /// <summary>How much of it shines by itself, at its shore and where it is deep: 0 for none. And what breaks round whatever stands in it, if that is seen; and whether it wells up from below here and there, in small bubbles.</summary>
    public float Shines { get; init; }
    public float ShinesDeep { get; init; }
    public Rgba? Breaks { get; init; }
    public bool Wells { get; init; }

    /// <summary>How many bubbles come up through it at once, one by one, to a tile of it (OpenWater.Waders.cs): 0 for none.</summary>
    public double Bubbles { get; init; }

    /// <summary>How far its depths wander from where they would lie by their shore, in pixels, over reaches of some forty pixels: 0 for a water, whose depth is its bed's.</summary>
    public float Wanders { get; init; }

    /// <summary>True for what is thick, as magma is: it goes slowly, its bubbles are domes that swell and burst, nothing falls into it with a splash, and what stands in it has a line of heat round its foot (Rendering/Water/OpenWater.Thick.cs).</summary>
    public bool Thick { get; init; }

    /// <summary>True for what may go on and on, one piece as broad as a land: it is kept in squares (Rendering/Water/OpenWater.cs, Square), where any other is kept whole.</summary>
    public bool Vast { get; init; }

    /// <summary>The darkest in it: the shade of its bubbles, by a little of this.</summary>
    public Rgba Bank { get; init; }

    /// <summary>How many times as long its small waves are, across, as a pool's: more for what is thick.</summary>
    public int Long { get; init; } = 1;

    /// <summary>Tongues of what is hotter that go through it: their tone, and how far they go in a second by its own clock, in pixels. Nothing for a water.</summary>
    public Rgba? Tongues { get; init; }
    public float TonguesGo { get; init; } = 7;

    /// <summary>How fast all of it goes, beside water: what is thick goes slower.</summary>
    public float Pace { get; init; } = 1;

    /// <summary>False for a water with rock over all of it: no opening overhead lies in it.</summary>
    public bool Overhead { get; init; } = true;

    /// <summary>What glints on it, from faint to bright; the light of the opening overhead, lying in it; and how clearly what stands by it is seen in it.</summary>
    public required Rgba Glint { get; init; }
    public required Rgba Bright { get; init; }
    public required Rgba Sky { get; init; }
    public float Mirrors { get; init; } = 0.62f;

    /// <summary>What lies on its bottom, one in so many tiles; and weed in patches there, dark to light.</summary>
    public TileDetail[] Things { get; init; } = [];
    public int ThingsOneIn { get; init; } = 3;
    public Rgba[] Weed { get; init; } = [];

    /// <summary>True for a sea: long waves come in over it, run up the land north of it, about a tile, and back (OpenWater.Surf.cs).</summary>
    public bool Surf { get; init; }

    /// <summary>For a brook: how fast its waves are carried south, in pixels a second; and how dark the ground beside it is right at the water, where its corners are rounded off.</summary>
    public float Flows { get; init; }
    public float Brink { get; init; }

    /// <summary>One fish to so many tiles of it. 0 for none.</summary>
    public int FishOneTo { get; init; }

    /// <summary>One koi to so many tiles of it (OpenWater.Koi.cs, decision 0137). 0 for none.</summary>
    public int KoiOneTo { get; init; }

    /// <summary>True for the blind lake: it shines where it is stirred (OpenWater.Lights.cs, decision 0221).</summary>
    public bool Lights { get; init; }

    /// <summary>Its tones of an evening, as many as Tints, for a water that has one (the Blushgrove's). Nothing for one that has not.</summary>
    public Rgba[]? DuskTints { get; init; }
}
