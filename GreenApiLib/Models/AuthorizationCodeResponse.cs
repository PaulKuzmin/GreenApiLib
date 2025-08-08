using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ на получение кода авторизации.
/// Docs: https://green-api.com/en/docs/api/account/GetAuthorizationCode/
/// </summary>
public sealed class AuthorizationCodeResponse
{
    [JsonProperty("status")] public bool Status { get; set; }

    /// <summary>СМС-код при успехе (если предусмотрено тарифом/режимом).</summary>
    [JsonProperty("code")] public string Code { get; set; }
}