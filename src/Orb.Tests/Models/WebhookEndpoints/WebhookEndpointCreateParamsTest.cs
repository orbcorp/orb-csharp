using System;
using System.Collections.Generic;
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
        };

        string expectedUrlValue = "url";
        List<string> expectedEnabledEventTypes = ["string"];

        Assert.Equal(expectedUrlValue, parameters.UrlValue);
        Assert.NotNull(parameters.EnabledEventTypes);
        Assert.Equal(expectedEnabledEventTypes.Count, parameters.EnabledEventTypes.Count);
        for (int i = 0; i < expectedEnabledEventTypes.Count; i++)
        {
            Assert.Equal(expectedEnabledEventTypes[i], parameters.EnabledEventTypes[i]);
        }
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new WebhookEndpointCreateParams { UrlValue = "url" };

        Assert.Null(parameters.EnabledEventTypes);
        Assert.False(parameters.RawBodyData.ContainsKey("enabled_event_types"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new WebhookEndpointCreateParams
        {
            UrlValue = "url",

            EnabledEventTypes = null,
        };

        Assert.Null(parameters.EnabledEventTypes);
        Assert.True(parameters.RawBodyData.ContainsKey("enabled_event_types"));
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
        };

        WebhookEndpointCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
