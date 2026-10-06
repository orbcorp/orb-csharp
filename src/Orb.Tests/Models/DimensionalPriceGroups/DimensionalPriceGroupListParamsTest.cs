using System;
using Orb.Models.DimensionalPriceGroups;

namespace Orb.Tests.Models.DimensionalPriceGroups;

public class DimensionalPriceGroupListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new DimensionalPriceGroupListParams
        {
            BillableMetricID = "billable_metric_id",
            Cursor = "cursor",
            Limit = 1,
        };

        string expectedBillableMetricID = "billable_metric_id";
        string expectedCursor = "cursor";
        long expectedLimit = 1;

        Assert.Equal(expectedBillableMetricID, parameters.BillableMetricID);
        Assert.Equal(expectedCursor, parameters.Cursor);
        Assert.Equal(expectedLimit, parameters.Limit);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new DimensionalPriceGroupListParams
        {
            BillableMetricID = "billable_metric_id",
            Cursor = "cursor",
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new DimensionalPriceGroupListParams
        {
            BillableMetricID = "billable_metric_id",
            Cursor = "cursor",

            // Null should be interpreted as omitted for these properties
            Limit = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new DimensionalPriceGroupListParams { Limit = 1 };

        Assert.Null(parameters.BillableMetricID);
        Assert.False(parameters.RawQueryData.ContainsKey("billable_metric_id"));
        Assert.Null(parameters.Cursor);
        Assert.False(parameters.RawQueryData.ContainsKey("cursor"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new DimensionalPriceGroupListParams
        {
            Limit = 1,

            BillableMetricID = null,
            Cursor = null,
        };

        Assert.Null(parameters.BillableMetricID);
        Assert.True(parameters.RawQueryData.ContainsKey("billable_metric_id"));
        Assert.Null(parameters.Cursor);
        Assert.True(parameters.RawQueryData.ContainsKey("cursor"));
    }

    [Fact]
    public void Url_Works()
    {
        DimensionalPriceGroupListParams parameters = new()
        {
            BillableMetricID = "billable_metric_id",
            Cursor = "cursor",
            Limit = 1,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/dimensional_price_groups?billable_metric_id=billable_metric_id&cursor=cursor&limit=1"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new DimensionalPriceGroupListParams
        {
            BillableMetricID = "billable_metric_id",
            Cursor = "cursor",
            Limit = 1,
        };

        DimensionalPriceGroupListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
