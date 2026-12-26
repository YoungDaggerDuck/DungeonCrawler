// A place in the hall of the tavern to hide in when the Stranger gets up (decision 0149): TavernHides.cs lists them.

namespace Game.Content;

/// <param name="X">Where somebody is who hides there, in pixels from the hollow's north-west corner; and the line it is drawn on.</param>
/// <param name="FromX">The tile they come to it from.</param>
public readonly record struct TavernHide(TavernHideKind Kind, double X, double Y, double Line, SpotWay Way, int FromX, int FromY);
