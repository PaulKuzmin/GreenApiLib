using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Запрос истории чата.
/// </summary>
public sealed class ChatHistoryRequest
{
    /// <summary>Идентификатор чата (например, 7900xxxxxxx@c.us).</summary>
    [JsonProperty("chatId")] public string ChatId { get; set; }

    /// <summary>Количество записей (опционально).</summary>
    [JsonProperty("count")] public int? Count { get; set; }
}