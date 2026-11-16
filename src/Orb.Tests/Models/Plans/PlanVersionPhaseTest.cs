using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Plans;

namespace Orb.Tests.Models.Plans;

public class PlanVersionPhaseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PlanVersionPhase
        {
            ID = "id",
            Description = "description",
            Duration = 0,
            DurationUnit = PlanVersionPhaseDurationUnit.Daily,
            Name = "name",
            Order = 0,
            PriceIds = ["string"],
        };

        string expectedID = "id";
        string expectedDescription = "description";
        long expectedDuration = 0;
        ApiEnum<string, PlanVersionPhaseDurationUnit> expectedDurationUnit =
            PlanVersionPhaseDurationUnit.Daily;
        string expectedName = "name";
        long expectedOrder = 0;
        List<string> expectedPriceIds = ["string"];

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedDuration, model.Duration);
        Assert.Equal(expectedDurationUnit, model.DurationUnit);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedOrder, model.Order);
        Assert.Equal(expectedPriceIds.Count, model.PriceIds.Count);
        for (int i = 0; i < expectedPriceIds.Count; i++)
        {
            Assert.Equal(expectedPriceIds[i], model.PriceIds[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PlanVersionPhase
        {
            ID = "id",
            Description = "description",
            Duration = 0,
            DurationUnit = PlanVersionPhaseDurationUnit.Daily,
            Name = "name",
            Order = 0,
            PriceIds = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanVersionPhase>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PlanVersionPhase
        {
            ID = "id",
            Description = "description",
            Duration = 0,
            DurationUnit = PlanVersionPhaseDurationUnit.Daily,
            Name = "name",
            Order = 0,
            PriceIds = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanVersionPhase>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedDescription = "description";
        long expectedDuration = 0;
        ApiEnum<string, PlanVersionPhaseDurationUnit> expectedDurationUnit =
            PlanVersionPhaseDurationUnit.Daily;
        string expectedName = "name";
        long expectedOrder = 0;
        List<string> expectedPriceIds = ["string"];

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedDuration, deserialized.Duration);
        Assert.Equal(expectedDurationUnit, deserialized.DurationUnit);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedOrder, deserialized.Order);
        Assert.Equal(expectedPriceIds.Count, deserialized.PriceIds.Count);
        for (int i = 0; i < expectedPriceIds.Count; i++)
        {
            Assert.Equal(expectedPriceIds[i], deserialized.PriceIds[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PlanVersionPhase
        {
            ID = "id",
            Description = "description",
            Duration = 0,
            DurationUnit = PlanVersionPhaseDurationUnit.Daily,
            Name = "name",
            Order = 0,
            PriceIds = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PlanVersionPhase
        {
            ID = "id",
            Description = "description",
            Duration = 0,
            DurationUnit = PlanVersionPhaseDurationUnit.Daily,
            Name = "name",
            Order = 0,
            PriceIds = ["string"],
        };

        PlanVersionPhase copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PlanVersionPhaseDurationUnitTest : TestBase
{
    [Theory]
    [InlineData(PlanVersionPhaseDurationUnit.Daily)]
    [InlineData(PlanVersionPhaseDurationUnit.Monthly)]
    [InlineData(PlanVersionPhaseDurationUnit.Quarterly)]
    [InlineData(PlanVersionPhaseDurationUnit.SemiAnnual)]
    [InlineData(PlanVersionPhaseDurationUnit.Annual)]
    public void Validation_Works(PlanVersionPhaseDurationUnit rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PlanVersionPhaseDurationUnit> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PlanVersionPhaseDurationUnit>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PlanVersionPhaseDurationUnit.Daily)]
    [InlineData(PlanVersionPhaseDurationUnit.Monthly)]
    [InlineData(PlanVersionPhaseDurationUnit.Quarterly)]
    [InlineData(PlanVersionPhaseDurationUnit.SemiAnnual)]
    [InlineData(PlanVersionPhaseDurationUnit.Annual)]
    public void SerializationRoundtrip_Works(PlanVersionPhaseDurationUnit rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PlanVersionPhaseDurationUnit> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PlanVersionPhaseDurationUnit>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PlanVersionPhaseDurationUnit>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PlanVersionPhaseDurationUnit>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
