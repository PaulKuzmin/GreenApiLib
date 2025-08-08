using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Запрос на получение конкретного сообщения.
/// Docs: https://green-api.com/en/docs/api/journals/GetMessage/
/// </summary>
public sealed class GetMessageRequest
{
    /// <summary>Идентификатор чата.</summary>
    [JsonProperty("chatId")] public string ChatId { get; set; }

    /// <summary>Идентификатор сообщения.</summary>
    [JsonProperty("idMessage")] public string IdMessage { get; set; }
}