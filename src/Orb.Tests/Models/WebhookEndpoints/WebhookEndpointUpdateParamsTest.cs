using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.WebhookEndpoints;

namespace Orb.Tests.Models.WebhookEndpoints;

public class WebhookEndpointUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new WebhookEndpointUpdateParams
        {
            WebhookEndpointID = "webhook_endpoint_id",
            EnabledEventTypes = ["string"],
            PayloadStyle = WebhookEndpointUpdateParamsPayloadStyle.Expanded,
            UrlValue = "url",
        };

        string expectedWebhookEndpointID = "webhook_endpoint_id";
        List<string> expectedEnabledEventTypes = ["string"];
        ApiEnum<string, WebhookEndpointUpdateParamsPayloadStyle> expectedPayloadStyle =
            WebhookEndpointUpdateParamsPayloadStyle.Expanded;
        string expectedUrlValue = "url";

        Assert.Equal(expectedWebhookEndpointID, parameters.WebhookEndpointID);
        Assert.NotNull(parameters.EnabledEventTypes);
        Assert.Equal(expectedEnabledEventTypes.Count, parameters.EnabledEventTypes.Count);
        for (int i = 0; i < expectedEnabledEventTypes.Count; i++)
        {
            Assert.Equal(expectedEnabledEventTypes[i], parameters.EnabledEventTypes[i]);
        }
        Assert.Equal(expectedPayloadStyle, parameters.PayloadStyle);
        Assert.Equal(expectedUrlValue, parameters.UrlValue);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new WebhookEndpointUpdateParams
        {
            WebhookEndpointID = "webhook_endpoint_id",
        };

        Assert.Null(parameters.EnabledEventTypes);
        Assert.False(parameters.RawBodyData.ContainsKey("enabled_event_types"));
        Assert.Null(parameters.PayloadStyle);
        Assert.False(parameters.RawBodyData.ContainsKey("payload_style"));
        Assert.Null(parameters.UrlValue);
        Assert.False(parameters.RawBodyData.ContainsKey("url"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new WebhookEndpointUpdateParams
        {
            WebhookEndpointID = "webhook_endpoint_id",

            EnabledEventTypes = null,
            PayloadStyle = null,
            UrlValue = null,
        };

        Assert.Null(parameters.EnabledEventTypes);
        Assert.True(parameters.RawBodyData.ContainsKey("enabled_event_types"));
        Assert.Null(parameters.PayloadStyle);
        Assert.True(parameters.RawBodyData.ContainsKey("payload_style"));
        Assert.Null(parameters.UrlValue);
        Assert.True(parameters.RawBodyData.ContainsKey("url"));
    }

    [Fact]
    public void Url_Works()
    {
        WebhookEndpointUpdateParams parameters = new()
        {
            WebhookEndpointID = "webhook_endpoint_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.withorb.com/v1/webhook_endpoints/webhook_endpoint_id"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new WebhookEndpointUpdateParams
        {
            WebhookEndpointID = "webhook_endpoint_id",
            EnabledEventTypes = ["string"],
            PayloadStyle = WebhookEndpointUpdateParamsPayloadStyle.Expanded,
            UrlValue = "url",
        };

        WebhookEndpointUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class WebhookEndpointUpdateParamsPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(WebhookEndpointUpdateParamsPayloadStyle.Expanded)]
    [InlineData(WebhookEndpointUpdateParamsPayloadStyle.Standard)]
    public void Validation_Works(WebhookEndpointUpdateParamsPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, WebhookEndpointUpdateParamsPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, WebhookEndpointUpdateParamsPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(WebhookEndpointUpdateParamsPayloadStyle.Expanded)]
    [InlineData(WebhookEndpointUpdateParamsPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(WebhookEndpointUpdateParamsPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, WebhookEndpointUpdateParamsPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, WebhookEndpointUpdateParamsPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, WebhookEndpointUpdateParamsPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, WebhookEndpointUpdateParamsPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
