using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a payment method is deleted.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        PaymentMethodDeletedWebhookEvent,
        PaymentMethodDeletedWebhookEventFromRaw
    >)
)]
public sealed record class PaymentMethodDeletedWebhookEvent : JsonModel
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
    public required ApiEnum<string, PaymentMethodDeletedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PaymentMethodDeletedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    /// <summary>
    /// A payment method represents a customer's stored payment instrument held with
    /// an external payment provider (such as Adyen or Stripe).
    ///
    /// <para>The serialization is intentionally minimal for now; provider-pulled
    /// details (e.g. card display metadata) will be added over time.</para>
    /// </summary>
    public required PaymentMethodDeletedWebhookEventPaymentMethod PaymentMethod
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PaymentMethodDeletedWebhookEventPaymentMethod>(
                "payment_method"
            );
        }
        init { this._rawData.Set("payment_method", value); }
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
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, PaymentMethodDeletedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PaymentMethodDeletedWebhookEventType>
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
        this.PaymentMethod.Validate();
        _ = this.Properties;
        this.Type.Validate();
    }

    public PaymentMethodDeletedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentMethodDeletedWebhookEvent(
        PaymentMethodDeletedWebhookEvent paymentMethodDeletedWebhookEvent
    )
        : base(paymentMethodDeletedWebhookEvent) { }
#pragma warning restore CS8618

    public PaymentMethodDeletedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentMethodDeletedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PaymentMethodDeletedWebhookEventFromRaw.FromRawUnchecked"/>
    public static PaymentMethodDeletedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PaymentMethodDeletedWebhookEventFromRaw : IFromRawJson<PaymentMethodDeletedWebhookEvent>
{
    /// <inheritdoc/>
    public PaymentMethodDeletedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PaymentMethodDeletedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(PaymentMethodDeletedWebhookEventPayloadStyleConverter))]
public enum PaymentMethodDeletedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class PaymentMethodDeletedWebhookEventPayloadStyleConverter
    : JsonConverter<PaymentMethodDeletedWebhookEventPayloadStyle>
{
    public override PaymentMethodDeletedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => PaymentMethodDeletedWebhookEventPayloadStyle.Expanded,
            "standard" => PaymentMethodDeletedWebhookEventPayloadStyle.Standard,
            _ => (PaymentMethodDeletedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PaymentMethodDeletedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PaymentMethodDeletedWebhookEventPayloadStyle.Expanded => "expanded",
                PaymentMethodDeletedWebhookEventPayloadStyle.Standard => "standard",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// A payment method represents a customer's stored payment instrument held with an
/// external payment provider (such as Adyen or Stripe).
///
/// <para>The serialization is intentionally minimal for now; provider-pulled details
/// (e.g. card display metadata) will be added over time.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        PaymentMethodDeletedWebhookEventPaymentMethod,
        PaymentMethodDeletedWebhookEventPaymentMethodFromRaw
    >)
)]
public sealed record class PaymentMethodDeletedWebhookEventPaymentMethod : JsonModel
{
    /// <summary>
    /// The Orb-assigned unique identifier for the payment method.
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
    /// The time at which the payment method was created.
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
    /// The ID of the Orb customer this payment method is attached to.
    /// </summary>
    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    /// <summary>
    /// Whether this is the customer's default payment method on its payment gateway connection.
    /// </summary>
    public required bool Default
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("default");
        }
        init { this._rawData.Set("default", value); }
    }

    /// <summary>
    /// The identifier of this payment method in the external payment provider.
    /// </summary>
    public required string ExternalPaymentMethodID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("external_payment_method_id");
        }
        init { this._rawData.Set("external_payment_method_id", value); }
    }

    /// <summary>
    /// The type of the underlying payment instrument, e.g. `card` or `us_bank_account`.
    /// </summary>
    public required ApiEnum<
        string,
        PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType
    > PaymentMethodType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType>
            >("payment_method_type");
        }
        init { this._rawData.Set("payment_method_type", value); }
    }

    /// <summary>
    /// The external payment provider this method belongs to, derived from the linked
    /// payment gateway connection (e.g. `adyen` or `stripe`). Null if the connection
    /// has been removed.
    /// </summary>
    public required string? ProviderType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("provider_type");
        }
        init { this._rawData.Set("provider_type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.CustomerID;
        _ = this.Default;
        _ = this.ExternalPaymentMethodID;
        this.PaymentMethodType.Validate();
        _ = this.ProviderType;
    }

    public PaymentMethodDeletedWebhookEventPaymentMethod() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentMethodDeletedWebhookEventPaymentMethod(
        PaymentMethodDeletedWebhookEventPaymentMethod paymentMethodDeletedWebhookEventPaymentMethod
    )
        : base(paymentMethodDeletedWebhookEventPaymentMethod) { }
#pragma warning restore CS8618

    public PaymentMethodDeletedWebhookEventPaymentMethod(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentMethodDeletedWebhookEventPaymentMethod(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PaymentMethodDeletedWebhookEventPaymentMethodFromRaw.FromRawUnchecked"/>
    public static PaymentMethodDeletedWebhookEventPaymentMethod FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PaymentMethodDeletedWebhookEventPaymentMethodFromRaw
    : IFromRawJson<PaymentMethodDeletedWebhookEventPaymentMethod>
{
    /// <inheritdoc/>
    public PaymentMethodDeletedWebhookEventPaymentMethod FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PaymentMethodDeletedWebhookEventPaymentMethod.FromRawUnchecked(rawData);
}

/// <summary>
/// The type of the underlying payment instrument, e.g. `card` or `us_bank_account`.
/// </summary>
[JsonConverter(typeof(PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodTypeConverter))]
public enum PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType
{
    Card,
    UsBankAccount,
    Link,
    AmazonPay,
    Crypto,
}

sealed class PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodTypeConverter
    : JsonConverter<PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType>
{
    public override PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "card" => PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card,
            "us_bank_account" =>
                PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.UsBankAccount,
            "link" => PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Link,
            "amazon_pay" =>
                PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.AmazonPay,
            "crypto" => PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Crypto,
            _ => (PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card => "card",
                PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.UsBankAccount =>
                    "us_bank_account",
                PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Link => "link",
                PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.AmazonPay =>
                    "amazon_pay",
                PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Crypto => "crypto",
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
[JsonConverter(typeof(PaymentMethodDeletedWebhookEventTypeConverter))]
public enum PaymentMethodDeletedWebhookEventType
{
    PaymentMethodDeleted,
}

sealed class PaymentMethodDeletedWebhookEventTypeConverter
    : JsonConverter<PaymentMethodDeletedWebhookEventType>
{
    public override PaymentMethodDeletedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "payment_method.deleted" => PaymentMethodDeletedWebhookEventType.PaymentMethodDeleted,
            _ => (PaymentMethodDeletedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PaymentMethodDeletedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PaymentMethodDeletedWebhookEventType.PaymentMethodDeleted =>
                    "payment_method.deleted",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
