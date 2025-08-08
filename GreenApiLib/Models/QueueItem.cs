using Newtonsoft.Json;
using System.Collections.Generic;

namespace GreenApiLib.Models;
/// <summary>
/// Объект очереди на отправку (элемент массива ShowMessagesQueue).
/// Docs: https://green-api.com/en/docs/api/queues/ShowMessagesQueue/
/// </summary>
public sealed class QueueItem
{
    /// <summary>Идентификатор сообщения (для большинства типов).</summary>
    [JsonProperty("messageID")]
    public string MessageId { get; set; }

    /// <summary>Список идентификаторов (для ForwardMessages).</summary>
    [JsonProperty("messagesIDs")]
    public List<string> MessagesIds { get; set; }

    /// <summary>Тип запроса (см. QueueRequestType).</summary>
    [JsonProperty("type")]
    public QueueRequestType Type { get; set; }

    /// <summary>Тело записи очереди (набор полей зависит от типа).</summary>
    [JsonProperty("body")]
    public QueueItemBody Body { get; set; }
}