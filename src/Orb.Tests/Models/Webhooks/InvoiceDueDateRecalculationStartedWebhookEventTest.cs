using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class InvoiceDueDateRecalculationStartedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceDueDateRecalculationStartedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Expanded,
            Properties = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
            Type =
                InvoiceDueDateRecalculationStartedWebhookEventType.InvoiceDueDateRecalculationStarted,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle
        > expectedPayloadStyle =
            InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Expanded;
        InvoiceDueDateRecalculationStartedWebhookEventProperties expectedProperties = new(
            DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")
        );
        ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventType> expectedType =
            InvoiceDueDateRecalculationStartedWebhookEventType.InvoiceDueDateRecalculationStarted;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceDueDateRecalculationStartedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Expanded,
            Properties = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
            Type =
                InvoiceDueDateRecalculationStartedWebhookEventType.InvoiceDueDateRecalculationStarted,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceDueDateRecalculationStartedWebhookEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceDueDateRecalculationStartedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Expanded,
            Properties = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
            Type =
                InvoiceDueDateRecalculationStartedWebhookEventType.InvoiceDueDateRecalculationStarted,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceDueDateRecalculationStartedWebhookEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle
        > expectedPayloadStyle =
            InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Expanded;
        InvoiceDueDateRecalculationStartedWebhookEventProperties expectedProperties = new(
            DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")
        );
        ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventType> expectedType =
            InvoiceDueDateRecalculationStartedWebhookEventType.InvoiceDueDateRecalculationStarted;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceDueDateRecalculationStartedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Expanded,
            Properties = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
            Type =
                InvoiceDueDateRecalculationStartedWebhookEventType.InvoiceDueDateRecalculationStarted,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceDueDateRecalculationStartedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Expanded,
            Properties = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
            Type =
                InvoiceDueDateRecalculationStartedWebhookEventType.InvoiceDueDateRecalculationStarted,
        };

        InvoiceDueDateRecalculationStartedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceDueDateRecalculationStartedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Expanded)]
    [InlineData(InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(
        InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Expanded)]
    [InlineData(InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class InvoiceDueDateRecalculationStartedWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceDueDateRecalculationStartedWebhookEventProperties
        {
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        DateTimeOffset expectedStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedStartedAt, model.StartedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceDueDateRecalculationStartedWebhookEventProperties
        {
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceDueDateRecalculationStartedWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceDueDateRecalculationStartedWebhookEventProperties
        {
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceDueDateRecalculationStartedWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedStartedAt, deserialized.StartedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceDueDateRecalculationStartedWebhookEventProperties
        {
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceDueDateRecalculationStartedWebhookEventProperties
        {
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        InvoiceDueDateRecalculationStartedWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceDueDateRecalculationStartedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(
        InvoiceDueDateRecalculationStartedWebhookEventType.InvoiceDueDateRecalculationStarted
    )]
    public void Validation_Works(InvoiceDueDateRecalculationStartedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        InvoiceDueDateRecalculationStartedWebhookEventType.InvoiceDueDateRecalculationStarted
    )]
    public void SerializationRoundtrip_Works(
        InvoiceDueDateRecalculationStartedWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
