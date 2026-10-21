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
/// Issued when automated payment collection for an invoice fails for a configured
/// payment gateway.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoicePaymentFailedWebhookEvent,
        InvoicePaymentFailedWebhookEventFromRaw
    >)
)]
public sealed record class InvoicePaymentFailedWebhookEvent : JsonModel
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
    public required ApiEnum<string, InvoicePaymentFailedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoicePaymentFailedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoicePaymentFailedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoicePaymentFailedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoicePaymentFailedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoicePaymentFailedWebhookEventType>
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

    public InvoicePaymentFailedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoicePaymentFailedWebhookEvent(
        InvoicePaymentFailedWebhookEvent invoicePaymentFailedWebhookEvent
    )
        : base(invoicePaymentFailedWebhookEvent) { }
#pragma warning restore CS8618

    public InvoicePaymentFailedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoicePaymentFailedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoicePaymentFailedWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoicePaymentFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoicePaymentFailedWebhookEventFromRaw : IFromRawJson<InvoicePaymentFailedWebhookEvent>
{
    /// <inheritdoc/>
    public InvoicePaymentFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoicePaymentFailedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoicePaymentFailedWebhookEventPayloadStyleConverter))]
public enum InvoicePaymentFailedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoicePaymentFailedWebhookEventPayloadStyleConverter
    : JsonConverter<InvoicePaymentFailedWebhookEventPayloadStyle>
{
    public override InvoicePaymentFailedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoicePaymentFailedWebhookEventPayloadStyle.Expanded,
            "standard" => InvoicePaymentFailedWebhookEventPayloadStyle.Standard,
            _ => (InvoicePaymentFailedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoicePaymentFailedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoicePaymentFailedWebhookEventPayloadStyle.Expanded => "expanded",
                InvoicePaymentFailedWebhookEventPayloadStyle.Standard => "standard",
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
        InvoicePaymentFailedWebhookEventProperties,
        InvoicePaymentFailedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoicePaymentFailedWebhookEventProperties : JsonModel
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

    public required string? PaymentProviderTransactionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_provider_transaction_id");
        }
        init { this._rawData.Set("payment_provider_transaction_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.PaymentProvider;
        _ = this.PaymentProviderID;
        _ = this.PaymentProviderTransactionID;
    }

    public InvoicePaymentFailedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoicePaymentFailedWebhookEventProperties(
        InvoicePaymentFailedWebhookEventProperties invoicePaymentFailedWebhookEventProperties
    )
        : base(invoicePaymentFailedWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoicePaymentFailedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoicePaymentFailedWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoicePaymentFailedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoicePaymentFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoicePaymentFailedWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoicePaymentFailedWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoicePaymentFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoicePaymentFailedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoicePaymentFailedWebhookEventTypeConverter))]
public enum InvoicePaymentFailedWebhookEventType
{
    InvoicePaymentFailed,
}

sealed class InvoicePaymentFailedWebhookEventTypeConverter
    : JsonConverter<InvoicePaymentFailedWebhookEventType>
{
    public override InvoicePaymentFailedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.payment_failed" => InvoicePaymentFailedWebhookEventType.InvoicePaymentFailed,
            _ => (InvoicePaymentFailedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoicePaymentFailedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoicePaymentFailedWebhookEventType.InvoicePaymentFailed =>
                    "invoice.payment_failed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
