using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a credit block accounting sync succeeds.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CreditBlockAccountingSyncSucceededWebhookEvent,
        CreditBlockAccountingSyncSucceededWebhookEventFromRaw
    >)
)]
public sealed record class CreditBlockAccountingSyncSucceededWebhookEvent : JsonModel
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

    public required CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord AccountingSyncRecord
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord>(
                "accounting_sync_record"
            );
        }
        init { this._rawData.Set("accounting_sync_record", value); }
    }

    /// <summary>
    /// The Credit Block resource models prepaid credits within Orb.
    /// </summary>
    public required CreditBlockAccountingSyncSucceededWebhookEventBlock Block
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CreditBlockAccountingSyncSucceededWebhookEventBlock>(
                "block"
            );
        }
        init { this._rawData.Set("block", value); }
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
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<
        string,
        CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required CreditBlockAccountingSyncSucceededWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CreditBlockAccountingSyncSucceededWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.AccountingSyncRecord.Validate();
        this.Block.Validate();
        _ = this.CreatedAt;
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public CreditBlockAccountingSyncSucceededWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBlockAccountingSyncSucceededWebhookEvent(
        CreditBlockAccountingSyncSucceededWebhookEvent creditBlockAccountingSyncSucceededWebhookEvent
    )
        : base(creditBlockAccountingSyncSucceededWebhookEvent) { }
#pragma warning restore CS8618

    public CreditBlockAccountingSyncSucceededWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBlockAccountingSyncSucceededWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBlockAccountingSyncSucceededWebhookEventFromRaw.FromRawUnchecked"/>
    public static CreditBlockAccountingSyncSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditBlockAccountingSyncSucceededWebhookEventFromRaw
    : IFromRawJson<CreditBlockAccountingSyncSucceededWebhookEvent>
{
    /// <inheritdoc/>
    public CreditBlockAccountingSyncSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditBlockAccountingSyncSucceededWebhookEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord,
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw
    >)
)]
public sealed record class CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord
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

    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    public required ApiEnum<
        string,
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
    > RecordType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
                >
            >("record_type");
        }
        init { this._rawData.Set("record_type", value); }
    }

    public string? BlockID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("block_id");
        }
        init { this._rawData.Set("block_id", value); }
    }

    public IReadOnlyDictionary<string, JsonElement>? ErrorDetails
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, JsonElement>>(
                "error_details"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, JsonElement>?>(
                "error_details",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public string? InvoiceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("invoice_id");
        }
        init { this._rawData.Set("invoice_id", value); }
    }

    public string? ProviderCustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("provider_customer_id");
        }
        init { this._rawData.Set("provider_customer_id", value); }
    }

    public string? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public string? SyncAction
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("sync_action");
        }
        init { this._rawData.Set("sync_action", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CustomerID;
        this.RecordType.Validate();
        _ = this.BlockID;
        _ = this.ErrorDetails;
        _ = this.InvoiceID;
        _ = this.ProviderCustomerID;
        _ = this.Status;
        _ = this.SyncAction;
    }

    public CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord creditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord
    )
        : base(creditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord) { }
#pragma warning restore CS8618

    public CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw.FromRawUnchecked"/>
    public static CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw
    : IFromRawJson<CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord>
{
    /// <inheritdoc/>
    public CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeConverter)
)]
public enum CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
{
    Customer,
    Invoice,
    Transaction,
    CustomerBalanceTransaction,
    CreditNote,
    Subscription,
    SalesOrder,
    Block,
}

