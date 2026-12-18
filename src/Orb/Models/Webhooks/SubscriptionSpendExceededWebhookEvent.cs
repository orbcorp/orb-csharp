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
/// Issued when a subscription's rated spend, before credits and adjustments, exceeds
/// a pre-configured amount threshold.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionSpendExceededWebhookEvent,
        SubscriptionSpendExceededWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionSpendExceededWebhookEvent : JsonModel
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
    public required ApiEnum<string, SubscriptionSpendExceededWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionSpendExceededWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SubscriptionSpendExceededWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionSpendExceededWebhookEventProperties>(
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
    public required ApiEnum<string, SubscriptionSpendExceededWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionSpendExceededWebhookEventType>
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

    public SubscriptionSpendExceededWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEvent(
        SubscriptionSpendExceededWebhookEvent subscriptionSpendExceededWebhookEvent
    )
        : base(subscriptionSpendExceededWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionSpendExceededWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionSpendExceededWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionSpendExceededWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionSpendExceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionSpendExceededWebhookEventFromRaw
    : IFromRawJson<SubscriptionSpendExceededWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionSpendExceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionSpendExceededWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionSpendExceededWebhookEventPayloadStyleConverter))]
public enum SubscriptionSpendExceededWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionSpendExceededWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionSpendExceededWebhookEventPayloadStyle>
{
    public override SubscriptionSpendExceededWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionSpendExceededWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionSpendExceededWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionSpendExceededWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionSpendExceededWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionSpendExceededWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionSpendExceededWebhookEventPayloadStyle.Standard => "standard",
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
        SubscriptionSpendExceededWebhookEventProperties,
        SubscriptionSpendExceededWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionSpendExceededWebhookEventProperties : JsonModel
{
    /// <summary>
    /// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending,
    /// usage, or credit balance and trigger webhooks when a threshold is exceeded.
    ///
    /// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
    /// </summary>
    public required SubscriptionSpendExceededWebhookEventPropertiesAlertConfiguration AlertConfiguration
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionSpendExceededWebhookEventPropertiesAlertConfiguration>(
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

    public SubscriptionSpendExceededWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventProperties(
        SubscriptionSpendExceededWebhookEventProperties subscriptionSpendExceededWebhookEventProperties
    )
        : base(subscriptionSpendExceededWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionSpendExceededWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionSpendExceededWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionSpendExceededWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionSpendExceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionSpendExceededWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionSpendExceededWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionSpendExceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionSpendExceededWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending, usage,
/// or credit balance and trigger webhooks when a threshold is exceeded.
///
/// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfiguration,
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationFromRaw
    >)
)]
public sealed record class SubscriptionSpendExceededWebhookEventPropertiesAlertConfiguration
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
    public required SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric? Metric
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric>(
                "metric"
            );
        }
        init { this._rawData.Set("metric", value); }
    }

    /// <summary>
    /// The plan the alert applies to.
    /// </summary>
    public required SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan? Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan>(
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
    public required IReadOnlyList<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold>? Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold>
            >("thresholds");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold>?>(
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
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType
    > Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType
                >
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The current status of the alert. This field is only present for credit balance alerts.
    /// </summary>
    public IReadOnlyList<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>? BalanceAlertStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>
            >("balance_alert_status");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>?>(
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
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType? LicenseType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType>(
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
    public IReadOnlyList<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter>? PriceFilters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter>
            >("price_filters");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter>?>(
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
    public IReadOnlyList<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>? ThresholdOverrides
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>
            >("threshold_overrides");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>?>(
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

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfiguration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfiguration(
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfiguration subscriptionSpendExceededWebhookEventPropertiesAlertConfiguration
    )
        : base(subscriptionSpendExceededWebhookEventPropertiesAlertConfiguration) { }
#pragma warning restore CS8618

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfiguration(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionSpendExceededWebhookEventPropertiesAlertConfiguration(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationFromRaw.FromRawUnchecked"/>
    public static SubscriptionSpendExceededWebhookEventPropertiesAlertConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationFromRaw
    : IFromRawJson<SubscriptionSpendExceededWebhookEventPropertiesAlertConfiguration>
{
    /// <inheritdoc/>
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfiguration.FromRawUnchecked(rawData);
}

/// <summary>
/// The metric the alert applies to.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric,
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetricFromRaw
    >)
)]
public sealed record class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric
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

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric(
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric
    )
        : base(subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric) { }
#pragma warning restore CS8618

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetricFromRaw.FromRawUnchecked"/>
    public static SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric(string id)
        : this()
    {
        this.ID = id;
    }
}

class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetricFromRaw
    : IFromRawJson<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric>
{
    /// <inheritdoc/>
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationMetric.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The plan the alert applies to.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan,
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlanFromRaw
    >)
)]
public sealed record class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan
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

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan(
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan
    )
        : base(subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan) { }
#pragma warning restore CS8618

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlanFromRaw.FromRawUnchecked"/>
    public static SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlanFromRaw
    : IFromRawJson<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan>
{
    /// <inheritdoc/>
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPlan.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold,
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdFromRaw
    >)
)]
public sealed record class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold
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

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold(
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold
    )
        : base(subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold) { }
