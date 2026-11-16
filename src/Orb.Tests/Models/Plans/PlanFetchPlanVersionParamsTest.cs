using System;
using Orb.Models.Plans;

namespace Orb.Tests.Models.Plans;

public class PlanFetchPlanVersionParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PlanFetchPlanVersionParams { PlanID = "plan_id", Version = "version" };

        string expectedPlanID = "plan_id";
        string expectedVersion = "version";

        Assert.Equal(expectedPlanID, parameters.PlanID);
        Assert.Equal(expectedVersion, parameters.Version);
    }

    [Fact]
    public void Url_Works()
    {
        PlanFetchPlanVersionParams parameters = new() { PlanID = "plan_id", Version = "version" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.withorb.com/v1/plans/plan_id/versions/version"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PlanFetchPlanVersionParams { PlanID = "plan_id", Version = "version" };

        PlanFetchPlanVersionParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
