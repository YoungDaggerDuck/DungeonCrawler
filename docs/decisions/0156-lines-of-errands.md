# 0156: Lines of errands

Status: accepted; what is asked for and what is given are the owner's to judge. Date: 25 December 2026. Adds to 0145 (talking at the tavern), 0147 (the board) and 0155 (the map, whose sheet the book shares).

## Context

The owner, 25 December 2026, 11:03: "Quest lines with some of the NPCs (e.g., fishing, finding flowers for herbologist, etc. that also rewards exploring) - i already LOVE the bounty board!"; and 11:32: "some should be "lines" where you do one thing, then they ask for next, then next, etc. Some simple, some hard, some requiring combat, some requiring exploration".

The board's notes are drawn by chance, run out, and pay coins. A line is written by hand, waits as long as one likes, and leads somewhere.

## Decision

**A line belongs to one person of the tavern and is a list of errands** (`Content/ErrandLine.cs`, `Errand.cs`), one after another. An errand asks for one thing in one of four ways (`ErrandKind`): bring so many of an item, strike down so many of a creature, go to a place, or a deed, which is anything else the world can say has been done (`Errands.Did("name")`). It holds all that is said about it, a leaf at a time, what is lent as one sets out, what is given, who takes it if that is somebody else, and what the book says afterwards. Each line is a file of its own, `ErrandLines.Who.cs`, that reads as a script.

**Nothing of it begins by itself.** Whoever has something to ask has a small sign over their head, and another when they wait for what is done. One talks to them, they tell it, one says yes or not now. A line may wait until so many errands are done (`After`) or until other lines are over (`Needs`), so that not everybody asks at once. Whoever has something to ask is at the tavern from late in the morning, and a traveller who does has a bed.

**What the world does for an errand is the errand's own code** (`Sim/Errands/Errands.*.cs`), which says what is set going as it is taken on and what it leaves behind. Generation knows nothing of errands: what an errand needs to have lie somewhere is put there while it is under way.

**One shape for all one has promised** (`Pledge`): notes of the board and errands stand in one column at the corner of the screen, at most four, and are the same gold pins on the map, with a needle while they are far. **The book** lies with the map on one sheet (M the map, J what was asked for, Tab turns over): a page for the lines, with what has come of each, and a page for the fish.

**What is given is held up one thing after another when the talk is over**, as everything that is given is (0126).

## Consequences

A new line is a file of words and, if the world has to do something for it, a file of code; the talk, the sign, the corner, the map, the book and the save need nothing. `ErrandTests.AllThatIsSaidFitsItsWindow` holds every leaf to four lines and every title to the corner's width at three sizes of window. What a line has come to is saved by its name and by how many of its errands are done, so an errand may be reworded at any time but not moved within its line without a word in `ErrandsJson`.