#pragma warning restore CS8618

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdFromRaw.FromRawUnchecked"/>
    public static SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold(string value)
        : this()
    {
        this.Value = value;
    }
}

class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdFromRaw
    : IFromRawJson<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold>
{
    /// <inheritdoc/>
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThreshold.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The type of alert. This must be a valid alert type.
/// </summary>
[JsonConverter(
    typeof(SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationTypeConverter)
)]
public enum SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType
{
    CreditBalanceDepleted,
    CreditBalanceDropped,
    CreditBalanceRecovered,
    UsageExceeded,
    CostExceeded,
    SpendExceeded,
    LicenseBalanceThresholdReached,
}

sealed class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationTypeConverter
    : JsonConverter<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType>
{
    public override SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "credit_balance_depleted" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            "credit_balance_dropped" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped,
            "credit_balance_recovered" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered,
            "usage_exceeded" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.UsageExceeded,
            "cost_exceeded" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.CostExceeded,
            "spend_exceeded" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.SpendExceeded,
            "license_balance_threshold_reached" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached,
            _ => (SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted =>
                    "credit_balance_depleted",
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped =>
                    "credit_balance_dropped",
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered =>
                    "credit_balance_recovered",
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.UsageExceeded =>
                    "usage_exceeded",
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.CostExceeded =>
                    "cost_exceeded",
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.SpendExceeded =>
                    "spend_exceeded",
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached =>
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
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus,
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw
    >)
)]
public sealed record class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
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

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
    )
        : base(subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus)
    { }
#pragma warning restore CS8618

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw.FromRawUnchecked"/>
    public static SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw
    : IFromRawJson<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>
{
    /// <inheritdoc/>
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Minified license type for alert serialization.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType,
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw
    >)
)]
public sealed record class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType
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

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType(
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType
    )
        : base(subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType) { }
#pragma warning restore CS8618

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw.FromRawUnchecked"/>
    public static SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType(string id)
        : this()
    {
        this.ID = id;
    }
}

class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw
    : IFromRawJson<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType>
{
    /// <inheritdoc/>
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationLicenseType.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter,
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw
    >)
)]
public sealed record class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter
    : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<
        string,
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
    > Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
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
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
    > Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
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

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter(
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter
    )
        : base(subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter) { }
#pragma warning restore CS8618

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw.FromRawUnchecked"/>
    public static SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw
    : IFromRawJson<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter>
{
    /// <inheritdoc/>
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilter.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(
    typeof(SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterFieldConverter)
)]
public enum SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterFieldConverter
    : JsonConverter<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField>
{
    public override SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
            "item_id" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID,
            "price_type" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType,
            "currency" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency,
            "pricing_unit_id" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID,
            _ =>
                (SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID =>
                    "price_id",
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID =>
                    "item_id",
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType =>
                    "price_type",
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency =>
                    "currency",
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID =>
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
    typeof(SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperatorConverter)
)]
public enum SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
{
    Includes,
    Excludes,
}

sealed class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperatorConverter
    : JsonConverter<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator>
{
    public override SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
            "excludes" =>
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes,
            _ =>
                (SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes =>
                    "includes",
                SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes =>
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
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride,
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw
    >)
)]
public sealed record class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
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
    public required IReadOnlyList<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
            >("thresholds");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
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

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride(
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
    )
        : base(subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride)
    { }
#pragma warning restore CS8618

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw.FromRawUnchecked"/>
    public static SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw
    : IFromRawJson<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>
{
    /// <inheritdoc/>
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverride.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold,
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw
    >)
)]
public sealed record class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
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

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
    )
        : base(
            subscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
        ) { }
#pragma warning restore CS8618

    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw.FromRawUnchecked"/>
    public static SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        string value
    )
        : this()
    {
        this.Value = value;
    }
}

class SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw
    : IFromRawJson<SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
{
    /// <inheritdoc/>
    public SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionSpendExceededWebhookEventTypeConverter))]
public enum SubscriptionSpendExceededWebhookEventType
{
    SubscriptionSpendExceeded,
}

sealed class SubscriptionSpendExceededWebhookEventTypeConverter
    : JsonConverter<SubscriptionSpendExceededWebhookEventType>
{
    public override SubscriptionSpendExceededWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.spend_exceeded" =>
                SubscriptionSpendExceededWebhookEventType.SubscriptionSpendExceeded,
            _ => (SubscriptionSpendExceededWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionSpendExceededWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionSpendExceededWebhookEventType.SubscriptionSpendExceeded =>
                    "subscription.spend_exceeded",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
