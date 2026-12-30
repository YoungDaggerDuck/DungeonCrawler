# 0220: A spring is a kettle

**Status:** decided, 30 December 2026 (milestone 29; adds to 0213)

## Context

The owner, having seen the hot spring in the film: "lava rocks glitch at player near hot springs. Why is there a beetle in the springs?", and of all the places: "functionally, mechanically, interestingly". One sat in it and hearts came back; that was all.

## Decision

- **No beast lies in a hot spring.** The warm lagoon keeps its own.
- **Whatever has a savour can be thrown in** (E, with it in hand), by the hermit's own table (`Brews.Savour`): what does what in his kettle does it here. From where it falls the water takes its colour, all of it, for five minutes; thrown in again, another takes its place.
- **Whoever sits in it for three and a half seconds has it in them** then, for as long as a strong brew (`Brews.LastsLong`), in words that say so.
- **The water gives light, in the colour it has** (`WorldRenderer.Waterlight.cs`, every other tile of it): the whole cave turns with it as the cloud spreads.
- What is in a spring is kept by `Sites` (`SiteSteep`), saved and hashed. The colour is `OpenWater.Steep.cs`: the same bottom seen through the same depths in other tones, laid over the clear water a pixel at a time as the cloud reaches it.
- **A thing over several tiles is never laid in halves**: `SiteTests.WhatIsBroadIsNeverLaidInHalves` looks at every structure there is. The rocks that were cut were stands of columns, two tiles broad, laid by one.
