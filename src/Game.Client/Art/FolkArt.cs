// The people of the tavern as they look (decision 0142; the owner, 24 December 2026: "a cozy, unique style", and of these: "This is SO FUCKING GOOD!"): each is one flowing shape, sculpted from rounds and looked at from high up (tools/mockups/little_folk.py). Somebody's
// pictures are unpacked when they are first seen (FolkPictures.cs), and kept.

using Game.Content;

namespace Game.Art;

public sealed class FolkArt
{
    readonly FolkPictures?[] all = new FolkPictures[Enum.GetValues<Folk>().Length];

    public FolkPictures Of(Folk who) => all[(int)who] ??= new FolkPictures(who);
}
