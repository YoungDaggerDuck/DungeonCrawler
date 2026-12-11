// The palette of one small picture: which colour each letter of its rows stands for (engine guide §6).
// Written as  new Pal { { 'f', "#f6eedc" }, { 'b', Palette.Wood[2] } }.

using Engine.Graphics;

namespace Game.Art;

public sealed class Pal : Dictionary<char, Rgba>
{
    public void Add(char letter, string hex) => Add(letter, Rgba.Hex(hex));

    /// <summary>A copy with some letters given other colours: how one drawing serves several looks.</summary>
    public Pal With(Pal changes)
    {
        var copy = new Pal();
        foreach (var (letter, colour) in this) copy[letter] = colour;
        foreach (var (letter, colour) in changes) copy[letter] = colour;
        return copy;
    }
}
