# m11-sound: answers to review 3

Review 3 (`review-3.md`) found no must and no should, and two nits.

- **A song number of -2 means a quick stop. Fixed.** `MixOrder.Song` takes any number below 0 as -1, the one
  silence (a fade of 2 s), so the mixer's own quick stop (`QuickSilence`, -2) cannot be asked for by a song
  number. Test: a line of `MixerTests.AFullQueueRefusesAnOrderRatherThanWait`.
- **A commit called "wip".** Granted: `8f2f30c` holds round 2's code under "wip", and `01eb951` its docs; it was
  pushed before it could be squashed, and history is not rewritten here. A squash merge of the pull request, the
  lead's choice, would tidy it.
