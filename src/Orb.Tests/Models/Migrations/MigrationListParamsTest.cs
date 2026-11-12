using System;
using Orb.Models.Migrations;

namespace Orb.Tests.Models.Migrations;

public class MigrationListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new MigrationListParams
        {
            Cursor = "cursor",
            ExternalPlanID = "external_plan_id",
            Limit = 1,
            PlanID = "plan_id",
        };

        string expectedCursor = "cursor";
        string expectedExternalPlanID = "external_plan_id";
        long expectedLimit = 1;
        string expectedPlanID = "plan_id";

        Assert.Equal(expectedCursor, parameters.Cursor);
        Assert.Equal(expectedExternalPlanID, parameters.ExternalPlanID);
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedPlanID, parameters.PlanID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new MigrationListParams
        {
            Cursor = "cursor",
            ExternalPlanID = "external_plan_id",
            PlanID = "plan_id",
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new MigrationListParams
        {
            Cursor = "cursor",
            ExternalPlanID = "external_plan_id",
            PlanID = "plan_id",

            // Null should be interpreted as omitted for these properties
            Limit = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new MigrationListParams { Limit = 1 };

        Assert.Null(parameters.Cursor);
        Assert.False(parameters.RawQueryData.ContainsKey("cursor"));
        Assert.Null(parameters.ExternalPlanID);
        Assert.False(parameters.RawQueryData.ContainsKey("external_plan_id"));
        Assert.Null(parameters.PlanID);
        Assert.False(parameters.RawQueryData.ContainsKey("plan_id"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new MigrationListParams
        {
            Limit = 1,

            Cursor = null,
            ExternalPlanID = null,
            PlanID = null,
        };

        Assert.Null(parameters.Cursor);
        Assert.True(parameters.RawQueryData.ContainsKey("cursor"));
        Assert.Null(parameters.ExternalPlanID);
        Assert.True(parameters.RawQueryData.ContainsKey("external_plan_id"));
        Assert.Null(parameters.PlanID);
        Assert.True(parameters.RawQueryData.ContainsKey("plan_id"));
    }

    [Fact]
    public void Url_Works()
    {
        MigrationListParams parameters = new()
        {
            Cursor = "cursor",
            ExternalPlanID = "external_plan_id",
            Limit = 1,
            PlanID = "plan_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/migrations?cursor=cursor&external_plan_id=external_plan_id&limit=1&plan_id=plan_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new MigrationListParams
        {
            Cursor = "cursor",
            ExternalPlanID = "external_plan_id",
            Limit = 1,
            PlanID = "plan_id",
        };

        MigrationListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
