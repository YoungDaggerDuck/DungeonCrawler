// What a chunk of the world is drawn from, made once and used every frame (engine guide §5.7): the picture of
// its ground, and the lists of what stands in it. ChunkBaker.cs makes it; WorldRenderer.cs keeps and draws it.

using Engine.Graphics;
using Game.Worlds;

namespace Game.Rendering;

/// <summary>A wall or an object in a chunk's list: its tile and its kind. A wall also has its picture, which is fixed.</summary>
public readonly record struct StandingTile(int X, int Y, ushort Kind, PixelCanvas? Wall, bool HasFace);

public sealed class BakedChunk
{
    public const int Pixels = Chunk.Size * World.TS;

    /// <summary>Which chunk of the world this is, counted in chunks.</summary>
    public int Cx { get; private set; }
    public int Cy { get; private set; }

    public BakedChunk() { }

    public BakedChunk(int cx, int cy) => (Cx, Cy) = (cx, cy);

    /// <summary>Makes this the baked chunk of another place, to be painted afresh: how one that went unseen is reused.</summary>
    public void MoveTo(int cx, int cy)
    {
        (Cx, Cy) = (cx, cy);
        Dirty = true;
    }

    /// <summary>The ground pass for this chunk: 256 x 256 art pixels.</summary>
    public PixelCanvas Ground { get; } = new(Pixels, Pixels);

    /// <summary>Every wall in the chunk, each with its picture, in reading order.</summary>
    public List<StandingTile> Walls { get; } = [];

    /// <summary>Every object in the chunk, in reading order. Its picture comes from the clock when it is drawn.</summary>
    public List<StandingTile> Objects { get; } = [];

    /// <summary>Every tile in the chunk that gives light, in reading order.</summary>
    public List<StandingTile> Lights { get; } = [];

    /// <summary>True when a tile in or near the chunk has changed since it was baked.</summary>
    public bool Dirty { get; set; } = true;

    /// <summary>The last frame the chunk was drawn in: the one unseen the longest is let go first.</summary>
    public int LastSeen { get; set; }
}
