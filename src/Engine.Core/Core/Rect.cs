// A rectangle: a corner, a width and a height, in whatever unit its user means (art pixels, window pixels).

namespace Engine;

public readonly record struct Rect(double X, double Y, double W, double H)
{
    public double Right => X + W;
    public double Bottom => Y + H;
    public double CenterX => X + W / 2;
    public double CenterY => Y + H / 2;

    public bool Contains(double px, double py) => px >= X && px < X + W && py >= Y && py < Y + H;

    public bool Intersects(Rect o) => X < o.X + o.W && o.X < X + W && Y < o.Y + o.H && o.Y < Y + H;

    public Rect Inflate(double by) => new(X - by, Y - by, W + by * 2, H + by * 2);

    public Rect Offset(double dx, double dy) => new(X + dx, Y + dy, W, H);
}
