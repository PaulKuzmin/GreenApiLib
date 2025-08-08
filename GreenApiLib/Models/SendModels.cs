using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GreenApiLib.Models;

/// <summary>
/// Универсальный ответ на исходящую отправку: содержит id отправленного сообщения.
/// В большинстве методов GREEN-API возвращается именно это поле.
/// </summary>
public sealed class SendMessageResponse
{
    /// <summary>Идентификатор отправленного сообщения.</summary>
    [JsonProperty("idMessage")]
    public string IdMessage { get; set; }
}

// ---------------- Buttons ----------------

/// <summary>
/// Кнопка для метода SendButtons.
/// Docs: https://green-api.com/en/docs/api/sending/SendButtons/
/// </summary>
public sealed class ButtonItem
{
    /// <summary>Идентификатор кнопки (например, "1").</summary>
    [JsonProperty("buttonId")] public string ButtonId { get; set; }

    /// <summary>Текст кнопки.</summary>
    [JsonProperty("buttonText")] public string ButtonText { get; set; }
}

public sealed class SendButtonsRequest
{
    [JsonProperty("chatId")] public string ChatId { get; set; }
    [JsonProperty("message")] public string Message { get; set; }
    [JsonProperty("footer")] public string Footer { get; set; }
    [JsonProperty("buttons")] public List<ButtonItem> Buttons { get; set; }
    [JsonProperty("quotedMessageId")] public string QuotedMessageId { get; set; }
    [JsonProperty("archiveChat")] public bool? ArchiveChat { get; set; }
}

// ---------------- Template Buttons ----------------

[JsonConverter(typeof(StringEnumConverter))]
public enum TemplateButtonType
{
    [EnumMember(Value = "urlButton")] UrlButton,
    [EnumMember(Value = "callButton")] CallButton,
    [EnumMember(Value = "quickReplyButton")] QuickReplyButton
}

/// <summary>
/// Кнопка для SendTemplateButtons.
/// Поля активны в зависимости от типа:
///  - urlButton:   text + url
///  - callButton:  text + phoneNumber
///  - quickReply:  text + id
/// </summary>
public sealed class TemplateButton
{
    [JsonProperty("type")] public TemplateButtonType Type { get; set; }
    [JsonProperty("text")] public string Text { get; set; }
    [JsonProperty("url")] public string Url { get; set; }
    [JsonProperty("phoneNumber")] public string PhoneNumber { get; set; }
    [JsonProperty("id")] public string Id { get; set; }
}

public sealed class SendTemplateButtonsRequest
{
    [JsonProperty("chatId")] public string ChatId { get; set; }
    [JsonProperty("message")] public string Message { get; set; }
    [JsonProperty("templateButtons")] public List<TemplateButton> TemplateButtons { get; set; }
    [JsonProperty("footer")] public string Footer { get; set; }
    [JsonProperty("quotedMessageId")] public string QuotedMessageId { get; set; }
    [JsonProperty("archiveChat")] public bool? ArchiveChat { get; set; }
}

// ---------------- List Message ----------------

/// <summary>Строка списка (row) в секции list-message.</summary>
public sealed class ListRow
{
    [JsonProperty("id")] public string Id { get; set; }
    [JsonProperty("title")] public string Title { get; set; }
    [JsonProperty("description")] public string Description { get; set; }
}

/// <summary>Секция списка.</summary>
public sealed class ListSection
{
    [JsonProperty("title")] public string Title { get; set; }
    [JsonProperty("rows")] public List<ListRow> Rows { get; set; }
}

public sealed class SendListMessageRequest
{
    [JsonProperty("chatId")] public string ChatId { get; set; }
    [JsonProperty("message")] public string Message { get; set; }
    [JsonProperty("sections")] public List<ListSection> Sections { get; set; }
    [JsonProperty("title")] public string Title { get; set; }
    [JsonProperty("footer")] public string Footer { get; set; }
    [JsonProperty("buttonText")] public string ButtonText { get; set; }
    [JsonProperty("quotedMessageId")] public string QuotedMessageId { get; set; }
    [JsonProperty("archiveChat")] public bool? ArchiveChat { get; set; }
}

// ---------------- Contact ----------------

/// <summary>
/// Карточка контакта для отправки (SendContact).
/// Совместима с ContactBody из Queues, но вынесена сюда отдельно.
/// </summary>
public sealed class ContactCard
{
    [JsonProperty("phoneContact")] public string PhoneContact { get; set; } // без '+'
    [JsonProperty("firstName")] public string FirstName { get; set; }
    [JsonProperty("lastName")] public string LastName { get; set; }
    [JsonProperty("middleName")] public string MiddleName { get; set; }
    [JsonProperty("company")] public string Company { get; set; }
}

public sealed class SendContactRequest
{
    [JsonProperty("chatId")] public string ChatId { get; set; }
    [JsonProperty("contact")] public ContactCard Contact { get; set; }
    [JsonProperty("quotedMessageId")] public string QuotedMessageId { get; set; }
}

// ---------------- Location ----------------

public sealed class SendLocationRequest
{
    [JsonProperty("chatId")] public string ChatId { get; set; }
    [JsonProperty("latitude")] public double Latitude { get; set; }
    [JsonProperty("longitude")] public double Longitude { get; set; }
    [JsonProperty("nameLocation")] public string NameLocation { get; set; }
    [JsonProperty("address")] public string Address { get; set; }
    [JsonProperty("quotedMessageId")] public string QuotedMessageId { get; set; }
}

// ---------------- Text / Link ----------------

public sealed class SendTextMessageRequest
{
    [JsonProperty("chatId")] public string ChatId { get; set; }
    [JsonProperty("message")] public string Message { get; set; }
    [JsonProperty("quotedMessageId")] public string QuotedMessageId { get; set; }
    [JsonProperty("archiveChat")] public bool? ArchiveChat { get; set; }
}

public sealed class SendLinkRequest
{
    [JsonProperty("chatId")] public string ChatId { get; set; }
    [JsonProperty("urlLink")] public string UrlLink { get; set; }
    [JsonProperty("quotedMessageId")] public string QuotedMessageId { get; set; }
}

// ---------------- Files ----------------

public sealed class SendFileByUrlRequest
{
    [JsonProperty("chatId")] public string ChatId { get; set; }
    [JsonProperty("urlFile")] public string UrlFile { get; set; }
    [JsonProperty("fileName")] public string FileName { get; set; }
    [JsonProperty("caption")] public string Caption { get; set; }
    [JsonProperty("quotedMessageId")] public string QuotedMessageId { get; set; }
    [JsonProperty("archiveChat")] public bool? ArchiveChat { get; set; }
}

/// <summary>
/// Ответ UploadFile: как правило возвращает ссылку на загруженный файл.
/// </summary>
public sealed class UploadFileResponse
{
    [JsonProperty("urlFile")] public string UrlFile { get; set; }
    [JsonProperty("fileName")] public string FileName { get; set; }
    [JsonProperty("mimeType")] public string MimeType { get; set; }
    [JsonProperty("size")] public long? Size { get; set; }
}