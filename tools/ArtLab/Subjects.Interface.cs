// Our interface as the lab sees it (Subjects.cs is the hub): painted on the CPU by the game's own views
// (Game.Client's Ui), in a window of 320 by 180, where the interface's scale is 1 and each pixel is one of its
// art pixels. The heads-up display over the black of the cave and over a lit clay floor; the bag open; the
// crafting window beside it, in a window wide enough for both (CraftWide); the chat; the pause menu; the title
// menu and its new-world page; the hotbar and the health bar cut out, to stand beside the references' own; and
// the interface's own pictures. How the interface looks is the owner's to judge: these are for the sheet and the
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

    /// <summary>The window the crafting window is painted in: wide enough for it beside the bag at a scale of 1.</summary>
    public const int CraftWide = 400, CraftHigh = 225;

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
            Ui("crafting-open", "hud", Screen(art, lettering, clay, Keys.C, CraftWide, CraftHigh)),
            Ui("title", "hud", Title(lettering, clay, newWorld: false)),
            Ui("title-new-world", "hud", Title(lettering, clay, newWorld: true)),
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
    static PixelCanvas Screen(ArtLibrary art, Lettering lettering, PixelCanvas? under, Keys? pressed = null, int wide = UiWide, int high = UiHigh)
    {
        GameSession session = NewGame.Start(1);
        session.Player.Bag.Add(Items.Stone, 30);
        session.Player.Bag.Add(Items.Earth, 64);
        session.Player.Bag.Add(Items.Moss, 12);
        session.Player.Bag.Add(Items.Wood, 9);
        var ui = new Interface();
        ui.Attach(session);
        ui.LayoutFor(wide, high);
        ui.Notes.Take(new Note(NoteKind.Took, Item: Items.Earth, Count: 5));
        ui.Notes.Take(new Note(NoteKind.TooHard, "Too hard for the wooden pick."));
        var input = new InputState();
        if (pressed is { } key)
        {
            input.Feed(new InputFrame { Keys = new HashSet<Keys> { key }, MouseX = wide / 2, MouseY = 20 });
            ui.Update(input, 1.0 / 60);
            ui.LayoutFor(wide, high);
            if (key == Keys.Enter) input.Feed(new InputFrame { Typed = "/give torch 3", MouseX = wide / 2, MouseY = 20 });
            else input.Feed(new InputFrame { MouseX = wide / 2, MouseY = 20 });
            ui.Update(input, 1.0 / 60);
        }
        PixelCanvas canvas = Background(under, wide, high);
        ui.Draw(canvas, lettering, art, new Notices(), new View(wide, high, 1, 0, 0), (wide / 2, 20));
        return canvas;
    }

    // A window of the lab's size, black (the unseen) or a background repeated.
    static PixelCanvas Background(PixelCanvas? under, int wide, int high)
    {
        var canvas = new PixelCanvas(wide, high);
        if (under == null) canvas.FillRect(0, 0, wide, high, Palette.Void);
        else
            for (int y = 0; y < high; y += under.Height)
                for (int x = 0; x < wide; x += under.Width)
                    canvas.DrawImage(under, x, y);
        return canvas;
    }

    // The title menu over a background, its main page or its new-world page.
    static PixelCanvas Title(Lettering lettering, PixelCanvas under, bool newWorld)
    {
        var menu = new TitleMenu { CanContinue = true };
        if (newWorld) menu.NewWorld("world-2", 1807);
        else menu.Main();
        PixelCanvas canvas = Background(under, UiWide, UiHigh);
        TitleView.Draw(canvas, lettering, Layout.For(UiWide, UiHigh), menu, new Notices(), 0);
        return canvas;
    }
}
