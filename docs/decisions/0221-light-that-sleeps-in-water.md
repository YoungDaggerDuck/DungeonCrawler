# 0221: Light that sleeps in water

**Status:** decided, 30 December 2026 (milestone 29; replaces what 0213 says of the blind lake)

## Context

The owner: "What is the point of the large fish in the water lake? Basically just swims into the wall? Maybe just show some nice smaller fish around in there and … something light that algae that lights up or something?"

## Decision

- **The great fish is gone.** The lake is black and full of light that sleeps, and shines where it is stirred: by a wave, a drop from the roof, a fish, a float, a foot at its edge (`OpenWater.Lights.cs`). How much each pixel is awake is kept for it, and fades in a second or two; it is shown as sparks, more of them where it is brighter, never as a haze.
- **What is in it is seen by that light alone**: shoals of small pale fish that draw it after them and come to a float, small lanterns that open and close, weed along the shores through which it runs in long waves; and what lies on the bottom, broken pillars and a chest, for as long as a ring goes over it.
- **Light weed** grows round it and can be taken home and set anywhere: dim until somebody goes by, and then it lights, and the next, and the next (`Scene.Lake.cs`).
- **The chest is had with a line.** A float that comes down within a tile and a half of it has hold of it (`Sites.SunkenAt`), and whoever pulls for some ten seconds has it on the shore beside them, whole (`Sites.HaulsUp`).

## Consequences

- All but the chest and the weed's tiles is the client's.
- Every lake has one chest, and an old rod reaches it from somewhere on the shore (`SiteTests.AChestIsPulledUpOutOfTheBlindLake`).
