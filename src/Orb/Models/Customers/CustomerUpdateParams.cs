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
using System = System;

namespace Orb.Models.Customers;

/// <summary>
/// This endpoint can be used to update the `payment_provider`, `payment_provider_id`,
/// `name`, `email`, `email_delivery`, `tax_id`, `auto_collection`, `metadata`, `shipping_address`,
/// `billing_address`, `additional_emails`, and `currency` of an existing customer.
/// `currency` can only be set if it has not already been set on the customer. Other
/// fields on a customer are currently immutable.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class CustomerUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? CustomerID { get; init; }

    public NewAccountingSyncConfiguration? AccountingSyncConfiguration
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<NewAccountingSyncConfiguration>(
                "accounting_sync_configuration"
            );
        }
        init { this._rawBodyData.Set("accounting_sync_configuration", value); }
    }

    /// <summary>
    /// Additional email addresses for this customer. If populated, these email addresses
    /// will be CC'd for customer communications. The total number of email addresses
    /// (including the primary email) cannot exceed 50.
    /// </summary>
    public IReadOnlyList<string>? AdditionalEmails
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<string>>("additional_emails");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<string>?>(
                "additional_emails",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Used to determine if invoices for this customer will automatically attempt
    /// to charge a saved payment method, if available. This parameter defaults to
    /// `True` when a payment provider is provided on customer creation.
    /// </summary>
    public bool? AutoCollection
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("auto_collection");
        }
        init { this._rawBodyData.Set("auto_collection", value); }
    }

    /// <summary>
    /// Used to determine if invoices for this customer will be automatically issued.
    /// If true, invoices will be automatically issued. If false, invoices will require
    /// manual approval.If `null` is specified, the customer's auto issuance setting
    /// will be inherited from the account-level setting.
    /// </summary>
    public bool? AutoIssuance
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("auto_issuance");
        }
        init { this._rawBodyData.Set("auto_issuance", value); }
    }

    public AddressInput? BillingAddress
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<AddressInput>("billing_address");
        }
        init { this._rawBodyData.Set("billing_address", value); }
    }

    /// <summary>
    /// The Orb ID of the active billing entity to set as this customer's default
    /// entity. Pass `null` to clear it.
    /// </summary>
    public string? BillingEntityID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("billing_entity_id");
        }
        init { this._rawBodyData.Set("billing_entity_id", value); }
    }

    /// <summary>
    /// An ISO 4217 currency string used for the customer's invoices and balance.
    /// This can only be set if the customer does not already have a currency configured.
    /// If not set at creation or update time, it will be set at subscription creation time.
    /// </summary>
    public string? Currency
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("currency");
        }
        init { this._rawBodyData.Set("currency", value); }
    }

    /// <summary>
    /// The Orb ID of the payment method to set as this customer's default. Pass
    /// `null` to clear the customer's default payment method.
    /// </summary>
    public string? DefaultPaymentMethodID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("default_payment_method_id");
        }
        init { this._rawBodyData.Set("default_payment_method_id", value); }
    }

    /// <summary>
    /// A valid customer email, to be used for invoicing and notifications.
    /// </summary>
    public string? Email
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("email");
        }
        init { this._rawBodyData.Set("email", value); }
    }

    public bool? EmailDelivery
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("email_delivery");
        }
        init { this._rawBodyData.Set("email_delivery", value); }
    }

    /// <summary>
    /// The external customer ID. This can only be set if the customer has no existing
    /// external customer ID. Since this action may change usage quantities for all
    /// existing subscriptions, it is disallowed if the customer has issued invoices
    /// with usage line items and subject to the same restrictions as backdated subscription creation.
    /// </summary>
    public string? ExternalCustomerID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("external_customer_id");
        }
        init { this._rawBodyData.Set("external_customer_id", value); }
    }

    /// <summary>
    /// The hierarchical relationships for this customer.
    /// </summary>
    public CustomerHierarchyConfig? Hierarchy
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<CustomerHierarchyConfig>("hierarchy");
        }
        init { this._rawBodyData.Set("hierarchy", value); }
    }

    /// <summary>
    /// Settings Orb passes to a third-party invoicing provider (currently Stripe
    /// Invoicing) when it creates this customer's invoices there. Only used when
    /// the customer's `payment_provider` is `stripe_invoice`; it has no effect on
    /// invoices issued through Orb Invoicing. Applies to invoices synced after it's
    /// set. To limit the payment methods Orb uses when it collects payment itself,
    /// use `payment_configuration`. Replaces the customer's current invoicing provider
    /// configuration; pass `null` to clear it.
    /// </summary>
    public CustomerUpdateParamsInvoicingProviderConfiguration? InvoicingProviderConfiguration
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<CustomerUpdateParamsInvoicingProviderConfiguration>(
                "invoicing_provider_configuration"
            );
        }
        init { this._rawBodyData.Set("invoicing_provider_configuration", value); }
    }

    /// <summary>
    /// User-specified key/value pairs for the resource. Individual keys can be removed
    /// by setting the value to `null`, and the entire metadata mapping can be cleared
    /// by setting `metadata` to `null`.
    /// </summary>
    public IReadOnlyDictionary<string, string?>? Metadata
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<FrozenDictionary<string, string?>>(
                "metadata"
            );
        }
        init
        {
            this._rawBodyData.Set<FrozenDictionary<string, string?>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// The full name of the customer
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
    /// Payment configuration for the customer, applicable when using Orb Invoicing
    /// with a supported payment provider such as Stripe.
    /// </summary>
    public CustomerUpdateParamsPaymentConfiguration? PaymentConfiguration
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<CustomerUpdateParamsPaymentConfiguration>(
                "payment_configuration"
            );
        }
        init { this._rawBodyData.Set("payment_configuration", value); }
    }

    /// <summary>
    /// This is used for creating charges or invoices in an external system via Orb.
    /// When not in test mode: - the connection must first be configured in the Orb
    /// webapp.  - if the provider is an invoicing provider (`stripe_invoice`, `quickbooks`,
    /// `bill.com`, `netsuite`), any product mappings must first be configured with
    /// the Orb team.
    /// </summary>
    public ApiEnum<string, CustomerUpdateParamsPaymentProvider>? PaymentProvider
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<
                ApiEnum<string, CustomerUpdateParamsPaymentProvider>
            >("payment_provider");
        }
        init { this._rawBodyData.Set("payment_provider", value); }
    }

    /// <summary>
    /// The ID of this customer in an external payments solution, such as Stripe.
    /// This is used for creating charges or invoices in the external system via Orb.
    /// </summary>
    public string? PaymentProviderID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("payment_provider_id");
        }
        init { this._rawBodyData.Set("payment_provider_id", value); }
    }

    public NewReportingConfiguration? ReportingConfiguration
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<NewReportingConfiguration>(
                "reporting_configuration"
            );
        }
        init { this._rawBodyData.Set("reporting_configuration", value); }
    }

    public AddressInput? ShippingAddress
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<AddressInput>("shipping_address");
        }
        init { this._rawBodyData.Set("shipping_address", value); }
    }

    public CustomerUpdateParamsTaxConfiguration? TaxConfiguration
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<CustomerUpdateParamsTaxConfiguration>(
                "tax_configuration"
            );
        }
        init { this._rawBodyData.Set("tax_configuration", value); }
    }

    /// <summary>
    /// Tax IDs are commonly required to be displayed on customer invoices, which
    /// are added to the headers of invoices.
    ///
    /// <para>### Supported Tax ID Countries and Types</para>
    ///
    /// <para>| Country | Type | Description | |---------|------|-------------| |
    /// Albania | `al_tin` | Albania Tax Identification Number | | Andorra | `ad_nrt`
    /// | Andorran NRT Number | | Angola | `ao_tin` | Angola Tax Identification Number
    /// | | Argentina | `ar_cuit` | Argentinian Tax ID Number | | Armenia | `am_tin`
    /// | Armenia Tax Identification Number | | Aruba | `aw_tin` | Aruba Tax Identification
    /// Number | | Australia | `au_abn` | Australian Business Number (AU ABN) | |
    /// Australia | `au_arn` | Australian Taxation Office Reference Number | | Austria
    /// | `eu_vat` | European VAT Number | | Azerbaijan | `az_tin` | Azerbaijan Tax
    /// Identification Number | | Bahamas | `bs_tin` | Bahamas Tax Identification
    /// Number | | Bahrain | `bh_vat` | Bahraini VAT Number | | Bangladesh | `bd_bin`
    /// | Bangladesh Business Identification Number | | Barbados | `bb_tin` | Barbados
    /// Tax Identification Number | | Belarus | `by_tin` | Belarus TIN Number | |
    /// Belgium | `eu_vat` | European VAT Number | | Benin | `bj_ifu` | Benin Tax
    /// Identification Number (Identifiant Fiscal Unique) | | Bolivia | `bo_tin`
    /// | Bolivian Tax ID | | Bosnia and Herzegovina | `ba_tin` | Bosnia and Herzegovina
    /// Tax Identification Number | | Brazil | `br_cnpj` | Brazilian CNPJ Number |
    /// | Brazil | `br_cpf` | Brazilian CPF Number | | Bulgaria | `bg_uic` | Bulgaria
    /// Unified Identification Code | | Bulgaria | `eu_vat` | European VAT Number
    /// | | Burkina Faso | `bf_ifu` | Burkina Faso Tax Identification Number (Numéro
    /// d'Identifiant Fiscal Unique) | | Cambodia | `kh_tin` | Cambodia Tax Identification
    /// Number | | Cameroon | `cm_niu` | Cameroon Tax Identification Number (Numéro
    /// d'Identifiant fiscal Unique) | | Canada | `ca_bn` | Canadian BN | | Canada
    /// | `ca_gst_hst` | Canadian GST/HST Number | | Canada | `ca_pst_bc` | Canadian
    /// PST Number (British Columbia) | | Canada | `ca_pst_mb` | Canadian PST Number
    /// (Manitoba) | | Canada | `ca_pst_sk` | Canadian PST Number (Saskatchewan) |
    /// | Canada | `ca_qst` | Canadian QST Number (Québec) | | Cape Verde | `cv_nif`
    /// | Cape Verde Tax Identification Number (Número de Identificação Fiscal) |
    /// | Chile | `cl_tin` | Chilean TIN | | China | `cn_tin` | Chinese Tax ID | |
    /// Colombia | `co_nit` | Colombian NIT Number | | Congo-Kinshasa | `cd_nif`
    /// | Congo (DR) Tax Identification Number (Número de Identificação Fiscal) |
    /// | Costa Rica | `cr_tin` | Costa Rican Tax ID | | Croatia | `eu_vat` | European
    /// VAT Number | | Croatia | `hr_oib` | Croatian Personal Identification Number
    /// (OIB) | | Cyprus | `eu_vat` | European VAT Number | | Czech Republic | `eu_vat`
    /// | European VAT Number | | Denmark | `eu_vat` | European VAT Number | | Dominican
    /// Republic | `do_rcn` | Dominican RCN Number | | Ecuador | `ec_ruc` | Ecuadorian
    /// RUC Number | | Egypt | `eg_tin` | Egyptian Tax Identification Number | |
    /// El Salvador | `sv_nit` | El Salvadorian NIT Number | | Estonia | `eu_vat`
    /// | European VAT Number | | Ethiopia | `et_tin` | Ethiopia Tax Identification
    /// Number | | European Union | `eu_oss_vat` | European One Stop Shop VAT Number
    /// for non-Union scheme | | Faroe Islands | `fo_vat` | Faroe Islands VAT Number
    /// | | Finland | `eu_vat` | European VAT Number | | France | `eu_vat` | European
    /// VAT Number | | Georgia | `ge_vat` | Georgian VAT | | Germany | `de_stn` |
    /// German Tax Number (Steuernummer) | | Germany | `eu_vat` | European VAT Number
    /// | | Gibraltar | `gi_tin` | Gibraltar Tax Identification Number | | Greece
    /// | `eu_vat` | European VAT Number | | Guinea | `gn_nif` | Guinea Tax Identification
    /// Number (Número de Identificação Fiscal) | | Hong Kong | `hk_br` | Hong Kong
    /// BR Number | | Hungary | `eu_vat` | European VAT Number | | Hungary | `hu_tin`
    /// | Hungary Tax Number (adószám) | | Iceland | `is_vat` | Icelandic VAT | |
    /// India | `in_gst` | Indian GST Number | | Indonesia | `id_npwp` | Indonesian
    /// NPWP Number | | Ireland | `eu_vat` | European VAT Number | | Israel | `il_vat`
    /// | Israel VAT | | Italy | `eu_vat` | European VAT Number | | Italy | `it_cf`
    /// | Italian Codice Fiscale Number | | Japan | `jp_cn` | Japanese Corporate Number
    /// (*Hōjin Bangō*) | | Japan | `jp_rn` | Japanese Registered Foreign Businesses'
    /// Registration Number (*Tōroku Kokugai Jigyōsha no Tōroku Bangō*) | | Japan
    /// | `jp_trn` | Japanese Tax Registration Number (*Tōroku Bangō*) | | Kazakhstan
    /// | `kz_bin` | Kazakhstani Business Identification Number | | Kenya | `ke_pin`
    /// | Kenya Revenue Authority Personal Identification Number | | Kyrgyzstan |
    /// `kg_tin` | Kyrgyzstan Tax Identification Number | | Laos | `la_tin` | Laos
    /// Tax Identification Number | | Latvia | `eu_vat` | European VAT Number | |
    /// Liechtenstein | `li_uid` | Liechtensteinian UID Number | | Liechtenstein |
    /// `li_vat` | Liechtenstein VAT Number | | Lithuania | `eu_vat` | European VAT
    /// Number | | Luxembourg | `eu_vat` | European VAT Number | | Malaysia | `my_frp`
    /// | Malaysian FRP Number | | Malaysia | `my_itn` | Malaysian ITN | | Malaysia
    /// | `my_sst` | Malaysian SST Number | | Malta | `eu_vat` | European VAT Number
    /// | | Mauritania | `mr_nif` | Mauritania Tax Identification Number (Número de
    /// Identificação Fiscal) | | Mexico | `mx_rfc` | Mexican RFC Number | | Moldova
    /// | `md_vat` | Moldova VAT Number | | Montenegro | `me_pib` | Montenegro PIB
    /// Number | | Morocco | `ma_vat` | Morocco VAT Number | | Nepal | `np_pan` |
    /// Nepal PAN Number | | Netherlands | `eu_vat` | European VAT Number | | New
    /// Zealand | `nz_gst` | New Zealand GST Number | | Nigeria | `ng_tin` | Nigerian
    /// Tax Identification Number | | North Macedonia | `mk_vat` | North Macedonia
    /// VAT Number | | Northern Ireland | `eu_vat` | Northern Ireland VAT Number |
    /// | Norway | `no_vat` | Norwegian VAT Number | | Norway | `no_voec` | Norwegian
    /// VAT on e-commerce Number | | Oman | `om_vat` | Omani VAT Number | | Paraguay
    /// | `py_ruc` | Paraguayan RUC Number | | Peru | `pe_ruc` | Peruvian RUC Number
    /// | | Philippines | `ph_tin` | Philippines Tax Identification Number | | Poland
    /// | `eu_vat` | European VAT Number | | Poland | `pl_nip` | Polish Tax ID Number
    /// | | Portugal | `eu_vat` | European VAT Number | | Romania | `eu_vat` | European
    /// VAT Number | | Romania | `ro_tin` | Romanian Tax ID Number | | Russia | `ru_inn`
    /// | Russian INN | | Russia | `ru_kpp` | Russian KPP | | Saudi Arabia | `sa_vat`
    /// | Saudi Arabia VAT | | Senegal | `sn_ninea` | Senegal NINEA Number | | Serbia
    /// | `rs_pib` | Serbian PIB Number | | Singapore | `sg_gst` | Singaporean GST
    /// | | Singapore | `sg_uen` | Singaporean UEN | | Slovakia | `eu_vat` | European
    /// VAT Number | | Slovenia | `eu_vat` | European VAT Number | | Slovenia | `si_tin`
    /// | Slovenia Tax Number (davčna številka) | | South Africa | `za_vat` | South
    /// African VAT Number | | South Korea | `kr_brn` | Korean BRN | | Spain | `es_cif`
    /// | Spanish NIF Number (previously Spanish CIF Number) | | Spain | `eu_vat`
    /// | European VAT Number | | Sri Lanka | `lk_vat` | Sri Lanka VAT Number | |
    /// Suriname | `sr_fin` | Suriname FIN Number | | Sweden | `eu_vat` | European
    /// VAT Number | | Switzerland | `ch_uid` | Switzerland UID Number | | Switzerland
    /// | `ch_vat` | Switzerland VAT Number | | Taiwan | `tw_vat` | Taiwanese VAT
    /// | | Tajikistan | `tj_tin` | Tajikistan Tax Identification Number | | Tanzania
    /// | `tz_vat` | Tanzania VAT Number | | Thailand | `th_vat` | Thai VAT | | Turkey
    /// | `tr_tin` | Turkish Tax Identification Number | | Uganda | `ug_tin` | Uganda
    /// Tax Identification Number | | Ukraine | `ua_vat` | Ukrainian VAT | | United
    /// Arab Emirates | `ae_trn` | United Arab Emirates TRN | | United Kingdom | `gb_vat`
    /// | United Kingdom VAT Number | | United States | `us_ein` | United States
    /// EIN | | Uruguay | `uy_ruc` | Uruguayan RUC Number | | Uzbekistan | `uz_tin`
    /// | Uzbekistan TIN Number | | Uzbekistan | `uz_vat` | Uzbekistan VAT Number
    /// | | Venezuela | `ve_rif` | Venezuelan RIF Number | | Vietnam | `vn_tin` |
    /// Vietnamese Tax ID Number | | Zambia | `zm_tin` | Zambia Tax Identification
    /// Number | | Zimbabwe | `zw_tin` | Zimbabwe Tax Identification Number |</para>
    /// </summary>
    public CustomerTaxID? TaxID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<CustomerTaxID>("tax_id");
        }
        init { this._rawBodyData.Set("tax_id", value); }
    }

    /// <summary>
    /// Every tax ID for a customer that holds more than one, for example a federal
    /// and a provincial registration. Replaces all of the customer's tax IDs when
    /// sent; can't be sent with `tax_id`.
    /// </summary>
    public IReadOnlyList<CustomerTaxID>? TaxIds
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<CustomerTaxID>>("tax_ids");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<CustomerTaxID>?>(
                "tax_ids",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public CustomerUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerUpdateParams(CustomerUpdateParams customerUpdateParams)
        : base(customerUpdateParams)
    {
        this.CustomerID = customerUpdateParams.CustomerID;

        this._rawBodyData = new(customerUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public CustomerUpdateParams(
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
    CustomerUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string customerID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.CustomerID = customerID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static CustomerUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string customerID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            customerID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["CustomerID"] = JsonSerializer.SerializeToElement(this.CustomerID),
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

    public virtual bool Equals(CustomerUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.CustomerID?.Equals(other.CustomerID) ?? other.CustomerID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/customers/{0}", ParamsBase.EscapePathParam(this.CustomerID))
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
/// Settings Orb passes to a third-party invoicing provider (currently Stripe Invoicing)
/// when it creates this customer's invoices there. Only used when the customer's
/// `payment_provider` is `stripe_invoice`; it has no effect on invoices issued through
/// Orb Invoicing. Applies to invoices synced after it's set. To limit the payment
/// methods Orb uses when it collects payment itself, use `payment_configuration`.
/// Replaces the customer's current invoicing provider configuration; pass `null`
/// to clear it.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerUpdateParamsInvoicingProviderConfiguration,
        CustomerUpdateParamsInvoicingProviderConfigurationFromRaw
    >)
)]
public sealed record class CustomerUpdateParamsInvoicingProviderConfiguration : JsonModel
{
    /// <summary>
    /// Settings for each third-party invoicing provider. Each provider can appear
    /// at most once.
    /// </summary>
    public IReadOnlyList<CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider>? InvoicingProviders
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider>
            >("invoicing_providers");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider>?>(
                "invoicing_providers",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.InvoicingProviders ?? [])
        {
            item.Validate();
        }
    }

    public CustomerUpdateParamsInvoicingProviderConfiguration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerUpdateParamsInvoicingProviderConfiguration(
        CustomerUpdateParamsInvoicingProviderConfiguration customerUpdateParamsInvoicingProviderConfiguration
    )
        : base(customerUpdateParamsInvoicingProviderConfiguration) { }
#pragma warning restore CS8618

    public CustomerUpdateParamsInvoicingProviderConfiguration(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerUpdateParamsInvoicingProviderConfiguration(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerUpdateParamsInvoicingProviderConfigurationFromRaw.FromRawUnchecked"/>
    public static CustomerUpdateParamsInvoicingProviderConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerUpdateParamsInvoicingProviderConfigurationFromRaw
    : IFromRawJson<CustomerUpdateParamsInvoicingProviderConfiguration>
{
    /// <inheritdoc/>
    public CustomerUpdateParamsInvoicingProviderConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerUpdateParamsInvoicingProviderConfiguration.FromRawUnchecked(rawData);
}

/// <summary>
/// Settings for one third-party invoicing provider. A setting left null isn't sent,
/// so the provider's own default applies.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider,
        CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderFromRaw
    >)
)]
public sealed record class CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider
    : JsonModel
{
    /// <summary>
    /// The third-party invoicing provider these settings are for. `stripe` is Stripe Invoicing.
    /// </summary>
    public required ApiEnum<
        string,
        CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderProviderType
    > ProviderType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderProviderType
                >
            >("provider_type");
        }
        init { this._rawData.Set("provider_type", value); }
    }

    /// <summary>
    /// Up to 4 name-value pairs shown on the Stripe invoice. When unset, Stripe adds
    /// the Stripe customer's default custom fields; an empty list sends none.
    /// </summary>
    public IReadOnlyList<CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField>? CustomFields
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField>
            >("custom_fields");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField>?>(
                "custom_fields",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Footer text shown on the Stripe invoice.
    /// </summary>
    public string? Footer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("footer");
        }
        init { this._rawData.Set("footer", value); }
    }

    /// <summary>
    /// Stripe payment method types offered on the invoice, sent as `payment_settings.payment_method_types`.
    /// Not sent when Stripe charges the invoice automatically.
    /// </summary>
    public IReadOnlyList<string>? PaymentMethodTypes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("payment_method_types");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "payment_method_types",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// ID of the Stripe invoice rendering template to use, sent as `rendering.template`.
    /// </summary>
    public string? RenderingTemplate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("rendering_template");
        }
        init { this._rawData.Set("rendering_template", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.ProviderType.Validate();
        foreach (var item in this.CustomFields ?? [])
        {
            item.Validate();
        }
        _ = this.Footer;
        _ = this.PaymentMethodTypes;
        _ = this.RenderingTemplate;
    }

    public CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider(
        CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider customerUpdateParamsInvoicingProviderConfigurationInvoicingProvider
    )
        : base(customerUpdateParamsInvoicingProviderConfigurationInvoicingProvider) { }
#pragma warning restore CS8618

    public CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderFromRaw.FromRawUnchecked"/>
    public static CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider(
        ApiEnum<
            string,
            CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderProviderType
        > providerType
    )
        : this()
    {
        this.ProviderType = providerType;
    }
}

class CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderFromRaw
    : IFromRawJson<CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider>
{
    /// <inheritdoc/>
    public CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProvider.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The third-party invoicing provider these settings are for. `stripe` is Stripe Invoicing.
/// </summary>
[JsonConverter(
    typeof(CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderProviderTypeConverter)
)]
public enum CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderProviderType
{
    Stripe,
}

sealed class CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderProviderTypeConverter
    : JsonConverter<CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderProviderType>
{
    public override CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderProviderType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "stripe" =>
                CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
            _ => (CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderProviderType)(
                -1
            ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderProviderType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe =>
                    "stripe",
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
        CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField,
        CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomFieldFromRaw
    >)
)]
public sealed record class CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField
    : JsonModel
{
    /// <summary>
    /// The custom field's label, up to 40 characters.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The custom field's value, up to 140 characters.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Name;
        _ = this.Value;
    }

    public CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField(
        CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField customerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField
    )
        : base(customerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField) { }
#pragma warning restore CS8618

    public CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomFieldFromRaw.FromRawUnchecked"/>
    public static CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomFieldFromRaw
    : IFromRawJson<CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField>
{
    /// <inheritdoc/>
    public CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderCustomField.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Payment configuration for the customer, applicable when using Orb Invoicing with
/// a supported payment provider such as Stripe.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerUpdateParamsPaymentConfiguration,
        CustomerUpdateParamsPaymentConfigurationFromRaw
    >)
)]
public sealed record class CustomerUpdateParamsPaymentConfiguration : JsonModel
{
    /// <summary>
    /// Provider-specific payment configuration.
    /// </summary>
    public IReadOnlyList<CustomerUpdateParamsPaymentConfigurationPaymentProvider>? PaymentProviders
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CustomerUpdateParamsPaymentConfigurationPaymentProvider>
            >("payment_providers");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<CustomerUpdateParamsPaymentConfigurationPaymentProvider>?>(
                "payment_providers",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.PaymentProviders ?? [])
        {
            item.Validate();
        }
    }

    public CustomerUpdateParamsPaymentConfiguration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerUpdateParamsPaymentConfiguration(
        CustomerUpdateParamsPaymentConfiguration customerUpdateParamsPaymentConfiguration
    )
        : base(customerUpdateParamsPaymentConfiguration) { }
