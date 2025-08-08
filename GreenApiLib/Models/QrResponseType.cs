using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace GreenApiLib.Models;

/// <summary>
/// Тип ответа при запросе QR-кода.
/// </summary>
[JsonConverter(typeof(StringEnumConverter))]
public enum QrResponseType
{
    [EnumMember(Value = "qrCode")] QrCode,
    [EnumMember(Value = "error")] Error,
    [EnumMember(Value = "alreadyLogged")] AlreadyLogged
}