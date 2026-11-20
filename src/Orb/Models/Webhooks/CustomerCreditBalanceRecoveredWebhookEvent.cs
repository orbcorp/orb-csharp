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
/// Issued when a customer's credit balance recovers from depleted.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceRecoveredWebhookEvent,
        CustomerCreditBalanceRecoveredWebhookEventFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceRecoveredWebhookEvent : JsonModel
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
        CustomerCreditBalanceRecoveredWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerCreditBalanceRecoveredWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required CustomerCreditBalanceRecoveredWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerCreditBalanceRecoveredWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, CustomerCreditBalanceRecoveredWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerCreditBalanceRecoveredWebhookEventType>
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

    public CustomerCreditBalanceRecoveredWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEvent(
        CustomerCreditBalanceRecoveredWebhookEvent customerCreditBalanceRecoveredWebhookEvent
    )
        : base(customerCreditBalanceRecoveredWebhookEvent) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceRecoveredWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceRecoveredWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceRecoveredWebhookEventFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceRecoveredWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceRecoveredWebhookEventFromRaw
    : IFromRawJson<CustomerCreditBalanceRecoveredWebhookEvent>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceRecoveredWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreditBalanceRecoveredWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(CustomerCreditBalanceRecoveredWebhookEventPayloadStyleConverter))]
public enum CustomerCreditBalanceRecoveredWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class CustomerCreditBalanceRecoveredWebhookEventPayloadStyleConverter
    : JsonConverter<CustomerCreditBalanceRecoveredWebhookEventPayloadStyle>
{
    public override CustomerCreditBalanceRecoveredWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => CustomerCreditBalanceRecoveredWebhookEventPayloadStyle.Expanded,
            "standard" => CustomerCreditBalanceRecoveredWebhookEventPayloadStyle.Standard,
            _ => (CustomerCreditBalanceRecoveredWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditBalanceRecoveredWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditBalanceRecoveredWebhookEventPayloadStyle.Expanded => "expanded",
                CustomerCreditBalanceRecoveredWebhookEventPayloadStyle.Standard => "standard",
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
        CustomerCreditBalanceRecoveredWebhookEventProperties,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceRecoveredWebhookEventProperties : JsonModel
{
    /// <summary>
    /// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending,
    /// usage, or credit balance and trigger webhooks when a threshold is exceeded.
    ///
    /// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
    /// </summary>
    public required CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration AlertConfiguration
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration>(
                "alert_configuration"
            );
        }
        init { this._rawData.Set("alert_configuration", value); }
    }

    /// <summary>
    /// A currency or custom credit unit, as embedded in webhook payloads.
    /// </summary>
    public required CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit? PricingUnit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit>(
                "pricing_unit"
            );
        }
        init { this._rawData.Set("pricing_unit", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.AlertConfiguration.Validate();
        this.PricingUnit?.Validate();
    }

    public CustomerCreditBalanceRecoveredWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventProperties(
        CustomerCreditBalanceRecoveredWebhookEventProperties customerCreditBalanceRecoveredWebhookEventProperties
    )
        : base(customerCreditBalanceRecoveredWebhookEventProperties) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceRecoveredWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceRecoveredWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceRecoveredWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceRecoveredWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceRecoveredWebhookEventPropertiesFromRaw
    : IFromRawJson<CustomerCreditBalanceRecoveredWebhookEventProperties>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceRecoveredWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreditBalanceRecoveredWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending, usage,
/// or credit balance and trigger webhooks when a threshold is exceeded.
///
/// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration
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
    public required CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric? Metric
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric>(
                "metric"
            );
        }
        init { this._rawData.Set("metric", value); }
    }

    /// <summary>
    /// The plan the alert applies to.
    /// </summary>
    public required CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan? Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan>(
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
    public required IReadOnlyList<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold>? Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold>
            >("thresholds");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold>?>(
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
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType
    > Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType
                >
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The current status of the alert. This field is only present for credit balance alerts.
    /// </summary>
    public IReadOnlyList<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>? BalanceAlertStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>
            >("balance_alert_status");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>?>(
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
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType? LicenseType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType>(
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
    public IReadOnlyList<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter>? PriceFilters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter>
            >("price_filters");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter>?>(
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
    public IReadOnlyList<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride>? ThresholdOverrides
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride>
            >("threshold_overrides");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride>?>(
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

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration(
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration
    )
        : base(customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationFromRaw
    : IFromRawJson<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfiguration.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The metric the alert applies to.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetricFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric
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

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric(
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric
    )
        : base(customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetricFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric(string id)
        : this()
    {
        this.ID = id;
    }
}

class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetricFromRaw
    : IFromRawJson<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationMetric.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The plan the alert applies to.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlanFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan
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

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan(
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan
    )
        : base(customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlanFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlanFromRaw
    : IFromRawJson<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPlan.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold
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

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold(
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold
    )
        : base(customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold(
        string value
    )
        : this()
    {
        this.Value = value;
    }
}

class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdFromRaw
    : IFromRawJson<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThreshold.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The type of alert. This must be a valid alert type.
/// </summary>
[JsonConverter(
    typeof(CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationTypeConverter)
)]
public enum CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType
{
    CreditBalanceDepleted,
    CreditBalanceDropped,
    CreditBalanceRecovered,
    UsageExceeded,
    CostExceeded,
    SpendExceeded,
    LicenseBalanceThresholdReached,
}

sealed class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationTypeConverter
    : JsonConverter<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType>
{
    public override CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "credit_balance_depleted" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            "credit_balance_dropped" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped,
            "credit_balance_recovered" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered,
            "usage_exceeded" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.UsageExceeded,
            "cost_exceeded" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.CostExceeded,
            "spend_exceeded" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.SpendExceeded,
            "license_balance_threshold_reached" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached,
            _ => (CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted =>
                    "credit_balance_depleted",
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped =>
                    "credit_balance_dropped",
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered =>
                    "credit_balance_recovered",
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.UsageExceeded =>
                    "usage_exceeded",
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.CostExceeded =>
                    "cost_exceeded",
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.SpendExceeded =>
                    "spend_exceeded",
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached =>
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
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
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

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
    )
        : base(
            customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
        ) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatusFromRaw
    : IFromRawJson<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationBalanceAlertStatus.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Minified license type for alert serialization.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType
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

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType(
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType
    )
        : base(customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType)
    { }
#pragma warning restore CS8618

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType(
        string id
    )
        : this()
    {
        this.ID = id;
    }
}

class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseTypeFromRaw
    : IFromRawJson<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationLicenseType.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter
    : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<
        string,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField
    > Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField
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
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperator
    > Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperator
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

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter(
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter
    )
        : base(customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter)
    { }
#pragma warning restore CS8618

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterFromRaw
    : IFromRawJson<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilter.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(
    typeof(CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterFieldConverter)
)]
public enum CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterFieldConverter
    : JsonConverter<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField>
{
    public override CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
            "item_id" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID,
            "price_type" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType,
            "currency" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency,
            "pricing_unit_id" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID,
            _ =>
                (CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID =>
                    "price_id",
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID =>
                    "item_id",
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType =>
                    "price_type",
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency =>
                    "currency",
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID =>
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
    typeof(CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperatorConverter)
)]
public enum CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperator
{
    Includes,
    Excludes,
}

sealed class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperatorConverter
    : JsonConverter<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperator>
{
    public override CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
            "excludes" =>
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes,
            _ =>
                (CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperator)(
                    -1
                ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes =>
                    "includes",
                CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes =>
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
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride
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
    public required IReadOnlyList<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> Thresholds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
            >("thresholds");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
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

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride(
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride
    )
        : base(
            customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride
        ) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideFromRaw
    : IFromRawJson<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverride.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Thresholds are used to define the conditions under which an alert will be triggered.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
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

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
    )
        : base(
            customerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
        ) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold(
        string value
    )
        : this()
    {
        this.Value = value;
    }
}

class CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdFromRaw
    : IFromRawJson<CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// A currency or custom credit unit, as embedded in webhook payloads.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit,
        CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnitFromRaw
    >)
)]
public sealed record class CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit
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

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit(
        CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit customerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit
    )
        : base(customerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit) { }
#pragma warning restore CS8618

    public CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnitFromRaw.FromRawUnchecked"/>
    public static CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnitFromRaw
    : IFromRawJson<CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit>
{
    /// <inheritdoc/>
    public CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreditBalanceRecoveredWebhookEventPropertiesPricingUnit.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(CustomerCreditBalanceRecoveredWebhookEventTypeConverter))]
public enum CustomerCreditBalanceRecoveredWebhookEventType
{
    CustomerCreditBalanceRecovered,
}

sealed class CustomerCreditBalanceRecoveredWebhookEventTypeConverter
    : JsonConverter<CustomerCreditBalanceRecoveredWebhookEventType>
{
    public override CustomerCreditBalanceRecoveredWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer.credit_balance_recovered" =>
                CustomerCreditBalanceRecoveredWebhookEventType.CustomerCreditBalanceRecovered,
            _ => (CustomerCreditBalanceRecoveredWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerCreditBalanceRecoveredWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerCreditBalanceRecoveredWebhookEventType.CustomerCreditBalanceRecovered =>
                    "customer.credit_balance_recovered",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
