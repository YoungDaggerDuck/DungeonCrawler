# 0264: A captain who lets others go first, and comes up behind one

- **Status:** accepted
- **Date:** 1 January 2027
- **Amends:** 0216 (the raven thieves' numbers, their captain), 0259 (being somewhere else)

## Context

The owner, 31 December 2026, of the goblins: "A camp and a boss should be an actually tough fight that people can lose"; and of the plan for the night, the raven camps the same way. A camp of thieves with its captain cost somebody in copper two to four hearts, in iron one. Their captain was a thief with more health, and nobody could have told him from the goblins' chief by how he fought.

## Decision

**The thieves are worth more**: more health, harder and quicker stabs, bolts that reckon with where one is going, a brute whose club glints before it comes down, and four of them make three come at one at once (`Throng`).

**The captain is not the chief.** The chief stays in his hut and then stands in the middle and lets things happen to him; the captain is quick, and never where one looks.

- **He leaves it to the others** for as long as more than two of them are on their feet and he is hardly hurt (`CreatureKind.LetsOthers`, `Aside`): he stands well off, his head on one side, and now and then throws in a fan of five feathers, with room between them for one who stands right. It is worked out afresh each tick, before anybody steps, so nothing of it is kept. Whoever wants him sooner goes and gets him.
- **Then he fences**: a cut with one or two more on its heels, and a lunge from five tiles off straight through where one stands, after which his back is to one.
- **Below three quarters of his health he is suddenly behind one** (`MoveKind.Behind`, `States/Blink.cs`): gone in a burst of feathers, which gather at the place where he will be, and he cuts at once. From the burst to the blade there are seven tenths of a second to turn round or go.
- No blow stops him, and at half he calls two thieves out of the dark (`Roars`: a caw).

What is seen of it is small quills, those the Stranger has, near black (`Scene.Rooks.Captain.cs`, `QuillArt.Dark`).

## Consequences

- Measured as in 0263, in six worlds: the camp costs 19 to 31 hearts in copper (all lost), 8 to 14 in bronze (half lost), 6 to 8 in iron (none lost). A little less than the goblins', and quicker over.
- How one bears oneself is asked with `mob.Manner`, never `mob.Kind.Manner`, wherever it may change in a fight.
- Any great foe with people of its own may have `LetsOthers`.
- `CaptainTests` holds what he does, that he keeps out of it, and that he is where one does not look.
