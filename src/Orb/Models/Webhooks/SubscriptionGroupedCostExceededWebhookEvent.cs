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
/// Issued when grouped subscription costs exceed a pre-configured amount threshold.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionGroupedCostExceededWebhookEvent,
        SubscriptionGroupedCostExceededWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionGroupedCostExceededWebhookEvent : JsonModel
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
    public required ApiEnum<
        string,
        SubscriptionGroupedCostExceededWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    /// <summary>
    /// Every group that crossed a threshold for one alert, batched into a single message.
    /// </summary>
    public required SubscriptionGroupedCostExceededWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionGroupedCostExceededWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The subscription in a license or grouped cost webhook payload: its status,
    /// dates, plan and customer.
    /// </summary>
    public required SubscriptionGroupedCostExceededWebhookEventSubscription Subscription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionGroupedCostExceededWebhookEventSubscription>(
                "subscription"
            );
        }
        init { this._rawData.Set("subscription", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventType>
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

    public SubscriptionGroupedCostExceededWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEvent(
        SubscriptionGroupedCostExceededWebhookEvent subscriptionGroupedCostExceededWebhookEvent
    )
        : base(subscriptionGroupedCostExceededWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionGroupedCostExceededWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionGroupedCostExceededWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionGroupedCostExceededWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionGroupedCostExceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionGroupedCostExceededWebhookEventFromRaw
    : IFromRawJson<SubscriptionGroupedCostExceededWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionGroupedCostExceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionGroupedCostExceededWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionGroupedCostExceededWebhookEventPayloadStyleConverter))]
public enum SubscriptionGroupedCostExceededWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionGroupedCostExceededWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionGroupedCostExceededWebhookEventPayloadStyle>
{
    public override SubscriptionGroupedCostExceededWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionGroupedCostExceededWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionGroupedCostExceededWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Standard => "standard",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Every group that crossed a threshold for one alert, batched into a single message.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionGroupedCostExceededWebhookEventProperties,
        SubscriptionGroupedCostExceededWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionGroupedCostExceededWebhookEventProperties : JsonModel
{
    /// <summary>
    /// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending,
    /// usage, or credit balance and trigger webhooks when a threshold is exceeded.
    ///
    /// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
    /// </summary>
    public required SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration AlertConfiguration
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration>(
                "alert_configuration"
            );
        }
        init { this._rawData.Set("alert_configuration", value); }
    }

    public required IReadOnlyList<string> GroupingKeys
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("grouping_keys");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "grouping_keys",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required IReadOnlyList<Group> Groups
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Group>>("groups");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Group>>(
                "groups",
                ImmutableArray.ToImmutableArray(value)
            );
        }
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
        _ = this.GroupingKeys;
        foreach (var item in this.Groups)
        {
            item.Validate();
        }
        _ = this.TimeframeEnd;
        _ = this.TimeframeStart;
    }

    public SubscriptionGroupedCostExceededWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventProperties(
        SubscriptionGroupedCostExceededWebhookEventProperties subscriptionGroupedCostExceededWebhookEventProperties
    )
        : base(subscriptionGroupedCostExceededWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionGroupedCostExceededWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionGroupedCostExceededWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionGroupedCostExceededWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionGroupedCostExceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionGroupedCostExceededWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionGroupedCostExceededWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionGroupedCostExceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionGroupedCostExceededWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending, usage,
/// or credit balance and trigger webhooks when a threshold is exceeded.
///
/// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration,
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationFromRaw
    >)
)]
public sealed record class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration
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
    public required SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric? Metric
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric>(
                "metric"
            );
        }
        init { this._rawData.Set("metric", value); }
    }

    /// <summary>
    /// The plan the alert applies to.
    /// </summary>
    public required SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan? Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan>(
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
    public required IReadOnlyList<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold>? Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold>
            >("thresholds");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold>?>(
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
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType
    > Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType
                >
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The current status of the alert. This field is only present for credit balance alerts.
    /// </summary>
    public IReadOnlyList<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>? BalanceAlertStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>
            >("balance_alert_status");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>?>(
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
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType? LicenseType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType>(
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
    public IReadOnlyList<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter>? PriceFilters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter>
            >("price_filters");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter>?>(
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
    public IReadOnlyList<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>? ThresholdOverrides
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>
            >("threshold_overrides");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>?>(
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

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration
    )
        : base(subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration) { }
#pragma warning restore CS8618

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationFromRaw.FromRawUnchecked"/>
    public static SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationFromRaw
    : IFromRawJson<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration>
{
    /// <inheritdoc/>
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The metric the alert applies to.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric,
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetricFromRaw
    >)
)]
public sealed record class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric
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

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric
    )
        : base(subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric) { }
#pragma warning restore CS8618

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetricFromRaw.FromRawUnchecked"/>
    public static SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric(string id)
        : this()
    {
        this.ID = id;
    }
}

class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetricFromRaw
    : IFromRawJson<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric>
{
    /// <inheritdoc/>
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The plan the alert applies to.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan,
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlanFromRaw
    >)
)]
public sealed record class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan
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

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan
    )
        : base(subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan) { }
