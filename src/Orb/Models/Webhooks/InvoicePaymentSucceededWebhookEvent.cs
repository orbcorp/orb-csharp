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
/// Issued when automated payment collection for an invoice succeeds for a configured
/// payment gateway.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoicePaymentSucceededWebhookEvent,
        InvoicePaymentSucceededWebhookEventFromRaw
    >)
)]
public sealed record class InvoicePaymentSucceededWebhookEvent : JsonModel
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
    public required ApiEnum<string, InvoicePaymentSucceededWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoicePaymentSucceededWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    /// <summary>
    /// `shared_payment_token_id` is only on the wire when the payment used one.
    /// </summary>
    public required InvoicePaymentSucceededWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoicePaymentSucceededWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoicePaymentSucceededWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoicePaymentSucceededWebhookEventType>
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

    public InvoicePaymentSucceededWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoicePaymentSucceededWebhookEvent(
        InvoicePaymentSucceededWebhookEvent invoicePaymentSucceededWebhookEvent
    )
        : base(invoicePaymentSucceededWebhookEvent) { }
#pragma warning restore CS8618

    public InvoicePaymentSucceededWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoicePaymentSucceededWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoicePaymentSucceededWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoicePaymentSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoicePaymentSucceededWebhookEventFromRaw : IFromRawJson<InvoicePaymentSucceededWebhookEvent>
{
    /// <inheritdoc/>
    public InvoicePaymentSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoicePaymentSucceededWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoicePaymentSucceededWebhookEventPayloadStyleConverter))]
public enum InvoicePaymentSucceededWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoicePaymentSucceededWebhookEventPayloadStyleConverter
    : JsonConverter<InvoicePaymentSucceededWebhookEventPayloadStyle>
{
    public override InvoicePaymentSucceededWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoicePaymentSucceededWebhookEventPayloadStyle.Expanded,
            "standard" => InvoicePaymentSucceededWebhookEventPayloadStyle.Standard,
            _ => (InvoicePaymentSucceededWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoicePaymentSucceededWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoicePaymentSucceededWebhookEventPayloadStyle.Expanded => "expanded",
                InvoicePaymentSucceededWebhookEventPayloadStyle.Standard => "standard",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// `shared_payment_token_id` is only on the wire when the payment used one.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoicePaymentSucceededWebhookEventProperties,
        InvoicePaymentSucceededWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoicePaymentSucceededWebhookEventProperties : JsonModel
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

    public string? SharedPaymentTokenID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("shared_payment_token_id");
        }
        init { this._rawData.Set("shared_payment_token_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.PaymentProvider;
        _ = this.PaymentProviderID;
        _ = this.PaymentProviderTransactionID;
        _ = this.SharedPaymentTokenID;
    }

    public InvoicePaymentSucceededWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoicePaymentSucceededWebhookEventProperties(
        InvoicePaymentSucceededWebhookEventProperties invoicePaymentSucceededWebhookEventProperties
    )
        : base(invoicePaymentSucceededWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoicePaymentSucceededWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoicePaymentSucceededWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoicePaymentSucceededWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoicePaymentSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoicePaymentSucceededWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoicePaymentSucceededWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoicePaymentSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoicePaymentSucceededWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoicePaymentSucceededWebhookEventTypeConverter))]
public enum InvoicePaymentSucceededWebhookEventType
{
    InvoicePaymentSucceeded,
}

sealed class InvoicePaymentSucceededWebhookEventTypeConverter
    : JsonConverter<InvoicePaymentSucceededWebhookEventType>
{
    public override InvoicePaymentSucceededWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.payment_succeeded" =>
                InvoicePaymentSucceededWebhookEventType.InvoicePaymentSucceeded,
            _ => (InvoicePaymentSucceededWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoicePaymentSucceededWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoicePaymentSucceededWebhookEventType.InvoicePaymentSucceeded =>
                    "invoice.payment_succeeded",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
