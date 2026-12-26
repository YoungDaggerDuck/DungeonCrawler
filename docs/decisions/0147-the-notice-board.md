# 0147: The notice board, and promises

Status: accepted; the rewards are proposed, the owner's to judge. Date: 24 December 2026.

## Context

The owner: "And let's discuss interactions, trading UI, quests".

## Decision

Up to six notes hang on the board by the hearth, pinned at seven in the morning by those who are there (`Tavern.Board.cs`, `TavernWishes.cs`): at least one wish for everybody, in their own words. Whatever a note says of the world is so. The player reads them with E or a click, and says of up to three at once that they will do it.

What was asked for is given to whoever asked, by talking with them. For one who has gone, Holger takes it and pays what they left with him, so nothing anybody did is for nothing.

A promise is followed in a corner of the screen, and what is wanted is counted from the bag; nothing is taken until it is given.

## Consequences

Saved and hashed (`TavernNotesJson`). `TavernBoardTests` plays it.
