using System.Threading.Tasks;

namespace Orb.Tests.Services;

public class WebhookEndpointServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var webhookEndpointWithSecret = await this.client.WebhookEndpoints.Create(
            new() { UrlValue = "url" },
            TestContext.Current.CancellationToken
        );
        webhookEndpointWithSecret.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var webhookEndpoint = await this.client.WebhookEndpoints.Retrieve(
            "webhook_endpoint_id",
            new(),
            TestContext.Current.CancellationToken
        );
        webhookEndpoint.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var webhookEndpoint = await this.client.WebhookEndpoints.Update(
            "webhook_endpoint_id",
            new(),
            TestContext.Current.CancellationToken
        );
        webhookEndpoint.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.WebhookEndpoints.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        await this.client.WebhookEndpoints.Delete(
            "webhook_endpoint_id",
            new(),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task Disable_Works()
    {
        var webhookEndpoint = await this.client.WebhookEndpoints.Disable(
            "webhook_endpoint_id",
            new(),
            TestContext.Current.CancellationToken
        );
        webhookEndpoint.Validate();
    }

    [Fact]
    public async Task Enable_Works()
    {
        var webhookEndpoint = await this.client.WebhookEndpoints.Enable(
            "webhook_endpoint_id",
            new(),
            TestContext.Current.CancellationToken
        );
        webhookEndpoint.Validate();
    }
}
