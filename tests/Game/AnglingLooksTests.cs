// How fishing looks (decision 0157): pictures for the eye, and that every fish has all of its own.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Tests.Game;

public static class AnglingLooksTests
{
    [Test]
    public static void EveryPoseOfTheExplorer()
    {
        var art = new ArtLibrary();
        FigurePose[] poses = [FigurePose.Stand, FigurePose.Out, FigurePose.Bear, FigurePose.Draw, FigurePose.Cheer, FigurePose.Blow, FigurePose.Blow2, FigurePose.Blow4, FigurePose.Blow6, FigurePose.Blow8];
        var sheet = new PixelCanvas(48 * poses.Length, 52 * 4);
        sheet.FillRect(0, 0, sheet.Width, sheet.Height, Rgba.Hex("#4a5a3c"));
        for (int h = 0; h < 4; h++)
            for (int k = 0; k < poses.Length; k++)
            {
                Heading heading = (Heading)h;
                Picture figure = art.Figure(FigureLook.Player, heading, poses[k]);
                int x = 48 * k + 24, y = 52 * h + 44;
                sheet.DrawImage(figure.Colour, x - figure.OriginX, y - figure.OriginY, figure.Width, figure.Height);
                (int hx, int hy, bool beyond) = art.Figures.Hand(heading, poses[k]);
                sheet.FillRect(x + hx, y + hy, 1, 1, beyond ? Rgba.Hex("#00ffff") : Rgba.Hex("#ff00ff"));
            }
        Repo.SaveShot("fishing/poses.png", Pixels.Enlarged(sheet, 2));
    }
}
