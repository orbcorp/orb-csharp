using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Items;
using System = System;

namespace Orb.Models.Metrics;

/// <summary>
/// The Metric resource represents a calculation of a quantity based on events. Metrics
/// are defined by the query that transforms raw usage events into meaningful values
/// for your customers.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BillableMetric, BillableMetricFromRaw>))]
public sealed record class BillableMetric : JsonModel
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

    public required string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// The Item resource represents a sellable product or good. Items are associated
    /// with all line items, billable metrics, and prices and are used for defining
    /// external sync behavior for invoices and tax calculation purposes.
    /// </summary>
    public required Item Item
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Item>("item");
        }
        init { this._rawData.Set("item", value); }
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
    /// The SQL definition of the metric. For metrics defined via configuration rather
    /// than SQL, this is a derived SQL representation.
    /// </summary>
    public required string Sql
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("sql");
        }
        init { this._rawData.Set("sql", value); }
    }

    public required ApiEnum<string, BillableMetricStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BillableMetricStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? ParameterDefinitions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<FrozenDictionary<string, JsonElement>>
            >("parameter_definitions");
        }
        init
        {
            this._rawData.Set<ImmutableArray<FrozenDictionary<string, JsonElement>>?>(
                "parameter_definitions",
                value == null
                    ? null
                    : ImmutableArray.ToImmutableArray(
                        Enumerable.Select(
                            value,
                            (item) => FrozenDictionary.ToFrozenDictionary(item)
                        )
                    )
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Description;
        this.Item.Validate();
        _ = this.Metadata;
        _ = this.Name;
        _ = this.Sql;
        this.Status.Validate();
        _ = this.ParameterDefinitions;
    }

    public BillableMetric() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillableMetric(BillableMetric billableMetric)
        : base(billableMetric) { }
#pragma warning restore CS8618

    public BillableMetric(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillableMetric(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillableMetricFromRaw.FromRawUnchecked"/>
    public static BillableMetric FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillableMetricFromRaw : IFromRawJson<BillableMetric>
{
    /// <inheritdoc/>
    public BillableMetric FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BillableMetric.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(BillableMetricStatusConverter))]
public enum BillableMetricStatus
{
    Active,
    Draft,
    Archived,
}

sealed class BillableMetricStatusConverter : JsonConverter<BillableMetricStatus>
{
    public override BillableMetricStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => BillableMetricStatus.Active,
            "draft" => BillableMetricStatus.Draft,
            "archived" => BillableMetricStatus.Archived,
            _ => (BillableMetricStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BillableMetricStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BillableMetricStatus.Active => "active",
                BillableMetricStatus.Draft => "draft",
                BillableMetricStatus.Archived => "archived",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
