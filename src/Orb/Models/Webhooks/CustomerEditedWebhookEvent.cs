using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Customers;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a customer is updated.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<CustomerEditedWebhookEvent, CustomerEditedWebhookEventFromRaw>)
)]
public sealed record class CustomerEditedWebhookEvent : JsonModel
{
    /// <summary>
    /// The ID of this webhook event.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// The time at which this event was created, to the second.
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
    /// A customer is a buyer of your products, and the other party to the billing relationship.
    ///
    /// <para>In Orb, customers are assigned system generated identifiers automatically,
    /// but it's often desirable to have these match existing identifiers in your
    /// system. To avoid having to denormalize Orb ID information, you can pass in
    /// an `external_customer_id` with your own identifier. See [Customer ID Aliases](/events-and-metrics/customer-aliases)
    /// for further information about how these aliases work in Orb.</para>
    ///
    /// <para>In addition to having an identifier in your system, a customer may
    /// exist in a payment provider solution like Stripe. Use the `payment_provider_id`
    /// and the `payment_provider` enum field to express this mapping.</para>
    ///
    /// <para>A customer also has a timezone (from the standard [IANA timezone database](https://www.iana.org/time-zones)),
    /// which defaults to your account's timezone. See [Timezone localization](/essentials/timezones)
    /// for information on what this timezone parameter influences within Orb.</para>
    /// </summary>
    public required Customer Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Customer>("customer");
        }
        init { this._rawData.Set("customer", value); }
    }

    /// <summary>
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<string, CustomerEditedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerEditedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required CustomerEditedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerEditedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, CustomerEditedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, CustomerEditedWebhookEventType>>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.Customer.Validate();
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public CustomerEditedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerEditedWebhookEvent(CustomerEditedWebhookEvent customerEditedWebhookEvent)
        : base(customerEditedWebhookEvent) { }
#pragma warning restore CS8618

    public CustomerEditedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerEditedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerEditedWebhookEventFromRaw.FromRawUnchecked"/>
    public static CustomerEditedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerEditedWebhookEventFromRaw : IFromRawJson<CustomerEditedWebhookEvent>
{
    /// <inheritdoc/>
    public CustomerEditedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerEditedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(CustomerEditedWebhookEventPayloadStyleConverter))]
