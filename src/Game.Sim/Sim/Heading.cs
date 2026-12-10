// Which way a figure faces: the four ways it can walk. The client draws south as its front, north as its
// back, and east and west as its side and its side mirrored.

namespace Game.Sim;

public enum Heading
{
    South,
    East,
    North,
    West,
}
