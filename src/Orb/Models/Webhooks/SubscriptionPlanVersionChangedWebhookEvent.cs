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
/// Issued when a subscription's plan version has changed. A plan migration may move
/// subscriptions that have no customizations without issuing this event for each
/// one; use `plan.migration_completed` to learn that such a migration has finished.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionPlanVersionChangedWebhookEvent,
        SubscriptionPlanVersionChangedWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionPlanVersionChangedWebhookEvent : JsonModel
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
        SubscriptionPlanVersionChangedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionPlanVersionChangedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SubscriptionPlanVersionChangedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionPlanVersionChangedWebhookEventProperties>(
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
    public required ApiEnum<string, SubscriptionPlanVersionChangedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionPlanVersionChangedWebhookEventType>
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

    public SubscriptionPlanVersionChangedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionPlanVersionChangedWebhookEvent(
        SubscriptionPlanVersionChangedWebhookEvent subscriptionPlanVersionChangedWebhookEvent
    )
        : base(subscriptionPlanVersionChangedWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionPlanVersionChangedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionPlanVersionChangedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionPlanVersionChangedWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionPlanVersionChangedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionPlanVersionChangedWebhookEventFromRaw
    : IFromRawJson<SubscriptionPlanVersionChangedWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionPlanVersionChangedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionPlanVersionChangedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionPlanVersionChangedWebhookEventPayloadStyleConverter))]
public enum SubscriptionPlanVersionChangedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionPlanVersionChangedWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionPlanVersionChangedWebhookEventPayloadStyle>
{
    public override SubscriptionPlanVersionChangedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionPlanVersionChangedWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionPlanVersionChangedWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionPlanVersionChangedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionPlanVersionChangedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionPlanVersionChangedWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionPlanVersionChangedWebhookEventPayloadStyle.Standard => "standard",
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
        SubscriptionPlanVersionChangedWebhookEventProperties,
        SubscriptionPlanVersionChangedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionPlanVersionChangedWebhookEventProperties : JsonModel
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

    public SubscriptionPlanVersionChangedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionPlanVersionChangedWebhookEventProperties(
        SubscriptionPlanVersionChangedWebhookEventProperties subscriptionPlanVersionChangedWebhookEventProperties
    )
        : base(subscriptionPlanVersionChangedWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionPlanVersionChangedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionPlanVersionChangedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionPlanVersionChangedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionPlanVersionChangedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionPlanVersionChangedWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionPlanVersionChangedWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionPlanVersionChangedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionPlanVersionChangedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionPlanVersionChangedWebhookEventTypeConverter))]
public enum SubscriptionPlanVersionChangedWebhookEventType
{
    SubscriptionPlanVersionChanged,
}

sealed class SubscriptionPlanVersionChangedWebhookEventTypeConverter
    : JsonConverter<SubscriptionPlanVersionChangedWebhookEventType>
{
    public override SubscriptionPlanVersionChangedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.plan_version_changed" =>
                SubscriptionPlanVersionChangedWebhookEventType.SubscriptionPlanVersionChanged,
            _ => (SubscriptionPlanVersionChangedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionPlanVersionChangedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionPlanVersionChangedWebhookEventType.SubscriptionPlanVersionChanged =>
                    "subscription.plan_version_changed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
