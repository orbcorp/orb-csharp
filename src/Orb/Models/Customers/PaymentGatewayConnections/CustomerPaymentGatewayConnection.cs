using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Customers.PaymentGatewayConnections;

/// <summary>
/// A customer's mapping to one payment gateway connection.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerPaymentGatewayConnection,
        CustomerPaymentGatewayConnectionFromRaw
    >)
)]
public sealed record class CustomerPaymentGatewayConnection : JsonModel
{
    /// <summary>
    /// The ID of the billing entity that collects payments through the connection.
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
    /// The time the mapping was created.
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
    /// Whether Orb charges the customer for that billing entity's invoices through
    /// this mapping. On the default billing entity, it is the mapping the customer's
    /// `payment_provider_id` reflects.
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
    /// The ID of the payment gateway connection the customer is mapped to.
    /// </summary>
    public required string PaymentGatewayConnectionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("payment_gateway_connection_id");
        }
        init { this._rawData.Set("payment_gateway_connection_id", value); }
    }

    /// <summary>
    /// The ID of the customer in the external payment provider, or null if none
    /// is set.
    /// </summary>
    public required string? ProviderCustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("provider_customer_id");
        }
        init { this._rawData.Set("provider_customer_id", value); }
    }

    /// <summary>
    /// The external payment provider of the connection.
    /// </summary>
    public required ApiEnum<string, ProviderType> ProviderType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ProviderType>>("provider_type");
        }
        init { this._rawData.Set("provider_type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BillingEntityID;
        _ = this.CreatedAt;
        _ = this.ExternalAccountID;
        _ = this.IsDefault;
        _ = this.PaymentGatewayConnectionID;
        _ = this.ProviderCustomerID;
        this.ProviderType.Validate();
    }

    public CustomerPaymentGatewayConnection() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerPaymentGatewayConnection(
        CustomerPaymentGatewayConnection customerPaymentGatewayConnection
    )
        : base(customerPaymentGatewayConnection) { }
#pragma warning restore CS8618

    public CustomerPaymentGatewayConnection(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerPaymentGatewayConnection(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerPaymentGatewayConnectionFromRaw.FromRawUnchecked"/>
    public static CustomerPaymentGatewayConnection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerPaymentGatewayConnectionFromRaw : IFromRawJson<CustomerPaymentGatewayConnection>
{
    /// <inheritdoc/>
    public CustomerPaymentGatewayConnection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerPaymentGatewayConnection.FromRawUnchecked(rawData);
}

/// <summary>
/// The external payment provider of the connection.
/// </summary>
[JsonConverter(typeof(ProviderTypeConverter))]
public enum ProviderType
{
    Stripe,
    Adyen,
}

sealed class ProviderTypeConverter : JsonConverter<ProviderType>
{
    public override ProviderType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "stripe" => ProviderType.Stripe,
            "adyen" => ProviderType.Adyen,
            _ => (ProviderType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ProviderType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ProviderType.Stripe => "stripe",
                ProviderType.Adyen => "adyen",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
