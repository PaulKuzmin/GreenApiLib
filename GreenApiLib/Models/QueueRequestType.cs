using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace GreenApiLib.Models;

/// <summary>
/// Тип записи в очереди отправки.
/// Docs: https://green-api.com/en/docs/api/queues/ShowMessagesQueue/
/// </summary>
[JsonConverter(typeof(StringEnumConverter))]
public enum QueueRequestType
{
    [EnumMember(Value = "sendMessage")] SendMessage,
    [EnumMember(Value = "sendPoll")] SendPoll,
    [EnumMember(Value = "sendFileByUrl")] SendFileByUrl,
    [EnumMember(Value = "sendLocation")] SendLocation,
    [EnumMember(Value = "sendContact")] SendContact,
    [EnumMember(Value = "sendLink")] SendLink,         // deprecated
    [EnumMember(Value = "ForwardMessages")] ForwardMessages,
    [EnumMember(Value = "sendVoiceStatus")] SendVoiceStatus,
    [EnumMember(Value = "sendMediaStatus")] SendMediaStatus,
    [EnumMember(Value = "sendTextStatus")] SendTextStatus,
    [EnumMember(Value = "editMessage")] EditMessage
}