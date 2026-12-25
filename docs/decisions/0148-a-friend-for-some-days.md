# 0148: A friend for some days

Status: accepted; the numbers are proposed, the owner's to judge. Date: 24 December 2026.

## Context

The owner: "some can be paid to follow you and help you in battle for a few days!"

## Decision

**Six can be hired**, one at a time, for one to three days, for 5 to 10 coins a day (`Friends.cs`), each with a way of their own: Signe stands before the player with sword and shield; Rune shoots from as far off as he can; Dagny strikes with her pick, digs along and carries light; Ulf brings both fists down and draws everything to himself; Freja strikes nothing and heals; Villads raises his staff and one of five things happens.

**They follow along the very steps the player took** (`Company.Walks.cs`), so there is no way they cannot go. Left behind for good, they are beside the player again a moment later. While the player stands still they stand to a side, never before them, where they would hide them.

**Nobody dies of being the player's friend.** Beaten, they sit down on the ground and get up again.

**At the tavern they sit down with the player** (`Tavern.Along.cs`), on the nearest free seat of the same company or on one near by, and for as long as the player sits they are one of the guests again: served with the player, talked with, drawn as everybody is. They get up as the player does. Nobody sits down with the Stranger. If their time is up meanwhile, they sit on.

They are a being like any other (`Being`): creatures go for whichever of the two is nearer, weighed by how much each draws.

## Consequences

While nobody walks with the player nothing in the simulation is other than it was. Saved (`FriendJson`) and hashed. `FriendTests` holds each one's way, `TavernFriendTests` plays it from the talk into the world.
