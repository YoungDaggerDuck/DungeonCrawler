// What of a picture is inside a block and not seen (decision 0201): what somebody holds, swung or held out beside a wall. A wall counts as higher than anybody reaches (the owner, 29 December 2026: "the wall should be relatively tall so to speak?"), so whatever is past its edge is in it. Scene.Player.Room.cs
// works it out, and the renderer draws such a picture without it (WorldRenderer.DrawStanding).

namespace Game.Rendering;

/// <summary>Of the picture's columns before From nothing is seen from the row FromRow down; of To and those after it nothing from the row ToRow down. Nothing is cut where Cuts is false.</summary>
public readonly record struct RockCut(bool Cuts, int From, int FromRow, int To, int ToRow);
