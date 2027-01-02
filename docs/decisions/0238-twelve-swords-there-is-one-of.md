# 0238 Twelve swords there is only one of

- Status: accepted (which design each has is the owner's pick of four, 30 December 2026: "1B 2A 3A 4B 5B 6A 7A 8B 9B 10A 11B 12B"; how they look in the hand: "This is fucking great!"; their numbers are ours, for him to judge)
- Date: 30 December 2026
- Adds to: 0036 (items), 0212 (chests), 0236

## Context

"For the regular ore swords, I think E works well. Then, boss drops, unique swords, etc. they can look cooler and better", "way larger in game", "Think terraria! And more more cool effects!"; and then, of how much is enough: "this is the right level of detail, particles, action vs doing too much cluttering fight scenes".

## Decision

- **Each does one thing nothing else does** (`Content/Feat.cs`, how much of it in `FeatKinds.cs`), and it comes with the last stroke of a row (0244), so that one knows when. `Sim/Feats` holds what goes on by itself; what flies is a shot (`ShotKind.OfABlade`).
- **Each is found in one place**, where it belongs: Old Stone's Tooth in the temple's coffer once a stone is freed; the Stranger's Quill from him, beaten; Gulper in the slime's chest; the Warden's Lamp in the watchers'; the Fifth Ember with the fifth fire; the Geode Heart in a round stone of the deeprock, as a rule the eighth one breaks;
  Starfall in the first chest that opens at night; Tidecutter (the cutlass of 0168, renamed) in a captain's chest; Petalfall, the last thing the old man of the Blushgrove gives; Honeysting stuck in a hive; the Railcutter where the old mine's rails end; Whalebone stuck in the sand of the hidden beach.
- **Once one has it, no other place of its kind has another** (`Shore.First`, which knows what was ever had): a second hall of watchers has what a chest of its land has.

## Consequences

- A new one is a line in `Items.Relics.cs`, `Feat`, `FeatKinds` and `Blows.Swords.cs`, a picture for the hand and one for the bag, and a place. `RelicPlaceTests` holds that each is found; `RelicFilmTests` films each in a fight.
- The designs he did not pick are kept (`tools/mockups/swordart/`) for later bosses and islands.
