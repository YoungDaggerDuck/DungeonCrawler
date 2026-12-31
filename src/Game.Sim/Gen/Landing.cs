// One place on the strand where goblins have come ashore (Landings.cs): the corner of it, in tiles, and which of the camps' layouts it is.

using Game.Content;

namespace Game.Gen;

public sealed record Landing(int X, int Y, int Shape)
{
    public CampLayout Layout => CampPlan.Layouts[Shape];

    public bool Holds(int x, int y) => x >= X && y >= Y && x < X + Layout.Wide && y < Y + Layout.High;
}
