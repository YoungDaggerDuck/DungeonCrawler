// One layer of a mass of harder rock (MassKinds.cs): its rock, by the wall's name, and how thick it is: a share of how deep the whole mass goes, but no less than so many tiles and no more than so many. The last has no thickness: it is all the rest.

namespace Game.Content;

public sealed record MassLayer(string Wall, double Share = 0, double Least = 0, double Most = 0);
