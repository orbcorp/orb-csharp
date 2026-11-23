using System;
using Orb.Models.Customers.PaymentGatewayConnections;

namespace Orb.Tests.Models.Customers.PaymentGatewayConnections;

public class PaymentGatewayConnectionDeleteParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PaymentGatewayConnectionDeleteParams
        {
            CustomerID = "customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        string expectedCustomerID = "customer_id";
        string expectedPaymentGatewayConnectionID = "payment_gateway_connection_id";

        Assert.Equal(expectedCustomerID, parameters.CustomerID);
        Assert.Equal(expectedPaymentGatewayConnectionID, parameters.PaymentGatewayConnectionID);
    }

    [Fact]
    public void Url_Works()
    {
        PaymentGatewayConnectionDeleteParams parameters = new()
        {
            CustomerID = "customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/customers/customer_id/payment_gateway_connections/payment_gateway_connection_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PaymentGatewayConnectionDeleteParams
        {
            CustomerID = "customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        PaymentGatewayConnectionDeleteParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
