using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Customers;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a customer's prepaid credits balance is depleted.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceDepletedWebhookEvent,
        CustomerCreditBalanceDepletedWebhookEventFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDepletedWebhookEvent : JsonModel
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
    /// A customer is a buyer of your products, and the other party to the billing relationship.
    ///
    /// <para>In Orb, customers are assigned system generated identifiers automatically,
    /// but it's often desirable to have these match existing identifiers in your
    /// system. To avoid having to denormalize Orb ID information, you can pass in
    /// an `external_customer_id` with your own identifier. See [Customer ID Aliases](/events-and-metrics/customer-aliases)
    /// for further information about how these aliases work in Orb.</para>
    ///
    /// <para>In addition to having an identifier in your system, a customer may
    /// exist in a payment provider solution like Stripe. Use the `payment_provider_id`
    /// and the `payment_provider` enum field to express this mapping.</para>
    ///
    /// <para>A customer also has a timezone (from the standard [IANA timezone database](https://www.iana.org/time-zones)),
    /// which defaults to your account's timezone. See [Timezone localization](/essentials/timezones)
    /// for information on what this timezone parameter influences within Orb.</para>
    /// </summary>
    public required Customer Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Customer>("customer");
        }
        init { this._rawData.Set("customer", value); }
    }

    /// <summary>
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<
        string,
        CustomerCreditBalanceDepletedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required CustomerCreditBalanceDepletedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerCreditBalanceDepletedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.Customer.Validate();
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public CustomerCreditBalanceDepletedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDepletedWebhookEvent(
        CustomerCreditBalanceDepletedWebhookEvent customerCreditBalanceDepletedWebhookEvent
    )
        : base(customerCreditBalanceDepletedWebhookEvent) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDepletedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDepletedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDepletedWebhookEventFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDepletedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceDepletedWebhookEventFromRaw
    : IFromRawJson<CustomerCreditBalanceDepletedWebhookEvent>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDepletedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreditBalanceDepletedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(CustomerCreditBalanceDepletedWebhookEventPayloadStyleConverter))]
public enum CustomerCreditBalanceDepletedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class CustomerCreditBalanceDepletedWebhookEventPayloadStyleConverter
    : JsonConverter<CustomerCreditBalanceDepletedWebhookEventPayloadStyle>
{
    public override CustomerCreditBalanceDepletedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Expanded,
            "standard" => CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Standard,
            _ => (CustomerCreditBalanceDepletedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditBalanceDepletedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Expanded => "expanded",
                CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Standard => "standard",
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
        CustomerCreditBalanceDepletedWebhookEventProperties,
        CustomerCreditBalanceDepletedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDepletedWebhookEventProperties : JsonModel
{
    /// <summary>
    /// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending,
    /// usage, or credit balance and trigger webhooks when a threshold is exceeded.
    ///
    /// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
    /// </summary>
    public required AlertConfiguration AlertConfiguration
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<AlertConfiguration>("alert_configuration");
        }
        init { this._rawData.Set("alert_configuration", value); }
    }

    /// <summary>
    /// A currency or custom credit unit, as embedded in webhook payloads.
    /// </summary>
    public required PricingUnit? PricingUnit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<PricingUnit>("pricing_unit");
        }
        init { this._rawData.Set("pricing_unit", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.AlertConfiguration.Validate();
        this.PricingUnit?.Validate();
    }

    public CustomerCreditBalanceDepletedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDepletedWebhookEventProperties(
        CustomerCreditBalanceDepletedWebhookEventProperties customerCreditBalanceDepletedWebhookEventProperties
    )
        : base(customerCreditBalanceDepletedWebhookEventProperties) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDepletedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDepletedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDepletedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDepletedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceDepletedWebhookEventPropertiesFromRaw
    : IFromRawJson<CustomerCreditBalanceDepletedWebhookEventProperties>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDepletedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreditBalanceDepletedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending, usage,
/// or credit balance and trigger webhooks when a threshold is exceeded.
///
/// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
/// </summary>
[JsonConverter(typeof(JsonModelConverter<AlertConfiguration, AlertConfigurationFromRaw>))]
public sealed record class AlertConfiguration : JsonModel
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
    public required Metric? Metric
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Metric>("metric");
        }
        init { this._rawData.Set("metric", value); }
    }

    /// <summary>
    /// The plan the alert applies to.
    /// </summary>
    public required Plan? Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Plan>("plan");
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
    public required IReadOnlyList<Threshold>? Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Threshold>>("thresholds");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Threshold>?>(
                "thresholds",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The type of alert. This must be a valid alert type.
    /// </summary>
    public required ApiEnum<string, AlertConfigurationType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, AlertConfigurationType>>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The current status of the alert. This field is only present for credit balance alerts.
    /// </summary>
    public IReadOnlyList<BalanceAlertStatus>? BalanceAlertStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<BalanceAlertStatus>>(
                "balance_alert_status"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<BalanceAlertStatus>?>(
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
    public LicenseType? LicenseType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<LicenseType>("license_type");
        }
        init { this._rawData.Set("license_type", value); }
    }

    /// <summary>
    /// Filters scoping which prices are included in spend and grouped cost alert
    /// evaluation. Alerts use the price_id, item_id, and price_type fields only;
    /// the alert's pricing unit is reported by currency.
    /// </summary>
    public IReadOnlyList<PriceFilter>? PriceFilters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<PriceFilter>>("price_filters");
        }
        init
        {
            this._rawData.Set<ImmutableArray<PriceFilter>?>(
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
    public IReadOnlyList<ThresholdOverride>? ThresholdOverrides
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<ThresholdOverride>>(
                "threshold_overrides"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<ThresholdOverride>?>(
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

    public AlertConfiguration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AlertConfiguration(AlertConfiguration alertConfiguration)
        : base(alertConfiguration) { }
#pragma warning restore CS8618

    public AlertConfiguration(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AlertConfiguration(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AlertConfigurationFromRaw.FromRawUnchecked"/>
    public static AlertConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AlertConfigurationFromRaw : IFromRawJson<AlertConfiguration>
{
    /// <inheritdoc/>
    public AlertConfiguration FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        AlertConfiguration.FromRawUnchecked(rawData);
}

/// <summary>
/// The metric the alert applies to.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Metric, MetricFromRaw>))]
public sealed record class Metric : JsonModel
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

    public Metric() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Metric(Metric metric)
        : base(metric) { }
#pragma warning restore CS8618

    public Metric(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Metric(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MetricFromRaw.FromRawUnchecked"/>
    public static Metric FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Metric(string id)
        : this()
    {
        this.ID = id;
    }
}

class MetricFromRaw : IFromRawJson<Metric>
{
    /// <inheritdoc/>
    public Metric FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Metric.FromRawUnchecked(rawData);
}

/// <summary>
/// The plan the alert applies to.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Plan, PlanFromRaw>))]
public sealed record class Plan : JsonModel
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

    public Plan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Plan(Plan plan)
        : base(plan) { }
#pragma warning restore CS8618

    public Plan(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Plan(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PlanFromRaw.FromRawUnchecked"/>
    public static Plan FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PlanFromRaw : IFromRawJson<Plan>
{
    /// <inheritdoc/>
    public Plan FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Plan.FromRawUnchecked(rawData);
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Threshold, ThresholdFromRaw>))]
public sealed record class Threshold : JsonModel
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

    public Threshold() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Threshold(Threshold threshold)
        : base(threshold) { }
#pragma warning restore CS8618

    public Threshold(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Threshold(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ThresholdFromRaw.FromRawUnchecked"/>
    public static Threshold FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Threshold(string value)
        : this()
    {
        this.Value = value;
    }
}

class ThresholdFromRaw : IFromRawJson<Threshold>
{
    /// <inheritdoc/>
    public Threshold FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Threshold.FromRawUnchecked(rawData);
}

/// <summary>
/// The type of alert. This must be a valid alert type.
/// </summary>
[JsonConverter(typeof(AlertConfigurationTypeConverter))]
public enum AlertConfigurationType
{
    CreditBalanceDepleted,
    CreditBalanceDropped,
    CreditBalanceRecovered,
    UsageExceeded,
    CostExceeded,
    SpendExceeded,
    LicenseBalanceThresholdReached,
}

sealed class AlertConfigurationTypeConverter : JsonConverter<AlertConfigurationType>
{
    public override AlertConfigurationType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "credit_balance_depleted" => AlertConfigurationType.CreditBalanceDepleted,
            "credit_balance_dropped" => AlertConfigurationType.CreditBalanceDropped,
            "credit_balance_recovered" => AlertConfigurationType.CreditBalanceRecovered,
            "usage_exceeded" => AlertConfigurationType.UsageExceeded,
            "cost_exceeded" => AlertConfigurationType.CostExceeded,
            "spend_exceeded" => AlertConfigurationType.SpendExceeded,
            "license_balance_threshold_reached" =>
                AlertConfigurationType.LicenseBalanceThresholdReached,
            _ => (AlertConfigurationType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AlertConfigurationType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AlertConfigurationType.CreditBalanceDepleted => "credit_balance_depleted",
                AlertConfigurationType.CreditBalanceDropped => "credit_balance_dropped",
                AlertConfigurationType.CreditBalanceRecovered => "credit_balance_recovered",
                AlertConfigurationType.UsageExceeded => "usage_exceeded",
                AlertConfigurationType.CostExceeded => "cost_exceeded",
                AlertConfigurationType.SpendExceeded => "spend_exceeded",
                AlertConfigurationType.LicenseBalanceThresholdReached =>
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
[JsonConverter(typeof(JsonModelConverter<BalanceAlertStatus, BalanceAlertStatusFromRaw>))]
public sealed record class BalanceAlertStatus : JsonModel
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

    public BalanceAlertStatus() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BalanceAlertStatus(BalanceAlertStatus balanceAlertStatus)
        : base(balanceAlertStatus) { }
#pragma warning restore CS8618

    public BalanceAlertStatus(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BalanceAlertStatus(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BalanceAlertStatusFromRaw.FromRawUnchecked"/>
    public static BalanceAlertStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BalanceAlertStatusFromRaw : IFromRawJson<BalanceAlertStatus>
{
    /// <inheritdoc/>
    public BalanceAlertStatus FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BalanceAlertStatus.FromRawUnchecked(rawData);
}

/// <summary>
/// Minified license type for alert serialization.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<LicenseType, LicenseTypeFromRaw>))]
public sealed record class LicenseType : JsonModel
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

    public LicenseType() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LicenseType(LicenseType licenseType)
        : base(licenseType) { }
#pragma warning restore CS8618

    public LicenseType(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LicenseType(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LicenseTypeFromRaw.FromRawUnchecked"/>
    public static LicenseType FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public LicenseType(string id)
        : this()
    {
        this.ID = id;
    }
}

class LicenseTypeFromRaw : IFromRawJson<LicenseType>
{
    /// <inheritdoc/>
    public LicenseType FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        LicenseType.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<PriceFilter, PriceFilterFromRaw>))]
public sealed record class PriceFilter : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<string, PriceFilterField> Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, PriceFilterField>>("field");
        }
        init { this._rawData.Set("field", value); }
    }

    /// <summary>
    /// Should prices that match the filter be included or excluded.
    /// </summary>
    public required ApiEnum<string, PriceFilterOperator> Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, PriceFilterOperator>>("operator");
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

    public PriceFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PriceFilter(PriceFilter priceFilter)
        : base(priceFilter) { }
#pragma warning restore CS8618

    public PriceFilter(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PriceFilter(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PriceFilterFromRaw.FromRawUnchecked"/>
    public static PriceFilter FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PriceFilterFromRaw : IFromRawJson<PriceFilter>
{
    /// <inheritdoc/>
    public PriceFilter FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PriceFilter.FromRawUnchecked(rawData);
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(typeof(PriceFilterFieldConverter))]
public enum PriceFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class PriceFilterFieldConverter : JsonConverter<PriceFilterField>
{
    public override PriceFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" => PriceFilterField.PriceID,
            "item_id" => PriceFilterField.ItemID,
            "price_type" => PriceFilterField.PriceType,
            "currency" => PriceFilterField.Currency,
            "pricing_unit_id" => PriceFilterField.PricingUnitID,
            _ => (PriceFilterField)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PriceFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PriceFilterField.PriceID => "price_id",
                PriceFilterField.ItemID => "item_id",
                PriceFilterField.PriceType => "price_type",
                PriceFilterField.Currency => "currency",
                PriceFilterField.PricingUnitID => "pricing_unit_id",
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
[JsonConverter(typeof(PriceFilterOperatorConverter))]
public enum PriceFilterOperator
{
    Includes,
    Excludes,
}

sealed class PriceFilterOperatorConverter : JsonConverter<PriceFilterOperator>
{
    public override PriceFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" => PriceFilterOperator.Includes,
            "excludes" => PriceFilterOperator.Excludes,
            _ => (PriceFilterOperator)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PriceFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PriceFilterOperator.Includes => "includes",
                PriceFilterOperator.Excludes => "excludes",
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
[JsonConverter(typeof(JsonModelConverter<ThresholdOverride, ThresholdOverrideFromRaw>))]
public sealed record class ThresholdOverride : JsonModel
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
    public required IReadOnlyList<ThresholdOverrideThreshold> Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<ThresholdOverrideThreshold>>(
                "thresholds"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<ThresholdOverrideThreshold>>(
                "thresholds",
                ImmutableArray.ToImmutableArray(value)
            );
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

    public ThresholdOverride() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ThresholdOverride(ThresholdOverride thresholdOverride)
        : base(thresholdOverride) { }
#pragma warning restore CS8618

    public ThresholdOverride(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ThresholdOverride(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ThresholdOverrideFromRaw.FromRawUnchecked"/>
    public static ThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ThresholdOverrideFromRaw : IFromRawJson<ThresholdOverride>
{
    /// <inheritdoc/>
    public ThresholdOverride FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ThresholdOverride.FromRawUnchecked(rawData);
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ThresholdOverrideThreshold, ThresholdOverrideThresholdFromRaw>)
)]
public sealed record class ThresholdOverrideThreshold : JsonModel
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

    public ThresholdOverrideThreshold() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ThresholdOverrideThreshold(ThresholdOverrideThreshold thresholdOverrideThreshold)
        : base(thresholdOverrideThreshold) { }
#pragma warning restore CS8618

    public ThresholdOverrideThreshold(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ThresholdOverrideThreshold(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ThresholdOverrideThresholdFromRaw.FromRawUnchecked"/>
    public static ThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ThresholdOverrideThreshold(string value)
        : this()
    {
        this.Value = value;
    }
}

class ThresholdOverrideThresholdFromRaw : IFromRawJson<ThresholdOverrideThreshold>
{
    /// <inheritdoc/>
    public ThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ThresholdOverrideThreshold.FromRawUnchecked(rawData);
}

/// <summary>
/// A currency or custom credit unit, as embedded in webhook payloads.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<PricingUnit, PricingUnitFromRaw>))]
public sealed record class PricingUnit : JsonModel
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

    public required string? DisplayName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("display_name");
        }
        init { this._rawData.Set("display_name", value); }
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

    public required string? Symbol
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("symbol");
        }
        init { this._rawData.Set("symbol", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.DisplayName;
        _ = this.Name;
        _ = this.Symbol;
    }

    public PricingUnit() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PricingUnit(PricingUnit pricingUnit)
        : base(pricingUnit) { }
#pragma warning restore CS8618

    public PricingUnit(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PricingUnit(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PricingUnitFromRaw.FromRawUnchecked"/>
    public static PricingUnit FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PricingUnitFromRaw : IFromRawJson<PricingUnit>
{
    /// <inheritdoc/>
    public PricingUnit FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PricingUnit.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(CustomerCreditBalanceDepletedWebhookEventTypeConverter))]
public enum CustomerCreditBalanceDepletedWebhookEventType
{
    CustomerCreditBalanceDepleted,
}

sealed class CustomerCreditBalanceDepletedWebhookEventTypeConverter
    : JsonConverter<CustomerCreditBalanceDepletedWebhookEventType>
{
    public override CustomerCreditBalanceDepletedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer.credit_balance_depleted" =>
                CustomerCreditBalanceDepletedWebhookEventType.CustomerCreditBalanceDepleted,
            _ => (CustomerCreditBalanceDepletedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditBalanceDepletedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditBalanceDepletedWebhookEventType.CustomerCreditBalanceDepleted =>
                    "customer.credit_balance_depleted",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
