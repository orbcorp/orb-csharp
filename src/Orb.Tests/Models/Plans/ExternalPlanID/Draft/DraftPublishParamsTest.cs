using System;
using Orb.Models.Plans.ExternalPlanID.Draft;

namespace Orb.Tests.Models.Plans.ExternalPlanID.Draft;

public class DraftPublishParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new DraftPublishParams
        {
            ExternalPlanID = "external_plan_id",
            SetAsDefault = true,
        };

        string expectedExternalPlanID = "external_plan_id";
        bool expectedSetAsDefault = true;

        Assert.Equal(expectedExternalPlanID, parameters.ExternalPlanID);
        Assert.Equal(expectedSetAsDefault, parameters.SetAsDefault);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new DraftPublishParams { ExternalPlanID = "external_plan_id" };

        Assert.Null(parameters.SetAsDefault);
        Assert.False(parameters.RawBodyData.ContainsKey("set_as_default"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new DraftPublishParams
        {
            ExternalPlanID = "external_plan_id",

            // Null should be interpreted as omitted for these properties
            SetAsDefault = null,
        };

        Assert.Null(parameters.SetAsDefault);
        Assert.False(parameters.RawBodyData.ContainsKey("set_as_default"));
    }

    [Fact]
    public void Url_Works()
    {
        DraftPublishParams parameters = new() { ExternalPlanID = "external_plan_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/plans/external_plan_id/external_plan_id/draft/publish"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new DraftPublishParams
        {
            ExternalPlanID = "external_plan_id",
            SetAsDefault = true,
        };

        DraftPublishParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
