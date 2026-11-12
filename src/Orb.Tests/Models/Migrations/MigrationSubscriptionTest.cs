using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Migrations;

namespace Orb.Tests.Models.Migrations;

public class MigrationSubscriptionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MigrationSubscription
        {
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FailureReason = "failure_reason",
            Status = MigrationSubscriptionStatus.Scheduling,
            SubscriptionID = "subscription_id",
        };

        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        DateTimeOffset expectedEffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedFailureReason = "failure_reason";
        ApiEnum<string, MigrationSubscriptionStatus> expectedStatus =
            MigrationSubscriptionStatus.Scheduling;
        string expectedSubscriptionID = "subscription_id";

        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedEffectiveDate, model.EffectiveDate);
        Assert.Equal(expectedFailureReason, model.FailureReason);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MigrationSubscription
        {
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FailureReason = "failure_reason",
            Status = MigrationSubscriptionStatus.Scheduling,
            SubscriptionID = "subscription_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MigrationSubscription>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MigrationSubscription
        {
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FailureReason = "failure_reason",
            Status = MigrationSubscriptionStatus.Scheduling,
            SubscriptionID = "subscription_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MigrationSubscription>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        DateTimeOffset expectedEffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedFailureReason = "failure_reason";
        ApiEnum<string, MigrationSubscriptionStatus> expectedStatus =
            MigrationSubscriptionStatus.Scheduling;
        string expectedSubscriptionID = "subscription_id";

        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedEffectiveDate, deserialized.EffectiveDate);
        Assert.Equal(expectedFailureReason, deserialized.FailureReason);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MigrationSubscription
        {
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FailureReason = "failure_reason",
            Status = MigrationSubscriptionStatus.Scheduling,
            SubscriptionID = "subscription_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MigrationSubscription
        {
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FailureReason = "failure_reason",
            Status = MigrationSubscriptionStatus.Scheduling,
            SubscriptionID = "subscription_id",
        };

        MigrationSubscription copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MigrationSubscriptionStatusTest : TestBase
{
    [Theory]
    [InlineData(MigrationSubscriptionStatus.Scheduling)]
    [InlineData(MigrationSubscriptionStatus.Scheduled)]
    [InlineData(MigrationSubscriptionStatus.Completed)]
    [InlineData(MigrationSubscriptionStatus.Skipped)]
    [InlineData(MigrationSubscriptionStatus.Failed)]
    public void Validation_Works(MigrationSubscriptionStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MigrationSubscriptionStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MigrationSubscriptionStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(MigrationSubscriptionStatus.Scheduling)]
    [InlineData(MigrationSubscriptionStatus.Scheduled)]
    [InlineData(MigrationSubscriptionStatus.Completed)]
    [InlineData(MigrationSubscriptionStatus.Skipped)]
    [InlineData(MigrationSubscriptionStatus.Failed)]
    public void SerializationRoundtrip_Works(MigrationSubscriptionStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MigrationSubscriptionStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MigrationSubscriptionStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MigrationSubscriptionStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MigrationSubscriptionStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
