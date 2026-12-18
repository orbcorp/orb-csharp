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
/// Issued when a customer's credit ledger is incremented.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditLedgerIncrementedWebhookEvent,
        CustomerCreditLedgerIncrementedWebhookEventFromRaw
    >)
)]
public sealed record class CustomerCreditLedgerIncrementedWebhookEvent : JsonModel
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
    public required ApiEnum<
        string,
        CustomerCreditLedgerIncrementedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required CustomerCreditLedgerIncrementedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerCreditLedgerIncrementedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventType>
            >("type");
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

    public CustomerCreditLedgerIncrementedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditLedgerIncrementedWebhookEvent(
        CustomerCreditLedgerIncrementedWebhookEvent customerCreditLedgerIncrementedWebhookEvent
    )
        : base(customerCreditLedgerIncrementedWebhookEvent) { }
#pragma warning restore CS8618

    public CustomerCreditLedgerIncrementedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditLedgerIncrementedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditLedgerIncrementedWebhookEventFromRaw.FromRawUnchecked"/>
    public static CustomerCreditLedgerIncrementedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditLedgerIncrementedWebhookEventFromRaw
    : IFromRawJson<CustomerCreditLedgerIncrementedWebhookEvent>
{
    /// <inheritdoc/>
    public CustomerCreditLedgerIncrementedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreditLedgerIncrementedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(CustomerCreditLedgerIncrementedWebhookEventPayloadStyleConverter))]
public enum CustomerCreditLedgerIncrementedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class CustomerCreditLedgerIncrementedWebhookEventPayloadStyleConverter
    : JsonConverter<CustomerCreditLedgerIncrementedWebhookEventPayloadStyle>
{
    public override CustomerCreditLedgerIncrementedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Expanded,
            "standard" => CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Standard,
            _ => (CustomerCreditLedgerIncrementedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditLedgerIncrementedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Expanded => "expanded",
                CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Standard => "standard",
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
        CustomerCreditLedgerIncrementedWebhookEventProperties,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class CustomerCreditLedgerIncrementedWebhookEventProperties : JsonModel
{
    /// <summary>
    /// The Credit Block resource models prepaid credits within Orb.
    /// </summary>
    public required CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock Block
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock>(
                "block"
            );
        }
        init { this._rawData.Set("block", value); }
    }

    /// <summary>
    /// A currency or custom credit unit, as embedded in webhook payloads.
    /// </summary>
    public required CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit PricingUnit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit>(
                "pricing_unit"
            );
        }
        init { this._rawData.Set("pricing_unit", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Block.Validate();
        this.PricingUnit.Validate();
    }

    public CustomerCreditLedgerIncrementedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditLedgerIncrementedWebhookEventProperties(
        CustomerCreditLedgerIncrementedWebhookEventProperties customerCreditLedgerIncrementedWebhookEventProperties
    )
        : base(customerCreditLedgerIncrementedWebhookEventProperties) { }
#pragma warning restore CS8618

    public CustomerCreditLedgerIncrementedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditLedgerIncrementedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditLedgerIncrementedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static CustomerCreditLedgerIncrementedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditLedgerIncrementedWebhookEventPropertiesFromRaw
    : IFromRawJson<CustomerCreditLedgerIncrementedWebhookEventProperties>
{
    /// <inheritdoc/>
    public CustomerCreditLedgerIncrementedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreditLedgerIncrementedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The Credit Block resource models prepaid credits within Orb.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFromRaw
    >)
)]
public sealed record class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock : JsonModel
{
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    public required string Balance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("balance");
        }
        init { this._rawData.Set("balance", value); }
    }

    /// <summary>
    /// How this credit block was created: `allocation` (a subscription's recurring
    /// credit allocation), `top_up` (an automatic balance-threshold top-up), `commitment`
    /// (a subscription commitment true-up rolled forward as credit), or `manual`
    /// (a manual credit ledger increment, including credits voided or expired off
    /// another block).
    /// </summary>
    public required ApiEnum<
        string,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource
    > CreditBlockSource
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource
                >
            >("credit_block_source");
        }
        init { this._rawData.Set("credit_block_source", value); }
    }

    public required System::DateTimeOffset? EffectiveDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("effective_date");
        }
        init { this._rawData.Set("effective_date", value); }
    }

    public required System::DateTimeOffset? ExpiryDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("expiry_date");
        }
        init { this._rawData.Set("expiry_date", value); }
    }

    public required IReadOnlyList<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter> Filters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter>
            >("filters");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter>
            >("filters", ImmutableArray.ToImmutableArray(value));
        }
    }

    public required string? MaximumInitialBalance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("maximum_initial_balance");
        }
        init { this._rawData.Set("maximum_initial_balance", value); }
    }

    /// <summary>
    /// User specified key-value pairs for the resource. If not present, this defaults
    /// to an empty dictionary. Individual keys can be removed by setting the value
    /// to `null`, and the entire metadata mapping can be cleared by setting `metadata`
    /// to `null`.
    /// </summary>
    public required IReadOnlyDictionary<string, string> Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, string>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string>>(
                "metadata",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public required string? PerUnitCostBasis
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("per_unit_cost_basis");
        }
        init { this._rawData.Set("per_unit_cost_basis", value); }
    }

    /// <summary>
    /// A deleted credit block keeps its historical fields, and its `balance` is
    /// always 0.
    /// </summary>
    public required ApiEnum<
        string,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus
    > Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus>
            >("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// The credit allocation that funded a block. Extends the allocation resource
    /// serialized on prices with the catalog-item attribution of the funding price.
    /// </summary>
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation? CreditAllocation
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation>(
                "credit_allocation"
            );
        }
        init { this._rawData.Set("credit_allocation", value); }
    }

    /// <summary>
    /// The subscription commitment whose true-up rolled forward into this credit
    /// block. Present only when `credit_block_source` is `commitment`.
    /// </summary>
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment? CreditCommitment
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment>(
                "credit_commitment"
            );
        }
        init { this._rawData.Set("credit_commitment", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Balance;
        this.CreditBlockSource.Validate();
        _ = this.EffectiveDate;
        _ = this.ExpiryDate;
        foreach (var item in this.Filters)
        {
            item.Validate();
        }
        _ = this.MaximumInitialBalance;
        _ = this.Metadata;
        _ = this.PerUnitCostBasis;
        this.Status.Validate();
        this.CreditAllocation?.Validate();
        this.CreditCommitment?.Validate();
    }

    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock customerCreditLedgerIncrementedWebhookEventPropertiesBlock
    )
        : base(customerCreditLedgerIncrementedWebhookEventPropertiesBlock) { }
#pragma warning restore CS8618

    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFromRaw.FromRawUnchecked"/>
    public static CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFromRaw
    : IFromRawJson<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock>
{
    /// <inheritdoc/>
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock.FromRawUnchecked(rawData);
}

/// <summary>
/// How this credit block was created: `allocation` (a subscription's recurring credit
/// allocation), `top_up` (an automatic balance-threshold top-up), `commitment` (a
/// subscription commitment true-up rolled forward as credit), or `manual` (a manual
/// credit ledger increment, including credits voided or expired off another block).
/// </summary>
[JsonConverter(
    typeof(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSourceConverter)
)]
public enum CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource
{
    Allocation,
    TopUp,
    Commitment,
    Manual,
}

