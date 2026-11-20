using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class SubscriptionGroupedCostExceededWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                AlertConfiguration = new()
                {
                    ID = "XuxCbt7x9L82yyeF",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                    Enabled = true,
                    Metric = new("id"),
                    Plan = new()
                    {
                        ID = "m2t5akQeh2obwxeU",
                        ExternalPlanID = "m2t5akQeh2obwxeU",
                        Name = "Example plan",
                        PlanVersion = "plan_version",
                        BillingEntityID = "billing_entity_id",
                    },
                    Subscription = new("VDGsT23osdLb84KD"),
                    Thresholds = [new("value")],
                    Type =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                    BalanceAlertStatus =
                    [
                        new() { InAlert = true, ThresholdValue = "threshold_value" },
                    ],
                    GroupingKeys = ["string"],
                    LicenseType = new("id"),
                    PriceFilters =
                    [
                        new()
                        {
                            Field =
                                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    ThresholdOverrides =
                    [
                        new()
                        {
                            GroupValues = ["string"],
                            Thresholds = [new("value")],
                            GroupKeys = ["string"],
                        },
                    ],
                },
                GroupingKeys = ["string"],
                Groups =
                [
                    new()
                    {
                        AmountThreshold = "amount_threshold",
                        EvaluatedAmount = "evaluated_amount",
                        GroupValues = ["string"],
                    },
                ],
                TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Subscription = new()
            {
                ID = "VDGsT23osdLb84KD",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    BillingEntityID = "billing_entity_id",
                },
                StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active,
            },
            Type = SubscriptionGroupedCostExceededWebhookEventType.SubscriptionGroupedCostExceeded,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPayloadStyle
        > expectedPayloadStyle = SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Expanded;
        SubscriptionGroupedCostExceededWebhookEventProperties expectedProperties = new()
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            GroupingKeys = ["string"],
            Groups =
            [
                new()
                {
                    AmountThreshold = "amount_threshold",
                    EvaluatedAmount = "evaluated_amount",
                    GroupValues = ["string"],
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        SubscriptionGroupedCostExceededWebhookEventSubscription expectedSubscription = new()
        {
            ID = "VDGsT23osdLb84KD",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active,
        };
        ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventType> expectedType =
            SubscriptionGroupedCostExceededWebhookEventType.SubscriptionGroupedCostExceeded;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedSubscription, model.Subscription);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                AlertConfiguration = new()
                {
                    ID = "XuxCbt7x9L82yyeF",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                    Enabled = true,
                    Metric = new("id"),
                    Plan = new()
                    {
                        ID = "m2t5akQeh2obwxeU",
                        ExternalPlanID = "m2t5akQeh2obwxeU",
                        Name = "Example plan",
                        PlanVersion = "plan_version",
                        BillingEntityID = "billing_entity_id",
                    },
                    Subscription = new("VDGsT23osdLb84KD"),
                    Thresholds = [new("value")],
                    Type =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                    BalanceAlertStatus =
                    [
                        new() { InAlert = true, ThresholdValue = "threshold_value" },
                    ],
                    GroupingKeys = ["string"],
                    LicenseType = new("id"),
                    PriceFilters =
                    [
                        new()
                        {
                            Field =
                                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    ThresholdOverrides =
                    [
                        new()
                        {
                            GroupValues = ["string"],
                            Thresholds = [new("value")],
                            GroupKeys = ["string"],
                        },
                    ],
                },
                GroupingKeys = ["string"],
                Groups =
                [
                    new()
                    {
                        AmountThreshold = "amount_threshold",
                        EvaluatedAmount = "evaluated_amount",
                        GroupValues = ["string"],
                    },
                ],
                TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Subscription = new()
            {
                ID = "VDGsT23osdLb84KD",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    BillingEntityID = "billing_entity_id",
                },
                StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active,
            },
            Type = SubscriptionGroupedCostExceededWebhookEventType.SubscriptionGroupedCostExceeded,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                AlertConfiguration = new()
                {
                    ID = "XuxCbt7x9L82yyeF",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                    Enabled = true,
                    Metric = new("id"),
                    Plan = new()
                    {
                        ID = "m2t5akQeh2obwxeU",
                        ExternalPlanID = "m2t5akQeh2obwxeU",
                        Name = "Example plan",
                        PlanVersion = "plan_version",
                        BillingEntityID = "billing_entity_id",
                    },
                    Subscription = new("VDGsT23osdLb84KD"),
                    Thresholds = [new("value")],
                    Type =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                    BalanceAlertStatus =
                    [
                        new() { InAlert = true, ThresholdValue = "threshold_value" },
                    ],
                    GroupingKeys = ["string"],
                    LicenseType = new("id"),
                    PriceFilters =
                    [
                        new()
                        {
                            Field =
                                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    ThresholdOverrides =
                    [
                        new()
                        {
                            GroupValues = ["string"],
                            Thresholds = [new("value")],
                            GroupKeys = ["string"],
                        },
                    ],
                },
                GroupingKeys = ["string"],
                Groups =
                [
                    new()
                    {
                        AmountThreshold = "amount_threshold",
                        EvaluatedAmount = "evaluated_amount",
                        GroupValues = ["string"],
                    },
                ],
                TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Subscription = new()
            {
                ID = "VDGsT23osdLb84KD",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    BillingEntityID = "billing_entity_id",
                },
                StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active,
            },
            Type = SubscriptionGroupedCostExceededWebhookEventType.SubscriptionGroupedCostExceeded,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPayloadStyle
        > expectedPayloadStyle = SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Expanded;
        SubscriptionGroupedCostExceededWebhookEventProperties expectedProperties = new()
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            GroupingKeys = ["string"],
            Groups =
            [
                new()
                {
                    AmountThreshold = "amount_threshold",
                    EvaluatedAmount = "evaluated_amount",
                    GroupValues = ["string"],
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        SubscriptionGroupedCostExceededWebhookEventSubscription expectedSubscription = new()
        {
            ID = "VDGsT23osdLb84KD",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active,
        };
        ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventType> expectedType =
            SubscriptionGroupedCostExceededWebhookEventType.SubscriptionGroupedCostExceeded;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedSubscription, deserialized.Subscription);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                AlertConfiguration = new()
                {
                    ID = "XuxCbt7x9L82yyeF",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                    Enabled = true,
                    Metric = new("id"),
                    Plan = new()
                    {
                        ID = "m2t5akQeh2obwxeU",
                        ExternalPlanID = "m2t5akQeh2obwxeU",
                        Name = "Example plan",
                        PlanVersion = "plan_version",
                        BillingEntityID = "billing_entity_id",
                    },
                    Subscription = new("VDGsT23osdLb84KD"),
                    Thresholds = [new("value")],
                    Type =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                    BalanceAlertStatus =
                    [
                        new() { InAlert = true, ThresholdValue = "threshold_value" },
                    ],
                    GroupingKeys = ["string"],
                    LicenseType = new("id"),
                    PriceFilters =
                    [
                        new()
                        {
                            Field =
                                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    ThresholdOverrides =
                    [
                        new()
                        {
                            GroupValues = ["string"],
                            Thresholds = [new("value")],
                            GroupKeys = ["string"],
                        },
                    ],
                },
                GroupingKeys = ["string"],
                Groups =
                [
                    new()
                    {
                        AmountThreshold = "amount_threshold",
                        EvaluatedAmount = "evaluated_amount",
                        GroupValues = ["string"],
                    },
                ],
                TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Subscription = new()
            {
                ID = "VDGsT23osdLb84KD",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    BillingEntityID = "billing_entity_id",
                },
                StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active,
            },
            Type = SubscriptionGroupedCostExceededWebhookEventType.SubscriptionGroupedCostExceeded,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                AlertConfiguration = new()
                {
                    ID = "XuxCbt7x9L82yyeF",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                    Enabled = true,
                    Metric = new("id"),
                    Plan = new()
                    {
                        ID = "m2t5akQeh2obwxeU",
                        ExternalPlanID = "m2t5akQeh2obwxeU",
                        Name = "Example plan",
                        PlanVersion = "plan_version",
                        BillingEntityID = "billing_entity_id",
                    },
                    Subscription = new("VDGsT23osdLb84KD"),
                    Thresholds = [new("value")],
                    Type =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                    BalanceAlertStatus =
                    [
                        new() { InAlert = true, ThresholdValue = "threshold_value" },
                    ],
                    GroupingKeys = ["string"],
                    LicenseType = new("id"),
                    PriceFilters =
                    [
                        new()
                        {
                            Field =
                                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    ThresholdOverrides =
                    [
                        new()
                        {
                            GroupValues = ["string"],
                            Thresholds = [new("value")],
                            GroupKeys = ["string"],
                        },
                    ],
                },
                GroupingKeys = ["string"],
                Groups =
                [
                    new()
                    {
                        AmountThreshold = "amount_threshold",
                        EvaluatedAmount = "evaluated_amount",
                        GroupValues = ["string"],
                    },
                ],
                TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Subscription = new()
            {
                ID = "VDGsT23osdLb84KD",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    BillingEntityID = "billing_entity_id",
                },
                StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active,
            },
            Type = SubscriptionGroupedCostExceededWebhookEventType.SubscriptionGroupedCostExceeded,
        };

        SubscriptionGroupedCostExceededWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Expanded)]
    [InlineData(SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(SubscriptionGroupedCostExceededWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Expanded)]
    [InlineData(SubscriptionGroupedCostExceededWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        SubscriptionGroupedCostExceededWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventProperties
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            GroupingKeys = ["string"],
            Groups =
            [
                new()
                {
                    AmountThreshold = "amount_threshold",
                    EvaluatedAmount = "evaluated_amount",
                    GroupValues = ["string"],
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration expectedAlertConfiguration =
            new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            };
        List<string> expectedGroupingKeys = ["string"];
        List<Group> expectedGroups =
        [
            new()
            {
                AmountThreshold = "amount_threshold",
                EvaluatedAmount = "evaluated_amount",
                GroupValues = ["string"],
            },
        ];
        DateTimeOffset expectedTimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedTimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedAlertConfiguration, model.AlertConfiguration);
        Assert.Equal(expectedGroupingKeys.Count, model.GroupingKeys.Count);
        for (int i = 0; i < expectedGroupingKeys.Count; i++)
        {
            Assert.Equal(expectedGroupingKeys[i], model.GroupingKeys[i]);
        }
        Assert.Equal(expectedGroups.Count, model.Groups.Count);
        for (int i = 0; i < expectedGroups.Count; i++)
        {
            Assert.Equal(expectedGroups[i], model.Groups[i]);
        }
        Assert.Equal(expectedTimeframeEnd, model.TimeframeEnd);
        Assert.Equal(expectedTimeframeStart, model.TimeframeStart);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventProperties
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            GroupingKeys = ["string"],
            Groups =
            [
                new()
                {
                    AmountThreshold = "amount_threshold",
                    EvaluatedAmount = "evaluated_amount",
                    GroupValues = ["string"],
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventProperties
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            GroupingKeys = ["string"],
            Groups =
            [
                new()
                {
                    AmountThreshold = "amount_threshold",
                    EvaluatedAmount = "evaluated_amount",
                    GroupValues = ["string"],
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration expectedAlertConfiguration =
            new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            };
        List<string> expectedGroupingKeys = ["string"];
        List<Group> expectedGroups =
        [
            new()
            {
                AmountThreshold = "amount_threshold",
                EvaluatedAmount = "evaluated_amount",
                GroupValues = ["string"],
            },
        ];
        DateTimeOffset expectedTimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedTimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedAlertConfiguration, deserialized.AlertConfiguration);
        Assert.Equal(expectedGroupingKeys.Count, deserialized.GroupingKeys.Count);
        for (int i = 0; i < expectedGroupingKeys.Count; i++)
        {
            Assert.Equal(expectedGroupingKeys[i], deserialized.GroupingKeys[i]);
        }
        Assert.Equal(expectedGroups.Count, deserialized.Groups.Count);
        for (int i = 0; i < expectedGroups.Count; i++)
        {
            Assert.Equal(expectedGroups[i], deserialized.Groups[i]);
        }
        Assert.Equal(expectedTimeframeEnd, deserialized.TimeframeEnd);
        Assert.Equal(expectedTimeframeStart, deserialized.TimeframeStart);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventProperties
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            GroupingKeys = ["string"],
            Groups =
            [
                new()
                {
                    AmountThreshold = "amount_threshold",
                    EvaluatedAmount = "evaluated_amount",
                    GroupValues = ["string"],
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventProperties
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            GroupingKeys = ["string"],
            Groups =
            [
                new()
                {
                    AmountThreshold = "amount_threshold",
                    EvaluatedAmount = "evaluated_amount",
                    GroupValues = ["string"],
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        SubscriptionGroupedCostExceededWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type =
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ThresholdOverrides =
            [
                new()
                {
                    GroupValues = ["string"],
                    Thresholds = [new("value")],
                    GroupKeys = ["string"],
                },
            ],
        };

        string expectedID = "XuxCbt7x9L82yyeF";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "currency";
        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        bool expectedEnabled = true;
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric expectedMetric =
            new("id");
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan expectedPlan =
            new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            };
        SubscriptionMinified expectedSubscription = new("VDGsT23osdLb84KD");
        List<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold> expectedThresholds =
        [
            new("value"),
        ];
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType
        > expectedType =
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted;
        List<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus> expectedBalanceAlertStatus =
        [
            new() { InAlert = true, ThresholdValue = "threshold_value" },
        ];
        List<string> expectedGroupingKeys = ["string"];
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType expectedLicenseType =
            new("id");
        List<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter> expectedPriceFilters =
        [
            new()
            {
                Field =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        List<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride> expectedThresholdOverrides =
        [
            new()
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            },
        ];

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedEnabled, model.Enabled);
        Assert.Equal(expectedMetric, model.Metric);
        Assert.Equal(expectedPlan, model.Plan);
        Assert.Equal(expectedSubscription, model.Subscription);
        Assert.NotNull(model.Thresholds);
        Assert.Equal(expectedThresholds.Count, model.Thresholds.Count);
        for (int i = 0; i < expectedThresholds.Count; i++)
        {
            Assert.Equal(expectedThresholds[i], model.Thresholds[i]);
        }
        Assert.Equal(expectedType, model.Type);
        Assert.NotNull(model.BalanceAlertStatus);
        Assert.Equal(expectedBalanceAlertStatus.Count, model.BalanceAlertStatus.Count);
        for (int i = 0; i < expectedBalanceAlertStatus.Count; i++)
        {
            Assert.Equal(expectedBalanceAlertStatus[i], model.BalanceAlertStatus[i]);
        }
        Assert.NotNull(model.GroupingKeys);
        Assert.Equal(expectedGroupingKeys.Count, model.GroupingKeys.Count);
        for (int i = 0; i < expectedGroupingKeys.Count; i++)
        {
            Assert.Equal(expectedGroupingKeys[i], model.GroupingKeys[i]);
        }
        Assert.Equal(expectedLicenseType, model.LicenseType);
        Assert.NotNull(model.PriceFilters);
        Assert.Equal(expectedPriceFilters.Count, model.PriceFilters.Count);
        for (int i = 0; i < expectedPriceFilters.Count; i++)
        {
            Assert.Equal(expectedPriceFilters[i], model.PriceFilters[i]);
        }
        Assert.NotNull(model.ThresholdOverrides);
        Assert.Equal(expectedThresholdOverrides.Count, model.ThresholdOverrides.Count);
        for (int i = 0; i < expectedThresholdOverrides.Count; i++)
        {
            Assert.Equal(expectedThresholdOverrides[i], model.ThresholdOverrides[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type =
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ThresholdOverrides =
            [
                new()
                {
                    GroupValues = ["string"],
                    Thresholds = [new("value")],
                    GroupKeys = ["string"],
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type =
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ThresholdOverrides =
            [
                new()
                {
                    GroupValues = ["string"],
                    Thresholds = [new("value")],
                    GroupKeys = ["string"],
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "XuxCbt7x9L82yyeF";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "currency";
        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        bool expectedEnabled = true;
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric expectedMetric =
            new("id");
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan expectedPlan =
            new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            };
        SubscriptionMinified expectedSubscription = new("VDGsT23osdLb84KD");
        List<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold> expectedThresholds =
        [
            new("value"),
        ];
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType
        > expectedType =
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted;
        List<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus> expectedBalanceAlertStatus =
        [
            new() { InAlert = true, ThresholdValue = "threshold_value" },
        ];
        List<string> expectedGroupingKeys = ["string"];
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType expectedLicenseType =
            new("id");
        List<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter> expectedPriceFilters =
        [
            new()
            {
                Field =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        List<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride> expectedThresholdOverrides =
        [
            new()
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            },
        ];

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedEnabled, deserialized.Enabled);
        Assert.Equal(expectedMetric, deserialized.Metric);
        Assert.Equal(expectedPlan, deserialized.Plan);
        Assert.Equal(expectedSubscription, deserialized.Subscription);
        Assert.NotNull(deserialized.Thresholds);
        Assert.Equal(expectedThresholds.Count, deserialized.Thresholds.Count);
        for (int i = 0; i < expectedThresholds.Count; i++)
        {
            Assert.Equal(expectedThresholds[i], deserialized.Thresholds[i]);
        }
        Assert.Equal(expectedType, deserialized.Type);
        Assert.NotNull(deserialized.BalanceAlertStatus);
        Assert.Equal(expectedBalanceAlertStatus.Count, deserialized.BalanceAlertStatus.Count);
        for (int i = 0; i < expectedBalanceAlertStatus.Count; i++)
        {
            Assert.Equal(expectedBalanceAlertStatus[i], deserialized.BalanceAlertStatus[i]);
        }
        Assert.NotNull(deserialized.GroupingKeys);
        Assert.Equal(expectedGroupingKeys.Count, deserialized.GroupingKeys.Count);
        for (int i = 0; i < expectedGroupingKeys.Count; i++)
        {
            Assert.Equal(expectedGroupingKeys[i], deserialized.GroupingKeys[i]);
        }
        Assert.Equal(expectedLicenseType, deserialized.LicenseType);
        Assert.NotNull(deserialized.PriceFilters);
        Assert.Equal(expectedPriceFilters.Count, deserialized.PriceFilters.Count);
        for (int i = 0; i < expectedPriceFilters.Count; i++)
        {
            Assert.Equal(expectedPriceFilters[i], deserialized.PriceFilters[i]);
        }
        Assert.NotNull(deserialized.ThresholdOverrides);
        Assert.Equal(expectedThresholdOverrides.Count, deserialized.ThresholdOverrides.Count);
        for (int i = 0; i < expectedThresholdOverrides.Count; i++)
        {
            Assert.Equal(expectedThresholdOverrides[i], deserialized.ThresholdOverrides[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type =
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ThresholdOverrides =
            [
                new()
                {
                    GroupValues = ["string"],
                    Thresholds = [new("value")],
                    GroupKeys = ["string"],
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type =
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
        };

        Assert.Null(model.BalanceAlertStatus);
        Assert.False(model.RawData.ContainsKey("balance_alert_status"));
        Assert.Null(model.GroupingKeys);
        Assert.False(model.RawData.ContainsKey("grouping_keys"));
        Assert.Null(model.LicenseType);
        Assert.False(model.RawData.ContainsKey("license_type"));
        Assert.Null(model.PriceFilters);
        Assert.False(model.RawData.ContainsKey("price_filters"));
        Assert.Null(model.ThresholdOverrides);
        Assert.False(model.RawData.ContainsKey("threshold_overrides"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type =
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type =
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,

            BalanceAlertStatus = null,
            GroupingKeys = null,
            LicenseType = null,
            PriceFilters = null,
            ThresholdOverrides = null,
        };

        Assert.Null(model.BalanceAlertStatus);
        Assert.True(model.RawData.ContainsKey("balance_alert_status"));
        Assert.Null(model.GroupingKeys);
        Assert.True(model.RawData.ContainsKey("grouping_keys"));
        Assert.Null(model.LicenseType);
        Assert.True(model.RawData.ContainsKey("license_type"));
        Assert.Null(model.PriceFilters);
        Assert.True(model.RawData.ContainsKey("price_filters"));
        Assert.Null(model.ThresholdOverrides);
        Assert.True(model.RawData.ContainsKey("threshold_overrides"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type =
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,

            BalanceAlertStatus = null,
            GroupingKeys = null,
            LicenseType = null,
            PriceFilters = null,
            ThresholdOverrides = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type =
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ThresholdOverrides =
            [
                new()
                {
                    GroupValues = ["string"],
                    Thresholds = [new("value")],
                    GroupKeys = ["string"],
                },
            ],
        };

        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfiguration copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetricTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric
            {
                ID = "id",
            };

        string expectedID = "id";

        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric
            {
                ID = "id",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric
            {
                ID = "id",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";

        Assert.Equal(expectedID, deserialized.ID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric
            {
                ID = "id",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric
            {
                ID = "id",
            };

        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationMetric copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlanTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        string expectedID = "m2t5akQeh2obwxeU";
        string expectedExternalPlanID = "m2t5akQeh2obwxeU";
        string expectedName = "Example plan";
        string expectedPlanVersion = "plan_version";
        string expectedBillingEntityID = "billing_entity_id";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedExternalPlanID, model.ExternalPlanID);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPlanVersion, model.PlanVersion);
        Assert.Equal(expectedBillingEntityID, model.BillingEntityID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "m2t5akQeh2obwxeU";
        string expectedExternalPlanID = "m2t5akQeh2obwxeU";
        string expectedName = "Example plan";
        string expectedPlanVersion = "plan_version";
        string expectedBillingEntityID = "billing_entity_id";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedExternalPlanID, deserialized.ExternalPlanID);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPlanVersion, deserialized.PlanVersion);
        Assert.Equal(expectedBillingEntityID, deserialized.BillingEntityID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
        };

        Assert.Null(model.BillingEntityID);
        Assert.False(model.RawData.ContainsKey("billing_entity_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",

            BillingEntityID = null,
        };

        Assert.Null(model.BillingEntityID);
        Assert.True(model.RawData.ContainsKey("billing_entity_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",

            BillingEntityID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPlan copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        string expectedValue = "value";

        Assert.Equal(expectedValue, model.Value);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedValue = "value";

        Assert.Equal(expectedValue, deserialized.Value);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThreshold copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationTypeTest
    : TestBase
{
    [Theory]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.UsageExceeded
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CostExceeded
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.SpendExceeded
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached
    )]
    public void Validation_Works(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.UsageExceeded
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.CostExceeded
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.SpendExceeded
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached
    )]
    public void SerializationRoundtrip_Works(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatusTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        bool expectedInAlert = true;
        string expectedThresholdValue = "threshold_value";

        Assert.Equal(expectedInAlert, model.InAlert);
        Assert.Equal(expectedThresholdValue, model.ThresholdValue);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        bool expectedInAlert = true;
        string expectedThresholdValue = "threshold_value";

        Assert.Equal(expectedInAlert, deserialized.InAlert);
        Assert.Equal(expectedThresholdValue, deserialized.ThresholdValue);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationBalanceAlertStatus copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseTypeTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        string expectedID = "id";

        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";

        Assert.Equal(expectedID, deserialized.ID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationLicenseType copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
        > expectedField =
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID;
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > expectedOperator =
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes;
        List<string> expectedValues = ["string"];

        Assert.Equal(expectedField, model.Field);
        Assert.Equal(expectedOperator, model.Operator);
        Assert.Equal(expectedValues.Count, model.Values.Count);
        for (int i = 0; i < expectedValues.Count; i++)
        {
            Assert.Equal(expectedValues[i], model.Values[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
        > expectedField =
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID;
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > expectedOperator =
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes;
        List<string> expectedValues = ["string"];

        Assert.Equal(expectedField, deserialized.Field);
        Assert.Equal(expectedOperator, deserialized.Operator);
        Assert.Equal(expectedValues.Count, deserialized.Values.Count);
        for (int i = 0; i < expectedValues.Count; i++)
        {
            Assert.Equal(expectedValues[i], deserialized.Values[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilter copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterFieldTest
    : TestBase
{
    [Theory]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID
    )]
    public void Validation_Works(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID
    )]
    public void SerializationRoundtrip_Works(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperatorTest
    : TestBase
{
    [Theory]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes
    )]
    public void Validation_Works(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes
    )]
    [InlineData(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes
    )]
    public void SerializationRoundtrip_Works(
        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        List<string> expectedGroupValues = ["string"];
        List<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> expectedThresholds =
        [
            new("value"),
        ];
        List<string> expectedGroupKeys = ["string"];

        Assert.Equal(expectedGroupValues.Count, model.GroupValues.Count);
        for (int i = 0; i < expectedGroupValues.Count; i++)
        {
            Assert.Equal(expectedGroupValues[i], model.GroupValues[i]);
        }
        Assert.Equal(expectedThresholds.Count, model.Thresholds.Count);
        for (int i = 0; i < expectedThresholds.Count; i++)
        {
            Assert.Equal(expectedThresholds[i], model.Thresholds[i]);
        }
        Assert.NotNull(model.GroupKeys);
        Assert.Equal(expectedGroupKeys.Count, model.GroupKeys.Count);
        for (int i = 0; i < expectedGroupKeys.Count; i++)
        {
            Assert.Equal(expectedGroupKeys[i], model.GroupKeys[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<string> expectedGroupValues = ["string"];
        List<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> expectedThresholds =
        [
            new("value"),
        ];
        List<string> expectedGroupKeys = ["string"];

        Assert.Equal(expectedGroupValues.Count, deserialized.GroupValues.Count);
        for (int i = 0; i < expectedGroupValues.Count; i++)
        {
            Assert.Equal(expectedGroupValues[i], deserialized.GroupValues[i]);
        }
        Assert.Equal(expectedThresholds.Count, deserialized.Thresholds.Count);
        for (int i = 0; i < expectedThresholds.Count; i++)
        {
            Assert.Equal(expectedThresholds[i], deserialized.Thresholds[i]);
        }
        Assert.NotNull(deserialized.GroupKeys);
        Assert.Equal(expectedGroupKeys.Count, deserialized.GroupKeys.Count);
        for (int i = 0; i < expectedGroupKeys.Count; i++)
        {
            Assert.Equal(expectedGroupKeys[i], deserialized.GroupKeys[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
            };

        Assert.Null(model.GroupKeys);
        Assert.False(model.RawData.ContainsKey("group_keys"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],

                GroupKeys = null,
            };

        Assert.Null(model.GroupKeys);
        Assert.True(model.RawData.ContainsKey("group_keys"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],

                GroupKeys = null,
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverride copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        string expectedValue = "value";

        Assert.Equal(expectedValue, model.Value);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedValue = "value";

        Assert.Equal(expectedValue, deserialized.Value);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class GroupTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Group
        {
            AmountThreshold = "amount_threshold",
            EvaluatedAmount = "evaluated_amount",
            GroupValues = ["string"],
        };

        string expectedAmountThreshold = "amount_threshold";
        string expectedEvaluatedAmount = "evaluated_amount";
        List<string> expectedGroupValues = ["string"];

        Assert.Equal(expectedAmountThreshold, model.AmountThreshold);
        Assert.Equal(expectedEvaluatedAmount, model.EvaluatedAmount);
        Assert.Equal(expectedGroupValues.Count, model.GroupValues.Count);
        for (int i = 0; i < expectedGroupValues.Count; i++)
        {
            Assert.Equal(expectedGroupValues[i], model.GroupValues[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Group
        {
            AmountThreshold = "amount_threshold",
            EvaluatedAmount = "evaluated_amount",
            GroupValues = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Group>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Group
        {
            AmountThreshold = "amount_threshold",
            EvaluatedAmount = "evaluated_amount",
            GroupValues = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Group>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedAmountThreshold = "amount_threshold";
        string expectedEvaluatedAmount = "evaluated_amount";
        List<string> expectedGroupValues = ["string"];

        Assert.Equal(expectedAmountThreshold, deserialized.AmountThreshold);
        Assert.Equal(expectedEvaluatedAmount, deserialized.EvaluatedAmount);
        Assert.Equal(expectedGroupValues.Count, deserialized.GroupValues.Count);
        for (int i = 0; i < expectedGroupValues.Count; i++)
        {
            Assert.Equal(expectedGroupValues[i], deserialized.GroupValues[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Group
        {
            AmountThreshold = "amount_threshold",
            EvaluatedAmount = "evaluated_amount",
            GroupValues = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Group
        {
            AmountThreshold = "amount_threshold",
            EvaluatedAmount = "evaluated_amount",
            GroupValues = ["string"],
        };

        Group copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventSubscriptionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscription
        {
            ID = "VDGsT23osdLb84KD",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active,
        };

        string expectedID = "VDGsT23osdLb84KD";
        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        DateTimeOffset expectedEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        DateTimeOffset expectedStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus
        > expectedStatus = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedEndDate, model.EndDate);
        Assert.Equal(expectedPlan, model.Plan);
        Assert.Equal(expectedStartDate, model.StartDate);
        Assert.Equal(expectedStatus, model.Status);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscription
        {
            ID = "VDGsT23osdLb84KD",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventSubscription>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscription
        {
            ID = "VDGsT23osdLb84KD",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventSubscription>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "VDGsT23osdLb84KD";
        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        DateTimeOffset expectedEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        DateTimeOffset expectedStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus
        > expectedStatus = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedEndDate, deserialized.EndDate);
        Assert.Equal(expectedPlan, deserialized.Plan);
        Assert.Equal(expectedStartDate, deserialized.StartDate);
        Assert.Equal(expectedStatus, deserialized.Status);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscription
        {
            ID = "VDGsT23osdLb84KD",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscription
        {
            ID = "VDGsT23osdLb84KD",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active,
        };

        SubscriptionGroupedCostExceededWebhookEventSubscription copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventSubscriptionPlanTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string expectedID = "m2t5akQeh2obwxeU";
        string expectedExternalPlanID = "m2t5akQeh2obwxeU";
        string expectedName = "Example plan";
        string expectedBillingEntityID = "billing_entity_id";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedExternalPlanID, model.ExternalPlanID);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedBillingEntityID, model.BillingEntityID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "m2t5akQeh2obwxeU";
        string expectedExternalPlanID = "m2t5akQeh2obwxeU";
        string expectedName = "Example plan";
        string expectedBillingEntityID = "billing_entity_id";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedExternalPlanID, deserialized.ExternalPlanID);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedBillingEntityID, deserialized.BillingEntityID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
        };

        Assert.Null(model.BillingEntityID);
        Assert.False(model.RawData.ContainsKey("billing_entity_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",

            BillingEntityID = null,
        };

        Assert.Null(model.BillingEntityID);
        Assert.True(model.RawData.ContainsKey("billing_entity_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",

            BillingEntityID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        SubscriptionGroupedCostExceededWebhookEventSubscriptionPlan copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventSubscriptionStatusTest : TestBase
{
    [Theory]
    [InlineData(SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active)]
    [InlineData(SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Ended)]
    [InlineData(SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Upcoming)]
    public void Validation_Works(
        SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Active)]
    [InlineData(SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Ended)]
    [InlineData(SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus.Upcoming)]
    public void SerializationRoundtrip_Works(
        SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionGroupedCostExceededWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(SubscriptionGroupedCostExceededWebhookEventType.SubscriptionGroupedCostExceeded)]
    public void Validation_Works(SubscriptionGroupedCostExceededWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SubscriptionGroupedCostExceededWebhookEventType.SubscriptionGroupedCostExceeded)]
    public void SerializationRoundtrip_Works(
        SubscriptionGroupedCostExceededWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionGroupedCostExceededWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
