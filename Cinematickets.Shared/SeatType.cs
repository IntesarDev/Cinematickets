using System.Text.Json.Serialization;

namespace Cinematickets.Shared;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SeatType
{
    Standard ,
    VIP
}

