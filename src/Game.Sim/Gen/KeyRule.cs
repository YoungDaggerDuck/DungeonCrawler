// A key place, resolved for generation (StructureRules.cs, decision 0054): its line of the table, its structure and the
// zone at whose edge it stands by their places in the tables, and how far apart they stand in bearing units.

using Game.Content;

namespace Game.Gen;

public sealed record KeyRule(KeyPlace Kind, int Structure, int Zone, int ApartUnits);
