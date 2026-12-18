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
/// Issued when a customer's prepaid credits balance is depleted to a configured threshold.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceDroppedWebhookEvent,
        CustomerCreditBalanceDroppedWebhookEventFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDroppedWebhookEvent : JsonModel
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
        CustomerCreditBalanceDroppedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required CustomerCreditBalanceDroppedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerCreditBalanceDroppedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventType>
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

    public CustomerCreditBalanceDroppedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEvent(
        CustomerCreditBalanceDroppedWebhookEvent customerCreditBalanceDroppedWebhookEvent
    )
        : base(customerCreditBalanceDroppedWebhookEvent) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDroppedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDroppedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDroppedWebhookEventFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDroppedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceDroppedWebhookEventFromRaw
    : IFromRawJson<CustomerCreditBalanceDroppedWebhookEvent>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDroppedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreditBalanceDroppedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(CustomerCreditBalanceDroppedWebhookEventPayloadStyleConverter))]
public enum CustomerCreditBalanceDroppedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class CustomerCreditBalanceDroppedWebhookEventPayloadStyleConverter
    : JsonConverter<CustomerCreditBalanceDroppedWebhookEventPayloadStyle>
{
    public override CustomerCreditBalanceDroppedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Expanded,
            "standard" => CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Standard,
            _ => (CustomerCreditBalanceDroppedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditBalanceDroppedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Expanded => "expanded",
                CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Standard => "standard",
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
        CustomerCreditBalanceDroppedWebhookEventProperties,
        CustomerCreditBalanceDroppedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDroppedWebhookEventProperties : JsonModel
{
    /// <summary>
    /// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending,
    /// usage, or credit balance and trigger webhooks when a threshold is exceeded.
    ///
    /// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
    /// </summary>
    public required CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration AlertConfiguration
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration>(
                "alert_configuration"
            );
        }
        init { this._rawData.Set("alert_configuration", value); }
    }

    public required string BalanceThreshold
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("balance_threshold");
        }
        init { this._rawData.Set("balance_threshold", value); }
    }

    /// <summary>
    /// A currency or custom credit unit, as embedded in webhook payloads.
    /// </summary>
    public required CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit? PricingUnit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit>(
                "pricing_unit"
            );
        }
        init { this._rawData.Set("pricing_unit", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.AlertConfiguration.Validate();
        _ = this.BalanceThreshold;
        this.PricingUnit?.Validate();
    }

    public CustomerCreditBalanceDroppedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventProperties(
        CustomerCreditBalanceDroppedWebhookEventProperties customerCreditBalanceDroppedWebhookEventProperties
    )
        : base(customerCreditBalanceDroppedWebhookEventProperties) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDroppedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDroppedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDroppedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDroppedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceDroppedWebhookEventPropertiesFromRaw
    : IFromRawJson<CustomerCreditBalanceDroppedWebhookEventProperties>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDroppedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreditBalanceDroppedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending, usage,
/// or credit balance and trigger webhooks when a threshold is exceeded.
///
/// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration,
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration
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
    public required CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric? Metric
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric>(
                "metric"
            );
        }
        init { this._rawData.Set("metric", value); }
    }

    /// <summary>
    /// The plan the alert applies to.
    /// </summary>
    public required CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan? Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan>(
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
    public required IReadOnlyList<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold>? Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold>
            >("thresholds");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold>?>(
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
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType
    > Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType
                >
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The current status of the alert. This field is only present for credit balance alerts.
    /// </summary>
    public IReadOnlyList<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>? BalanceAlertStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>
            >("balance_alert_status");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>?>(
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
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType? LicenseType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType>(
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
    public IReadOnlyList<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter>? PriceFilters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter>
            >("price_filters");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter>?>(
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
    public IReadOnlyList<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride>? ThresholdOverrides
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride>
            >("threshold_overrides");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride>?>(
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

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration customerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration
    )
        : base(customerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationFromRaw
    : IFromRawJson<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The metric the alert applies to.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric,
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetricFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric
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

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric
    )
        : base(customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetricFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric(string id)
        : this()
    {
        this.ID = id;
    }
}

class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetricFromRaw
    : IFromRawJson<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The plan the alert applies to.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan,
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlanFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan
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

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan
    )
        : base(customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlanFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlanFromRaw
    : IFromRawJson<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold,
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold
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

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold
    )
        : base(customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold(
        string value
    )
        : this()
    {
        this.Value = value;
    }
}

class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdFromRaw
    : IFromRawJson<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The type of alert. This must be a valid alert type.
/// </summary>
[JsonConverter(
    typeof(CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationTypeConverter)
)]
public enum CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType
{
    CreditBalanceDepleted,
    CreditBalanceDropped,
    CreditBalanceRecovered,
    UsageExceeded,
    CostExceeded,
    SpendExceeded,
    LicenseBalanceThresholdReached,
}

sealed class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationTypeConverter
    : JsonConverter<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType>
{
    public override CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "credit_balance_depleted" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            "credit_balance_dropped" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped,
            "credit_balance_recovered" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered,
            "usage_exceeded" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.UsageExceeded,
            "cost_exceeded" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CostExceeded,
            "spend_exceeded" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.SpendExceeded,
            "license_balance_threshold_reached" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached,
            _ => (CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted =>
                    "credit_balance_depleted",
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped =>
                    "credit_balance_dropped",
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered =>
                    "credit_balance_recovered",
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.UsageExceeded =>
                    "usage_exceeded",
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CostExceeded =>
                    "cost_exceeded",
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.SpendExceeded =>
                    "spend_exceeded",
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached =>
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
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus,
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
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

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
    )
        : base(
            customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
        ) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw
    : IFromRawJson<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Minified license type for alert serialization.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType,
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType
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

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType
    )
        : base(customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType(
        string id
    )
        : this()
    {
        this.ID = id;
    }
}

class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw
    : IFromRawJson<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter,
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter
    : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<
        string,
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField
    > Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField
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
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
    > Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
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

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter
    )
        : base(customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw
    : IFromRawJson<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(
    typeof(CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterFieldConverter)
)]
public enum CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterFieldConverter
    : JsonConverter<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField>
{
    public override CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
            "item_id" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID,
            "price_type" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType,
            "currency" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency,
            "pricing_unit_id" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID,
            _ =>
                (CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID =>
                    "price_id",
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID =>
                    "item_id",
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType =>
                    "price_type",
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency =>
                    "currency",
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID =>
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
    typeof(CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperatorConverter)
)]
public enum CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
{
    Includes,
    Excludes,
}

sealed class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperatorConverter
    : JsonConverter<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator>
{
    public override CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
            "excludes" =>
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes,
            _ =>
                (CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes =>
                    "includes",
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes =>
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
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride,
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride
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
    public required IReadOnlyList<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
            >("thresholds");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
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

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride
    )
        : base(
            customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride
        ) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw
    : IFromRawJson<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold,
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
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

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
    )
        : base(
            customerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
        ) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        string value
    )
        : this()
    {
        this.Value = value;
    }
}

class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw
    : IFromRawJson<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// A currency or custom credit unit, as embedded in webhook payloads.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit,
        CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnitFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit : JsonModel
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

    public CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit(
        CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit customerCreditBalanceDroppedWebhookEventPropertiesPricingUnit
    )
        : base(customerCreditBalanceDroppedWebhookEventPropertiesPricingUnit) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnitFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnitFromRaw
    : IFromRawJson<CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(CustomerCreditBalanceDroppedWebhookEventTypeConverter))]
public enum CustomerCreditBalanceDroppedWebhookEventType
{
    CustomerCreditBalanceDropped,
}

sealed class CustomerCreditBalanceDroppedWebhookEventTypeConverter
    : JsonConverter<CustomerCreditBalanceDroppedWebhookEventType>
{
    public override CustomerCreditBalanceDroppedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer.credit_balance_dropped" =>
                CustomerCreditBalanceDroppedWebhookEventType.CustomerCreditBalanceDropped,
            _ => (CustomerCreditBalanceDroppedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditBalanceDroppedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditBalanceDroppedWebhookEventType.CustomerCreditBalanceDropped =>
                    "customer.credit_balance_dropped",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
