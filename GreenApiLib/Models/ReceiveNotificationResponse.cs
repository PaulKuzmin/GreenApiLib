using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ метода ReceiveNotification.
/// Возвращает одну нотификацию из очереди (или null по таймауту ~20 сек).
/// Docs: https://green-api.com/en/docs/api/receiving/technology-http-api/ReceiveNotification/
/// </summary>
public sealed class ReceiveNotificationResponse
{
    /// <summary>ID квитанции (используется для удаления нотификации).</summary>
    [JsonProperty("receiptId")]
    public long ReceiptId { get; set; }

    /// <summary>Тело нотификации. Структура зависит от typeWebhook/event.</summary>
    [JsonProperty("body")]
    public JObject Body { get; set; }
}