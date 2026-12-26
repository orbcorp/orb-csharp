using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Customers.PaymentGatewayConnections;

/// <summary>
/// This endpoint updates the customer's mapping to a payment gateway connection:
/// the customer's ID in that account, and whether Orb charges the customer for the
/// billing entity's invoices through it. Omitted fields keep their value.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class PaymentGatewayConnectionUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public required string CustomerID { get; init; }

    public string? PaymentGatewayConnectionID { get; init; }

    /// <summary>
    /// Only `true` is accepted: it makes this the customer's default mapping for
    /// the connection's billing entity. Omit it to keep the current default. To
    /// move the default, set it on another mapping.
    /// </summary>
    public ApiEnum<bool, IsDefault>? IsDefault
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ApiEnum<bool, IsDefault>>("is_default");
        }
        init { this._rawBodyData.Set("is_default", value); }
    }

    /// <summary>
    /// The ID of the customer in the external payment provider. Omit it to keep
    /// the current one; `null` clears it, and Orb creates a Stripe customer at the
    /// next payment through this connection.
    /// </summary>
    public string? ProviderCustomerID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("provider_customer_id");
        }
        init { this._rawBodyData.Set("provider_customer_id", value); }
    }

    public PaymentGatewayConnectionUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentGatewayConnectionUpdateParams(
        PaymentGatewayConnectionUpdateParams paymentGatewayConnectionUpdateParams
    )
        : base(paymentGatewayConnectionUpdateParams)
    {
        this.CustomerID = paymentGatewayConnectionUpdateParams.CustomerID;
        this.PaymentGatewayConnectionID =
            paymentGatewayConnectionUpdateParams.PaymentGatewayConnectionID;

        this._rawBodyData = new(paymentGatewayConnectionUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public PaymentGatewayConnectionUpdateParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentGatewayConnectionUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string customerID,
        string paymentGatewayConnectionID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.CustomerID = customerID;
        this.PaymentGatewayConnectionID = paymentGatewayConnectionID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static PaymentGatewayConnectionUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string customerID,
        string paymentGatewayConnectionID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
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
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(PaymentGatewayConnectionUpdateParams? other)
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
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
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

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        );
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

/// <summary>
/// Only `true` is accepted: it makes this the customer's default mapping for the
/// connection's billing entity. Omit it to keep the current default. To move the
/// default, set it on another mapping.
/// </summary>
[JsonConverter(typeof(IsDefaultConverter))]
public enum IsDefault
{
    True,
}

sealed class IsDefaultConverter : JsonConverter<IsDefault>
{
    public override IsDefault Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<bool>(ref reader, options) switch
        {
            true => IsDefault.True,
            _ => (IsDefault)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        IsDefault value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                IsDefault.True => true,
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
