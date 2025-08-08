using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Текущее состояние инстанса.
/// Docs: https://green-api.com/en/docs/api/account/GetStateInstance/
/// </summary>
public sealed class StateInstanceResponse
{
    [JsonProperty("stateInstance")]
    public InstanceState StateInstance { get; set; }
}