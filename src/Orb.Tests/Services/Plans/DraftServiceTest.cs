using System.Threading.Tasks;

namespace Orb.Tests.Services.Plans;

public class DraftServiceTest : TestBase
{
    [Fact]
    public async Task Discard_Works()
    {
        await this.client.Plans.Draft.Discard(
            "plan_id",
            new(),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task Fetch_Works()
    {
        var planVersionDraft = await this.client.Plans.Draft.Fetch(
            "plan_id",
            new(),
            TestContext.Current.CancellationToken
        );
        planVersionDraft.Validate();
    }

    [Fact]
    public async Task Publish_Works()
    {
        var planVersion = await this.client.Plans.Draft.Publish(
            "plan_id",
            new(),
            TestContext.Current.CancellationToken
        );
        planVersion.Validate();
    }

    [Fact]
    public async Task Save_Works()
    {
        var planVersionDraft = await this.client.Plans.Draft.Save(
            "plan_id",
            new(),
            TestContext.Current.CancellationToken
        );
        planVersionDraft.Validate();
    }
}
