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
/// Issued when an invoice payment is being processed.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoicePaymentProcessingWebhookEvent,
        InvoicePaymentProcessingWebhookEventFromRaw
    >)
)]
public sealed record class InvoicePaymentProcessingWebhookEvent : JsonModel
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
    public required ApiEnum<string, InvoicePaymentProcessingWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoicePaymentProcessingWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoicePaymentProcessingWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoicePaymentProcessingWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoicePaymentProcessingWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoicePaymentProcessingWebhookEventType>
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

    public InvoicePaymentProcessingWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoicePaymentProcessingWebhookEvent(
        InvoicePaymentProcessingWebhookEvent invoicePaymentProcessingWebhookEvent
    )
        : base(invoicePaymentProcessingWebhookEvent) { }
#pragma warning restore CS8618

    public InvoicePaymentProcessingWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoicePaymentProcessingWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoicePaymentProcessingWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoicePaymentProcessingWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoicePaymentProcessingWebhookEventFromRaw
    : IFromRawJson<InvoicePaymentProcessingWebhookEvent>
{
    /// <inheritdoc/>
    public InvoicePaymentProcessingWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoicePaymentProcessingWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoicePaymentProcessingWebhookEventPayloadStyleConverter))]
public enum InvoicePaymentProcessingWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoicePaymentProcessingWebhookEventPayloadStyleConverter
    : JsonConverter<InvoicePaymentProcessingWebhookEventPayloadStyle>
{
    public override InvoicePaymentProcessingWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoicePaymentProcessingWebhookEventPayloadStyle.Expanded,
            "standard" => InvoicePaymentProcessingWebhookEventPayloadStyle.Standard,
            _ => (InvoicePaymentProcessingWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoicePaymentProcessingWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoicePaymentProcessingWebhookEventPayloadStyle.Expanded => "expanded",
                InvoicePaymentProcessingWebhookEventPayloadStyle.Standard => "standard",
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
        InvoicePaymentProcessingWebhookEventProperties,
        InvoicePaymentProcessingWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoicePaymentProcessingWebhookEventProperties : JsonModel
{
    public required string? PaymentProviderID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_provider_id");
        }
        init { this._rawData.Set("payment_provider_id", value); }
    }

    public string? PaymentProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_provider");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("payment_provider", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.PaymentProviderID;
        _ = this.PaymentProvider;
    }

    public InvoicePaymentProcessingWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoicePaymentProcessingWebhookEventProperties(
        InvoicePaymentProcessingWebhookEventProperties invoicePaymentProcessingWebhookEventProperties
    )
        : base(invoicePaymentProcessingWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoicePaymentProcessingWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoicePaymentProcessingWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoicePaymentProcessingWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoicePaymentProcessingWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public InvoicePaymentProcessingWebhookEventProperties(string? paymentProviderID)
        : this()
    {
        this.PaymentProviderID = paymentProviderID;
    }
}

class InvoicePaymentProcessingWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoicePaymentProcessingWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoicePaymentProcessingWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoicePaymentProcessingWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoicePaymentProcessingWebhookEventTypeConverter))]
public enum InvoicePaymentProcessingWebhookEventType
{
    InvoicePaymentProcessing,
}

sealed class InvoicePaymentProcessingWebhookEventTypeConverter
    : JsonConverter<InvoicePaymentProcessingWebhookEventType>
{
    public override InvoicePaymentProcessingWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.payment_processing" =>
                InvoicePaymentProcessingWebhookEventType.InvoicePaymentProcessing,
            _ => (InvoicePaymentProcessingWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoicePaymentProcessingWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoicePaymentProcessingWebhookEventType.InvoicePaymentProcessing =>
                    "invoice.payment_processing",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
