using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class SubscriptionInvoicingThresholdExceededWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionInvoicingThresholdExceededWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                EvaluatedAmount = "evaluated_amount",
                InvoiceID = "invoice_id",
                InvoicingThreshold = "invoicing_threshold",
                ThresholdInvoiceCreated = true,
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
                    SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionInvoicingThresholdExceededWebhookEventType.SubscriptionInvoicingThresholdExceeded,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle
        > expectedPayloadStyle =
            SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Expanded;
        SubscriptionInvoicingThresholdExceededWebhookEventProperties expectedProperties = new()
        {
            EvaluatedAmount = "evaluated_amount",
            InvoiceID = "invoice_id",
            InvoicingThreshold = "invoicing_threshold",
            ThresholdInvoiceCreated = true,
        };
        SubscriptionInvoicingThresholdExceededWebhookEventSubscription expectedSubscription = new()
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
            Status = SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active,
        };
        ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventType> expectedType =
            SubscriptionInvoicingThresholdExceededWebhookEventType.SubscriptionInvoicingThresholdExceeded;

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
        var model = new SubscriptionInvoicingThresholdExceededWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                EvaluatedAmount = "evaluated_amount",
                InvoiceID = "invoice_id",
                InvoicingThreshold = "invoicing_threshold",
                ThresholdInvoiceCreated = true,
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
                    SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionInvoicingThresholdExceededWebhookEventType.SubscriptionInvoicingThresholdExceeded,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionInvoicingThresholdExceededWebhookEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionInvoicingThresholdExceededWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                EvaluatedAmount = "evaluated_amount",
                InvoiceID = "invoice_id",
                InvoicingThreshold = "invoicing_threshold",
                ThresholdInvoiceCreated = true,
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
                    SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionInvoicingThresholdExceededWebhookEventType.SubscriptionInvoicingThresholdExceeded,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionInvoicingThresholdExceededWebhookEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle
        > expectedPayloadStyle =
            SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Expanded;
        SubscriptionInvoicingThresholdExceededWebhookEventProperties expectedProperties = new()
        {
            EvaluatedAmount = "evaluated_amount",
            InvoiceID = "invoice_id",
            InvoicingThreshold = "invoicing_threshold",
            ThresholdInvoiceCreated = true,
        };
        SubscriptionInvoicingThresholdExceededWebhookEventSubscription expectedSubscription = new()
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
            Status = SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active,
        };
        ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventType> expectedType =
            SubscriptionInvoicingThresholdExceededWebhookEventType.SubscriptionInvoicingThresholdExceeded;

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
        var model = new SubscriptionInvoicingThresholdExceededWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                EvaluatedAmount = "evaluated_amount",
                InvoiceID = "invoice_id",
                InvoicingThreshold = "invoicing_threshold",
                ThresholdInvoiceCreated = true,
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
                    SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionInvoicingThresholdExceededWebhookEventType.SubscriptionInvoicingThresholdExceeded,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionInvoicingThresholdExceededWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                EvaluatedAmount = "evaluated_amount",
                InvoiceID = "invoice_id",
                InvoicingThreshold = "invoicing_threshold",
                ThresholdInvoiceCreated = true,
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
                    SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active,
            },
            Type =
                SubscriptionInvoicingThresholdExceededWebhookEventType.SubscriptionInvoicingThresholdExceeded,
        };

        SubscriptionInvoicingThresholdExceededWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Expanded)]
    [InlineData(SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(
        SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Expanded)]
    [InlineData(SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionInvoicingThresholdExceededWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventProperties
        {
            EvaluatedAmount = "evaluated_amount",
            InvoiceID = "invoice_id",
            InvoicingThreshold = "invoicing_threshold",
            ThresholdInvoiceCreated = true,
        };

        string expectedEvaluatedAmount = "evaluated_amount";
        string expectedInvoiceID = "invoice_id";
        string expectedInvoicingThreshold = "invoicing_threshold";
        bool expectedThresholdInvoiceCreated = true;

        Assert.Equal(expectedEvaluatedAmount, model.EvaluatedAmount);
        Assert.Equal(expectedInvoiceID, model.InvoiceID);
        Assert.Equal(expectedInvoicingThreshold, model.InvoicingThreshold);
        Assert.Equal(expectedThresholdInvoiceCreated, model.ThresholdInvoiceCreated);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventProperties
        {
            EvaluatedAmount = "evaluated_amount",
            InvoiceID = "invoice_id",
            InvoicingThreshold = "invoicing_threshold",
            ThresholdInvoiceCreated = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionInvoicingThresholdExceededWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventProperties
        {
            EvaluatedAmount = "evaluated_amount",
            InvoiceID = "invoice_id",
            InvoicingThreshold = "invoicing_threshold",
            ThresholdInvoiceCreated = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionInvoicingThresholdExceededWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedEvaluatedAmount = "evaluated_amount";
        string expectedInvoiceID = "invoice_id";
        string expectedInvoicingThreshold = "invoicing_threshold";
        bool expectedThresholdInvoiceCreated = true;

        Assert.Equal(expectedEvaluatedAmount, deserialized.EvaluatedAmount);
        Assert.Equal(expectedInvoiceID, deserialized.InvoiceID);
        Assert.Equal(expectedInvoicingThreshold, deserialized.InvoicingThreshold);
        Assert.Equal(expectedThresholdInvoiceCreated, deserialized.ThresholdInvoiceCreated);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventProperties
        {
            EvaluatedAmount = "evaluated_amount",
            InvoiceID = "invoice_id",
            InvoicingThreshold = "invoicing_threshold",
            ThresholdInvoiceCreated = true,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventProperties
        {
            EvaluatedAmount = "evaluated_amount",
            InvoiceID = "invoice_id",
            InvoicingThreshold = "invoicing_threshold",
            ThresholdInvoiceCreated = true,
        };

        SubscriptionInvoicingThresholdExceededWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscription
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
            Status = SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active,
        };

        string expectedID = "VDGsT23osdLb84KD";
        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        DateTimeOffset expectedEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        DateTimeOffset expectedStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus
        > expectedStatus =
            SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active;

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
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscription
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
            Status = SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionInvoicingThresholdExceededWebhookEventSubscription>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscription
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
            Status = SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionInvoicingThresholdExceededWebhookEventSubscription>(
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
        SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        DateTimeOffset expectedStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus
        > expectedStatus =
            SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active;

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
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscription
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
            Status = SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscription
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
            Status = SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active,
        };

        SubscriptionInvoicingThresholdExceededWebhookEventSubscription copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlanTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan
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
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan>(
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
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan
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
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan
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
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan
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
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan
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
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan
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
        var model = new SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatusTest : TestBase
{
    [Theory]
    [InlineData(SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active)]
    [InlineData(SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Ended)]
    [InlineData(SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Upcoming)]
    public void Validation_Works(
        SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active)]
    [InlineData(SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Ended)]
    [InlineData(SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Upcoming)]
    public void SerializationRoundtrip_Works(
        SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionInvoicingThresholdExceededWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(
        SubscriptionInvoicingThresholdExceededWebhookEventType.SubscriptionInvoicingThresholdExceeded
    )]
    public void Validation_Works(SubscriptionInvoicingThresholdExceededWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        SubscriptionInvoicingThresholdExceededWebhookEventType.SubscriptionInvoicingThresholdExceeded
    )]
    public void SerializationRoundtrip_Works(
        SubscriptionInvoicingThresholdExceededWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
