// The mixer's music (Mixer.cs is the hub): a song from the book played as it goes, on the game's synthesized
// instruments (Instrument.cs), into the music bus. A song loops for ever: the step after its last is its
// first, and what rings over the end rings on into the start, so the seam is as smooth as any other bar line.
// A new song starts at once; the one before fades out over SongFade and takes its notes with it. Notes are
// structs in an array made once (MostNotes); when every one is sounding a new note is not played, and counted.

namespace Engine.Audio;

public sealed partial class Mixer
{
    /// <summary>The most notes of music that sound at once.</summary>
    public const int MostNotes = 64;

    /// <summary>How long a song that gives way to another (or to silence) takes to fade, in samples (2 s).</summary>
    public const int SongFade = 96000;

    // A song being played: which, where in it, and how loud (falling to nothing once it gives way).
    struct SongPlay
    {
        public int Id, Song, Step, NoteAt;
        public double NextStep; // the sample its next step begins at
        public double Gain;
        public bool Fading, On;
    }

    readonly SongBook songs;
    readonly NoteVoice[] notes = new NoteVoice[MostNotes];
    readonly double[] phases = new double[MostNotes * Instrument.MostPartials * 2];
    readonly double[] sizes = new double[MostNotes * Instrument.MostPartials];
    SongPlay playing, fading;
    int songIds, notesDropped;

    /// <summary>Notes not played because every one was sounding.</summary>
    public int NotesDropped => Volatile.Read(ref notesDropped);

    /// <summary>The song playing now, by number, or -1.</summary>
    public int SongNow => playing.On ? playing.Song : -1;

    void StartSong(int song)
    {
        if (playing.On && playing.Song == song) return;
        StopMusic();
        if ((uint)song >= (uint)songs.Scores.Count) return;
        playing = new SongPlay { Id = ++songIds, Song = song, NextStep = sample, Gain = 1, On = true };
    }

    void StopMusic()
    {
        if (!playing.On) return;
        fading = playing;
        fading.Fading = true;
        playing = default;
    }

    // Mixes the music into its bus for a block, and gives back how many notes sound at its end.
    int MixMusic()
    {
        // The notes the song reaches in this block, each to begin at its own sample of it.
        if (playing.On)
            for (int i = 0; i < Block; i++) Advance(ref playing, sample + i);

        int sounding = 0;
        for (int k = 0; k < notes.Length; k++)
        {
            ref NoteVoice n = ref notes[k];
            if (!n.On) continue;
            if (n.Owner != playing.Id && n.Owner != fading.Id)
            {
                n.On = false;
                continue;
            }
            PlayNote(k, ref n);
            if (n.On) sounding++;
        }

        if (fading.On)
        {
            fading.Gain -= (double)Block / SongFade;
            if (fading.Gain <= 0) fading = default;
        }
        return sounding;
    }

    // Starts the notes of each step the song reaches at this sample.
    void Advance(ref SongPlay play, long now)
    {
        Score score = songs.Scores[play.Song];
        while (now >= play.NextStep)
        {
            IReadOnlyList<SongNote> list = score.Notes;
            while (play.NoteAt < list.Count && list[play.NoteAt].Start == play.Step)
            {
                SongNote note = list[play.NoteAt++];
                Begin(play, note, (long)Math.Round(note.Length * score.SamplesPerStep), now);
            }
            play.NextStep += score.SamplesPerStep;
            if (++play.Step == score.Steps) (play.Step, play.NoteAt) = (0, 0); // the step after the last is the first
        }
    }

    void Begin(in SongPlay play, SongNote note, long holds, long now)
    {
        int k = 0;
        while (k < notes.Length && notes[k].On) k++;
        if (k == notes.Length)
        {
            Volatile.Write(ref notesDropped, notesDropped + 1);
            return;
        }
        Instrument kind = songs.InstrumentOf(play.Song, note);
        notes[k] = new NoteVoice
        {
            On = true, Owner = play.Id, Kind = kind, Hz = Levels.NoteHz(note.Pitch), Gain = note.Gain * kind.Level,
            Holds = Math.Max(1, holds), Released = -1, StartsAt = now, Noise = (uint)(now * 2654435761L) | 1u,
        };
        for (int p = 0; p < Instrument.MostPartials; p++)
        {
            sizes[k * Instrument.MostPartials + p] = p < kind.Partials.Length ? kind.Partials[p].Amp : 0;
            phases[(k * Instrument.MostPartials + p) * 2] = phases[(k * Instrument.MostPartials + p) * 2 + 1] = 0;
        }
    }

