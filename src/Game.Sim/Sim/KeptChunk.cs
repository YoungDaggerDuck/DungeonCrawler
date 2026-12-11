// A chunk put away (engine guide §8.6): its tiles, and the creatures and drops that stood in it when it went,
// in the order the session stepped them. Keeping.cs puts chunks away and brings them back; an IChunkKeeper
// keeps them meanwhile.

using Game.Worlds;

namespace Game.Sim;

public sealed record KeptChunk(Chunk Chunk, List<Mob> Mobs, List<Drop> Drops);
