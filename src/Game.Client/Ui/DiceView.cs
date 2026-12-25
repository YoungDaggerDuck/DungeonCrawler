// Draws a game of dice over the window for talking (decision 0150; Layout.Talk.cs places it; the rules are Sim/Tavern/Tavern.Dice.cs): the box with a row of pegs for each of the two, the pale ones not kept yet; what was thrown this turn, small, in a row; the die, which
// rolls over the felt and lies there; and the coins both have put down. Everything of it is read from the game, so that it is the same however often it is drawn.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class DiceView
{
    static readonly string[] adds = [.. Enumerable.Range(0, TavernDice.Most + 1).Select(static n => "+" + n)];
    static readonly Rgba turn = new(255, 226, 138), shade = new(12, 30, 26, 90);

    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, TavernVisit you, DiceGame game, FigureLook look, double clock)
    {
        GamePictures own = art.Games;
        int s = layout.Scale;
        Rect box = layout.DiceBox;
        Put(own.Box, own.Box.OriginX, own.Box.OriginY);

        // Whose turn it is is seen by whose head looks out of a bright frame.
        for (int row = 0; row < 2; row++)
        {
            (int x, int y, int wide, int high) = GamePictures.Frame(row);
            bool mine = row == 0, lit = game.Step == DiceStep.Over ? mine == game.Won : mine == game.Mine;
            if (lit)
            {
                Fill(x - 1, y - 1, wide + 2, 1, turn);
                Fill(x - 1, y + high, wide + 2, 1, turn);
                Fill(x - 1, y, 1, high, turn);
                Fill(x + wide, y, 1, high, turn);
            }
            bool shut = (clock + row * 1.7) % 4.1 < 0.13, glad = game.Step == DiceStep.Over && lit;
            if (mine)
            {
                Picture sits = art.Figure(look, Heading.South, FigurePose.Sit), closed = art.Figure(look, Heading.South, FigurePose.SitShut);
                Head(shut ? closed.Colour : sits.Colour, sits.OriginX, own.Eyes(sits.Colour, closed.Colour), 7, x, y, wide, high);
            }
            else
            {
                FolkPictures them = art.Folk.Of(you.With);
                FolkPictures.Look stands = them.Of(SpotWay.South, FolkAct.Stand), closed = them.Of(SpotWay.South, FolkAct.Shut);
                Head(glad ? them.Of(SpotWay.South, FolkAct.Glad).Colour : shut ? closed.Colour : stands.Colour, stands.OriginX, own.Eyes(stands.Colour, closed.Colour), 3, x, y, wide, high);
            }
        }

        // What is kept stands; what is not yet is pale, and trembles while it may still be lost; and when the mole has come he takes it from the last on.
        bool eaten = game.Step == DiceStep.Lies && game.Face == TavernDice.Mole, over = game.Step == DiceStep.Over;
        int risked = eaten ? (int)Math.Ceiling(game.Pot * Math.Clamp(1.15 - game.For / (Tavern.MoleLiesFor * 0.62), 0, 1)) : game.Pot;
        for (int row = 0; row < 2; row++)
        {
            int kept = row == 0 ? game.Yours : game.Theirs, all = Math.Min(TavernDice.Wins, kept + ((row == 0) == game.Mine ? risked : 0));
            for (int k = 0; k < all; k++)
            {
                (int x, int y) = GamePictures.Hole(row, k);
                bool pale = k >= kept;
                int up = pale && (int)(clock * 9 + k * 5) % 23 == 0 ? 1 : over && row == (game.Won ? 0 : 1) && (int)(clock * 14) % 24 == k ? 2 : 0;
                Put(own.Pegs[pale ? 2 : row], x, y - up);
            }
        }

        (int fx, int fy, int fw, int fh) = GamePictures.Felt;
        // What was thrown before it this turn, the first of it furthest to the west.
        int many = 0;
        for (uint q = game.Before; q != 0; q >>= 3) many++;
        for (int k = 0; k < many && !eaten && !over; k++)
        {
            int side = (int)(game.Before >> 3 * (many - 1 - k) & 7);
            if (side >= 2) Put(own.Small[side - 2], fx + 8 + 10 * k, fy + fh - 6);
        }

        // The coins on the table: both have put down as many.
        if (game.Stake > 0 && !(over && game.Won))
        {
            string coins = Figures.Of(2 * game.Stake);
            double wide = lettering.Measure(coins, s);
            Rect at = At(fx + fw - 4, fy + 4, 0, 0);
            lettering.Write(painter, coins, at.X - wide, at.Y + 7 * s, s, InterfaceArt.Gain);
            TalkView.Icon(painter, art, TalkIcon.Coin, at.X - wide - 10 * s, at.Y - s, s);
        }

        // The die: from the west over the felt in three hops, each lower; then it lies.
        double rest = fx + fw * 0.60, foot = fy + fh - 5;
        if (game.Step == DiceStep.Rolls)
        {
            double u = Math.Clamp(game.For / Tavern.RollsFor, 0, 1), far = 1 - (1 - u) * (1 - u), x = fx + 12 + (rest - fx - 12) * far, hop = u < 0.42 ? u / 0.42 : u < 0.74 ? (u - 0.42) / 0.32 : (u - 0.74) / 0.26;
            double high = (u < 0.42 ? 15 : u < 0.74 ? 8 : 3) * 4 * hop * (1 - hop);
            Shade(x, foot, 9 - high * 0.25);
            Put(own.Rolls[(int)(far * 1.7 * own.Rolls.Length) % own.Rolls.Length], x, foot - Math.Round(high));
        }
        else if (game.Face > 0 && !over)
        {
            bool lies = game.Step == DiceStep.Lies;
            Shade(rest, foot, 10);
            // The mole chews.
            Put(own.Sides[game.Face - 1], rest, foot - (eaten && game.For < 0.62 && (int)(game.For * 9) % 2 == 0 ? 1 : 0));
            if (lies && !eaten)
            {
                double v = Math.Clamp(game.For / 0.16, 0, 1);
                Rect at = At(rest + 13, foot - 12 - 3 * v, 0, 0);
                lettering.Write(painter, adds[game.Face], at.X, at.Y, s, InterfaceArt.Gain);
            }
        }

        Rect At(double x, double y, double wide, double high) => new(box.X + Math.Round(x) * s, box.Y + Math.Round(y) * s, wide * s, high * s);
        void Fill(double x, double y, double wide, double high, Rgba colour) => painter.FillRect(At(x, y, wide, high).X, At(x, y, wide, high).Y, wide * s, high * s, colour);
        void Put(Picture picture, double x, double y) => painter.DrawImage(picture.Colour, box.X + (Math.Round(x) - picture.OriginX) * s, box.Y + (Math.Round(y) - picture.OriginY) * s, picture.Colour.Width * s, picture.Colour.Height * s);
        void Shade(double x, double y, double half)
        {
            for (int k = 0; k < 4; k++) Fill(x - half + (k is 0 or 3 ? 2 : 0) + 2, y - 3 + k, 2 * half - (k is 0 or 3 ? 4 : 0), 1, shade);
        }

        // A head in its frame, its eyes a little over the middle, and as much of a hat as there is room for over the upper edge.
        void Head(PixelCanvas head, int middle, int eyes, int over, int x, int y, int wide, int high)
        {
            int first = eyes - high / 2 + 1, top = Math.Max(0, first - over), rows = Math.Min(head.Height, first + high) - top, from = Math.Max(0, middle - wide / 2), columns = Math.Min(head.Width - from, wide);
            painter.DrawImage(head, from, top, columns, rows, box.X + (x + wide / 2 - (middle - from)) * s, box.Y + (y + top - first) * s, columns * s, rows * s);
        }
    }
}
