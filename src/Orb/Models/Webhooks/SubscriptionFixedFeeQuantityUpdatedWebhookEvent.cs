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
/// Issued when a subscription's fixed fee quantity is updated.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionFixedFeeQuantityUpdatedWebhookEvent,
        SubscriptionFixedFeeQuantityUpdatedWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionFixedFeeQuantityUpdatedWebhookEvent : JsonModel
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
        SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SubscriptionFixedFeeQuantityUpdatedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionFixedFeeQuantityUpdatedWebhookEventProperties>(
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
    public required ApiEnum<string, SubscriptionFixedFeeQuantityUpdatedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionFixedFeeQuantityUpdatedWebhookEventType>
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

    public SubscriptionFixedFeeQuantityUpdatedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionFixedFeeQuantityUpdatedWebhookEvent(
        SubscriptionFixedFeeQuantityUpdatedWebhookEvent subscriptionFixedFeeQuantityUpdatedWebhookEvent
    )
        : base(subscriptionFixedFeeQuantityUpdatedWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionFixedFeeQuantityUpdatedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionFixedFeeQuantityUpdatedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionFixedFeeQuantityUpdatedWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionFixedFeeQuantityUpdatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionFixedFeeQuantityUpdatedWebhookEventFromRaw
    : IFromRawJson<SubscriptionFixedFeeQuantityUpdatedWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionFixedFeeQuantityUpdatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionFixedFeeQuantityUpdatedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyleConverter))]
public enum SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyle>
{
    public override SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyle.Standard => "standard",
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
        SubscriptionFixedFeeQuantityUpdatedWebhookEventProperties,
        SubscriptionFixedFeeQuantityUpdatedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionFixedFeeQuantityUpdatedWebhookEventProperties : JsonModel
{
    public required System::DateTimeOffset EffectiveDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("effective_date");
        }
        init { this._rawData.Set("effective_date", value); }
    }

    public required double NewQuantity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("new_quantity");
        }
        init { this._rawData.Set("new_quantity", value); }
    }

    public required double OldQuantity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("old_quantity");
        }
        init { this._rawData.Set("old_quantity", value); }
    }

    public required string PriceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("price_id");
        }
        init { this._rawData.Set("price_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.EffectiveDate;
        _ = this.NewQuantity;
        _ = this.OldQuantity;
        _ = this.PriceID;
    }

    public SubscriptionFixedFeeQuantityUpdatedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionFixedFeeQuantityUpdatedWebhookEventProperties(
        SubscriptionFixedFeeQuantityUpdatedWebhookEventProperties subscriptionFixedFeeQuantityUpdatedWebhookEventProperties
    )
        : base(subscriptionFixedFeeQuantityUpdatedWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionFixedFeeQuantityUpdatedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionFixedFeeQuantityUpdatedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionFixedFeeQuantityUpdatedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionFixedFeeQuantityUpdatedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionFixedFeeQuantityUpdatedWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionFixedFeeQuantityUpdatedWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionFixedFeeQuantityUpdatedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionFixedFeeQuantityUpdatedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionFixedFeeQuantityUpdatedWebhookEventTypeConverter))]
public enum SubscriptionFixedFeeQuantityUpdatedWebhookEventType
{
    SubscriptionFixedFeeQuantityUpdated,
}

sealed class SubscriptionFixedFeeQuantityUpdatedWebhookEventTypeConverter
    : JsonConverter<SubscriptionFixedFeeQuantityUpdatedWebhookEventType>
{
    public override SubscriptionFixedFeeQuantityUpdatedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.fixed_fee_quantity_updated" =>
                SubscriptionFixedFeeQuantityUpdatedWebhookEventType.SubscriptionFixedFeeQuantityUpdated,
            _ => (SubscriptionFixedFeeQuantityUpdatedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionFixedFeeQuantityUpdatedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionFixedFeeQuantityUpdatedWebhookEventType.SubscriptionFixedFeeQuantityUpdated =>
                    "subscription.fixed_fee_quantity_updated",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
