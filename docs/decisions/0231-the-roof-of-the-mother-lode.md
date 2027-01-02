# 0231 The roof of the mother lode: its ore holds it up

- Status: accepted (the mother lode is the owner's choice; that its roof comes down is ours, for him to judge)
- Date: 30 December 2026

## Context

"I want you to carefully go over each one, see what works, what is nice, and what can be improved - functionally, mechanically, interestingly" (30 December). The mother lode was useful and nothing else: one took its ore, lump after lump, and left.

## Decision

- **The ore holds the roof up.** Whatever is taken in that room, a lump or a block of its walls, is counted (`Sites.OreTaken`). At the third it groans and grit runs down. From the fifth on each brings stones down: the first right where one stands, seen by its shadow 0.95 s before it strikes. At the thirteenth it gives way: eight seconds of stones, more and more shaking, and a word that says so.
- Three or four torches still burn by the great lumps, of somebody who was here before: metal is only seen in a light.
- **Then it is down**, whoever is there or not: heaps of slate where the floor was, never on anybody nor shutting anybody in for longer than a pick takes, with what was left of the ore in them; and over the middle of the room the open sky. Earth, turf, flowers and a trunk have come down with it. What is cut there grows on, as it does in a meadow. So the greedy one pays once and gets a place that is like no other: a piece of meadow in the deep blue rock.
- Nothing is lost: what was not taken by then can be taken in peace afterwards, and it never comes down twice (the ground in the middle of the room says so; nothing else is kept).
- Which roof has lost how much, how long it has been giving way and which stones are on their way are saved and hashed with the sites.

## Consequences

- One may take four lumps and go, and come back for the rest never or often: nothing is timed until the thirteenth.
- The falling stones, their shadow and the clouds of dust (`Scene.Roof.cs`, `AirArt.Dust`) are there for any other roof.
