using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.WebhookEndpoints;

namespace Orb.Tests.Models.WebhookEndpoints;

public class WebhookEndpointCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new WebhookEndpointCreateParams
        {
            UrlValue = "url",
            EnabledEventTypes = ["string"],
            PayloadStyle = PayloadStyle.Expanded,
        };

        string expectedUrlValue = "url";
        List<string> expectedEnabledEventTypes = ["string"];
        ApiEnum<string, PayloadStyle> expectedPayloadStyle = PayloadStyle.Expanded;

        Assert.Equal(expectedUrlValue, parameters.UrlValue);
        Assert.NotNull(parameters.EnabledEventTypes);
        Assert.Equal(expectedEnabledEventTypes.Count, parameters.EnabledEventTypes.Count);
        for (int i = 0; i < expectedEnabledEventTypes.Count; i++)
        {
            Assert.Equal(expectedEnabledEventTypes[i], parameters.EnabledEventTypes[i]);
        }
        Assert.Equal(expectedPayloadStyle, parameters.PayloadStyle);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new WebhookEndpointCreateParams { UrlValue = "url" };

        Assert.Null(parameters.EnabledEventTypes);
        Assert.False(parameters.RawBodyData.ContainsKey("enabled_event_types"));
        Assert.Null(parameters.PayloadStyle);
        Assert.False(parameters.RawBodyData.ContainsKey("payload_style"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new WebhookEndpointCreateParams
        {
            UrlValue = "url",

            EnabledEventTypes = null,
            PayloadStyle = null,
        };

        Assert.Null(parameters.EnabledEventTypes);
        Assert.True(parameters.RawBodyData.ContainsKey("enabled_event_types"));
        Assert.Null(parameters.PayloadStyle);
        Assert.True(parameters.RawBodyData.ContainsKey("payload_style"));
    }

    [Fact]
    public void Url_Works()
    {
        WebhookEndpointCreateParams parameters = new() { UrlValue = "url" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/webhook_endpoints"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new WebhookEndpointCreateParams
        {
            UrlValue = "url",
            EnabledEventTypes = ["string"],
            PayloadStyle = PayloadStyle.Expanded,
        };

        WebhookEndpointCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class PayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(PayloadStyle.Expanded)]
    [InlineData(PayloadStyle.Standard)]
    public void Validation_Works(PayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PayloadStyle>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PayloadStyle.Expanded)]
    [InlineData(PayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(PayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PayloadStyle>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PayloadStyle>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PayloadStyle>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
