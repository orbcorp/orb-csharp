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

namespace Orb.Models.Alerts;

/// <summary>
/// This endpoint is used to create alerts at the plan level. Plan level alerts are
/// automatically propagated to all subscriptions associated with the plan. These
/// alerts are scoped to a specific plan version; if no version is specified, the
/// active plan version is used.
///
/// <para>Plan level alerts can be of three types: `usage_exceeded`, `cost_exceeded`,
/// or `spend_exceeded`. A `usage_exceeded` alert is scoped to a particular metric
/// and is triggered when the usage of that metric exceeds predefined thresholds during
/// the current billing cycle. A `cost_exceeded` alert is triggered when the total
/// amount due during the current billing cycle surpasses predefined thresholds.
/// `cost_exceeded` alerts do not include burndown of pre-purchase credits. A `spend_exceeded`
/// alert is triggered when the rated spend (the pricing subtotal, before invoice-level
/// adjustments and credits) denominated in the alert's currency exceeds predefined
/// thresholds during the current billing cycle; `price_filters` can scope which prices
/// contribute. Each plan can have one `cost_exceeded` alert, one `usage_exceeded`
/// alert per metric that is a part of the plan, and up to 50 `spend_exceeded` alerts,
/// one per combination of currency and `price_filters`, so separate products can
/// each have their own spend alert.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class AlertCreateForPlanParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? PlanID { get; init; }

    /// <summary>
    /// The thresholds that define the values at which the alert will be triggered.
    /// </summary>
    public required IReadOnlyList<Threshold> Thresholds
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullStruct<ImmutableArray<Threshold>>("thresholds");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<Threshold>>(
                "thresholds",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The type of alert to create. This must be a valid alert type.
    /// </summary>
    public required ApiEnum<string, AlertCreateForPlanParamsType> Type
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<ApiEnum<string, AlertCreateForPlanParamsType>>(
                "type"
            );
        }
        init { this._rawBodyData.Set("type", value); }
    }

    /// <summary>
    /// The case sensitive currency or custom pricing unit the alert is denominated
    /// in. Required for spend_exceeded alerts and when grouping_keys is set.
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
    /// The property keys to group cost alerts by. Only applicable for cost_exceeded alerts.
    /// </summary>
    public IReadOnlyList<string>? GroupingKeys
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<string>>("grouping_keys");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<string>?>(
                "grouping_keys",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The metric to track usage for.
    /// </summary>
    public string? MetricID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("metric_id");
        }
        init { this._rawBodyData.Set("metric_id", value); }
    }

    /// <summary>
    /// The plan version to create alerts for. If not specified, the default will
    /// be the plan's active plan version.
    /// </summary>
    public long? PlanVersion
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<long>("plan_version");
        }
        init { this._rawBodyData.Set("plan_version", value); }
    }

    /// <summary>
    /// Filters to scope which prices are included in alert evaluation. Supports filtering
    /// by price_id, item_id, or price_type with includes/excludes operators. Only
    /// applicable to spend_exceeded alerts and to cost_exceeded alerts with grouping_keys set.
    /// </summary>
    public IReadOnlyList<AlertCreateForPlanParamsPriceFilter>? PriceFilters
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<
                ImmutableArray<AlertCreateForPlanParamsPriceFilter>
            >("price_filters");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<AlertCreateForPlanParamsPriceFilter>?>(
                "price_filters",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public AlertCreateForPlanParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AlertCreateForPlanParams(AlertCreateForPlanParams alertCreateForPlanParams)
        : base(alertCreateForPlanParams)
    {
        this.PlanID = alertCreateForPlanParams.PlanID;

        this._rawBodyData = new(alertCreateForPlanParams._rawBodyData);
    }
#pragma warning restore CS8618

    public AlertCreateForPlanParams(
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
    AlertCreateForPlanParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string planID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.PlanID = planID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static AlertCreateForPlanParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string planID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            planID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["PlanID"] = JsonSerializer.SerializeToElement(this.PlanID),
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

    public virtual bool Equals(AlertCreateForPlanParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.PlanID?.Equals(other.PlanID) ?? other.PlanID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/alerts/plan_id/{0}", ParamsBase.EscapePathParam(this.PlanID))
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
/// The type of alert to create. This must be a valid alert type.
/// </summary>
[JsonConverter(typeof(AlertCreateForPlanParamsTypeConverter))]
public enum AlertCreateForPlanParamsType
{
    UsageExceeded,
    CostExceeded,
    SpendExceeded,
}

sealed class AlertCreateForPlanParamsTypeConverter : JsonConverter<AlertCreateForPlanParamsType>
{
    public override AlertCreateForPlanParamsType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "usage_exceeded" => AlertCreateForPlanParamsType.UsageExceeded,
            "cost_exceeded" => AlertCreateForPlanParamsType.CostExceeded,
            "spend_exceeded" => AlertCreateForPlanParamsType.SpendExceeded,
            _ => (AlertCreateForPlanParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AlertCreateForPlanParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AlertCreateForPlanParamsType.UsageExceeded => "usage_exceeded",
                AlertCreateForPlanParamsType.CostExceeded => "cost_exceeded",
                AlertCreateForPlanParamsType.SpendExceeded => "spend_exceeded",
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
        AlertCreateForPlanParamsPriceFilter,
        AlertCreateForPlanParamsPriceFilterFromRaw
    >)
)]
public sealed record class AlertCreateForPlanParamsPriceFilter : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<string, AlertCreateForPlanParamsPriceFilterField> Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, AlertCreateForPlanParamsPriceFilterField>
            >("field");
        }
        init { this._rawData.Set("field", value); }
    }

    /// <summary>
    /// Should prices that match the filter be included or excluded.
    /// </summary>
    public required ApiEnum<string, AlertCreateForPlanParamsPriceFilterOperator> Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, AlertCreateForPlanParamsPriceFilterOperator>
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

    public AlertCreateForPlanParamsPriceFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AlertCreateForPlanParamsPriceFilter(
        AlertCreateForPlanParamsPriceFilter alertCreateForPlanParamsPriceFilter
    )
        : base(alertCreateForPlanParamsPriceFilter) { }
