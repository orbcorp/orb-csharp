using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Subscriptions = Orb.Models.Subscriptions;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a subscription's cost exceeds a pre-configured amount threshold.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionCostExceededWebhookEvent,
        SubscriptionCostExceededWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionCostExceededWebhookEvent : JsonModel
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
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<string, SubscriptionCostExceededWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionCostExceededWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SubscriptionCostExceededWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionCostExceededWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// A [subscription](/core-concepts#subscription) represents the purchase of
    /// a plan by a customer.
    ///
    /// <para>By default, subscriptions begin on the day that they're created and
    /// renew automatically for each billing cycle at the cadence that's configured
    /// in the plan definition.</para>
    ///
    /// <para>Subscriptions also default to **beginning of month alignment**, which
    /// means the first invoice issued for the subscription will have pro-rated charges
    /// between the `start_date` and the first of the following month. Subsequent
    /// billing periods will always start and end on a month boundary (e.g. subsequent
    /// month starts for monthly billing).</para>
    ///
    /// <para>Depending on the plan configuration, any _flat_ recurring fees will
    /// be billed either at the beginning (in-advance) or end (in-arrears) of each
    /// billing cycle. Plans default to **in-advance billing**. Usage-based fees are
    /// billed in arrears as usage is accumulated. In the normal course of events,
    /// you can expect an invoice to contain usage-based charges for the previous
    /// period, and a recurring fee for the following period.</para>
    /// </summary>
    public required Subscriptions::Subscription Subscription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Subscriptions::Subscription>("subscription");
        }
        init { this._rawData.Set("subscription", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, SubscriptionCostExceededWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionCostExceededWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Subscription.Validate();
        this.Type.Validate();
    }

    public SubscriptionCostExceededWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEvent(
        SubscriptionCostExceededWebhookEvent subscriptionCostExceededWebhookEvent
    )
        : base(subscriptionCostExceededWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionCostExceededWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCostExceededWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCostExceededWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionCostExceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionCostExceededWebhookEventFromRaw
    : IFromRawJson<SubscriptionCostExceededWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionCostExceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionCostExceededWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionCostExceededWebhookEventPayloadStyleConverter))]
