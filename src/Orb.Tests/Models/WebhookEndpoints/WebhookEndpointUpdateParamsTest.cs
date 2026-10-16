using System;
using System.Collections.Generic;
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
            UrlValue = "url",
        };

        string expectedWebhookEndpointID = "webhook_endpoint_id";
        List<string> expectedEnabledEventTypes = ["string"];
        string expectedUrlValue = "url";

        Assert.Equal(expectedWebhookEndpointID, parameters.WebhookEndpointID);
        Assert.NotNull(parameters.EnabledEventTypes);
        Assert.Equal(expectedEnabledEventTypes.Count, parameters.EnabledEventTypes.Count);
        for (int i = 0; i < expectedEnabledEventTypes.Count; i++)
        {
            Assert.Equal(expectedEnabledEventTypes[i], parameters.EnabledEventTypes[i]);
        }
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
            UrlValue = null,
        };

        Assert.Null(parameters.EnabledEventTypes);
        Assert.True(parameters.RawBodyData.ContainsKey("enabled_event_types"));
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
            UrlValue = "url",
        };

        WebhookEndpointUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
