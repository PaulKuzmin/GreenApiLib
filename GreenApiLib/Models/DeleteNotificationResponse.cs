using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ метода DeleteNotification.
/// Docs: https://green-api.com/en/docs/api/receiving/technology-http-api/DeleteNotification/
/// </summary>
public sealed class DeleteNotificationResponse
{
    /// <summary>Результат удаления нотификации.</summary>
    [JsonProperty("result")]
    public bool Result { get; set; }
}