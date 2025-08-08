using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GreenApiLib.Models;

/// <summary>
/// Стандартные значения времени для исчезающих сообщений.
/// Docs: https://green-api.com/en/docs/api/service/SetDisappearingChat/
/// </summary>
[JsonConverter(typeof(StringEnumConverter))]
public enum DisappearingPreset
{
    /// <summary>Отключено (0 секунд).</summary>
    [EnumMember(Value = "0")] Sec0 = 0,

    /// <summary>24 часа (86400 секунд).</summary>
    [EnumMember(Value = "86400")] Sec86400 = 86400,

    /// <summary>7 дней (604800 секунд).</summary>
    [EnumMember(Value = "604800")] Sec604800 = 604800,

    /// <summary>90 дней (7776000 секунд).</summary>
    [EnumMember(Value = "7776000")] Sec7776000 = 7_776_000
}

// ---------- CheckWhatsapp ----------

public sealed class CheckWhatsappRequest
{
    /// <summary>Номер телефона в национальном формате без плюса.</summary>
    [JsonProperty("phoneNumber")]
    public long PhoneNumber { get; set; }
}

public sealed class CheckWhatsappResponse
{
    /// <summary>Есть ли аккаунт WhatsApp на указанном номере.</summary>
    [JsonProperty("existsWhatsapp")]
    public bool ExistsWhatsapp { get; set; }

    /// <summary>Идентификатор чата, если доступен (например, 7900...@c.us).</summary>
    [JsonProperty("chatId")]
    public string ChatId { get; set; }
}

// ---------- GetAvatar ----------

public sealed class GetAvatarRequest
{
    /// <summary>Идентификатор чата (например, 7900...@c.us или xxxx@g.us).</summary>
    [JsonProperty("chatId")]
    public string ChatId { get; set; }
}

public sealed class GetAvatarResponse
{
    /// <summary>Есть ли аватар у контакта/группы.</summary>
    [JsonProperty("exists")]
    public bool Exists { get; set; }

    /// <summary>URL аватара (если существует).</summary>
    [JsonProperty("urlAvatar")]
    public string UrlAvatar { get; set; }
}

// ---------- GetContactInfo ----------

public sealed class GetContactInfoRequest
{
    [JsonProperty("chatId")]
    public string ChatId { get; set; }
}

public sealed class GetContactInfoResponse
{
    /// <summary>Идентификатор чата.</summary>
    [JsonProperty("chatId")]
    public string ChatId { get; set; }

    /// <summary>Имя контакта (из телефонной книги или WA-профиля).</summary>
    [JsonProperty("name")]
    public string Name { get; set; }

    /// <summary>Номер телефона (если применимо).</summary>
    [JsonProperty("phone")]
    public string Phone { get; set; }

    /// <summary>URL аватара (может быть пустым).</summary>
    [JsonProperty("avatar")]
    public string Avatar { get; set; }

    /// <summary>Тип чата: user / group и т.п.</summary>
    [JsonProperty("type")]
    public string Type { get; set; }
}

// ---------- GetContacts ----------

public sealed class ContactItem
{
    [JsonProperty("id")] public string Id { get; set; }
    [JsonProperty("name")] public string Name { get; set; }
    [JsonProperty("contactName")] public string ContactName { get; set; }
    [JsonProperty("type")] public string Type { get; set; } // user / group
}

public sealed class GetContactsResponse
{
    [JsonProperty("contacts")]
    public List<ContactItem> Contacts { get; set; }
}

// ---------- Archive / Unarchive ----------

public sealed class ArchiveChatRequest
{
    [JsonProperty("chatId")]
    public string ChatId { get; set; }
}

public sealed class ArchiveChatResponse
{
    [JsonProperty("archive")]
    public bool Archive { get; set; }
}

public sealed class UnarchiveChatRequest
{
    [JsonProperty("chatId")]
    public string ChatId { get; set; }
}

public sealed class UnarchiveChatResponse
{
    [JsonProperty("unarchive")]
    public bool Unarchive { get; set; }
}

// ---------- Delete / Edit message ----------

public sealed class DeleteMessageRequest
{
    [JsonProperty("chatId")] public string ChatId { get; set; }
    [JsonProperty("idMessage")] public string IdMessage { get; set; }
    [JsonProperty("onlySenderDelete")] public bool OnlySenderDelete { get; set; }
}

public sealed class DeleteMessageResponse
{
    [JsonProperty("isDeleted")]
    public bool IsDeleted { get; set; }
}

public sealed class EditMessageRequest
{
    [JsonProperty("chatId")] public string ChatId { get; set; }
    [JsonProperty("idMessage")] public string IdMessage { get; set; }
    [JsonProperty("message")] public string Message { get; set; }
}

public sealed class EditMessageResponse
{
    [JsonProperty("edited")] public bool Edited { get; set; }
    [JsonProperty("idMessage")] public string IdMessage { get; set; }
}

// ---------- Disappearing chat ----------

public sealed class SetDisappearingChatRequest
{
    [JsonProperty("chatId")] public string ChatId { get; set; }

    /// <summary>
    /// Время жизни сообщений в секундах.
    /// Разрешены значения 0, 86400, 604800, 7776000 (см. DisappearingPreset).
    /// </summary>
    [JsonProperty("ephemeralExpiration")]
    public int EphemeralExpiration { get; set; }
}

public sealed class SetDisappearingChatResponse
{
    [JsonProperty("setDisappearingChat")]
    public bool SetDisappearingChat { get; set; }
}