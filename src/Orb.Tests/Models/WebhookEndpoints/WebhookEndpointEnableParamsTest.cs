using System;
using Orb.Models.WebhookEndpoints;

namespace Orb.Tests.Models.WebhookEndpoints;

public class WebhookEndpointEnableParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new WebhookEndpointEnableParams
        {
            WebhookEndpointID = "webhook_endpoint_id",
        };

        string expectedWebhookEndpointID = "webhook_endpoint_id";

        Assert.Equal(expectedWebhookEndpointID, parameters.WebhookEndpointID);
    }

    [Fact]
    public void Url_Works()
    {
        WebhookEndpointEnableParams parameters = new()
        {
            WebhookEndpointID = "webhook_endpoint_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.withorb.com/v1/webhook_endpoints/webhook_endpoint_id/enable"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new WebhookEndpointEnableParams
        {
            WebhookEndpointID = "webhook_endpoint_id",
        };

        WebhookEndpointEnableParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
