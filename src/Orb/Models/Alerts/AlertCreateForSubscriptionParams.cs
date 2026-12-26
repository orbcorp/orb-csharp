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
/// This endpoint is used to create alerts at the subscription level.
///
/// <para>Subscription level alerts can be one of three types: `usage_exceeded`,
/// `cost_exceeded`, or `spend_exceeded`. A `usage_exceeded` alert is scoped to a
/// particular metric and is triggered when the usage of that metric exceeds predefined
/// thresholds during the current billing cycle. A `cost_exceeded` alert is triggered
/// when the total amount due during the current billing cycle surpasses predefined
/// thresholds. `cost_exceeded` alerts do not include burndown of pre-purchase credits.
/// A `spend_exceeded` alert is triggered when the rated spend (the pricing subtotal,
/// before invoice-level adjustments and credits) denominated in the alert's currency
/// exceeds predefined thresholds during the current billing cycle; `price_filters`
/// can scope which prices contribute. Each subscription can have one `cost_exceeded`
/// alert, one `usage_exceeded` alert per metric that is a part of the subscription,
/// and up to 50 `spend_exceeded` alerts, one per combination of currency and `price_filters`,
/// so separate products can each have their own spend alert.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class AlertCreateForSubscriptionParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? SubscriptionID { get; init; }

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
    public required ApiEnum<string, AlertCreateForSubscriptionParamsType> Type
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<
                ApiEnum<string, AlertCreateForSubscriptionParamsType>
            >("type");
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
    /// Filters to scope which prices are included in alert evaluation. Supports filtering
    /// by price_id, item_id, or price_type with includes/excludes operators. Only
    /// applicable to spend_exceeded alerts and to cost_exceeded alerts with grouping_keys set.
    /// </summary>
    public IReadOnlyList<AlertCreateForSubscriptionParamsPriceFilter>? PriceFilters
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<
                ImmutableArray<AlertCreateForSubscriptionParamsPriceFilter>
            >("price_filters");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<AlertCreateForSubscriptionParamsPriceFilter>?>(
                "price_filters",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Per-group threshold overrides. Each override maps a specific combination of
    /// grouping_keys values to a list of thresholds that fully replaces the default
    /// thresholds for that group. An empty thresholds list silences the group. Groups
    /// without an override use the default thresholds. Only applicable when grouping_keys
    /// is set.
    /// </summary>
    public IReadOnlyList<AlertCreateForSubscriptionParamsThresholdOverride>? ThresholdOverrides
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<
                ImmutableArray<AlertCreateForSubscriptionParamsThresholdOverride>
            >("threshold_overrides");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<AlertCreateForSubscriptionParamsThresholdOverride>?>(
                "threshold_overrides",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public AlertCreateForSubscriptionParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AlertCreateForSubscriptionParams(
        AlertCreateForSubscriptionParams alertCreateForSubscriptionParams
    )
        : base(alertCreateForSubscriptionParams)
    {
        this.SubscriptionID = alertCreateForSubscriptionParams.SubscriptionID;

        this._rawBodyData = new(alertCreateForSubscriptionParams._rawBodyData);
    }
#pragma warning restore CS8618

    public AlertCreateForSubscriptionParams(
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
    AlertCreateForSubscriptionParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string subscriptionID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.SubscriptionID = subscriptionID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static AlertCreateForSubscriptionParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string subscriptionID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            subscriptionID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["SubscriptionID"] = JsonSerializer.SerializeToElement(this.SubscriptionID),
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

    public virtual bool Equals(AlertCreateForSubscriptionParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.SubscriptionID?.Equals(other.SubscriptionID) ?? other.SubscriptionID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/alerts/subscription_id/{0}",
                    ParamsBase.EscapePathParam(this.SubscriptionID)
                )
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
[JsonConverter(typeof(AlertCreateForSubscriptionParamsTypeConverter))]
public enum AlertCreateForSubscriptionParamsType
{
    UsageExceeded,
    CostExceeded,
    SpendExceeded,
}

sealed class AlertCreateForSubscriptionParamsTypeConverter
    : JsonConverter<AlertCreateForSubscriptionParamsType>
{
    public override AlertCreateForSubscriptionParamsType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "usage_exceeded" => AlertCreateForSubscriptionParamsType.UsageExceeded,
            "cost_exceeded" => AlertCreateForSubscriptionParamsType.CostExceeded,
            "spend_exceeded" => AlertCreateForSubscriptionParamsType.SpendExceeded,
            _ => (AlertCreateForSubscriptionParamsType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AlertCreateForSubscriptionParamsType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AlertCreateForSubscriptionParamsType.UsageExceeded => "usage_exceeded",
                AlertCreateForSubscriptionParamsType.CostExceeded => "cost_exceeded",
                AlertCreateForSubscriptionParamsType.SpendExceeded => "spend_exceeded",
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
        AlertCreateForSubscriptionParamsPriceFilter,
        AlertCreateForSubscriptionParamsPriceFilterFromRaw
    >)
)]
public sealed record class AlertCreateForSubscriptionParamsPriceFilter : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<string, AlertCreateForSubscriptionParamsPriceFilterField> Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, AlertCreateForSubscriptionParamsPriceFilterField>
            >("field");
        }
        init { this._rawData.Set("field", value); }
    }

    /// <summary>
    /// Should prices that match the filter be included or excluded.
    /// </summary>
    public required ApiEnum<string, AlertCreateForSubscriptionParamsPriceFilterOperator> Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, AlertCreateForSubscriptionParamsPriceFilterOperator>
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

    public AlertCreateForSubscriptionParamsPriceFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AlertCreateForSubscriptionParamsPriceFilter(
        AlertCreateForSubscriptionParamsPriceFilter alertCreateForSubscriptionParamsPriceFilter
    )
        : base(alertCreateForSubscriptionParamsPriceFilter) { }
