// A bird leaving a perch (decision 0102): the tree, where on its crown it sat (across, and height over the tree's foot, in
// art pixels), and whether it went in fright. Flock notes them each frame; Leaves shakes a leaf or a few from the tree.

namespace Game.Life;

public readonly record struct TakeOff(Roost Tree, double X, double H, bool Fright);
