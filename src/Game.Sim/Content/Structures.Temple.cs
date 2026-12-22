// The temple of the waking stone (milestone 19, decision 0120): one stamp, too large to read in one map, so it is written in three laid over each
// other (TemplePlan.cs): its ground and walls, what stands there, and its moss. What the letters of the maps mean is here. Structures.cs is the hub.
//
// It is mirrored by nothing and turned by nothing: everything in it is seen from the south, as the game's walls are, and its way in is from there.

namespace Game.Content;

public static partial class Structures
{
    static StructureKind Temple() => new()
    {
        Name = "temple", Title = "Stonewake", Form = StructureForm.Stamp, Turns = false,
        // Three in a world, in what plots have room for one: worth looking for, and never missing.
        Sites = [new() { Biome = "mossdeep", InWorld = 3 }],
        // Its way in, and where /go stands the player, are on the old paving.
        Floor = "old-paving",
        Rows = TemplePlan.Rows, Things = TemplePlan.Things, Moss = TemplePlan.Moss,
        Legend =
        [
            // ---- its ground and walls ----
            new() { Letter = 'T', Ground = "temple-floor", Wall = "temple-wall" },
            new() { Letter = 'x', Ground = "temple-floor" },
            new() { Letter = 'y', Ground = "temple-floor-broken" },
            new() { Letter = 'z', Ground = "temple-floor-ruined" },
            // The lock: its four signs by turns, and the star in the middle of it.
            new() { Letter = '1', Ground = "temple-sign", State = 0 },
            new() { Letter = '2', Ground = "temple-sign", State = 1 },
            new() { Letter = '3', Ground = "temple-sign", State = 2 },
            new() { Letter = '4', Ground = "temple-sign", State = 3 },
            new() { Letter = '*', Ground = "temple-star" },
            // Where light runs in the floor, the sills between its rooms, and the basin.
            new() { Letter = 'v', Ground = "temple-channel-down" },
            new() { Letter = '>', Ground = "temple-channel-across", State = 0 },
            new() { Letter = '<', Ground = "temple-channel-across", State = 1 },
            new() { Letter = '!', Ground = "temple-sill-down" },
            new() { Letter = ':', Ground = "temple-sill-across" },
            new() { Letter = 'w', Ground = "temple-basin" },
            // The way up, under the rock.
            new() { Letter = 'p', Ground = "old-paving" },
            new() { Letter = 'q', Ground = "old-paving-broken" },

            // ---- what stands on it ----
            // The two lamp keepers and the altar, each over several tiles; and the coffer behind the altar.
            new() { Letter = 'K', Object = "temple-keeper" },
            new() { Letter = 'D', Object = "temple-keeper-side" },
            new() { Letter = 'A', Object = "temple-altar" },
            new() { Letter = 'a', Object = "temple-altar-side" },
            new() { Letter = '$', Object = "temple-coffer" },
            // The waking stone, asleep on the star.
            new() { Letter = '/', Object = "waking-stone" },
            new() { Letter = '|', Object = "waking-stone-side" },
            new() { Letter = 'I', Object = "temple-pillar" },
            new() { Letter = 'i', Object = "temple-pillar-broken" },
            new() { Letter = '[', Object = "fallen-pillar-west" },
            new() { Letter = ']', Object = "fallen-pillar-east" },
            new() { Letter = 'l', Object = "temple-lamp" },
            new() { Letter = 'U', Object = "pot-round" },
            new() { Letter = 'V', Object = "pot-tall" },
            new() { Letter = 'c', Object = "pot-wide" },
            new() { Letter = 'u', Object = "pot-small" },
            new() { Letter = 'F', Object = "pot-of-torches" },
            new() { Letter = 'J', Object = "potsherds" },
            new() { Letter = 's', Object = "fallen-stone" },
            // What is left of the walls that came down, piece by piece: two running east and falling, three running south and
            // rising, and three running east to the door and falling.
            new() { Letter = '5', Object = "temple-stub", State = 0 },
            new() { Letter = '6', Object = "temple-stub", State = 1 },
            new() { Letter = '7', Object = "temple-stub", State = 2 },
            new() { Letter = '8', Object = "temple-stub", State = 3 },
            new() { Letter = '9', Object = "temple-stub", State = 4 },
            new() { Letter = '0', Object = "temple-stub", State = 5 },
            new() { Letter = '(', Object = "temple-stub", State = 6 },
            new() { Letter = ')', Object = "temple-stub", State = 7 },
            // On the way up: a lamp that is failing, one that is out, and the moss that chokes the way.
            new() { Letter = 'H', Object = "failing-lamp" },
            new() { Letter = 'n', Object = "dead-lamp" },
            new() { Letter = 'm', Object = "moss-thicket" },

            // ---- the glade's own, all of them the game's ----
            new() { Letter = 'N', Object = "leaf-tree" },
            new() { Letter = 'B', Object = "birch" },
            new() { Letter = 'Y', Object = "young-tree" },
            new() { Letter = 'X', Object = "flowers" },
            new() { Letter = 'M', Object = "flowers-white" },
            new() { Letter = 'R', Object = "boulder" },
            new() { Letter = 'E', Object = "pebbles" },
            new() { Letter = 'Z', Object = "tree-stump" },
            new() { Letter = 'Q', Object = "lily-pads" },
            new() { Letter = '{', Object = "log-short-west" },
            new() { Letter = '}', Object = "log-short-east" },
        ],
    };
}
