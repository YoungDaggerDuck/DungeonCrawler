# m12-world: progress

## Now

Step 2: passes.

## Done

- Step 1: worlds of another version are refused on the title, untouched. `WorldJson.Format` 2 with `format` and
  `begunWith` required; `AnotherVersionException` (earlier or later) from `WorldJson.Read` and `RegionFile.Read`;
  `SavedGame` throws `WorldUnavailableException` with `SavedGame.AnotherVersion`'s sentence for both, and for a
  later region file found by `Sweep` (no new world begun beside, which changes decision 0024). Decision 0050,
  with what a policy after the first release would need. `TitleDriver` lifted out of `TitleTests` into
  `tests/Support` so `VersionTests` drives the title the same way. Commits 9615a7b, and the tests that wrote
  `begunWith` 1. Tests added: `VersionTests` (3), `SaveFormatTests.ASaveOfAnotherVersionOrOfNoWorldIsNotRead`;
  changed: `SavingTests.AWorldOfALaterGameIsRefusedAndLeftAsItIs`, `ASaveWithOnlySomeFieldsOpensWithWhatItHas`,
  `SaveRecoveryTests.ARegionFileOfALaterGameLeavesTheWorldAlone`. 383 tests green.

## Next

Steps 3 to 12 of the plan's m12 list.

## Open questions for the lead

None yet.