#pragma warning restore CS8618

    public AlertCreateForPlanParamsPriceFilter(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AlertCreateForPlanParamsPriceFilter(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AlertCreateForPlanParamsPriceFilterFromRaw.FromRawUnchecked"/>
    public static AlertCreateForPlanParamsPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AlertCreateForPlanParamsPriceFilterFromRaw : IFromRawJson<AlertCreateForPlanParamsPriceFilter>
{
    /// <inheritdoc/>
    public AlertCreateForPlanParamsPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => AlertCreateForPlanParamsPriceFilter.FromRawUnchecked(rawData);
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(typeof(AlertCreateForPlanParamsPriceFilterFieldConverter))]
public enum AlertCreateForPlanParamsPriceFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class AlertCreateForPlanParamsPriceFilterFieldConverter
    : JsonConverter<AlertCreateForPlanParamsPriceFilterField>
{
    public override AlertCreateForPlanParamsPriceFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" => AlertCreateForPlanParamsPriceFilterField.PriceID,
            "item_id" => AlertCreateForPlanParamsPriceFilterField.ItemID,
            "price_type" => AlertCreateForPlanParamsPriceFilterField.PriceType,
            "currency" => AlertCreateForPlanParamsPriceFilterField.Currency,
            "pricing_unit_id" => AlertCreateForPlanParamsPriceFilterField.PricingUnitID,
            _ => (AlertCreateForPlanParamsPriceFilterField)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AlertCreateForPlanParamsPriceFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AlertCreateForPlanParamsPriceFilterField.PriceID => "price_id",
                AlertCreateForPlanParamsPriceFilterField.ItemID => "item_id",
                AlertCreateForPlanParamsPriceFilterField.PriceType => "price_type",
                AlertCreateForPlanParamsPriceFilterField.Currency => "currency",
                AlertCreateForPlanParamsPriceFilterField.PricingUnitID => "pricing_unit_id",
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
[JsonConverter(typeof(AlertCreateForPlanParamsPriceFilterOperatorConverter))]
public enum AlertCreateForPlanParamsPriceFilterOperator
{
    Includes,
    Excludes,
}

sealed class AlertCreateForPlanParamsPriceFilterOperatorConverter
    : JsonConverter<AlertCreateForPlanParamsPriceFilterOperator>
{
    public override AlertCreateForPlanParamsPriceFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" => AlertCreateForPlanParamsPriceFilterOperator.Includes,
            "excludes" => AlertCreateForPlanParamsPriceFilterOperator.Excludes,
            _ => (AlertCreateForPlanParamsPriceFilterOperator)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AlertCreateForPlanParamsPriceFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AlertCreateForPlanParamsPriceFilterOperator.Includes => "includes",
                AlertCreateForPlanParamsPriceFilterOperator.Excludes => "excludes",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
