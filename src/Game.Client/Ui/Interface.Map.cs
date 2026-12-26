// The player's map, as the interface works it (Interface.cs is the hub; the pages behind it are Interface.Book.cs's; decision 0155; the owner, 25 December 2026: "I think the map should be something you always have (om M click)"). M, or the gamepad's left stick pressed down, takes it out and puts it away; so do
// Escape and B put it away. The world stands still meanwhile. The mouse drags it, the wheel goes nearer and further where the pointer is, the arrows and W A S D move it, Space goes back to the player, a click sets a mark of their own or takes it away; on the gamepad the sticks
// move it, the cross goes nearer and further, A marks what is in the middle.
//
// A mark is set at once, not by an order: the map decides nothing in the world, and the world stands still.

using Engine;
using Engine.Input;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Game.Ui;

public sealed partial class Interface
{
    /// <summary>How fast the keys and the sticks move the map, in its own pixels a second; and how far, in window pixels, a press may stray and still be a click.</summary>
    public const double MapPace = 260, MapStrays = 4;

    // The place in the middle of the sheet, in tiles; how near it is looked at (MapSheet.Zooms); and the drag there is.
    double mapX, mapY;
    int mapZoom = 1;
    bool mapPressed, mapDragged;
    int pressX, pressY, dragX, dragY;

    MapView? map;

    /// <summary>True while the map is out.</summary>
    public bool MapOpen => (open & Open.Map) != 0;

    /// <summary>True while the world stands still: paused, or behind the map.</summary>
    public bool Still => (open & (Open.Paused | Open.Map)) != 0;

    /// <summary>How the map lies: the tile in its middle, and how many of its pixels a tile has.</summary>
    public (double X, double Y, int Zoom) MapAt => (mapX, mapY, MapSheet.Zooms[mapZoom]);

    void OpenBook(BookPage page)
    {
        ShutBag();
        (mapPressed, mapDragged) = (false, false);
        Centre();
        (Page, bookChosen) = (page, -1);
        open |= Open.Map;
        Sound(UiSounds.Paper);
        Relayout();
    }

    void ShutMap()
    {
        open &= ~Open.Map;
        Sound(UiSounds.Paper);
        Relayout();
    }

    void Centre() => (mapX, mapY) = (session!.Player.Body.X / World.TS, session.Player.Body.Y / World.TS);

    // A frame of the map's input. It takes everything.
    Taken MapInput(InputState input, double seconds)
    {
        int s = Layout.Scale, zoom = MapSheet.Zooms[mapZoom];
        Hover = Spot.World;
        double dx = (input.Down(Keys.Right) || input.Down(Keys.D) ? 1 : 0) - (input.Down(Keys.Left) || input.Down(Keys.A) ? 1 : 0), dy = (input.Down(Keys.Down) || input.Down(Keys.S) ? 1 : 0) - (input.Down(Keys.Up) || input.Down(Keys.W) ? 1 : 0);
        dx = Math.Clamp(dx + input.LeftStick.X + input.RightStick.X, -1, 1);
        dy = Math.Clamp(dy + input.LeftStick.Y + input.RightStick.Y, -1, 1);
        (mapX, mapY) = (mapX + dx * MapPace * seconds / zoom, mapY + dy * MapPace * seconds / zoom);
        if (input.Pressed(Keys.Space) || input.Pressed(Keys.Home) || input.Pressed(Buttons.Y)) Centre();

        // Nearer and further: what is under the pointer stays there.
        int nearer = input.WheelNotches + (input.Repeated(Keys.OemPlus) || input.Repeated(Keys.Add) || input.Pressed(Buttons.DPadUp) ? 1 : 0) - (input.Repeated(Keys.OemMinus) || input.Repeated(Keys.Subtract) || input.Pressed(Buttons.DPadDown) ? 1 : 0);
        if (nearer != 0)
        {
            (double atX, double atY) = input.WheelNotches != 0 ? MapTile(input.MouseX, input.MouseY) : (mapX, mapY);
            int was = zoom;
            mapZoom = Math.Clamp(mapZoom + Math.Sign(nearer), 0, MapSheet.Zooms.Length - 1);
            zoom = MapSheet.Zooms[mapZoom];
            (mapX, mapY) = (atX + (mapX - atX) * was / zoom, atY + (mapY - atY) * was / zoom);
            if (was != zoom) Sound(UiSounds.Click);
        }

        if (input.Pressed(MouseButton.Left) && Layout.Map.Contains(input.MouseX, input.MouseY)) (mapPressed, mapDragged, pressX, pressY, dragX, dragY) = (true, false, input.MouseX, input.MouseY, input.MouseX, input.MouseY);
        if (mapPressed && input.Down(MouseButton.Left))
        {
            mapDragged |= Math.Abs(input.MouseX - pressX) > MapStrays || Math.Abs(input.MouseY - pressY) > MapStrays;
            if (mapDragged) (mapX, mapY) = (mapX - (input.MouseX - dragX) / (double)(s * zoom), mapY - (input.MouseY - dragY) / (double)(s * zoom));
            (dragX, dragY) = (input.MouseX, input.MouseY);
        }
        else if (mapPressed)
        {
            mapPressed = false;
            if (!mapDragged) MarkMap(MapTile(pressX, pressY));
        }
        if (input.Pressed(Buttons.A)) MarkMap((mapX, mapY));

        // It goes no further than a sheet's half past what has been seen.
        if (session!.Chart.Bounds is var (bx, by, wide, high))
            (mapX, mapY) = (Math.Clamp(mapX, bx, bx + wide), Math.Clamp(mapY, by, by + high));
        return Taken.Pointer | Taken.Keyboard | Taken.Numbers | Taken.Wheel | Taken.Pad | Taken.Sticks | Taken.Interact;
    }

    void MarkMap((double X, double Y) at)
    {
        // As near to a mark as its pin is broad counts as on it.
        session!.Chart.Mark(Num.FloorToInt(at.X), Num.FloorToInt(at.Y), Math.Max(1, 6 / MapSheet.Zooms[mapZoom]));
        Sound(UiSounds.Click);
    }

    /// <summary>The place of the world, in tiles, that a point of the window shows while the map is out.</summary>
    public (double X, double Y) MapTile(double x, double y)
    {
        double per = Layout.Scale * MapSheet.Zooms[mapZoom];
        return (mapX + (x - Layout.Map.CenterX) / per, mapY + (y - Layout.Map.CenterY) / per);
    }
}
