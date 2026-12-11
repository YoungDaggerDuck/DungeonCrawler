# 0036: Recipes are a table; a making is an order; a station is found by nearness

- **Status:** accepted
- **Date:** 2026-12-11

## Context

The guide's step 10 ends with crafting: "a scripted test crafts a pickaxe by clicking". The guide's rules
say what a kind of thing is goes in a table (§8.1, §8.2), content names things by string, and the interface's
changes to the world go through the simulation's own steps (§9; decision 0028, orders). The model makes some
things by hand and most at a station placed in the world.

## Decision

- **A recipe is a line in a table** (`Content/RecipeKind.cs`, `Content/Recipes.cs`): its name, the item it
  makes and how many, what it needs (items by name, and how many), and the station it is made at (a tile's
  name, or "" for by hand). A test checks every name is answered, every product has its picture, nothing is
  made from nothing, and no item leads back to itself through the recipes (so no run of makings multiplies
  anything).
- **Crafting is a system of the session** (`Sim/Crafting.cs`). A making is an order, `Order.Craft(recipe,
  times)`, carried out at the start of the next tick, before the player moves: as many times as asked, or as
  can be made. It takes what is needed from the slots, the bag's rows before the hotbar and the last slots
  first, and the slot held last of all (`Bag.TakeOut`), so that what is in the hand is touched only when
  nothing else will do; the lifted stack is never taken, nor what is worn (the gear slots, from
  `Bag.FirstGear`: `Bag.CountInSlots` and `TakeOut` look at the forty slots alone). What is made goes into the bag
  as anything taken up does; what finds no room is laid at the player's feet. The player is told what was made
  (`NoteKind.Made`) or why nothing was (`NoteKind.CannotMake`: no station near, or how much more of what is
  needed), and the session sounds "craft".
- **A station is near if a tile of its kind stands within 4 tiles** of the player, middle to middle
  (`Crafting.Within`, by feel). It is worked out from the tiles each time it is asked: nothing is kept, saved
  or hashed, so a station dug up or walked away from simply stops being near. The window does not have to be
  opened at the station: walking away greys its recipes.
- **The preview shows makings** (`Orders.Preview`): whether a recipe can be made depends only on the bag,
  where the player stands and crafting's level, and no tick moves the player or trains crafting before the
  orders run, so the interface draws the bag as the making will leave it. Only the tick tells and sounds.
- **Crafting is a skill** (decision 0035's table, appended last, since saves key experience by name): each
  making trains it, 3 experience a making whatever its count (two torches are one; Make 5 is five), given once
  the tick's orders are done (`Crafting.Settle`), so every making of a tick, and the preview, see one level. A
  level gives a little: a station may stand 4% farther off a level (`Skills.CraftingPerLevel`). **It locks
  nothing**: no recipe waits on a level, so the first loop can never be shut; whether levels should open
  recipes is the owner's to decide.
- **The first things to wear are made at the workbench** (decision 0034's pieces): a moss hood (3 moss, 1
  wood), a moss tunic (5 moss, 2 wood), moss leggings (4 moss, 1 wood) and a pebble charm (3 stone, 1 moss), of
  the moss a mossback leaves and what the first loop gives.

## Consequences

- Nothing new is saved but crafting's experience, with the other skills: recipes are content, stations are
  tiles, and the bag was saved already. Save, load and play on still equals playing straight through with
  makings in it (`CraftingTests`).
- A recipe needing a station that can be several tiles (a furnace of four) works unchanged: any of its tiles
  counts.
- Orders are input: a click on Make that finds nothing to make changes nothing but a note.
