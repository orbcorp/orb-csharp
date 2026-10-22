using System;
using System.Collections.Generic;
using Orb.Models.Metrics;

namespace Orb.Tests.Models.Metrics;

public class MetricUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new MetricUpdateParams
        {
            MetricID = "metric_id",
            Description = "Sum of bytes downloaded in fast mode",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Name = "Bytes downloaded",
        };

        string expectedMetricID = "metric_id";
        string expectedDescription = "Sum of bytes downloaded in fast mode";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "Bytes downloaded";

        Assert.Equal(expectedMetricID, parameters.MetricID);
        Assert.Equal(expectedDescription, parameters.Description);
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, parameters.Name);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new MetricUpdateParams { MetricID = "metric_id" };

        Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new MetricUpdateParams
        {
            MetricID = "metric_id",

            Description = null,
            Metadata = null,
            Name = null,
        };

        Assert.Null(parameters.Description);
        Assert.True(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.Metadata);
        Assert.True(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));
    }

    [Fact]
    public void Url_Works()
    {
        MetricUpdateParams parameters = new() { MetricID = "metric_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/metrics/metric_id"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new MetricUpdateParams
        {
            MetricID = "metric_id",
            Description = "Sum of bytes downloaded in fast mode",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Name = "Bytes downloaded",
        };

        MetricUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