sealed class CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeConverter
    : JsonConverter<CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType>
{
    public override CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer" =>
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            "invoice" =>
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice,
            "transaction" =>
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction,
            "customer_balance_transaction" =>
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction,
            "credit_note" =>
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote,
            "subscription" =>
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription,
            "sales_order" =>
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder,
            "block" =>
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block,
            _ => (CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer =>
                    "customer",
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice =>
                    "invoice",
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction =>
                    "transaction",
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction =>
                    "customer_balance_transaction",
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote =>
                    "credit_note",
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription =>
                    "subscription",
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder =>
                    "sales_order",
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block =>
                    "block",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The Credit Block resource models prepaid credits within Orb.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CreditBlockAccountingSyncSucceededWebhookEventBlock,
        CreditBlockAccountingSyncSucceededWebhookEventBlockFromRaw
    >)
)]
public sealed record class CreditBlockAccountingSyncSucceededWebhookEventBlock : JsonModel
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
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource
    > CreditBlockSource
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource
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

    public required IReadOnlyList<CreditBlockAccountingSyncSucceededWebhookEventBlockFilter> Filters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<CreditBlockAccountingSyncSucceededWebhookEventBlockFilter>
            >("filters");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<CreditBlockAccountingSyncSucceededWebhookEventBlockFilter>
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
        CreditBlockAccountingSyncSucceededWebhookEventBlockStatus
    > Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockStatus>
            >("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// The credit allocation that funded a block. Extends the allocation resource
    /// serialized on prices with the catalog-item attribution of the funding price.
    /// </summary>
    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation? CreditAllocation
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation>(
                "credit_allocation"
            );
        }
        init { this._rawData.Set("credit_allocation", value); }
    }

    /// <summary>
    /// The subscription commitment whose true-up rolled forward into this credit
    /// block. Present only when `credit_block_source` is `commitment`.
    /// </summary>
    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment? CreditCommitment
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment>(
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

    public CreditBlockAccountingSyncSucceededWebhookEventBlock() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBlockAccountingSyncSucceededWebhookEventBlock(
        CreditBlockAccountingSyncSucceededWebhookEventBlock creditBlockAccountingSyncSucceededWebhookEventBlock
    )
        : base(creditBlockAccountingSyncSucceededWebhookEventBlock) { }
#pragma warning restore CS8618

    public CreditBlockAccountingSyncSucceededWebhookEventBlock(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBlockAccountingSyncSucceededWebhookEventBlock(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBlockAccountingSyncSucceededWebhookEventBlockFromRaw.FromRawUnchecked"/>
    public static CreditBlockAccountingSyncSucceededWebhookEventBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditBlockAccountingSyncSucceededWebhookEventBlockFromRaw
    : IFromRawJson<CreditBlockAccountingSyncSucceededWebhookEventBlock>
{
    /// <inheritdoc/>
    public CreditBlockAccountingSyncSucceededWebhookEventBlock FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditBlockAccountingSyncSucceededWebhookEventBlock.FromRawUnchecked(rawData);
}

/// <summary>
/// How this credit block was created: `allocation` (a subscription's recurring credit
/// allocation), `top_up` (an automatic balance-threshold top-up), `commitment` (a
/// subscription commitment true-up rolled forward as credit), or `manual` (a manual
/// credit ledger increment, including credits voided or expired off another block).
/// </summary>
[JsonConverter(
    typeof(CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSourceConverter)
)]
public enum CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource
{
    Allocation,
    TopUp,
    Commitment,
    Manual,
}

sealed class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSourceConverter
    : JsonConverter<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource>
{
    public override CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "allocation" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
            "top_up" => CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.TopUp,
            "commitment" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Commitment,
            "manual" => CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Manual,
            _ => (CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation =>
                    "allocation",
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.TopUp =>
                    "top_up",
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Commitment =>
                    "commitment",
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Manual =>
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
        CreditBlockAccountingSyncSucceededWebhookEventBlockFilter,
        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterFromRaw
    >)
)]
public sealed record class CreditBlockAccountingSyncSucceededWebhookEventBlockFilter : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<
        string,
        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField
    > Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField>
            >("field");
        }
        init { this._rawData.Set("field", value); }
    }

    /// <summary>
    /// Should prices that match the filter be included or excluded.
    /// </summary>
    public required ApiEnum<
        string,
        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator
    > Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator>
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

    public CreditBlockAccountingSyncSucceededWebhookEventBlockFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBlockAccountingSyncSucceededWebhookEventBlockFilter(
        CreditBlockAccountingSyncSucceededWebhookEventBlockFilter creditBlockAccountingSyncSucceededWebhookEventBlockFilter
    )
        : base(creditBlockAccountingSyncSucceededWebhookEventBlockFilter) { }
