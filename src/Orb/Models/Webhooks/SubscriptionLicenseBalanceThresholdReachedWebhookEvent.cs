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
/// Issued when a license balance threshold is reached.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseBalanceThresholdReachedWebhookEvent,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionLicenseBalanceThresholdReachedWebhookEvent : JsonModel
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
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    /// <summary>
    /// Every license that crossed a threshold for one alert, batched into a single
    /// message. For account-wide alerts the licenses may span several license types.
    /// </summary>
    public required SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The subscription in a license or grouped cost webhook payload: its status,
    /// dates, plan and customer.
    /// </summary>
    public required SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription Subscription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription>(
                "subscription"
            );
        }
        init { this._rawData.Set("subscription", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventType>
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

    public SubscriptionLicenseBalanceThresholdReachedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEvent(
        SubscriptionLicenseBalanceThresholdReachedWebhookEvent subscriptionLicenseBalanceThresholdReachedWebhookEvent
    )
        : base(subscriptionLicenseBalanceThresholdReachedWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionLicenseBalanceThresholdReachedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseBalanceThresholdReachedWebhookEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseBalanceThresholdReachedWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseBalanceThresholdReachedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionLicenseBalanceThresholdReachedWebhookEventFromRaw
    : IFromRawJson<SubscriptionLicenseBalanceThresholdReachedWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionLicenseBalanceThresholdReachedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionLicenseBalanceThresholdReachedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyleConverter))]
public enum SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle>
{
    public override SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Expanded,
            "standard" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Expanded =>
                    "expanded",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Standard =>
                    "standard",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Every license that crossed a threshold for one alert, batched into a single message.
/// For account-wide alerts the licenses may span several license types.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties
    : JsonModel
{
    /// <summary>
    /// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending,
    /// usage, or credit balance and trigger webhooks when a threshold is exceeded.
    ///
    /// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
    /// </summary>
    public required SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration AlertConfiguration
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration>(
                "alert_configuration"
            );
        }
        init { this._rawData.Set("alert_configuration", value); }
    }

    public required IReadOnlyList<License> Licenses
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<License>>("licenses");
        }
        init
        {
            this._rawData.Set<ImmutableArray<License>>(
                "licenses",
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
        foreach (var item in this.Licenses)
        {
            item.Validate();
        }
        _ = this.TimeframeEnd;
        _ = this.TimeframeStart;
    }

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties subscriptionLicenseBalanceThresholdReachedWebhookEventProperties
    )
        : base(subscriptionLicenseBalanceThresholdReachedWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending, usage,
/// or credit balance and trigger webhooks when a threshold is exceeded.
///
/// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationFromRaw
    >)
)]
public sealed record class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration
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
    public required SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric? Metric
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric>(
                "metric"
            );
        }
        init { this._rawData.Set("metric", value); }
    }

    /// <summary>
    /// The plan the alert applies to.
    /// </summary>
    public required SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan? Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan>(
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
    public required IReadOnlyList<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold>? Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold>
            >("thresholds");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold>?>(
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
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType
    > Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType
                >
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The current status of the alert. This field is only present for credit balance alerts.
    /// </summary>
    public IReadOnlyList<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>? BalanceAlertStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>
            >("balance_alert_status");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>?>(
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
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType? LicenseType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType>(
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
    public IReadOnlyList<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter>? PriceFilters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter>
            >("price_filters");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter>?>(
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
    public IReadOnlyList<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride>? ThresholdOverrides
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride>
            >("threshold_overrides");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride>?>(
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

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration
    )
        : base(subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration)
    { }
#pragma warning restore CS8618

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationFromRaw
    : IFromRawJson<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration>
{
    /// <inheritdoc/>
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The metric the alert applies to.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetricFromRaw
    >)
)]
public sealed record class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric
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

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric
    )
        : base(
            subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric
        ) { }
#pragma warning restore CS8618

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetricFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric(
        string id
    )
        : this()
    {
        this.ID = id;
    }
}

class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetricFromRaw
    : IFromRawJson<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric>
{
    /// <inheritdoc/>
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The plan the alert applies to.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlanFromRaw
    >)
)]
public sealed record class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan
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

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan
    )
        : base(
            subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan
        ) { }
#pragma warning restore CS8618

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlanFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlanFromRaw
    : IFromRawJson<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan>
{
    /// <inheritdoc/>
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdFromRaw
    >)
)]
public sealed record class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold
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

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold
    )
        : base(
            subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold
        ) { }
#pragma warning restore CS8618

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold(
        string value
    )
        : this()
    {
        this.Value = value;
    }
}

class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdFromRaw
    : IFromRawJson<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold>
{
    /// <inheritdoc/>
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The type of alert. This must be a valid alert type.
/// </summary>
[JsonConverter(
    typeof(SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationTypeConverter)
)]
public enum SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType
{
    CreditBalanceDepleted,
    CreditBalanceDropped,
    CreditBalanceRecovered,
    UsageExceeded,
    CostExceeded,
    SpendExceeded,
    LicenseBalanceThresholdReached,
}

sealed class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationTypeConverter
    : JsonConverter<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType>
{
    public override SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "credit_balance_depleted" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            "credit_balance_dropped" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped,
            "credit_balance_recovered" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered,
            "usage_exceeded" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.UsageExceeded,
            "cost_exceeded" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CostExceeded,
            "spend_exceeded" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.SpendExceeded,
            "license_balance_threshold_reached" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached,
            _ =>
                (SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted =>
                    "credit_balance_depleted",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped =>
                    "credit_balance_dropped",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered =>
                    "credit_balance_recovered",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.UsageExceeded =>
                    "usage_exceeded",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CostExceeded =>
                    "cost_exceeded",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.SpendExceeded =>
                    "spend_exceeded",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached =>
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
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw
    >)
)]
public sealed record class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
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

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
    )
        : base(
            subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
        ) { }
