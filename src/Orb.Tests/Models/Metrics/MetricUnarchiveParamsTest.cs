using System;
using Orb.Models.Metrics;

namespace Orb.Tests.Models.Metrics;

public class MetricUnarchiveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new MetricUnarchiveParams { MetricID = "metric_id" };

        string expectedMetricID = "metric_id";

        Assert.Equal(expectedMetricID, parameters.MetricID);
    }

    [Fact]
    public void Url_Works()
    {
        MetricUnarchiveParams parameters = new() { MetricID = "metric_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.withorb.com/v1/metrics/metric_id/unarchive"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new MetricUnarchiveParams { MetricID = "metric_id" };

        MetricUnarchiveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
