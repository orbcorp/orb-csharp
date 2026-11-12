using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Migrations;

namespace Orb.Tests.Models.Migrations;

public class MigrationRetrieveResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MigrationRetrieveResponse
        {
            ID = "id",
            EffectiveTime = MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfTerm,
            EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PlanID = "plan_id",
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = MigrationRetrieveResponseStatus.NotStarted,
            TargetPlanVersionNumber = 0,
        };

        string expectedID = "id";
        MigrationRetrieveResponseEffectiveTime expectedEffectiveTime =
            MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfTerm;
        DateTimeOffset expectedEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPlanID = "plan_id";
        DateTimeOffset expectedStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, MigrationRetrieveResponseStatus> expectedStatus =
            MigrationRetrieveResponseStatus.NotStarted;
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
        var model = new MigrationRetrieveResponse
        {
            ID = "id",
            EffectiveTime = MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfTerm,
            EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PlanID = "plan_id",
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = MigrationRetrieveResponseStatus.NotStarted,
            TargetPlanVersionNumber = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MigrationRetrieveResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MigrationRetrieveResponse
        {
            ID = "id",
            EffectiveTime = MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfTerm,
            EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PlanID = "plan_id",
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = MigrationRetrieveResponseStatus.NotStarted,
            TargetPlanVersionNumber = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MigrationRetrieveResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        MigrationRetrieveResponseEffectiveTime expectedEffectiveTime =
            MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfTerm;
        DateTimeOffset expectedEndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPlanID = "plan_id";
        DateTimeOffset expectedStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, MigrationRetrieveResponseStatus> expectedStatus =
            MigrationRetrieveResponseStatus.NotStarted;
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
        var model = new MigrationRetrieveResponse
        {
            ID = "id",
            EffectiveTime = MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfTerm,
            EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PlanID = "plan_id",
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = MigrationRetrieveResponseStatus.NotStarted,
            TargetPlanVersionNumber = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MigrationRetrieveResponse
        {
            ID = "id",
            EffectiveTime = MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfTerm,
            EndedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PlanID = "plan_id",
            StartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = MigrationRetrieveResponseStatus.NotStarted,
            TargetPlanVersionNumber = 0,
        };

        MigrationRetrieveResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MigrationRetrieveResponseEffectiveTimeTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        MigrationRetrieveResponseEffectiveTime value = "2019-12-27";
        value.Validate();
    }

    [Fact]
    public void DateTimeOffsetValidationWorks()
    {
        MigrationRetrieveResponseEffectiveTime value = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        value.Validate();
    }

    [Fact]
    public void MigrationRetrieveResponseEffectiveTimeUnionMember2ValidationWorks()
    {
        MigrationRetrieveResponseEffectiveTime value =
            MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfTerm;
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        MigrationRetrieveResponseEffectiveTime value = "2019-12-27";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MigrationRetrieveResponseEffectiveTime>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DateTimeOffsetSerializationRoundtripWorks()
    {
        MigrationRetrieveResponseEffectiveTime value = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MigrationRetrieveResponseEffectiveTime>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MigrationRetrieveResponseEffectiveTimeUnionMember2SerializationRoundtripWorks()
    {
        MigrationRetrieveResponseEffectiveTime value =
            MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfTerm;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MigrationRetrieveResponseEffectiveTime>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class MigrationRetrieveResponseEffectiveTimeUnionMember2Test : TestBase
{
    [Theory]
    [InlineData(MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfTerm)]
    [InlineData(MigrationRetrieveResponseEffectiveTimeUnionMember2.EndOfTerm)]
    [InlineData(MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfInvoice)]
    [InlineData(MigrationRetrieveResponseEffectiveTimeUnionMember2.EndOfInvoice)]
    public void Validation_Works(MigrationRetrieveResponseEffectiveTimeUnionMember2 rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfTerm)]
    [InlineData(MigrationRetrieveResponseEffectiveTimeUnionMember2.EndOfTerm)]
    [InlineData(MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfInvoice)]
    [InlineData(MigrationRetrieveResponseEffectiveTimeUnionMember2.EndOfInvoice)]
    public void SerializationRoundtrip_Works(
        MigrationRetrieveResponseEffectiveTimeUnionMember2 rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class MigrationRetrieveResponseStatusTest : TestBase
{
    [Theory]
    [InlineData(MigrationRetrieveResponseStatus.NotStarted)]
    [InlineData(MigrationRetrieveResponseStatus.InProgress)]
    [InlineData(MigrationRetrieveResponseStatus.Completed)]
    [InlineData(MigrationRetrieveResponseStatus.ActionNeeded)]
    [InlineData(MigrationRetrieveResponseStatus.Canceled)]
    public void Validation_Works(MigrationRetrieveResponseStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MigrationRetrieveResponseStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MigrationRetrieveResponseStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(MigrationRetrieveResponseStatus.NotStarted)]
    [InlineData(MigrationRetrieveResponseStatus.InProgress)]
    [InlineData(MigrationRetrieveResponseStatus.Completed)]
    [InlineData(MigrationRetrieveResponseStatus.ActionNeeded)]
    [InlineData(MigrationRetrieveResponseStatus.Canceled)]
    public void SerializationRoundtrip_Works(MigrationRetrieveResponseStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MigrationRetrieveResponseStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, MigrationRetrieveResponseStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MigrationRetrieveResponseStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, MigrationRetrieveResponseStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
