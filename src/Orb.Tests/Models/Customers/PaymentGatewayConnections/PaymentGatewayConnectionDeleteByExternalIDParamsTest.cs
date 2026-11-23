using System;
using Orb.Models.Customers.PaymentGatewayConnections;

namespace Orb.Tests.Models.Customers.PaymentGatewayConnections;

public class PaymentGatewayConnectionDeleteByExternalIDParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PaymentGatewayConnectionDeleteByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        string expectedExternalCustomerID = "external_customer_id";
        string expectedPaymentGatewayConnectionID = "payment_gateway_connection_id";

        Assert.Equal(expectedExternalCustomerID, parameters.ExternalCustomerID);
        Assert.Equal(expectedPaymentGatewayConnectionID, parameters.PaymentGatewayConnectionID);
    }

    [Fact]
    public void Url_Works()
    {
        PaymentGatewayConnectionDeleteByExternalIDParams parameters = new()
        {
            ExternalCustomerID = "external_customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/customers/external_customer_id/external_customer_id/payment_gateway_connections/payment_gateway_connection_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PaymentGatewayConnectionDeleteByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        PaymentGatewayConnectionDeleteByExternalIDParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
