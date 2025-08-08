using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Runtime.Serialization;
using System.Collections.Generic;

namespace GreenApiLib.Models;

/// <summary>Направление сообщения: входящее или исходящее.</summary>
[JsonConverter(typeof(StringEnumConverter))]
public enum MessageDirection
{
    [EnumMember(Value = "incoming")] Incoming,
    [EnumMember(Value = "outgoing")] Outgoing
}

/// <summary>Тип «контента» сообщения.</summary>
[JsonConverter(typeof(StringEnumConverter))]
public enum MessageContentType
{
    [EnumMember(Value = "textMessage")] TextMessage,
    [EnumMember(Value = "imageMessage")] ImageMessage,
    [EnumMember(Value = "videoMessage")] VideoMessage,
    [EnumMember(Value = "documentMessage")] DocumentMessage,
    [EnumMember(Value = "audioMessage")] AudioMessage,
    [EnumMember(Value = "stickerMessage")] StickerMessage,
    [EnumMember(Value = "reactionMessage")] ReactionMessage,
    [EnumMember(Value = "locationMessage")] LocationMessage,
    [EnumMember(Value = "contactMessage")] ContactMessage,
    [EnumMember(Value = "extendedTextMessage")] ExtendedTextMessage,
    [EnumMember(Value = "pollMessage")] PollMessage,
    [EnumMember(Value = "pollUpdateMessage")] PollUpdateMessage,
    [EnumMember(Value = "quotedMessage")] QuotedMessage
}

/// <summary>Статус исходящего сообщения.</summary>
[JsonConverter(typeof(StringEnumConverter))]
public enum OutgoingStatus
{
    [EnumMember(Value = "pending")] Pending,
    [EnumMember(Value = "sent")] Sent,
    [EnumMember(Value = "delivered")] Delivered,
    [EnumMember(Value = "read")] Read
}

/// <summary>Основная модель ответа GetMessage.</summary>
public sealed class JournalMessage
{
    /// <summary>Тип: incoming | outgoing.</summary>
    [JsonProperty("type")]
    public MessageDirection Type { get; set; }

    /// <summary>ID сообщения.</summary>
    [JsonProperty("idMessage")]
    public string IdMessage { get; set; }

    /// <summary>UNIX-время (секунды).</summary>
    [JsonProperty("timestamp")]
    public long Timestamp { get; set; }

    /// <summary>Тип контента сообщения.</summary>
    [JsonProperty("typeMessage")]
    public MessageContentType TypeMessage { get; set; }

    /// <summary>ID чата (например, 7902...@c.us или ...@g.us).</summary>
    [JsonProperty("chatId")]
    public string ChatId { get; set; }

    // --- Поля статусов и происхождения (только для исходящих) ---
    /// <summary>Статус исходящего сообщения (только для type=outgoing).</summary>
    [JsonProperty("statusMessage")]
    public OutgoingStatus? StatusMessage { get; set; }

    /// <summary>Сообщение отправлено через API (только для type=outgoing).</summary>
    [JsonProperty("sendByApi")]
    public bool? SendByApi { get; set; }

    // --- Текст и вложенные структуры для разных типов ---
    /// <summary>
    /// Простой текст. Заполняется при typeMessage=textMessage и также часто дублируется при extendedTextMessage.
    /// </summary>
    [JsonProperty("textMessage")]
    public string TextMessage { get; set; }

    /// <summary>Ссылка на загрузку файла (image/video/document/audio/sticker).</summary>
    [JsonProperty("downloadUrl")]
    public string DownloadUrl { get; set; }

    /// <summary>Подпись к файлу (для image/video/document/audio/sticker).</summary>
    [JsonProperty("caption")]
    public string Caption { get; set; }

    /// <summary>Имя файла (надёжно только для documentMessage).</summary>
    [JsonProperty("fileName")]
    public string FileName { get; set; }

    /// <summary>Превью (base64) для медиа.</summary>
    [JsonProperty("jpegThumbnail")]
    public string JpegThumbnail { get; set; }

    /// <summary>MIME-тип для медиа.</summary>
    [JsonProperty("mimeType")]
    public string MimeType { get; set; }

    /// <summary>Флаг анимации (для некоторых типов медиа).</summary>
    [JsonProperty("isAnimated")]
    public bool? IsAnimated { get; set; }

    /// <summary>Локация (для locationMessage).</summary>
    [JsonProperty("location")]
    public LocationData Location { get; set; }

    /// <summary>Контакт (для contactMessage).</summary>
    [JsonProperty("contact")]
    public ContactData Contact { get; set; }

    /// <summary>Расширенный текст / цитирование.</summary>
    [JsonProperty("extendedTextMessage")]
    public ExtendedTextMessageData ExtendedTextMessage { get; set; }

