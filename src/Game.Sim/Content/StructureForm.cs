// The forms a structure comes in (decision 0052). Each is laid into a rectangle of letters when it is placed (Game.Gen's
// Laid), so that every form is stamped into the chunks by one path:
//   Stamp   rows of text, written by hand, which may be turned and mirrored (Gen/Forms/Stamp.cs)
//   Grown   rooms grown by rules from a grid of slots (milestone 13's warren)
//   Joined  pieces joined at their doors (milestone 13's barrow)

namespace Game.Content;

public enum StructureForm
{
    Stamp,
    Grown,
    Joined,
}
