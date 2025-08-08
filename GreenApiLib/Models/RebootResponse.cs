using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ на перезагрузку инстанса.
/// Docs: https://green-api.com/en/docs/api/account/Reboot/
/// </summary>
public sealed class RebootResponse
{
    [JsonProperty("isReboot")] public bool IsReboot { get; set; }
}