# 0235 What one sees of an accessory

- Status: proposed (the accessories are the owner's choice, one by one, 29 December; how they look at work is ours, for him to judge)
- Date: 30 December 2026

## Context

Decision 0211 gave the accessories their rules and sounds. Those that are a number need nothing on the screen. Those with a trick need to be seen at it, or nobody knows that they have one.

## Decision

- **The canary sits on the head of whoever wears it**, whatever hat that head has on, looks where they look and hops as they walk. When it sings, three notes go the way the ore lies, and the rock there glints for a moment, through everything between.
- **The magpie's hook** has a line: slack as it flies, tight as it pulls. **The firefly** is a light with a tail that waits for whoever follows. **The homeward bell** draws three rings, which close on whoever rings it. **The lamplighter's glove** throws a spark to where the torch then burns.
- **The echo stone**: the fifth blow has two rings, one after the other. **The thorn collar**: thorns fly from whoever struck. **The grey feather** comes down slowly beside whoever it held up; the screen no longer goes dark for that, as it did when somebody had fallen.
- They are small pictures put down pixel by pixel (`tools/mockups/trinketbits.py`), and all of it is the client's (`Scene.Trinkets.cs`).
- `TrinketFilmTests` films each of them in a room made for it (`build/shots/trinkets/film/`).

## Consequences

- An accessory to come that has a trick is a moment of `TrinketMoment` and a case there.
