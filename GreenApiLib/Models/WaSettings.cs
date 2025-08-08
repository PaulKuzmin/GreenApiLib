using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Текущие WA-настройки/информация.
/// Docs: https://green-api.com/en/docs/api/account/GetWaSettings/
/// </summary>
public sealed class WaSettings
{
    [JsonProperty("avatar")] public string Avatar { get; set; }
    [JsonProperty("phone")] public string Phone { get; set; }
    [JsonProperty("stateInstance")] public InstanceState StateInstance { get; set; }
    [JsonProperty("deviceId")] public string DeviceId { get; set; }
}