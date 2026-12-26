// Two flowers that are heard (Herbal.cs is the hub; decision 0158). The echo lilies: four of them round a small clearing, a voice to each. Touched, they sing a few notes, one after another, and wait to have them sung back; three songs, each a note longer. The rockheart: deep in the
// rock it beats, the faster and the louder the nearer one is, and whoever digs where it is loudest lays it open.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Herbal
{
    /// <summary>How many lilies there are, how many songs, how many notes the first has, and how long a note is of theirs, in seconds; how long before they begin, and between what was sung back and the next.</summary>
    public const int Lilies = 4, Songs = 3, FirstNotes = 3;
    public const double NoteLasts = 0.62, Breath = 0.7, Pause = 1.1, Sulks = 1.6;

    /// <summary>From how far the rockheart is heard, in tiles.</summary>
    public const double Heard = 24;

    static readonly (double X, double Y)[] lilies = [(-34, 0), (0, -27), (34, 0), (0, 27)];

    /// <summary>Where one of the four stands, from the middle between them, in art pixels.</summary>
    public static (double X, double Y) LilyAt(int which) => lilies[which];

    /// <summary>How many notes the song has that they sing now.</summary>
    public static int NotesOf(FlowerState f) => FirstNotes + Math.Min(f.Count, Songs - 1);

    /// <summary>The lily that sounds as the song is sung now, and for how long it has; −1 while none does.</summary>
    public static (int Which, double For) Singing(FlowerState f)
    {
        if (f.Act != FlowerAct.Wakes || f.For < Breath) return (-1, 0);
        int at = (int)((f.For - Breath) / NoteLasts);
        return at >= NotesOf(f) ? (-1, 0) : (f.Song >> (2 * at) & 3, f.For - Breath - at * NoteLasts);
    }

    void Sings(FlowerState f, double dt)
    {
        switch (f.Act)
        {
            case FlowerAct.Wakes:
                (int now, double since) = Singing(f);
                if (now >= 0 && since < dt * 0.999) Sounds(f, now);
                if (f.For >= Breath + NoteLasts * NotesOf(f)) (f.Act, f.For, f.Heard) = (FlowerAct.Listens, 0, 0);
                break;
            case FlowerAct.Listens:
                // Nobody stays to sing: they are still again, and begin from the first next time.
                if (Away(f) > 11 * TS) (f.Act, f.For, f.Count) = (FlowerAct.Rests, 0, 0);
                // The last note was right: a moment, and then the next song, or all of them at once.
                else if (f.Heard == NotesOf(f) && f.For > Pause)
                {
                    f.Count++;
                    if (f.Count >= Songs)
                    {
                        (f.Act, f.For) = (FlowerAct.Ripe, 0);
                        Tell(FlowerMoment.Chorus, f, f.X, f.Y, Cues.LiliesChorus);
                    }
                    else Begins(f);
                }
                break;
            case FlowerAct.Wrong:
                if (f.For > Sulks) (f.Act, f.For) = (FlowerAct.Wakes, 0);
                break;
        }
        f.Open = Near(f.Open, f.Act switch { FlowerAct.Rests => 0.2, FlowerAct.Wrong => 0, _ => 0.55 }, 1.8 * dt);
    }

    // A song they have not sung: no note three times running.
    void Begins(FlowerState f)
    {
        int notes = NotesOf(f), song = 0, last = -1, before = -1;
        for (int k = 0; k < notes; k++)
        {
            int note = s.Random.Below(Lilies);
            if (note == last && last == before) note = (note + 1 + s.Random.Below(Lilies - 1)) % Lilies;
            song |= note << (2 * k);
            (before, last) = (last, note);
        }
        (f.Act, f.For, f.Song, f.Heard) = (FlowerAct.Wakes, 0, song, 0);
    }

    void Sounds(FlowerState f, int lily)
    {
        (f.Last, f.Since) = (lily, 0);
        Tell(FlowerMoment.Sings, f, f.X + LilyAt(lily).X, f.Y + LilyAt(lily).Y, Cues.Lilies[lily]);
    }

    // The player has touched a lily.
    bool Sung(FlowerState f, int lily)
    {
        switch (f.Act)
        {
            case FlowerAct.Rests:
                f.Count = 0;
                Begins(f);
                Say("They sing. Listen, and sing it back.");
                return true;
            case FlowerAct.Ripe:
                Pick(f, f.X + LilyAt(lily).X, f.Y + LilyAt(lily).Y);
                return true;
            case FlowerAct.Listens when f.Heard < NotesOf(f):
                Sounds(f, lily);
                if ((f.Song >> (2 * f.Heard) & 3) != lily)
                {
                    (f.Act, f.For) = (FlowerAct.Wrong, 0);
                    Tell(FlowerMoment.Wrong, f, f.X, f.Y, Cues.LiliesWrong);
                    return true;
                }
                f.Heard++;
                f.For = 0;
                if (f.Heard == NotesOf(f)) Tell(FlowerMoment.Right, f, f.X, f.Y, Cues.LiliesRight);
                return true;
            default:
                return false;
        }
    }

    static double Near(double now, double to, double most) => now + Math.Clamp(to - now, -most, most);

    void Beats(FlowerState f, double dt)
    {
        int tx = Num.FloorToInt(f.X / TS), ty = Num.FloorToInt((f.Y - 1) / TS);
        double near = Math.Clamp(1 - Away(f) / (Heard * TS), 0, 1);
        if (f.Act == FlowerAct.Rests && !s.World.IsWall(tx, ty))
        {
            (f.Act, f.Open) = (FlowerAct.Ripe, 1);
            Tell(FlowerMoment.Bare, f, f.X, f.Y, Cues.HeartBare);
        }
        if (near <= 0)
        {
            f.For = 0;
            return;
        }
        if (f.For < 1.7 - 1.0 * near) return;
        f.For = 0;
        Tell(FlowerMoment.Beats, f, f.X, f.Y);
        // Heard at the player's ear as loud as they are near, whatever way it is.
        s.Sounds.At(Cues.HeartBeats, s.Player.Body.X, s.Player.Body.Y, 0.15 + 0.85 * near * near);
    }
}
