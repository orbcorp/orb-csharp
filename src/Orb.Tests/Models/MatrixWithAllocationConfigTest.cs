using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models;

namespace Orb.Tests.Models;

public class MatrixWithAllocationConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MatrixWithAllocationConfig
        {
            Allocation = "allocation",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = "scaling_factor",
                },
            ],
            ScalingFactor = "scaling_factor",
        };

        string expectedAllocation = "allocation";
        string expectedDefaultUnitAmount = "default_unit_amount";
        List<string?> expectedDimensions = ["string"];
        List<MatrixWithAllocationConfigMatrixValue> expectedMatrixValues =
        [
            new()
            {
                DimensionValues = ["string"],
                UnitAmount = "unit_amount",
                ScalingFactor = "scaling_factor",
            },
        ];
        string expectedScalingFactor = "scaling_factor";

        Assert.Equal(expectedAllocation, model.Allocation);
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
        var model = new MatrixWithAllocationConfig
        {
            Allocation = "allocation",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = "scaling_factor",
                },
            ],
            ScalingFactor = "scaling_factor",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MatrixWithAllocationConfig>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MatrixWithAllocationConfig
        {
            Allocation = "allocation",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = "scaling_factor",
                },
            ],
            ScalingFactor = "scaling_factor",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MatrixWithAllocationConfig>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAllocation = "allocation";
        string expectedDefaultUnitAmount = "default_unit_amount";
        List<string?> expectedDimensions = ["string"];
        List<MatrixWithAllocationConfigMatrixValue> expectedMatrixValues =
        [
            new()
            {
                DimensionValues = ["string"],
                UnitAmount = "unit_amount",
                ScalingFactor = "scaling_factor",
            },
        ];
        string expectedScalingFactor = "scaling_factor";

        Assert.Equal(expectedAllocation, deserialized.Allocation);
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
        var model = new MatrixWithAllocationConfig
        {
            Allocation = "allocation",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = "scaling_factor",
                },
            ],
            ScalingFactor = "scaling_factor",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MatrixWithAllocationConfig
        {
            Allocation = "allocation",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = "scaling_factor",
                },
            ],
        };

        Assert.Null(model.ScalingFactor);
        Assert.False(model.RawData.ContainsKey("scaling_factor"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new MatrixWithAllocationConfig
        {
            Allocation = "allocation",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = "scaling_factor",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new MatrixWithAllocationConfig
        {
            Allocation = "allocation",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = "scaling_factor",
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
        var model = new MatrixWithAllocationConfig
        {
            Allocation = "allocation",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = "scaling_factor",
                },
            ],

            ScalingFactor = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MatrixWithAllocationConfig
        {
            Allocation = "allocation",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            MatrixValues =
            [
                new()
                {
                    DimensionValues = ["string"],
                    UnitAmount = "unit_amount",
                    ScalingFactor = "scaling_factor",
                },
            ],
            ScalingFactor = "scaling_factor",
        };

        MatrixWithAllocationConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MatrixWithAllocationConfigMatrixValueTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MatrixWithAllocationConfigMatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",
            ScalingFactor = "scaling_factor",
        };

        List<string?> expectedDimensionValues = ["string"];
        string expectedUnitAmount = "unit_amount";
        string expectedScalingFactor = "scaling_factor";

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
        var model = new MatrixWithAllocationConfigMatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",
            ScalingFactor = "scaling_factor",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MatrixWithAllocationConfigMatrixValue>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MatrixWithAllocationConfigMatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",
            ScalingFactor = "scaling_factor",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MatrixWithAllocationConfigMatrixValue>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<string?> expectedDimensionValues = ["string"];
        string expectedUnitAmount = "unit_amount";
        string expectedScalingFactor = "scaling_factor";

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
        var model = new MatrixWithAllocationConfigMatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",
            ScalingFactor = "scaling_factor",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MatrixWithAllocationConfigMatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",
        };

        Assert.Null(model.ScalingFactor);
        Assert.False(model.RawData.ContainsKey("scaling_factor"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new MatrixWithAllocationConfigMatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new MatrixWithAllocationConfigMatrixValue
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
        var model = new MatrixWithAllocationConfigMatrixValue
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
        var model = new MatrixWithAllocationConfigMatrixValue
        {
            DimensionValues = ["string"],
            UnitAmount = "unit_amount",
            ScalingFactor = "scaling_factor",
        };

        MatrixWithAllocationConfigMatrixValue copied = new(model);

        Assert.Equal(model, copied);
    }
}
