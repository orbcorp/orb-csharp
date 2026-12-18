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
/// Issued when a subscription trial ends.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionTrialEndedWebhookEvent,
        SubscriptionTrialEndedWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionTrialEndedWebhookEvent : JsonModel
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
    public required ApiEnum<string, SubscriptionTrialEndedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionTrialEndedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required JsonElement Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotAbsentElement("properties");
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
    public required ApiEnum<string, SubscriptionTrialEndedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionTrialEndedWebhookEventType>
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
        _ = this.Properties;
        this.Subscription.Validate();
        this.Type.Validate();
    }

    public SubscriptionTrialEndedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionTrialEndedWebhookEvent(
        SubscriptionTrialEndedWebhookEvent subscriptionTrialEndedWebhookEvent
    )
        : base(subscriptionTrialEndedWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionTrialEndedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionTrialEndedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionTrialEndedWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionTrialEndedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionTrialEndedWebhookEventFromRaw : IFromRawJson<SubscriptionTrialEndedWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionTrialEndedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionTrialEndedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionTrialEndedWebhookEventPayloadStyleConverter))]
public enum SubscriptionTrialEndedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionTrialEndedWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionTrialEndedWebhookEventPayloadStyle>
{
    public override SubscriptionTrialEndedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionTrialEndedWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionTrialEndedWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionTrialEndedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionTrialEndedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionTrialEndedWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionTrialEndedWebhookEventPayloadStyle.Standard => "standard",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionTrialEndedWebhookEventTypeConverter))]
public enum SubscriptionTrialEndedWebhookEventType
{
    SubscriptionTrialEnded,
}

sealed class SubscriptionTrialEndedWebhookEventTypeConverter
    : JsonConverter<SubscriptionTrialEndedWebhookEventType>
{
    public override SubscriptionTrialEndedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.trial_ended" =>
                SubscriptionTrialEndedWebhookEventType.SubscriptionTrialEnded,
            _ => (SubscriptionTrialEndedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionTrialEndedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionTrialEndedWebhookEventType.SubscriptionTrialEnded =>
                    "subscription.trial_ended",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
