using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GreenApiLib.Models;

/// <summary>
/// Булево в формате "yes"/"no", как в спецификации GREEN-API.
/// </summary>
[JsonConverter(typeof(StringEnumConverter))]
public enum YesNo
{
    [EnumMember(Value = "no")] No = 0,
    [EnumMember(Value = "yes")] Yes = 1
}