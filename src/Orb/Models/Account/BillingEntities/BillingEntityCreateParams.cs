using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Models.Customers;

namespace Orb.Models.Account.BillingEntities;

/// <summary>
/// This endpoint creates a billing entity: a legal entity the account invoices from,
/// with its own legal name, address, tax registrations, and invoice settings. `external_billing_entity_id`
/// cannot be changed after creation. This endpoint requires an admin API key.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class BillingEntityCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// The address printed on invoices.
    /// </summary>
    public required AddressInput Address
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<AddressInput>("address");
        }
        init { this._rawBodyData.Set("address", value); }
    }

    /// <summary>
    /// The legal name printed on invoices.
    /// </summary>
    public required string LegalName
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("legal_name");
        }
        init { this._rawBodyData.Set("legal_name", value); }
    }

    /// <summary>
    /// An internal name for the billing entity.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("name");
        }
        init { this._rawBodyData.Set("name", value); }
    }

    /// <summary>
    /// An optional user-defined ID for this billing entity, unique within the account.
    /// This cannot be changed after creation.
    /// </summary>
    public string? ExternalBillingEntityID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("external_billing_entity_id");
        }
        init { this._rawBodyData.Set("external_billing_entity_id", value); }
    }

    /// <summary>
    /// Settings that override the account's for this billing entity.
    /// </summary>
    public InvoiceSettings? InvoiceSettings
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<InvoiceSettings>("invoice_settings");
        }
        init { this._rawBodyData.Set("invoice_settings", value); }
    }

    public IReadOnlyList<TaxRegistration>? TaxRegistrations
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<TaxRegistration>>(
                "tax_registrations"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set<ImmutableArray<TaxRegistration>?>(
                "tax_registrations",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public BillingEntityCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingEntityCreateParams(BillingEntityCreateParams billingEntityCreateParams)
        : base(billingEntityCreateParams)
    {
        this._rawBodyData = new(billingEntityCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public BillingEntityCreateParams(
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
    BillingEntityCreateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static BillingEntityCreateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData)
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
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

    public virtual bool Equals(BillingEntityCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/account/billing_entities")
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
/// Settings that override the account's for this billing entity.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<InvoiceSettings, InvoiceSettingsFromRaw>))]
public sealed record class InvoiceSettings : JsonModel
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

    public InvoiceSettings() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceSettings(InvoiceSettings invoiceSettings)
        : base(invoiceSettings) { }
#pragma warning restore CS8618

    public InvoiceSettings(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceSettings(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceSettingsFromRaw.FromRawUnchecked"/>
    public static InvoiceSettings FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceSettingsFromRaw : IFromRawJson<InvoiceSettings>
{
    /// <inheritdoc/>
    public InvoiceSettings FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        InvoiceSettings.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<TaxRegistration, TaxRegistrationFromRaw>))]
public sealed record class TaxRegistration : JsonModel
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

    public TaxRegistration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TaxRegistration(TaxRegistration taxRegistration)
        : base(taxRegistration) { }
#pragma warning restore CS8618

    public TaxRegistration(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TaxRegistration(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TaxRegistrationFromRaw.FromRawUnchecked"/>
    public static TaxRegistration FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TaxRegistrationFromRaw : IFromRawJson<TaxRegistration>
{
    /// <inheritdoc/>
    public TaxRegistration FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TaxRegistration.FromRawUnchecked(rawData);
}
