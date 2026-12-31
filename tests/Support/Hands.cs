// The second play helper (engine guide §11): the interface and the controls over a session. A test with
// Hands plays as a player does, with keys, a pointer and a gamepad, a frame at a time, through the very code
// the window runs (Game.Client's Playing): the hardware's state goes in as plain data, and the interface,
// the controls, the ticks and the camera do the rest. Nothing here writes an intent.
//
// A frame is a sixtieth of a second, so each is one tick, unless a test sets FrameSeconds: at 144 frames a
// second, most frames run no tick, as on a fast screen. The pointer is kept over a place in the world:
// as the camera moves, so does the pointer on the screen, as a hand would move it; or it is put on a place of
// the screen, over the interface (PointAtScreen, ClickAt). Text is typed as the system gives it (Type), and a
// line of the chat is opened, typed and sent with Enter as a player does (Say).

using Engine;
using Engine.Input;
using Game.Art;
using Game.Audio;
using Game.Client;
using Game.Content;
using Game.Rendering;
using Game.Saves;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests;

public sealed class Hands
{
    /// <summary>The window that is played in, unless another size is given.</summary>
    public const int Width = 1280, Height = 720;

    /// <summary>The size of this window.</summary>
    public int Wide { get; }
    public int High { get; }

    const int TS = World.TS;
    static readonly Keys[] Walking = [Keys.W, Keys.A, Keys.S, Keys.D];

    /// <summary>The number key that holds each slot of the hotbar.</summary>
    public static readonly Keys[] SlotKeys = [Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5, Keys.D6, Keys.D7, Keys.D8, Keys.D9, Keys.D0];

    public Playing Playing { get; }
    public GameSession Session => Playing.Session;
    public World World => Session.World;
    public Player Player => Session.Player;
    public View View => Playing.View;
    public Interface Interface => Playing.Interface;
    public Layout Layout => Playing.Interface.Layout;

    /// <summary>Where the pointer is on the screen, in window pixels.</summary>
    public (int X, int Y) Mouse => (mouseX, mouseY);

    /// <summary>What the system's clipboard holds, for a paste.</summary>
    public string Clipboard { get; set; } = "";

    /// <summary>The name of every sound the simulation has raised, in order.</summary>
    public List<string> Sounds { get; } = [];

    /// <summary>How many frames have been played.</summary>
    public int Frames { get; private set; }

    /// <summary>Called after every frame: a film draws here.</summary>
    public Action<Hands>? AfterFrame { get; set; }

    /// <summary>How long a frame is, in seconds: a tick's, unless a test plays a faster screen.</summary>
    public double FrameSeconds { get; set; } = GameSession.Tick;

    /// <summary>The input as the interface and the controls read it.</summary>
    public InputState Input => input;

    readonly InputState input = new();
    readonly HashSet<Keys> keys = [];
    (double X, double Y)? pointsAt;
    int mouseX, mouseY;
    bool left, right;
    string typing = "";
    HashSet<Keys> lastKeys = [];
    Buttons lastButtons;
    double leftX, leftY, rightX, rightY, trigger;
    Buttons buttons;

    public Hands(GameSession session, ArtLibrary? art = null, Saving? saving = null, int wide = Width, int high = Height, Soundscape? sound = null)
    {
        (Wide, High, mouseX, mouseY) = (wide, high, wide / 2, high / 2);
        Playing = new Playing(session, art ?? new ArtLibrary(), wide, high, saving, sound);
        session.Sounds.Heard += sound => Sounds.Add(sound.Name);
    }

    // ---- The keyboard and the mouse ----

    /// <summary>Holds keys down until they are let go.</summary>
    public Hands Down(params Keys[] held)
    {
        foreach (Keys key in held) keys.Add(key);
        return this;
    }

    public Hands Up(params Keys[] let)
    {
        foreach (Keys key in let) keys.Remove(key);
        return this;
    }

    /// <summary>Presses a key for one frame. A key down in the frame before is let go for a frame first, so that it is pressed anew.</summary>
    public Hands Tap(Keys key)
    {
        if (lastKeys.Contains(key))
        {
            keys.Remove(key);
            Frame();
        }
        keys.Add(key);
        Frame();
        keys.Remove(key);
        return this;
    }

    /// <summary>Holds the slot an item is in, by its number key. The player must carry it.</summary>
    public Hands Hold(ushort item)
    {
        int slot = Player.Bag.SlotOf(item);
        if (slot < 0) throw new InvalidOperationException($"The player carries no '{Items.Of(item).Name}' to hold.");
        Play.HasArrows(Player.Bag, item);
        return Tap(SlotKeys[slot]);
    }

    /// <summary>Keeps the pointer over a place in the world, given in tiles: the middle of the tile (3, 2) is (3.5, 2.5).</summary>
    public Hands PointAt(double tileX, double tileY)
    {
        pointsAt = (tileX, tileY);
        return this;
    }

