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
/// Issued when a payment method is created.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        PaymentMethodCreatedWebhookEvent,
        PaymentMethodCreatedWebhookEventFromRaw
    >)
)]
public sealed record class PaymentMethodCreatedWebhookEvent : JsonModel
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
    public required ApiEnum<string, PaymentMethodCreatedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PaymentMethodCreatedWebhookEventPayloadStyle>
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
    public required PaymentMethod PaymentMethod
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PaymentMethod>("payment_method");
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
    public required ApiEnum<string, PaymentMethodCreatedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PaymentMethodCreatedWebhookEventType>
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

    public PaymentMethodCreatedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentMethodCreatedWebhookEvent(
        PaymentMethodCreatedWebhookEvent paymentMethodCreatedWebhookEvent
    )
        : base(paymentMethodCreatedWebhookEvent) { }
#pragma warning restore CS8618

    public PaymentMethodCreatedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentMethodCreatedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PaymentMethodCreatedWebhookEventFromRaw.FromRawUnchecked"/>
    public static PaymentMethodCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PaymentMethodCreatedWebhookEventFromRaw : IFromRawJson<PaymentMethodCreatedWebhookEvent>
{
    /// <inheritdoc/>
    public PaymentMethodCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PaymentMethodCreatedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(PaymentMethodCreatedWebhookEventPayloadStyleConverter))]
public enum PaymentMethodCreatedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class PaymentMethodCreatedWebhookEventPayloadStyleConverter
    : JsonConverter<PaymentMethodCreatedWebhookEventPayloadStyle>
{
    public override PaymentMethodCreatedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => PaymentMethodCreatedWebhookEventPayloadStyle.Expanded,
            "standard" => PaymentMethodCreatedWebhookEventPayloadStyle.Standard,
            _ => (PaymentMethodCreatedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PaymentMethodCreatedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PaymentMethodCreatedWebhookEventPayloadStyle.Expanded => "expanded",
                PaymentMethodCreatedWebhookEventPayloadStyle.Standard => "standard",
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
[JsonConverter(typeof(JsonModelConverter<PaymentMethod, PaymentMethodFromRaw>))]
public sealed record class PaymentMethod : JsonModel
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
    public required ApiEnum<string, PaymentMethodType> PaymentMethodType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, PaymentMethodType>>(
                "payment_method_type"
            );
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

    public PaymentMethod() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentMethod(PaymentMethod paymentMethod)
        : base(paymentMethod) { }
#pragma warning restore CS8618

    public PaymentMethod(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentMethod(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PaymentMethodFromRaw.FromRawUnchecked"/>
    public static PaymentMethod FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PaymentMethodFromRaw : IFromRawJson<PaymentMethod>
{
    /// <inheritdoc/>
    public PaymentMethod FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PaymentMethod.FromRawUnchecked(rawData);
}

/// <summary>
/// The type of the underlying payment instrument, e.g. `card` or `us_bank_account`.
/// </summary>
[JsonConverter(typeof(PaymentMethodTypeConverter))]
public enum PaymentMethodType
{
    Card,
    UsBankAccount,
    Link,
    AmazonPay,
    Crypto,
}

sealed class PaymentMethodTypeConverter : JsonConverter<PaymentMethodType>
{
    public override PaymentMethodType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "card" => PaymentMethodType.Card,
            "us_bank_account" => PaymentMethodType.UsBankAccount,
            "link" => PaymentMethodType.Link,
            "amazon_pay" => PaymentMethodType.AmazonPay,
            "crypto" => PaymentMethodType.Crypto,
            _ => (PaymentMethodType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PaymentMethodType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PaymentMethodType.Card => "card",
                PaymentMethodType.UsBankAccount => "us_bank_account",
                PaymentMethodType.Link => "link",
                PaymentMethodType.AmazonPay => "amazon_pay",
                PaymentMethodType.Crypto => "crypto",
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
[JsonConverter(typeof(PaymentMethodCreatedWebhookEventTypeConverter))]
public enum PaymentMethodCreatedWebhookEventType
{
    PaymentMethodCreated,
}

sealed class PaymentMethodCreatedWebhookEventTypeConverter
    : JsonConverter<PaymentMethodCreatedWebhookEventType>
{
    public override PaymentMethodCreatedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "payment_method.created" => PaymentMethodCreatedWebhookEventType.PaymentMethodCreated,
            _ => (PaymentMethodCreatedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PaymentMethodCreatedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PaymentMethodCreatedWebhookEventType.PaymentMethodCreated =>
                    "payment_method.created",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