public enum CustomerEditedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class CustomerEditedWebhookEventPayloadStyleConverter
    : JsonConverter<CustomerEditedWebhookEventPayloadStyle>
{
    public override CustomerEditedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => CustomerEditedWebhookEventPayloadStyle.Expanded,
            "standard" => CustomerEditedWebhookEventPayloadStyle.Standard,
            _ => (CustomerEditedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerEditedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerEditedWebhookEventPayloadStyle.Expanded => "expanded",
                CustomerEditedWebhookEventPayloadStyle.Standard => "standard",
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
        CustomerEditedWebhookEventProperties,
        CustomerEditedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class CustomerEditedWebhookEventProperties : JsonModel
{
    /// <summary>
    /// metadata values are non-null on the wire (deleting a key removes it from storage);
    /// the Optional[str] values only exist on the new half of a metadata FieldChange.
    /// </summary>
    public required CustomerEditedWebhookEventPropertiesPreviousAttributes PreviousAttributes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerEditedWebhookEventPropertiesPreviousAttributes>(
                "previous_attributes"
            );
        }
        init { this._rawData.Set("previous_attributes", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.PreviousAttributes.Validate();
    }

    public CustomerEditedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerEditedWebhookEventProperties(
        CustomerEditedWebhookEventProperties customerEditedWebhookEventProperties
    )
        : base(customerEditedWebhookEventProperties) { }
#pragma warning restore CS8618

    public CustomerEditedWebhookEventProperties(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerEditedWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerEditedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static CustomerEditedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerEditedWebhookEventProperties(
        CustomerEditedWebhookEventPropertiesPreviousAttributes previousAttributes
    )
        : this()
    {
        this.PreviousAttributes = previousAttributes;
    }
}

class CustomerEditedWebhookEventPropertiesFromRaw
    : IFromRawJson<CustomerEditedWebhookEventProperties>
{
    /// <inheritdoc/>
    public CustomerEditedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerEditedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// metadata values are non-null on the wire (deleting a key removes it from storage);
/// the Optional[str] values only exist on the new half of a metadata FieldChange.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerEditedWebhookEventPropertiesPreviousAttributes,
        CustomerEditedWebhookEventPropertiesPreviousAttributesFromRaw
    >)
)]
public sealed record class CustomerEditedWebhookEventPropertiesPreviousAttributes : JsonModel
{
    public bool? AutoCollection
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("auto_collection");
        }
        init { this._rawData.Set("auto_collection", value); }
    }

    public Address? BillingAddress
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Address>("billing_address");
        }
        init { this._rawData.Set("billing_address", value); }
    }

    public string? BillingEntityID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("billing_entity_id");
        }
        init { this._rawData.Set("billing_entity_id", value); }
    }

    public string? DefaultPaymentMethodID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("default_payment_method_id");
        }
        init { this._rawData.Set("default_payment_method_id", value); }
    }

    public string? Email
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("email");
        }
        init { this._rawData.Set("email", value); }
    }

    public bool? EmailDelivery
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("email_delivery");
        }
        init { this._rawData.Set("email_delivery", value); }
    }

    public string? ExternalCustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("external_customer_id");
        }
        init { this._rawData.Set("external_customer_id", value); }
    }

    public IReadOnlyDictionary<string, string>? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, string>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    public string? PaymentProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_provider");
        }
        init { this._rawData.Set("payment_provider", value); }
    }

    public string? PaymentProviderID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_provider_id");
        }
        init { this._rawData.Set("payment_provider_id", value); }
    }

    public Address? ShippingAddress
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Address>("shipping_address");
        }
        init { this._rawData.Set("shipping_address", value); }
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
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CustomerTaxID>("tax_id");
        }
        init { this._rawData.Set("tax_id", value); }
    }

    public IReadOnlyList<CustomerTaxID>? TaxIds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<CustomerTaxID>>("tax_ids");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CustomerTaxID>?>(
                "tax_ids",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AutoCollection;
        this.BillingAddress?.Validate();
        _ = this.BillingEntityID;
        _ = this.DefaultPaymentMethodID;
        _ = this.Email;
        _ = this.EmailDelivery;
        _ = this.ExternalCustomerID;
        _ = this.Metadata;
        _ = this.Name;
        _ = this.PaymentProvider;
        _ = this.PaymentProviderID;
        this.ShippingAddress?.Validate();
        this.TaxID?.Validate();
        foreach (var item in this.TaxIds ?? [])
        {
            item.Validate();
        }
    }

    public CustomerEditedWebhookEventPropertiesPreviousAttributes() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerEditedWebhookEventPropertiesPreviousAttributes(
        CustomerEditedWebhookEventPropertiesPreviousAttributes customerEditedWebhookEventPropertiesPreviousAttributes
    )
        : base(customerEditedWebhookEventPropertiesPreviousAttributes) { }
#pragma warning restore CS8618

    public CustomerEditedWebhookEventPropertiesPreviousAttributes(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerEditedWebhookEventPropertiesPreviousAttributes(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerEditedWebhookEventPropertiesPreviousAttributesFromRaw.FromRawUnchecked"/>
    public static CustomerEditedWebhookEventPropertiesPreviousAttributes FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerEditedWebhookEventPropertiesPreviousAttributesFromRaw
    : IFromRawJson<CustomerEditedWebhookEventPropertiesPreviousAttributes>
{
    /// <inheritdoc/>
    public CustomerEditedWebhookEventPropertiesPreviousAttributes FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerEditedWebhookEventPropertiesPreviousAttributes.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(CustomerEditedWebhookEventTypeConverter))]
public enum CustomerEditedWebhookEventType
{
    CustomerEdited,
}

sealed class CustomerEditedWebhookEventTypeConverter : JsonConverter<CustomerEditedWebhookEventType>
{
    public override CustomerEditedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer.edited" => CustomerEditedWebhookEventType.CustomerEdited,
            _ => (CustomerEditedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerEditedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerEditedWebhookEventType.CustomerEdited => "customer.edited",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
