using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class InvoiceCostDataExportedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceCostDataExportedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = "invoice",
            PayloadStyle = InvoiceCostDataExportedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                S3Bucket = "s3_bucket",
                S3Key = "s3_key",
            },
            Type = InvoiceCostDataExportedWebhookEventType.InvoiceCostDataExported,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedInvoice = "invoice";
        ApiEnum<string, InvoiceCostDataExportedWebhookEventPayloadStyle> expectedPayloadStyle =
            InvoiceCostDataExportedWebhookEventPayloadStyle.Expanded;
        InvoiceCostDataExportedWebhookEventProperties expectedProperties = new()
        {
            ExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            S3Bucket = "s3_bucket",
            S3Key = "s3_key",
        };
        ApiEnum<string, InvoiceCostDataExportedWebhookEventType> expectedType =
            InvoiceCostDataExportedWebhookEventType.InvoiceCostDataExported;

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
        var model = new InvoiceCostDataExportedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = "invoice",
            PayloadStyle = InvoiceCostDataExportedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                S3Bucket = "s3_bucket",
                S3Key = "s3_key",
            },
            Type = InvoiceCostDataExportedWebhookEventType.InvoiceCostDataExported,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<InvoiceCostDataExportedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceCostDataExportedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = "invoice",
            PayloadStyle = InvoiceCostDataExportedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                S3Bucket = "s3_bucket",
                S3Key = "s3_key",
            },
            Type = InvoiceCostDataExportedWebhookEventType.InvoiceCostDataExported,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<InvoiceCostDataExportedWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedInvoice = "invoice";
        ApiEnum<string, InvoiceCostDataExportedWebhookEventPayloadStyle> expectedPayloadStyle =
            InvoiceCostDataExportedWebhookEventPayloadStyle.Expanded;
        InvoiceCostDataExportedWebhookEventProperties expectedProperties = new()
        {
            ExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            S3Bucket = "s3_bucket",
            S3Key = "s3_key",
        };
        ApiEnum<string, InvoiceCostDataExportedWebhookEventType> expectedType =
            InvoiceCostDataExportedWebhookEventType.InvoiceCostDataExported;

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
        var model = new InvoiceCostDataExportedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = "invoice",
            PayloadStyle = InvoiceCostDataExportedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                S3Bucket = "s3_bucket",
                S3Key = "s3_key",
            },
            Type = InvoiceCostDataExportedWebhookEventType.InvoiceCostDataExported,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceCostDataExportedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = "invoice",
            PayloadStyle = InvoiceCostDataExportedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                S3Bucket = "s3_bucket",
                S3Key = "s3_key",
            },
            Type = InvoiceCostDataExportedWebhookEventType.InvoiceCostDataExported,
        };

        InvoiceCostDataExportedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceCostDataExportedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(InvoiceCostDataExportedWebhookEventPayloadStyle.Expanded)]
    [InlineData(InvoiceCostDataExportedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(InvoiceCostDataExportedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceCostDataExportedWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceCostDataExportedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(InvoiceCostDataExportedWebhookEventPayloadStyle.Expanded)]
    [InlineData(InvoiceCostDataExportedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        InvoiceCostDataExportedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceCostDataExportedWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceCostDataExportedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceCostDataExportedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceCostDataExportedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class InvoiceCostDataExportedWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceCostDataExportedWebhookEventProperties
        {
            ExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            S3Bucket = "s3_bucket",
            S3Key = "s3_key",
        };

        DateTimeOffset expectedExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedS3Bucket = "s3_bucket";
        string expectedS3Key = "s3_key";

        Assert.Equal(expectedExportedDate, model.ExportedDate);
        Assert.Equal(expectedS3Bucket, model.S3Bucket);
        Assert.Equal(expectedS3Key, model.S3Key);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceCostDataExportedWebhookEventProperties
        {
            ExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            S3Bucket = "s3_bucket",
            S3Key = "s3_key",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceCostDataExportedWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceCostDataExportedWebhookEventProperties
        {
            ExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            S3Bucket = "s3_bucket",
            S3Key = "s3_key",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceCostDataExportedWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedS3Bucket = "s3_bucket";
        string expectedS3Key = "s3_key";

        Assert.Equal(expectedExportedDate, deserialized.ExportedDate);
        Assert.Equal(expectedS3Bucket, deserialized.S3Bucket);
        Assert.Equal(expectedS3Key, deserialized.S3Key);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceCostDataExportedWebhookEventProperties
        {
            ExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            S3Bucket = "s3_bucket",
            S3Key = "s3_key",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceCostDataExportedWebhookEventProperties
        {
            ExportedDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            S3Bucket = "s3_bucket",
            S3Key = "s3_key",
        };

        InvoiceCostDataExportedWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceCostDataExportedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(InvoiceCostDataExportedWebhookEventType.InvoiceCostDataExported)]
    public void Validation_Works(InvoiceCostDataExportedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceCostDataExportedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceCostDataExportedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(InvoiceCostDataExportedWebhookEventType.InvoiceCostDataExported)]
    public void SerializationRoundtrip_Works(InvoiceCostDataExportedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceCostDataExportedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceCostDataExportedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceCostDataExportedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceCostDataExportedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
