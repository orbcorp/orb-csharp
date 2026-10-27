using System;
using Orb.Models.Customers.Credits;

namespace Orb.Tests.Models.Customers.Credits;

public class CreditFetchBalanceParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CreditFetchBalanceParams
        {
            CustomerID = "customer_id",
            Currency = "currency",
        };

        string expectedCustomerID = "customer_id";
        string expectedCurrency = "currency";

        Assert.Equal(expectedCustomerID, parameters.CustomerID);
        Assert.Equal(expectedCurrency, parameters.Currency);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new CreditFetchBalanceParams { CustomerID = "customer_id" };

        Assert.Null(parameters.Currency);
        Assert.False(parameters.RawQueryData.ContainsKey("currency"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new CreditFetchBalanceParams
        {
            CustomerID = "customer_id",

            Currency = null,
        };

        Assert.Null(parameters.Currency);
        Assert.True(parameters.RawQueryData.ContainsKey("currency"));
    }

    [Fact]
    public void Url_Works()
    {
        CreditFetchBalanceParams parameters = new()
        {
            CustomerID = "customer_id",
            Currency = "currency",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/customers/customer_id/credits/balance?currency=currency"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CreditFetchBalanceParams
        {
            CustomerID = "customer_id",
            Currency = "currency",
        };

        CreditFetchBalanceParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
