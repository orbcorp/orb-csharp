using System;
using Orb.Models.Customers.PaymentGatewayConnections;

namespace Orb.Tests.Models.Customers.PaymentGatewayConnections;

public class PaymentGatewayConnectionCreateByExternalIDParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PaymentGatewayConnectionCreateByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            IsDefault = true,
            ProviderCustomerID = "x",
        };

        string expectedExternalCustomerID = "external_customer_id";
        string expectedPaymentGatewayConnectionID = "payment_gateway_connection_id";
        bool expectedIsDefault = true;
        string expectedProviderCustomerID = "x";

        Assert.Equal(expectedExternalCustomerID, parameters.ExternalCustomerID);
        Assert.Equal(expectedPaymentGatewayConnectionID, parameters.PaymentGatewayConnectionID);
        Assert.Equal(expectedIsDefault, parameters.IsDefault);
        Assert.Equal(expectedProviderCustomerID, parameters.ProviderCustomerID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PaymentGatewayConnectionCreateByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            ProviderCustomerID = "x",
        };

        Assert.Null(parameters.IsDefault);
        Assert.False(parameters.RawBodyData.ContainsKey("is_default"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new PaymentGatewayConnectionCreateByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            ProviderCustomerID = "x",

            // Null should be interpreted as omitted for these properties
            IsDefault = null,
        };

        Assert.Null(parameters.IsDefault);
        Assert.False(parameters.RawBodyData.ContainsKey("is_default"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PaymentGatewayConnectionCreateByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            IsDefault = true,
        };

        Assert.Null(parameters.ProviderCustomerID);
        Assert.False(parameters.RawBodyData.ContainsKey("provider_customer_id"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new PaymentGatewayConnectionCreateByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            IsDefault = true,

            ProviderCustomerID = null,
        };

        Assert.Null(parameters.ProviderCustomerID);
        Assert.True(parameters.RawBodyData.ContainsKey("provider_customer_id"));
    }

    [Fact]
    public void Url_Works()
    {
        PaymentGatewayConnectionCreateByExternalIDParams parameters = new()
        {
            ExternalCustomerID = "external_customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/customers/external_customer_id/external_customer_id/payment_gateway_connections"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PaymentGatewayConnectionCreateByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            IsDefault = true,
            ProviderCustomerID = "x",
        };

        PaymentGatewayConnectionCreateByExternalIDParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
