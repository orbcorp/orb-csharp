using System;
using Orb.Models.Plans.ExternalPlanID.Draft;

namespace Orb.Tests.Models.Plans.ExternalPlanID.Draft;

public class DraftDiscardParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new DraftDiscardParams { ExternalPlanID = "external_plan_id" };

        string expectedExternalPlanID = "external_plan_id";

        Assert.Equal(expectedExternalPlanID, parameters.ExternalPlanID);
    }

    [Fact]
    public void Url_Works()
    {
        DraftDiscardParams parameters = new() { ExternalPlanID = "external_plan_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.withorb.com/v1/plans/external_plan_id/external_plan_id/draft"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new DraftDiscardParams { ExternalPlanID = "external_plan_id" };

        DraftDiscardParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
