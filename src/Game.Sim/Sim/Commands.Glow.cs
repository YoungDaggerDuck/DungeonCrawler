// The console's /glow (Commands.cs is the hub): says how much Glow the player has, or sets it, from 0 to the
// most (GlowStore). The store's name is GlowStore.Name, and so is the command's, so that renaming it is one line.

using System.Globalization;
using Game.Content;

namespace Game.Sim;

public sealed partial class Commands
{
    // /glow: says the store, or sets it.
    void SetGlow(string[] rest)
    {
        string name = GlowStore.Name;
        if (rest.Length == 0)
        {
            Reply(string.Create(CultureInfo.InvariantCulture, $"{name} is {s.Player.Glow:0.#} of {GlowStore.Most:0}."));
            return;
        }
        if (rest.Length > 1 || !double.TryParse(rest[0], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double amount)
            || !double.IsFinite(amount) || amount < 0 || amount > GlowStore.Most)
        {
            Refuse(string.Create(CultureInfo.InvariantCulture, $"Set {name} to an amount from 0 to {GlowStore.Most:0}: /{name.ToLowerInvariant()} 20, for one."));
            return;
        }
        s.Player.Glow = amount;
        Reply(string.Create(CultureInfo.InvariantCulture, $"{name} set to {amount:0.#}."));
    }
}
