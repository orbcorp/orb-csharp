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
/// Issued when an event does not match any customer.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        EventUnmatchedEventWebhookEvent,
        EventUnmatchedEventWebhookEventFromRaw
    >)
)]
public sealed record class EventUnmatchedEventWebhookEvent : JsonModel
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
    public required ApiEnum<string, EventUnmatchedEventWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, EventUnmatchedEventWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required EventUnmatchedEventWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<EventUnmatchedEventWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, EventUnmatchedEventWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, EventUnmatchedEventWebhookEventType>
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

    public EventUnmatchedEventWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public EventUnmatchedEventWebhookEvent(
        EventUnmatchedEventWebhookEvent eventUnmatchedEventWebhookEvent
    )
        : base(eventUnmatchedEventWebhookEvent) { }
#pragma warning restore CS8618

    public EventUnmatchedEventWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    EventUnmatchedEventWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="EventUnmatchedEventWebhookEventFromRaw.FromRawUnchecked"/>
    public static EventUnmatchedEventWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class EventUnmatchedEventWebhookEventFromRaw : IFromRawJson<EventUnmatchedEventWebhookEvent>
{
    /// <inheritdoc/>
    public EventUnmatchedEventWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => EventUnmatchedEventWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(EventUnmatchedEventWebhookEventPayloadStyleConverter))]
public enum EventUnmatchedEventWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class EventUnmatchedEventWebhookEventPayloadStyleConverter
    : JsonConverter<EventUnmatchedEventWebhookEventPayloadStyle>
{
    public override EventUnmatchedEventWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => EventUnmatchedEventWebhookEventPayloadStyle.Expanded,
            "standard" => EventUnmatchedEventWebhookEventPayloadStyle.Standard,
            _ => (EventUnmatchedEventWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        EventUnmatchedEventWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                EventUnmatchedEventWebhookEventPayloadStyle.Expanded => "expanded",
                EventUnmatchedEventWebhookEventPayloadStyle.Standard => "standard",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        EventUnmatchedEventWebhookEventProperties,
        EventUnmatchedEventWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class EventUnmatchedEventWebhookEventProperties : JsonModel
{
    public required Event Event
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Event>("event");
        }
        init { this._rawData.Set("event", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Event.Validate();
    }

    public EventUnmatchedEventWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public EventUnmatchedEventWebhookEventProperties(
        EventUnmatchedEventWebhookEventProperties eventUnmatchedEventWebhookEventProperties
    )
        : base(eventUnmatchedEventWebhookEventProperties) { }
#pragma warning restore CS8618

    public EventUnmatchedEventWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    EventUnmatchedEventWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="EventUnmatchedEventWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static EventUnmatchedEventWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public EventUnmatchedEventWebhookEventProperties(Event event_)
        : this()
    {
        this.Event = event_;
    }
}

class EventUnmatchedEventWebhookEventPropertiesFromRaw
    : IFromRawJson<EventUnmatchedEventWebhookEventProperties>
{
    /// <inheritdoc/>
    public EventUnmatchedEventWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => EventUnmatchedEventWebhookEventProperties.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Event, EventFromRaw>))]
public sealed record class Event : JsonModel
{
    public required string? CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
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

    public required string? ExternalCustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("external_customer_id");
        }
        init { this._rawData.Set("external_customer_id", value); }
    }

    public required string IdempotencyKey
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("idempotency_key");
        }
        init { this._rawData.Set("idempotency_key", value); }
    }

    public required IReadOnlyDictionary<string, JsonElement> Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, JsonElement>>(
                "properties"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, JsonElement>>(
                "properties",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public required System::DateTimeOffset Timestamp
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("timestamp");
        }
        init { this._rawData.Set("timestamp", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CustomerID;
        _ = this.EventName;
        _ = this.ExternalCustomerID;
        _ = this.IdempotencyKey;
        _ = this.Properties;
        _ = this.Timestamp;
    }

    public Event() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Event(Event event_)
        : base(event_) { }
#pragma warning restore CS8618

    public Event(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Event(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="EventFromRaw.FromRawUnchecked"/>
    public static Event FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class EventFromRaw : IFromRawJson<Event>
{
    /// <inheritdoc/>
    public Event FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Event.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(EventUnmatchedEventWebhookEventTypeConverter))]
public enum EventUnmatchedEventWebhookEventType
{
    EventUnmatchedEvent,
}

sealed class EventUnmatchedEventWebhookEventTypeConverter
    : JsonConverter<EventUnmatchedEventWebhookEventType>
{
    public override EventUnmatchedEventWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "event.unmatched_event" => EventUnmatchedEventWebhookEventType.EventUnmatchedEvent,
            _ => (EventUnmatchedEventWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        EventUnmatchedEventWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                EventUnmatchedEventWebhookEventType.EventUnmatchedEvent => "event.unmatched_event",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
