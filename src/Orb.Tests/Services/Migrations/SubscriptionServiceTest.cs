using System.Threading.Tasks;

namespace Orb.Tests.Services.Migrations;

public class SubscriptionServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Migrations.Subscriptions.List(
            "migration_id",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }
}
