using System.Threading.Tasks;

namespace Orb.Tests.Services.Customers;

public class PaymentGatewayConnectionServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var customerPaymentGatewayConnection =
            await this.client.Customers.PaymentGatewayConnections.Create(
                "customer_id",
                new() { PaymentGatewayConnectionID = "payment_gateway_connection_id" },
                TestContext.Current.CancellationToken
            );
        customerPaymentGatewayConnection.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var customerPaymentGatewayConnection =
            await this.client.Customers.PaymentGatewayConnections.Update(
                "payment_gateway_connection_id",
                new() { CustomerID = "customer_id" },
                TestContext.Current.CancellationToken
            );
        customerPaymentGatewayConnection.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var paymentGatewayConnections = await this.client.Customers.PaymentGatewayConnections.List(
            "customer_id",
            new(),
            TestContext.Current.CancellationToken
        );
        paymentGatewayConnections.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        var customerPaymentGatewayConnection =
            await this.client.Customers.PaymentGatewayConnections.Delete(
                "payment_gateway_connection_id",
                new() { CustomerID = "customer_id" },
                TestContext.Current.CancellationToken
            );
        customerPaymentGatewayConnection.Validate();
    }

    [Fact]
    public async Task CreateByExternalID_Works()
    {
        var customerPaymentGatewayConnection =
            await this.client.Customers.PaymentGatewayConnections.CreateByExternalID(
                "external_customer_id",
                new() { PaymentGatewayConnectionID = "payment_gateway_connection_id" },
                TestContext.Current.CancellationToken
            );
        customerPaymentGatewayConnection.Validate();
    }

    [Fact]
    public async Task DeleteByExternalID_Works()
    {
        var customerPaymentGatewayConnection =
            await this.client.Customers.PaymentGatewayConnections.DeleteByExternalID(
                "payment_gateway_connection_id",
                new() { ExternalCustomerID = "external_customer_id" },
                TestContext.Current.CancellationToken
            );
        customerPaymentGatewayConnection.Validate();
    }

    [Fact]
    public async Task ListByExternalID_Works()
    {
        var response = await this.client.Customers.PaymentGatewayConnections.ListByExternalID(
            "external_customer_id",
            new(),
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task UpdateByExternalID_Works()
    {
        var customerPaymentGatewayConnection =
            await this.client.Customers.PaymentGatewayConnections.UpdateByExternalID(
                "payment_gateway_connection_id",
                new() { ExternalCustomerID = "external_customer_id" },
                TestContext.Current.CancellationToken
            );
        customerPaymentGatewayConnection.Validate();
    }
}
