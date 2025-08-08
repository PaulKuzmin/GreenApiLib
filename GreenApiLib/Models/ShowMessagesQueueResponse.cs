using Newtonsoft.Json;
using System.Collections.Generic;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ ShowMessagesQueue — список элементов очереди.
/// Docs: https://green-api.com/en/docs/api/queues/ShowMessagesQueue/
/// </summary>
public sealed class ShowMessagesQueueResponse
{
    [JsonProperty("items")]
    public List<QueueItem> Items { get; set; }
}