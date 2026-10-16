using System.Threading.Tasks;
using Orb.Models.Alerts;

namespace Orb.Tests.Services;

public class AlertServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var alert = await this.client.Alerts.Retrieve(
            "alert_id",
            new(),
            TestContext.Current.CancellationToken
        );
        alert.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var alert = await this.client.Alerts.Update(
            "alert_configuration_id",
            new() { Thresholds = [new(0)] },
            TestContext.Current.CancellationToken
        );
        alert.Validate();
    }

    [Fact(Skip = "plan_version=0 breaks Prism")]
    public async Task List_Works()
    {
        var page = await this.client.Alerts.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        await this.client.Alerts.Delete(
            "alert_configuration_id",
            new(),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task CreateForCustomer_Works()
    {
        var alert = await this.client.Alerts.CreateForCustomer(
            "customer_id",
            new() { Currency = "currency", Type = Type.CreditBalanceDepleted },
            TestContext.Current.CancellationToken
        );
        alert.Validate();
    }

    [Fact]
    public async Task CreateForExternalCustomer_Works()
    {
        var alert = await this.client.Alerts.CreateForExternalCustomer(
            "external_customer_id",
            new()
            {
                Currency = "currency",
                Type = AlertCreateForExternalCustomerParamsType.CreditBalanceDepleted,
            },
            TestContext.Current.CancellationToken
        );
        alert.Validate();
    }

    [Fact]
    public async Task CreateForPlan_Works()
    {
        var alert = await this.client.Alerts.CreateForPlan(
            "plan_id",
            new() { Thresholds = [new(0)], Type = AlertCreateForPlanParamsType.UsageExceeded },
            TestContext.Current.CancellationToken
        );
        alert.Validate();
    }

    [Fact]
    public async Task CreateForSubscription_Works()
    {
        var alert = await this.client.Alerts.CreateForSubscription(
            "subscription_id",
            new()
            {
                Thresholds = [new(0)],
                Type = AlertCreateForSubscriptionParamsType.UsageExceeded,
            },
            TestContext.Current.CancellationToken
        );
        alert.Validate();
    }

    [Fact]
    public async Task Disable_Works()
    {
        var alert = await this.client.Alerts.Disable(
            "alert_configuration_id",
            new(),
            TestContext.Current.CancellationToken
        );
        alert.Validate();
    }

    [Fact]
    public async Task Enable_Works()
    {
        var alert = await this.client.Alerts.Enable(
            "alert_configuration_id",
            new(),
            TestContext.Current.CancellationToken
        );
        alert.Validate();
    }
}
