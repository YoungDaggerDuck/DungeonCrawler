// What somebody of the tavern says to the player (decision 0145): a line of TavernTalk.With.cs. A sentence may begin with a sign of how it is said, as TavernExchange has them.

namespace Game.Content;

/// <param name="Who">Whose words they are.</param>
/// <param name="Meets">What they say the first time.</param>
/// <param name="Greets">What they say when they meet again, any of them.</param>
/// <param name="Chats">What they have to tell, one at a time, none twice until all are told. At most 32.</param>
public sealed record FolkWords(Folk Who, string Meets, string[] Greets, string[] Chats);
