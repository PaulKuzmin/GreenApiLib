using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace GreenApiLib.Models;

/// <summary>
/// Состояние инстанса (account state).
/// </summary>
[JsonConverter(typeof(StringEnumConverter))]
public enum InstanceState
{
    [EnumMember(Value = "notAuthorized")] NotAuthorized,
    [EnumMember(Value = "authorized")] Authorized,
    [EnumMember(Value = "blocked")] Blocked,
    [EnumMember(Value = "sleepMode")] SleepMode,
    [EnumMember(Value = "starting")] Starting,
    [EnumMember(Value = "yellowCard")] YellowCard
}