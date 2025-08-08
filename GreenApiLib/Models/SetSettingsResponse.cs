using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ на установку настроек.
/// Docs: https://green-api.com/en/docs/api/account/SetSettings/
/// </summary>
public sealed class SetSettingsResponse
{
    [JsonProperty("saveSettings")] public bool SaveSettings { get; set; }
}