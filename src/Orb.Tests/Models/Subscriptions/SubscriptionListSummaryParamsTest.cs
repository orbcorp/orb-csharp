using System;
using System.Text.Json;
using Orb.Core;
using Orb.Models.Subscriptions;

namespace Orb.Tests.Models.Subscriptions;

public class SubscriptionListSummaryParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new SubscriptionListSummaryParams
        {
            BillingEntityID = "billing_entity_id",
            CreatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Cursor = "cursor",
            CustomerID = "string",
            ExternalCustomerID = "string",
            ExternalPlanID = "external_plan_id",
            Limit = 1,
            PlanID = "plan_id",
            Status = SubscriptionStatusFilter.Active,
        };

        string expectedBillingEntityID = "billing_entity_id";
        DateTimeOffset expectedCreatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedCreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedCreatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedCreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCursor = "cursor";
        SubscriptionListSummaryParamsCustomerID expectedCustomerID = "string";
        SubscriptionListSummaryParamsExternalCustomerID expectedExternalCustomerID = "string";
        string expectedExternalPlanID = "external_plan_id";
        long expectedLimit = 1;
        string expectedPlanID = "plan_id";
        SubscriptionListSummaryParamsStatus expectedStatus = SubscriptionStatusFilter.Active;

        Assert.Equal(expectedBillingEntityID, parameters.BillingEntityID);
        Assert.Equal(expectedCreatedAtGt, parameters.CreatedAtGt);
        Assert.Equal(expectedCreatedAtGte, parameters.CreatedAtGte);
        Assert.Equal(expectedCreatedAtLt, parameters.CreatedAtLt);
        Assert.Equal(expectedCreatedAtLte, parameters.CreatedAtLte);
        Assert.Equal(expectedCursor, parameters.Cursor);
        Assert.Equal(expectedCustomerID, parameters.CustomerID);
        Assert.Equal(expectedExternalCustomerID, parameters.ExternalCustomerID);
        Assert.Equal(expectedExternalPlanID, parameters.ExternalPlanID);
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedPlanID, parameters.PlanID);
        Assert.Equal(expectedStatus, parameters.Status);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new SubscriptionListSummaryParams
        {
            BillingEntityID = "billing_entity_id",
            CreatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Cursor = "cursor",
            CustomerID = "string",
            ExternalCustomerID = "string",
            ExternalPlanID = "external_plan_id",
            PlanID = "plan_id",
            Status = SubscriptionStatusFilter.Active,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new SubscriptionListSummaryParams
        {
            BillingEntityID = "billing_entity_id",
            CreatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Cursor = "cursor",
            CustomerID = "string",
            ExternalCustomerID = "string",
            ExternalPlanID = "external_plan_id",
            PlanID = "plan_id",
            Status = SubscriptionStatusFilter.Active,

            // Null should be interpreted as omitted for these properties
            Limit = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new SubscriptionListSummaryParams { Limit = 1 };

        Assert.Null(parameters.BillingEntityID);
        Assert.False(parameters.RawQueryData.ContainsKey("billing_entity_id"));
        Assert.Null(parameters.CreatedAtGt);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at[gt]"));
        Assert.Null(parameters.CreatedAtGte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at[gte]"));
        Assert.Null(parameters.CreatedAtLt);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at[lt]"));
        Assert.Null(parameters.CreatedAtLte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at[lte]"));
        Assert.Null(parameters.Cursor);
        Assert.False(parameters.RawQueryData.ContainsKey("cursor"));
        Assert.Null(parameters.CustomerID);
        Assert.False(parameters.RawQueryData.ContainsKey("customer_id"));
        Assert.Null(parameters.ExternalCustomerID);
        Assert.False(parameters.RawQueryData.ContainsKey("external_customer_id"));
        Assert.Null(parameters.ExternalPlanID);
        Assert.False(parameters.RawQueryData.ContainsKey("external_plan_id"));
        Assert.Null(parameters.PlanID);
        Assert.False(parameters.RawQueryData.ContainsKey("plan_id"));
        Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new SubscriptionListSummaryParams
        {
            Limit = 1,

            BillingEntityID = null,
            CreatedAtGt = null,
            CreatedAtGte = null,
            CreatedAtLt = null,
            CreatedAtLte = null,
            Cursor = null,
            CustomerID = null,
            ExternalCustomerID = null,
            ExternalPlanID = null,
            PlanID = null,
            Status = null,
        };

        Assert.Null(parameters.BillingEntityID);
        Assert.True(parameters.RawQueryData.ContainsKey("billing_entity_id"));
        Assert.Null(parameters.CreatedAtGt);
        Assert.True(parameters.RawQueryData.ContainsKey("created_at[gt]"));
        Assert.Null(parameters.CreatedAtGte);
        Assert.True(parameters.RawQueryData.ContainsKey("created_at[gte]"));
        Assert.Null(parameters.CreatedAtLt);
        Assert.True(parameters.RawQueryData.ContainsKey("created_at[lt]"));
        Assert.Null(parameters.CreatedAtLte);
        Assert.True(parameters.RawQueryData.ContainsKey("created_at[lte]"));
        Assert.Null(parameters.Cursor);
        Assert.True(parameters.RawQueryData.ContainsKey("cursor"));
        Assert.Null(parameters.CustomerID);
        Assert.True(parameters.RawQueryData.ContainsKey("customer_id"));
        Assert.Null(parameters.ExternalCustomerID);
        Assert.True(parameters.RawQueryData.ContainsKey("external_customer_id"));
        Assert.Null(parameters.ExternalPlanID);
        Assert.True(parameters.RawQueryData.ContainsKey("external_plan_id"));
        Assert.Null(parameters.PlanID);
        Assert.True(parameters.RawQueryData.ContainsKey("plan_id"));
        Assert.Null(parameters.Status);
        Assert.True(parameters.RawQueryData.ContainsKey("status"));
    }

    [Fact]
    public void Url_Works()
    {
        SubscriptionListSummaryParams parameters = new()
        {
            BillingEntityID = "billing_entity_id",
            CreatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            CreatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            Cursor = "cursor",
            CustomerID = "string",
            ExternalCustomerID = "string",
            ExternalPlanID = "external_plan_id",
            Limit = 1,
            PlanID = "plan_id",
            Status = SubscriptionStatusFilter.Active,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/subscriptions/summary?billing_entity_id=billing_entity_id&created_at%5bgt%5d=2019-12-27T18%3a11%3a19.117%2b00%3a00&created_at%5bgte%5d=2019-12-27T18%3a11%3a19.117%2b00%3a00&created_at%5blt%5d=2019-12-27T18%3a11%3a19.117%2b00%3a00&created_at%5blte%5d=2019-12-27T18%3a11%3a19.117%2b00%3a00&cursor=cursor&customer_id=string&external_customer_id=string&external_plan_id=external_plan_id&limit=1&plan_id=plan_id&status=active"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new SubscriptionListSummaryParams
        {
            BillingEntityID = "billing_entity_id",
            CreatedAtGt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Cursor = "cursor",
            CustomerID = "string",
            ExternalCustomerID = "string",
            ExternalPlanID = "external_plan_id",
            Limit = 1,
            PlanID = "plan_id",
            Status = SubscriptionStatusFilter.Active,
        };

        SubscriptionListSummaryParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class SubscriptionListSummaryParamsCustomerIDTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        SubscriptionListSummaryParamsCustomerID value = "string";
        value.Validate();
    }

    [Fact]
    public void StringsValidationWorks()
    {
        SubscriptionListSummaryParamsCustomerID value = new(["string"]);
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        SubscriptionListSummaryParamsCustomerID value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionListSummaryParamsCustomerID>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringsSerializationRoundtripWorks()
    {
        SubscriptionListSummaryParamsCustomerID value = new(["string"]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionListSummaryParamsCustomerID>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionListSummaryParamsExternalCustomerIDTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        SubscriptionListSummaryParamsExternalCustomerID value = "string";
        value.Validate();
    }

    [Fact]
    public void StringsValidationWorks()
    {
        SubscriptionListSummaryParamsExternalCustomerID value = new(["string"]);
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        SubscriptionListSummaryParamsExternalCustomerID value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionListSummaryParamsExternalCustomerID>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StringsSerializationRoundtripWorks()
    {
        SubscriptionListSummaryParamsExternalCustomerID value = new(["string"]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<SubscriptionListSummaryParamsExternalCustomerID>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionListSummaryParamsStatusTest : TestBase
{
    [Fact]
    public void SubscriptionStatusFilterValidationWorks()
    {
        SubscriptionListSummaryParamsStatus value = SubscriptionStatusFilter.Active;
        value.Validate();
    }

    [Fact]
    public void SubscriptionStatusFiltersValidationWorks()
    {
        SubscriptionListSummaryParamsStatus value = new([SubscriptionStatusFilter.Active]);
        value.Validate();
    }

    [Fact]
    public void SubscriptionStatusFilterSerializationRoundtripWorks()
    {
        SubscriptionListSummaryParamsStatus value = SubscriptionStatusFilter.Active;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionListSummaryParamsStatus>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionStatusFiltersSerializationRoundtripWorks()
    {
        SubscriptionListSummaryParamsStatus value = new([SubscriptionStatusFilter.Active]);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionListSummaryParamsStatus>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
