using Newtonsoft.Json;
using System.Collections.Generic;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ истории чата.
/// Docs: https://green-api.com/en/docs/api/journals/GetChatHistory/
/// </summary>
public sealed class ChatHistoryResponse
{
    /// <summary>Список сообщений в порядке, описанном в документации.</summary>
    [JsonProperty("messages")] public List<JournalMessage> Messages { get; set; }
}