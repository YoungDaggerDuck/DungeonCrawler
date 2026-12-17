// The mixer's voices of sound effects (Mixer.cs). A voice fades in, and out over the end of its tape, however
// the tape was made. A sound starts in a free voice. If it already has its most
// voices, its oldest gives way; if every voice is taken, the oldest of all gives way. Giving way is a fade of
// GiveWay samples, and the new sound starts in that voice once it is done, so there are never more than 48.

namespace Engine.Audio;

public sealed partial class Mixer
{
    void Start(in MixOrder order)
    {
        if ((uint)order.Sound >= (uint)bank.Count) return;
        Sound sound = bank[order.Sound];

        // A sound at its most: its oldest voice gives way to it, or, if all of it is already giving way, it
        // takes the place of one of it still waiting to start.
        if (sound.Most > 0 && CountOf(order.Sound) >= sound.Most)
        {
            int oldest = Oldest(order.Sound);
            if (oldest >= 0) Yield(oldest, order);
            else Replace(order.Sound, order);
            return;
        }

        for (int i = 0; i < voices.Length; i++)
        {
            if (voices[i].On) continue;
            Begin(ref voices[i], order);
            return;
        }

        // Every voice taken: the oldest of all gives way; if all are giving way, it waits for one that is
        // being let go, or else takes the place of a sound waiting.
        int any = Oldest(-1);
        if (any >= 0)
        {
            Yield(any, order);
            return;
        }
        for (int i = 0; i < voices.Length; i++)
        {
            if (voices[i].Waiting) continue;
            voices[i].Waiting = true;
            voices[i].Next = order;
            return;
        }
        Replace(-1, order);
    }

    // A sound waiting for a voice (of a sound, or any for -1) gives its place to another before it has begun.
    void Replace(int sound, in MixOrder order)
    {
        for (int i = 0; i < voices.Length; i++)
        {
            if (!voices[i].Waiting || (sound >= 0 && voices[i].Next.Sound != sound)) continue;
            voices[i].Next = order;
            return;
        }
        Interlocked.Increment(ref dropped);
    }

    // Voices of a sound sounding or waiting to: one giving way without a sound of its own waiting is let go.
    int CountOf(int sound)
    {
        int n = 0;
        foreach (ref readonly Voice v in voices.AsSpan())
        {
            if (!v.On) continue;
            if (v.Fading < 0 && v.Sound == sound) n++;
            else if (v.Waiting && v.Next.Sound == sound) n++;
        }
        return n;
    }

    // The voice of a sound (or of any, for -1) that began first and is not already giving way, or -1.
    int Oldest(int sound)
    {
        int found = -1;
        for (int i = 0; i < voices.Length; i++)
        {
            ref readonly Voice v = ref voices[i];
            if (!v.On || v.Fading >= 0 || (sound >= 0 && v.Sound != sound)) continue;
            if (found < 0 || v.Started < voices[found].Started) found = i;
        }
        return found;
    }

    void Yield(int i, in MixOrder next)
    {
        Volatile.Write(ref gaveWay, gaveWay + 1);
        ref Voice v = ref voices[i];
        v.Fading = v.FadeLength = GiveWay;
        v.Waiting = true;
        v.Next = next;
    }

    void Begin(ref Voice v, in MixOrder order)
    {
        Sound sound = bank[order.Sound];
        // A pan by equal power: as loud in the middle as at either side.
        double angle = (order.Pan + 1) * Math.PI / 4;
        v = new Voice
        {
            On = true, Sound = order.Sound, Tape = sound.Take(order.Take), Rate = Math.Max(0.01, order.Rate),
            Left = (float)(order.Gain * StableMath.Cos(angle)), Right = (float)(order.Gain * StableMath.Sin(angle)),
            Started = sample, Fading = -1,
        };
    }

    void StopVoices()
    {
        for (int i = 0; i < voices.Length; i++)
        {
            ref Voice v = ref voices[i];
            if (!v.On) continue;
            v.Waiting = false;
            if (v.Fading < 0 || v.Fading > Stop) v.Fading = v.FadeLength = Stop;
        }
    }

    // Mixes every voice into the sounds bus for a block, and gives back how many sound at its end.
    int MixVoices()
    {
        int sounding = 0;
        for (int k = 0; k < voices.Length; k++)
        {
            ref Voice v = ref voices[k];
            for (int i = 0; i < Block && v.On; i++)
            {
                ReadOnlySpan<float> tape = v.Tape.Samples;
                int at = (int)v.Place;
                if (at >= tape.Length)
                {
                    End(ref v, i);
                    continue;
                }
                double between = v.Place - at;
                double s = tape[at] + (at + 1 < tape.Length ? tape[at + 1] - tape[at] : -tape[at]) * between;

                double fade = v.Age < FadeIn ? (v.Age + 1) / (double)(FadeIn + 1) : 1;
                // A tape that ends short of silence is faded too, over its last FadeIn samples as played.
                double left = (tape.Length - 1 - v.Place) / v.Rate;
                if (left < FadeIn) fade *= Math.Max(0, left) / FadeIn;
                if (v.Fading >= 0)
                {
                    fade *= v.Fading / (double)(v.FadeLength + 1);
                    if (v.Fading-- == 0)
                    {
                        End(ref v, i);
                        continue;
                    }
                }
                sounds[i * 2] += (float)(s * fade * v.Left);
                sounds[i * 2 + 1] += (float)(s * fade * v.Right);
                v.Place += v.Rate;
                v.Age++;
            }
            if (v.On) sounding++;
        }
        return sounding;
    }

    // A voice is done: it is free, or the sound waiting for it starts in it at this sample of the block.
    void End(ref Voice v, int i)
    {
        if (!v.Waiting)
        {
            v = default;
            return;
        }
        MixOrder next = v.Next;
        Begin(ref v, next);
        v.Started = sample + i;
    }
}
