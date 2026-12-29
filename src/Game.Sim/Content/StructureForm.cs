// The forms a structure comes in (decision 0052). Each is laid into a rectangle of letters when it is placed (Game.Gen's
// Laid), so that every form is stamped into the chunks by one path:
//   Stamp   rows of text, written by hand, which may be turned and mirrored (Gen/Forms/Stamp.cs)
//   Grown   rooms grown by rules from a grid of slots (milestone 13's warren)
//   Joined  pieces joined at their doors (milestone 13's barrow)
//   Ringed  a natural place: round lobes in a row, bands from the outline inwards, things strewn (milestone 16's
//           ponds and meadows, decision 0070; Gen/Forms/Ringed.cs)
//   Mined   a line of rails and the galleries dug along it (decision 0214; Gen/Forms/Mined.cs)

namespace Game.Content;

public enum StructureForm
{
    Stamp,
    Grown,
    Joined,
    Ringed,
    Mined,
}
