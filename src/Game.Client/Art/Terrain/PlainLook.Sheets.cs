// What the sheets of the plain grounds are made with (the hub is PlainLook.cs): a weave of the sheet's breadth and the ground's own salt (Weave.cs), and the names the hands know its parts by.

namespace Game.Art.Terrain;

public sealed partial class PlainLook
{
    Weave Woven => new(Across, Salt);

    static double Smooth(double from, double to, double x) => Weave.Smooth(from, to, x);

    static int Wrap(int i, int n) => Weave.Wrap(i, n);

    double Field(double x, double y, double across, double down, int salt) => Woven.Field(x, y, across, down, salt);

    double Field(double x, double y, double size, int salt) => Woven.Field(x, y, size, size, salt);

    double Bit(double x, double y, double size, int salt) => Woven.Bit(x, y, size, salt);

    Weave.Near Shapes(double x, double y, double size, double jitter, double flat, int salt, int reach = 1) => Woven.Shapes(x, y, size, jitter, flat, salt, reach);

    List<(int X, int Y)> Spread(double apart, int salt) => Woven.Spread(apart, salt);

    sbyte[] Grain(double apart, int salt) => Woven.Grain(apart, salt);
}
