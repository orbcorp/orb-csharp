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
/// Issued when a subscription is updated.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionEditedWebhookEvent,
        SubscriptionEditedWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionEditedWebhookEvent : JsonModel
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
    public required ApiEnum<string, SubscriptionEditedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionEditedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SubscriptionEditedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionEditedWebhookEventProperties>(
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
    public required ApiEnum<string, SubscriptionEditedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionEditedWebhookEventType>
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

    public SubscriptionEditedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionEditedWebhookEvent(
        SubscriptionEditedWebhookEvent subscriptionEditedWebhookEvent
    )
        : base(subscriptionEditedWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionEditedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionEditedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionEditedWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionEditedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionEditedWebhookEventFromRaw : IFromRawJson<SubscriptionEditedWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionEditedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionEditedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionEditedWebhookEventPayloadStyleConverter))]
public enum SubscriptionEditedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionEditedWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionEditedWebhookEventPayloadStyle>
{
    public override SubscriptionEditedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionEditedWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionEditedWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionEditedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionEditedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionEditedWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionEditedWebhookEventPayloadStyle.Standard => "standard",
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
        SubscriptionEditedWebhookEventProperties,
        SubscriptionEditedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionEditedWebhookEventProperties : JsonModel
{
    public required SubscriptionEditedWebhookEventPropertiesPreviousAttributes PreviousAttributes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionEditedWebhookEventPropertiesPreviousAttributes>(
                "previous_attributes"
            );
        }
        init { this._rawData.Set("previous_attributes", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.PreviousAttributes.Validate();
    }

    public SubscriptionEditedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionEditedWebhookEventProperties(
        SubscriptionEditedWebhookEventProperties subscriptionEditedWebhookEventProperties
    )
        : base(subscriptionEditedWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionEditedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionEditedWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionEditedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionEditedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionEditedWebhookEventProperties(
        SubscriptionEditedWebhookEventPropertiesPreviousAttributes previousAttributes
    )
        : this()
    {
        this.PreviousAttributes = previousAttributes;
    }
}

class SubscriptionEditedWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionEditedWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionEditedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionEditedWebhookEventProperties.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionEditedWebhookEventPropertiesPreviousAttributes,
        SubscriptionEditedWebhookEventPropertiesPreviousAttributesFromRaw
    >)
)]
public sealed record class SubscriptionEditedWebhookEventPropertiesPreviousAttributes : JsonModel
{
    public bool? AutoCollection
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("auto_collection");
        }
        init { this._rawData.Set("auto_collection", value); }
    }

    public bool? AutoIssuance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("auto_issuance");
        }
        init { this._rawData.Set("auto_issuance", value); }
    }

    public string? DefaultInvoiceMemo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("default_invoice_memo");
        }
        init { this._rawData.Set("default_invoice_memo", value); }
    }

    public string? InvoicingThreshold
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("invoicing_threshold");
        }
        init { this._rawData.Set("invoicing_threshold", value); }
    }

    public IReadOnlyDictionary<string, string>? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, string>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public long? NetTerms
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("net_terms");
        }
        init { this._rawData.Set("net_terms", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AutoCollection;
        _ = this.AutoIssuance;
        _ = this.DefaultInvoiceMemo;
        _ = this.InvoicingThreshold;
        _ = this.Metadata;
        _ = this.NetTerms;
    }

    public SubscriptionEditedWebhookEventPropertiesPreviousAttributes() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionEditedWebhookEventPropertiesPreviousAttributes(
        SubscriptionEditedWebhookEventPropertiesPreviousAttributes subscriptionEditedWebhookEventPropertiesPreviousAttributes
    )
        : base(subscriptionEditedWebhookEventPropertiesPreviousAttributes) { }
#pragma warning restore CS8618

    public SubscriptionEditedWebhookEventPropertiesPreviousAttributes(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionEditedWebhookEventPropertiesPreviousAttributes(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionEditedWebhookEventPropertiesPreviousAttributesFromRaw.FromRawUnchecked"/>
    public static SubscriptionEditedWebhookEventPropertiesPreviousAttributes FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionEditedWebhookEventPropertiesPreviousAttributesFromRaw
    : IFromRawJson<SubscriptionEditedWebhookEventPropertiesPreviousAttributes>
{
    /// <inheritdoc/>
    public SubscriptionEditedWebhookEventPropertiesPreviousAttributes FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionEditedWebhookEventPropertiesPreviousAttributes.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionEditedWebhookEventTypeConverter))]
public enum SubscriptionEditedWebhookEventType
{
    SubscriptionEdited,
}

sealed class SubscriptionEditedWebhookEventTypeConverter
    : JsonConverter<SubscriptionEditedWebhookEventType>
{
    public override SubscriptionEditedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.edited" => SubscriptionEditedWebhookEventType.SubscriptionEdited,
            _ => (SubscriptionEditedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionEditedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionEditedWebhookEventType.SubscriptionEdited => "subscription.edited",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
