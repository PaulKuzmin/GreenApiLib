using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ ClearMessagesQueue.
/// Docs: https://green-api.com/en/docs/api/queues/ClearMessagesQueue/
/// </summary>
public sealed class ClearMessagesQueueResponse
{
    [JsonProperty("isCleared")]
    public bool IsCleared { get; set; }
}