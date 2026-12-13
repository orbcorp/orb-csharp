using System;
using Orb.Models.Customers.Credits.TopUps;

namespace Orb.Tests.Models.Customers.Credits.TopUps;

public class TopUpListByExternalIDParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new TopUpListByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            Cursor = "cursor",
            IncludeInactive = true,
            Limit = 1,
        };

        string expectedExternalCustomerID = "external_customer_id";
        string expectedCursor = "cursor";
        bool expectedIncludeInactive = true;
        long expectedLimit = 1;

        Assert.Equal(expectedExternalCustomerID, parameters.ExternalCustomerID);
        Assert.Equal(expectedCursor, parameters.Cursor);
        Assert.Equal(expectedIncludeInactive, parameters.IncludeInactive);
        Assert.Equal(expectedLimit, parameters.Limit);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new TopUpListByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            Cursor = "cursor",
        };

        Assert.Null(parameters.IncludeInactive);
        Assert.False(parameters.RawQueryData.ContainsKey("include_inactive"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new TopUpListByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            Cursor = "cursor",

            // Null should be interpreted as omitted for these properties
            IncludeInactive = null,
            Limit = null,
        };

        Assert.Null(parameters.IncludeInactive);
        Assert.False(parameters.RawQueryData.ContainsKey("include_inactive"));
        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new TopUpListByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            IncludeInactive = true,
            Limit = 1,
        };

        Assert.Null(parameters.Cursor);
        Assert.False(parameters.RawQueryData.ContainsKey("cursor"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new TopUpListByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            IncludeInactive = true,
            Limit = 1,

            Cursor = null,
        };

        Assert.Null(parameters.Cursor);
        Assert.True(parameters.RawQueryData.ContainsKey("cursor"));
    }

    [Fact]
    public void Url_Works()
    {
        TopUpListByExternalIDParams parameters = new()
        {
            ExternalCustomerID = "external_customer_id",
            Cursor = "cursor",
            IncludeInactive = true,
            Limit = 1,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/customers/external_customer_id/external_customer_id/credits/top_ups?cursor=cursor&include_inactive=true&limit=1"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new TopUpListByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            Cursor = "cursor",
            IncludeInactive = true,
            Limit = 1,
        };

        TopUpListByExternalIDParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
