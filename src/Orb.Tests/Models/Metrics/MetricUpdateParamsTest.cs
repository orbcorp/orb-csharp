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
            ItemID = "item_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Name = "Bytes downloaded",
            Sql = "SELECT sum(bytes_downloaded) FROM events WHERE download_speed = 'fast'",
        };

        string expectedMetricID = "metric_id";
        string expectedDescription = "Sum of bytes downloaded in fast mode";
        string expectedItemID = "item_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "Bytes downloaded";
        string expectedSql =
            "SELECT sum(bytes_downloaded) FROM events WHERE download_speed = 'fast'";

        Assert.Equal(expectedMetricID, parameters.MetricID);
        Assert.Equal(expectedDescription, parameters.Description);
        Assert.Equal(expectedItemID, parameters.ItemID);
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedSql, parameters.Sql);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new MetricUpdateParams { MetricID = "metric_id" };

        Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.ItemID);
        Assert.False(parameters.RawBodyData.ContainsKey("item_id"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.Sql);
        Assert.False(parameters.RawBodyData.ContainsKey("sql"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new MetricUpdateParams
        {
            MetricID = "metric_id",

            Description = null,
            ItemID = null,
            Metadata = null,
            Name = null,
            Sql = null,
        };

        Assert.Null(parameters.Description);
        Assert.True(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.ItemID);
        Assert.True(parameters.RawBodyData.ContainsKey("item_id"));
        Assert.Null(parameters.Metadata);
        Assert.True(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.Sql);
        Assert.True(parameters.RawBodyData.ContainsKey("sql"));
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
            ItemID = "item_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Name = "Bytes downloaded",
            Sql = "SELECT sum(bytes_downloaded) FROM events WHERE download_speed = 'fast'",
        };

        MetricUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
