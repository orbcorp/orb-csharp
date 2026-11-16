using System;
using Orb.Models.Plans;

namespace Orb.Tests.Models.Plans;

public class PlanSetDefaultPlanVersionParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PlanSetDefaultPlanVersionParams { PlanID = "plan_id", Version = 0 };

        string expectedPlanID = "plan_id";
        long expectedVersion = 0;

        Assert.Equal(expectedPlanID, parameters.PlanID);
        Assert.Equal(expectedVersion, parameters.Version);
    }

    [Fact]
    public void Url_Works()
    {
        PlanSetDefaultPlanVersionParams parameters = new() { PlanID = "plan_id", Version = 0 };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.withorb.com/v1/plans/plan_id/set_default_version"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PlanSetDefaultPlanVersionParams { PlanID = "plan_id", Version = 0 };

        PlanSetDefaultPlanVersionParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