    /// <summary>
    /// Keeps the pointer on a tile, where what is on it shows (View.TileAt): the middle of a wall's face; the
    /// middle of the top of a wall that has no face, which is drawn half a tile up the screen; the middle of
    /// a tile of floor, or of its far half where the top of a wall south of it covers the near half.
    /// </summary>
    public Hands PointAtTile(int tx, int ty)
    {
        bool wallSouth = World.IsWall(tx, ty + 1);
        if (World.IsWall(tx, ty)) return PointAt(tx + 0.5, wallSouth ? ty : ty + 0.5);
        return PointAt(tx + 0.5, wallSouth ? ty + 0.25 : ty + 0.5);
    }

    /// <summary>Leaves the pointer where it is on the screen: a hand off the mouse.</summary>
    public Hands RestPointer()
    {
        pointsAt = null;
        return this;
    }

    /// <summary>Puts the pointer on a place of the screen and leaves it there, as the camera moves or not.</summary>
    public Hands PointAtScreen(double x, double y)
    {
        pointsAt = null;
        (mouseX, mouseY) = ((int)Math.Floor(x), (int)Math.Floor(y));
        return this;
    }

    /// <summary>
    /// Clicks the middle of a place of the screen: points at it, presses the left button (or the right) for a
    /// frame and lets it go for a frame, with a shift key held if asked.
    /// </summary>
    public Hands ClickAt(Rect at, bool right = false, bool shift = false)
    {
        PointAtScreen(at.CenterX, at.CenterY);
        if (shift) keys.Add(Keys.LeftShift);
        if (right) this.right = true;
        else left = true;
        Frame();
        (left, this.right) = (false, false);
        Frame();
        keys.Remove(Keys.LeftShift);
        return this;
    }

    /// <summary>Holds the right button down, or lets it go.</summary>
    public Hands RightButton(bool down = true)
    {
        right = down;
        return this;
    }

    /// <summary>Types text in one frame, as the system gives it: printing characters and the keys that edit text as FNA's characters.</summary>
    public Hands Type(string text)
    {
        typing = text;
        Frame();
        return this;
    }

    /// <summary>Opens the chat with Enter, types a line, and sends it with Enter: a command, or words.</summary>
    public Hands Say(string line)
    {
        Tap(Keys.Enter);
        Type(line);
        return Tap(Keys.Enter);
    }

    /// <summary>Holds the left button down, or lets it go.</summary>
    public Hands Button(bool down = true)
    {
        left = down;
        return this;
    }

    /// <summary>Turns the wheel some notches in one frame: up, away from the hand, is more than nothing.</summary>
    public Hands Turn(int notches)
    {
        wheel += notches * 120;
        return Frame();
    }

    // Where the wheel has been turned to, all told.
    int wheel;

    /// <summary>Presses the left button for one frame.</summary>
    public Hands Click()
    {
        left = true;
        Frame();
        left = false;
        Frame();
        return this;
    }

    // ---- The gamepad ----

    public Hands LeftStick(double x, double y)
    {
        (leftX, leftY) = (x, y);
        return this;
    }

    public Hands RightStick(double x, double y)
    {
        (rightX, rightY) = (x, y);
        return this;
    }

    public Hands Trigger(double pulled)
    {
        trigger = pulled;
        return this;
    }

    /// <summary>Presses a button of the gamepad for one frame, let go for a frame first if it was down in the frame before.</summary>
    public Hands Press(Buttons button)
    {
        if ((lastButtons & button) != 0)
        {
            buttons &= ~button;
            Frame();
        }
        buttons |= button;
        Frame();
        buttons &= ~button;
        return this;
    }

    /// <summary>Lets go of everything.</summary>
    public Hands LetGo()
    {
        keys.Clear();
        (left, right) = (false, false);
        (leftX, leftY, rightX, rightY, trigger, buttons) = (0, 0, 0, 0, 0, 0);
        return this;
    }

    // ---- Time ----

    /// <summary>One frame: the hardware as it is held now, through the interface and the controls, a tick, and the camera.</summary>
    public Hands Frame()
    {
        if (pointsAt is { } place) (mouseX, mouseY) = (View.MoverX(place.X * TS), View.MoverY(place.Y * TS));
        input.Feed(new InputFrame
        {
            Keys = new HashSet<Keys>(keys), MouseX = mouseX, MouseY = mouseY, LeftButton = left, RightButton = right,
            Wheel = wheel, PadConnected = true, LeftX = leftX, LeftY = leftY, RightX = rightX, RightY = rightY, RightTrigger = trigger, PadButtons = buttons,
            Typed = typing,
        }, FrameSeconds);
        typing = "";
        (lastKeys, lastButtons) = (new HashSet<Keys>(keys), buttons);
        Playing.Update(input, FrameSeconds, () => Clipboard);
        Playing.Compose(Wide, High, FrameSeconds);
        Frames++;
        AfterFrame?.Invoke(this);
        return this;
    }

    /// <summary>Plays for some seconds with everything held as it is.</summary>
    public Hands For(double seconds)
    {
        int frames = (int)Math.Round(seconds / FrameSeconds);
        for (int i = 0; i < frames; i++) Frame();
        return this;
    }

