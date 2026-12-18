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
/// Issued when a subscription plan change is scheduled.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionPlanChangeScheduledWebhookEvent,
        SubscriptionPlanChangeScheduledWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionPlanChangeScheduledWebhookEvent : JsonModel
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
        SubscriptionPlanChangeScheduledWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionPlanChangeScheduledWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SubscriptionPlanChangeScheduledWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionPlanChangeScheduledWebhookEventProperties>(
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
    public required ApiEnum<string, SubscriptionPlanChangeScheduledWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionPlanChangeScheduledWebhookEventType>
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

    public SubscriptionPlanChangeScheduledWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionPlanChangeScheduledWebhookEvent(
        SubscriptionPlanChangeScheduledWebhookEvent subscriptionPlanChangeScheduledWebhookEvent
    )
        : base(subscriptionPlanChangeScheduledWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionPlanChangeScheduledWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionPlanChangeScheduledWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionPlanChangeScheduledWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionPlanChangeScheduledWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionPlanChangeScheduledWebhookEventFromRaw
    : IFromRawJson<SubscriptionPlanChangeScheduledWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionPlanChangeScheduledWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionPlanChangeScheduledWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionPlanChangeScheduledWebhookEventPayloadStyleConverter))]
public enum SubscriptionPlanChangeScheduledWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionPlanChangeScheduledWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionPlanChangeScheduledWebhookEventPayloadStyle>
{
    public override SubscriptionPlanChangeScheduledWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionPlanChangeScheduledWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionPlanChangeScheduledWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionPlanChangeScheduledWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionPlanChangeScheduledWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionPlanChangeScheduledWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionPlanChangeScheduledWebhookEventPayloadStyle.Standard => "standard",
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
        SubscriptionPlanChangeScheduledWebhookEventProperties,
        SubscriptionPlanChangeScheduledWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionPlanChangeScheduledWebhookEventProperties : JsonModel
{
    public required string ChangeDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("change_date");
        }
        init { this._rawData.Set("change_date", value); }
    }

    public required string NewPlanID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("new_plan_id");
        }
        init { this._rawData.Set("new_plan_id", value); }
    }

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
        _ = this.ChangeDate;
        _ = this.NewPlanID;
        _ = this.PreviousPlanID;
    }

    public SubscriptionPlanChangeScheduledWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionPlanChangeScheduledWebhookEventProperties(
        SubscriptionPlanChangeScheduledWebhookEventProperties subscriptionPlanChangeScheduledWebhookEventProperties
    )
        : base(subscriptionPlanChangeScheduledWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionPlanChangeScheduledWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionPlanChangeScheduledWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionPlanChangeScheduledWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionPlanChangeScheduledWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionPlanChangeScheduledWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionPlanChangeScheduledWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionPlanChangeScheduledWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionPlanChangeScheduledWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionPlanChangeScheduledWebhookEventTypeConverter))]
public enum SubscriptionPlanChangeScheduledWebhookEventType
{
    SubscriptionPlanChangeScheduled,
}

sealed class SubscriptionPlanChangeScheduledWebhookEventTypeConverter
    : JsonConverter<SubscriptionPlanChangeScheduledWebhookEventType>
{
    public override SubscriptionPlanChangeScheduledWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.plan_change_scheduled" =>
                SubscriptionPlanChangeScheduledWebhookEventType.SubscriptionPlanChangeScheduled,
            _ => (SubscriptionPlanChangeScheduledWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionPlanChangeScheduledWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionPlanChangeScheduledWebhookEventType.SubscriptionPlanChangeScheduled =>
                    "subscription.plan_change_scheduled",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
