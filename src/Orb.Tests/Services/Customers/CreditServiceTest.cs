using System.Threading.Tasks;

namespace Orb.Tests.Services.Customers;

public class CreditServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Customers.Credits.List(
            "customer_id",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task FetchBalance_Works()
    {
        var response = await this.client.Customers.Credits.FetchBalance(
            "customer_id",
            new(),
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task FetchBalanceByExternalID_Works()
    {
        var response = await this.client.Customers.Credits.FetchBalanceByExternalID(
            "external_customer_id",
            new(),
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task ListByExternalID_Works()
    {
        var page = await this.client.Customers.Credits.ListByExternalID(
            "external_customer_id",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }
}