public enum SubscriptionCostExceededWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionCostExceededWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionCostExceededWebhookEventPayloadStyle>
{
    public override SubscriptionCostExceededWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionCostExceededWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionCostExceededWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionCostExceededWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionCostExceededWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionCostExceededWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionCostExceededWebhookEventPayloadStyle.Standard => "standard",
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
        SubscriptionCostExceededWebhookEventProperties,
        SubscriptionCostExceededWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionCostExceededWebhookEventProperties : JsonModel
{
    /// <summary>
    /// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending,
    /// usage, or credit balance and trigger webhooks when a threshold is exceeded.
    ///
    /// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
    /// </summary>
    public required SubscriptionCostExceededWebhookEventPropertiesAlertConfiguration AlertConfiguration
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionCostExceededWebhookEventPropertiesAlertConfiguration>(
                "alert_configuration"
            );
        }
        init { this._rawData.Set("alert_configuration", value); }
    }

    public required string? AmountThreshold
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("amount_threshold");
        }
        init { this._rawData.Set("amount_threshold", value); }
    }

    public required string? EvaluatedAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("evaluated_amount");
        }
        init { this._rawData.Set("evaluated_amount", value); }
    }

    public required System::DateTimeOffset TimeframeEnd
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("timeframe_end");
        }
        init { this._rawData.Set("timeframe_end", value); }
    }

    public required System::DateTimeOffset TimeframeStart
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("timeframe_start");
        }
        init { this._rawData.Set("timeframe_start", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.AlertConfiguration.Validate();
        _ = this.AmountThreshold;
        _ = this.EvaluatedAmount;
        _ = this.TimeframeEnd;
        _ = this.TimeframeStart;
    }

    public SubscriptionCostExceededWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventProperties(
        SubscriptionCostExceededWebhookEventProperties subscriptionCostExceededWebhookEventProperties
    )
        : base(subscriptionCostExceededWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionCostExceededWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCostExceededWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCostExceededWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionCostExceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionCostExceededWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionCostExceededWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionCostExceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionCostExceededWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending, usage,
/// or credit balance and trigger webhooks when a threshold is exceeded.
///
/// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionCostExceededWebhookEventPropertiesAlertConfiguration,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationFromRaw
    >)
)]
public sealed record class SubscriptionCostExceededWebhookEventPropertiesAlertConfiguration
    : JsonModel
{
    /// <summary>
    /// Also referred to as alert_id in this documentation.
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
    /// The creation time of the resource in Orb.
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
    /// The name of the currency the credit balance or invoice cost is denominated in.
    /// </summary>
    public required string? Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// The customer the alert applies to.
    /// </summary>
    public required CustomerMinified? Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CustomerMinified>("customer");
        }
        init { this._rawData.Set("customer", value); }
    }

    /// <summary>
    /// Whether the alert is enabled or disabled.
    /// </summary>
    public required bool Enabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("enabled");
        }
        init { this._rawData.Set("enabled", value); }
    }

    /// <summary>
    /// The metric the alert applies to.
    /// </summary>
    public required SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric? Metric
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric>(
                "metric"
            );
        }
        init { this._rawData.Set("metric", value); }
    }

    /// <summary>
    /// The plan the alert applies to.
    /// </summary>
    public required SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan? Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan>(
                "plan"
            );
        }
        init { this._rawData.Set("plan", value); }
    }

    /// <summary>
    /// The subscription the alert applies to.
    /// </summary>
    public required SubscriptionMinified? Subscription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionMinified>("subscription");
        }
        init { this._rawData.Set("subscription", value); }
    }

    /// <summary>
    /// The thresholds that define the conditions under which the alert will be triggered.
    /// </summary>
    public required IReadOnlyList<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold>? Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold>
            >("thresholds");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold>?>(
                "thresholds",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The type of alert. This must be a valid alert type.
    /// </summary>
    public required ApiEnum<
        string,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType
    > Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType
                >
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The current status of the alert. This field is only present for credit balance alerts.
    /// </summary>
    public IReadOnlyList<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>? BalanceAlertStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>
            >("balance_alert_status");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>?>(
                "balance_alert_status",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The property keys to group cost alerts by. Only present for cost alerts with
    /// grouping enabled.
    /// </summary>
    public IReadOnlyList<string>? GroupingKeys
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("grouping_keys");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "grouping_keys",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Minified license type for alert serialization.
    /// </summary>
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType? LicenseType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType>(
                "license_type"
            );
        }
        init { this._rawData.Set("license_type", value); }
    }

    /// <summary>
    /// Filters scoping which prices are included in spend and grouped cost alert
    /// evaluation. Alerts use the price_id, item_id, and price_type fields only;
    /// the alert's pricing unit is reported by currency.
    /// </summary>
    public IReadOnlyList<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter>? PriceFilters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter>
            >("price_filters");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter>?>(
                "price_filters",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Per-group threshold overrides. Each override maps a specific combination of
    /// grouping_keys values to a replacement threshold list. Only present for grouped
    /// cost alerts that have at least one override.
    /// </summary>
    public IReadOnlyList<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>? ThresholdOverrides
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>
            >("threshold_overrides");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>?>(
                "threshold_overrides",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.Currency;
        this.Customer?.Validate();
        _ = this.Enabled;
        this.Metric?.Validate();
        this.Plan?.Validate();
        this.Subscription?.Validate();
        foreach (var item in this.Thresholds ?? [])
        {
            item.Validate();
        }
        this.Type.Validate();
        foreach (var item in this.BalanceAlertStatus ?? [])
        {
            item.Validate();
        }
        _ = this.GroupingKeys;
        this.LicenseType?.Validate();
        foreach (var item in this.PriceFilters ?? [])
        {
            item.Validate();
        }
        foreach (var item in this.ThresholdOverrides ?? [])
        {
            item.Validate();
        }
    }

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfiguration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfiguration(
        SubscriptionCostExceededWebhookEventPropertiesAlertConfiguration subscriptionCostExceededWebhookEventPropertiesAlertConfiguration
    )
        : base(subscriptionCostExceededWebhookEventPropertiesAlertConfiguration) { }
#pragma warning restore CS8618

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfiguration(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCostExceededWebhookEventPropertiesAlertConfiguration(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationFromRaw.FromRawUnchecked"/>
    public static SubscriptionCostExceededWebhookEventPropertiesAlertConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationFromRaw
    : IFromRawJson<SubscriptionCostExceededWebhookEventPropertiesAlertConfiguration>
{
    /// <inheritdoc/>
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionCostExceededWebhookEventPropertiesAlertConfiguration.FromRawUnchecked(rawData);
}

/// <summary>
/// The metric the alert applies to.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetricFromRaw
    >)
)]
public sealed record class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
    }

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric(
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric subscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric
    )
        : base(subscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric) { }
