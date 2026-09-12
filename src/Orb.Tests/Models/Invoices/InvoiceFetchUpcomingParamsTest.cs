using System;
using Orb.Models.Invoices;

namespace Orb.Tests.Models.Invoices;

public class InvoiceFetchUpcomingParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new InvoiceFetchUpcomingParams
        {
            SubscriptionID = "subscription_id",
            IncludeZeroQuantityLineItems = true,
        };

        string expectedSubscriptionID = "subscription_id";
        bool expectedIncludeZeroQuantityLineItems = true;

        Assert.Equal(expectedSubscriptionID, parameters.SubscriptionID);
        Assert.Equal(expectedIncludeZeroQuantityLineItems, parameters.IncludeZeroQuantityLineItems);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new InvoiceFetchUpcomingParams { SubscriptionID = "subscription_id" };

        Assert.Null(parameters.IncludeZeroQuantityLineItems);
        Assert.False(parameters.RawQueryData.ContainsKey("include_zero_quantity_line_items"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new InvoiceFetchUpcomingParams
        {
            SubscriptionID = "subscription_id",

            IncludeZeroQuantityLineItems = null,
        };

        Assert.Null(parameters.IncludeZeroQuantityLineItems);
        Assert.True(parameters.RawQueryData.ContainsKey("include_zero_quantity_line_items"));
    }

    [Fact]
    public void Url_Works()
    {
        InvoiceFetchUpcomingParams parameters = new()
        {
            SubscriptionID = "subscription_id",
            IncludeZeroQuantityLineItems = true,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/invoices/upcoming?subscription_id=subscription_id&include_zero_quantity_line_items=true"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new InvoiceFetchUpcomingParams
        {
            SubscriptionID = "subscription_id",
            IncludeZeroQuantityLineItems = true,
        };

        InvoiceFetchUpcomingParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
