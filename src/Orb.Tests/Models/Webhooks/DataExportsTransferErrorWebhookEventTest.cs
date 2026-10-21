using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class DataExportsTransferErrorWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DataExportsTransferErrorWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = DataExportsTransferErrorWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Description = "description",
                DestinationName = "destination_name",
                Resources = ["string"],
                RowsTransferred = 0,
                TransferBlamedParty = "transfer_blamed_party",
                TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type = DataExportsTransferErrorWebhookEventType.DataExportsTransferError,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, DataExportsTransferErrorWebhookEventPayloadStyle> expectedPayloadStyle =
            DataExportsTransferErrorWebhookEventPayloadStyle.Expanded;
        DataExportsTransferErrorWebhookEventProperties expectedProperties = new()
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferBlamedParty = "transfer_blamed_party",
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        ApiEnum<string, DataExportsTransferErrorWebhookEventType> expectedType =
            DataExportsTransferErrorWebhookEventType.DataExportsTransferError;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DataExportsTransferErrorWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = DataExportsTransferErrorWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Description = "description",
                DestinationName = "destination_name",
                Resources = ["string"],
                RowsTransferred = 0,
                TransferBlamedParty = "transfer_blamed_party",
                TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type = DataExportsTransferErrorWebhookEventType.DataExportsTransferError,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DataExportsTransferErrorWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DataExportsTransferErrorWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = DataExportsTransferErrorWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Description = "description",
                DestinationName = "destination_name",
                Resources = ["string"],
                RowsTransferred = 0,
                TransferBlamedParty = "transfer_blamed_party",
                TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type = DataExportsTransferErrorWebhookEventType.DataExportsTransferError,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DataExportsTransferErrorWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, DataExportsTransferErrorWebhookEventPayloadStyle> expectedPayloadStyle =
            DataExportsTransferErrorWebhookEventPayloadStyle.Expanded;
        DataExportsTransferErrorWebhookEventProperties expectedProperties = new()
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferBlamedParty = "transfer_blamed_party",
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        ApiEnum<string, DataExportsTransferErrorWebhookEventType> expectedType =
            DataExportsTransferErrorWebhookEventType.DataExportsTransferError;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DataExportsTransferErrorWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = DataExportsTransferErrorWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Description = "description",
                DestinationName = "destination_name",
                Resources = ["string"],
                RowsTransferred = 0,
                TransferBlamedParty = "transfer_blamed_party",
                TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type = DataExportsTransferErrorWebhookEventType.DataExportsTransferError,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DataExportsTransferErrorWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = DataExportsTransferErrorWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Description = "description",
                DestinationName = "destination_name",
                Resources = ["string"],
                RowsTransferred = 0,
                TransferBlamedParty = "transfer_blamed_party",
                TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Type = DataExportsTransferErrorWebhookEventType.DataExportsTransferError,
        };

        DataExportsTransferErrorWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DataExportsTransferErrorWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(DataExportsTransferErrorWebhookEventPayloadStyle.Expanded)]
    [InlineData(DataExportsTransferErrorWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(DataExportsTransferErrorWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DataExportsTransferErrorWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferErrorWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(DataExportsTransferErrorWebhookEventPayloadStyle.Expanded)]
    [InlineData(DataExportsTransferErrorWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        DataExportsTransferErrorWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DataExportsTransferErrorWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferErrorWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferErrorWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferErrorWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class DataExportsTransferErrorWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DataExportsTransferErrorWebhookEventProperties
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferBlamedParty = "transfer_blamed_party",
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedDescription = "description";
        string expectedDestinationName = "destination_name";
        List<string> expectedResources = ["string"];
        long expectedRowsTransferred = 0;
        string expectedTransferBlamedParty = "transfer_blamed_party";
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
        Assert.Equal(expectedTransferBlamedParty, model.TransferBlamedParty);
        Assert.Equal(expectedTransferEndedAt, model.TransferEndedAt);
        Assert.Equal(expectedTransferStartedAt, model.TransferStartedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DataExportsTransferErrorWebhookEventProperties
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferBlamedParty = "transfer_blamed_party",
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<DataExportsTransferErrorWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DataExportsTransferErrorWebhookEventProperties
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferBlamedParty = "transfer_blamed_party",
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<DataExportsTransferErrorWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedDescription = "description";
        string expectedDestinationName = "destination_name";
        List<string> expectedResources = ["string"];
        long expectedRowsTransferred = 0;
        string expectedTransferBlamedParty = "transfer_blamed_party";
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
        Assert.Equal(expectedTransferBlamedParty, deserialized.TransferBlamedParty);
        Assert.Equal(expectedTransferEndedAt, deserialized.TransferEndedAt);
        Assert.Equal(expectedTransferStartedAt, deserialized.TransferStartedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DataExportsTransferErrorWebhookEventProperties
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferBlamedParty = "transfer_blamed_party",
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DataExportsTransferErrorWebhookEventProperties
        {
            Description = "description",
            DestinationName = "destination_name",
            Resources = ["string"],
            RowsTransferred = 0,
            TransferBlamedParty = "transfer_blamed_party",
            TransferEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TransferStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        DataExportsTransferErrorWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DataExportsTransferErrorWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(DataExportsTransferErrorWebhookEventType.DataExportsTransferError)]
    public void Validation_Works(DataExportsTransferErrorWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DataExportsTransferErrorWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferErrorWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(DataExportsTransferErrorWebhookEventType.DataExportsTransferError)]
    public void SerializationRoundtrip_Works(DataExportsTransferErrorWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DataExportsTransferErrorWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferErrorWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferErrorWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DataExportsTransferErrorWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
