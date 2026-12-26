using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Orb.Core;

namespace Orb.Models.Customers.PaymentGatewayConnections;

/// <summary>
/// This endpoint removes the customer's mapping to a payment gateway connection and
/// returns it. Active subscriptions and unpaid invoices do not block it. If the mapping
/// was the customer's default for the billing entity, the customer's oldest remaining
/// mapping on that entity becomes the default. With no mapping left, the next charge
/// goes through the billing entity's default connection.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class PaymentGatewayConnectionDeleteParams : ParamsBase
{
    public required string CustomerID { get; init; }

    public string? PaymentGatewayConnectionID { get; init; }

    public PaymentGatewayConnectionDeleteParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentGatewayConnectionDeleteParams(
        PaymentGatewayConnectionDeleteParams paymentGatewayConnectionDeleteParams
    )
        : base(paymentGatewayConnectionDeleteParams)
    {
        this.CustomerID = paymentGatewayConnectionDeleteParams.CustomerID;
        this.PaymentGatewayConnectionID =
            paymentGatewayConnectionDeleteParams.PaymentGatewayConnectionID;
    }
#pragma warning restore CS8618

    public PaymentGatewayConnectionDeleteParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentGatewayConnectionDeleteParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string customerID,
        string paymentGatewayConnectionID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.CustomerID = customerID;
        this.PaymentGatewayConnectionID = paymentGatewayConnectionID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static PaymentGatewayConnectionDeleteParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string customerID,
        string paymentGatewayConnectionID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            customerID,
            paymentGatewayConnectionID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["CustomerID"] = JsonSerializer.SerializeToElement(this.CustomerID),
                    ["PaymentGatewayConnectionID"] = JsonSerializer.SerializeToElement(
                        this.PaymentGatewayConnectionID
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

    public virtual bool Equals(PaymentGatewayConnectionDeleteParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this.CustomerID.Equals(other.CustomerID)
            && (
                this.PaymentGatewayConnectionID?.Equals(other.PaymentGatewayConnectionID)
                ?? other.PaymentGatewayConnectionID == null
            )
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/customers/{0}/payment_gateway_connections/{1}",
                    ParamsBase.EscapePathParam(this.CustomerID),
                    ParamsBase.EscapePathParam(this.PaymentGatewayConnectionID)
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
