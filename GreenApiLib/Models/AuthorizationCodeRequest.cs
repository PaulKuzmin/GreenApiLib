using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Запрос коду авторизации по номеру телефона.
/// Docs: https://green-api.com/en/docs/api/account/GetAuthorizationCode/
/// </summary>
public sealed class AuthorizationCodeRequest
{
    [JsonProperty("phoneNumber")] public long PhoneNumber { get; set; }
}