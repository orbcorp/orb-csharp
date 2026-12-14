using System;
using Orb.Models.Customers;

namespace Orb.Tests.Models.Customers;

public class CustomerResetPortalUrlByExternalIDParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CustomerResetPortalUrlByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
        };

        string expectedExternalCustomerID = "external_customer_id";

        Assert.Equal(expectedExternalCustomerID, parameters.ExternalCustomerID);
    }

    [Fact]
    public void Url_Works()
    {
        CustomerResetPortalUrlByExternalIDParams parameters = new()
        {
            ExternalCustomerID = "external_customer_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/customers/external_customer_id/external_customer_id/reset_portal_url"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CustomerResetPortalUrlByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
        };

        CustomerResetPortalUrlByExternalIDParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
