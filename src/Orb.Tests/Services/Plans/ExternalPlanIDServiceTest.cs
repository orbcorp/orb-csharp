using System.Threading.Tasks;

namespace Orb.Tests.Services.Plans;

public class ExternalPlanIDServiceTest : TestBase
{
    [Fact]
    public async Task Update_Works()
    {
        var plan = await this.client.Plans.ExternalPlanID.Update(
            "external_plan_id",
            new(),
            TestContext.Current.CancellationToken
        );
        plan.Validate();
    }

    [Fact]
    public async Task CreatePlanVersion_Works()
    {
        var planVersion = await this.client.Plans.ExternalPlanID.CreatePlanVersion(
            "external_plan_id",
            new() { Version = 0 },
            TestContext.Current.CancellationToken
        );
        planVersion.Validate();
    }

    [Fact]
    public async Task Fetch_Works()
    {
        var plan = await this.client.Plans.ExternalPlanID.Fetch(
            "external_plan_id",
            new(),
            TestContext.Current.CancellationToken
        );
        plan.Validate();
    }

    [Fact]
    public async Task FetchPlanVersion_Works()
    {
        var planVersion = await this.client.Plans.ExternalPlanID.FetchPlanVersion(
            "version",
            new() { ExternalPlanID = "external_plan_id" },
            TestContext.Current.CancellationToken
        );
        planVersion.Validate();
    }

    [Fact]
    public async Task SetDefaultPlanVersion_Works()
    {
        var plan = await this.client.Plans.ExternalPlanID.SetDefaultPlanVersion(
            "external_plan_id",
            new() { Version = 0 },
            TestContext.Current.CancellationToken
        );
        plan.Validate();
    }
}
