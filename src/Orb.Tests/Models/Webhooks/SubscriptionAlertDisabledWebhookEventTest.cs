using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;
using Models = Orb.Models;

namespace Orb.Tests.Models.Webhooks;

public class SubscriptionAlertDisabledWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionAlertDisabledWebhookEventPayloadStyle.Expanded,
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
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                Cardinality = 0,
                CardinalityLimit = 0,
                Reason = Reason.User,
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
                Status = SubscriptionStatus.Active,
            },
            Type = SubscriptionAlertDisabledWebhookEventType.SubscriptionAlertDisabled,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, SubscriptionAlertDisabledWebhookEventPayloadStyle> expectedPayloadStyle =
            SubscriptionAlertDisabledWebhookEventPayloadStyle.Expanded;
        SubscriptionAlertDisabledWebhookEventProperties expectedProperties = new()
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
                    SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Cardinality = 0,
            CardinalityLimit = 0,
            Reason = Reason.User,
        };
        Subscription expectedSubscription = new()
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
            Status = SubscriptionStatus.Active,
        };
        ApiEnum<string, SubscriptionAlertDisabledWebhookEventType> expectedType =
            SubscriptionAlertDisabledWebhookEventType.SubscriptionAlertDisabled;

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
        var model = new SubscriptionAlertDisabledWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionAlertDisabledWebhookEventPayloadStyle.Expanded,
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
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                Cardinality = 0,
                CardinalityLimit = 0,
                Reason = Reason.User,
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
                Status = SubscriptionStatus.Active,
            },
            Type = SubscriptionAlertDisabledWebhookEventType.SubscriptionAlertDisabled,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionAlertDisabledWebhookEventPayloadStyle.Expanded,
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
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                Cardinality = 0,
                CardinalityLimit = 0,
                Reason = Reason.User,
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
                Status = SubscriptionStatus.Active,
            },
            Type = SubscriptionAlertDisabledWebhookEventType.SubscriptionAlertDisabled,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, SubscriptionAlertDisabledWebhookEventPayloadStyle> expectedPayloadStyle =
            SubscriptionAlertDisabledWebhookEventPayloadStyle.Expanded;
        SubscriptionAlertDisabledWebhookEventProperties expectedProperties = new()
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
                    SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Cardinality = 0,
            CardinalityLimit = 0,
            Reason = Reason.User,
        };
        Subscription expectedSubscription = new()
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
            Status = SubscriptionStatus.Active,
        };
        ApiEnum<string, SubscriptionAlertDisabledWebhookEventType> expectedType =
            SubscriptionAlertDisabledWebhookEventType.SubscriptionAlertDisabled;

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
        var model = new SubscriptionAlertDisabledWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionAlertDisabledWebhookEventPayloadStyle.Expanded,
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
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                Cardinality = 0,
                CardinalityLimit = 0,
                Reason = Reason.User,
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
                Status = SubscriptionStatus.Active,
            },
            Type = SubscriptionAlertDisabledWebhookEventType.SubscriptionAlertDisabled,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionAlertDisabledWebhookEventPayloadStyle.Expanded,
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
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                Cardinality = 0,
                CardinalityLimit = 0,
                Reason = Reason.User,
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
                Status = SubscriptionStatus.Active,
            },
            Type = SubscriptionAlertDisabledWebhookEventType.SubscriptionAlertDisabled,
        };

        SubscriptionAlertDisabledWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionAlertDisabledWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(SubscriptionAlertDisabledWebhookEventPayloadStyle.Expanded)]
    [InlineData(SubscriptionAlertDisabledWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(SubscriptionAlertDisabledWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionAlertDisabledWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionAlertDisabledWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SubscriptionAlertDisabledWebhookEventPayloadStyle.Expanded)]
    [InlineData(SubscriptionAlertDisabledWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        SubscriptionAlertDisabledWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionAlertDisabledWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionAlertDisabledWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionAlertDisabledWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionAlertDisabledWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionAlertDisabledWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventProperties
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
                    SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Cardinality = 0,
            CardinalityLimit = 0,
            Reason = Reason.User,
        };

        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration expectedAlertConfiguration =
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
                    SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        long expectedCardinality = 0;
        long expectedCardinalityLimit = 0;
        ApiEnum<string, Reason> expectedReason = Reason.User;

        Assert.Equal(expectedAlertConfiguration, model.AlertConfiguration);
        Assert.Equal(expectedCardinality, model.Cardinality);
        Assert.Equal(expectedCardinalityLimit, model.CardinalityLimit);
        Assert.Equal(expectedReason, model.Reason);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventProperties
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
                    SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Cardinality = 0,
            CardinalityLimit = 0,
            Reason = Reason.User,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventProperties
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
                    SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Cardinality = 0,
            CardinalityLimit = 0,
            Reason = Reason.User,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration expectedAlertConfiguration =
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
                    SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        long expectedCardinality = 0;
        long expectedCardinalityLimit = 0;
        ApiEnum<string, Reason> expectedReason = Reason.User;

        Assert.Equal(expectedAlertConfiguration, deserialized.AlertConfiguration);
        Assert.Equal(expectedCardinality, deserialized.Cardinality);
        Assert.Equal(expectedCardinalityLimit, deserialized.CardinalityLimit);
        Assert.Equal(expectedReason, deserialized.Reason);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventProperties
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
                    SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Cardinality = 0,
            CardinalityLimit = 0,
            Reason = Reason.User,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventProperties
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
                    SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            Cardinality = 0,
            CardinalityLimit = 0,
            Reason = Reason.User,
        };

        SubscriptionAlertDisabledWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration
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
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        Models::CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        bool expectedEnabled = true;
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationMetric expectedMetric =
            new("id");
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };
        Models::SubscriptionMinified expectedSubscription = new("VDGsT23osdLb84KD");
        List<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThreshold> expectedThresholds =
        [
            new("value"),
        ];
        ApiEnum<
            string,
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType
        > expectedType =
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted;
        List<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationBalanceAlertStatus> expectedBalanceAlertStatus =
        [
            new() { InAlert = true, ThresholdValue = "threshold_value" },
        ];
        List<string> expectedGroupingKeys = ["string"];
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationLicenseType expectedLicenseType =
            new("id");
        List<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilter> expectedPriceFilters =
        [
            new()
            {
                Field =
                    SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        List<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride> expectedThresholdOverrides =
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration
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
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration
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
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "XuxCbt7x9L82yyeF";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "currency";
        Models::CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        bool expectedEnabled = true;
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationMetric expectedMetric =
            new("id");
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };
        Models::SubscriptionMinified expectedSubscription = new("VDGsT23osdLb84KD");
        List<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThreshold> expectedThresholds =
        [
            new("value"),
        ];
        ApiEnum<
            string,
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType
        > expectedType =
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted;
        List<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationBalanceAlertStatus> expectedBalanceAlertStatus =
        [
            new() { InAlert = true, ThresholdValue = "threshold_value" },
        ];
        List<string> expectedGroupingKeys = ["string"];
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationLicenseType expectedLicenseType =
            new("id");
        List<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilter> expectedPriceFilters =
        [
            new()
            {
                Field =
                    SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        List<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride> expectedThresholdOverrides =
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration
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
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration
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
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration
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
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration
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
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,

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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration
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
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,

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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration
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
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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

        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfiguration copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationMetricTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationMetric
        {
            ID = "id",
        };

        string expectedID = "id";

        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationMetric
        {
            ID = "id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationMetric>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationMetric
        {
            ID = "id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationMetric>(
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationMetric
        {
            ID = "id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationMetric
        {
            ID = "id",
        };

        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationMetric copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlanTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan>(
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPlan copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThreshold
        {
            Value = "value",
        };

        string expectedValue = "value";

        Assert.Equal(expectedValue, model.Value);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThreshold
        {
            Value = "value",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThreshold>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThreshold
        {
            Value = "value",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThreshold>(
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThreshold
        {
            Value = "value",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThreshold
        {
            Value = "value",
        };

        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThreshold copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationTypeTest : TestBase
{
    [Theory]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.UsageExceeded
    )]
    [InlineData(SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CostExceeded)]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.SpendExceeded
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached
    )]
    public void Validation_Works(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.UsageExceeded
    )]
    [InlineData(SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.CostExceeded)]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.SpendExceeded
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached
    )]
    public void SerializationRoundtrip_Works(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationBalanceAlertStatusTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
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
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>(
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
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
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
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationBalanceAlertStatus copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationLicenseTypeTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationLicenseType
        {
            ID = "id",
        };

        string expectedID = "id";

        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationLicenseType
        {
            ID = "id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationLicenseType>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationLicenseType
        {
            ID = "id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationLicenseType>(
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationLicenseType
        {
            ID = "id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationLicenseType
        {
            ID = "id",
        };

        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationLicenseType copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilter
        {
            Field =
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
            Operator =
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
            Values = ["string"],
        };

        ApiEnum<
            string,
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField
        > expectedField =
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID;
        ApiEnum<
            string,
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > expectedOperator =
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes;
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilter
        {
            Field =
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
            Operator =
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
            Values = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilter>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilter
        {
            Field =
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
            Operator =
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
            Values = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilter>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField
        > expectedField =
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID;
        ApiEnum<
            string,
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > expectedOperator =
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes;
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
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilter
        {
            Field =
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
            Operator =
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
            Values = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilter
        {
            Field =
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
            Operator =
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
            Values = ["string"],
        };

        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilter copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterFieldTest
    : TestBase
{
    [Theory]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID
    )]
    public void Validation_Works(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID
    )]
    public void SerializationRoundtrip_Works(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField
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
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperatorTest
    : TestBase
{
    [Theory]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes
    )]
    public void Validation_Works(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes
    )]
    [InlineData(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes
    )]
    public void SerializationRoundtrip_Works(
        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator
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
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverrideTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        List<string> expectedGroupValues = ["string"];
        List<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> expectedThresholds =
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
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<string> expectedGroupValues = ["string"];
        List<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> expectedThresholds =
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
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride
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
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride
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
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride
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
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride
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
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride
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
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverride copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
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
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>(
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
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class ReasonTest : TestBase
{
    [Theory]
    [InlineData(Reason.User)]
    [InlineData(Reason.SystemCardinalityLimit)]
    public void Validation_Works(Reason rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Reason> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Reason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Reason.User)]
    [InlineData(Reason.SystemCardinalityLimit)]
    public void SerializationRoundtrip_Works(Reason rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Reason> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Reason>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Reason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Reason>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscription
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
            Status = SubscriptionStatus.Active,
        };

        string expectedID = "VDGsT23osdLb84KD";
        Models::CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        DateTimeOffset expectedEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        SubscriptionPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        DateTimeOffset expectedStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, SubscriptionStatus> expectedStatus = SubscriptionStatus.Active;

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
        var model = new Subscription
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
            Status = SubscriptionStatus.Active,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscription>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscription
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
            Status = SubscriptionStatus.Active,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscription>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "VDGsT23osdLb84KD";
        Models::CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        DateTimeOffset expectedEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        SubscriptionPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        DateTimeOffset expectedStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, SubscriptionStatus> expectedStatus = SubscriptionStatus.Active;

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
        var model = new Subscription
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
            Status = SubscriptionStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscription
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
            Status = SubscriptionStatus.Active,
        };

        Subscription copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionPlanTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionPlan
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
        var model = new SubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionPlan>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionPlan>(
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
        var model = new SubscriptionPlan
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
        var model = new SubscriptionPlan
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
        var model = new SubscriptionPlan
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
        var model = new SubscriptionPlan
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
        var model = new SubscriptionPlan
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
        var model = new SubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        SubscriptionPlan copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionStatusTest : TestBase
{
    [Theory]
    [InlineData(SubscriptionStatus.Active)]
    [InlineData(SubscriptionStatus.Ended)]
    [InlineData(SubscriptionStatus.Upcoming)]
    public void Validation_Works(SubscriptionStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SubscriptionStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SubscriptionStatus.Active)]
    [InlineData(SubscriptionStatus.Ended)]
    [InlineData(SubscriptionStatus.Upcoming)]
    public void SerializationRoundtrip_Works(SubscriptionStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SubscriptionStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SubscriptionStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SubscriptionStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionAlertDisabledWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(SubscriptionAlertDisabledWebhookEventType.SubscriptionAlertDisabled)]
    public void Validation_Works(SubscriptionAlertDisabledWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionAlertDisabledWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionAlertDisabledWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SubscriptionAlertDisabledWebhookEventType.SubscriptionAlertDisabled)]
    public void SerializationRoundtrip_Works(SubscriptionAlertDisabledWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionAlertDisabledWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionAlertDisabledWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionAlertDisabledWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionAlertDisabledWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
