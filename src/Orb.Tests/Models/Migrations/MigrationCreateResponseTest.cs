using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Migrations;

namespace Orb.Tests.Models.Migrations;

public class MigrationCreateResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MigrationCreateResponse
        {
            ID = "id",
            EffectiveTime = UnionMember2.StartOfTerm,
            EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PlanID = "plan_id",
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = MigrationCreateResponseStatus.NotStarted,
            TargetPlanVersionNumber = 0,
        };

        string expectedID = "id";
        MigrationCreateResponseEffectiveTime expectedEffectiveTime = UnionMember2.StartOfTerm;
        DateTimeOffset expectedEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPlanID = "plan_id";
        DateTimeOffset expectedStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, MigrationCreateResponseStatus> expectedStatus =
            MigrationCreateResponseStatus.NotStarted;
        long expectedTargetPlanVersionNumber = 0;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedEffectiveTime, model.EffectiveTime);
        Assert.Equal(expectedEndedAt, model.EndedAt);
        Assert.Equal(expectedPlanID, model.PlanID);
        Assert.Equal(expectedStartedAt, model.StartedAt);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedTargetPlanVersionNumber, model.TargetPlanVersionNumber);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MigrationCreateResponse
        {
            ID = "id",
            EffectiveTime = UnionMember2.StartOfTerm,
            EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PlanID = "plan_id",
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = MigrationCreateResponseStatus.NotStarted,
            TargetPlanVersionNumber = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MigrationCreateResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MigrationCreateResponse
        {
            ID = "id",
            EffectiveTime = UnionMember2.StartOfTerm,
            EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PlanID = "plan_id",
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = MigrationCreateResponseStatus.NotStarted,
            TargetPlanVersionNumber = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MigrationCreateResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        MigrationCreateResponseEffectiveTime expectedEffectiveTime = UnionMember2.StartOfTerm;
        DateTimeOffset expectedEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPlanID = "plan_id";
        DateTimeOffset expectedStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, MigrationCreateResponseStatus> expectedStatus =
            MigrationCreateResponseStatus.NotStarted;
        long expectedTargetPlanVersionNumber = 0;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedEffectiveTime, deserialized.EffectiveTime);
        Assert.Equal(expectedEndedAt, deserialized.EndedAt);
        Assert.Equal(expectedPlanID, deserialized.PlanID);
        Assert.Equal(expectedStartedAt, deserialized.StartedAt);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedTargetPlanVersionNumber, deserialized.TargetPlanVersionNumber);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MigrationCreateResponse
        {
            ID = "id",
            EffectiveTime = UnionMember2.StartOfTerm,
            EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PlanID = "plan_id",
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = MigrationCreateResponseStatus.NotStarted,
            TargetPlanVersionNumber = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MigrationCreateResponse
        {
            ID = "id",
            EffectiveTime = UnionMember2.StartOfTerm,
            EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PlanID = "plan_id",
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = MigrationCreateResponseStatus.NotStarted,
            TargetPlanVersionNumber = 0,
        };

        MigrationCreateResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MigrationCreateResponseEffectiveTimeTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        MigrationCreateResponseEffectiveTime value = "2019-12-27";
        value.Validate();
    }

    [Fact]
    public void DateTimeOffsetValidationWorks()
    {
        MigrationCreateResponseEffectiveTime value = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        value.Validate();
    }

    [Fact]
    public void UnionMember2ValidationWorks()
    {
        MigrationCreateResponseEffectiveTime value = UnionMember2.StartOfTerm;
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        MigrationCreateResponseEffectiveTime value = "2019-12-27";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MigrationCreateResponseEffectiveTime>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DateTimeOffsetSerializationRoundtripWorks()
    {
        MigrationCreateResponseEffectiveTime value = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MigrationCreateResponseEffectiveTime>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnionMember2SerializationRoundtripWorks()
    {
        MigrationCreateResponseEffectiveTime value = UnionMember2.StartOfTerm;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MigrationCreateResponseEffectiveTime>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class UnionMember2Test : TestBase
{
    [Theory]
    [InlineData(UnionMember2.StartOfTerm)]
    [InlineData(UnionMember2.EndOfTerm)]
    [InlineData(UnionMember2.StartOfInvoice)]
    [InlineData(UnionMember2.EndOfInvoice)]
    public void Validation_Works(UnionMember2 rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember2> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember2>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(UnionMember2.StartOfTerm)]
    [InlineData(UnionMember2.EndOfTerm)]
    [InlineData(UnionMember2.StartOfInvoice)]
    [InlineData(UnionMember2.EndOfInvoice)]
    public void SerializationRoundtrip_Works(UnionMember2 rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UnionMember2> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember2>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UnionMember2>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UnionMember2>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class MigrationCreateResponseStatusTest : TestBase
{
    [Theory]
    [InlineData(MigrationCreateResponseStatus.NotStarted)]
    [InlineData(MigrationCreateResponseStatus.InProgress)]
    [InlineData(MigrationCreateResponseStatus.Completed)]
    [InlineData(MigrationCreateResponseStatus.ActionNeeded)]
    [InlineData(MigrationCreateResponseStatus.Canceled)]
    public void Validation_Works(MigrationCreateResponseStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MigrationCreateResponseStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MigrationCreateResponseStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(MigrationCreateResponseStatus.NotStarted)]
    [InlineData(MigrationCreateResponseStatus.InProgress)]
    [InlineData(MigrationCreateResponseStatus.Completed)]
    [InlineData(MigrationCreateResponseStatus.ActionNeeded)]
    [InlineData(MigrationCreateResponseStatus.Canceled)]
    public void SerializationRoundtrip_Works(MigrationCreateResponseStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MigrationCreateResponseStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, MigrationCreateResponseStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MigrationCreateResponseStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, MigrationCreateResponseStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
