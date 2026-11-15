using System.Threading.Tasks;

namespace Orb.Tests.Services.Plans.ExternalPlanID;

public class DraftServiceTest : TestBase
{
    [Fact]
    public async Task Discard_Works()
    {
        await this.client.Plans.ExternalPlanID.Draft.Discard(
            "external_plan_id",
            new(),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task Fetch_Works()
    {
        var planVersionDraft = await this.client.Plans.ExternalPlanID.Draft.Fetch(
            "external_plan_id",
            new(),
            TestContext.Current.CancellationToken
        );
        planVersionDraft.Validate();
    }

    [Fact]
    public async Task Publish_Works()
    {
        var planVersion = await this.client.Plans.ExternalPlanID.Draft.Publish(
            "external_plan_id",
            new(),
            TestContext.Current.CancellationToken
        );
        planVersion.Validate();
    }

    [Fact]
    public async Task Save_Works()
    {
        var planVersionDraft = await this.client.Plans.ExternalPlanID.Draft.Save(
            "external_plan_id",
            new(),
            TestContext.Current.CancellationToken
        );
        planVersionDraft.Validate();
    }
}
