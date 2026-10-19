using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models;

[JsonConverter(typeof(JsonModelConverter<TaxAmount, TaxAmountFromRaw>))]
public sealed record class TaxAmount : JsonModel
{
    /// <summary>
    /// The amount of additional tax incurred by this tax rate.
    /// </summary>
    public required string Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// The human-readable description of the applied tax rate.
    /// </summary>
    public required string TaxRateDescription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("tax_rate_description");
        }
        init { this._rawData.Set("tax_rate_description", value); }
    }

    /// <summary>
    /// The tax rate percentage, out of 100.
    /// </summary>
    public required string? TaxRatePercentage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("tax_rate_percentage");
        }
        init { this._rawData.Set("tax_rate_percentage", value); }
    }

    /// <summary>
    /// Why this tax was or was not charged, such as reverse_charge or customer_exempt.
    /// Null on tax calculated before reasons were recorded.
    /// </summary>
    public ApiEnum<string, TaxReason>? TaxReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, TaxReason>>("tax_reason");
        }
        init { this._rawData.Set("tax_reason", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Amount;
        _ = this.TaxRateDescription;
        _ = this.TaxRatePercentage;
        this.TaxReason?.Validate();
    }

    public TaxAmount() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TaxAmount(TaxAmount taxAmount)
        : base(taxAmount) { }
#pragma warning restore CS8618

    public TaxAmount(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TaxAmount(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TaxAmountFromRaw.FromRawUnchecked"/>
    public static TaxAmount FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TaxAmountFromRaw : IFromRawJson<TaxAmount>
{
    /// <inheritdoc/>
    public TaxAmount FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TaxAmount.FromRawUnchecked(rawData);
}

/// <summary>
/// Why this tax was or was not charged, such as reverse_charge or customer_exempt.
/// Null on tax calculated before reasons were recorded.
/// </summary>
[JsonConverter(typeof(TaxReasonConverter))]
public enum TaxReason
{
    Taxed,
    ReverseCharge,
    CustomerExempt,
    ProductExempt,
    NotRegistered,
    ZeroRated,
    NotTaxedOther,
}

sealed class TaxReasonConverter : JsonConverter<TaxReason>
{
    public override TaxReason Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "taxed" => TaxReason.Taxed,
            "reverse_charge" => TaxReason.ReverseCharge,
            "customer_exempt" => TaxReason.CustomerExempt,
            "product_exempt" => TaxReason.ProductExempt,
            "not_registered" => TaxReason.NotRegistered,
            "zero_rated" => TaxReason.ZeroRated,
            "not_taxed_other" => TaxReason.NotTaxedOther,
            _ => (TaxReason)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TaxReason value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TaxReason.Taxed => "taxed",
                TaxReason.ReverseCharge => "reverse_charge",
                TaxReason.CustomerExempt => "customer_exempt",
                TaxReason.ProductExempt => "product_exempt",
                TaxReason.NotRegistered => "not_registered",
                TaxReason.ZeroRated => "zero_rated",
                TaxReason.NotTaxedOther => "not_taxed_other",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
