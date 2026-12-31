// The player's settings (engine guide §8.9: a file of their own, settings.json in the data folder, and every
// field with a default): the world played last, so that the game goes on with it, whether the screen is kept
// calm (no shake, no flicker), which --calm also asks for, the interface's size, which the pause menu
// changes (steps from the world's own scale, Ui's Layout.ScaleFor), and the volumes of the music and of the
// sounds, from 0 to 1 in tenths, which the pause menu changes too (decision 0043).
//
// It is written whole beside its old self (Storage.Write). One that cannot be read is set aside and the
// defaults are used, and the player is told.

using System.Text.Json;
using Engine.Platform;

namespace Game.Client;

public sealed record Settings
{
    /// <summary>The settings file's name in the data folder.</summary>
    public const string FileName = "settings.json";

    /// <summary>The folder name of the world played last, under worlds/. Empty if none.</summary>
    public string LastWorld { get; init; } = "";

    /// <summary>No shake, no flicker: for reduced motion.</summary>
    public bool Calm { get; init; }

    /// <summary>The interface's size, in steps from the world's own scale: −2 to 2.</summary>
    public int InterfaceSize { get; init; }

    /// <summary>The recipes beside the bag folded out into a list (decision 0250).</summary>
    public bool RecipesAsList { get; init; }

    /// <summary>The volumes, from 0 to 1, in tenths. The music sits under the sounds unless the player says otherwise.</summary>
    public double MusicVolume { get; init; } = DefaultMusic;
    public double SoundVolume { get; init; } = DefaultSounds;

    public const double DefaultMusic = Ui.PauseMenu.DefaultMusic / (double)Ui.PauseMenu.Loudest;
    public const double DefaultSounds = Ui.PauseMenu.DefaultSounds / (double)Ui.PauseMenu.Loudest;

    /// <summary>A volume as the pause menu's level, 0 to 10 (Ui's PauseMenu.Loudest), and back.</summary>
    public static int Level(double volume) => (int)Math.Round(Math.Clamp(volume, 0, 1) * Ui.PauseMenu.Loudest);
    public static double Volume(int level) => Math.Clamp(level, 0, Ui.PauseMenu.Loudest) / (double)Ui.PauseMenu.Loudest;

    /// <summary>
    /// The settings kept in a data folder, or the defaults. What was wrong with the file is said in notices for
    /// the player, and in full in details, if a list is given for them.
    /// </summary>
    public static Settings Load(Storage storage, ICollection<string> notices, ICollection<string>? details = null)
    {
        string path = storage.PathOf(FileName);
        try
        {
            Loaded<Settings> loaded = Storage.Read(path, Read);
            if (loaded.Problem != null)
            {
                string sentence = loaded.Read ? "The settings could not be read, so the ones saved before them were used." : "The settings could not be read, and are as they first were.";
                notices.Add(sentence);
                details?.Add($"{sentence} ({loaded.Problem})");
            }
            return loaded.Value ?? new Settings();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            notices.Add("The settings could not be read, and are as they first were.");
            details?.Add($"The settings could not be read ({e.Message}).");
            return new Settings();
        }
    }

    /// <summary>
    /// The settings kept in a data folder, only looked at: the file, or the copy kept before it, or the
    /// defaults. Nothing is set aside, put back or said: for a game that writes nothing (--seed).
    /// </summary>
    public static Settings Peek(Storage storage)
    {
        string path = storage.PathOf(FileName);
        foreach (string file in new[] { path, path + Storage.Backup })
        {
            try
            {
                if (File.Exists(file)) return Read(Storage.ReadAll(file));
            }
            catch (Exception e) when (Storage.IsUnreadable(e) || e is IOException or UnauthorizedAccessException)
            {
            }
        }
        return new Settings();
    }

    /// <summary>Reads settings.json's bytes: a field that is missing or wrong is as it first was.</summary>
    public static Settings Read(byte[] bytes)
    {
        JsonFields f = JsonFields.Parse(bytes, new JsonNotes(), "settings");
        return new Settings
        {
            LastWorld = f.Text("lastWorld", ""), Calm = f.Flag("calm", false),
            InterfaceSize = Math.Clamp(f.Whole("interfaceSize", 0), -Ui.Layout.MostSize, Ui.Layout.MostSize),
            RecipesAsList = f.Flag("recipesAsList", false),
            MusicVolume = Volume(Level(f.Number("musicVolume", DefaultMusic))),
            SoundVolume = Volume(Level(f.Number("soundVolume", DefaultSounds))),
        };
    }

    /// <summary>settings.json's bytes.</summary>
    public byte[] Write()
    {
        using var stream = new MemoryStream();
        using (var w = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
        {
            w.WriteStartObject();
            w.WriteString("lastWorld", LastWorld);
            w.WriteBoolean("calm", Calm);
            w.WriteNumber("interfaceSize", InterfaceSize);
            w.WriteBoolean("recipesAsList", RecipesAsList);
            w.WriteNumber("musicVolume", MusicVolume);
            w.WriteNumber("soundVolume", SoundVolume);
            w.WriteEndObject();
        }
        return stream.ToArray();
    }

    /// <summary>Keeps the settings in a data folder. It says in notices if they could not be kept, and why in details.</summary>
    public void Save(Storage storage, ICollection<string> notices, ICollection<string>? details = null)
    {
        try
        {
            Storage.Write(storage.PathOf(FileName), Write());
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            notices.Add("The settings could not be kept.");
            details?.Add($"The settings could not be kept ({e.Message}).");
        }
    }
}
