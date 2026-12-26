# Writes what is played at the tavern into the game (decision 0150), from games.py:
#
#   src/Game.Client/Art/GameDrawings.g.cs     the die on each of its sides, and on its way; small ones; the box with its pegs
#
# Run from the repository's root:
#   python3 -W ignore tools/mockups/export_games.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import export_grove as XG  # noqa: E402
import games as G  # noqa: E402

XG.HEAD = "// Written by tools/mockups/export_games.py from games.py (25 December 2026). Never edited by hand: change that and run the script again. "

if __name__ == "__main__":
    out = [XG.HEAD + "What is played at the tavern: the pictures of Ui/DiceView.cs.", "", "namespace Game.Art;", "", "static class GameDrawings", "{"]
    out += XG.picture("Box", G.box(), note="The box the die is thrown in, with a plate for the pegs.")
    out += ["    /// <summary>In art pixels from its upper left corner: the holes, across and down; the two frames for the heads; and the felt.</summary>",
            f"    public static readonly int[] PegsX = [{', '.join(str(x + 1) for x in G.PEGX)}];", f"    public static readonly int[] PegsY = [{', '.join(str(G.RIM + y + 1) for y in G.PEGY)}];",
            f"    public const int Wide = {G.WIDE}, High = {G.DEEP_ + G.RIM}, FrameX = 9, FrameWide = 17, FrameHigh = 12, FeltX = 7, FeltY = {G.RIM + G.PLATE + 8}, FeltWide = {G.WIDE - 14}, FeltHigh = {G.DEEP_ - G.PLATE - 15};",
            f"    public static readonly int[] FramesY = [{', '.join(str(G.RIM + y - 7) for y in G.PEGY)}];", ""]
    out += XG.several("Sides", [G.die(k) for k in range(1, 6)], "The die at rest: a mole, then two to five.") + XG.several("Rolls", G.rolls(12), "The die on its way, twelve pictures: once round and a half.") + XG.several("Small", [G.small(k) for k in range(2, 6)], "What was thrown before, two to five.")
    out += XG.several("Pegs", [G.peg(k) for k in ("yours", "theirs", "risked")], "A peg of the player's, one of the other's, and one that is not kept yet.")
    while out[-1] == "": out.pop()
    open("src/Game.Client/Art/GameDrawings.g.cs", "w", newline="\n").write("\n".join(out + ["}", ""])); print("games written")
