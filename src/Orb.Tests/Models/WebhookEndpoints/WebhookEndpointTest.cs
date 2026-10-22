using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.WebhookEndpoints;

namespace Orb.Tests.Models.WebhookEndpoints;

public class WebhookEndpointTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new WebhookEndpoint
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Enabled = true,
            EnabledEventTypes = ["string"],
            PayloadStyle = WebhookEndpointPayloadStyle.Expanded,
            Url = "url",
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        bool expectedEnabled = true;
        List<string> expectedEnabledEventTypes = ["string"];
        ApiEnum<string, WebhookEndpointPayloadStyle> expectedPayloadStyle =
            WebhookEndpointPayloadStyle.Expanded;
        string expectedUrl = "url";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedEnabled, model.Enabled);
        Assert.NotNull(model.EnabledEventTypes);
        Assert.Equal(expectedEnabledEventTypes.Count, model.EnabledEventTypes.Count);
        for (int i = 0; i < expectedEnabledEventTypes.Count; i++)
        {
            Assert.Equal(expectedEnabledEventTypes[i], model.EnabledEventTypes[i]);
        }
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedUrl, model.Url);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new WebhookEndpoint
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Enabled = true,
            EnabledEventTypes = ["string"],
            PayloadStyle = WebhookEndpointPayloadStyle.Expanded,
            Url = "url",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebhookEndpoint>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new WebhookEndpoint
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Enabled = true,
            EnabledEventTypes = ["string"],
            PayloadStyle = WebhookEndpointPayloadStyle.Expanded,
            Url = "url",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebhookEndpoint>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        bool expectedEnabled = true;
        List<string> expectedEnabledEventTypes = ["string"];
        ApiEnum<string, WebhookEndpointPayloadStyle> expectedPayloadStyle =
            WebhookEndpointPayloadStyle.Expanded;
        string expectedUrl = "url";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedEnabled, deserialized.Enabled);
        Assert.NotNull(deserialized.EnabledEventTypes);
        Assert.Equal(expectedEnabledEventTypes.Count, deserialized.EnabledEventTypes.Count);
        for (int i = 0; i < expectedEnabledEventTypes.Count; i++)
        {
            Assert.Equal(expectedEnabledEventTypes[i], deserialized.EnabledEventTypes[i]);
        }
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedUrl, deserialized.Url);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new WebhookEndpoint
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Enabled = true,
            EnabledEventTypes = ["string"],
            PayloadStyle = WebhookEndpointPayloadStyle.Expanded,
            Url = "url",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new WebhookEndpoint
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Enabled = true,
            EnabledEventTypes = ["string"],
            PayloadStyle = WebhookEndpointPayloadStyle.Expanded,
            Url = "url",
        };

        WebhookEndpoint copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class WebhookEndpointPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(WebhookEndpointPayloadStyle.Expanded)]
    [InlineData(WebhookEndpointPayloadStyle.Standard)]
    public void Validation_Works(WebhookEndpointPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, WebhookEndpointPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, WebhookEndpointPayloadStyle>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(WebhookEndpointPayloadStyle.Expanded)]
    [InlineData(WebhookEndpointPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(WebhookEndpointPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, WebhookEndpointPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, WebhookEndpointPayloadStyle>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, WebhookEndpointPayloadStyle>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, WebhookEndpointPayloadStyle>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
