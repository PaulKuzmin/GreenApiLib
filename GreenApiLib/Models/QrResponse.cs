using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ на запрос QR-кода для авторизации.
/// Docs: https://green-api.com/en/docs/api/account/QR/
/// </summary>
public sealed class QrResponse
{
    /// <summary>Тип ответа: QR-код, ошибка или уже авторизован.</summary>
    [JsonProperty("type")]
    public QrResponseType Type { get; set; }

    /// <summary>
    /// Содержимое:
    /// - при type=qrCode — base64 PNG изображения;
    /// - при type=error / alreadyLogged — текстовое сообщение.
    /// </summary>
    [JsonProperty("message")] public string Message { get; set; }
}