sealed class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSourceConverter
    : JsonConverter<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource>
{
    public override CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "allocation" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
            "top_up" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.TopUp,
            "commitment" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Commitment,
            "manual" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Manual,
            _ => (CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation =>
                    "allocation",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.TopUp =>
                    "top_up",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Commitment =>
                    "commitment",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Manual =>
                    "manual",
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
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterFromRaw
    >)
)]
public sealed record class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter
    : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<
        string,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField
    > Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField
                >
            >("field");
        }
        init { this._rawData.Set("field", value); }
    }

    /// <summary>
    /// Should prices that match the filter be included or excluded.
    /// </summary>
    public required ApiEnum<
        string,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator
    > Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator
                >
            >("operator");
        }
        init { this._rawData.Set("operator", value); }
    }

    /// <summary>
    /// The IDs or values that match this filter.
    /// </summary>
    public required IReadOnlyList<string> Values
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("values");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "values",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Field.Validate();
        this.Operator.Validate();
        _ = this.Values;
    }

    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter customerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter
    )
        : base(customerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter) { }
#pragma warning restore CS8618

    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterFromRaw.FromRawUnchecked"/>
    public static CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterFromRaw
    : IFromRawJson<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter>
{
    /// <inheritdoc/>
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter.FromRawUnchecked(rawData);
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(
    typeof(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterFieldConverter)
)]
public enum CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterFieldConverter
    : JsonConverter<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField>
{
    public override CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
            "item_id" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.ItemID,
            "price_type" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceType,
            "currency" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.Currency,
            "pricing_unit_id" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PricingUnitID,
            _ => (CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID =>
                    "price_id",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.ItemID =>
                    "item_id",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceType =>
                    "price_type",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.Currency =>
                    "currency",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PricingUnitID =>
                    "pricing_unit_id",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Should prices that match the filter be included or excluded.
/// </summary>
[JsonConverter(
    typeof(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperatorConverter)
)]
public enum CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator
{
    Includes,
    Excludes,
}

sealed class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperatorConverter
    : JsonConverter<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator>
{
    public override CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
            "excludes" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Excludes,
            _ => (CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes =>
                    "includes",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Excludes =>
                    "excludes",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// A deleted credit block keeps its historical fields, and its `balance` is always 0.
/// </summary>
[JsonConverter(typeof(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatusConverter))]
public enum CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus
{
    Active,
    PendingPayment,
    Deleted,
}

sealed class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatusConverter
    : JsonConverter<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus>
{
    public override CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
            "pending_payment" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.PendingPayment,
            "deleted" => CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Deleted,
            _ => (CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active => "active",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.PendingPayment =>
                    "pending_payment",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Deleted =>
                    "deleted",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The credit allocation that funded a block. Extends the allocation resource serialized
/// on prices with the catalog-item attribution of the funding price.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFromRaw
    >)
)]
public sealed record class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
    : JsonModel
{
    public required bool AllowsRollover
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("allows_rollover");
        }
        init { this._rawData.Set("allows_rollover", value); }
    }

    public required string Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    public required CustomExpiration? CustomExpiration
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CustomExpiration>("custom_expiration");
        }
        init { this._rawData.Set("custom_expiration", value); }
    }

    /// <summary>
    /// The ID of the catalog item this block was allocated from, derived from the
    /// allocation's price.
    /// </summary>
    public required string ItemID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("item_id");
        }
        init { this._rawData.Set("item_id", value); }
    }

    public IReadOnlyList<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter>? Filters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter>
            >("filters");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter>?>(
                "filters",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public string? LicenseTypeID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("license_type_id");
        }
        init { this._rawData.Set("license_type_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AllowsRollover;
        _ = this.Currency;
        this.CustomExpiration?.Validate();
        _ = this.ItemID;
        foreach (var item in this.Filters ?? [])
        {
            item.Validate();
        }
        _ = this.LicenseTypeID;
    }

    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation customerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
    )
        : base(customerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation) { }
