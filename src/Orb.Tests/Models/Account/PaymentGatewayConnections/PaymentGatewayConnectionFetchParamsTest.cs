using System;
using Orb.Models.Account.PaymentGatewayConnections;

namespace Orb.Tests.Models.Account.PaymentGatewayConnections;

public class PaymentGatewayConnectionFetchParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PaymentGatewayConnectionFetchParams
        {
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        string expectedPaymentGatewayConnectionID = "payment_gateway_connection_id";

        Assert.Equal(expectedPaymentGatewayConnectionID, parameters.PaymentGatewayConnectionID);
    }

    [Fact]
    public void Url_Works()
    {
        PaymentGatewayConnectionFetchParams parameters = new()
        {
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/account/payment_gateway_connections/payment_gateway_connection_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PaymentGatewayConnectionFetchParams
        {
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        PaymentGatewayConnectionFetchParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
