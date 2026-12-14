using System;
using Orb.Models.Customers;

namespace Orb.Tests.Models.Customers;

public class CustomerResetPortalUrlParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CustomerResetPortalUrlParams { CustomerID = "customer_id" };

        string expectedCustomerID = "customer_id";

        Assert.Equal(expectedCustomerID, parameters.CustomerID);
    }

    [Fact]
    public void Url_Works()
    {
        CustomerResetPortalUrlParams parameters = new() { CustomerID = "customer_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.withorb.com/v1/customers/customer_id/reset_portal_url"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CustomerResetPortalUrlParams { CustomerID = "customer_id" };

        CustomerResetPortalUrlParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
