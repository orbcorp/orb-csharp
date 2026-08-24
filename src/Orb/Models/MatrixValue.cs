using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;

namespace Orb.Models;

/// <summary>
/// Configuration for a single matrix value
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MatrixValue, MatrixValueFromRaw>))]
public sealed record class MatrixValue : JsonModel
{
    /// <summary>
    /// One or two matrix keys to filter usage to this Matrix value by
    /// </summary>
    public required IReadOnlyList<string?> DimensionValues
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string?>>("dimension_values");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string?>>(
                "dimension_values",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Unit price for the specified dimension_values
    /// </summary>
    public required string UnitAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("unit_amount");
        }
        init { this._rawData.Set("unit_amount", value); }
    }

    /// <summary>
    /// Optional multiplier applied to rated quantity before unit_amount.
    /// </summary>
    [Obsolete("deprecated")]
    public double? ScalingFactor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("scaling_factor");
        }
        init { this._rawData.Set("scaling_factor", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.DimensionValues;
        _ = this.UnitAmount;
        _ = this.ScalingFactor;
    }

    public MatrixValue() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MatrixValue(MatrixValue matrixValue)
        : base(matrixValue) { }
#pragma warning restore CS8618

    public MatrixValue(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MatrixValue(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MatrixValueFromRaw.FromRawUnchecked"/>
    public static MatrixValue FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MatrixValueFromRaw : IFromRawJson<MatrixValue>
{
    /// <inheritdoc/>
    public MatrixValue FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MatrixValue.FromRawUnchecked(rawData);
}
