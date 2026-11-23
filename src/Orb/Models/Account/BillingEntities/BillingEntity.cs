using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Account.BillingEntities;

/// <summary>
/// A billing entity is a legal entity an account invoices from, with its own legal
/// name, address and tax registrations.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BillingEntity, BillingEntityFromRaw>))]
public sealed record class BillingEntity : JsonModel
{
    /// <summary>
    /// The Orb-assigned unique identifier for the billing entity.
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
    /// The address printed on invoices.
    /// </summary>
    public required Address? Address
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Address>("address");
        }
        init { this._rawData.Set("address", value); }
    }

    /// <summary>
    /// The time the billing entity was created.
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
    /// The ID of the connection Orb charges when the customer is not mapped to any
    /// of the billing entity's connections.
    /// </summary>
    public required string? DefaultPaymentGatewayConnectionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("default_payment_gateway_connection_id");
        }
        init { this._rawData.Set("default_payment_gateway_connection_id", value); }
    }

    /// <summary>
    /// An optional user-defined ID for this billing entity, unique within the account.
    /// This cannot be changed after creation.
    /// </summary>
    public required string? ExternalBillingEntityID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("external_billing_entity_id");
        }
        init { this._rawData.Set("external_billing_entity_id", value); }
    }

    /// <summary>
    /// The billing entity's own invoice settings. Each null field inherits the account's setting.
    /// </summary>
    public required BillingEntityInvoiceSettings InvoiceSettings
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BillingEntityInvoiceSettings>("invoice_settings");
        }
        init { this._rawData.Set("invoice_settings", value); }
    }

    /// <summary>
    /// Whether this is the account's default billing entity.
    /// </summary>
    public required bool IsDefault
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_default");
        }
        init { this._rawData.Set("is_default", value); }
    }

    /// <summary>
    /// The legal name printed on invoices.
    /// </summary>
    public required string LegalName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("legal_name");
        }
        init { this._rawData.Set("legal_name", value); }
    }

    /// <summary>
    /// An internal name for the billing entity.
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
    /// The payment gateway connections the billing entity collects payments through.
    /// </summary>
    public required IReadOnlyList<BillingEntityPaymentGatewayConnection> PaymentGatewayConnections
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<BillingEntityPaymentGatewayConnection>
            >("payment_gateway_connections");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BillingEntityPaymentGatewayConnection>>(
                "payment_gateway_connections",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required ApiEnum<string, BillingEntityStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BillingEntityStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public required IReadOnlyList<BillingEntityTaxRegistration> TaxRegistrations
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BillingEntityTaxRegistration>>(
                "tax_registrations"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<BillingEntityTaxRegistration>>(
                "tax_registrations",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Address?.Validate();
        _ = this.CreatedAt;
        _ = this.DefaultPaymentGatewayConnectionID;
        _ = this.ExternalBillingEntityID;
        this.InvoiceSettings.Validate();
        _ = this.IsDefault;
        _ = this.LegalName;
        _ = this.Name;
        foreach (var item in this.PaymentGatewayConnections)
        {
            item.Validate();
        }
        this.Status.Validate();
        foreach (var item in this.TaxRegistrations)
        {
            item.Validate();
        }
    }

    public BillingEntity() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingEntity(BillingEntity billingEntity)
        : base(billingEntity) { }
#pragma warning restore CS8618

    public BillingEntity(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillingEntity(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillingEntityFromRaw.FromRawUnchecked"/>
    public static BillingEntity FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillingEntityFromRaw : IFromRawJson<BillingEntity>
{
    /// <inheritdoc/>
    public BillingEntity FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BillingEntity.FromRawUnchecked(rawData);
}

/// <summary>
/// The billing entity's own invoice settings. Each null field inherits the account's setting.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BillingEntityInvoiceSettings, BillingEntityInvoiceSettingsFromRaw>)
)]
public sealed record class BillingEntityInvoiceSettings : JsonModel
{
    /// <summary>
    /// Whether Orb charges the customer's payment method automatically.
    /// </summary>
    public required bool? AutoCollection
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
    public required bool? AutomaticTaxEnabled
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
    public required bool? EmailDelivery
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
    public required bool? ManualIssuance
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
    public required string? Memo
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
    public required long? NetTerms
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

    public BillingEntityInvoiceSettings() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingEntityInvoiceSettings(BillingEntityInvoiceSettings billingEntityInvoiceSettings)
        : base(billingEntityInvoiceSettings) { }
#pragma warning restore CS8618

    public BillingEntityInvoiceSettings(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillingEntityInvoiceSettings(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillingEntityInvoiceSettingsFromRaw.FromRawUnchecked"/>
    public static BillingEntityInvoiceSettings FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillingEntityInvoiceSettingsFromRaw : IFromRawJson<BillingEntityInvoiceSettings>
{
    /// <inheritdoc/>
    public BillingEntityInvoiceSettings FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BillingEntityInvoiceSettings.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        BillingEntityPaymentGatewayConnection,
        BillingEntityPaymentGatewayConnectionFromRaw
    >)
)]
public sealed record class BillingEntityPaymentGatewayConnection : JsonModel
{
    /// <summary>
    /// Whether this is the billing entity's default payment gateway connection.
    /// </summary>
    public required bool IsDefault
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_default");
        }
        init { this._rawData.Set("is_default", value); }
    }

    /// <summary>
    /// The ID of the billing entity's payment gateway connection.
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
        BillingEntityPaymentGatewayConnectionPaymentProviderType
    > PaymentProviderType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, BillingEntityPaymentGatewayConnectionPaymentProviderType>
            >("payment_provider_type");
        }
        init { this._rawData.Set("payment_provider_type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.IsDefault;
        _ = this.PaymentGatewayConnectionID;
        this.PaymentProviderType.Validate();
    }

    public BillingEntityPaymentGatewayConnection() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingEntityPaymentGatewayConnection(
        BillingEntityPaymentGatewayConnection billingEntityPaymentGatewayConnection
    )
        : base(billingEntityPaymentGatewayConnection) { }
#pragma warning restore CS8618

    public BillingEntityPaymentGatewayConnection(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillingEntityPaymentGatewayConnection(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillingEntityPaymentGatewayConnectionFromRaw.FromRawUnchecked"/>
    public static BillingEntityPaymentGatewayConnection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillingEntityPaymentGatewayConnectionFromRaw
    : IFromRawJson<BillingEntityPaymentGatewayConnection>
{
    /// <inheritdoc/>
    public BillingEntityPaymentGatewayConnection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BillingEntityPaymentGatewayConnection.FromRawUnchecked(rawData);
}

/// <summary>
/// The connection's payment provider.
/// </summary>
[JsonConverter(typeof(BillingEntityPaymentGatewayConnectionPaymentProviderTypeConverter))]
public enum BillingEntityPaymentGatewayConnectionPaymentProviderType
{
    Stripe,
    Adyen,
}

sealed class BillingEntityPaymentGatewayConnectionPaymentProviderTypeConverter
    : JsonConverter<BillingEntityPaymentGatewayConnectionPaymentProviderType>
{
    public override BillingEntityPaymentGatewayConnectionPaymentProviderType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "stripe" => BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
            "adyen" => BillingEntityPaymentGatewayConnectionPaymentProviderType.Adyen,
            _ => (BillingEntityPaymentGatewayConnectionPaymentProviderType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BillingEntityPaymentGatewayConnectionPaymentProviderType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe => "stripe",
                BillingEntityPaymentGatewayConnectionPaymentProviderType.Adyen => "adyen",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(BillingEntityStatusConverter))]
public enum BillingEntityStatus
{
    Active,
    Archived,
}

sealed class BillingEntityStatusConverter : JsonConverter<BillingEntityStatus>
{
    public override BillingEntityStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => BillingEntityStatus.Active,
            "archived" => BillingEntityStatus.Archived,
            _ => (BillingEntityStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BillingEntityStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BillingEntityStatus.Active => "active",
                BillingEntityStatus.Archived => "archived",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<BillingEntityTaxRegistration, BillingEntityTaxRegistrationFromRaw>)
)]
public sealed record class BillingEntityTaxRegistration : JsonModel
{
    /// <summary>
    /// The jurisdiction the registration applies to. If null, it applies to every customer.
    /// </summary>
    public required string? AppliesTo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("applies_to");
        }
        init { this._rawData.Set("applies_to", value); }
    }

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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AppliesTo;
        _ = this.Code;
        _ = this.Value;
    }

    public BillingEntityTaxRegistration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingEntityTaxRegistration(BillingEntityTaxRegistration billingEntityTaxRegistration)
        : base(billingEntityTaxRegistration) { }
#pragma warning restore CS8618

    public BillingEntityTaxRegistration(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillingEntityTaxRegistration(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillingEntityTaxRegistrationFromRaw.FromRawUnchecked"/>
    public static BillingEntityTaxRegistration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillingEntityTaxRegistrationFromRaw : IFromRawJson<BillingEntityTaxRegistration>
{
    /// <inheritdoc/>
    public BillingEntityTaxRegistration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BillingEntityTaxRegistration.FromRawUnchecked(rawData);
}
