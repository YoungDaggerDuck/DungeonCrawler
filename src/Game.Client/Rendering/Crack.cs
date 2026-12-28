// A tile that is being dug and is hurt, and how badly: what the cracks in it are drawn from (WorldRenderer.Cracks.cs). The scene finds them each frame (Scene.cs).

using Game.Content;

namespace Game.Rendering;

/// <summary>What is hurt at a tile, its wall, what stands there or the floor laid there; and how far, from 1 for a little to 3 for nearly broken.</summary>
public readonly record struct Crack(TileLayer Layer, int X, int Y, int Stage);