#pragma warning restore CS8618

    public CreditBlockAccountingSyncSucceededWebhookEventBlockFilter(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBlockAccountingSyncSucceededWebhookEventBlockFilter(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBlockAccountingSyncSucceededWebhookEventBlockFilterFromRaw.FromRawUnchecked"/>
    public static CreditBlockAccountingSyncSucceededWebhookEventBlockFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditBlockAccountingSyncSucceededWebhookEventBlockFilterFromRaw
    : IFromRawJson<CreditBlockAccountingSyncSucceededWebhookEventBlockFilter>
{
    /// <inheritdoc/>
    public CreditBlockAccountingSyncSucceededWebhookEventBlockFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditBlockAccountingSyncSucceededWebhookEventBlockFilter.FromRawUnchecked(rawData);
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(typeof(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterFieldConverter))]
public enum CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class CreditBlockAccountingSyncSucceededWebhookEventBlockFilterFieldConverter
    : JsonConverter<CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField>
{
    public override CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" => CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
            "item_id" => CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.ItemID,
            "price_type" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceType,
            "currency" => CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.Currency,
            "pricing_unit_id" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PricingUnitID,
            _ => (CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID =>
                    "price_id",
                CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.ItemID => "item_id",
                CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceType =>
                    "price_type",
                CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.Currency =>
                    "currency",
                CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PricingUnitID =>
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
[JsonConverter(typeof(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperatorConverter))]
public enum CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator
{
    Includes,
    Excludes,
}

sealed class CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperatorConverter
    : JsonConverter<CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator>
{
    public override CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
            "excludes" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Excludes,
            _ => (CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes =>
                    "includes",
                CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Excludes =>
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
[JsonConverter(typeof(CreditBlockAccountingSyncSucceededWebhookEventBlockStatusConverter))]
public enum CreditBlockAccountingSyncSucceededWebhookEventBlockStatus
{
    Active,
    PendingPayment,
    Deleted,
}

sealed class CreditBlockAccountingSyncSucceededWebhookEventBlockStatusConverter
    : JsonConverter<CreditBlockAccountingSyncSucceededWebhookEventBlockStatus>
{
    public override CreditBlockAccountingSyncSucceededWebhookEventBlockStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
            "pending_payment" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.PendingPayment,
            "deleted" => CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Deleted,
            _ => (CreditBlockAccountingSyncSucceededWebhookEventBlockStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockAccountingSyncSucceededWebhookEventBlockStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active => "active",
                CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.PendingPayment =>
                    "pending_payment",
                CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Deleted => "deleted",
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
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation,
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFromRaw
    >)
)]
public sealed record class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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

    public IReadOnlyList<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter>? Filters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter>
            >("filters");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter>?>(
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

    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation creditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
    )
        : base(creditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation) { }
#pragma warning restore CS8618

    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFromRaw.FromRawUnchecked"/>
    public static CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFromRaw
    : IFromRawJson<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation>
{
    /// <inheritdoc/>
    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(JsonModelConverter<
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter,
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterFromRaw
    >)
)]
public sealed record class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter
    : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<
        string,
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField
    > Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField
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
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator
    > Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator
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

    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter creditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter
    )
        : base(creditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter) { }
#pragma warning restore CS8618

    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterFromRaw.FromRawUnchecked"/>
    public static CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterFromRaw
    : IFromRawJson<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter>
{
    /// <inheritdoc/>
    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(
    typeof(CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterFieldConverter)
)]
public enum CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterFieldConverter
    : JsonConverter<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField>
{
    public override CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
            "item_id" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.ItemID,
            "price_type" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceType,
            "currency" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.Currency,
            "pricing_unit_id" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PricingUnitID,
            _ => (CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField)(
                -1
            ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID =>
                    "price_id",
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.ItemID =>
                    "item_id",
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceType =>
                    "price_type",
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.Currency =>
                    "currency",
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PricingUnitID =>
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
    typeof(CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperatorConverter)
)]
public enum CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator
{
    Includes,
    Excludes,
}

sealed class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperatorConverter
    : JsonConverter<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator>
{
    public override CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
            "excludes" =>
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Excludes,
            _ =>
                (CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes =>
                    "includes",
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Excludes =>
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
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment,
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitmentFromRaw
    >)
)]
public sealed record class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment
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

    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment creditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment
    )
        : base(creditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment) { }
#pragma warning restore CS8618

    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitmentFromRaw.FromRawUnchecked"/>
    public static CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment(string id)
        : this()
    {
        this.ID = id;
    }
}

class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitmentFromRaw
    : IFromRawJson<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment>
{
    /// <inheritdoc/>
    public CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(CreditBlockAccountingSyncSucceededWebhookEventPayloadStyleConverter))]
public enum CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class CreditBlockAccountingSyncSucceededWebhookEventPayloadStyleConverter
    : JsonConverter<CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle>
{
    public override CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            "standard" => CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Standard,
            _ => (CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Expanded => "expanded",
                CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Standard => "standard",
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
        CreditBlockAccountingSyncSucceededWebhookEventProperties,
        CreditBlockAccountingSyncSucceededWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class CreditBlockAccountingSyncSucceededWebhookEventProperties : JsonModel
{
    public required string ConnectionType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("connection_type");
        }
        init { this._rawData.Set("connection_type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ConnectionType;
    }

    public CreditBlockAccountingSyncSucceededWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBlockAccountingSyncSucceededWebhookEventProperties(
        CreditBlockAccountingSyncSucceededWebhookEventProperties creditBlockAccountingSyncSucceededWebhookEventProperties
    )
        : base(creditBlockAccountingSyncSucceededWebhookEventProperties) { }
#pragma warning restore CS8618

    public CreditBlockAccountingSyncSucceededWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBlockAccountingSyncSucceededWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBlockAccountingSyncSucceededWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static CreditBlockAccountingSyncSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CreditBlockAccountingSyncSucceededWebhookEventProperties(string connectionType)
        : this()
    {
        this.ConnectionType = connectionType;
    }
}

class CreditBlockAccountingSyncSucceededWebhookEventPropertiesFromRaw
    : IFromRawJson<CreditBlockAccountingSyncSucceededWebhookEventProperties>
{
    /// <inheritdoc/>
    public CreditBlockAccountingSyncSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditBlockAccountingSyncSucceededWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(CreditBlockAccountingSyncSucceededWebhookEventTypeConverter))]
public enum CreditBlockAccountingSyncSucceededWebhookEventType
{
    CreditBlockAccountingSyncSucceeded,
}

sealed class CreditBlockAccountingSyncSucceededWebhookEventTypeConverter
    : JsonConverter<CreditBlockAccountingSyncSucceededWebhookEventType>
{
    public override CreditBlockAccountingSyncSucceededWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "credit_block.accounting_sync_succeeded" =>
                CreditBlockAccountingSyncSucceededWebhookEventType.CreditBlockAccountingSyncSucceeded,
            _ => (CreditBlockAccountingSyncSucceededWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockAccountingSyncSucceededWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockAccountingSyncSucceededWebhookEventType.CreditBlockAccountingSyncSucceeded =>
                    "credit_block.accounting_sync_succeeded",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
