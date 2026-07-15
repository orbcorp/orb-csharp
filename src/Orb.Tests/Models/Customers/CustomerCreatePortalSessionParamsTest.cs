using System;
using Orb.Models.Customers;

namespace Orb.Tests.Models.Customers;

public class CustomerCreatePortalSessionParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CustomerCreatePortalSessionParams
        {
            CustomerID = "customer_id",
            ExpiresInMinutes = 1,
            InvalidateExisting = true,
        };

        string expectedCustomerID = "customer_id";
        long expectedExpiresInMinutes = 1;
        bool expectedInvalidateExisting = true;

        Assert.Equal(expectedCustomerID, parameters.CustomerID);
        Assert.Equal(expectedExpiresInMinutes, parameters.ExpiresInMinutes);
        Assert.Equal(expectedInvalidateExisting, parameters.InvalidateExisting);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new CustomerCreatePortalSessionParams { CustomerID = "customer_id" };

        Assert.Null(parameters.ExpiresInMinutes);
        Assert.False(parameters.RawBodyData.ContainsKey("expires_in_minutes"));
        Assert.Null(parameters.InvalidateExisting);
        Assert.False(parameters.RawBodyData.ContainsKey("invalidate_existing"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new CustomerCreatePortalSessionParams
        {
            CustomerID = "customer_id",

            // Null should be interpreted as omitted for these properties
            ExpiresInMinutes = null,
            InvalidateExisting = null,
        };

        Assert.Null(parameters.ExpiresInMinutes);
        Assert.False(parameters.RawBodyData.ContainsKey("expires_in_minutes"));
        Assert.Null(parameters.InvalidateExisting);
        Assert.False(parameters.RawBodyData.ContainsKey("invalidate_existing"));
    }

    [Fact]
    public void Url_Works()
    {
        CustomerCreatePortalSessionParams parameters = new() { CustomerID = "customer_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.withorb.com/v1/customers/customer_id/portal_sessions"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CustomerCreatePortalSessionParams
        {
            CustomerID = "customer_id",
            ExpiresInMinutes = 1,
            InvalidateExisting = true,
        };

        CustomerCreatePortalSessionParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
