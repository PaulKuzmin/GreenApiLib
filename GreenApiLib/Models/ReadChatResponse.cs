using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ ReadChat.
/// Docs: https://green-api.com/en/docs/api/marks/ReadChat/
/// </summary>
public sealed class ReadChatResponse
{
    /// <summary>Флаг успешной отметки сообщений как прочитанных.</summary>
    [JsonProperty("setRead")]
    public bool SetRead { get; set; }
}