    // A note's block, into the music bus.
    void PlayNote(int k, ref NoteVoice n)
    {
        Instrument kind = n.Kind;
        int partials = Math.Min(kind.Partials.Length, Instrument.MostPartials);
        double attack = Math.Max(0.002, kind.Attack) * Tape.Rate, decay = Math.Max(0.001, kind.Decay) * Tape.Rate;
        double release = Math.Max(0.005, kind.Release) * Tape.Rate;
        double spread = kind.Detune > 0 ? Levels.FromSemitones(kind.Detune / 200) : 1; // each copy half the detune away
        double vibratoStep = kind.VibratoHz / Tape.Rate, vibratoSize = Levels.FromSemitones(kind.VibratoCents / 100) - 1;
        double lowStep = kind.Corner > 0 ? 1 - Math.Exp(-2 * Math.PI * kind.Corner / Tape.Rate) : 1;
        double breathStep = 1 - Math.Exp(-2 * Math.PI * kind.BreathHz / Tape.Rate);
        int copies = kind.Detune > 0 ? 2 : 1;
        int at = k * Instrument.MostPartials;
        double songGain = n.Owner == playing.Id ? playing.Gain : fading.Gain;
        double fadeStep = n.Owner == fading.Id ? 1.0 / SongFade : 0;

        for (int i = 0; i < Block; i++)
        {
            if (sample + i < n.StartsAt)
            {
                songGain = Math.Max(0, songGain - fadeStep);
                continue;
            }

            // The envelope: up, down to the sustain, held; then, let go, down to nothing.
            if (n.Released < 0 && n.Age >= n.Holds) (n.Released, n.LetGoFrom) = (0, n.Level);
            if (n.Released >= 0)
            {
                n.Level = n.LetGoFrom * (1 - n.Released / release);
                if (++n.Released >= release)
                {
                    n.On = false;
                    return;
                }
            }
            else if (n.Age < attack) n.Level = (n.Age + 1) / attack;
            else n.Level = kind.Sustain + (1 - kind.Sustain) * Math.Max(0, 1 - (n.Age - attack) / decay);

            double wobble = 1;
            if (kind.VibratoCents > 0)
            {
                double comeIn = Math.Min(1, n.Age / (Math.Max(0.01, kind.VibratoAfter) * Tape.Rate));
                wobble = 1 + vibratoSize * comeIn * SineTable.Of(n.Vibrato);
                n.Vibrato += vibratoStep;
                if (n.Vibrato >= 1) n.Vibrato -= 1;
            }

            double s = 0;
            for (int p = 0; p < partials; p++)
            {
                (double ratio, double _, double dies) = kind.Partials[p];
                double hz = n.Hz * ratio * wobble;
                if (hz >= Tape.Rate * 0.45) continue;
                double size = sizes[at + p];
                for (int c = 0; c < copies; c++)
                {
                    ref double phase = ref phases[(at + p) * 2 + c];
                    s += SineTable.Of(phase) * size / copies;
                    phase += hz * (copies == 1 ? 1 : c == 0 ? 1 / spread : spread) / Tape.Rate;
                    if (phase >= 1) phase -= Math.Floor(phase);
                }
                if (dies > 0) sizes[at + p] = size * (1 - 1 / (dies * Tape.Rate));
            }
            if (kind.Breath > 0)
            {
                n.Noise ^= n.Noise << 13;
                n.Noise ^= n.Noise >> 17;
                n.Noise ^= n.Noise << 5;
                n.Breath += (n.Noise / 2147483648.0 - 1 - n.Breath) * breathStep;
                s += n.Breath * kind.Breath;
            }
            n.Low += (s - n.Low) * lowStep;

            double v = n.Low * n.Level * n.Gain * songGain;
            songGain = Math.Max(0, songGain - fadeStep);
            music[i * 2] += (float)v;
            music[i * 2 + 1] += (float)v;
            n.Age++;
        }
    }
}
