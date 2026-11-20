using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class SubscriptionLicenseAllocationResetWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionLicenseAllocationResetWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ResetAllocations =
                [
                    new()
                    {
                        AllocationAmount = "allocation_amount",
                        LicenseTypeID = "license_type_id",
                        PricingUnitID = "pricing_unit_id",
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
                Status = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionLicenseAllocationResetWebhookEventType.SubscriptionLicenseAllocationReset,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionLicenseAllocationResetWebhookEventPayloadStyle
        > expectedPayloadStyle =
            SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Expanded;
        SubscriptionLicenseAllocationResetWebhookEventProperties expectedProperties = new()
        {
            ResetAllocations =
            [
                new()
                {
                    AllocationAmount = "allocation_amount",
                    LicenseTypeID = "license_type_id",
                    PricingUnitID = "pricing_unit_id",
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        SubscriptionLicenseAllocationResetWebhookEventSubscription expectedSubscription = new()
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
            Status = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active,
        };
        ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventType> expectedType =
            SubscriptionLicenseAllocationResetWebhookEventType.SubscriptionLicenseAllocationReset;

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
        var model = new SubscriptionLicenseAllocationResetWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ResetAllocations =
                [
                    new()
                    {
                        AllocationAmount = "allocation_amount",
                        LicenseTypeID = "license_type_id",
                        PricingUnitID = "pricing_unit_id",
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
                Status = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionLicenseAllocationResetWebhookEventType.SubscriptionLicenseAllocationReset,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseAllocationResetWebhookEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionLicenseAllocationResetWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ResetAllocations =
                [
                    new()
                    {
                        AllocationAmount = "allocation_amount",
                        LicenseTypeID = "license_type_id",
                        PricingUnitID = "pricing_unit_id",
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
                Status = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionLicenseAllocationResetWebhookEventType.SubscriptionLicenseAllocationReset,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseAllocationResetWebhookEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionLicenseAllocationResetWebhookEventPayloadStyle
        > expectedPayloadStyle =
            SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Expanded;
        SubscriptionLicenseAllocationResetWebhookEventProperties expectedProperties = new()
        {
            ResetAllocations =
            [
                new()
                {
                    AllocationAmount = "allocation_amount",
                    LicenseTypeID = "license_type_id",
                    PricingUnitID = "pricing_unit_id",
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        SubscriptionLicenseAllocationResetWebhookEventSubscription expectedSubscription = new()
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
            Status = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active,
        };
        ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventType> expectedType =
            SubscriptionLicenseAllocationResetWebhookEventType.SubscriptionLicenseAllocationReset;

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
        var model = new SubscriptionLicenseAllocationResetWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ResetAllocations =
                [
                    new()
                    {
                        AllocationAmount = "allocation_amount",
                        LicenseTypeID = "license_type_id",
                        PricingUnitID = "pricing_unit_id",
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
                Status = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionLicenseAllocationResetWebhookEventType.SubscriptionLicenseAllocationReset,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionLicenseAllocationResetWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ResetAllocations =
                [
                    new()
                    {
                        AllocationAmount = "allocation_amount",
                        LicenseTypeID = "license_type_id",
                        PricingUnitID = "pricing_unit_id",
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
                Status = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionLicenseAllocationResetWebhookEventType.SubscriptionLicenseAllocationReset,
        };

        SubscriptionLicenseAllocationResetWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseAllocationResetWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Expanded)]
    [InlineData(SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(
        SubscriptionLicenseAllocationResetWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventPayloadStyle> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Expanded)]
    [InlineData(SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        SubscriptionLicenseAllocationResetWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventPayloadStyle> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionLicenseAllocationResetWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionLicenseAllocationResetWebhookEventProperties
        {
            ResetAllocations =
            [
                new()
                {
                    AllocationAmount = "allocation_amount",
                    LicenseTypeID = "license_type_id",
                    PricingUnitID = "pricing_unit_id",
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        List<ResetAllocation> expectedResetAllocations =
        [
            new()
            {
                AllocationAmount = "allocation_amount",
                LicenseTypeID = "license_type_id",
                PricingUnitID = "pricing_unit_id",
            },
        ];
        DateTimeOffset expectedTimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedTimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedResetAllocations.Count, model.ResetAllocations.Count);
        for (int i = 0; i < expectedResetAllocations.Count; i++)
        {
            Assert.Equal(expectedResetAllocations[i], model.ResetAllocations[i]);
        }
        Assert.Equal(expectedTimeframeEnd, model.TimeframeEnd);
        Assert.Equal(expectedTimeframeStart, model.TimeframeStart);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionLicenseAllocationResetWebhookEventProperties
        {
            ResetAllocations =
            [
                new()
                {
                    AllocationAmount = "allocation_amount",
                    LicenseTypeID = "license_type_id",
                    PricingUnitID = "pricing_unit_id",
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseAllocationResetWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionLicenseAllocationResetWebhookEventProperties
        {
            ResetAllocations =
            [
                new()
                {
                    AllocationAmount = "allocation_amount",
                    LicenseTypeID = "license_type_id",
                    PricingUnitID = "pricing_unit_id",
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseAllocationResetWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<ResetAllocation> expectedResetAllocations =
        [
            new()
            {
                AllocationAmount = "allocation_amount",
                LicenseTypeID = "license_type_id",
                PricingUnitID = "pricing_unit_id",
            },
        ];
        DateTimeOffset expectedTimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedTimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedResetAllocations.Count, deserialized.ResetAllocations.Count);
        for (int i = 0; i < expectedResetAllocations.Count; i++)
        {
            Assert.Equal(expectedResetAllocations[i], deserialized.ResetAllocations[i]);
        }
        Assert.Equal(expectedTimeframeEnd, deserialized.TimeframeEnd);
        Assert.Equal(expectedTimeframeStart, deserialized.TimeframeStart);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SubscriptionLicenseAllocationResetWebhookEventProperties
        {
            ResetAllocations =
            [
                new()
                {
                    AllocationAmount = "allocation_amount",
                    LicenseTypeID = "license_type_id",
                    PricingUnitID = "pricing_unit_id",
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
        var model = new SubscriptionLicenseAllocationResetWebhookEventProperties
        {
            ResetAllocations =
            [
                new()
                {
                    AllocationAmount = "allocation_amount",
                    LicenseTypeID = "license_type_id",
                    PricingUnitID = "pricing_unit_id",
                },
            ],
            TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        SubscriptionLicenseAllocationResetWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ResetAllocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ResetAllocation
        {
            AllocationAmount = "allocation_amount",
            LicenseTypeID = "license_type_id",
            PricingUnitID = "pricing_unit_id",
        };

        string expectedAllocationAmount = "allocation_amount";
        string expectedLicenseTypeID = "license_type_id";
        string expectedPricingUnitID = "pricing_unit_id";

        Assert.Equal(expectedAllocationAmount, model.AllocationAmount);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.Equal(expectedPricingUnitID, model.PricingUnitID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ResetAllocation
        {
            AllocationAmount = "allocation_amount",
            LicenseTypeID = "license_type_id",
            PricingUnitID = "pricing_unit_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ResetAllocation>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ResetAllocation
        {
            AllocationAmount = "allocation_amount",
            LicenseTypeID = "license_type_id",
            PricingUnitID = "pricing_unit_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ResetAllocation>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAllocationAmount = "allocation_amount";
        string expectedLicenseTypeID = "license_type_id";
        string expectedPricingUnitID = "pricing_unit_id";

        Assert.Equal(expectedAllocationAmount, deserialized.AllocationAmount);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.Equal(expectedPricingUnitID, deserialized.PricingUnitID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ResetAllocation
        {
            AllocationAmount = "allocation_amount",
            LicenseTypeID = "license_type_id",
            PricingUnitID = "pricing_unit_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ResetAllocation
        {
            AllocationAmount = "allocation_amount",
            LicenseTypeID = "license_type_id",
            PricingUnitID = "pricing_unit_id",
        };

        ResetAllocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseAllocationResetWebhookEventSubscriptionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscription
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
            Status = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active,
        };

        string expectedID = "VDGsT23osdLb84KD";
        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        DateTimeOffset expectedEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        DateTimeOffset expectedStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus
        > expectedStatus = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active;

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
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscription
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
            Status = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseAllocationResetWebhookEventSubscription>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscription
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
            Status = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseAllocationResetWebhookEventSubscription>(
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
        SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        DateTimeOffset expectedStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus
        > expectedStatus = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active;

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
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscription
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
            Status = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscription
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
            Status = SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active,
        };

        SubscriptionLicenseAllocationResetWebhookEventSubscription copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlanTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan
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
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan>(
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
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan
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
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan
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
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan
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
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan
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
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan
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
        var model = new SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatusTest : TestBase
{
    [Theory]
    [InlineData(SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active)]
    [InlineData(SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Ended)]
    [InlineData(SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Upcoming)]
    public void Validation_Works(
        SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active)]
    [InlineData(SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Ended)]
    [InlineData(SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Upcoming)]
    public void SerializationRoundtrip_Works(
        SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionLicenseAllocationResetWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(
        SubscriptionLicenseAllocationResetWebhookEventType.SubscriptionLicenseAllocationReset
    )]
    public void Validation_Works(SubscriptionLicenseAllocationResetWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        SubscriptionLicenseAllocationResetWebhookEventType.SubscriptionLicenseAllocationReset
    )]
    public void SerializationRoundtrip_Works(
        SubscriptionLicenseAllocationResetWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
