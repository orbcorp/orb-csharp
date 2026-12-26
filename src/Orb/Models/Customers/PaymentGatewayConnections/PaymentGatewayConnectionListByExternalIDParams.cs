using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Orb.Core;

namespace Orb.Models.Customers.PaymentGatewayConnections;

/// <summary>
/// This endpoint returns the customer's mappings to payment gateway connections,
/// for example the customer's Stripe ID in each connected Stripe account. A customer
/// has at most one mapping per connection, so the list is not paginated.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class PaymentGatewayConnectionListByExternalIDParams : ParamsBase
{
    public string? ExternalCustomerID { get; init; }

    /// <summary>
    /// Only return mappings to this billing entity's connections.
    /// </summary>
    public string? BillingEntityID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("billing_entity_id");
        }
        init { this._rawQueryData.Set("billing_entity_id", value); }
    }

    /// <summary>
    /// Only return the mapping to this connection.
    /// </summary>
    public string? PaymentGatewayConnectionID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("payment_gateway_connection_id");
        }
        init { this._rawQueryData.Set("payment_gateway_connection_id", value); }
    }

    public PaymentGatewayConnectionListByExternalIDParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentGatewayConnectionListByExternalIDParams(
        PaymentGatewayConnectionListByExternalIDParams paymentGatewayConnectionListByExternalIDParams
    )
        : base(paymentGatewayConnectionListByExternalIDParams)
    {
        this.ExternalCustomerID = paymentGatewayConnectionListByExternalIDParams.ExternalCustomerID;
    }
#pragma warning restore CS8618

    public PaymentGatewayConnectionListByExternalIDParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentGatewayConnectionListByExternalIDParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string externalCustomerID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.ExternalCustomerID = externalCustomerID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static PaymentGatewayConnectionListByExternalIDParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string externalCustomerID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            externalCustomerID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["ExternalCustomerID"] = JsonSerializer.SerializeToElement(
                        this.ExternalCustomerID
                    ),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(PaymentGatewayConnectionListByExternalIDParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (
                this.ExternalCustomerID?.Equals(other.ExternalCustomerID)
                ?? other.ExternalCustomerID == null
            )
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/customers/external_customer_id/{0}/payment_gateway_connections",
                    ParamsBase.EscapePathParam(this.ExternalCustomerID)
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}
