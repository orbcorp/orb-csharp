using System;
using Orb.Models.Metrics;

namespace Orb.Tests.Models.Metrics;

public class MetricPublishParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new MetricPublishParams { MetricID = "metric_id" };

        string expectedMetricID = "metric_id";

        Assert.Equal(expectedMetricID, parameters.MetricID);
    }

    [Fact]
    public void Url_Works()
    {
        MetricPublishParams parameters = new() { MetricID = "metric_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/metrics/metric_id/publish"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new MetricPublishParams { MetricID = "metric_id" };

        MetricPublishParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
