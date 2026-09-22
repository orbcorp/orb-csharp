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
/// Issued when a subscription resource is created.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionCreatedWebhookEvent,
        SubscriptionCreatedWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionCreatedWebhookEvent : JsonModel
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
    public required ApiEnum<string, SubscriptionCreatedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionCreatedWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.Properties;
        this.Subscription.Validate();
        this.Type.Validate();
    }

    public SubscriptionCreatedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCreatedWebhookEvent(
        SubscriptionCreatedWebhookEvent subscriptionCreatedWebhookEvent
    )
        : base(subscriptionCreatedWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionCreatedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCreatedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCreatedWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionCreatedWebhookEventFromRaw : IFromRawJson<SubscriptionCreatedWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionCreatedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionCreatedWebhookEventTypeConverter))]
public enum SubscriptionCreatedWebhookEventType
{
    SubscriptionCreated,
}

sealed class SubscriptionCreatedWebhookEventTypeConverter
    : JsonConverter<SubscriptionCreatedWebhookEventType>
{
    public override SubscriptionCreatedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.created" => SubscriptionCreatedWebhookEventType.SubscriptionCreated,
            _ => (SubscriptionCreatedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionCreatedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionCreatedWebhookEventType.SubscriptionCreated => "subscription.created",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
