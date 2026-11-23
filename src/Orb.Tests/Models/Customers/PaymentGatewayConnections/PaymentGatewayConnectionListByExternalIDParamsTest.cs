using System;
using Orb.Models.Customers.PaymentGatewayConnections;

namespace Orb.Tests.Models.Customers.PaymentGatewayConnections;

public class PaymentGatewayConnectionListByExternalIDParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PaymentGatewayConnectionListByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            BillingEntityID = "billing_entity_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        string expectedExternalCustomerID = "external_customer_id";
        string expectedBillingEntityID = "billing_entity_id";
        string expectedPaymentGatewayConnectionID = "payment_gateway_connection_id";

        Assert.Equal(expectedExternalCustomerID, parameters.ExternalCustomerID);
        Assert.Equal(expectedBillingEntityID, parameters.BillingEntityID);
        Assert.Equal(expectedPaymentGatewayConnectionID, parameters.PaymentGatewayConnectionID);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PaymentGatewayConnectionListByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
        };

        Assert.Null(parameters.BillingEntityID);
        Assert.False(parameters.RawQueryData.ContainsKey("billing_entity_id"));
        Assert.Null(parameters.PaymentGatewayConnectionID);
        Assert.False(parameters.RawQueryData.ContainsKey("payment_gateway_connection_id"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new PaymentGatewayConnectionListByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",

            BillingEntityID = null,
            PaymentGatewayConnectionID = null,
        };

        Assert.Null(parameters.BillingEntityID);
        Assert.True(parameters.RawQueryData.ContainsKey("billing_entity_id"));
        Assert.Null(parameters.PaymentGatewayConnectionID);
        Assert.True(parameters.RawQueryData.ContainsKey("payment_gateway_connection_id"));
    }

    [Fact]
    public void Url_Works()
    {
        PaymentGatewayConnectionListByExternalIDParams parameters = new()
        {
            ExternalCustomerID = "external_customer_id",
            BillingEntityID = "billing_entity_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/customers/external_customer_id/external_customer_id/payment_gateway_connections?billing_entity_id=billing_entity_id&payment_gateway_connection_id=payment_gateway_connection_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PaymentGatewayConnectionListByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            BillingEntityID = "billing_entity_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        PaymentGatewayConnectionListByExternalIDParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
