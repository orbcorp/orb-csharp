using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when metric events are dropped by watermark threshold.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        MetricEventsDroppedByWatermarkWebhookEvent,
        MetricEventsDroppedByWatermarkWebhookEventFromRaw
    >)
)]
public sealed record class MetricEventsDroppedByWatermarkWebhookEvent : JsonModel
{
    /// <summary>
    /// The ID of this webhook event.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// The time at which this event was created, to the second.
    /// </summary>
    public required System::DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<
        string,
        MetricEventsDroppedByWatermarkWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    /// <summary>
    /// `window_start` and `window_end` are ISO-8601 strings rather than datetimes:
    /// the untyped message called `.isoformat()` on them, so they keep microseconds
    /// where the webhook JSON provider would have truncated them.
    /// </summary>
    public required MetricEventsDroppedByWatermarkWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<MetricEventsDroppedByWatermarkWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public MetricEventsDroppedByWatermarkWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MetricEventsDroppedByWatermarkWebhookEvent(
        MetricEventsDroppedByWatermarkWebhookEvent metricEventsDroppedByWatermarkWebhookEvent
    )
        : base(metricEventsDroppedByWatermarkWebhookEvent) { }
#pragma warning restore CS8618

    public MetricEventsDroppedByWatermarkWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MetricEventsDroppedByWatermarkWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MetricEventsDroppedByWatermarkWebhookEventFromRaw.FromRawUnchecked"/>
    public static MetricEventsDroppedByWatermarkWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MetricEventsDroppedByWatermarkWebhookEventFromRaw
    : IFromRawJson<MetricEventsDroppedByWatermarkWebhookEvent>
{
    /// <inheritdoc/>
    public MetricEventsDroppedByWatermarkWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => MetricEventsDroppedByWatermarkWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(MetricEventsDroppedByWatermarkWebhookEventPayloadStyleConverter))]
public enum MetricEventsDroppedByWatermarkWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class MetricEventsDroppedByWatermarkWebhookEventPayloadStyleConverter
    : JsonConverter<MetricEventsDroppedByWatermarkWebhookEventPayloadStyle>
{
    public override MetricEventsDroppedByWatermarkWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Expanded,
            "standard" => MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Standard,
            _ => (MetricEventsDroppedByWatermarkWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        MetricEventsDroppedByWatermarkWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Expanded => "expanded",
                MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Standard => "standard",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// `window_start` and `window_end` are ISO-8601 strings rather than datetimes: the
/// untyped message called `.isoformat()` on them, so they keep microseconds where
/// the webhook JSON provider would have truncated them.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        MetricEventsDroppedByWatermarkWebhookEventProperties,
        MetricEventsDroppedByWatermarkWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class MetricEventsDroppedByWatermarkWebhookEventProperties : JsonModel
{
    public required long Dropped
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("dropped");
        }
        init { this._rawData.Set("dropped", value); }
    }

    public required string EventName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("event_name");
        }
        init { this._rawData.Set("event_name", value); }
    }

    public required long Total
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("total");
        }
        init { this._rawData.Set("total", value); }
    }

    public required string WindowEnd
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("window_end");
        }
        init { this._rawData.Set("window_end", value); }
    }

    public required string WindowStart
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("window_start");
        }
        init { this._rawData.Set("window_start", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Dropped;
        _ = this.EventName;
        _ = this.Total;
        _ = this.WindowEnd;
        _ = this.WindowStart;
    }

    public MetricEventsDroppedByWatermarkWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MetricEventsDroppedByWatermarkWebhookEventProperties(
        MetricEventsDroppedByWatermarkWebhookEventProperties metricEventsDroppedByWatermarkWebhookEventProperties
    )
        : base(metricEventsDroppedByWatermarkWebhookEventProperties) { }
#pragma warning restore CS8618

    public MetricEventsDroppedByWatermarkWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MetricEventsDroppedByWatermarkWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MetricEventsDroppedByWatermarkWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static MetricEventsDroppedByWatermarkWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MetricEventsDroppedByWatermarkWebhookEventPropertiesFromRaw
    : IFromRawJson<MetricEventsDroppedByWatermarkWebhookEventProperties>
{
    /// <inheritdoc/>
    public MetricEventsDroppedByWatermarkWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => MetricEventsDroppedByWatermarkWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(MetricEventsDroppedByWatermarkWebhookEventTypeConverter))]
public enum MetricEventsDroppedByWatermarkWebhookEventType
{
    MetricEventsDroppedByWatermark,
}

sealed class MetricEventsDroppedByWatermarkWebhookEventTypeConverter
    : JsonConverter<MetricEventsDroppedByWatermarkWebhookEventType>
{
    public override MetricEventsDroppedByWatermarkWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "metric.events_dropped_by_watermark" =>
                MetricEventsDroppedByWatermarkWebhookEventType.MetricEventsDroppedByWatermark,
            _ => (MetricEventsDroppedByWatermarkWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        MetricEventsDroppedByWatermarkWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                MetricEventsDroppedByWatermarkWebhookEventType.MetricEventsDroppedByWatermark =>
                    "metric.events_dropped_by_watermark",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
