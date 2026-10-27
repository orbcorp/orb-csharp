using System;
using Orb.Models.Customers.Credits;

namespace Orb.Tests.Models.Customers.Credits;

public class CreditFetchBalanceByExternalIDParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CreditFetchBalanceByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            Currency = "currency",
        };

        string expectedExternalCustomerID = "external_customer_id";
        string expectedCurrency = "currency";

        Assert.Equal(expectedExternalCustomerID, parameters.ExternalCustomerID);
        Assert.Equal(expectedCurrency, parameters.Currency);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new CreditFetchBalanceByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
        };

        Assert.Null(parameters.Currency);
        Assert.False(parameters.RawQueryData.ContainsKey("currency"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new CreditFetchBalanceByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",

            Currency = null,
        };

        Assert.Null(parameters.Currency);
        Assert.True(parameters.RawQueryData.ContainsKey("currency"));
    }

    [Fact]
    public void Url_Works()
    {
        CreditFetchBalanceByExternalIDParams parameters = new()
        {
            ExternalCustomerID = "external_customer_id",
            Currency = "currency",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/customers/external_customer_id/external_customer_id/credits/balance?currency=currency"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CreditFetchBalanceByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            Currency = "currency",
        };

        CreditFetchBalanceByExternalIDParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
