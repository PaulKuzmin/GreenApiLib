using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Тело запроса ReadChat — отметить сообщения в чате прочитанными.
/// Docs: https://green-api.com/en/docs/api/marks/ReadChat/
/// </summary>
public sealed class ReadChatRequest
{
    /// <summary>
    /// Идентификатор чата (пример: 79001234567@c.us для личного, @g.us для группы). Обязательный параметр.
    /// </summary>
    [JsonProperty("chatId")]
    public string ChatId { get; set; }

    /// <summary>
    /// Идентификатор конкретного входящего сообщения, которое нужно отметить прочитанным.
    /// Если не указать, будут отмечены все непрочитанные сообщения в чате.
    /// </summary>
    [JsonProperty("idMessage")]
    public string IdMessage { get; set; }
}