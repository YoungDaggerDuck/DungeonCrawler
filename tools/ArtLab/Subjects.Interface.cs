// Our interface as the lab sees it (Subjects.cs is the hub): painted on the CPU by the game's own views
// (Game.Client's Ui), in a window of 320 by 180, where the interface's scale is 1 and each pixel is one of its
// art pixels. The heads-up display over the black of the cave and over a lit clay floor; the bag open; the
// chat; the pause menu; the hotbar and the health bar cut out, to stand beside the references' own; and the
// interface's own pictures. How the interface looks is the owner's to judge: these are for the sheet and the
// rules (Lab.cs), and their measures are shown, not scored.

using Engine.Graphics;
using Engine.Input;
using Engine.Text;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Microsoft.Xna.Framework.Input;

namespace ArtLab;

public static partial class Subjects
{
    /// <summary>The window the interface is painted in for the lab: its scale there is 1.</summary>
    public const int UiWide = 320, UiHigh = 180;

    static readonly Lazy<Font> InterfaceFont = new(() => Font.Load(PathOf("assets", "fonts", "Tiny5.ttf")));

    public static List<Subject> Interface(ArtLibrary art)
    {
        var lettering = new Lettering(InterfaceFont.Value);
        PixelCanvas clay = Under(Floor('.'), TorchLight);
        PixelCanvas onBlack = Screen(art, lettering, null), onClay = Screen(art, lettering, clay);
        Layout layout = Layout.For(UiWide, UiHigh);
        var subjects = new List<Subject>
        {
            Ui("hud-on-black", "hud", onBlack),
            Ui("hud-on-clay", "hud", onClay),
            Ui("bag-open", "hud", Screen(art, lettering, clay, Keys.Tab)),
            Ui("chat-open", "hud", Screen(art, lettering, clay, Keys.Enter)),
            Ui("paused", "hud", Screen(art, lettering, clay, Keys.Escape)),
            Ui("hotbar", "hotbar", Part(onBlack, (int)layout.Hotbar.X, (int)layout.Hotbar.Y, (int)layout.Hotbar.W, (int)layout.Hotbar.H)),
            Ui("bars", "bars", Part(onBlack, (int)layout.Hearts.X, (int)layout.Hearts.Y, (int)layout.Hearts.W, (int)(layout.Droplets.Bottom - layout.Hearts.Y))),
        };
        foreach (InterfacePicture picture in Enum.GetValues<InterfacePicture>())
            subjects.Add(Ui(picture.ToString().ToLowerInvariant(), "part", art.Interface(picture)));
        return subjects;

        static Subject Ui(string name, string kind, PixelCanvas picture) => new(name, "interface", kind, picture) { Ours = true };
    }

    /// <summary>The letters the interface writes with, for the rules.</summary>
    public static Lettering InterfaceLettering => new(InterfaceFont.Value);

    // A window of the start of seed 1, a few things carried and a note shown, over a background (black, the
    // unseen, if none), with a key pressed first if one is given: Tab opens the bag, Enter the chat, Escape pauses.
    static PixelCanvas Screen(ArtLibrary art, Lettering lettering, PixelCanvas? under, Keys? pressed = null)
    {
        GameSession session = NewGame.Start(1);
        session.Player.Bag.Add(Items.Stone, 30);
        session.Player.Bag.Add(Items.Earth, 64);
        session.Player.Bag.Add(Items.Moss, 12);
        var ui = new Interface();
        ui.Attach(session);
        ui.LayoutFor(UiWide, UiHigh);
        ui.Notes.Take(new Note(NoteKind.Took, Item: Items.Earth, Count: 5));
        ui.Notes.Take(new Note(NoteKind.TooHard, "Too hard for the wooden pick."));
        var input = new InputState();
        if (pressed is { } key)
        {
            input.Feed(new InputFrame { Keys = new HashSet<Keys> { key }, MouseX = UiWide / 2, MouseY = 20 });
            ui.Update(input, 1.0 / 60);
            if (key == Keys.Enter) input.Feed(new InputFrame { Typed = "/give torch 3", MouseX = UiWide / 2, MouseY = 20 });
            else input.Feed(new InputFrame { MouseX = UiWide / 2, MouseY = 20 });
            ui.Update(input, 1.0 / 60);
        }
        var canvas = new PixelCanvas(UiWide, UiHigh);
        if (under == null) canvas.FillRect(0, 0, UiWide, UiHigh, Palette.Void);
        else
            for (int y = 0; y < UiHigh; y += under.Height)
                for (int x = 0; x < UiWide; x += under.Width)
                    canvas.DrawImage(under, x, y);
        ui.Draw(canvas, lettering, art, new Notices(), new View(UiWide, UiHigh, 1, 0, 0), (UiWide / 2, 20));
        return canvas;
    }
}
