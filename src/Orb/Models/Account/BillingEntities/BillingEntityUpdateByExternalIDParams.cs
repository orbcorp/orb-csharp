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
public record class BillingEntityUpdateByExternalIDParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? ExternalBillingEntityID { get; init; }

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
    public BillingEntityUpdateByExternalIDParamsInvoiceSettings? InvoiceSettings
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BillingEntityUpdateByExternalIDParamsInvoiceSettings>(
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
    public IReadOnlyList<BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection>? PaymentGatewayConnections
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<
                ImmutableArray<BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection>
            >("payment_gateway_connections");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection>?>(
                "payment_gateway_connections",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The full list of registrations. Omit it to keep the current ones.
    /// </summary>
    public IReadOnlyList<BillingEntityUpdateByExternalIDParamsTaxRegistration>? TaxRegistrations
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<
                ImmutableArray<BillingEntityUpdateByExternalIDParamsTaxRegistration>
            >("tax_registrations");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<BillingEntityUpdateByExternalIDParamsTaxRegistration>?>(
                "tax_registrations",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public BillingEntityUpdateByExternalIDParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingEntityUpdateByExternalIDParams(
        BillingEntityUpdateByExternalIDParams billingEntityUpdateByExternalIDParams
    )
        : base(billingEntityUpdateByExternalIDParams)
    {
        this.ExternalBillingEntityID =
            billingEntityUpdateByExternalIDParams.ExternalBillingEntityID;

        this._rawBodyData = new(billingEntityUpdateByExternalIDParams._rawBodyData);
    }
#pragma warning restore CS8618

    public BillingEntityUpdateByExternalIDParams(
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
    BillingEntityUpdateByExternalIDParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string externalBillingEntityID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.ExternalBillingEntityID = externalBillingEntityID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static BillingEntityUpdateByExternalIDParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string externalBillingEntityID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            externalBillingEntityID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["ExternalBillingEntityID"] = JsonSerializer.SerializeToElement(
                        this.ExternalBillingEntityID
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

    public virtual bool Equals(BillingEntityUpdateByExternalIDParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (
                this.ExternalBillingEntityID?.Equals(other.ExternalBillingEntityID)
                ?? other.ExternalBillingEntityID == null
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
                    "/account/billing_entities/external_billing_entity_id/{0}",
                    this.ExternalBillingEntityID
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
/// The invoice settings to change. Omitted fields keep their value; null clears
/// a field so it inherits the account's setting.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BillingEntityUpdateByExternalIDParamsInvoiceSettings,
        BillingEntityUpdateByExternalIDParamsInvoiceSettingsFromRaw
    >)
)]
public sealed record class BillingEntityUpdateByExternalIDParamsInvoiceSettings : JsonModel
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

    public BillingEntityUpdateByExternalIDParamsInvoiceSettings() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingEntityUpdateByExternalIDParamsInvoiceSettings(
        BillingEntityUpdateByExternalIDParamsInvoiceSettings billingEntityUpdateByExternalIDParamsInvoiceSettings
    )
        : base(billingEntityUpdateByExternalIDParamsInvoiceSettings) { }
#pragma warning restore CS8618

    public BillingEntityUpdateByExternalIDParamsInvoiceSettings(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillingEntityUpdateByExternalIDParamsInvoiceSettings(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillingEntityUpdateByExternalIDParamsInvoiceSettingsFromRaw.FromRawUnchecked"/>
    public static BillingEntityUpdateByExternalIDParamsInvoiceSettings FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillingEntityUpdateByExternalIDParamsInvoiceSettingsFromRaw
    : IFromRawJson<BillingEntityUpdateByExternalIDParamsInvoiceSettings>
{
    /// <inheritdoc/>
    public BillingEntityUpdateByExternalIDParamsInvoiceSettings FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BillingEntityUpdateByExternalIDParamsInvoiceSettings.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection,
        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionFromRaw
    >)
)]
public sealed record class BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection : JsonModel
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
    public required ApiEnum<
        string,
        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType
    > PaymentProviderType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType
                >
            >("payment_provider_type");
        }
        init { this._rawData.Set("payment_provider_type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.PaymentGatewayConnectionID;
        this.PaymentProviderType.Validate();
    }

    public BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection(
        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection billingEntityUpdateByExternalIDParamsPaymentGatewayConnection
    )
        : base(billingEntityUpdateByExternalIDParamsPaymentGatewayConnection) { }
#pragma warning restore CS8618

    public BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionFromRaw.FromRawUnchecked"/>
    public static BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionFromRaw
    : IFromRawJson<BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection>
{
    /// <inheritdoc/>
    public BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection.FromRawUnchecked(rawData);
}

/// <summary>
/// The connection's payment provider.
/// </summary>
[JsonConverter(
    typeof(BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderTypeConverter)
)]
public enum BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType
{
    Stripe,
    Adyen,
}

sealed class BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderTypeConverter
    : JsonConverter<BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType>
{
    public override BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "stripe" =>
                BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe,
            "adyen" =>
                BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Adyen,
            _ => (BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType)(
                -1
            ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe =>
                    "stripe",
                BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Adyen =>
                    "adyen",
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
        BillingEntityUpdateByExternalIDParamsTaxRegistration,
        BillingEntityUpdateByExternalIDParamsTaxRegistrationFromRaw
    >)
)]
public sealed record class BillingEntityUpdateByExternalIDParamsTaxRegistration : JsonModel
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

    public BillingEntityUpdateByExternalIDParamsTaxRegistration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingEntityUpdateByExternalIDParamsTaxRegistration(
        BillingEntityUpdateByExternalIDParamsTaxRegistration billingEntityUpdateByExternalIDParamsTaxRegistration
    )
        : base(billingEntityUpdateByExternalIDParamsTaxRegistration) { }
#pragma warning restore CS8618

    public BillingEntityUpdateByExternalIDParamsTaxRegistration(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillingEntityUpdateByExternalIDParamsTaxRegistration(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillingEntityUpdateByExternalIDParamsTaxRegistrationFromRaw.FromRawUnchecked"/>
    public static BillingEntityUpdateByExternalIDParamsTaxRegistration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillingEntityUpdateByExternalIDParamsTaxRegistrationFromRaw
    : IFromRawJson<BillingEntityUpdateByExternalIDParamsTaxRegistration>
{
    /// <inheritdoc/>
    public BillingEntityUpdateByExternalIDParamsTaxRegistration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BillingEntityUpdateByExternalIDParamsTaxRegistration.FromRawUnchecked(rawData);
}
