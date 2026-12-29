// Whether something under way is saved whole (milestone 29): a world is played to a moment and saved there; it is played on for a while; then what was saved is opened, and played on just the same. Both must end alike, to the last bit of everything that decides what happens next (GameSession.Hash).

using Engine.Platform;
using Engine.Testing;
using Game.Saves;
using Game.Sim;

namespace Tests.Support;

static class SavedOn
{
    /// <summary>
    /// `to` brings a fresh world of a seed to the moment; `on` is asked before each tick after it, with how many ticks have gone by since, so many times. `what` is said if they end otherwise. Nothing comes of itself in either (Spawning.Quiet, which no save holds).
    /// </summary>
    public static void Ends(string what, int seed, Action<GameSession> to, Action<GameSession, int> on, int ticks)
    {
        using var temp = new TempFolder("saved-on");
        var storage = new Storage(temp.Folder);
        ulong at, end;
        using (OpenedWorld first = SavedGame.Begin(storage, seed, "w"))
        {
            first.Session.Spawning.Quiet = true;
            to(first.Session);
            SaveResult saved = first.Saving.SaveNow();
            Check.That(saved.Done, $"{what}: it was saved. {saved.Problem}");
            at = first.Session.Hash();
            Plays(first.Session);
            end = first.Session.Hash();
        }
        using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: seed + 1);
        Check.Equal(at, again.Session.Hash(), $"{what}: opened again it is as it was saved.");
        Plays(again.Session);
        Check.Equal(end, again.Session.Hash(), $"{what}: played on from the save it ends as it did without.");

        void Plays(GameSession session)
        {
            session.Spawning.Quiet = true;
            for (int k = 0; k < ticks; k++)
            {
                on(session, k);
                session.Step();
            }
        }
    }
}
