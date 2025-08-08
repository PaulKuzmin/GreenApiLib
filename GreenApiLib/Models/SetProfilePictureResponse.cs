using Newtonsoft.Json;

namespace GreenApiLib.Models;

/// <summary>
/// Ответ установки аватара.
/// Docs: https://green-api.com/en/docs/api/account/SetProfilePicture/
/// </summary>
public sealed class SetProfilePictureResponse
{
    [JsonProperty("reason")] public string Reason { get; set; }
    [JsonProperty("urlAvatar")] public string UrlAvatar { get; set; }
    [JsonProperty("setProfilePicture")] public bool SetProfilePicture { get; set; }
}