#pragma warning restore CS8618

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetricFromRaw.FromRawUnchecked"/>
    public static SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric(string id)
        : this()
    {
        this.ID = id;
    }
}

class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetricFromRaw
    : IFromRawJson<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric>
{
    /// <inheritdoc/>
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationMetric.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The plan the alert applies to.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlanFromRaw
    >)
)]
public sealed record class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan
    : JsonModel
{
    public required string? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// An optional user-defined ID for this plan resource, used throughout the system
    /// as an alias for this Plan. Use this field to identify a plan by an existing
    /// identifier in your system.
    /// </summary>
    public required string? ExternalPlanID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("external_plan_id");
        }
        init { this._rawData.Set("external_plan_id", value); }
    }

    public required string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    public required string PlanVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("plan_version");
        }
        init { this._rawData.Set("plan_version", value); }
    }

    /// <summary>
    /// The id of the default billing entity of this plan.
    /// </summary>
    public string? BillingEntityID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("billing_entity_id");
        }
        init { this._rawData.Set("billing_entity_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.ExternalPlanID;
        _ = this.Name;
        _ = this.PlanVersion;
        _ = this.BillingEntityID;
    }

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan(
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan subscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan
    )
        : base(subscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan) { }
#pragma warning restore CS8618

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlanFromRaw.FromRawUnchecked"/>
    public static SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlanFromRaw
    : IFromRawJson<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan>
{
    /// <inheritdoc/>
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPlan.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdFromRaw
    >)
)]
public sealed record class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold
    : JsonModel
{
    /// <summary>
    /// The value at which an alert will fire. For credit balance alerts, the alert
    /// will fire at or below this value. For usage and cost alerts, the alert will
    /// fire at or above this value.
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
        _ = this.Value;
    }

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold(
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold subscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold
    )
        : base(subscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold) { }
#pragma warning restore CS8618

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdFromRaw.FromRawUnchecked"/>
    public static SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold(string value)
        : this()
    {
        this.Value = value;
    }
}

class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdFromRaw
    : IFromRawJson<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold>
{
    /// <inheritdoc/>
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThreshold.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The type of alert. This must be a valid alert type.
/// </summary>
[JsonConverter(
    typeof(SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationTypeConverter)
)]
public enum SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType
{
    CreditBalanceDepleted,
    CreditBalanceDropped,
    CreditBalanceRecovered,
    UsageExceeded,
    CostExceeded,
    SpendExceeded,
    LicenseBalanceThresholdReached,
}

sealed class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationTypeConverter
    : JsonConverter<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType>
{
    public override SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "credit_balance_depleted" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            "credit_balance_dropped" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped,
            "credit_balance_recovered" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered,
            "usage_exceeded" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.UsageExceeded,
            "cost_exceeded" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.CostExceeded,
            "spend_exceeded" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.SpendExceeded,
            "license_balance_threshold_reached" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached,
            _ => (SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted =>
                    "credit_balance_depleted",
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped =>
                    "credit_balance_dropped",
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered =>
                    "credit_balance_recovered",
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.UsageExceeded =>
                    "usage_exceeded",
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.CostExceeded =>
                    "cost_exceeded",
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.SpendExceeded =>
                    "spend_exceeded",
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached =>
                    "license_balance_threshold_reached",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Alert status is used to determine if an alert is currently in-alert or not.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw
    >)
)]
public sealed record class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
    : JsonModel
{
    /// <summary>
    /// Whether the alert is currently in-alert or not.
    /// </summary>
    public required bool InAlert
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("in_alert");
        }
        init { this._rawData.Set("in_alert", value); }
    }

    /// <summary>
    /// The value of the threshold that defines the alert status.
    /// </summary>
    public required string ThresholdValue
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("threshold_value");
        }
        init { this._rawData.Set("threshold_value", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.InAlert;
        _ = this.ThresholdValue;
    }

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus subscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
    )
        : base(subscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus)
    { }
