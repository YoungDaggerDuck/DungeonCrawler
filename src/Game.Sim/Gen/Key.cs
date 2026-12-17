// A key place as the plan places it (Plan.Keys.cs, decision 0054): the key place of the tables it is, the bearing it
// stands at, its structure as laid, turned to face out, its outer and inner doors, the way out from its outer door
// through the band to so many tiles into the zone beyond (the one kind of way that cuts a band), and where that way
// ends, which the plot it ends in joins to its own ways.

namespace Game.Gen;

public sealed record Key(int Place, int Bearing, Laid Laid, Door Outer, Door Inner, Passage Way, (int X, int Y) End);
