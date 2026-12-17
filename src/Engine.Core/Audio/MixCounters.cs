// What the mixer counts, for tests and anyone who wants to look (engine guide §11, counters): written by the
// mixer's thread after each block, read whenever by any other, never waited on.

namespace Engine.Audio;

public readonly record struct MixCounters(
    int Voices,           // voices sounding at the end of the last block
    int MostVoices,       // the most there have been at the end of a block
    int Notes,            // notes of music sounding
    double LimiterDb,     // how far the limiter turned down in the last block, in decibels
    double MostLimiterDb, // the furthest it has turned down
    int Clamped,          // samples that left the limiter beyond full scale and were held at it (never, if it works)
    int Dropped,          // orders not carried out: the queue was full, or every place they could take was giving way
    int GaveWay,          // voices that gave way to another sound before their tape was done
    long Blocks);         // blocks mixed
