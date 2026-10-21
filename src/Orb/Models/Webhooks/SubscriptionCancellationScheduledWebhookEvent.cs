using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Subscriptions = Orb.Models.Subscriptions;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a subscription cancellation is scheduled.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionCancellationScheduledWebhookEvent,
        SubscriptionCancellationScheduledWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionCancellationScheduledWebhookEvent : JsonModel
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
        SubscriptionCancellationScheduledWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionCancellationScheduledWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SubscriptionCancellationScheduledWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionCancellationScheduledWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// A [subscription](/core-concepts#subscription) represents the purchase of
    /// a plan by a customer.
    ///
    /// <para>By default, subscriptions begin on the day that they're created and
    /// renew automatically for each billing cycle at the cadence that's configured
    /// in the plan definition.</para>
    ///
    /// <para>Subscriptions also default to **beginning of month alignment**, which
    /// means the first invoice issued for the subscription will have pro-rated charges
    /// between the `start_date` and the first of the following month. Subsequent
    /// billing periods will always start and end on a month boundary (e.g. subsequent
    /// month starts for monthly billing).</para>
    ///
    /// <para>Depending on the plan configuration, any _flat_ recurring fees will
    /// be billed either at the beginning (in-advance) or end (in-arrears) of each
    /// billing cycle. Plans default to **in-advance billing**. Usage-based fees are
    /// billed in arrears as usage is accumulated. In the normal course of events,
    /// you can expect an invoice to contain usage-based charges for the previous
    /// period, and a recurring fee for the following period.</para>
    /// </summary>
    public required Subscriptions::Subscription Subscription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Subscriptions::Subscription>("subscription");
        }
        init { this._rawData.Set("subscription", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, SubscriptionCancellationScheduledWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionCancellationScheduledWebhookEventType>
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
        this.Subscription.Validate();
        this.Type.Validate();
    }

    public SubscriptionCancellationScheduledWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCancellationScheduledWebhookEvent(
        SubscriptionCancellationScheduledWebhookEvent subscriptionCancellationScheduledWebhookEvent
    )
        : base(subscriptionCancellationScheduledWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionCancellationScheduledWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCancellationScheduledWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCancellationScheduledWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionCancellationScheduledWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionCancellationScheduledWebhookEventFromRaw
    : IFromRawJson<SubscriptionCancellationScheduledWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionCancellationScheduledWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionCancellationScheduledWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionCancellationScheduledWebhookEventPayloadStyleConverter))]
public enum SubscriptionCancellationScheduledWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionCancellationScheduledWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionCancellationScheduledWebhookEventPayloadStyle>
{
    public override SubscriptionCancellationScheduledWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionCancellationScheduledWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionCancellationScheduledWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionCancellationScheduledWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionCancellationScheduledWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionCancellationScheduledWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionCancellationScheduledWebhookEventPayloadStyle.Standard => "standard",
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
        SubscriptionCancellationScheduledWebhookEventProperties,
        SubscriptionCancellationScheduledWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionCancellationScheduledWebhookEventProperties : JsonModel
{
    public required string CancellationDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("cancellation_date");
        }
        init { this._rawData.Set("cancellation_date", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CancellationDate;
    }

    public SubscriptionCancellationScheduledWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCancellationScheduledWebhookEventProperties(
        SubscriptionCancellationScheduledWebhookEventProperties subscriptionCancellationScheduledWebhookEventProperties
    )
        : base(subscriptionCancellationScheduledWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionCancellationScheduledWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCancellationScheduledWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCancellationScheduledWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionCancellationScheduledWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionCancellationScheduledWebhookEventProperties(string cancellationDate)
        : this()
    {
        this.CancellationDate = cancellationDate;
    }
}

class SubscriptionCancellationScheduledWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionCancellationScheduledWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionCancellationScheduledWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionCancellationScheduledWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionCancellationScheduledWebhookEventTypeConverter))]
public enum SubscriptionCancellationScheduledWebhookEventType
{
    SubscriptionCancellationScheduled,
}

sealed class SubscriptionCancellationScheduledWebhookEventTypeConverter
    : JsonConverter<SubscriptionCancellationScheduledWebhookEventType>
{
    public override SubscriptionCancellationScheduledWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.cancellation_scheduled" =>
                SubscriptionCancellationScheduledWebhookEventType.SubscriptionCancellationScheduled,
            _ => (SubscriptionCancellationScheduledWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionCancellationScheduledWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionCancellationScheduledWebhookEventType.SubscriptionCancellationScheduled =>
                    "subscription.cancellation_scheduled",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
