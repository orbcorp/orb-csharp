using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class MetricEventsDroppedByWatermarkWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MetricEventsDroppedByWatermarkWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Dropped = 0,
                EventName = "event_name",
                Total = 0,
                WindowEnd = "window_end",
                WindowStart = "window_start",
            },
            Type = MetricEventsDroppedByWatermarkWebhookEventType.MetricEventsDroppedByWatermark,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            MetricEventsDroppedByWatermarkWebhookEventPayloadStyle
        > expectedPayloadStyle = MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Expanded;
        MetricEventsDroppedByWatermarkWebhookEventProperties expectedProperties = new()
        {
            Dropped = 0,
            EventName = "event_name",
            Total = 0,
            WindowEnd = "window_end",
            WindowStart = "window_start",
        };
        ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventType> expectedType =
            MetricEventsDroppedByWatermarkWebhookEventType.MetricEventsDroppedByWatermark;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MetricEventsDroppedByWatermarkWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Dropped = 0,
                EventName = "event_name",
                Total = 0,
                WindowEnd = "window_end",
                WindowStart = "window_start",
            },
            Type = MetricEventsDroppedByWatermarkWebhookEventType.MetricEventsDroppedByWatermark,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MetricEventsDroppedByWatermarkWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MetricEventsDroppedByWatermarkWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Dropped = 0,
                EventName = "event_name",
                Total = 0,
                WindowEnd = "window_end",
                WindowStart = "window_start",
            },
            Type = MetricEventsDroppedByWatermarkWebhookEventType.MetricEventsDroppedByWatermark,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MetricEventsDroppedByWatermarkWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            MetricEventsDroppedByWatermarkWebhookEventPayloadStyle
        > expectedPayloadStyle = MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Expanded;
        MetricEventsDroppedByWatermarkWebhookEventProperties expectedProperties = new()
        {
            Dropped = 0,
            EventName = "event_name",
            Total = 0,
            WindowEnd = "window_end",
            WindowStart = "window_start",
        };
        ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventType> expectedType =
            MetricEventsDroppedByWatermarkWebhookEventType.MetricEventsDroppedByWatermark;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MetricEventsDroppedByWatermarkWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Dropped = 0,
                EventName = "event_name",
                Total = 0,
                WindowEnd = "window_end",
                WindowStart = "window_start",
            },
            Type = MetricEventsDroppedByWatermarkWebhookEventType.MetricEventsDroppedByWatermark,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MetricEventsDroppedByWatermarkWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Dropped = 0,
                EventName = "event_name",
                Total = 0,
                WindowEnd = "window_end",
                WindowStart = "window_start",
            },
            Type = MetricEventsDroppedByWatermarkWebhookEventType.MetricEventsDroppedByWatermark,
        };

        MetricEventsDroppedByWatermarkWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MetricEventsDroppedByWatermarkWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Expanded)]
    [InlineData(MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(MetricEventsDroppedByWatermarkWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Expanded)]
    [InlineData(MetricEventsDroppedByWatermarkWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        MetricEventsDroppedByWatermarkWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class MetricEventsDroppedByWatermarkWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MetricEventsDroppedByWatermarkWebhookEventProperties
        {
            Dropped = 0,
            EventName = "event_name",
            Total = 0,
            WindowEnd = "window_end",
            WindowStart = "window_start",
        };

        long expectedDropped = 0;
        string expectedEventName = "event_name";
        long expectedTotal = 0;
        string expectedWindowEnd = "window_end";
        string expectedWindowStart = "window_start";

        Assert.Equal(expectedDropped, model.Dropped);
        Assert.Equal(expectedEventName, model.EventName);
        Assert.Equal(expectedTotal, model.Total);
        Assert.Equal(expectedWindowEnd, model.WindowEnd);
        Assert.Equal(expectedWindowStart, model.WindowStart);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MetricEventsDroppedByWatermarkWebhookEventProperties
        {
            Dropped = 0,
            EventName = "event_name",
            Total = 0,
            WindowEnd = "window_end",
            WindowStart = "window_start",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<MetricEventsDroppedByWatermarkWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MetricEventsDroppedByWatermarkWebhookEventProperties
        {
            Dropped = 0,
            EventName = "event_name",
            Total = 0,
            WindowEnd = "window_end",
            WindowStart = "window_start",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<MetricEventsDroppedByWatermarkWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        long expectedDropped = 0;
        string expectedEventName = "event_name";
        long expectedTotal = 0;
        string expectedWindowEnd = "window_end";
        string expectedWindowStart = "window_start";

        Assert.Equal(expectedDropped, deserialized.Dropped);
        Assert.Equal(expectedEventName, deserialized.EventName);
        Assert.Equal(expectedTotal, deserialized.Total);
        Assert.Equal(expectedWindowEnd, deserialized.WindowEnd);
        Assert.Equal(expectedWindowStart, deserialized.WindowStart);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MetricEventsDroppedByWatermarkWebhookEventProperties
        {
            Dropped = 0,
            EventName = "event_name",
            Total = 0,
            WindowEnd = "window_end",
            WindowStart = "window_start",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MetricEventsDroppedByWatermarkWebhookEventProperties
        {
            Dropped = 0,
            EventName = "event_name",
            Total = 0,
            WindowEnd = "window_end",
            WindowStart = "window_start",
        };

        MetricEventsDroppedByWatermarkWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MetricEventsDroppedByWatermarkWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(MetricEventsDroppedByWatermarkWebhookEventType.MetricEventsDroppedByWatermark)]
    public void Validation_Works(MetricEventsDroppedByWatermarkWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(MetricEventsDroppedByWatermarkWebhookEventType.MetricEventsDroppedByWatermark)]
    public void SerializationRoundtrip_Works(
        MetricEventsDroppedByWatermarkWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, MetricEventsDroppedByWatermarkWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
