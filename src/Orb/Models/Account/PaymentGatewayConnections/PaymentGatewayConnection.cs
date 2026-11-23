using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Account.PaymentGatewayConnections;

/// <summary>
/// A payment gateway connection is one Stripe account or one Adyen merchant account
/// that a billing entity collects payments through.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<PaymentGatewayConnection, PaymentGatewayConnectionFromRaw>)
)]
public sealed record class PaymentGatewayConnection : JsonModel
{
    /// <summary>
    /// The Orb-assigned unique identifier for the payment gateway connection.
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
    /// The ID of the billing entity that collects payments through this connection.
    /// </summary>
    public required string BillingEntityID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("billing_entity_id");
        }
        init { this._rawData.Set("billing_entity_id", value); }
    }

    /// <summary>
    /// The time the connection was created.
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
    /// The ID of the account in the external payment provider.
    /// </summary>
    public required string? ExternalAccountID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("external_account_id");
        }
        init { this._rawData.Set("external_account_id", value); }
    }

    /// <summary>
    /// Whether this is the billing entity's default payment gateway connection.
    /// </summary>
    public required bool IsDefault
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_default");
        }
        init { this._rawData.Set("is_default", value); }
    }

    /// <summary>
    /// The external payment provider of this connection.
    /// </summary>
    public required ApiEnum<string, PaymentGatewayConnectionProviderType> ProviderType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PaymentGatewayConnectionProviderType>
            >("provider_type");
        }
        init { this._rawData.Set("provider_type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.BillingEntityID;
        _ = this.CreatedAt;
        _ = this.ExternalAccountID;
        _ = this.IsDefault;
        this.ProviderType.Validate();
    }

    public PaymentGatewayConnection() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentGatewayConnection(PaymentGatewayConnection paymentGatewayConnection)
        : base(paymentGatewayConnection) { }
#pragma warning restore CS8618

    public PaymentGatewayConnection(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentGatewayConnection(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PaymentGatewayConnectionFromRaw.FromRawUnchecked"/>
    public static PaymentGatewayConnection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PaymentGatewayConnectionFromRaw : IFromRawJson<PaymentGatewayConnection>
{
    /// <inheritdoc/>
    public PaymentGatewayConnection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PaymentGatewayConnection.FromRawUnchecked(rawData);
}

/// <summary>
/// The external payment provider of this connection.
/// </summary>
[JsonConverter(typeof(PaymentGatewayConnectionProviderTypeConverter))]
public enum PaymentGatewayConnectionProviderType
{
    Stripe,
    Adyen,
}

sealed class PaymentGatewayConnectionProviderTypeConverter
    : JsonConverter<PaymentGatewayConnectionProviderType>
{
    public override PaymentGatewayConnectionProviderType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "stripe" => PaymentGatewayConnectionProviderType.Stripe,
            "adyen" => PaymentGatewayConnectionProviderType.Adyen,
            _ => (PaymentGatewayConnectionProviderType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PaymentGatewayConnectionProviderType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PaymentGatewayConnectionProviderType.Stripe => "stripe",
                PaymentGatewayConnectionProviderType.Adyen => "adyen",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
