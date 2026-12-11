// The skills page above the bag (decision 0035, Layout.Bag.cs): each skill, three to a row, with its level and a
// thin bar of how far it is to the next. The words come from Content's Skills.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class SkillsView
{
    public static void Draw(IPainter painter, Lettering lettering, Layout layout, Player player)
    {
        int s = layout.Scale;
        foreach ((Skill skill, _, string title, _) in Skills.All)
        {
            Rect at = layout.SkillRows[(int)skill];
            int level = player.LevelIn(skill);
            double progress = Skills.Progress(player.ExperienceIn(skill));
            string said = Figures.Of(level);
            double baseline = at.Y + 9 * s;
            lettering.Write(painter, title, at.X + s, baseline, s, InterfaceArt.Letters);
            lettering.Write(painter, said, at.Right - 2 * s - lettering.Measure(said, s), baseline, s, InterfaceArt.Answer);
            // The bar under the words: its trough, and as much of it lit as the skill is on its way to the next level.
            double barY = at.Bottom - 3 * s, barW = at.W - 3 * s;
            painter.FillRect(at.X + s, barY, barW, 2 * s, Palette.Stone[1]);
            int lit = Num.RoundToInt(barW / s * progress);
            if (lit > 0) painter.FillRect(at.X + s, barY, lit * s, 2 * s, InterfaceArt.Answer);
        }
    }
}
