using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class EventUnmatchedEventWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new EventUnmatchedEventWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = EventUnmatchedEventWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new Event()
                {
                    CustomerID = "customer_id",
                    EventName = "event_name",
                    ExternalCustomerID = "external_customer_id",
                    IdempotencyKey = "idempotency_key",
                    Properties = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                }
            ),
            Type = EventUnmatchedEventWebhookEventType.EventUnmatchedEvent,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, EventUnmatchedEventWebhookEventPayloadStyle> expectedPayloadStyle =
            EventUnmatchedEventWebhookEventPayloadStyle.Expanded;
        EventUnmatchedEventWebhookEventProperties expectedProperties = new(
            new Event()
            {
                CustomerID = "customer_id",
                EventName = "event_name",
                ExternalCustomerID = "external_customer_id",
                IdempotencyKey = "idempotency_key",
                Properties = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            }
        );
        ApiEnum<string, EventUnmatchedEventWebhookEventType> expectedType =
            EventUnmatchedEventWebhookEventType.EventUnmatchedEvent;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new EventUnmatchedEventWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = EventUnmatchedEventWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new Event()
                {
                    CustomerID = "customer_id",
                    EventName = "event_name",
                    ExternalCustomerID = "external_customer_id",
                    IdempotencyKey = "idempotency_key",
                    Properties = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                }
            ),
            Type = EventUnmatchedEventWebhookEventType.EventUnmatchedEvent,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EventUnmatchedEventWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new EventUnmatchedEventWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = EventUnmatchedEventWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new Event()
                {
                    CustomerID = "customer_id",
                    EventName = "event_name",
                    ExternalCustomerID = "external_customer_id",
                    IdempotencyKey = "idempotency_key",
                    Properties = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                }
            ),
            Type = EventUnmatchedEventWebhookEventType.EventUnmatchedEvent,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EventUnmatchedEventWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, EventUnmatchedEventWebhookEventPayloadStyle> expectedPayloadStyle =
            EventUnmatchedEventWebhookEventPayloadStyle.Expanded;
        EventUnmatchedEventWebhookEventProperties expectedProperties = new(
            new Event()
            {
                CustomerID = "customer_id",
                EventName = "event_name",
                ExternalCustomerID = "external_customer_id",
                IdempotencyKey = "idempotency_key",
                Properties = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            }
        );
        ApiEnum<string, EventUnmatchedEventWebhookEventType> expectedType =
            EventUnmatchedEventWebhookEventType.EventUnmatchedEvent;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new EventUnmatchedEventWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = EventUnmatchedEventWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new Event()
                {
                    CustomerID = "customer_id",
                    EventName = "event_name",
                    ExternalCustomerID = "external_customer_id",
                    IdempotencyKey = "idempotency_key",
                    Properties = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                }
            ),
            Type = EventUnmatchedEventWebhookEventType.EventUnmatchedEvent,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new EventUnmatchedEventWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = EventUnmatchedEventWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new Event()
                {
                    CustomerID = "customer_id",
                    EventName = "event_name",
                    ExternalCustomerID = "external_customer_id",
                    IdempotencyKey = "idempotency_key",
                    Properties = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                }
            ),
            Type = EventUnmatchedEventWebhookEventType.EventUnmatchedEvent,
        };

        EventUnmatchedEventWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class EventUnmatchedEventWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(EventUnmatchedEventWebhookEventPayloadStyle.Expanded)]
    [InlineData(EventUnmatchedEventWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(EventUnmatchedEventWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, EventUnmatchedEventWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, EventUnmatchedEventWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(EventUnmatchedEventWebhookEventPayloadStyle.Expanded)]
    [InlineData(EventUnmatchedEventWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(EventUnmatchedEventWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, EventUnmatchedEventWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, EventUnmatchedEventWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, EventUnmatchedEventWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, EventUnmatchedEventWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class EventUnmatchedEventWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new EventUnmatchedEventWebhookEventProperties
        {
            Event = new()
            {
                CustomerID = "customer_id",
                EventName = "event_name",
                ExternalCustomerID = "external_customer_id",
                IdempotencyKey = "idempotency_key",
                Properties = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        Event expectedEvent = new()
        {
            CustomerID = "customer_id",
            EventName = "event_name",
            ExternalCustomerID = "external_customer_id",
            IdempotencyKey = "idempotency_key",
            Properties = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Equal(expectedEvent, model.Event);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new EventUnmatchedEventWebhookEventProperties
        {
            Event = new()
            {
                CustomerID = "customer_id",
                EventName = "event_name",
                ExternalCustomerID = "external_customer_id",
                IdempotencyKey = "idempotency_key",
                Properties = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EventUnmatchedEventWebhookEventProperties>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new EventUnmatchedEventWebhookEventProperties
        {
            Event = new()
            {
                CustomerID = "customer_id",
                EventName = "event_name",
                ExternalCustomerID = "external_customer_id",
                IdempotencyKey = "idempotency_key",
                Properties = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EventUnmatchedEventWebhookEventProperties>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Event expectedEvent = new()
        {
            CustomerID = "customer_id",
            EventName = "event_name",
            ExternalCustomerID = "external_customer_id",
            IdempotencyKey = "idempotency_key",
            Properties = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Equal(expectedEvent, deserialized.Event);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new EventUnmatchedEventWebhookEventProperties
        {
            Event = new()
            {
                CustomerID = "customer_id",
                EventName = "event_name",
                ExternalCustomerID = "external_customer_id",
                IdempotencyKey = "idempotency_key",
                Properties = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new EventUnmatchedEventWebhookEventProperties
        {
            Event = new()
            {
                CustomerID = "customer_id",
                EventName = "event_name",
                ExternalCustomerID = "external_customer_id",
                IdempotencyKey = "idempotency_key",
                Properties = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        EventUnmatchedEventWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class EventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Event
        {
            CustomerID = "customer_id",
            EventName = "event_name",
            ExternalCustomerID = "external_customer_id",
            IdempotencyKey = "idempotency_key",
            Properties = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedCustomerID = "customer_id";
        string expectedEventName = "event_name";
        string expectedExternalCustomerID = "external_customer_id";
        string expectedIdempotencyKey = "idempotency_key";
        Dictionary<string, JsonElement> expectedProperties = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedEventName, model.EventName);
        Assert.Equal(expectedExternalCustomerID, model.ExternalCustomerID);
        Assert.Equal(expectedIdempotencyKey, model.IdempotencyKey);
        Assert.Equal(expectedProperties.Count, model.Properties.Count);
        foreach (var item in expectedProperties)
        {
            Assert.True(model.Properties.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, model.Properties[item.Key]));
        }
        Assert.Equal(expectedTimestamp, model.Timestamp);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Event
        {
            CustomerID = "customer_id",
            EventName = "event_name",
            ExternalCustomerID = "external_customer_id",
            IdempotencyKey = "idempotency_key",
            Properties = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Event>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Event
        {
            CustomerID = "customer_id",
            EventName = "event_name",
            ExternalCustomerID = "external_customer_id",
            IdempotencyKey = "idempotency_key",
            Properties = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Event>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedCustomerID = "customer_id";
        string expectedEventName = "event_name";
        string expectedExternalCustomerID = "external_customer_id";
        string expectedIdempotencyKey = "idempotency_key";
        Dictionary<string, JsonElement> expectedProperties = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedEventName, deserialized.EventName);
        Assert.Equal(expectedExternalCustomerID, deserialized.ExternalCustomerID);
        Assert.Equal(expectedIdempotencyKey, deserialized.IdempotencyKey);
        Assert.Equal(expectedProperties.Count, deserialized.Properties.Count);
        foreach (var item in expectedProperties)
        {
            Assert.True(deserialized.Properties.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, deserialized.Properties[item.Key]));
        }
        Assert.Equal(expectedTimestamp, deserialized.Timestamp);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Event
        {
            CustomerID = "customer_id",
            EventName = "event_name",
            ExternalCustomerID = "external_customer_id",
            IdempotencyKey = "idempotency_key",
            Properties = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Event
        {
            CustomerID = "customer_id",
            EventName = "event_name",
            ExternalCustomerID = "external_customer_id",
            IdempotencyKey = "idempotency_key",
            Properties = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Event copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class EventUnmatchedEventWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(EventUnmatchedEventWebhookEventType.EventUnmatchedEvent)]
    public void Validation_Works(EventUnmatchedEventWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, EventUnmatchedEventWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, EventUnmatchedEventWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(EventUnmatchedEventWebhookEventType.EventUnmatchedEvent)]
    public void SerializationRoundtrip_Works(EventUnmatchedEventWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, EventUnmatchedEventWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, EventUnmatchedEventWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, EventUnmatchedEventWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, EventUnmatchedEventWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
