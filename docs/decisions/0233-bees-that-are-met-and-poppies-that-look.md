# 0233 Bees that can be won, and poppies that look after one

- Status: accepted (both places are the owner's choice; these ways of theirs are ours, for him to judge)
- Date: 30 December 2026

## Context

The owner asked of every place what works and what can be improved (30 December). The bees' glade and the field of fire poppies looked right, but each knew one answer only: take too much and be stung; brush past and be burnt.

## Decision

- **Smoke.** A fire within two tiles of a hive (a torch does) smokes it: its bees sit about it, few and slow, and whoever takes the honey is not noticed, however much it is.
- **A flower.** E at a hive with a bloom in the hand gives it to the bees. Some of them come along for a minute and a half, round their friend, and go for whatever is after them: five of a hundred every 0.4 s, never what is asleep. They leave at the edge of water. Bees that still remember that somebody robbed them take no flower.
- They are no creature but one number of the sites' (`SiteSwarm`: where they are, how long they stay, when they can sting again), saved and hashed; what is seen of them is the client's.
- The hermit knows both, and says so on a day of his choosing.
- **Fire poppies turn their heads** after whoever comes within seven tiles, and those within three glow, the nearer the more: they are seen to know that one is there before one steps on one. The client's alone (`WorldRenderer.Leans`): nothing is decided by it.

## Consequences

- A hive carried home can be kept beside a fire.
- `WorldRenderer.Watched` says whom plants look after; whoever draws a world of their own leaves it null.
