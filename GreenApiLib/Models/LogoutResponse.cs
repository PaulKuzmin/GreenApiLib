using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ на логаут.
/// Docs: https://green-api.com/en/docs/api/account/Logout/
/// </summary>
public sealed class LogoutResponse
{
    [JsonProperty("isLogout")] public bool IsLogout { get; set; }
}