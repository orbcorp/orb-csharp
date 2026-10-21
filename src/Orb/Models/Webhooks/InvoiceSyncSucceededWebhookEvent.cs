using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Models = Orb.Models;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when an invoice sync succeeds.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceSyncSucceededWebhookEvent,
        InvoiceSyncSucceededWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceSyncSucceededWebhookEvent : JsonModel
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
    /// An [`Invoice`](/core-concepts#invoice) is a fundamental billing entity, representing
    /// the request for payment for a single subscription. This includes a set of
    /// line items, which correspond to prices in the subscription's plan and can
    /// represent fixed recurring fees or usage-based fees. They are generated at
    /// the end of a billing period, or as the result of an action, such as a cancellation.
    /// </summary>
    public required Models::Invoice Invoice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Models::Invoice>("invoice");
        }
        init { this._rawData.Set("invoice", value); }
    }

    /// <summary>
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<string, InvoiceSyncSucceededWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceSyncSucceededWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceSyncSucceededWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceSyncSucceededWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceSyncSucceededWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceSyncSucceededWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.Invoice.Validate();
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public InvoiceSyncSucceededWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceSyncSucceededWebhookEvent(
        InvoiceSyncSucceededWebhookEvent invoiceSyncSucceededWebhookEvent
    )
        : base(invoiceSyncSucceededWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceSyncSucceededWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceSyncSucceededWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceSyncSucceededWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceSyncSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceSyncSucceededWebhookEventFromRaw : IFromRawJson<InvoiceSyncSucceededWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceSyncSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceSyncSucceededWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoiceSyncSucceededWebhookEventPayloadStyleConverter))]
public enum InvoiceSyncSucceededWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceSyncSucceededWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceSyncSucceededWebhookEventPayloadStyle>
{
    public override InvoiceSyncSucceededWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceSyncSucceededWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceSyncSucceededWebhookEventPayloadStyle.Standard,
            _ => (InvoiceSyncSucceededWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceSyncSucceededWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceSyncSucceededWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceSyncSucceededWebhookEventPayloadStyle.Standard => "standard",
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
        InvoiceSyncSucceededWebhookEventProperties,
        InvoiceSyncSucceededWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceSyncSucceededWebhookEventProperties : JsonModel
{
    public required string? PaymentProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_provider");
        }
        init { this._rawData.Set("payment_provider", value); }
    }

    public required string? PaymentProviderID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_provider_id");
        }
        init { this._rawData.Set("payment_provider_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.PaymentProvider;
        _ = this.PaymentProviderID;
    }

    public InvoiceSyncSucceededWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceSyncSucceededWebhookEventProperties(
        InvoiceSyncSucceededWebhookEventProperties invoiceSyncSucceededWebhookEventProperties
    )
        : base(invoiceSyncSucceededWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceSyncSucceededWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceSyncSucceededWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceSyncSucceededWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceSyncSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceSyncSucceededWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceSyncSucceededWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceSyncSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceSyncSucceededWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceSyncSucceededWebhookEventTypeConverter))]
public enum InvoiceSyncSucceededWebhookEventType
{
    InvoiceSyncSucceeded,
}

sealed class InvoiceSyncSucceededWebhookEventTypeConverter
    : JsonConverter<InvoiceSyncSucceededWebhookEventType>
{
    public override InvoiceSyncSucceededWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.sync_succeeded" => InvoiceSyncSucceededWebhookEventType.InvoiceSyncSucceeded,
            _ => (InvoiceSyncSucceededWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceSyncSucceededWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceSyncSucceededWebhookEventType.InvoiceSyncSucceeded =>
                    "invoice.sync_succeeded",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
