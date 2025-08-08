using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ метода DownloadFile.
/// По спецификации возвращает метаданные и содержимое файла (Base64).
/// Docs: https://green-api.com/en/docs/api/receiving/files/DownloadFile/
/// </summary>
public sealed class DownloadFileResponse
{
    /// <summary>Имя файла.</summary>
    [JsonProperty("fileName")]
    public string FileName { get; set; }

    /// <summary>MIME-тип файла.</summary>
    [JsonProperty("mimeType")]
    public string MimeType { get; set; }

    /// <summary>Содержимое файла в Base64.</summary>
    [JsonProperty("fileData")]
    public string FileDataBase64 { get; set; }
}