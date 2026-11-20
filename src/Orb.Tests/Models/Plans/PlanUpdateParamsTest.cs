using System;
using System.Collections.Generic;
using Orb.Models.Plans;

namespace Orb.Tests.Models.Plans;

public class PlanUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PlanUpdateParams
        {
            PlanID = "plan_id",
            BillingEntityID = "billing_entity_id",
            Description = "description",
            ExternalPlanID = "external_plan_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Name = "name",
        };

        string expectedPlanID = "plan_id";
        string expectedBillingEntityID = "billing_entity_id";
        string expectedDescription = "description";
        string expectedExternalPlanID = "external_plan_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "name";

        Assert.Equal(expectedPlanID, parameters.PlanID);
        Assert.Equal(expectedBillingEntityID, parameters.BillingEntityID);
        Assert.Equal(expectedDescription, parameters.Description);
        Assert.Equal(expectedExternalPlanID, parameters.ExternalPlanID);
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, parameters.Name);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PlanUpdateParams { PlanID = "plan_id" };

        Assert.Null(parameters.BillingEntityID);
        Assert.False(parameters.RawBodyData.ContainsKey("billing_entity_id"));
        Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.ExternalPlanID);
        Assert.False(parameters.RawBodyData.ContainsKey("external_plan_id"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new PlanUpdateParams
        {
            PlanID = "plan_id",

            BillingEntityID = null,
            Description = null,
            ExternalPlanID = null,
            Metadata = null,
            Name = null,
        };

        Assert.Null(parameters.BillingEntityID);
        Assert.True(parameters.RawBodyData.ContainsKey("billing_entity_id"));
        Assert.Null(parameters.Description);
        Assert.True(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.ExternalPlanID);
        Assert.True(parameters.RawBodyData.ContainsKey("external_plan_id"));
        Assert.Null(parameters.Metadata);
        Assert.True(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));
    }

    [Fact]
    public void Url_Works()
    {
        PlanUpdateParams parameters = new() { PlanID = "plan_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/plans/plan_id"), url));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PlanUpdateParams
        {
            PlanID = "plan_id",
            BillingEntityID = "billing_entity_id",
            Description = "description",
            ExternalPlanID = "external_plan_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Name = "name",
        };

        PlanUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
