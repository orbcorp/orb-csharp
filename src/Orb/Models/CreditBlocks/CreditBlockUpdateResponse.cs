using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.CreditBlocks;

/// <summary>
/// The Credit Block resource models prepaid credits within Orb.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<CreditBlockUpdateResponse, CreditBlockUpdateResponseFromRaw>)
)]
public sealed record class CreditBlockUpdateResponse : JsonModel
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

    public required double Balance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("balance");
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
    public required ApiEnum<string, CreditBlockUpdateResponseCreditBlockSource> CreditBlockSource
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditBlockUpdateResponseCreditBlockSource>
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

    public required IReadOnlyList<CreditBlockUpdateResponseFilter> Filters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<CreditBlockUpdateResponseFilter>>(
                "filters"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<CreditBlockUpdateResponseFilter>>(
                "filters",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required double? MaximumInitialBalance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("maximum_initial_balance");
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
    public required ApiEnum<string, CreditBlockUpdateResponseStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, CreditBlockUpdateResponseStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// The credit allocation that funded a block. Extends the allocation resource
    /// serialized on prices with the catalog-item attribution of the funding price.
    /// </summary>
    public CreditBlockUpdateResponseCreditAllocation? CreditAllocation
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CreditBlockUpdateResponseCreditAllocation>(
                "credit_allocation"
            );
        }
        init { this._rawData.Set("credit_allocation", value); }
    }

    /// <summary>
    /// The subscription commitment whose true-up rolled forward into this credit
    /// block. Present only when `credit_block_source` is `commitment`.
    /// </summary>
    public CreditBlockUpdateResponseCreditCommitment? CreditCommitment
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CreditBlockUpdateResponseCreditCommitment>(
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

    public CreditBlockUpdateResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBlockUpdateResponse(CreditBlockUpdateResponse creditBlockUpdateResponse)
        : base(creditBlockUpdateResponse) { }
#pragma warning restore CS8618

    public CreditBlockUpdateResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBlockUpdateResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBlockUpdateResponseFromRaw.FromRawUnchecked"/>
    public static CreditBlockUpdateResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditBlockUpdateResponseFromRaw : IFromRawJson<CreditBlockUpdateResponse>
{
    /// <inheritdoc/>
    public CreditBlockUpdateResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditBlockUpdateResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// How this credit block was created: `allocation` (a subscription's recurring credit
/// allocation), `top_up` (an automatic balance-threshold top-up), `commitment` (a
/// subscription commitment true-up rolled forward as credit), or `manual` (a manual
/// credit ledger increment, including credits voided or expired off another block).
/// </summary>
[JsonConverter(typeof(CreditBlockUpdateResponseCreditBlockSourceConverter))]
public enum CreditBlockUpdateResponseCreditBlockSource
{
    Allocation,
    TopUp,
    Commitment,
    Manual,
}

sealed class CreditBlockUpdateResponseCreditBlockSourceConverter
    : JsonConverter<CreditBlockUpdateResponseCreditBlockSource>
{
    public override CreditBlockUpdateResponseCreditBlockSource Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "allocation" => CreditBlockUpdateResponseCreditBlockSource.Allocation,
            "top_up" => CreditBlockUpdateResponseCreditBlockSource.TopUp,
            "commitment" => CreditBlockUpdateResponseCreditBlockSource.Commitment,
            "manual" => CreditBlockUpdateResponseCreditBlockSource.Manual,
            _ => (CreditBlockUpdateResponseCreditBlockSource)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockUpdateResponseCreditBlockSource value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockUpdateResponseCreditBlockSource.Allocation => "allocation",
                CreditBlockUpdateResponseCreditBlockSource.TopUp => "top_up",
                CreditBlockUpdateResponseCreditBlockSource.Commitment => "commitment",
                CreditBlockUpdateResponseCreditBlockSource.Manual => "manual",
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
        CreditBlockUpdateResponseFilter,
        CreditBlockUpdateResponseFilterFromRaw
    >)
)]
public sealed record class CreditBlockUpdateResponseFilter : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<string, CreditBlockUpdateResponseFilterField> Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditBlockUpdateResponseFilterField>
            >("field");
        }
        init { this._rawData.Set("field", value); }
    }

    /// <summary>
    /// Should prices that match the filter be included or excluded.
    /// </summary>
    public required ApiEnum<string, CreditBlockUpdateResponseFilterOperator> Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditBlockUpdateResponseFilterOperator>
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

    public CreditBlockUpdateResponseFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBlockUpdateResponseFilter(
        CreditBlockUpdateResponseFilter creditBlockUpdateResponseFilter
    )
        : base(creditBlockUpdateResponseFilter) { }