#pragma warning restore CS8618

    public AlertCreateForSubscriptionParamsPriceFilter(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AlertCreateForSubscriptionParamsPriceFilter(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AlertCreateForSubscriptionParamsPriceFilterFromRaw.FromRawUnchecked"/>
    public static AlertCreateForSubscriptionParamsPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AlertCreateForSubscriptionParamsPriceFilterFromRaw
    : IFromRawJson<AlertCreateForSubscriptionParamsPriceFilter>
{
    /// <inheritdoc/>
    public AlertCreateForSubscriptionParamsPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => AlertCreateForSubscriptionParamsPriceFilter.FromRawUnchecked(rawData);
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(typeof(AlertCreateForSubscriptionParamsPriceFilterFieldConverter))]
public enum AlertCreateForSubscriptionParamsPriceFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class AlertCreateForSubscriptionParamsPriceFilterFieldConverter
    : JsonConverter<AlertCreateForSubscriptionParamsPriceFilterField>
{
    public override AlertCreateForSubscriptionParamsPriceFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" => AlertCreateForSubscriptionParamsPriceFilterField.PriceID,
            "item_id" => AlertCreateForSubscriptionParamsPriceFilterField.ItemID,
            "price_type" => AlertCreateForSubscriptionParamsPriceFilterField.PriceType,
            "currency" => AlertCreateForSubscriptionParamsPriceFilterField.Currency,
            "pricing_unit_id" => AlertCreateForSubscriptionParamsPriceFilterField.PricingUnitID,
            _ => (AlertCreateForSubscriptionParamsPriceFilterField)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AlertCreateForSubscriptionParamsPriceFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AlertCreateForSubscriptionParamsPriceFilterField.PriceID => "price_id",
                AlertCreateForSubscriptionParamsPriceFilterField.ItemID => "item_id",
                AlertCreateForSubscriptionParamsPriceFilterField.PriceType => "price_type",
                AlertCreateForSubscriptionParamsPriceFilterField.Currency => "currency",
                AlertCreateForSubscriptionParamsPriceFilterField.PricingUnitID => "pricing_unit_id",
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
[JsonConverter(typeof(AlertCreateForSubscriptionParamsPriceFilterOperatorConverter))]
public enum AlertCreateForSubscriptionParamsPriceFilterOperator
{
    Includes,
    Excludes,
}

sealed class AlertCreateForSubscriptionParamsPriceFilterOperatorConverter
    : JsonConverter<AlertCreateForSubscriptionParamsPriceFilterOperator>
{
    public override AlertCreateForSubscriptionParamsPriceFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" => AlertCreateForSubscriptionParamsPriceFilterOperator.Includes,
            "excludes" => AlertCreateForSubscriptionParamsPriceFilterOperator.Excludes,
            _ => (AlertCreateForSubscriptionParamsPriceFilterOperator)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AlertCreateForSubscriptionParamsPriceFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AlertCreateForSubscriptionParamsPriceFilterOperator.Includes => "includes",
                AlertCreateForSubscriptionParamsPriceFilterOperator.Excludes => "excludes",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Per-group threshold override on a grouped cost alert.
///
/// <para>- An empty `thresholds` list silences alerts for this group (never fires).
/// - A non-empty list fully replaces the default thresholds for this group.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        AlertCreateForSubscriptionParamsThresholdOverride,
        AlertCreateForSubscriptionParamsThresholdOverrideFromRaw
    >)
)]
public sealed record class AlertCreateForSubscriptionParamsThresholdOverride : JsonModel
{
    /// <summary>
    /// The values of the grouping keys that identify this group. The list length
    /// must match group_keys when it is set, and the alert's grouping_keys otherwise,
    /// with values in the same order as whichever applies.
    /// </summary>
    public required IReadOnlyList<string> GroupValues
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("group_values");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "group_values",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The thresholds to apply to this group. An empty list silences alerts for this
    /// group. A non-empty list fully replaces the default thresholds for this group.
    /// </summary>
    public required IReadOnlyList<Threshold> Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Threshold>>("thresholds");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Threshold>>(
                "thresholds",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The subset of the alert's grouping_keys that this override binds. Any grouping
    /// key not named is unconstrained, so the override applies to every group matching
    /// the named values. When omitted, group_values must cover every grouping key
    /// in order.
    /// </summary>
    public IReadOnlyList<string>? GroupKeys
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("group_keys");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "group_keys",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.GroupValues;
        foreach (var item in this.Thresholds)
        {
            item.Validate();
        }
        _ = this.GroupKeys;
    }

    public AlertCreateForSubscriptionParamsThresholdOverride() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AlertCreateForSubscriptionParamsThresholdOverride(
        AlertCreateForSubscriptionParamsThresholdOverride alertCreateForSubscriptionParamsThresholdOverride
    )
        : base(alertCreateForSubscriptionParamsThresholdOverride) { }
#pragma warning restore CS8618

    public AlertCreateForSubscriptionParamsThresholdOverride(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AlertCreateForSubscriptionParamsThresholdOverride(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AlertCreateForSubscriptionParamsThresholdOverrideFromRaw.FromRawUnchecked"/>
    public static AlertCreateForSubscriptionParamsThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AlertCreateForSubscriptionParamsThresholdOverrideFromRaw
    : IFromRawJson<AlertCreateForSubscriptionParamsThresholdOverride>
{
    /// <inheritdoc/>
    public AlertCreateForSubscriptionParamsThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => AlertCreateForSubscriptionParamsThresholdOverride.FromRawUnchecked(rawData);
}
