using Newtonsoft.Json;
using System.Collections.Generic;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ на LastIncoming/LastOutgoing.
/// Docs:
/// - Incoming: https://green-api.com/en/docs/api/journals/LastIncomingMessages/
/// - Outgoing: https://green-api.com/en/docs/api/journals/LastOutgoingMessages/
/// </summary>
public sealed class LastMessagesResponse
{
    [JsonProperty("messages")] public List<JournalMessage> Messages { get; set; }
}