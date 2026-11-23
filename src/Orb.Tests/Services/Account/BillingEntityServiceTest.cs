using System.Threading.Tasks;

namespace Orb.Tests.Services.Account;

public class BillingEntityServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var billingEntity = await this.client.Account.BillingEntities.Create(
            new()
            {
                Address = new()
                {
                    Country = "x",
                    City = "city",
                    Line1 = "line1",
                    Line2 = "line2",
                    PostalCode = "postal_code",
                    State = "state",
                },
                LegalName = "x",
                Name = "x",
            },
            TestContext.Current.CancellationToken
        );
        billingEntity.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var billingEntity = await this.client.Account.BillingEntities.Update(
            "billing_entity_id",
            new(),
            TestContext.Current.CancellationToken
        );
        billingEntity.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Account.BillingEntities.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Archive_Works()
    {
        var billingEntity = await this.client.Account.BillingEntities.Archive(
            "billing_entity_id",
            new(),
            TestContext.Current.CancellationToken
        );
        billingEntity.Validate();
    }

    [Fact]
    public async Task ArchiveByExternalID_Works()
    {
        var billingEntity = await this.client.Account.BillingEntities.ArchiveByExternalID(
            "external_billing_entity_id",
            new(),
            TestContext.Current.CancellationToken
        );
        billingEntity.Validate();
    }

    [Fact]
    public async Task Fetch_Works()
    {
        var billingEntity = await this.client.Account.BillingEntities.Fetch(
            "billing_entity_id",
            new(),
            TestContext.Current.CancellationToken
        );
        billingEntity.Validate();
    }

    [Fact]
    public async Task FetchByExternalID_Works()
    {
        var billingEntity = await this.client.Account.BillingEntities.FetchByExternalID(
            "external_billing_entity_id",
            new(),
            TestContext.Current.CancellationToken
        );
        billingEntity.Validate();
    }

    [Fact]
    public async Task Unarchive_Works()
    {
        var billingEntity = await this.client.Account.BillingEntities.Unarchive(
            "billing_entity_id",
            new(),
            TestContext.Current.CancellationToken
        );
        billingEntity.Validate();
    }

    [Fact]
    public async Task UnarchiveByExternalID_Works()
    {
        var billingEntity = await this.client.Account.BillingEntities.UnarchiveByExternalID(
            "external_billing_entity_id",
            new(),
            TestContext.Current.CancellationToken
        );
        billingEntity.Validate();
    }

    [Fact]
    public async Task UpdateByExternalID_Works()
    {
        var billingEntity = await this.client.Account.BillingEntities.UpdateByExternalID(
            "external_billing_entity_id",
            new(),
            TestContext.Current.CancellationToken
        );
        billingEntity.Validate();
    }
}
