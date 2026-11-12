using System.Threading.Tasks;
using Orb.Models.Migrations;

namespace Orb.Tests.Services;

public class MigrationServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var migration = await this.client.Migrations.Create(
            new() { EffectiveTime = EffectiveTime.Immediately, TargetPlanVersionNumber = 0 },
            TestContext.Current.CancellationToken
        );
        migration.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var migration = await this.client.Migrations.Retrieve(
            "migration_id",
            new(),
            TestContext.Current.CancellationToken
        );
        migration.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Migrations.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task Cancel_Works()
    {
        var response = await this.client.Migrations.Cancel(
            "migration_id",
            new(),
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }
}
