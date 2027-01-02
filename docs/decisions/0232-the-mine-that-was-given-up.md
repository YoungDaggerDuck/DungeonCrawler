# 0232 The mine that was given up: boards on the line, and rails that end over nothing

- Status: accepted (the old mine and its cart are the owner's choice; the boards and the leap are ours, for him to judge)
- Date: 30 December 2026

## Context

The ride through the old mine was good from the first film on, but it was the same from one end to the other, and nothing in it asked anything of whoever rode. "I want you to carefully go over each one, see what works, what is nice, and what can be improved" (the owner, 30 December).

## Decision

- **Every mine was given up somewhere on its line** (`Mined.GivenUp`: the last corner, going in, where a gallery that runs down turns into one that runs across; chosen before niches and halls are dug, and so found in all of 400). Before the corner the gallery is **boarded up** from rock to rock, with a cross in chalk, and the rails go on under it. Behind the corner **the floor has fallen in**: three tiles of nothing where the rails were, with a ledge along the back for whoever walks.
- **A cart goes through the boards**: at once if it is pushed (138 art pixels a second; by itself it runs 118), else it runs into them and they crack, and the second time they give. **It flies over the hole** from 104 on, some fourteen pixels high, and comes down on the rails behind; slower, it stops where they end. In the air nothing can be done about it. It flies back the same way.
- On foot, a pick takes the boards down, and the ledge leads past the hole. So nothing of a mine is shut off from anybody.
- There are no lamps from before the boards until behind the hole: that is where they stopped hanging them.
- `Ride` says over how many tiles it flies and which of them it is over (saved and hashed); how high it is follows from that. Any rails a player lays fly over holes and through boards the same way.

## Consequences

- What lies in the last chamber, the chest and the pick in the stone, is now what nobody came back for.
- Whoever builds a line of their own can leave a hole in it.
