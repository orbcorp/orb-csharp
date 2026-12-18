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
/// Issued when a scheduled subscription cancellation is unscheduled.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionCancellationUnscheduledWebhookEvent,
        SubscriptionCancellationUnscheduledWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionCancellationUnscheduledWebhookEvent : JsonModel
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
        SubscriptionCancellationUnscheduledWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionCancellationUnscheduledWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SubscriptionCancellationUnscheduledWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionCancellationUnscheduledWebhookEventProperties>(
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
    public required ApiEnum<string, SubscriptionCancellationUnscheduledWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionCancellationUnscheduledWebhookEventType>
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

    public SubscriptionCancellationUnscheduledWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCancellationUnscheduledWebhookEvent(
        SubscriptionCancellationUnscheduledWebhookEvent subscriptionCancellationUnscheduledWebhookEvent
    )
        : base(subscriptionCancellationUnscheduledWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionCancellationUnscheduledWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCancellationUnscheduledWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCancellationUnscheduledWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionCancellationUnscheduledWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionCancellationUnscheduledWebhookEventFromRaw
    : IFromRawJson<SubscriptionCancellationUnscheduledWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionCancellationUnscheduledWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionCancellationUnscheduledWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionCancellationUnscheduledWebhookEventPayloadStyleConverter))]
public enum SubscriptionCancellationUnscheduledWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionCancellationUnscheduledWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionCancellationUnscheduledWebhookEventPayloadStyle>
{
    public override SubscriptionCancellationUnscheduledWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionCancellationUnscheduledWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionCancellationUnscheduledWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionCancellationUnscheduledWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionCancellationUnscheduledWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionCancellationUnscheduledWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionCancellationUnscheduledWebhookEventPayloadStyle.Standard => "standard",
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
        SubscriptionCancellationUnscheduledWebhookEventProperties,
        SubscriptionCancellationUnscheduledWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionCancellationUnscheduledWebhookEventProperties : JsonModel
{
    public required string OriginalCancellationDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("original_cancellation_date");
        }
        init { this._rawData.Set("original_cancellation_date", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.OriginalCancellationDate;
    }

    public SubscriptionCancellationUnscheduledWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCancellationUnscheduledWebhookEventProperties(
        SubscriptionCancellationUnscheduledWebhookEventProperties subscriptionCancellationUnscheduledWebhookEventProperties
    )
        : base(subscriptionCancellationUnscheduledWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionCancellationUnscheduledWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCancellationUnscheduledWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCancellationUnscheduledWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionCancellationUnscheduledWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionCancellationUnscheduledWebhookEventProperties(
        string originalCancellationDate
    )
        : this()
    {
        this.OriginalCancellationDate = originalCancellationDate;
    }
}

class SubscriptionCancellationUnscheduledWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionCancellationUnscheduledWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionCancellationUnscheduledWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionCancellationUnscheduledWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionCancellationUnscheduledWebhookEventTypeConverter))]
public enum SubscriptionCancellationUnscheduledWebhookEventType
{
    SubscriptionCancellationUnscheduled,
}

sealed class SubscriptionCancellationUnscheduledWebhookEventTypeConverter
    : JsonConverter<SubscriptionCancellationUnscheduledWebhookEventType>
{
    public override SubscriptionCancellationUnscheduledWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.cancellation_unscheduled" =>
                SubscriptionCancellationUnscheduledWebhookEventType.SubscriptionCancellationUnscheduled,
            _ => (SubscriptionCancellationUnscheduledWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionCancellationUnscheduledWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionCancellationUnscheduledWebhookEventType.SubscriptionCancellationUnscheduled =>
                    "subscription.cancellation_unscheduled",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
