using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class DataExportsTransferSuccessWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DataExportsTransferSuccessWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = DataExportsTransferSuccessWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Description = "description",
                DestinationName = "destination_name",
                Resources = ["string"],
                RowsTransferred = 0,
                TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type = DataExportsTransferSuccessWebhookEventType.DataExportsTransferSuccess,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, DataExportsTransferSuccessWebhookEventPayloadStyle> expectedPayloadStyle =
            DataExportsTransferSuccessWebhookEventPayloadStyle.Expanded;
        DataExportsTransferSuccessWebhookEventProperties expectedProperties = new()
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        ApiEnum<string, DataExportsTransferSuccessWebhookEventType> expectedType =
            DataExportsTransferSuccessWebhookEventType.DataExportsTransferSuccess;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DataExportsTransferSuccessWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = DataExportsTransferSuccessWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Description = "description",
                DestinationName = "destination_name",
                Resources = ["string"],
                RowsTransferred = 0,
                TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type = DataExportsTransferSuccessWebhookEventType.DataExportsTransferSuccess,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DataExportsTransferSuccessWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DataExportsTransferSuccessWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = DataExportsTransferSuccessWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Description = "description",
                DestinationName = "destination_name",
                Resources = ["string"],
                RowsTransferred = 0,
                TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type = DataExportsTransferSuccessWebhookEventType.DataExportsTransferSuccess,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DataExportsTransferSuccessWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, DataExportsTransferSuccessWebhookEventPayloadStyle> expectedPayloadStyle =
            DataExportsTransferSuccessWebhookEventPayloadStyle.Expanded;
        DataExportsTransferSuccessWebhookEventProperties expectedProperties = new()
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        ApiEnum<string, DataExportsTransferSuccessWebhookEventType> expectedType =
            DataExportsTransferSuccessWebhookEventType.DataExportsTransferSuccess;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DataExportsTransferSuccessWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = DataExportsTransferSuccessWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Description = "description",
                DestinationName = "destination_name",
                Resources = ["string"],
                RowsTransferred = 0,
                TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type = DataExportsTransferSuccessWebhookEventType.DataExportsTransferSuccess,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DataExportsTransferSuccessWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = DataExportsTransferSuccessWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Description = "description",
                DestinationName = "destination_name",
                Resources = ["string"],
                RowsTransferred = 0,
                TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type = DataExportsTransferSuccessWebhookEventType.DataExportsTransferSuccess,
        };

        DataExportsTransferSuccessWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DataExportsTransferSuccessWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(DataExportsTransferSuccessWebhookEventPayloadStyle.Expanded)]
    [InlineData(DataExportsTransferSuccessWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(DataExportsTransferSuccessWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DataExportsTransferSuccessWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferSuccessWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(DataExportsTransferSuccessWebhookEventPayloadStyle.Expanded)]
    [InlineData(DataExportsTransferSuccessWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        DataExportsTransferSuccessWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DataExportsTransferSuccessWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferSuccessWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferSuccessWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferSuccessWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class DataExportsTransferSuccessWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DataExportsTransferSuccessWebhookEventProperties
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedDescription = "description";
        string expectedDestinationName = "destination_name";
        List<string> expectedResources = ["string"];
        long expectedRowsTransferred = 0;
        DateTimeOffset expectedTransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedTransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedDestinationName, model.DestinationName);
        Assert.Equal(expectedResources.Count, model.Resources.Count);
        for (int i = 0; i < expectedResources.Count; i++)
        {
            Assert.Equal(expectedResources[i], model.Resources[i]);
        }
        Assert.Equal(expectedRowsTransferred, model.RowsTransferred);
        Assert.Equal(expectedTransferEndedAt, model.TransferEndedAt);
        Assert.Equal(expectedTransferStartedAt, model.TransferStartedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DataExportsTransferSuccessWebhookEventProperties
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<DataExportsTransferSuccessWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DataExportsTransferSuccessWebhookEventProperties
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<DataExportsTransferSuccessWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedDescription = "description";
        string expectedDestinationName = "destination_name";
        List<string> expectedResources = ["string"];
        long expectedRowsTransferred = 0;
        DateTimeOffset expectedTransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedTransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedDestinationName, deserialized.DestinationName);
        Assert.Equal(expectedResources.Count, deserialized.Resources.Count);
        for (int i = 0; i < expectedResources.Count; i++)
        {
            Assert.Equal(expectedResources[i], deserialized.Resources[i]);
        }
        Assert.Equal(expectedRowsTransferred, deserialized.RowsTransferred);
        Assert.Equal(expectedTransferEndedAt, deserialized.TransferEndedAt);
        Assert.Equal(expectedTransferStartedAt, deserialized.TransferStartedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DataExportsTransferSuccessWebhookEventProperties
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DataExportsTransferSuccessWebhookEventProperties
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        DataExportsTransferSuccessWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DataExportsTransferSuccessWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(DataExportsTransferSuccessWebhookEventType.DataExportsTransferSuccess)]
    public void Validation_Works(DataExportsTransferSuccessWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DataExportsTransferSuccessWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferSuccessWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(DataExportsTransferSuccessWebhookEventType.DataExportsTransferSuccess)]
    public void SerializationRoundtrip_Works(DataExportsTransferSuccessWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DataExportsTransferSuccessWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferSuccessWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferSuccessWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferSuccessWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
