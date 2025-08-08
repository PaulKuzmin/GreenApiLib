using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Запрос на установку настроек аккаунта (все поля опциональны — указывайте только нужные).
/// Docs: https://green-api.com/en/docs/api/account/SetSettings/
/// </summary>
public sealed class SetSettingsRequest
{
    [JsonProperty("webhookUrl")] public string WebhookUrl { get; set; }
    [JsonProperty("webhookUrlToken")] public string WebhookUrlToken { get; set; }
    [JsonProperty("delaySendMessagesMilliseconds")] public int? DelaySendMessagesMilliseconds { get; set; }

    [JsonProperty("markIncomingMessagesReaded")] public YesNo? MarkIncomingMessagesReaded { get; set; }
    [JsonProperty("markIncomingMessagesReadedOnReply")] public YesNo? MarkIncomingMessagesReadedOnReply { get; set; }

    [JsonProperty("outgoingWebhook")] public YesNo? OutgoingWebhook { get; set; }
    [JsonProperty("outgoingMessageWebhook")] public YesNo? OutgoingMessageWebhook { get; set; }
    [JsonProperty("outgoingAPIMessageWebhook")] public YesNo? OutgoingApiMessageWebhook { get; set; }

    [JsonProperty("incomingWebhook")] public YesNo? IncomingWebhook { get; set; }
    [JsonProperty("deviceWebhook")] public YesNo? DeviceWebhook { get; set; }
    [JsonProperty("stateWebhook")] public YesNo? StateWebhook { get; set; }

    [JsonProperty("keepOnlineStatus")] public YesNo? KeepOnlineStatus { get; set; }
    [JsonProperty("pollMessageWebhook")] public YesNo? PollMessageWebhook { get; set; }
    [JsonProperty("incomingBlockWebhook")] public YesNo? IncomingBlockWebhook { get; set; }
    [JsonProperty("incomingCallWebhook")] public YesNo? IncomingCallWebhook { get; set; }
    [JsonProperty("editedMessageWebhook")] public YesNo? EditedMessageWebhook { get; set; }
    [JsonProperty("deletedMessageWebhook")] public YesNo? DeletedMessageWebhook { get; set; }
}