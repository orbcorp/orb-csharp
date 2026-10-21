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
/// Issued when a subscription plan version change is scheduled.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionPlanVersionChangeScheduledWebhookEvent,
        SubscriptionPlanVersionChangeScheduledWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionPlanVersionChangeScheduledWebhookEvent : JsonModel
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
        SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SubscriptionPlanVersionChangeScheduledWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionPlanVersionChangeScheduledWebhookEventProperties>(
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
    public required ApiEnum<string, SubscriptionPlanVersionChangeScheduledWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionPlanVersionChangeScheduledWebhookEventType>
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

    public SubscriptionPlanVersionChangeScheduledWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionPlanVersionChangeScheduledWebhookEvent(
        SubscriptionPlanVersionChangeScheduledWebhookEvent subscriptionPlanVersionChangeScheduledWebhookEvent
    )
        : base(subscriptionPlanVersionChangeScheduledWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionPlanVersionChangeScheduledWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionPlanVersionChangeScheduledWebhookEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionPlanVersionChangeScheduledWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionPlanVersionChangeScheduledWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionPlanVersionChangeScheduledWebhookEventFromRaw
    : IFromRawJson<SubscriptionPlanVersionChangeScheduledWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionPlanVersionChangeScheduledWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionPlanVersionChangeScheduledWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyleConverter))]
public enum SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyle>
{
    public override SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyle.Expanded =>
                    "expanded",
                SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyle.Standard =>
                    "standard",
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
        SubscriptionPlanVersionChangeScheduledWebhookEventProperties,
        SubscriptionPlanVersionChangeScheduledWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionPlanVersionChangeScheduledWebhookEventProperties : JsonModel
{
    public required string EffectiveDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("effective_date");
        }
        init { this._rawData.Set("effective_date", value); }
    }

    public required long NewPlanVersionNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("new_plan_version_number");
        }
        init { this._rawData.Set("new_plan_version_number", value); }
    }

    public required long PreviousPlanVersionNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("previous_plan_version_number");
        }
        init { this._rawData.Set("previous_plan_version_number", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.EffectiveDate;
        _ = this.NewPlanVersionNumber;
        _ = this.PreviousPlanVersionNumber;
    }

    public SubscriptionPlanVersionChangeScheduledWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionPlanVersionChangeScheduledWebhookEventProperties(
        SubscriptionPlanVersionChangeScheduledWebhookEventProperties subscriptionPlanVersionChangeScheduledWebhookEventProperties
    )
        : base(subscriptionPlanVersionChangeScheduledWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionPlanVersionChangeScheduledWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionPlanVersionChangeScheduledWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionPlanVersionChangeScheduledWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionPlanVersionChangeScheduledWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionPlanVersionChangeScheduledWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionPlanVersionChangeScheduledWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionPlanVersionChangeScheduledWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionPlanVersionChangeScheduledWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionPlanVersionChangeScheduledWebhookEventTypeConverter))]
public enum SubscriptionPlanVersionChangeScheduledWebhookEventType
{
    SubscriptionPlanVersionChangeScheduled,
}

sealed class SubscriptionPlanVersionChangeScheduledWebhookEventTypeConverter
    : JsonConverter<SubscriptionPlanVersionChangeScheduledWebhookEventType>
{
    public override SubscriptionPlanVersionChangeScheduledWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.plan_version_change_scheduled" =>
                SubscriptionPlanVersionChangeScheduledWebhookEventType.SubscriptionPlanVersionChangeScheduled,
            _ => (SubscriptionPlanVersionChangeScheduledWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionPlanVersionChangeScheduledWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionPlanVersionChangeScheduledWebhookEventType.SubscriptionPlanVersionChangeScheduled =>
                    "subscription.plan_version_change_scheduled",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
