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
/// Issued when a subscription transitions from one plan to a different plan.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionPlanChangedWebhookEvent,
        SubscriptionPlanChangedWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionPlanChangedWebhookEvent : JsonModel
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
    public required ApiEnum<string, SubscriptionPlanChangedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionPlanChangedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SubscriptionPlanChangedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionPlanChangedWebhookEventProperties>(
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
    public required ApiEnum<string, SubscriptionPlanChangedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionPlanChangedWebhookEventType>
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

    public SubscriptionPlanChangedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionPlanChangedWebhookEvent(
        SubscriptionPlanChangedWebhookEvent subscriptionPlanChangedWebhookEvent
    )
        : base(subscriptionPlanChangedWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionPlanChangedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionPlanChangedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionPlanChangedWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionPlanChangedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionPlanChangedWebhookEventFromRaw : IFromRawJson<SubscriptionPlanChangedWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionPlanChangedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionPlanChangedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionPlanChangedWebhookEventPayloadStyleConverter))]
public enum SubscriptionPlanChangedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionPlanChangedWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionPlanChangedWebhookEventPayloadStyle>
{
    public override SubscriptionPlanChangedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionPlanChangedWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionPlanChangedWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionPlanChangedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionPlanChangedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionPlanChangedWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionPlanChangedWebhookEventPayloadStyle.Standard => "standard",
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
        SubscriptionPlanChangedWebhookEventProperties,
        SubscriptionPlanChangedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionPlanChangedWebhookEventProperties : JsonModel
{
    public required string PreviousPlanID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("previous_plan_id");
        }
        init { this._rawData.Set("previous_plan_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.PreviousPlanID;
    }

    public SubscriptionPlanChangedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionPlanChangedWebhookEventProperties(
        SubscriptionPlanChangedWebhookEventProperties subscriptionPlanChangedWebhookEventProperties
    )
        : base(subscriptionPlanChangedWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionPlanChangedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionPlanChangedWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionPlanChangedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionPlanChangedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionPlanChangedWebhookEventProperties(string previousPlanID)
        : this()
    {
        this.PreviousPlanID = previousPlanID;
    }
}

class SubscriptionPlanChangedWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionPlanChangedWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionPlanChangedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionPlanChangedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionPlanChangedWebhookEventTypeConverter))]
public enum SubscriptionPlanChangedWebhookEventType
{
    SubscriptionPlanChanged,
}

sealed class SubscriptionPlanChangedWebhookEventTypeConverter
    : JsonConverter<SubscriptionPlanChangedWebhookEventType>
{
    public override SubscriptionPlanChangedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.plan_changed" =>
                SubscriptionPlanChangedWebhookEventType.SubscriptionPlanChanged,
            _ => (SubscriptionPlanChangedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionPlanChangedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionPlanChangedWebhookEventType.SubscriptionPlanChanged =>
                    "subscription.plan_changed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
