using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;

namespace Orb.Models.Customers.PaymentGatewayConnections;

[JsonConverter(
    typeof(JsonModelConverter<
        PaymentGatewayConnectionListByExternalIDResponse,
        PaymentGatewayConnectionListByExternalIDResponseFromRaw
    >)
)]
public sealed record class PaymentGatewayConnectionListByExternalIDResponse : JsonModel
{
    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    public required IReadOnlyList<CustomerPaymentGatewayConnection> PaymentGatewayConnections
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<CustomerPaymentGatewayConnection>>(
                "payment_gateway_connections"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<CustomerPaymentGatewayConnection>>(
                "payment_gateway_connections",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CustomerID;
        foreach (var item in this.PaymentGatewayConnections)
        {
            item.Validate();
        }
    }

    public PaymentGatewayConnectionListByExternalIDResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentGatewayConnectionListByExternalIDResponse(
        PaymentGatewayConnectionListByExternalIDResponse paymentGatewayConnectionListByExternalIDResponse
    )
        : base(paymentGatewayConnectionListByExternalIDResponse) { }
#pragma warning restore CS8618

    public PaymentGatewayConnectionListByExternalIDResponse(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentGatewayConnectionListByExternalIDResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PaymentGatewayConnectionListByExternalIDResponseFromRaw.FromRawUnchecked"/>
    public static PaymentGatewayConnectionListByExternalIDResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PaymentGatewayConnectionListByExternalIDResponseFromRaw
    : IFromRawJson<PaymentGatewayConnectionListByExternalIDResponse>
{
    /// <inheritdoc/>
    public PaymentGatewayConnectionListByExternalIDResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PaymentGatewayConnectionListByExternalIDResponse.FromRawUnchecked(rawData);
}
