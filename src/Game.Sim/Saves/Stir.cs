// An opening's stir of fresh luck, as world.json keeps it (decision 0064): the save the world was opened from (0 for
// a world begun), the tick it opened at, and the stir, so that the session can be played again exactly
// (--continue --stir n from the folder as it was before that opening).

namespace Game.Saves;

public readonly record struct Stir(int Save, long Tick, uint Value);
