using System;
using Orb.Models.Plans.Draft;

namespace Orb.Tests.Models.Plans.Draft;

public class DraftDiscardParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new DraftDiscardParams { PlanID = "plan_id" };

        string expectedPlanID = "plan_id";

        Assert.Equal(expectedPlanID, parameters.PlanID);
    }

    [Fact]
    public void Url_Works()
    {
        DraftDiscardParams parameters = new() { PlanID = "plan_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/plans/plan_id/draft"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new DraftDiscardParams { PlanID = "plan_id" };

        DraftDiscardParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