#pragma warning restore CS8618

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw.FromRawUnchecked"/>
    public static SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw
    : IFromRawJson<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>
{
    /// <inheritdoc/>
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Minified license type for alert serialization.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw
    >)
)]
public sealed record class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
    }

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType(
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType subscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType
    )
        : base(subscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType) { }
#pragma warning restore CS8618

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw.FromRawUnchecked"/>
    public static SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType(string id)
        : this()
    {
        this.ID = id;
    }
}

class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw
    : IFromRawJson<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType>
{
    /// <inheritdoc/>
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationLicenseType.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw
    >)
)]
public sealed record class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter
    : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<
        string,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
    > Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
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
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
    > Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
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

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter(
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter subscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter
    )
        : base(subscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter) { }
#pragma warning restore CS8618

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw.FromRawUnchecked"/>
    public static SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw
    : IFromRawJson<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter>
{
    /// <inheritdoc/>
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(
    typeof(SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterFieldConverter)
)]
public enum SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterFieldConverter
    : JsonConverter<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField>
{
    public override SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
            "item_id" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID,
            "price_type" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType,
            "currency" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency,
            "pricing_unit_id" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID,
            _ => (SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField)(
                -1
            ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID =>
                    "price_id",
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID =>
                    "item_id",
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType =>
                    "price_type",
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency =>
                    "currency",
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID =>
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
    typeof(SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperatorConverter)
)]
public enum SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
{
    Includes,
    Excludes,
}

sealed class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperatorConverter
    : JsonConverter<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator>
{
    public override SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
            "excludes" =>
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes,
            _ =>
                (SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes =>
                    "includes",
                SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes =>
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
/// A per-group threshold override on a grouped cost alert.
///
/// <para>An empty `thresholds` list means the group is silenced (never fires). A
/// non-empty list fully replaces the default thresholds for that group.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw
    >)
)]
public sealed record class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
    : JsonModel
{
    /// <summary>
    /// The values identifying this group, ordered to match group_keys when set and
    /// the alert's grouping_keys otherwise.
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
    /// The thresholds applied to this group. An empty list means the group is silenced.
    /// </summary>
    public required IReadOnlyList<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
            >("thresholds");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
            >("thresholds", ImmutableArray.ToImmutableArray(value));
        }
    }

    /// <summary>
    /// The subset of the alert's grouping_keys this override binds. Null when the
    /// override targets one exact group across every grouping key.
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

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride(
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride subscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
    )
        : base(subscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride)
    { }
#pragma warning restore CS8618

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw.FromRawUnchecked"/>
    public static SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw
    : IFromRawJson<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>
{
    /// <inheritdoc/>
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold,
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw
    >)
)]
public sealed record class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
    : JsonModel
{
    /// <summary>
    /// The value at which an alert will fire. For credit balance alerts, the alert
    /// will fire at or below this value. For usage and cost alerts, the alert will
    /// fire at or above this value.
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
        _ = this.Value;
    }

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold subscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
    )
        : base(
            subscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
        ) { }
#pragma warning restore CS8618

    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw.FromRawUnchecked"/>
    public static SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        string value
    )
        : this()
    {
        this.Value = value;
    }
}

class SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw
    : IFromRawJson<SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
{
    /// <inheritdoc/>
    public SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionCostExceededWebhookEventTypeConverter))]
public enum SubscriptionCostExceededWebhookEventType
{
    SubscriptionCostExceeded,
}

sealed class SubscriptionCostExceededWebhookEventTypeConverter
    : JsonConverter<SubscriptionCostExceededWebhookEventType>
{
    public override SubscriptionCostExceededWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.cost_exceeded" =>
                SubscriptionCostExceededWebhookEventType.SubscriptionCostExceeded,
            _ => (SubscriptionCostExceededWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionCostExceededWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionCostExceededWebhookEventType.SubscriptionCostExceeded =>
                    "subscription.cost_exceeded",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