#pragma warning restore CS8618

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlanFromRaw.FromRawUnchecked"/>
    public static SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlanFromRaw
    : IFromRawJson<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan>
{
    /// <inheritdoc/>
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold,
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdFromRaw
    >)
)]
public sealed record class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold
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

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold
    )
        : base(subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold) { }
#pragma warning restore CS8618

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdFromRaw.FromRawUnchecked"/>
    public static SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold(
        string value
    )
        : this()
    {
        this.Value = value;
    }
}

class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdFromRaw
    : IFromRawJson<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold>
{
    /// <inheritdoc/>
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The type of alert. This must be a valid alert type.
/// </summary>
[JsonConverter(
    typeof(SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationTypeConverter)
)]
public enum SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType
{
    CreditBalanceDepleted,
    CreditBalanceDropped,
    CreditBalanceRecovered,
    UsageExceeded,
    CostExceeded,
    SpendExceeded,
    LicenseBalanceThresholdReached,
}

sealed class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationTypeConverter
    : JsonConverter<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType>
{
    public override SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "credit_balance_depleted" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            "credit_balance_dropped" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped,
            "credit_balance_recovered" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered,
            "usage_exceeded" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.UsageExceeded,
            "cost_exceeded" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CostExceeded,
            "spend_exceeded" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.SpendExceeded,
            "license_balance_threshold_reached" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached,
            _ => (SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted =>
                    "credit_balance_depleted",
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped =>
                    "credit_balance_dropped",
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered =>
                    "credit_balance_recovered",
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.UsageExceeded =>
                    "usage_exceeded",
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CostExceeded =>
                    "cost_exceeded",
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.SpendExceeded =>
                    "spend_exceeded",
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached =>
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
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus,
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw
    >)
)]
public sealed record class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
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

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
    )
        : base(
            subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
        ) { }
#pragma warning restore CS8618

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw.FromRawUnchecked"/>
    public static SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw
    : IFromRawJson<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>
{
    /// <inheritdoc/>
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Minified license type for alert serialization.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType,
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw
    >)
)]
public sealed record class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType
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

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType
    )
        : base(subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType)
    { }
#pragma warning restore CS8618

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw.FromRawUnchecked"/>
    public static SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType(
        string id
    )
        : this()
    {
        this.ID = id;
    }
}

class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw
    : IFromRawJson<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType>
{
    /// <inheritdoc/>
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter,
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw
    >)
)]
public sealed record class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter
    : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<
        string,
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
    > Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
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
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
    > Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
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

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter
    )
        : base(subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter)
    { }
#pragma warning restore CS8618

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw.FromRawUnchecked"/>
    public static SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw
    : IFromRawJson<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter>
{
    /// <inheritdoc/>
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(
    typeof(SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterFieldConverter)
)]
public enum SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterFieldConverter
    : JsonConverter<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField>
{
    public override SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
            "item_id" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID,
            "price_type" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType,
            "currency" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency,
            "pricing_unit_id" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID,
            _ =>
                (SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID =>
                    "price_id",
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID =>
                    "item_id",
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType =>
                    "price_type",
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency =>
                    "currency",
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID =>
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
    typeof(SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperatorConverter)
)]
public enum SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
{
    Includes,
    Excludes,
}

sealed class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperatorConverter
    : JsonConverter<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator>
{
    public override SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
            "excludes" =>
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes,
            _ =>
                (SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes =>
                    "includes",
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes =>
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
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride,
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw
    >)
)]
public sealed record class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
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
    public required IReadOnlyList<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
            >("thresholds");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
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

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
    )
        : base(
            subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
        ) { }
#pragma warning restore CS8618

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw.FromRawUnchecked"/>
    public static SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw
    : IFromRawJson<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>
{
    /// <inheritdoc/>
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold,
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw
    >)
)]
public sealed record class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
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

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
    )
        : base(
            subscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
        ) { }
#pragma warning restore CS8618

    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw.FromRawUnchecked"/>
    public static SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        string value
    )
        : this()
    {
        this.Value = value;
    }
}

