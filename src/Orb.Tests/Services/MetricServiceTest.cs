using System.Threading.Tasks;

namespace Orb.Tests.Services;

public class MetricServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var billableMetric = await this.client.Metrics.Create(
            new()
            {
                Description = "Sum of bytes downloaded in fast mode",
                ItemID = "item_id",
                Name = "Bytes downloaded",
                Sql = "SELECT sum(bytes_downloaded) FROM events WHERE download_speed = 'fast'",
            },
            TestContext.Current.CancellationToken
        );
        billableMetric.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var billableMetric = await this.client.Metrics.Update(
            "metric_id",
            new(),
            TestContext.Current.CancellationToken
        );
        billableMetric.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Metrics.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task Archive_Works()
    {
        var billableMetric = await this.client.Metrics.Archive(
            "metric_id",
            new(),
            TestContext.Current.CancellationToken
        );
        billableMetric.Validate();
    }

    [Fact]
    public async Task Fetch_Works()
    {
        var billableMetric = await this.client.Metrics.Fetch(
            "metric_id",
            new(),
            TestContext.Current.CancellationToken
        );
        billableMetric.Validate();
    }

    [Fact]
    public async Task Publish_Works()
    {
        var billableMetric = await this.client.Metrics.Publish(
            "metric_id",
            new(),
            TestContext.Current.CancellationToken
        );
        billableMetric.Validate();
    }

    [Fact]
    public async Task Unarchive_Works()
    {
        var billableMetric = await this.client.Metrics.Unarchive(
            "metric_id",
            new(),
            TestContext.Current.CancellationToken
        );
        billableMetric.Validate();
    }
}
