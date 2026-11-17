using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Subscriptions;

[JsonConverter(typeof(SubscriptionStatusFilterConverter))]
public enum SubscriptionStatusFilter
{
    Active,
    Ended,
    Upcoming,
}

sealed class SubscriptionStatusFilterConverter : JsonConverter<SubscriptionStatusFilter>
{
    public override SubscriptionStatusFilter Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => SubscriptionStatusFilter.Active,
            "ended" => SubscriptionStatusFilter.Ended,
            "upcoming" => SubscriptionStatusFilter.Upcoming,
            _ => (SubscriptionStatusFilter)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionStatusFilter value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionStatusFilter.Active => "active",
                SubscriptionStatusFilter.Ended => "ended",
                SubscriptionStatusFilter.Upcoming => "upcoming",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
