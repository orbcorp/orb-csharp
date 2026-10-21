using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class InvoiceDueDateRecalculationCompletedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceDueDateRecalculationCompletedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                CompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type =
                InvoiceDueDateRecalculationCompletedWebhookEventType.InvoiceDueDateRecalculationCompleted,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle
        > expectedPayloadStyle =
            InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle.Expanded;
        InvoiceDueDateRecalculationCompletedWebhookEventProperties expectedProperties = new()
        {
            CompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventType> expectedType =
            InvoiceDueDateRecalculationCompletedWebhookEventType.InvoiceDueDateRecalculationCompleted;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceDueDateRecalculationCompletedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                CompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type =
                InvoiceDueDateRecalculationCompletedWebhookEventType.InvoiceDueDateRecalculationCompleted,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceDueDateRecalculationCompletedWebhookEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceDueDateRecalculationCompletedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                CompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type =
                InvoiceDueDateRecalculationCompletedWebhookEventType.InvoiceDueDateRecalculationCompleted,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceDueDateRecalculationCompletedWebhookEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle
        > expectedPayloadStyle =
            InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle.Expanded;
        InvoiceDueDateRecalculationCompletedWebhookEventProperties expectedProperties = new()
        {
            CompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventType> expectedType =
            InvoiceDueDateRecalculationCompletedWebhookEventType.InvoiceDueDateRecalculationCompleted;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceDueDateRecalculationCompletedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                CompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type =
                InvoiceDueDateRecalculationCompletedWebhookEventType.InvoiceDueDateRecalculationCompleted,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceDueDateRecalculationCompletedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                CompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type =
                InvoiceDueDateRecalculationCompletedWebhookEventType.InvoiceDueDateRecalculationCompleted,
        };

        InvoiceDueDateRecalculationCompletedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle.Expanded)]
    [InlineData(InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(
        InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle.Expanded)]
    [InlineData(InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class InvoiceDueDateRecalculationCompletedWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceDueDateRecalculationCompletedWebhookEventProperties
        {
            CompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        DateTimeOffset expectedCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedCompletedAt, model.CompletedAt);
        Assert.Equal(expectedStartedAt, model.StartedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceDueDateRecalculationCompletedWebhookEventProperties
        {
            CompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceDueDateRecalculationCompletedWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceDueDateRecalculationCompletedWebhookEventProperties
        {
            CompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceDueDateRecalculationCompletedWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedCompletedAt, deserialized.CompletedAt);
        Assert.Equal(expectedStartedAt, deserialized.StartedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceDueDateRecalculationCompletedWebhookEventProperties
        {
            CompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceDueDateRecalculationCompletedWebhookEventProperties
        {
            CompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        InvoiceDueDateRecalculationCompletedWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceDueDateRecalculationCompletedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(
        InvoiceDueDateRecalculationCompletedWebhookEventType.InvoiceDueDateRecalculationCompleted
    )]
    public void Validation_Works(InvoiceDueDateRecalculationCompletedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        InvoiceDueDateRecalculationCompletedWebhookEventType.InvoiceDueDateRecalculationCompleted
    )]
    public void SerializationRoundtrip_Works(
        InvoiceDueDateRecalculationCompletedWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
