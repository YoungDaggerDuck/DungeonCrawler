# 0145: The player at the tavern: sitting, ordering, talking, sleeping

Status: accepted. Date: 24 December 2026.

## Context

The owner: "Player should be able to sit at benches and table!", "Can chat, some want to trade". And of the Blushgrove: "I also want the player to have to interact instead of things happening by themselves. Click E ... (og click the thing itself?)."

## Decision

**Everything answers to E or a click on the thing itself** and is offered in one place (`Tavern.Uses.cs`): a person, a free seat, what stands before one, the board, the mole, the bed.

**Sitting** leads the player to the seat and back to where they stood; they get up as soon as they mean to go. At a table somebody of the house comes and asks. What was ordered is brought by whoever serves, and drunk or eaten in three goes, each of which gives health; good food goes on for a while. The first mug of a day is on the house. A bed costs 6 coins, a round for all 20, and a night in the bed makes it morning.

**Talking** is a window at the foot of the screen that never covers the player: a portrait, what is said, and up to five things to answer, worked out from who they are and how things stand (`Tavern.Talk.cs`). An answer is an order (`Order.Say`). They remember how often one has met and what one has done for them (`TavernTie`).

## Consequences

Saved and hashed (`TavernVisitJson`). `TavernYouTests` plays an evening with keys and the pointer alone.
