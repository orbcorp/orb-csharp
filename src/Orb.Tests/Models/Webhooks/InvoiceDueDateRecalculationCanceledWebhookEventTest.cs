using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class InvoiceDueDateRecalculationCanceledWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceDueDateRecalculationCanceledWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                CanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type =
                InvoiceDueDateRecalculationCanceledWebhookEventType.InvoiceDueDateRecalculationCanceled,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle
        > expectedPayloadStyle =
            InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Expanded;
        InvoiceDueDateRecalculationCanceledWebhookEventProperties expectedProperties = new()
        {
            CanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventType> expectedType =
            InvoiceDueDateRecalculationCanceledWebhookEventType.InvoiceDueDateRecalculationCanceled;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceDueDateRecalculationCanceledWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                CanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type =
                InvoiceDueDateRecalculationCanceledWebhookEventType.InvoiceDueDateRecalculationCanceled,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceDueDateRecalculationCanceledWebhookEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceDueDateRecalculationCanceledWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                CanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type =
                InvoiceDueDateRecalculationCanceledWebhookEventType.InvoiceDueDateRecalculationCanceled,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceDueDateRecalculationCanceledWebhookEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle
        > expectedPayloadStyle =
            InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Expanded;
        InvoiceDueDateRecalculationCanceledWebhookEventProperties expectedProperties = new()
        {
            CanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventType> expectedType =
            InvoiceDueDateRecalculationCanceledWebhookEventType.InvoiceDueDateRecalculationCanceled;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceDueDateRecalculationCanceledWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                CanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type =
                InvoiceDueDateRecalculationCanceledWebhookEventType.InvoiceDueDateRecalculationCanceled,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceDueDateRecalculationCanceledWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                CanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type =
                InvoiceDueDateRecalculationCanceledWebhookEventType.InvoiceDueDateRecalculationCanceled,
        };

        InvoiceDueDateRecalculationCanceledWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Expanded)]
    [InlineData(InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(
        InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Expanded)]
    [InlineData(InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class InvoiceDueDateRecalculationCanceledWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceDueDateRecalculationCanceledWebhookEventProperties
        {
            CanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        DateTimeOffset expectedCanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedCanceledAt, model.CanceledAt);
        Assert.Equal(expectedStartedAt, model.StartedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceDueDateRecalculationCanceledWebhookEventProperties
        {
            CanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceDueDateRecalculationCanceledWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceDueDateRecalculationCanceledWebhookEventProperties
        {
            CanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceDueDateRecalculationCanceledWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedCanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedCanceledAt, deserialized.CanceledAt);
        Assert.Equal(expectedStartedAt, deserialized.StartedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceDueDateRecalculationCanceledWebhookEventProperties
        {
            CanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceDueDateRecalculationCanceledWebhookEventProperties
        {
            CanceledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        InvoiceDueDateRecalculationCanceledWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceDueDateRecalculationCanceledWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(
        InvoiceDueDateRecalculationCanceledWebhookEventType.InvoiceDueDateRecalculationCanceled
    )]
    public void Validation_Works(InvoiceDueDateRecalculationCanceledWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        InvoiceDueDateRecalculationCanceledWebhookEventType.InvoiceDueDateRecalculationCanceled
    )]
    public void SerializationRoundtrip_Works(
        InvoiceDueDateRecalculationCanceledWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