class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw
    : IFromRawJson<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
{
    /// <inheritdoc/>
    public SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(typeof(JsonModelConverter<Group, GroupFromRaw>))]
public sealed record class Group : JsonModel
{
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AmountThreshold;
        _ = this.EvaluatedAmount;
        _ = this.GroupValues;
    }

    public Group() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Group(Group group)
        : base(group) { }
#pragma warning restore CS8618

    public Group(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Group(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroupFromRaw.FromRawUnchecked"/>
    public static Group FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class GroupFromRaw : IFromRawJson<Group>
{
    /// <inheritdoc/>
    public Group FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Group.FromRawUnchecked(rawData);
}

/// <summary>
/// The subscription in a license or grouped cost webhook payload: its status, dates,
/// plan and customer.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionGroupedCostExceededWebhookEventSubscription,
        SubscriptionGroupedCostExceededWebhookEventSubscriptionFromRaw
    >)
)]
public sealed record class SubscriptionGroupedCostExceededWebhookEventSubscription : JsonModel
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

    public required CustomerMinified Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerMinified>("customer");
        }
        init { this._rawData.Set("customer", value); }
    }

    public required System::DateTimeOffset? EndDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("end_date");
        }
        init { this._rawData.Set("end_date", value); }
    }

    public required SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan? Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan>(
                "plan"
            );
        }
        init { this._rawData.Set("plan", value); }
    }

    public required System::DateTimeOffset StartDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("start_date");
        }
        init { this._rawData.Set("start_date", value); }
    }

    public required ApiEnum<
        string,
        SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus
    > Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus>
            >("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Customer.Validate();
        _ = this.EndDate;
        this.Plan?.Validate();
        _ = this.StartDate;
        this.Status.Validate();
    }

    public SubscriptionGroupedCostExceededWebhookEventSubscription() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventSubscription(
        SubscriptionGroupedCostExceededWebhookEventSubscription subscriptionGroupedCostExceededWebhookEventSubscription
    )
        : base(subscriptionGroupedCostExceededWebhookEventSubscription) { }
#pragma warning restore CS8618

    public SubscriptionGroupedCostExceededWebhookEventSubscription(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionGroupedCostExceededWebhookEventSubscription(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionGroupedCostExceededWebhookEventSubscriptionFromRaw.FromRawUnchecked"/>
    public static SubscriptionGroupedCostExceededWebhookEventSubscription FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionGroupedCostExceededWebhookEventSubscriptionFromRaw
    : IFromRawJson<SubscriptionGroupedCostExceededWebhookEventSubscription>
{
    /// <inheritdoc/>
    public SubscriptionGroupedCostExceededWebhookEventSubscription FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionGroupedCostExceededWebhookEventSubscription.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan,
        SubscriptionGroupedCostExceededWebhookEventSubscriptionPlanFromRaw
    >)
)]
public sealed record class SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan : JsonModel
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
        _ = this.BillingEntityID;
    }

    public SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan(
        SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan subscriptionGroupedCostExceededWebhookEventSubscriptionPlan
    )
        : base(subscriptionGroupedCostExceededWebhookEventSubscriptionPlan) { }
#pragma warning restore CS8618

    public SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionGroupedCostExceededWebhookEventSubscriptionPlanFromRaw.FromRawUnchecked"/>
    public static SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionGroupedCostExceededWebhookEventSubscriptionPlanFromRaw
    : IFromRawJson<SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan>
{
    /// <inheritdoc/>
    public SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(SubscriptionGroupedCostExceededWebhookEventSubscriptionStatusConverter))]
public enum SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus
{
    Active,
    Ended,
    Upcoming,
}

sealed class SubscriptionGroupedCostExceededWebhookEventSubscriptionStatusConverter
    : JsonConverter<SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus>
{
    public override SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active,
            "ended" => SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Ended,
            "upcoming" => SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Upcoming,
            _ => (SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active => "active",
                SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Ended => "ended",
                SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Upcoming =>
                    "upcoming",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionGroupedCostExceededWebhookEventTypeConverter))]
public enum SubscriptionGroupedCostExceededWebhookEventType
{
    SubscriptionGroupedCostExceeded,
}

sealed class SubscriptionGroupedCostExceededWebhookEventTypeConverter
    : JsonConverter<SubscriptionGroupedCostExceededWebhookEventType>
{
    public override SubscriptionGroupedCostExceededWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.grouped_cost_exceeded" =>
                SubscriptionGroupedCostExceededWebhookEventType.SubscriptionGroupedCostExceeded,
            _ => (SubscriptionGroupedCostExceededWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionGroupedCostExceededWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionGroupedCostExceededWebhookEventType.SubscriptionGroupedCostExceeded =>
                    "subscription.grouped_cost_exceeded",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
