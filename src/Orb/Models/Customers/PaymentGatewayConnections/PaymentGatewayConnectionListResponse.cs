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
        PaymentGatewayConnectionListResponse,
        PaymentGatewayConnectionListResponseFromRaw
    >)
)]
public sealed record class PaymentGatewayConnectionListResponse : JsonModel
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

    public PaymentGatewayConnectionListResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentGatewayConnectionListResponse(
        PaymentGatewayConnectionListResponse paymentGatewayConnectionListResponse
    )
        : base(paymentGatewayConnectionListResponse) { }
#pragma warning restore CS8618

    public PaymentGatewayConnectionListResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentGatewayConnectionListResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PaymentGatewayConnectionListResponseFromRaw.FromRawUnchecked"/>
    public static PaymentGatewayConnectionListResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PaymentGatewayConnectionListResponseFromRaw
    : IFromRawJson<PaymentGatewayConnectionListResponse>
{
    /// <inheritdoc/>
    public PaymentGatewayConnectionListResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PaymentGatewayConnectionListResponse.FromRawUnchecked(rawData);
}
