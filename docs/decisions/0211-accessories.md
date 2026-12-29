# 0211: Accessories

Date: 29 December 2026. Status: the owner's choice of twenty-four, one by one (18:32 to 18:48); the code built, their pictures and their views on screen to be shown him.

## Context

The owner: "more chests around these with eg accessories and other stuff (think of terraria many accessories and natural chests)", and of the first list: "Some should also just give e.g., move speed and defense".

## Decision

**Four are worn at once, in the slots there are** (`Wear.Accessory`), beside two rings and the armour. **What one does is numbers on its item's line** wherever a number is enough (`Content/Trinkets.cs`), asked with `Bag.Of(k => …)` as rings are asked; sixteen are that and no more. **Eight have a trick**, which is `Sim/Trinkets`: the magpie's hook, the lamplighter's glove, the canary, the echo stone, the thorn collar, the slime button, the grey feather, the raven mask. What is under way of a trick is saved and hashed (`trinkets` in `world.json`).

**Out, at his word**: the grasshopper leg (the Stranger's cloak leaps already), skipping boots, mole mitts, bottled gale: too strong. **The homeward bell is an item one keeps, and the firefly jar one that is used up.**

## Consequences

- Each is found in the chests of the lands (decision 0212), none is made. Some lie at one site alone.
- Later: "at some point let's research ALL terraria, starbound, core keeper accessories and create many many more" (`docs/ideas.md`).
