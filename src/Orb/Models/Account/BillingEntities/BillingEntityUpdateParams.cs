using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Customers;
using System = System;

namespace Orb.Models.Account.BillingEntities;

/// <summary>
/// This endpoint updates a billing entity, including the default one. Omitted fields
/// keep their value. A change to the name, legal name, address, or tax registrations
/// writes a new version of the billing entity; invoices already issued keep the version
/// they were issued with. In `invoice_settings`, null clears a field so it inherits
/// the account's setting; the default billing entity accepts only `memo` and `net_terms`.
/// An archived billing entity cannot be updated until it is unarchived. This endpoint
/// requires an admin API key.
///
/// <para>`payment_gateway_connections` is the full set of connections the billing
/// entity collects payments through; a connection left out is disconnected from
/// the billing entity. If a payment through a connection left out is still in progress,
/// the whole update is rejected and can be retried once the payment finishes.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class BillingEntityUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? BillingEntityID { get; init; }

    /// <summary>
    /// Replaces the whole address. Omit it to keep the current one.
    /// </summary>
    public AddressInput? Address
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<AddressInput>("address");
        }
        init { this._rawBodyData.Set("address", value); }
    }

    /// <summary>
    /// The ID of the connection Orb charges when the customer is not mapped to any
    /// of the billing entity's connections. Required when `payment_gateway_connections`
    /// has more than one entry.
    /// </summary>
    public string? DefaultPaymentGatewayConnectionID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "default_payment_gateway_connection_id"
            );
        }
        init { this._rawBodyData.Set("default_payment_gateway_connection_id", value); }
    }

    /// <summary>
    /// The invoice settings to change. Omitted fields keep their value; null clears
    /// a field so it inherits the account's setting.
    /// </summary>
    public BillingEntityUpdateParamsInvoiceSettings? InvoiceSettings
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BillingEntityUpdateParamsInvoiceSettings>(
                "invoice_settings"
            );
        }
        init { this._rawBodyData.Set("invoice_settings", value); }
    }

    /// <summary>
    /// The legal name printed on invoices.
    /// </summary>
    public string? LegalName
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("legal_name");
        }
        init { this._rawBodyData.Set("legal_name", value); }
    }

    /// <summary>
    /// An internal name for the billing entity.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("name");
        }
        init { this._rawBodyData.Set("name", value); }
    }

    /// <summary>
    /// The full set of payment gateway connections the billing entity collects payments
    /// through. Omit it to keep the current ones. Naming another billing entity's
    /// connection gives this billing entity a connection of its own through the
    /// same Stripe account or Adyen merchant account.
    /// </summary>
    public IReadOnlyList<PaymentGatewayConnection>? PaymentGatewayConnections
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<PaymentGatewayConnection>>(
                "payment_gateway_connections"
            );
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<PaymentGatewayConnection>?>(
                "payment_gateway_connections",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The full list of registrations. Omit it to keep the current ones.
    /// </summary>
    public IReadOnlyList<BillingEntityUpdateParamsTaxRegistration>? TaxRegistrations
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<
                ImmutableArray<BillingEntityUpdateParamsTaxRegistration>
            >("tax_registrations");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<BillingEntityUpdateParamsTaxRegistration>?>(
                "tax_registrations",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public BillingEntityUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingEntityUpdateParams(BillingEntityUpdateParams billingEntityUpdateParams)
        : base(billingEntityUpdateParams)
    {
        this.BillingEntityID = billingEntityUpdateParams.BillingEntityID;

        this._rawBodyData = new(billingEntityUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public BillingEntityUpdateParams(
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
    BillingEntityUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string billingEntityID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.BillingEntityID = billingEntityID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static BillingEntityUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string billingEntityID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            billingEntityID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["BillingEntityID"] = JsonSerializer.SerializeToElement(this.BillingEntityID),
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

    public virtual bool Equals(BillingEntityUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (
                this.BillingEntityID?.Equals(other.BillingEntityID) ?? other.BillingEntityID == null
            )
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/account/billing_entities/{0}", this.BillingEntityID)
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
/// The invoice settings to change. Omitted fields keep their value; null clears
/// a field so it inherits the account's setting.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BillingEntityUpdateParamsInvoiceSettings,
        BillingEntityUpdateParamsInvoiceSettingsFromRaw
    >)
)]
public sealed record class BillingEntityUpdateParamsInvoiceSettings : JsonModel
{
    /// <summary>
    /// Whether Orb charges the customer's payment method automatically.
    /// </summary>
    public bool? AutoCollection
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("auto_collection");
        }
        init { this._rawData.Set("auto_collection", value); }
    }

    /// <summary>
    /// Whether Orb calculates tax through the tax provider.
    /// </summary>
    public bool? AutomaticTaxEnabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("automatic_tax_enabled");
        }
        init { this._rawData.Set("automatic_tax_enabled", value); }
    }

    /// <summary>
    /// Whether Orb emails invoices to customers.
    /// </summary>
    public bool? EmailDelivery
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("email_delivery");
        }
        init { this._rawData.Set("email_delivery", value); }
    }

    /// <summary>
    /// Whether invoices stay in draft until issued by hand.
    /// </summary>
    public bool? ManualIssuance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("manual_issuance");
        }
        init { this._rawData.Set("manual_issuance", value); }
    }

    /// <summary>
    /// The memo printed on the entity's invoices.
    /// </summary>
    public string? Memo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("memo");
        }
        init { this._rawData.Set("memo", value); }
    }

    /// <summary>
    /// The number of days until payment is due, counting the start date as day 1,
    /// so net 30 from October 1 is due October 30. The account's [due date calculation
    /// method](/invoicing/payments#configuring-net-terms-and-collection-behavior)
    /// sets whether the start date is the invoice date or the issuance date.
    /// </summary>
    public long? NetTerms
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("net_terms");
        }
        init { this._rawData.Set("net_terms", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AutoCollection;
        _ = this.AutomaticTaxEnabled;
        _ = this.EmailDelivery;
        _ = this.ManualIssuance;
        _ = this.Memo;
        _ = this.NetTerms;
    }

    public BillingEntityUpdateParamsInvoiceSettings() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingEntityUpdateParamsInvoiceSettings(
        BillingEntityUpdateParamsInvoiceSettings billingEntityUpdateParamsInvoiceSettings
    )
        : base(billingEntityUpdateParamsInvoiceSettings) { }
#pragma warning restore CS8618

    public BillingEntityUpdateParamsInvoiceSettings(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillingEntityUpdateParamsInvoiceSettings(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillingEntityUpdateParamsInvoiceSettingsFromRaw.FromRawUnchecked"/>
    public static BillingEntityUpdateParamsInvoiceSettings FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillingEntityUpdateParamsInvoiceSettingsFromRaw
    : IFromRawJson<BillingEntityUpdateParamsInvoiceSettings>
{
    /// <inheritdoc/>
    public BillingEntityUpdateParamsInvoiceSettings FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BillingEntityUpdateParamsInvoiceSettings.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<PaymentGatewayConnection, PaymentGatewayConnectionFromRaw>)
)]
public sealed record class PaymentGatewayConnection : JsonModel
{
    /// <summary>
    /// The ID of a payment gateway connection of the account.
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
    /// The connection's payment provider.
    /// </summary>
    public required ApiEnum<string, PaymentProviderType> PaymentProviderType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, PaymentProviderType>>(
                "payment_provider_type"
            );
        }
        init { this._rawData.Set("payment_provider_type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.PaymentGatewayConnectionID;
        this.PaymentProviderType.Validate();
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
/// The connection's payment provider.
/// </summary>
[JsonConverter(typeof(PaymentProviderTypeConverter))]
public enum PaymentProviderType
{
    Stripe,
    Adyen,
}

sealed class PaymentProviderTypeConverter : JsonConverter<PaymentProviderType>
{
    public override PaymentProviderType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "stripe" => PaymentProviderType.Stripe,
            "adyen" => PaymentProviderType.Adyen,
            _ => (PaymentProviderType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PaymentProviderType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PaymentProviderType.Stripe => "stripe",
                PaymentProviderType.Adyen => "adyen",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        BillingEntityUpdateParamsTaxRegistration,
        BillingEntityUpdateParamsTaxRegistrationFromRaw
    >)
)]
public sealed record class BillingEntityUpdateParamsTaxRegistration : JsonModel
{
    /// <summary>
    /// The tax registration type, for example `DE VAT`.
    /// </summary>
    public required string Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("code");
        }
        init { this._rawData.Set("code", value); }
    }

    /// <summary>
    /// The registration number.
    /// </summary>
    public required string Value
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("value");
        }
        init { this._rawData.Set("value", value); }
    }

    /// <summary>
    /// The jurisdiction the registration applies to. If null, it applies to every customer.
    /// </summary>
    public string? AppliesTo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("applies_to");
        }
        init { this._rawData.Set("applies_to", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Code;
        _ = this.Value;
        _ = this.AppliesTo;
    }

    public BillingEntityUpdateParamsTaxRegistration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingEntityUpdateParamsTaxRegistration(
        BillingEntityUpdateParamsTaxRegistration billingEntityUpdateParamsTaxRegistration
    )
        : base(billingEntityUpdateParamsTaxRegistration) { }
#pragma warning restore CS8618

    public BillingEntityUpdateParamsTaxRegistration(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillingEntityUpdateParamsTaxRegistration(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillingEntityUpdateParamsTaxRegistrationFromRaw.FromRawUnchecked"/>
    public static BillingEntityUpdateParamsTaxRegistration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillingEntityUpdateParamsTaxRegistrationFromRaw
    : IFromRawJson<BillingEntityUpdateParamsTaxRegistration>
{
    /// <inheritdoc/>
    public BillingEntityUpdateParamsTaxRegistration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BillingEntityUpdateParamsTaxRegistration.FromRawUnchecked(rawData);
}
