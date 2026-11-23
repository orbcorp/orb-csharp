using System.Threading.Tasks;

namespace Orb.Tests.Services.Account;

public class PaymentGatewayConnectionServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Account.PaymentGatewayConnections.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Fetch_Works()
    {
        var paymentGatewayConnection = await this.client.Account.PaymentGatewayConnections.Fetch(
            "payment_gateway_connection_id",
            new(),
            TestContext.Current.CancellationToken
        );
        paymentGatewayConnection.Validate();
    }
}
