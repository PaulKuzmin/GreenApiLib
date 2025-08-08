using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Запрос на скачивание файла по входящему/исходящему сообщению.
/// Docs: https://green-api.com/en/docs/api/receiving/files/DownloadFile/
/// </summary>
public sealed class DownloadFileRequest
{
    /// <summary>Идентификатор чата (например, 79001234567@c.us).</summary>
    [JsonProperty("chatId")]
    public string ChatId { get; set; }

    /// <summary>Идентификатор сообщения, в котором есть файл.</summary>
    [JsonProperty("idMessage")]
    public string IdMessage { get; set; }
}