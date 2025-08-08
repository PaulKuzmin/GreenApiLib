using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace GreenApiLib.Models
{
    /// <summary>
    /// Ответ отправки статуса — идентификатор созданного статуса/сообщения.
    /// Подобно обычной отправке сообщений.
    /// </summary>
    public sealed class SendStatusResponse
    {
        /// <summary>Идентификатор статуса (сообщения).</summary>
        [JsonProperty("idMessage")]
        public string IdMessage { get; set; }
    }

    // ---------- Отправка текстового статуса ----------

    /// <summary>
    /// Шрифт текстового статуса (значения зависят от приложения; оставим как строки).
    /// Если захочешь — заменим на конкретный enum из вашей практики.
    /// </summary>
    public static class StatusFonts
    {
        public const string Default = "default";
        public const string Serif = "serif";
        public const string Mono = "mono";
        // добавь при необходимости
    }

    /// <summary>
    /// Тело запроса на отправку текстового статуса.
    /// Docs: https://green-api.com/en/docs/api/statuses/SendTextStatus/
    /// </summary>
    public sealed class SendTextStatusRequest
    {
        /// <summary>Текст статуса.</summary>
        [JsonProperty("message")] public string Message { get; set; }

        /// <summary>Цвет фона (hex, например #00FF00).</summary>
        [JsonProperty("backgroundColor")] public string BackgroundColor { get; set; }

        /// <summary>Шрифт (строкой, как в приложении).</summary>
        [JsonProperty("font")] public string Font { get; set; }

        /// <summary>Список получателей (chatId контактов/групп).</summary>
        [JsonProperty("participants")] public List<string> Participants { get; set; }
    }

    // ---------- Отправка голосового статуса ----------

    /// <summary>
    /// Тело запроса на отправку голосового статуса.
    /// Docs: https://green-api.com/en/docs/api/statuses/SendVoiceStatus/
    /// </summary>
    public sealed class SendVoiceStatusRequest
    {
        /// <summary>URL файла (аудио) для статуса.</summary>
        [JsonProperty("urlFile")] public string UrlFile { get; set; }

        /// <summary>Имя файла (расширение важно для корректного типа).</summary>
        [JsonProperty("fileName")] public string FileName { get; set; }

        /// <summary>Цвет фона (hex).</summary>
        [JsonProperty("backgroundColor")] public string BackgroundColor { get; set; }

        /// <summary>Получатели (chatId).</summary>
        [JsonProperty("participants")] public List<string> Participants { get; set; }
    }

    // ---------- Отправка фото/видео статуса ----------

    /// <summary>
    /// Тело запроса на отправку фото/видео статуса.
    /// Docs: https://green-api.com/en/docs/api/statuses/SendMediaStatus/
    /// </summary>
    public sealed class SendMediaStatusRequest
    {
        /// <summary>URL файла (картинка/видео).</summary>
        [JsonProperty("urlFile")] public string UrlFile { get; set; }

        /// <summary>Имя файла.</summary>
        [JsonProperty("fileName")] public string FileName { get; set; }

        /// <summary>Подпись к статусу.</summary>
        [JsonProperty("caption")] public string Caption { get; set; }

        /// <summary>Получатели (chatId).</summary>
        [JsonProperty("participants")] public List<string> Participants { get; set; }
    }

    // ---------- Получение входящих/исходящих статусов ----------

    /// <summary>
    /// Элемент статуса из списков getIncomingStatuses/getOutgoingStatuses.
    /// Общие поля типизированы; содержимое статуса — в Body (гибко).
    /// Docs:
    /// - Incoming: https://green-api.com/en/docs/api/statuses/GetIncomingStatuses/
    /// - Outgoing: https://green-api.com/en/docs/api/statuses/GetOutgoingStatuses/
    /// </summary>
    public sealed class StatusItem
    {
        /// <summary>Идентификатор статуса/сообщения.</summary>
        [JsonProperty("idMessage")] public string IdMessage { get; set; }

        /// <summary>Unix-время (секунды).</summary>
        [JsonProperty("timestamp")] public long? Timestamp { get; set; }

        /// <summary>Тип записи/сообщения (строкой).</summary>
        [JsonProperty("type")] public string Type { get; set; }

        /// <summary>Произвольные данные статуса (могут зависеть от типа).</summary>
        [JsonProperty("body")] public JObject Body { get; set; }
    }

    /// <summary>
    /// Ответ методов getIncomingStatuses/getOutgoingStatuses.
    /// </summary>
    public sealed class StatusListResponse
    {
        [JsonProperty("messages")] public List<StatusItem> Messages { get; set; }
    }

    // ---------- Статистика по статусу ----------

    /// <summary>
    /// Статистика доставки статуса по получателям.
    /// Docs: https://green-api.com/en/docs/api/statuses/GetStatusStatistic/
    /// </summary>
    public sealed class StatusStatisticResponse
    {
        /// <summary>Идентификаторы получателей, у кого статус помечен «отправлено».</summary>
        [JsonProperty("sent")] public List<string> Sent { get; set; }

        /// <summary>Идентификаторы получателей, у кого статус «доставлено».</summary>
        [JsonProperty("delivered")] public List<string> Delivered { get; set; }

        /// <summary>Идентификаторы получателей, у кого статус «прочитано».</summary>
        [JsonProperty("read")] public List<string> Read { get; set; }
    }
}
