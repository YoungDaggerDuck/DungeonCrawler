// The stars over the head of a creature that has been struck out of its blow (decision 0171): a large one for those in front, a small one for those behind. They shine by themselves. Scene.Dazed.cs lets them go round.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static class DazeArt
{
    static Pal Tones() => new() { { 'y', Rgba.Hex("#ffd75e") }, { 'w', Rgba.Hex("#fff7d2") }, { 'o', Rgba.Hex("#e8a83c") } };

    public static PixelCanvas Near() => Sprites.Sprite(["  y  ", " ywy ", "ywwwy", " ywo ", " o o "], Tones());

    public static PixelCanvas Far() => Sprites.Sprite([" y ", "ywy", " o "], Tones());
}