    /// <summary>Plays until something comes true, or for `atMost` seconds. `done` is asked before each frame. It gives back whether it came true.</summary>
    public bool Until(Func<bool> done, double atMost = 10)
    {
        int frames = (int)Math.Round(atMost / FrameSeconds);
        for (int i = 0; i < frames; i++)
        {
            if (done()) return true;
            Frame();
        }
        return done();
    }

    // ---- Walking, with the keys ----

    // Holds the walking keys that take the player towards a place in art pixels. A body glides on a little
    // after its key is let go (by its speed over the drag), so a key is let go that much early: `stopping`
    // is true when the player means to come to rest there, and false when they are only passing.
    void Steer(double x, double y, bool stopping)
    {
        Body body = Player.Body;
        double dx = x - body.X, dy = y - body.Y;
        if (stopping) (dx, dy) = (dx - body.VX / Body.Drag, dy - body.VY / Body.Drag);
        const double near = 0.75;
        Set(Keys.D, dx > near);
        Set(Keys.A, dx < -near);
        Set(Keys.S, dy > near);
        Set(Keys.W, dy < -near);

        void Set(Keys key, bool down)
        {
            if (down) keys.Add(key);
            else keys.Remove(key);
        }
    }

    /// <summary>
    /// Walks to a place given in tiles and comes to rest there, as a player does: round whatever stands
    /// between, holding the keys, and letting go in time to stop. It gives back whether the player arrived.
    /// </summary>
    public bool WalkTo(double tileX, double tileY, double atMost = 12)
    {
        double x = tileX * TS, y = tileY * TS;
        (int X, int Y) from = (Num.FloorToInt(Player.Body.X / TS), Num.FloorToInt(Player.Body.Y / TS)), to = (Num.FloorToInt(tileX), Num.FloorToInt(tileY));
        if (from != to)
        {
            List<(int X, int Y)>? way = WayTo(World, from, (wx, wy) => (wx, wy) == to);
            if (way == null) return false;
            // Tile by tile to the last but one, and from there straight to the place itself.
            if (way.Count > 1 && !Follow(way.GetRange(0, way.Count - 1))) return false;
        }
        bool arrived = Until(() =>
        {
            Body body = Player.Body;
            if (Math.Abs(x - body.X) < 1.5 && Math.Abs(y - body.Y) < 1.5 && Math.Abs(body.VX) < 6 && Math.Abs(body.VY) < 6) return true;
            Steer(x, y, stopping: true);
            return false;
        }, atMost);
        Up(Walking);
        return arrived;
    }

    /// <summary>
    /// Walks towards a place given in tiles for one frame, without slowing: for following something that
    /// moves, or a way through the cave from tile to tile.
    /// </summary>
    public void WalkTowards(double tileX, double tileY)
    {
        Steer(tileX * TS, tileY * TS, stopping: false);
        Frame();
    }

    /// <summary>
    /// Follows a way given as tiles, from the middle of one to the middle of the next, until it ends or
    /// `stop` comes true. It gives back whether the end was reached.
    /// </summary>
    public bool Follow(IReadOnlyList<(int X, int Y)> way, Func<bool>? stop = null, double secondsATile = 1.5)
    {
        foreach ((int tx, int ty) in way)
        {
            double x = (tx + 0.5) * TS, y = (ty + 0.5) * TS;
            bool there = Until(() =>
            {
                if (stop?.Invoke() == true) return true;
                if (Math.Abs(x - Player.Body.X) < 4 && Math.Abs(y - Player.Body.Y) < 4) return true;
                Steer(x, y, stopping: false);
                return false;
            }, secondsATile);
            if (stop?.Invoke() == true || !there)
            {
                Up(Walking);
                return false;
            }
        }
        Up(Walking);
        return true;
    }

    /// <summary>
    /// The shortest way on foot through a world from one tile to the nearest that `goal` accepts, as the
    /// tiles to step on after the first. Nothing if there is none within `furthest` steps.
    /// </summary>
    public static List<(int X, int Y)>? WayTo(World world, (int X, int Y) from, Func<int, int, bool> goal, int furthest = 400)
    {
        var cameFrom = new Dictionary<(int, int), (int, int)> { [from] = from };
        var edge = new Queue<((int X, int Y) At, int Steps)>();
        edge.Enqueue((from, 0));
        while (edge.Count > 0)
        {
            ((int x, int y) at, int steps) = edge.Dequeue();
            if (goal(at.x, at.y))
            {
                var way = new List<(int, int)>();
                for ((int, int) back = at; back != from; back = cameFrom[back]) way.Add(back);
                way.Reverse();
                return way;
            }
            if (steps >= furthest) continue;
            foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                (int, int) next = (at.x + dx, at.y + dy);
                if (cameFrom.ContainsKey(next) || Body.Blocked(world, next.Item1, next.Item2)) continue;
                cameFrom[next] = at;
                edge.Enqueue((next, steps + 1));
            }
        }
        return null;
    }
}
