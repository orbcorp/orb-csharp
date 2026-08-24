using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models;

namespace Orb.Tests.Models;

public class MatrixValueTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",
            ScalingFactor = 0,
        };

        List<string?> expectedDimensionValues = ["string"];
        string expectedUnitAmount = "unit_amount";
        double expectedScalingFactor = 0;

        Assert.Equal(expectedDimensionValues.Count, model.DimensionValues.Count);
        for (int i = 0; i < expectedDimensionValues.Count; i++)
        {
            Assert.Equal(expectedDimensionValues[i], model.DimensionValues[i]);
        }
        Assert.Equal(expectedUnitAmount, model.UnitAmount);
        Assert.Equal(expectedScalingFactor, model.ScalingFactor);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",
            ScalingFactor = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MatrixValue>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",
            ScalingFactor = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MatrixValue>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<string?> expectedDimensionValues = ["string"];
        string expectedUnitAmount = "unit_amount";
        double expectedScalingFactor = 0;

        Assert.Equal(expectedDimensionValues.Count, deserialized.DimensionValues.Count);
        for (int i = 0; i < expectedDimensionValues.Count; i++)
        {
            Assert.Equal(expectedDimensionValues[i], deserialized.DimensionValues[i]);
        }
        Assert.Equal(expectedUnitAmount, deserialized.UnitAmount);
        Assert.Equal(expectedScalingFactor, deserialized.ScalingFactor);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",
            ScalingFactor = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MatrixValue { DimensionValues = ["string"], UnitAmount = "unit_amount" };

        Assert.Null(model.ScalingFactor);
        Assert.False(model.RawData.ContainsKey("scaling_factor"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new MatrixValue { DimensionValues = ["string"], UnitAmount = "unit_amount" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new MatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",

            ScalingFactor = null,
        };

        Assert.Null(model.ScalingFactor);
        Assert.True(model.RawData.ContainsKey("scaling_factor"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",

            ScalingFactor = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",
            ScalingFactor = 0,
        };

        MatrixValue copied = new(model);

        Assert.Equal(model, copied);
    }
}
