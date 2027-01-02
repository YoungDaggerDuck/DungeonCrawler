// A sword as it is written down (decision 0244; tools/mockups/swordart/hand.py makes them, export_swordart.py writes them out): not a picture but what it is made of, place by place, and which way that faces, so that the light can fall on it from the same side
// whichever way it points. SwordPicture.cs paints it.

namespace Game.Art;

/// <summary>
/// `Long`: how far it is from the hand to its point, in art pixels. `Back` and `Side`: where its map begins along it and across it, from the hand, in thirds of a pixel. `Ramps`: the tones of each stuff, dark to light. `Faces`: a letter each, then which stuff,
/// which way it faces along and across it, how much lighter it is than that says and how much it glints (all four in hundredths), a tone it keeps whatever the light, or -1, and 1 if it shines. `Rows`: a letter to a place, those along it in a row; '.' for nothing.
/// </summary>
public sealed record SwordRelief(double Long, int Back, int Side, string[] Ramps, string Faces, string[] Rows);
