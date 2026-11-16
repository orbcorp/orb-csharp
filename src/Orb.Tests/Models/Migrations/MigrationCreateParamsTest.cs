using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Migrations;

namespace Orb.Tests.Models.Migrations;

public class MigrationCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new MigrationCreateParams
        {
            EffectiveTime = EffectiveTime.Immediately,
            TargetPlanVersionNumber = 0,
            AllowInvoiceCreditOrVoid = true,
            CanDeferBilling = true,
            EffectiveDate = "2019-12-27",
            ExcludedSubscriptionIds = ["string"],
            ExternalPlanID = "external_plan_id",
            InTrial = true,
            IncludedSubscriptionIds = ["string"],
            PlanID = "plan_id",
            PlanVersionNumbers = [0],
            Reason = "reason",
            SkipGracePeriod = true,
            Statuses = [Status.Active],
        };

        ApiEnum<string, EffectiveTime> expectedEffectiveTime = EffectiveTime.Immediately;
        long expectedTargetPlanVersionNumber = 0;
        bool expectedAllowInvoiceCreditOrVoid = true;
        bool expectedCanDeferBilling = true;
        string expectedEffectiveDate = "2019-12-27";
        List<string> expectedExcludedSubscriptionIds = ["string"];
        string expectedExternalPlanID = "external_plan_id";
        bool expectedInTrial = true;
        List<string> expectedIncludedSubscriptionIds = ["string"];
        string expectedPlanID = "plan_id";
        List<long> expectedPlanVersionNumbers = [0];
        string expectedReason = "reason";
        bool expectedSkipGracePeriod = true;
        List<ApiEnum<string, Status>> expectedStatuses = [Status.Active];

        Assert.Equal(expectedEffectiveTime, parameters.EffectiveTime);
        Assert.Equal(expectedTargetPlanVersionNumber, parameters.TargetPlanVersionNumber);
        Assert.Equal(expectedAllowInvoiceCreditOrVoid, parameters.AllowInvoiceCreditOrVoid);
        Assert.Equal(expectedCanDeferBilling, parameters.CanDeferBilling);
        Assert.Equal(expectedEffectiveDate, parameters.EffectiveDate);
        Assert.NotNull(parameters.ExcludedSubscriptionIds);
        Assert.Equal(
            expectedExcludedSubscriptionIds.Count,
            parameters.ExcludedSubscriptionIds.Count
        );
        for (int i = 0; i < expectedExcludedSubscriptionIds.Count; i++)
        {
            Assert.Equal(expectedExcludedSubscriptionIds[i], parameters.ExcludedSubscriptionIds[i]);
        }
        Assert.Equal(expectedExternalPlanID, parameters.ExternalPlanID);
        Assert.Equal(expectedInTrial, parameters.InTrial);
        Assert.NotNull(parameters.IncludedSubscriptionIds);
        Assert.Equal(
            expectedIncludedSubscriptionIds.Count,
            parameters.IncludedSubscriptionIds.Count
        );
        for (int i = 0; i < expectedIncludedSubscriptionIds.Count; i++)
        {
            Assert.Equal(expectedIncludedSubscriptionIds[i], parameters.IncludedSubscriptionIds[i]);
        }
        Assert.Equal(expectedPlanID, parameters.PlanID);
        Assert.NotNull(parameters.PlanVersionNumbers);
        Assert.Equal(expectedPlanVersionNumbers.Count, parameters.PlanVersionNumbers.Count);
        for (int i = 0; i < expectedPlanVersionNumbers.Count; i++)
        {
            Assert.Equal(expectedPlanVersionNumbers[i], parameters.PlanVersionNumbers[i]);
        }
        Assert.Equal(expectedReason, parameters.Reason);
        Assert.Equal(expectedSkipGracePeriod, parameters.SkipGracePeriod);
        Assert.NotNull(parameters.Statuses);
        Assert.Equal(expectedStatuses.Count, parameters.Statuses.Count);
        for (int i = 0; i < expectedStatuses.Count; i++)
        {
            Assert.Equal(expectedStatuses[i], parameters.Statuses[i]);
        }
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new MigrationCreateParams
        {
            EffectiveTime = EffectiveTime.Immediately,
            TargetPlanVersionNumber = 0,
            EffectiveDate = "2019-12-27",
            ExcludedSubscriptionIds = ["string"],
            ExternalPlanID = "external_plan_id",
            InTrial = true,
            IncludedSubscriptionIds = ["string"],
            PlanID = "plan_id",
            PlanVersionNumbers = [0],
            Reason = "reason",
        };

        Assert.Null(parameters.AllowInvoiceCreditOrVoid);
        Assert.False(parameters.RawBodyData.ContainsKey("allow_invoice_credit_or_void"));
        Assert.Null(parameters.CanDeferBilling);
        Assert.False(parameters.RawBodyData.ContainsKey("can_defer_billing"));
        Assert.Null(parameters.SkipGracePeriod);
        Assert.False(parameters.RawBodyData.ContainsKey("skip_grace_period"));
        Assert.Null(parameters.Statuses);
        Assert.False(parameters.RawBodyData.ContainsKey("statuses"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new MigrationCreateParams
        {
            EffectiveTime = EffectiveTime.Immediately,
            TargetPlanVersionNumber = 0,
            EffectiveDate = "2019-12-27",
            ExcludedSubscriptionIds = ["string"],
            ExternalPlanID = "external_plan_id",
            InTrial = true,
            IncludedSubscriptionIds = ["string"],
            PlanID = "plan_id",
            PlanVersionNumbers = [0],
            Reason = "reason",

            // Null should be interpreted as omitted for these properties
            AllowInvoiceCreditOrVoid = null,
            CanDeferBilling = null,
            SkipGracePeriod = null,
            Statuses = null,
        };

        Assert.Null(parameters.AllowInvoiceCreditOrVoid);
        Assert.False(parameters.RawBodyData.ContainsKey("allow_invoice_credit_or_void"));
        Assert.Null(parameters.CanDeferBilling);
        Assert.False(parameters.RawBodyData.ContainsKey("can_defer_billing"));
        Assert.Null(parameters.SkipGracePeriod);
        Assert.False(parameters.RawBodyData.ContainsKey("skip_grace_period"));
        Assert.Null(parameters.Statuses);
        Assert.False(parameters.RawBodyData.ContainsKey("statuses"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new MigrationCreateParams
        {
            EffectiveTime = EffectiveTime.Immediately,
            TargetPlanVersionNumber = 0,
            AllowInvoiceCreditOrVoid = true,
            CanDeferBilling = true,
            SkipGracePeriod = true,
            Statuses = [Status.Active],
        };

        Assert.Null(parameters.EffectiveDate);
        Assert.False(parameters.RawBodyData.ContainsKey("effective_date"));
        Assert.Null(parameters.ExcludedSubscriptionIds);
        Assert.False(parameters.RawBodyData.ContainsKey("excluded_subscription_ids"));
        Assert.Null(parameters.ExternalPlanID);
        Assert.False(parameters.RawBodyData.ContainsKey("external_plan_id"));
        Assert.Null(parameters.InTrial);
        Assert.False(parameters.RawBodyData.ContainsKey("in_trial"));
        Assert.Null(parameters.IncludedSubscriptionIds);
        Assert.False(parameters.RawBodyData.ContainsKey("included_subscription_ids"));
        Assert.Null(parameters.PlanID);
        Assert.False(parameters.RawBodyData.ContainsKey("plan_id"));
        Assert.Null(parameters.PlanVersionNumbers);
        Assert.False(parameters.RawBodyData.ContainsKey("plan_version_numbers"));
        Assert.Null(parameters.Reason);
        Assert.False(parameters.RawBodyData.ContainsKey("reason"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new MigrationCreateParams
        {
            EffectiveTime = EffectiveTime.Immediately,
            TargetPlanVersionNumber = 0,
            AllowInvoiceCreditOrVoid = true,
            CanDeferBilling = true,
            SkipGracePeriod = true,
            Statuses = [Status.Active],

            EffectiveDate = null,
            ExcludedSubscriptionIds = null,
            ExternalPlanID = null,
            InTrial = null,
            IncludedSubscriptionIds = null,
            PlanID = null,
            PlanVersionNumbers = null,
            Reason = null,
        };

        Assert.Null(parameters.EffectiveDate);
        Assert.True(parameters.RawBodyData.ContainsKey("effective_date"));
        Assert.Null(parameters.ExcludedSubscriptionIds);
        Assert.True(parameters.RawBodyData.ContainsKey("excluded_subscription_ids"));
        Assert.Null(parameters.ExternalPlanID);
        Assert.True(parameters.RawBodyData.ContainsKey("external_plan_id"));
        Assert.Null(parameters.InTrial);
        Assert.True(parameters.RawBodyData.ContainsKey("in_trial"));
        Assert.Null(parameters.IncludedSubscriptionIds);
        Assert.True(parameters.RawBodyData.ContainsKey("included_subscription_ids"));
        Assert.Null(parameters.PlanID);
        Assert.True(parameters.RawBodyData.ContainsKey("plan_id"));
        Assert.Null(parameters.PlanVersionNumbers);
        Assert.True(parameters.RawBodyData.ContainsKey("plan_version_numbers"));
        Assert.Null(parameters.Reason);
        Assert.True(parameters.RawBodyData.ContainsKey("reason"));
    }

    [Fact]
    public void Url_Works()
    {
        MigrationCreateParams parameters = new()
        {
            EffectiveTime = EffectiveTime.Immediately,
            TargetPlanVersionNumber = 0,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/migrations"), url));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new MigrationCreateParams
        {
            EffectiveTime = EffectiveTime.Immediately,
            TargetPlanVersionNumber = 0,
            AllowInvoiceCreditOrVoid = true,
            CanDeferBilling = true,
            EffectiveDate = "2019-12-27",
            ExcludedSubscriptionIds = ["string"],
            ExternalPlanID = "external_plan_id",
            InTrial = true,
            IncludedSubscriptionIds = ["string"],
            PlanID = "plan_id",
            PlanVersionNumbers = [0],
            Reason = "reason",
            SkipGracePeriod = true,
            Statuses = [Status.Active],
        };

        MigrationCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class EffectiveTimeTest : TestBase
{
    [Theory]
    [InlineData(EffectiveTime.Immediately)]
    [InlineData(EffectiveTime.RequestedDate)]
    [InlineData(EffectiveTime.StartOfTerm)]
    [InlineData(EffectiveTime.EndOfTerm)]
    [InlineData(EffectiveTime.StartOfInvoice)]
    [InlineData(EffectiveTime.EndOfInvoice)]
    public void Validation_Works(EffectiveTime rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, EffectiveTime> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, EffectiveTime>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(EffectiveTime.Immediately)]
    [InlineData(EffectiveTime.RequestedDate)]
    [InlineData(EffectiveTime.StartOfTerm)]
    [InlineData(EffectiveTime.EndOfTerm)]
    [InlineData(EffectiveTime.StartOfInvoice)]
    [InlineData(EffectiveTime.EndOfInvoice)]
    public void SerializationRoundtrip_Works(EffectiveTime rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, EffectiveTime> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, EffectiveTime>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, EffectiveTime>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, EffectiveTime>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class StatusTest : TestBase
{
    [Theory]
    [InlineData(Status.Active)]
    [InlineData(Status.Upcoming)]
    public void Validation_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Status.Active)]
    [InlineData(Status.Upcoming)]
    public void SerializationRoundtrip_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
