using System;
using Orb.Models.Customers;

namespace Orb.Tests.Models.Customers;

public class CustomerCreatePortalSessionByExternalIDParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CustomerCreatePortalSessionByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            ExpiresInMinutes = 1,
            InvalidateExisting = true,
        };

        string expectedExternalCustomerID = "external_customer_id";
        long expectedExpiresInMinutes = 1;
        bool expectedInvalidateExisting = true;

        Assert.Equal(expectedExternalCustomerID, parameters.ExternalCustomerID);
        Assert.Equal(expectedExpiresInMinutes, parameters.ExpiresInMinutes);
        Assert.Equal(expectedInvalidateExisting, parameters.InvalidateExisting);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new CustomerCreatePortalSessionByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
        };

        Assert.Null(parameters.ExpiresInMinutes);
        Assert.False(parameters.RawBodyData.ContainsKey("expires_in_minutes"));
        Assert.Null(parameters.InvalidateExisting);
        Assert.False(parameters.RawBodyData.ContainsKey("invalidate_existing"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new CustomerCreatePortalSessionByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",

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
        CustomerCreatePortalSessionByExternalIDParams parameters = new()
        {
            ExternalCustomerID = "external_customer_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/customers/external_customer_id/external_customer_id/portal_sessions"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CustomerCreatePortalSessionByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            ExpiresInMinutes = 1,
            InvalidateExisting = true,
        };

        CustomerCreatePortalSessionByExternalIDParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