#pragma warning restore CS8618

    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFromRaw.FromRawUnchecked"/>
    public static CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFromRaw
    : IFromRawJson<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation>
{
    /// <inheritdoc/>
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterFromRaw
    >)
)]
public sealed record class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter
    : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<
        string,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField
    > Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField
                >
            >("field");
        }
        init { this._rawData.Set("field", value); }
    }

    /// <summary>
    /// Should prices that match the filter be included or excluded.
    /// </summary>
    public required ApiEnum<
        string,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator
    > Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator
                >
            >("operator");
        }
        init { this._rawData.Set("operator", value); }
    }

    /// <summary>
    /// The IDs or values that match this filter.
    /// </summary>
    public required IReadOnlyList<string> Values
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("values");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "values",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Field.Validate();
        this.Operator.Validate();
        _ = this.Values;
    }

    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter customerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter
    )
        : base(customerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter) { }
#pragma warning restore CS8618

    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterFromRaw.FromRawUnchecked"/>
    public static CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterFromRaw
    : IFromRawJson<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter>
{
    /// <inheritdoc/>
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(
    typeof(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterFieldConverter)
)]
public enum CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterFieldConverter
    : JsonConverter<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField>
{
    public override CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
            "item_id" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.ItemID,
            "price_type" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceType,
            "currency" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.Currency,
            "pricing_unit_id" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PricingUnitID,
            _ =>
                (CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID =>
                    "price_id",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.ItemID =>
                    "item_id",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceType =>
                    "price_type",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.Currency =>
                    "currency",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PricingUnitID =>
                    "pricing_unit_id",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Should prices that match the filter be included or excluded.
/// </summary>
[JsonConverter(
    typeof(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperatorConverter)
)]
public enum CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator
{
    Includes,
    Excludes,
}

sealed class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperatorConverter
    : JsonConverter<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator>
{
    public override CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
            "excludes" =>
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Excludes,
            _ =>
                (CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes =>
                    "includes",
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Excludes =>
                    "excludes",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The subscription commitment whose true-up rolled forward into this credit block.
/// Present only when `credit_block_source` is `commitment`.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitmentFromRaw
    >)
)]
public sealed record class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment
    : JsonModel
{
    /// <summary>
    /// The ID of the subscription commitment this block was rolled forward from.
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
    /// The subscription the commitment belongs to.
    /// </summary>
    public string? SubscriptionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subscription_id");
        }
        init { this._rawData.Set("subscription_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.SubscriptionID;
    }

    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment customerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment
    )
        : base(customerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment) { }
#pragma warning restore CS8618

    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitmentFromRaw.FromRawUnchecked"/>
    public static CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment(string id)
        : this()
    {
        this.ID = id;
    }
}

class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitmentFromRaw
    : IFromRawJson<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment>
{
    /// <inheritdoc/>
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// A currency or custom credit unit, as embedded in webhook payloads.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit,
        CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnitFromRaw
    >)
)]
public sealed record class CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit
    : JsonModel
{
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    public required string? DisplayName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("display_name");
        }
        init { this._rawData.Set("display_name", value); }
    }

    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    public required string? Symbol
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("symbol");
        }
        init { this._rawData.Set("symbol", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.DisplayName;
        _ = this.Name;
        _ = this.Symbol;
    }

    public CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit customerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit
    )
        : base(customerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit) { }
#pragma warning restore CS8618

    public CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnitFromRaw.FromRawUnchecked"/>
    public static CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnitFromRaw
    : IFromRawJson<CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit>
{
    /// <inheritdoc/>
    public CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(CustomerCreditLedgerIncrementedWebhookEventTypeConverter))]
public enum CustomerCreditLedgerIncrementedWebhookEventType
{
    CustomerCreditLedgerIncremented,
}

sealed class CustomerCreditLedgerIncrementedWebhookEventTypeConverter
    : JsonConverter<CustomerCreditLedgerIncrementedWebhookEventType>
{
    public override CustomerCreditLedgerIncrementedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer.credit_ledger_incremented" =>
                CustomerCreditLedgerIncrementedWebhookEventType.CustomerCreditLedgerIncremented,
            _ => (CustomerCreditLedgerIncrementedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditLedgerIncrementedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditLedgerIncrementedWebhookEventType.CustomerCreditLedgerIncremented =>
                    "customer.credit_ledger_incremented",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
