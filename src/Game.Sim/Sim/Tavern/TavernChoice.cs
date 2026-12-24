// One thing the player can say, as the window for talking shows it (TavernAnswer.cs; decision 0145): its words, what it costs in coins (0 for nothing), which of its kind it is, and whether it can be said now.

namespace Game.Sim;

public readonly record struct TavernChoice(TavernAnswer Answer, string Words, int Price = 0, int Index = 0, bool Can = true);
