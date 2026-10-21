using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class InvoiceInvoiceDateElapsedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = new()
            {
                ID = "id",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                InvoiceNumber = "invoice_number",
                Status = InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued,
                Subscription = new("VDGsT23osdLb84KD"),
            },
            PayloadStyle = InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Expanded,
            Properties = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
            Type = InvoiceInvoiceDateElapsedWebhookEventType.InvoiceInvoiceDateElapsed,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        InvoiceInvoiceDateElapsedWebhookEventInvoice expectedInvoice = new()
        {
            ID = "id",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            InvoiceNumber = "invoice_number",
            Status = InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued,
            Subscription = new("VDGsT23osdLb84KD"),
        };
        ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventPayloadStyle> expectedPayloadStyle =
            InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Expanded;
        InvoiceInvoiceDateElapsedWebhookEventProperties expectedProperties = new(
            DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")
        );
        ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventType> expectedType =
            InvoiceInvoiceDateElapsedWebhookEventType.InvoiceInvoiceDateElapsed;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedInvoice, model.Invoice);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = new()
            {
                ID = "id",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                InvoiceNumber = "invoice_number",
                Status = InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued,
                Subscription = new("VDGsT23osdLb84KD"),
            },
            PayloadStyle = InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Expanded,
            Properties = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
            Type = InvoiceInvoiceDateElapsedWebhookEventType.InvoiceInvoiceDateElapsed,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<InvoiceInvoiceDateElapsedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = new()
            {
                ID = "id",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                InvoiceNumber = "invoice_number",
                Status = InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued,
                Subscription = new("VDGsT23osdLb84KD"),
            },
            PayloadStyle = InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Expanded,
            Properties = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
            Type = InvoiceInvoiceDateElapsedWebhookEventType.InvoiceInvoiceDateElapsed,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<InvoiceInvoiceDateElapsedWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        InvoiceInvoiceDateElapsedWebhookEventInvoice expectedInvoice = new()
        {
            ID = "id",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            InvoiceNumber = "invoice_number",
            Status = InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued,
            Subscription = new("VDGsT23osdLb84KD"),
        };
        ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventPayloadStyle> expectedPayloadStyle =
            InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Expanded;
        InvoiceInvoiceDateElapsedWebhookEventProperties expectedProperties = new(
            DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")
        );
        ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventType> expectedType =
            InvoiceInvoiceDateElapsedWebhookEventType.InvoiceInvoiceDateElapsed;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedInvoice, deserialized.Invoice);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = new()
            {
                ID = "id",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                InvoiceNumber = "invoice_number",
                Status = InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued,
                Subscription = new("VDGsT23osdLb84KD"),
            },
            PayloadStyle = InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Expanded,
            Properties = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
            Type = InvoiceInvoiceDateElapsedWebhookEventType.InvoiceInvoiceDateElapsed,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = new()
            {
                ID = "id",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                InvoiceNumber = "invoice_number",
                Status = InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued,
                Subscription = new("VDGsT23osdLb84KD"),
            },
            PayloadStyle = InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Expanded,
            Properties = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
            Type = InvoiceInvoiceDateElapsedWebhookEventType.InvoiceInvoiceDateElapsed,
        };

        InvoiceInvoiceDateElapsedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceInvoiceDateElapsedWebhookEventInvoiceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEventInvoice
        {
            ID = "id",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            InvoiceNumber = "invoice_number",
            Status = InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued,
            Subscription = new("VDGsT23osdLb84KD"),
        };

        string expectedID = "id";
        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        string expectedInvoiceNumber = "invoice_number";
        ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus> expectedStatus =
            InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued;
        SubscriptionMinified expectedSubscription = new("VDGsT23osdLb84KD");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedInvoiceNumber, model.InvoiceNumber);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSubscription, model.Subscription);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEventInvoice
        {
            ID = "id",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            InvoiceNumber = "invoice_number",
            Status = InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued,
            Subscription = new("VDGsT23osdLb84KD"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<InvoiceInvoiceDateElapsedWebhookEventInvoice>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEventInvoice
        {
            ID = "id",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            InvoiceNumber = "invoice_number",
            Status = InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued,
            Subscription = new("VDGsT23osdLb84KD"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<InvoiceInvoiceDateElapsedWebhookEventInvoice>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        string expectedInvoiceNumber = "invoice_number";
        ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus> expectedStatus =
            InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued;
        SubscriptionMinified expectedSubscription = new("VDGsT23osdLb84KD");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedInvoiceNumber, deserialized.InvoiceNumber);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSubscription, deserialized.Subscription);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEventInvoice
        {
            ID = "id",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            InvoiceNumber = "invoice_number",
            Status = InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued,
            Subscription = new("VDGsT23osdLb84KD"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEventInvoice
        {
            ID = "id",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            InvoiceNumber = "invoice_number",
            Status = InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued,
            Subscription = new("VDGsT23osdLb84KD"),
        };

        InvoiceInvoiceDateElapsedWebhookEventInvoice copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceInvoiceDateElapsedWebhookEventInvoiceStatusTest : TestBase
{
    [Theory]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued)]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Paid)]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Synced)]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Void)]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Draft)]
    public void Validation_Works(InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued)]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Paid)]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Synced)]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Void)]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Draft)]
    public void SerializationRoundtrip_Works(
        InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class InvoiceInvoiceDateElapsedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Expanded)]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(InvoiceInvoiceDateElapsedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Expanded)]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        InvoiceInvoiceDateElapsedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class InvoiceInvoiceDateElapsedWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEventProperties
        {
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        DateTimeOffset expectedInvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedInvoiceDate, model.InvoiceDate);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEventProperties
        {
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceInvoiceDateElapsedWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEventProperties
        {
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceInvoiceDateElapsedWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedInvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedInvoiceDate, deserialized.InvoiceDate);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEventProperties
        {
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceInvoiceDateElapsedWebhookEventProperties
        {
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        InvoiceInvoiceDateElapsedWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceInvoiceDateElapsedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventType.InvoiceInvoiceDateElapsed)]
    public void Validation_Works(InvoiceInvoiceDateElapsedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(InvoiceInvoiceDateElapsedWebhookEventType.InvoiceInvoiceDateElapsed)]
    public void SerializationRoundtrip_Works(InvoiceInvoiceDateElapsedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
