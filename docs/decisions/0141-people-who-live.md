# 0141: People who live: days, visits, and what one does next

Status: accepted. Date: 24 December 2026.

## Context

The owner: "Actual lively NPCs that come and go, stay random time from 1-4 days! ... alive with NPCs also talking to each other and doing stuff! ... This will make the game extremely engaging and feel alive with REAL people almost!!"

## Decision

**A calendar.** A day is twenty minutes of play (`Calendar`). Its hours are not of one length: an evening is long and a night is short, for an evening is when most happens. It is worked out from the seconds played and those slept away, so nothing of it is saved but the latter.

**Forty-one people**, a line each in `Folks.cs`: the house (Holger, Liv, Berit, Nils, Ebbe), those who live near and come of an evening, those who travel, and the Stranger. A line says when they sleep, how they walk, what they like and with whom.

**Who is there is asked, not kept.** A bed is written down as it is taken (`TavernState.Stays`): each day at noon somebody may take a free one, for one to four days, somebody who has not been there for a while. Everything else (who comes on which evening, when each gets up, who is out for the day) is settled by the world's number, the person and the day (`Lot`), so it can be asked at any time and is always the same.

**What somebody does next** is weighed when what they were at has lasted (`Tavern.Rounds.cs`): what draws one there at this hour, how much they like it, whom they would sit with, how far it is, what they did just before; and chance has a say. There are no lists that people run by. Two who are fond of each other end up at one table, a game that lacks somebody draws them, and when Ebbe plays the floor fills.

**The house works**: Holger pours, Berit cooks, Liv carries what was poured to whoever has waited longest, Nils lights the lamps and puts them out, Ebbe plays and rests.

**Those who trade have the stalls in the yard** (`Tavern.Stalls.cs`): of a morning they lay out what is theirs, each something else (`tools/mockups/tavern_wares.py`), stand by it, go off for a while, and have packed it up before dusk. There are two stalls and often more who trade: then whoever has stood by theirs for a while packs up for the next. Whose things lie on a stall is in the state.

**They are there only while the player is near.** Whoever comes back finds everybody where they would be by then. So whatever is to outlast a visit is in the state apart from its people.

**They walk by a map of the plan** (`TavernMap`), look only up, down or to a side, and step aside to their right when they meet; whoever sits is in nobody's way. They come up the road and go down it: nobody is there all at once, or gone, but the Stranger.

## Consequences

It is all in the simulation: saved (`TavernJson`), hashed (`Tavern.Mixed`), the same at each run. `TavernLifeTests` plays evenings: the hall is full (13 and more), nobody shares a stool, whoever sits is asked and served at every one of the seats, nobody is stuck, and nobody vanishes.
