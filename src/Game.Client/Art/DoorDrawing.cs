// One door as it is drawn (ObjectArt.Doors.g.cs): its pictures as rows of letters, in the order ObjectArt.Doors.cs reads them,
// the colours of the letters, and which letters light behind it shines through.

using Engine.Graphics;

namespace Game.Art;

sealed record DoorDrawing(string[][] Pictures, IReadOnlyDictionary<char, Rgba> Tones, string Through);
