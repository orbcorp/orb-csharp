using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models;

namespace Orb.Tests.Models;

public class MatrixConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = 0,
                },
            ],
            ScalingFactor = 0,
        };

        string expectedDefaultUnitAmount = "default_unit_amount";
        List<string?> expectedDimensions = ["string"];
        List<MatrixValue> expectedMatrixValues =
        [
            new()
            {
                DimensionValues = ["string"],
                UnitAmount = "unit_amount",
                ScalingFactor = 0,
            },
        ];
        double expectedScalingFactor = 0;

        Assert.Equal(expectedDefaultUnitAmount, model.DefaultUnitAmount);
        Assert.Equal(expectedDimensions.Count, model.Dimensions.Count);
        for (int i = 0; i < expectedDimensions.Count; i++)
        {
            Assert.Equal(expectedDimensions[i], model.Dimensions[i]);
        }
        Assert.Equal(expectedMatrixValues.Count, model.MatrixValues.Count);
        for (int i = 0; i < expectedMatrixValues.Count; i++)
        {
            Assert.Equal(expectedMatrixValues[i], model.MatrixValues[i]);
        }
        Assert.Equal(expectedScalingFactor, model.ScalingFactor);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = 0,
                },
            ],
            ScalingFactor = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MatrixConfig>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = 0,
                },
            ],
            ScalingFactor = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MatrixConfig>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedDefaultUnitAmount = "default_unit_amount";
        List<string?> expectedDimensions = ["string"];
        List<MatrixValue> expectedMatrixValues =
        [
            new()
            {
                DimensionValues = ["string"],
                UnitAmount = "unit_amount",
                ScalingFactor = 0,
            },
        ];
        double expectedScalingFactor = 0;

        Assert.Equal(expectedDefaultUnitAmount, deserialized.DefaultUnitAmount);
        Assert.Equal(expectedDimensions.Count, deserialized.Dimensions.Count);
        for (int i = 0; i < expectedDimensions.Count; i++)
        {
            Assert.Equal(expectedDimensions[i], deserialized.Dimensions[i]);
        }
        Assert.Equal(expectedMatrixValues.Count, deserialized.MatrixValues.Count);
        for (int i = 0; i < expectedMatrixValues.Count; i++)
        {
            Assert.Equal(expectedMatrixValues[i], deserialized.MatrixValues[i]);
        }
        Assert.Equal(expectedScalingFactor, deserialized.ScalingFactor);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = 0,
                },
            ],
            ScalingFactor = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = 0,
                },
            ],
        };

        Assert.Null(model.ScalingFactor);
        Assert.False(model.RawData.ContainsKey("scaling_factor"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new MatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new MatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = 0,
                },
            ],

            ScalingFactor = null,
        };

        Assert.Null(model.ScalingFactor);
        Assert.True(model.RawData.ContainsKey("scaling_factor"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = 0,
                },
            ],

            ScalingFactor = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = 0,
                },
            ],
            ScalingFactor = 0,
        };

        MatrixConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}
