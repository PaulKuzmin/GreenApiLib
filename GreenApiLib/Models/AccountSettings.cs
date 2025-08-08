using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Текущие настройки аккаунта.
/// Docs: https://green-api.com/en/docs/api/account/GetSettings/
/// </summary>
public sealed class AccountSettings
{
    /// <summary>Идентификатор WhatsApp (WID).</summary>
    [JsonProperty("wid")]
    public string Wid { get; set; }

    // В спецификации есть несколько устаревших полей; оставляем на всякий случай.
    [JsonProperty("countryInstance")] public string CountryInstance { get; set; }
    [JsonProperty("typeAccount")] public string TypeAccount { get; set; }

    /// <summary>URL вебхука (если настроен).</summary>
    [JsonProperty("webhookUrl")]
    public string WebhookUrl { get; set; }

    /// <summary>Токен для подписи вебхуков.</summary>
    [JsonProperty("webhookUrlToken")]
    public string WebhookUrlToken { get; set; }

    /// <summary>Задержка отправки сообщений, мс.</summary>
    [JsonProperty("delaySendMessagesMilliseconds")]
    public int? DelaySendMessagesMilliseconds { get; set; }

    /// <summary>Помечать входящие сообщения прочитанными.</summary>
    [JsonProperty("markIncomingMessagesReaded")]
    public YesNo? MarkIncomingMessagesReaded { get; set; }

    /// <summary>Помечать входящие прочитанными при ответе.</summary>
    [JsonProperty("markIncomingMessagesReadedOnReply")]
    public YesNo? MarkIncomingMessagesReadedOnReply { get; set; }

    /// <summary>Вебхук: исходящие события (общие).</summary>
    [JsonProperty("outgoingWebhook")]
    public YesNo? OutgoingWebhook { get; set; }

    /// <summary>Вебхук: исходящие сообщения (из клиента).</summary>
    [JsonProperty("outgoingMessageWebhook")]
    public YesNo? OutgoingMessageWebhook { get; set; }

    /// <summary>Вебхук: исходящие сообщения, отправленные через API.</summary>
    [JsonProperty("outgoingAPIMessageWebhook")]
    public YesNo? OutgoingApiMessageWebhook { get; set; }

    /// <summary>Вебхук: входящие сообщения.</summary>
    [JsonProperty("incomingWebhook")]
    public YesNo? IncomingWebhook { get; set; }

    /// <summary>Вебхук: события устройства (может быть временно недоступно).</summary>
    [JsonProperty("deviceWebhook")]
    public YesNo? DeviceWebhook { get; set; }

    /// <summary>Вебхук: изменения состояния инстанса (устар.).</summary>
    [JsonProperty("statusInstanceWebhook")]
    public YesNo? StatusInstanceWebhook { get; set; }

    /// <summary>Вебхук: изменения state (рекомендуется вместо устаревшего).</summary>
    [JsonProperty("stateWebhook")]
    public YesNo? StateWebhook { get; set; }

    /// <summary>Поддерживать статус «онлайн».</summary>
    [JsonProperty("keepOnlineStatus")]
    public YesNo? KeepOnlineStatus { get; set; }

    /// <summary>Вебхук: голосования/опросы.</summary>
    [JsonProperty("pollMessageWebhook")]
    public YesNo? PollMessageWebhook { get; set; }

    /// <summary>Вебхук: входящие блокировки (может быть временно недоступно).</summary>
    [JsonProperty("incomingBlockWebhook")]
    public YesNo? IncomingBlockWebhook { get; set; }

    /// <summary>Вебхук: входящие звонки.</summary>
    [JsonProperty("incomingCallWebhook")]
    public YesNo? IncomingCallWebhook { get; set; }

    /// <summary>Вебхук: редактированные сообщения.</summary>
    [JsonProperty("editedMessageWebhook")]
    public YesNo? EditedMessageWebhook { get; set; }

    /// <summary>Вебхук: удалённые сообщения.</summary>
    [JsonProperty("deletedMessageWebhook")]
    public YesNo? DeletedMessageWebhook { get; set; }
}