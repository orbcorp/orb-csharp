using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class IngestionUnmatchedCustomerIdsWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new IngestionUnmatchedCustomerIdsWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Expanded,
            Properties = new(["string"]),
            Type = IngestionUnmatchedCustomerIdsWebhookEventType.IngestionUnmatchedCustomerIds,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle
        > expectedPayloadStyle = IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Expanded;
        IngestionUnmatchedCustomerIdsWebhookEventProperties expectedProperties = new(["string"]);
        ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventType> expectedType =
            IngestionUnmatchedCustomerIdsWebhookEventType.IngestionUnmatchedCustomerIds;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new IngestionUnmatchedCustomerIdsWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Expanded,
            Properties = new(["string"]),
            Type = IngestionUnmatchedCustomerIdsWebhookEventType.IngestionUnmatchedCustomerIds,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IngestionUnmatchedCustomerIdsWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new IngestionUnmatchedCustomerIdsWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Expanded,
            Properties = new(["string"]),
            Type = IngestionUnmatchedCustomerIdsWebhookEventType.IngestionUnmatchedCustomerIds,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IngestionUnmatchedCustomerIdsWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle
        > expectedPayloadStyle = IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Expanded;
        IngestionUnmatchedCustomerIdsWebhookEventProperties expectedProperties = new(["string"]);
        ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventType> expectedType =
            IngestionUnmatchedCustomerIdsWebhookEventType.IngestionUnmatchedCustomerIds;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new IngestionUnmatchedCustomerIdsWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Expanded,
            Properties = new(["string"]),
            Type = IngestionUnmatchedCustomerIdsWebhookEventType.IngestionUnmatchedCustomerIds,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new IngestionUnmatchedCustomerIdsWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Expanded,
            Properties = new(["string"]),
            Type = IngestionUnmatchedCustomerIdsWebhookEventType.IngestionUnmatchedCustomerIds,
        };

        IngestionUnmatchedCustomerIdsWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class IngestionUnmatchedCustomerIdsWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Expanded)]
    [InlineData(IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Expanded)]
    [InlineData(IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class IngestionUnmatchedCustomerIdsWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new IngestionUnmatchedCustomerIdsWebhookEventProperties
        {
            ExternalCustomerIds = ["string"],
        };

        List<string> expectedExternalCustomerIds = ["string"];

        Assert.Equal(expectedExternalCustomerIds.Count, model.ExternalCustomerIds.Count);
        for (int i = 0; i < expectedExternalCustomerIds.Count; i++)
        {
            Assert.Equal(expectedExternalCustomerIds[i], model.ExternalCustomerIds[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new IngestionUnmatchedCustomerIdsWebhookEventProperties
        {
            ExternalCustomerIds = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<IngestionUnmatchedCustomerIdsWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new IngestionUnmatchedCustomerIdsWebhookEventProperties
        {
            ExternalCustomerIds = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<IngestionUnmatchedCustomerIdsWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<string> expectedExternalCustomerIds = ["string"];

        Assert.Equal(expectedExternalCustomerIds.Count, deserialized.ExternalCustomerIds.Count);
        for (int i = 0; i < expectedExternalCustomerIds.Count; i++)
        {
            Assert.Equal(expectedExternalCustomerIds[i], deserialized.ExternalCustomerIds[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new IngestionUnmatchedCustomerIdsWebhookEventProperties
        {
            ExternalCustomerIds = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new IngestionUnmatchedCustomerIdsWebhookEventProperties
        {
            ExternalCustomerIds = ["string"],
        };

        IngestionUnmatchedCustomerIdsWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class IngestionUnmatchedCustomerIdsWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(IngestionUnmatchedCustomerIdsWebhookEventType.IngestionUnmatchedCustomerIds)]
    public void Validation_Works(IngestionUnmatchedCustomerIdsWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(IngestionUnmatchedCustomerIdsWebhookEventType.IngestionUnmatchedCustomerIds)]
    public void SerializationRoundtrip_Works(IngestionUnmatchedCustomerIdsWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
