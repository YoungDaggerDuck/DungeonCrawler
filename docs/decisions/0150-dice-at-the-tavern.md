# 0150: A game of dice at the tavern

Status: accepted; its look, its words and Gudrun's die are for the owner to judge. Date: 25 December 2026.

## Context

The owner: "Super engaging, nice, amazing and cozy place! Social and alive with NPCs also talking to each other and doing stuff!", and of the travellers: "(and the travelers can also sometimes trade or have other interactions!)". A table for dice stood in the hall, and nobody could play at it.

## Decision

**Hungry Mole** (`Content/TavernDice.cs`, `Sim/Tavern/Tavern.Dice.cs`): a die with four numbers (2 to 5) and two moles. One throws as long as one dares; what lies there is added up; a mole eats all that has not been kept. Twenty wins. All of its rules fit in the four short sentences she says.

- **Two moles, not one.** With one mole among six it is best never to keep before twenty (simulated: the game then has no choice in it). With two it is best to keep at nine or ten, and either side of that is a mistake one can feel. Played by the book the player wins 53 to 67 games in 100, by whom they play.
- **Whom one plays**: whoever at the table plays (`TavernDice.Dares`): each keeps at a number of their own, Gudrun at the best one. Whoever sits down at the dice table alone is soon joined. A friend who has sat down with the player can be played too.
- **For nothing, two, five or ten coins.** Nobody loses more than three games a day to the player (`Purse`): it is a pastime, and no mine for coins.
- **Gudrun's die**: beaten three times for coins, she gives it: a trinket (`ItemKind.Spares`): one last blow in six leaves a heart.
- **A game is about forty seconds** and is played in the talk window, whose lower part it uses, with a box for the pegs over it (`Ui/DiceView.cs`, `Layout.DiceBox`). E throws. The player is never covered (0027).

What is thrown comes from the tavern's own chance, is decided in the tick it is thrown in, and is saved and hashed with all the rest of a talk (`TavernVisitJson`): a world opened with a die on its way plays on as it would have.

## Consequences

The pictures are `tools/mockups/games.py`, written by `export_games.py`. A second game at a table is another page of the talk window (`TavernPage`), with steps of its own.
