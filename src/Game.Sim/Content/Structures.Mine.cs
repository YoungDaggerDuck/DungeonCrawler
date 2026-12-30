// The old mine (milestone 29, decision 0214; Structures.cs is the hub; the owner chose it on 29 December 2026 from picture 113, and that one rides the cart): a long line of rails in the dark, an empty cart where it begins, one still heaped with iron where it ends, and a
// chest there. Its own rock is stone with copper in it, on trodden earth, whatever land it lies in. No two run alike (Gen/Forms/Mined.cs).

using Engine;

namespace Game.Content;

public static partial class Structures
{
    static StructureKind OldMine() => new()
    {
        Name = "old-mine", Title = "Old mine", Form = StructureForm.Mined, Small = true, Sites = InBothLands(1, 16), Floor = "earth-ground", Mine = new(),
        Legend =
        [
            new() { Letter = 'K', Wall = "stone-wall" }, new() { Letter = 'N', Wall = "stone-copper-wall" },
            new() { Letter = 'R', Ground = "earth-ground", Over = "rail" },
            new() { Letter = 'x', Ground = "earth-ground", Over = "rail", Object = "mine-cart" }, new() { Letter = 'y', Ground = "earth-ground", Over = "rail", Object = "mine-cart", State = 4 },
            new() { Letter = 'X', Ground = "earth-ground", Over = "rail", Object = "mine-cart-full" }, new() { Letter = 'Y', Ground = "earth-ground", Over = "rail", Object = "mine-cart-full", State = 1 },
            new() { Letter = 'p', Ground = "earth-ground", Over = "rail", Object = "mine-prop" }, new() { Letter = 'q', Ground = "earth-ground", Object = "mine-prop" }, new() { Letter = 'Q', Ground = "earth-ground", Object = "mine-prop-lit" },
            new() { Letter = 'z', Ground = "earth-ground", Object = "mine-beam" },
            // Where it was boarded up, and the ledge along what has fallen in behind that (decision 0232).
            new() { Letter = 'J', Ground = "earth-ground", Over = "rail", Object = "mine-boards" }, new() { Letter = 'I', Ground = "earth-ground", Object = "mine-boards-side" }, new() { Letter = 'v', Ground = "earth-ground" },
            new() { Letter = 'E', Ground = "earth-ground", Object = "rail-buffer", State = 0 }, new() { Letter = 'D', Ground = "earth-ground", Object = "rail-buffer", State = 1 },
            new() { Letter = 'V', Ground = "earth-ground", Object = "rail-buffer", State = 2 }, new() { Letter = 'H', Ground = "earth-ground", Object = "rail-buffer", State = 3 },
            new() { Letter = 'c', Ground = "earth-ground", Object = "mine-crate" }, new() { Letter = 's', Ground = "earth-ground", Object = "mine-spoil" }, new() { Letter = 'u', Ground = "earth-ground", Object = "stuck-pick" },
            new() { Letter = 'l', Ground = "earth-ground", Object = "copper-lump-stone-small" }, new() { Letter = 'm', Ground = "earth-ground", Object = "copper-lump-stone-middling" }, new() { Letter = 'i', Ground = "earth-ground", Object = "stone-chips" },
            .. ChestOf('1', '2', "cave", "earth-ground"),
        ],
    };
}
