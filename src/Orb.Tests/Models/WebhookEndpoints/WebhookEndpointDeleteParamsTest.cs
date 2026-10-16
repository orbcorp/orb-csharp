using System;
using Orb.Models.WebhookEndpoints;

namespace Orb.Tests.Models.WebhookEndpoints;

public class WebhookEndpointDeleteParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new WebhookEndpointDeleteParams
        {
            WebhookEndpointID = "webhook_endpoint_id",
        };

        string expectedWebhookEndpointID = "webhook_endpoint_id";

        Assert.Equal(expectedWebhookEndpointID, parameters.WebhookEndpointID);
    }

    [Fact]
    public void Url_Works()
    {
        WebhookEndpointDeleteParams parameters = new()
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
        var parameters = new WebhookEndpointDeleteParams
        {
            WebhookEndpointID = "webhook_endpoint_id",
        };

        WebhookEndpointDeleteParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