#pragma warning restore CS8618

    public CreditBlockUpdateResponseFilter(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBlockUpdateResponseFilter(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBlockUpdateResponseFilterFromRaw.FromRawUnchecked"/>
    public static CreditBlockUpdateResponseFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditBlockUpdateResponseFilterFromRaw : IFromRawJson<CreditBlockUpdateResponseFilter>
{
    /// <inheritdoc/>
    public CreditBlockUpdateResponseFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditBlockUpdateResponseFilter.FromRawUnchecked(rawData);
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(typeof(CreditBlockUpdateResponseFilterFieldConverter))]
public enum CreditBlockUpdateResponseFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class CreditBlockUpdateResponseFilterFieldConverter
    : JsonConverter<CreditBlockUpdateResponseFilterField>
{
    public override CreditBlockUpdateResponseFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" => CreditBlockUpdateResponseFilterField.PriceID,
            "item_id" => CreditBlockUpdateResponseFilterField.ItemID,
            "price_type" => CreditBlockUpdateResponseFilterField.PriceType,
            "currency" => CreditBlockUpdateResponseFilterField.Currency,
            "pricing_unit_id" => CreditBlockUpdateResponseFilterField.PricingUnitID,
            _ => (CreditBlockUpdateResponseFilterField)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockUpdateResponseFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockUpdateResponseFilterField.PriceID => "price_id",
                CreditBlockUpdateResponseFilterField.ItemID => "item_id",
                CreditBlockUpdateResponseFilterField.PriceType => "price_type",
                CreditBlockUpdateResponseFilterField.Currency => "currency",
                CreditBlockUpdateResponseFilterField.PricingUnitID => "pricing_unit_id",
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
[JsonConverter(typeof(CreditBlockUpdateResponseFilterOperatorConverter))]
public enum CreditBlockUpdateResponseFilterOperator
{
    Includes,
    Excludes,
}

sealed class CreditBlockUpdateResponseFilterOperatorConverter
    : JsonConverter<CreditBlockUpdateResponseFilterOperator>
{
    public override CreditBlockUpdateResponseFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" => CreditBlockUpdateResponseFilterOperator.Includes,
            "excludes" => CreditBlockUpdateResponseFilterOperator.Excludes,
            _ => (CreditBlockUpdateResponseFilterOperator)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockUpdateResponseFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockUpdateResponseFilterOperator.Includes => "includes",
                CreditBlockUpdateResponseFilterOperator.Excludes => "excludes",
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
[JsonConverter(typeof(CreditBlockUpdateResponseStatusConverter))]
public enum CreditBlockUpdateResponseStatus
{
    Active,
    PendingPayment,
    Deleted,
}

sealed class CreditBlockUpdateResponseStatusConverter
    : JsonConverter<CreditBlockUpdateResponseStatus>
{
    public override CreditBlockUpdateResponseStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => CreditBlockUpdateResponseStatus.Active,
            "pending_payment" => CreditBlockUpdateResponseStatus.PendingPayment,
            "deleted" => CreditBlockUpdateResponseStatus.Deleted,
            _ => (CreditBlockUpdateResponseStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockUpdateResponseStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockUpdateResponseStatus.Active => "active",
                CreditBlockUpdateResponseStatus.PendingPayment => "pending_payment",
                CreditBlockUpdateResponseStatus.Deleted => "deleted",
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
        CreditBlockUpdateResponseCreditAllocation,
        CreditBlockUpdateResponseCreditAllocationFromRaw
    >)
)]
public sealed record class CreditBlockUpdateResponseCreditAllocation : JsonModel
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

    public IReadOnlyList<CreditBlockUpdateResponseCreditAllocationFilter>? Filters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CreditBlockUpdateResponseCreditAllocationFilter>
            >("filters");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<CreditBlockUpdateResponseCreditAllocationFilter>?>(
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

    public CreditBlockUpdateResponseCreditAllocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBlockUpdateResponseCreditAllocation(
        CreditBlockUpdateResponseCreditAllocation creditBlockUpdateResponseCreditAllocation
    )
        : base(creditBlockUpdateResponseCreditAllocation) { }
#pragma warning restore CS8618

    public CreditBlockUpdateResponseCreditAllocation(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBlockUpdateResponseCreditAllocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBlockUpdateResponseCreditAllocationFromRaw.FromRawUnchecked"/>
    public static CreditBlockUpdateResponseCreditAllocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditBlockUpdateResponseCreditAllocationFromRaw
    : IFromRawJson<CreditBlockUpdateResponseCreditAllocation>
{
    /// <inheritdoc/>
    public CreditBlockUpdateResponseCreditAllocation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditBlockUpdateResponseCreditAllocation.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CreditBlockUpdateResponseCreditAllocationFilter,
        CreditBlockUpdateResponseCreditAllocationFilterFromRaw
    >)
)]
public sealed record class CreditBlockUpdateResponseCreditAllocationFilter : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterField> Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterField>
            >("field");
        }
        init { this._rawData.Set("field", value); }
    }

    /// <summary>
    /// Should prices that match the filter be included or excluded.
    /// </summary>
    public required ApiEnum<
        string,
        CreditBlockUpdateResponseCreditAllocationFilterOperator
    > Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterOperator>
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

    public CreditBlockUpdateResponseCreditAllocationFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBlockUpdateResponseCreditAllocationFilter(
        CreditBlockUpdateResponseCreditAllocationFilter creditBlockUpdateResponseCreditAllocationFilter
    )
        : base(creditBlockUpdateResponseCreditAllocationFilter) { }
#pragma warning restore CS8618

    public CreditBlockUpdateResponseCreditAllocationFilter(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBlockUpdateResponseCreditAllocationFilter(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBlockUpdateResponseCreditAllocationFilterFromRaw.FromRawUnchecked"/>
    public static CreditBlockUpdateResponseCreditAllocationFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditBlockUpdateResponseCreditAllocationFilterFromRaw
    : IFromRawJson<CreditBlockUpdateResponseCreditAllocationFilter>
{
    /// <inheritdoc/>
    public CreditBlockUpdateResponseCreditAllocationFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditBlockUpdateResponseCreditAllocationFilter.FromRawUnchecked(rawData);
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(typeof(CreditBlockUpdateResponseCreditAllocationFilterFieldConverter))]
public enum CreditBlockUpdateResponseCreditAllocationFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class CreditBlockUpdateResponseCreditAllocationFilterFieldConverter
    : JsonConverter<CreditBlockUpdateResponseCreditAllocationFilterField>
{
    public override CreditBlockUpdateResponseCreditAllocationFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" => CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
            "item_id" => CreditBlockUpdateResponseCreditAllocationFilterField.ItemID,
            "price_type" => CreditBlockUpdateResponseCreditAllocationFilterField.PriceType,
            "currency" => CreditBlockUpdateResponseCreditAllocationFilterField.Currency,
            "pricing_unit_id" => CreditBlockUpdateResponseCreditAllocationFilterField.PricingUnitID,
            _ => (CreditBlockUpdateResponseCreditAllocationFilterField)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockUpdateResponseCreditAllocationFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockUpdateResponseCreditAllocationFilterField.PriceID => "price_id",
                CreditBlockUpdateResponseCreditAllocationFilterField.ItemID => "item_id",
                CreditBlockUpdateResponseCreditAllocationFilterField.PriceType => "price_type",
                CreditBlockUpdateResponseCreditAllocationFilterField.Currency => "currency",
                CreditBlockUpdateResponseCreditAllocationFilterField.PricingUnitID =>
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
[JsonConverter(typeof(CreditBlockUpdateResponseCreditAllocationFilterOperatorConverter))]
public enum CreditBlockUpdateResponseCreditAllocationFilterOperator
{
    Includes,
    Excludes,
}

sealed class CreditBlockUpdateResponseCreditAllocationFilterOperatorConverter
    : JsonConverter<CreditBlockUpdateResponseCreditAllocationFilterOperator>
{
    public override CreditBlockUpdateResponseCreditAllocationFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" => CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
            "excludes" => CreditBlockUpdateResponseCreditAllocationFilterOperator.Excludes,
            _ => (CreditBlockUpdateResponseCreditAllocationFilterOperator)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditBlockUpdateResponseCreditAllocationFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes => "includes",
                CreditBlockUpdateResponseCreditAllocationFilterOperator.Excludes => "excludes",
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
        CreditBlockUpdateResponseCreditCommitment,
        CreditBlockUpdateResponseCreditCommitmentFromRaw
    >)
)]
public sealed record class CreditBlockUpdateResponseCreditCommitment : JsonModel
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

    public CreditBlockUpdateResponseCreditCommitment() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBlockUpdateResponseCreditCommitment(
        CreditBlockUpdateResponseCreditCommitment creditBlockUpdateResponseCreditCommitment
    )
        : base(creditBlockUpdateResponseCreditCommitment) { }
#pragma warning restore CS8618

    public CreditBlockUpdateResponseCreditCommitment(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBlockUpdateResponseCreditCommitment(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBlockUpdateResponseCreditCommitmentFromRaw.FromRawUnchecked"/>
    public static CreditBlockUpdateResponseCreditCommitment FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CreditBlockUpdateResponseCreditCommitment(string id)
        : this()
    {
        this.ID = id;
    }
}

class CreditBlockUpdateResponseCreditCommitmentFromRaw
    : IFromRawJson<CreditBlockUpdateResponseCreditCommitment>
{
    /// <inheritdoc/>
    public CreditBlockUpdateResponseCreditCommitment FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditBlockUpdateResponseCreditCommitment.FromRawUnchecked(rawData);
}