#pragma warning restore CS8618

    public CustomerUpdateParamsPaymentConfiguration(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerUpdateParamsPaymentConfiguration(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerUpdateParamsPaymentConfigurationFromRaw.FromRawUnchecked"/>
    public static CustomerUpdateParamsPaymentConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerUpdateParamsPaymentConfigurationFromRaw
    : IFromRawJson<CustomerUpdateParamsPaymentConfiguration>
{
    /// <inheritdoc/>
    public CustomerUpdateParamsPaymentConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerUpdateParamsPaymentConfiguration.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CustomerUpdateParamsPaymentConfigurationPaymentProvider,
        CustomerUpdateParamsPaymentConfigurationPaymentProviderFromRaw
    >)
)]
public sealed record class CustomerUpdateParamsPaymentConfigurationPaymentProvider : JsonModel
{
    /// <summary>
    /// The payment provider to configure.
    /// </summary>
    public required ApiEnum<
        string,
        CustomerUpdateParamsPaymentConfigurationPaymentProviderProviderType
    > ProviderType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerUpdateParamsPaymentConfigurationPaymentProviderProviderType>
            >("provider_type");
        }
        init { this._rawData.Set("provider_type", value); }
    }

    /// <summary>
    /// The ID of a shared payment token granted by an agent to use as the default
    /// payment instrument for this customer. When set, auto-collection will use
    /// this token instead of the customer's default payment method.
    /// </summary>
    public string? DefaultSharedPaymentToken
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("default_shared_payment_token");
        }
        init { this._rawData.Set("default_shared_payment_token", value); }
    }

    /// <summary>
    /// List of Stripe payment method types to exclude for this customer. Excluded
    /// payment methods will not be available for the customer to select during payment,
    /// and will not be used for auto-collection. If a customer's default payment
    /// method becomes excluded, Orb will attempt to use the next available compatible
    /// payment method for auto-collection.
    /// </summary>
    public IReadOnlyList<string>? ExcludedPaymentMethodTypes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>(
                "excluded_payment_method_types"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<string>?>(
                "excluded_payment_method_types",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.ProviderType.Validate();
        _ = this.DefaultSharedPaymentToken;
        _ = this.ExcludedPaymentMethodTypes;
    }

    public CustomerUpdateParamsPaymentConfigurationPaymentProvider() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerUpdateParamsPaymentConfigurationPaymentProvider(
        CustomerUpdateParamsPaymentConfigurationPaymentProvider customerUpdateParamsPaymentConfigurationPaymentProvider
    )
        : base(customerUpdateParamsPaymentConfigurationPaymentProvider) { }
#pragma warning restore CS8618

    public CustomerUpdateParamsPaymentConfigurationPaymentProvider(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerUpdateParamsPaymentConfigurationPaymentProvider(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerUpdateParamsPaymentConfigurationPaymentProviderFromRaw.FromRawUnchecked"/>
    public static CustomerUpdateParamsPaymentConfigurationPaymentProvider FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerUpdateParamsPaymentConfigurationPaymentProvider(
        ApiEnum<
            string,
            CustomerUpdateParamsPaymentConfigurationPaymentProviderProviderType
        > providerType
    )
        : this()
    {
        this.ProviderType = providerType;
    }
}

class CustomerUpdateParamsPaymentConfigurationPaymentProviderFromRaw
    : IFromRawJson<CustomerUpdateParamsPaymentConfigurationPaymentProvider>
{
    /// <inheritdoc/>
    public CustomerUpdateParamsPaymentConfigurationPaymentProvider FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerUpdateParamsPaymentConfigurationPaymentProvider.FromRawUnchecked(rawData);
}

/// <summary>
/// The payment provider to configure.
/// </summary>
[JsonConverter(
    typeof(CustomerUpdateParamsPaymentConfigurationPaymentProviderProviderTypeConverter)
)]
public enum CustomerUpdateParamsPaymentConfigurationPaymentProviderProviderType
{
    Stripe,
}

sealed class CustomerUpdateParamsPaymentConfigurationPaymentProviderProviderTypeConverter
    : JsonConverter<CustomerUpdateParamsPaymentConfigurationPaymentProviderProviderType>
{
    public override CustomerUpdateParamsPaymentConfigurationPaymentProviderProviderType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "stripe" => CustomerUpdateParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            _ => (CustomerUpdateParamsPaymentConfigurationPaymentProviderProviderType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerUpdateParamsPaymentConfigurationPaymentProviderProviderType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerUpdateParamsPaymentConfigurationPaymentProviderProviderType.Stripe =>
                    "stripe",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// This is used for creating charges or invoices in an external system via Orb.
/// When not in test mode: - the connection must first be configured in the Orb webapp.
///  - if the provider is an invoicing provider (`stripe_invoice`, `quickbooks`,
/// `bill.com`, `netsuite`), any product mappings must first be configured with the
/// Orb team.
/// </summary>
[JsonConverter(typeof(CustomerUpdateParamsPaymentProviderConverter))]
public enum CustomerUpdateParamsPaymentProvider
{
    Quickbooks,
    BillCom,
    StripeCharge,
    StripeInvoice,
    Netsuite,
    Adyen,
}

sealed class CustomerUpdateParamsPaymentProviderConverter
    : JsonConverter<CustomerUpdateParamsPaymentProvider>
{
    public override CustomerUpdateParamsPaymentProvider Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "quickbooks" => CustomerUpdateParamsPaymentProvider.Quickbooks,
            "bill.com" => CustomerUpdateParamsPaymentProvider.BillCom,
            "stripe_charge" => CustomerUpdateParamsPaymentProvider.StripeCharge,
            "stripe_invoice" => CustomerUpdateParamsPaymentProvider.StripeInvoice,
            "netsuite" => CustomerUpdateParamsPaymentProvider.Netsuite,
            "adyen" => CustomerUpdateParamsPaymentProvider.Adyen,
            _ => (CustomerUpdateParamsPaymentProvider)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerUpdateParamsPaymentProvider value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerUpdateParamsPaymentProvider.Quickbooks => "quickbooks",
                CustomerUpdateParamsPaymentProvider.BillCom => "bill.com",
                CustomerUpdateParamsPaymentProvider.StripeCharge => "stripe_charge",
                CustomerUpdateParamsPaymentProvider.StripeInvoice => "stripe_invoice",
                CustomerUpdateParamsPaymentProvider.Netsuite => "netsuite",
                CustomerUpdateParamsPaymentProvider.Adyen => "adyen",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(CustomerUpdateParamsTaxConfigurationConverter))]
public record class CustomerUpdateParamsTaxConfiguration : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public bool TaxExempt
    {
        get
        {
            return Match(
                newAvalara: (x) => x.TaxExempt,
                newTaxJar: (x) => x.TaxExempt,
                newSphere: (x) => x.TaxExempt,
                numeral: (x) => x.TaxExempt,
                anrok: (x) => x.TaxExempt,
                stripe: (x) => x.TaxExempt,
                taxwire: (x) => x.TaxExempt
            );
        }
    }

    public bool? AutomaticTaxEnabled
    {
        get
        {
            return Match<bool?>(
                newAvalara: (x) => x.AutomaticTaxEnabled,
                newTaxJar: (x) => x.AutomaticTaxEnabled,
                newSphere: (x) => x.AutomaticTaxEnabled,
                numeral: (x) => x.AutomaticTaxEnabled,
                anrok: (x) => x.AutomaticTaxEnabled,
                stripe: (x) => x.AutomaticTaxEnabled,
                taxwire: (x) => x.AutomaticTaxEnabled
            );
        }
    }

    public CustomerUpdateParamsTaxConfiguration(
        NewAvalaraTaxConfiguration value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public CustomerUpdateParamsTaxConfiguration(
        NewTaxJarConfiguration value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public CustomerUpdateParamsTaxConfiguration(
        NewSphereConfiguration value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public CustomerUpdateParamsTaxConfiguration(
        CustomerUpdateParamsTaxConfigurationNumeral value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public CustomerUpdateParamsTaxConfiguration(
        CustomerUpdateParamsTaxConfigurationAnrok value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public CustomerUpdateParamsTaxConfiguration(
        CustomerUpdateParamsTaxConfigurationStripe value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public CustomerUpdateParamsTaxConfiguration(
        CustomerUpdateParamsTaxConfigurationTaxwire value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public CustomerUpdateParamsTaxConfiguration(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="NewAvalaraTaxConfiguration"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickNewAvalara(out var value)) {
    ///     // `value` is of type `NewAvalaraTaxConfiguration`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickNewAvalara([NotNullWhen(true)] out NewAvalaraTaxConfiguration? value)
    {
        value = this.Value as NewAvalaraTaxConfiguration;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="NewTaxJarConfiguration"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickNewTaxJar(out var value)) {
    ///     // `value` is of type `NewTaxJarConfiguration`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickNewTaxJar([NotNullWhen(true)] out NewTaxJarConfiguration? value)
    {
        value = this.Value as NewTaxJarConfiguration;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="NewSphereConfiguration"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickNewSphere(out var value)) {
    ///     // `value` is of type `NewSphereConfiguration`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickNewSphere([NotNullWhen(true)] out NewSphereConfiguration? value)
    {
        value = this.Value as NewSphereConfiguration;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerUpdateParamsTaxConfigurationNumeral"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickNumeral(out var value)) {
    ///     // `value` is of type `CustomerUpdateParamsTaxConfigurationNumeral`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickNumeral(
        [NotNullWhen(true)] out CustomerUpdateParamsTaxConfigurationNumeral? value
    )
    {
        value = this.Value as CustomerUpdateParamsTaxConfigurationNumeral;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerUpdateParamsTaxConfigurationAnrok"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAnrok(out var value)) {
    ///     // `value` is of type `CustomerUpdateParamsTaxConfigurationAnrok`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAnrok(
        [NotNullWhen(true)] out CustomerUpdateParamsTaxConfigurationAnrok? value
    )
    {
        value = this.Value as CustomerUpdateParamsTaxConfigurationAnrok;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerUpdateParamsTaxConfigurationStripe"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStripe(out var value)) {
    ///     // `value` is of type `CustomerUpdateParamsTaxConfigurationStripe`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStripe(
        [NotNullWhen(true)] out CustomerUpdateParamsTaxConfigurationStripe? value
    )
    {
        value = this.Value as CustomerUpdateParamsTaxConfigurationStripe;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerUpdateParamsTaxConfigurationTaxwire"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTaxwire(out var value)) {
    ///     // `value` is of type `CustomerUpdateParamsTaxConfigurationTaxwire`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTaxwire(
        [NotNullWhen(true)] out CustomerUpdateParamsTaxConfigurationTaxwire? value
    )
    {
        value = this.Value as CustomerUpdateParamsTaxConfigurationTaxwire;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (NewAvalaraTaxConfiguration value) =&gt; {...},
    ///     (NewTaxJarConfiguration value) =&gt; {...},
    ///     (NewSphereConfiguration value) =&gt; {...},
    ///     (CustomerUpdateParamsTaxConfigurationNumeral value) =&gt; {...},
    ///     (CustomerUpdateParamsTaxConfigurationAnrok value) =&gt; {...},
    ///     (CustomerUpdateParamsTaxConfigurationStripe value) =&gt; {...},
    ///     (CustomerUpdateParamsTaxConfigurationTaxwire value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<NewAvalaraTaxConfiguration> newAvalara,
        System::Action<NewTaxJarConfiguration> newTaxJar,
        System::Action<NewSphereConfiguration> newSphere,
        System::Action<CustomerUpdateParamsTaxConfigurationNumeral> numeral,
        System::Action<CustomerUpdateParamsTaxConfigurationAnrok> anrok,
        System::Action<CustomerUpdateParamsTaxConfigurationStripe> stripe,
        System::Action<CustomerUpdateParamsTaxConfigurationTaxwire> taxwire
    )
    {
        switch (this.Value)
        {
            case NewAvalaraTaxConfiguration value:
                newAvalara(value);
                break;
            case NewTaxJarConfiguration value:
                newTaxJar(value);
                break;
            case NewSphereConfiguration value:
                newSphere(value);
                break;
            case CustomerUpdateParamsTaxConfigurationNumeral value:
                numeral(value);
                break;
            case CustomerUpdateParamsTaxConfigurationAnrok value:
                anrok(value);
                break;
            case CustomerUpdateParamsTaxConfigurationStripe value:
                stripe(value);
                break;
            case CustomerUpdateParamsTaxConfigurationTaxwire value:
                taxwire(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of CustomerUpdateParamsTaxConfiguration"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (NewAvalaraTaxConfiguration value) =&gt; {...},
    ///     (NewTaxJarConfiguration value) =&gt; {...},
    ///     (NewSphereConfiguration value) =&gt; {...},
    ///     (CustomerUpdateParamsTaxConfigurationNumeral value) =&gt; {...},
    ///     (CustomerUpdateParamsTaxConfigurationAnrok value) =&gt; {...},
    ///     (CustomerUpdateParamsTaxConfigurationStripe value) =&gt; {...},
    ///     (CustomerUpdateParamsTaxConfigurationTaxwire value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<NewAvalaraTaxConfiguration, T> newAvalara,
        System::Func<NewTaxJarConfiguration, T> newTaxJar,
        System::Func<NewSphereConfiguration, T> newSphere,
        System::Func<CustomerUpdateParamsTaxConfigurationNumeral, T> numeral,
        System::Func<CustomerUpdateParamsTaxConfigurationAnrok, T> anrok,
        System::Func<CustomerUpdateParamsTaxConfigurationStripe, T> stripe,
        System::Func<CustomerUpdateParamsTaxConfigurationTaxwire, T> taxwire
    )
    {
        return this.Value switch
        {
            NewAvalaraTaxConfiguration value => newAvalara(value),
            NewTaxJarConfiguration value => newTaxJar(value),
            NewSphereConfiguration value => newSphere(value),
            CustomerUpdateParamsTaxConfigurationNumeral value => numeral(value),
            CustomerUpdateParamsTaxConfigurationAnrok value => anrok(value),
            CustomerUpdateParamsTaxConfigurationStripe value => stripe(value),
            CustomerUpdateParamsTaxConfigurationTaxwire value => taxwire(value),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of CustomerUpdateParamsTaxConfiguration"
            ),
        };
    }

    public static implicit operator CustomerUpdateParamsTaxConfiguration(
        NewAvalaraTaxConfiguration value
    ) => new(value);

    public static implicit operator CustomerUpdateParamsTaxConfiguration(
        NewTaxJarConfiguration value
    ) => new(value);

    public static implicit operator CustomerUpdateParamsTaxConfiguration(
        NewSphereConfiguration value
    ) => new(value);

    public static implicit operator CustomerUpdateParamsTaxConfiguration(
        CustomerUpdateParamsTaxConfigurationNumeral value
    ) => new(value);

    public static implicit operator CustomerUpdateParamsTaxConfiguration(
        CustomerUpdateParamsTaxConfigurationAnrok value
    ) => new(value);

    public static implicit operator CustomerUpdateParamsTaxConfiguration(
        CustomerUpdateParamsTaxConfigurationStripe value
    ) => new(value);

    public static implicit operator CustomerUpdateParamsTaxConfiguration(
        CustomerUpdateParamsTaxConfigurationTaxwire value
    ) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new OrbInvalidDataException(
                "Data did not match any variant of CustomerUpdateParamsTaxConfiguration"
            );
        }
        this.Switch(
            (newAvalara) => newAvalara.Validate(),
            (newTaxJar) => newTaxJar.Validate(),
            (newSphere) => newSphere.Validate(),
            (numeral) => numeral.Validate(),
            (anrok) => anrok.Validate(),
            (stripe) => stripe.Validate(),
            (taxwire) => taxwire.Validate()
        );
    }

    public virtual bool Equals(CustomerUpdateParamsTaxConfiguration? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            NewAvalaraTaxConfiguration _ => 0,
            NewTaxJarConfiguration _ => 1,
            NewSphereConfiguration _ => 2,
            CustomerUpdateParamsTaxConfigurationNumeral _ => 3,
            CustomerUpdateParamsTaxConfigurationAnrok _ => 4,
            CustomerUpdateParamsTaxConfigurationStripe _ => 5,
            CustomerUpdateParamsTaxConfigurationTaxwire _ => 6,
            _ => -1,
        };
    }
}

sealed class CustomerUpdateParamsTaxConfigurationConverter
    : JsonConverter<CustomerUpdateParamsTaxConfiguration?>
{
    public override CustomerUpdateParamsTaxConfiguration? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? taxProvider;
        try
        {
            taxProvider = element.GetProperty("tax_provider").GetString();
        }
        catch
        {
            taxProvider = null;
        }

        switch (taxProvider)
        {
            case "avalara":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<NewAvalaraTaxConfiguration>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "taxjar":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<NewTaxJarConfiguration>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "sphere":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<NewSphereConfiguration>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "numeral":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CustomerUpdateParamsTaxConfigurationNumeral>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "anrok":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CustomerUpdateParamsTaxConfigurationAnrok>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "stripe":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CustomerUpdateParamsTaxConfigurationStripe>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "taxwire":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CustomerUpdateParamsTaxConfigurationTaxwire>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new CustomerUpdateParamsTaxConfiguration(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerUpdateParamsTaxConfiguration? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        CustomerUpdateParamsTaxConfigurationNumeral,
        CustomerUpdateParamsTaxConfigurationNumeralFromRaw
    >)
)]
public sealed record class CustomerUpdateParamsTaxConfigurationNumeral : JsonModel
{
    public required bool TaxExempt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("tax_exempt");
        }
        init { this._rawData.Set("tax_exempt", value); }
    }

    public JsonElement TaxProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("tax_provider");
        }
        init { this._rawData.Set("tax_provider", value); }
    }

    /// <summary>
    /// Whether to automatically calculate tax for this customer. When null, inherits
    /// from account-level setting. When true or false, overrides the account setting.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.TaxExempt;
        if (!JsonElement.DeepEquals(this.TaxProvider, JsonSerializer.SerializeToElement("numeral")))
        {
            throw new OrbInvalidDataException("Invalid value given for constant");
        }
        _ = this.AutomaticTaxEnabled;
    }

    public CustomerUpdateParamsTaxConfigurationNumeral()
    {
        this.TaxProvider = JsonSerializer.SerializeToElement("numeral");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerUpdateParamsTaxConfigurationNumeral(
        CustomerUpdateParamsTaxConfigurationNumeral customerUpdateParamsTaxConfigurationNumeral
    )
        : base(customerUpdateParamsTaxConfigurationNumeral) { }
#pragma warning restore CS8618

    public CustomerUpdateParamsTaxConfigurationNumeral(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.TaxProvider = JsonSerializer.SerializeToElement("numeral");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerUpdateParamsTaxConfigurationNumeral(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerUpdateParamsTaxConfigurationNumeralFromRaw.FromRawUnchecked"/>
    public static CustomerUpdateParamsTaxConfigurationNumeral FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerUpdateParamsTaxConfigurationNumeral(bool taxExempt)
        : this()
    {
        this.TaxExempt = taxExempt;
    }
}

class CustomerUpdateParamsTaxConfigurationNumeralFromRaw
    : IFromRawJson<CustomerUpdateParamsTaxConfigurationNumeral>
{
    /// <inheritdoc/>
    public CustomerUpdateParamsTaxConfigurationNumeral FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerUpdateParamsTaxConfigurationNumeral.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CustomerUpdateParamsTaxConfigurationAnrok,
        CustomerUpdateParamsTaxConfigurationAnrokFromRaw
    >)
)]
public sealed record class CustomerUpdateParamsTaxConfigurationAnrok : JsonModel
{
    public required bool TaxExempt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("tax_exempt");
        }
        init { this._rawData.Set("tax_exempt", value); }
    }

    public JsonElement TaxProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("tax_provider");
        }
        init { this._rawData.Set("tax_provider", value); }
    }

    /// <summary>
    /// Whether to automatically calculate tax for this customer. When null, inherits
    /// from account-level setting. When true or false, overrides the account setting.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.TaxExempt;
        if (!JsonElement.DeepEquals(this.TaxProvider, JsonSerializer.SerializeToElement("anrok")))
        {
            throw new OrbInvalidDataException("Invalid value given for constant");
        }
        _ = this.AutomaticTaxEnabled;
    }

    public CustomerUpdateParamsTaxConfigurationAnrok()
    {
        this.TaxProvider = JsonSerializer.SerializeToElement("anrok");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerUpdateParamsTaxConfigurationAnrok(
        CustomerUpdateParamsTaxConfigurationAnrok customerUpdateParamsTaxConfigurationAnrok
    )
        : base(customerUpdateParamsTaxConfigurationAnrok) { }
#pragma warning restore CS8618

    public CustomerUpdateParamsTaxConfigurationAnrok(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.TaxProvider = JsonSerializer.SerializeToElement("anrok");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerUpdateParamsTaxConfigurationAnrok(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerUpdateParamsTaxConfigurationAnrokFromRaw.FromRawUnchecked"/>
    public static CustomerUpdateParamsTaxConfigurationAnrok FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerUpdateParamsTaxConfigurationAnrok(bool taxExempt)
        : this()
    {
        this.TaxExempt = taxExempt;
    }
}

class CustomerUpdateParamsTaxConfigurationAnrokFromRaw
    : IFromRawJson<CustomerUpdateParamsTaxConfigurationAnrok>
{
    /// <inheritdoc/>
    public CustomerUpdateParamsTaxConfigurationAnrok FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerUpdateParamsTaxConfigurationAnrok.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CustomerUpdateParamsTaxConfigurationStripe,
        CustomerUpdateParamsTaxConfigurationStripeFromRaw
    >)
)]
public sealed record class CustomerUpdateParamsTaxConfigurationStripe : JsonModel
{
    public required bool TaxExempt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("tax_exempt");
        }
        init { this._rawData.Set("tax_exempt", value); }
    }

    public JsonElement TaxProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("tax_provider");
        }
        init { this._rawData.Set("tax_provider", value); }
    }

    /// <summary>
    /// Whether to automatically calculate tax for this customer. When null, inherits
    /// from account-level setting. When true or false, overrides the account setting.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.TaxExempt;
        if (!JsonElement.DeepEquals(this.TaxProvider, JsonSerializer.SerializeToElement("stripe")))
        {
            throw new OrbInvalidDataException("Invalid value given for constant");
        }
        _ = this.AutomaticTaxEnabled;
    }

    public CustomerUpdateParamsTaxConfigurationStripe()
    {
        this.TaxProvider = JsonSerializer.SerializeToElement("stripe");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerUpdateParamsTaxConfigurationStripe(
        CustomerUpdateParamsTaxConfigurationStripe customerUpdateParamsTaxConfigurationStripe
    )
        : base(customerUpdateParamsTaxConfigurationStripe) { }
#pragma warning restore CS8618

    public CustomerUpdateParamsTaxConfigurationStripe(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.TaxProvider = JsonSerializer.SerializeToElement("stripe");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerUpdateParamsTaxConfigurationStripe(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerUpdateParamsTaxConfigurationStripeFromRaw.FromRawUnchecked"/>
    public static CustomerUpdateParamsTaxConfigurationStripe FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerUpdateParamsTaxConfigurationStripe(bool taxExempt)
        : this()
    {
        this.TaxExempt = taxExempt;
    }
}

class CustomerUpdateParamsTaxConfigurationStripeFromRaw
    : IFromRawJson<CustomerUpdateParamsTaxConfigurationStripe>
{
    /// <inheritdoc/>
    public CustomerUpdateParamsTaxConfigurationStripe FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerUpdateParamsTaxConfigurationStripe.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CustomerUpdateParamsTaxConfigurationTaxwire,
        CustomerUpdateParamsTaxConfigurationTaxwireFromRaw
    >)
)]
public sealed record class CustomerUpdateParamsTaxConfigurationTaxwire : JsonModel
{
    public required bool TaxExempt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("tax_exempt");
        }
        init { this._rawData.Set("tax_exempt", value); }
    }

    public JsonElement TaxProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("tax_provider");
        }
        init { this._rawData.Set("tax_provider", value); }
    }

    /// <summary>
    /// Whether to automatically calculate tax for this customer. When null, inherits
    /// from account-level setting. When true or false, overrides the account setting.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.TaxExempt;
        if (!JsonElement.DeepEquals(this.TaxProvider, JsonSerializer.SerializeToElement("taxwire")))
        {
            throw new OrbInvalidDataException("Invalid value given for constant");
        }
        _ = this.AutomaticTaxEnabled;
    }

    public CustomerUpdateParamsTaxConfigurationTaxwire()
    {
        this.TaxProvider = JsonSerializer.SerializeToElement("taxwire");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerUpdateParamsTaxConfigurationTaxwire(
        CustomerUpdateParamsTaxConfigurationTaxwire customerUpdateParamsTaxConfigurationTaxwire
    )
        : base(customerUpdateParamsTaxConfigurationTaxwire) { }
#pragma warning restore CS8618

    public CustomerUpdateParamsTaxConfigurationTaxwire(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.TaxProvider = JsonSerializer.SerializeToElement("taxwire");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerUpdateParamsTaxConfigurationTaxwire(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerUpdateParamsTaxConfigurationTaxwireFromRaw.FromRawUnchecked"/>
    public static CustomerUpdateParamsTaxConfigurationTaxwire FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerUpdateParamsTaxConfigurationTaxwire(bool taxExempt)
        : this()
    {
        this.TaxExempt = taxExempt;
    }
}

class CustomerUpdateParamsTaxConfigurationTaxwireFromRaw
    : IFromRawJson<CustomerUpdateParamsTaxConfigurationTaxwire>
{
    /// <inheritdoc/>
    public CustomerUpdateParamsTaxConfigurationTaxwire FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerUpdateParamsTaxConfigurationTaxwire.FromRawUnchecked(rawData);
}
