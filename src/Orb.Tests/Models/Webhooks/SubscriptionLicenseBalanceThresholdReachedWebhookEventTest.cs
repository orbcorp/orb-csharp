using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Expanded,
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
                        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                Licenses =
                [
                    new()
                    {
                        ExternalLicenseID = "external_license_id",
                        LicenseTypeID = "license_type_id",
                        ThresholdPercentage = "threshold_percentage",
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
                Status =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventType.SubscriptionLicenseBalanceThresholdReached,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle
        > expectedPayloadStyle =
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Expanded;
        SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties expectedProperties = new()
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Licenses =
            [
                new()
                {
                    ExternalLicenseID = "external_license_id",
                    LicenseTypeID = "license_type_id",
                    ThresholdPercentage = "threshold_percentage",
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription expectedSubscription =
            new()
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
                Status =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active,
            };
        ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventType> expectedType =
            SubscriptionLicenseBalanceThresholdReachedWebhookEventType.SubscriptionLicenseBalanceThresholdReached;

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
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Expanded,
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
                        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                Licenses =
                [
                    new()
                    {
                        ExternalLicenseID = "external_license_id",
                        LicenseTypeID = "license_type_id",
                        ThresholdPercentage = "threshold_percentage",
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
                Status =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventType.SubscriptionLicenseBalanceThresholdReached,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Expanded,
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
                        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                Licenses =
                [
                    new()
                    {
                        ExternalLicenseID = "external_license_id",
                        LicenseTypeID = "license_type_id",
                        ThresholdPercentage = "threshold_percentage",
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
                Status =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventType.SubscriptionLicenseBalanceThresholdReached,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle
        > expectedPayloadStyle =
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Expanded;
        SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties expectedProperties = new()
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Licenses =
            [
                new()
                {
                    ExternalLicenseID = "external_license_id",
                    LicenseTypeID = "license_type_id",
                    ThresholdPercentage = "threshold_percentage",
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription expectedSubscription =
            new()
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
                Status =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active,
            };
        ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventType> expectedType =
            SubscriptionLicenseBalanceThresholdReachedWebhookEventType.SubscriptionLicenseBalanceThresholdReached;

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
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Expanded,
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
                        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                Licenses =
                [
                    new()
                    {
                        ExternalLicenseID = "external_license_id",
                        LicenseTypeID = "license_type_id",
                        ThresholdPercentage = "threshold_percentage",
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
                Status =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventType.SubscriptionLicenseBalanceThresholdReached,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Expanded,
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
                        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                Licenses =
                [
                    new()
                    {
                        ExternalLicenseID = "external_license_id",
                        LicenseTypeID = "license_type_id",
                        ThresholdPercentage = "threshold_percentage",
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
                Status =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventType.SubscriptionLicenseBalanceThresholdReached,
        };

        SubscriptionLicenseBalanceThresholdReachedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Expanded)]
    [InlineData(SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Expanded)]
    [InlineData(SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Licenses =
            [
                new()
                {
                    ExternalLicenseID = "external_license_id",
                    LicenseTypeID = "license_type_id",
                    ThresholdPercentage = "threshold_percentage",
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration expectedAlertConfiguration =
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        List<License> expectedLicenses =
        [
            new()
            {
                ExternalLicenseID = "external_license_id",
                LicenseTypeID = "license_type_id",
                ThresholdPercentage = "threshold_percentage",
            },
        ];
        DateTimeOffset expectedTimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedTimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedAlertConfiguration, model.AlertConfiguration);
        Assert.Equal(expectedLicenses.Count, model.Licenses.Count);
        for (int i = 0; i < expectedLicenses.Count; i++)
        {
            Assert.Equal(expectedLicenses[i], model.Licenses[i]);
        }
        Assert.Equal(expectedTimeframeEnd, model.TimeframeEnd);
        Assert.Equal(expectedTimeframeStart, model.TimeframeStart);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Licenses =
            [
                new()
                {
                    ExternalLicenseID = "external_license_id",
                    LicenseTypeID = "license_type_id",
                    ThresholdPercentage = "threshold_percentage",
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Licenses =
            [
                new()
                {
                    ExternalLicenseID = "external_license_id",
                    LicenseTypeID = "license_type_id",
                    ThresholdPercentage = "threshold_percentage",
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration expectedAlertConfiguration =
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        List<License> expectedLicenses =
        [
            new()
            {
                ExternalLicenseID = "external_license_id",
                LicenseTypeID = "license_type_id",
                ThresholdPercentage = "threshold_percentage",
            },
        ];
        DateTimeOffset expectedTimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedTimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedAlertConfiguration, deserialized.AlertConfiguration);
        Assert.Equal(expectedLicenses.Count, deserialized.Licenses.Count);
        for (int i = 0; i < expectedLicenses.Count; i++)
        {
            Assert.Equal(expectedLicenses[i], deserialized.Licenses[i]);
        }
        Assert.Equal(expectedTimeframeEnd, deserialized.TimeframeEnd);
        Assert.Equal(expectedTimeframeStart, deserialized.TimeframeStart);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Licenses =
            [
                new()
                {
                    ExternalLicenseID = "external_license_id",
                    LicenseTypeID = "license_type_id",
                    ThresholdPercentage = "threshold_percentage",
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
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Licenses =
            [
                new()
                {
                    ExternalLicenseID = "external_license_id",
                    LicenseTypeID = "license_type_id",
                    ThresholdPercentage = "threshold_percentage",
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        SubscriptionLicenseBalanceThresholdReachedWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric expectedMetric =
            new("id");
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan expectedPlan =
            new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            };
        SubscriptionMinified expectedSubscription = new("VDGsT23osdLb84KD");
        List<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold> expectedThresholds =
        [
            new("value"),
        ];
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType
        > expectedType =
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted;
        List<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus> expectedBalanceAlertStatus =
        [
            new() { InAlert = true, ThresholdValue = "threshold_value" },
        ];
        List<string> expectedGroupingKeys = ["string"];
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType expectedLicenseType =
            new("id");
        List<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter> expectedPriceFilters =
        [
            new()
            {
                Field =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        List<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride> expectedThresholdOverrides =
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
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration>(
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
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric expectedMetric =
            new("id");
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan expectedPlan =
            new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            };
        SubscriptionMinified expectedSubscription = new("VDGsT23osdLb84KD");
        List<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold> expectedThresholds =
        [
            new("value"),
        ];
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType
        > expectedType =
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted;
        List<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus> expectedBalanceAlertStatus =
        [
            new() { InAlert = true, ThresholdValue = "threshold_value" },
        ];
        List<string> expectedGroupingKeys = ["string"];
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType expectedLicenseType =
            new("id");
        List<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter> expectedPriceFilters =
        [
            new()
            {
                Field =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        List<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride> expectedThresholdOverrides =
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
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,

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
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,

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
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration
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
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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

        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfiguration copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetricTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric
            {
                ID = "id",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric
            {
                ID = "id",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric>(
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric
            {
                ID = "id",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric
            {
                ID = "id",
            };

        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationMetric copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlanTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan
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
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan>(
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
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan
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
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan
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
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan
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
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan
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
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan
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
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            };

        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPlan copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold>(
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThreshold copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationTypeTest
    : TestBase
{
    [Theory]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.UsageExceeded
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CostExceeded
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.SpendExceeded
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached
    )]
    public void Validation_Works(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.UsageExceeded
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.CostExceeded
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.SpendExceeded
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached
    )]
    public void SerializationRoundtrip_Works(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType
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
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatusTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>(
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseTypeTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType>(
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationLicenseType copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField
        > expectedField =
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID;
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > expectedOperator =
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes;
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField
        > expectedField =
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID;
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > expectedOperator =
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes;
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilter copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterFieldTest
    : TestBase
{
    [Theory]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID
    )]
    public void Validation_Works(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID
    )]
    public void SerializationRoundtrip_Works(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField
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
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperatorTest
    : TestBase
{
    [Theory]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes
    )]
    public void Validation_Works(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes
    )]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes
    )]
    public void SerializationRoundtrip_Works(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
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
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        List<string> expectedGroupValues = ["string"];
        List<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> expectedThresholds =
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<string> expectedGroupValues = ["string"];
        List<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> expectedThresholds =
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverride copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>(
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
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class LicenseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new License
        {
            ExternalLicenseID = "external_license_id",
            LicenseTypeID = "license_type_id",
            ThresholdPercentage = "threshold_percentage",
        };

        string expectedExternalLicenseID = "external_license_id";
        string expectedLicenseTypeID = "license_type_id";
        string expectedThresholdPercentage = "threshold_percentage";

        Assert.Equal(expectedExternalLicenseID, model.ExternalLicenseID);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.Equal(expectedThresholdPercentage, model.ThresholdPercentage);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new License
        {
            ExternalLicenseID = "external_license_id",
            LicenseTypeID = "license_type_id",
            ThresholdPercentage = "threshold_percentage",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<License>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new License
        {
            ExternalLicenseID = "external_license_id",
            LicenseTypeID = "license_type_id",
            ThresholdPercentage = "threshold_percentage",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<License>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedExternalLicenseID = "external_license_id";
        string expectedLicenseTypeID = "license_type_id";
        string expectedThresholdPercentage = "threshold_percentage";

        Assert.Equal(expectedExternalLicenseID, deserialized.ExternalLicenseID);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.Equal(expectedThresholdPercentage, deserialized.ThresholdPercentage);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new License
        {
            ExternalLicenseID = "external_license_id",
            LicenseTypeID = "license_type_id",
            ThresholdPercentage = "threshold_percentage",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new License
        {
            ExternalLicenseID = "external_license_id",
            LicenseTypeID = "license_type_id",
            ThresholdPercentage = "threshold_percentage",
        };

        License copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription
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
            Status =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active,
        };

        string expectedID = "VDGsT23osdLb84KD";
        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        DateTimeOffset expectedEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        DateTimeOffset expectedStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus
        > expectedStatus =
            SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active;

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
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription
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
            Status =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription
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
            Status =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription>(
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
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        DateTimeOffset expectedStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus
        > expectedStatus =
            SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active;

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
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription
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
            Status =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription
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
            Status =
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active,
        };

        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscription copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlanTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan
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
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan>(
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
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan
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
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan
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
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan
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
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan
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
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan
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
        var model = new SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionPlan copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatusTest : TestBase
{
    [Theory]
    [InlineData(SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active)]
    [InlineData(SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Ended)]
    [InlineData(SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Upcoming)]
    public void Validation_Works(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Active)]
    [InlineData(SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Ended)]
    [InlineData(SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus.Upcoming)]
    public void SerializationRoundtrip_Works(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus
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
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionLicenseBalanceThresholdReachedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventType.SubscriptionLicenseBalanceThresholdReached
    )]
    public void Validation_Works(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventType.SubscriptionLicenseBalanceThresholdReached
    )]
    public void SerializationRoundtrip_Works(
        SubscriptionLicenseBalanceThresholdReachedWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventType> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseBalanceThresholdReachedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