    /// <summary>Данные реакции (для reactionMessage).</summary>
    [JsonProperty("extendedTextMessageData")]
    public ReactionData ExtendedTextMessageData { get; set; }

    /// <summary>Данные опроса (для pollMessage/pollUpdateMessage).</summary>
    [JsonProperty("pollMessageData")]
    public PollMessageData PollMessageData { get; set; }

    /// <summary>Данные цитаты (для quotedMessage/reactionMessage).</summary>
    [JsonProperty("quotedMessage")]
    public QuotedMessageData QuotedMessage { get; set; }

    // --- Метки редактирования/удаления ---
    [JsonProperty("deletedMessageId")]
    public string DeletedMessageId { get; set; }

    [JsonProperty("editedMessageId")]
    public string EditedMessageId { get; set; }

    [JsonProperty("isEdited")]
    public bool? IsEdited { get; set; }

    [JsonProperty("isDeleted")]
    public bool? IsDeleted { get; set; }

    // --- Иногда встречаются и на верхнем уровне (могут отсутствовать) ---
    [JsonProperty("isForwarded")]
    public bool? IsForwarded { get; set; }

    [JsonProperty("forwardingScore")]
    public int? ForwardingScore { get; set; }
}

public sealed class LocationData
{
    [JsonProperty("nameLocation")] public string NameLocation { get; set; }
    [JsonProperty("address")] public string Address { get; set; }
    [JsonProperty("latitude")] public double? Latitude { get; set; }
    [JsonProperty("longitude")] public double? Longitude { get; set; }
    [JsonProperty("jpegThumbnail")] public string JpegThumbnail { get; set; }
    [JsonProperty("isForwarded")] public bool? IsForwarded { get; set; }
    [JsonProperty("forwardingScore")] public int? ForwardingScore { get; set; }
}

public sealed class ContactData
{
    [JsonProperty("displayName")] public string DisplayName { get; set; }
    [JsonProperty("vcard")] public string VCard { get; set; }
    [JsonProperty("isForwarded")] public bool? IsForwarded { get; set; }
    [JsonProperty("forwardingScore")] public int? ForwardingScore { get; set; }
}

public sealed class ExtendedTextMessageData
{
    [JsonProperty("text")] public string Text { get; set; }
    [JsonProperty("description")] public string Description { get; set; }
    [JsonProperty("title")] public string Title { get; set; }

    /// <summary>Тип превью (значение "None" помечено как устаревшее в доке, но иногда приходит).</summary>
    [JsonProperty("previewType")] public string PreviewType { get; set; }

    [JsonProperty("jpegThumbnail")] public string JpegThumbnail { get; set; }

    // Для quotedMessage:
    [JsonProperty("stanzaId")] public string StanzaId { get; set; }
    [JsonProperty("participant")] public string Participant { get; set; }

    // Форвард/счётчик — как в твоём примере
    [JsonProperty("isForwarded")] public bool? IsForwarded { get; set; }
    [JsonProperty("forwardingScore")] public int? ForwardingScore { get; set; }

    /// <summary>
    /// Только для видео: моментальный (instant) vs обычный. Если true — «video note».
    /// </summary>
    [JsonProperty("videoNote")] public bool? VideoNote { get; set; }
}

public sealed class ReactionData
{
    /// <summary>Текст реакции (эмодзи), поле по доке называется text.</summary>
    [JsonProperty("text")] public string Text { get; set; }
}

public sealed class PollMessageData
{
    [JsonProperty("stanzaId")] public string StanzaId { get; set; } // для обновлений
    [JsonProperty("name")] public string Name { get; set; }
    [JsonProperty("options")] public List<PollOption> Options { get; set; }
    [JsonProperty("votes")] public List<PollVote> Votes { get; set; }
    [JsonProperty("multipleAnswers")] public bool? MultipleAnswers { get; set; }
}

public sealed class PollOption
{
    [JsonProperty("optionName")] public string OptionName { get; set; }
}

public sealed class PollVote
{
    [JsonProperty("optionName")] public string OptionName { get; set; }
    [JsonProperty("optionVoters")] public List<string> OptionVoters { get; set; }
}

public sealed class QuotedMessageData
{
    [JsonProperty("stanzaId")] public string StanzaId { get; set; }
    [JsonProperty("participant")] public string Participant { get; set; }
    [JsonProperty("typeMessage")] public MessageContentType? TypeMessage { get; set; }

    // Остальные поля цитаты совпадают с полями верхнего уровня и заполняются по типу —
    // при необходимости можно расширить эту модель теми же свойствами, что у JournalMessage.
}