#pragma warning restore CS8618

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw
    : IFromRawJson<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>
{
    /// <inheritdoc/>
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Minified license type for alert serialization.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw
    >)
)]
public sealed record class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType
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

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType
    )
        : base(
            subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType
        ) { }
#pragma warning restore CS8618

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType(
        string id
    )
        : this()
    {
        this.ID = id;
    }
}

class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw
    : IFromRawJson<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType>
{
    /// <inheritdoc/>
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw
    >)
)]
public sealed record class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter
    : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<
        string,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField
    > Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField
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
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
    > Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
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

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter
    )
        : base(
            subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter
        ) { }
#pragma warning restore CS8618

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw
    : IFromRawJson<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter>
{
    /// <inheritdoc/>
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(
    typeof(SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterFieldConverter)
)]
public enum SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterFieldConverter
    : JsonConverter<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField>
{
    public override SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
            "item_id" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID,
            "price_type" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType,
            "currency" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency,
            "pricing_unit_id" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID,
            _ =>
                (SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID =>
                    "price_id",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID =>
                    "item_id",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType =>
                    "price_type",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency =>
                    "currency",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID =>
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
    typeof(SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperatorConverter)
)]
public enum SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
{
    Includes,
    Excludes,
}

sealed class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperatorConverter
    : JsonConverter<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator>
{
    public override SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
            "excludes" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes,
            _ =>
                (SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes =>
                    "includes",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes =>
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
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw
    >)
)]
public sealed record class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride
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
    public required IReadOnlyList<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
            >("thresholds");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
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

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride
    )
        : base(
            subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride
        ) { }
#pragma warning restore CS8618

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw
    : IFromRawJson<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride>
{
    /// <inheritdoc/>
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw
    >)
)]
public sealed record class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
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

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
    )
        : base(
            subscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
        ) { }
#pragma warning restore CS8618

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        string value
    )
        : this()
    {
        this.Value = value;
    }
}

class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw
    : IFromRawJson<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
{
    /// <inheritdoc/>
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(typeof(JsonModelConverter<License, LicenseFromRaw>))]
public sealed record class License : JsonModel
{
    public required string ExternalLicenseID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("external_license_id");
        }
        init { this._rawData.Set("external_license_id", value); }
    }

    public required string LicenseTypeID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("license_type_id");
        }
        init { this._rawData.Set("license_type_id", value); }
    }

    public required string ThresholdPercentage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("threshold_percentage");
        }
        init { this._rawData.Set("threshold_percentage", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ExternalLicenseID;
        _ = this.LicenseTypeID;
        _ = this.ThresholdPercentage;
    }

    public License() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public License(License license)
        : base(license) { }
#pragma warning restore CS8618

    public License(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    License(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LicenseFromRaw.FromRawUnchecked"/>
    public static License FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LicenseFromRaw : IFromRawJson<License>
{
    /// <inheritdoc/>
    public License FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        License.FromRawUnchecked(rawData);
}

/// <summary>
/// The subscription in a license or grouped cost webhook payload: its status, dates,
/// plan and customer.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionFromRaw
    >)
)]
public sealed record class SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription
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

    public required SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan? Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan>(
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
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus
    > Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus
                >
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

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription subscriptionLicenseBalanceThresholdReachedWebhookEventSubscription
    )
        : base(subscriptionLicenseBalanceThresholdReachedWebhookEventSubscription) { }
#pragma warning restore CS8618

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionFromRaw
    : IFromRawJson<SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription>
{
    /// <inheritdoc/>
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlanFromRaw
    >)
)]
public sealed record class SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan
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

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan subscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan
    )
        : base(subscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan) { }
#pragma warning restore CS8618

    public SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlanFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlanFromRaw
    : IFromRawJson<SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan>
{
    /// <inheritdoc/>
    public SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatusConverter)
)]
public enum SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus
{
    Active,
    Ended,
    Upcoming,
}

sealed class SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatusConverter
    : JsonConverter<SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus>
{
    public override SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active,
            "ended" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Ended,
            "upcoming" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Upcoming,
            _ => (SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active =>
                    "active",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Ended =>
                    "ended",
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Upcoming =>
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
[JsonConverter(typeof(SubscriptionLicenseBalanceThresholdReachedWebhookEventTypeConverter))]
public enum SubscriptionLicenseBalanceThresholdReachedWebhookEventType
{
    SubscriptionLicenseBalanceThresholdReached,
}

sealed class SubscriptionLicenseBalanceThresholdReachedWebhookEventTypeConverter
    : JsonConverter<SubscriptionLicenseBalanceThresholdReachedWebhookEventType>
{
    public override SubscriptionLicenseBalanceThresholdReachedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.license_balance_threshold_reached" =>
                SubscriptionLicenseBalanceThresholdReachedWebhookEventType.SubscriptionLicenseBalanceThresholdReached,
            _ => (SubscriptionLicenseBalanceThresholdReachedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionLicenseBalanceThresholdReachedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionLicenseBalanceThresholdReachedWebhookEventType.SubscriptionLicenseBalanceThresholdReached =>
                    "subscription.license_balance_threshold_reached",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
