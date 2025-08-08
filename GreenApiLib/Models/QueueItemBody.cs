using Newtonsoft.Json;
using System.Collections.Generic;

namespace GreenApiLib.Models;

/// <summary>
/// Тело записи очереди. Поля опциональны и зависят от типа (sendMessage, sendFileByUrl, sendLocation и т.д.).
/// Список полей взят из спецификации ShowMessagesQueue.
/// </summary>
public sealed class QueueItemBody
{
    [JsonProperty("chatId")] public string ChatId { get; set; }
    [JsonProperty("message")] public string Message { get; set; }

    // ForwardMessages
    [JsonProperty("messages")] public List<ForwardMessageRef> Messages { get; set; }

    // Предпросмотр ссылок
    [JsonProperty("linkPreview")] public bool? LinkPreview { get; set; }
    [JsonProperty("typePreview")] public string TypePreview { get; set; } // large/small
    [JsonProperty("customPreview")] public CustomPreview CustomPreview { get; set; }

    // Цитирование
    [JsonProperty("quotedMessageId")] public string QuotedMessageId { get; set; }

    // Файлы / статусы
    [JsonProperty("fileName")] public string FileName { get; set; }
    [JsonProperty("caption")] public string Caption { get; set; }
    [JsonProperty("urlFile")] public string UrlFile { get; set; }
    [JsonProperty("archive")] public bool? Archive { get; set; } // deprecated (для sendFileByUrl)

    // Локация
    [JsonProperty("latitude")] public double? Latitude { get; set; }
    [JsonProperty("longitude")] public double? Longitude { get; set; }
    [JsonProperty("nameLocation")] public string NameLocation { get; set; }
    [JsonProperty("address")] public string Address { get; set; }

    // Контакт
    [JsonProperty("contact")] public ContactBody Contact { get; set; }

    // Статусы (status)
    [JsonProperty("backgroundColor")] public string BackgroundColor { get; set; }
    [JsonProperty("font")] public string Font { get; set; }
    [JsonProperty("participants")] public List<string> Participants { get; set; }

    // Ссылки (deprecated)
    [JsonProperty("urlLink")] public string UrlLink { get; set; }

    // Пересылка из:
    [JsonProperty("chatIdFrom")] public string ChatIdFrom { get; set; }
}

public sealed class ForwardMessageRef
{
    // В спецификации для массива messages тип не детализирован; оставим под расширение.
    [JsonProperty("id")] public string Id { get; set; }
}

public sealed class CustomPreview
{
    [JsonProperty("title")] public string Title { get; set; }
    [JsonProperty("description")] public string Description { get; set; }
    [JsonProperty("link")] public string Link { get; set; }
    [JsonProperty("urlFile")] public string UrlFile { get; set; }
    [JsonProperty("jpegThumbnail")] public string JpegThumbnail { get; set; } // base64
}

public sealed class ContactBody
{
    [JsonProperty("phoneContact")] public string PhoneContact { get; set; } // без +
    [JsonProperty("firstName")] public string FirstName { get; set; }
    [JsonProperty("lastName")] public string LastName { get; set; }
    [JsonProperty("middleName")] public string MiddleName { get; set; }
    [JsonProperty("company")] public string Company { get; set; }
}