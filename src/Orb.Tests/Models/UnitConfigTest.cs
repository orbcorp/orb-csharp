using System.Text.Json;
using Orb.Core;
using Orb.Models;

namespace Orb.Tests.Models;

public class UnitConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UnitConfig
        {
            UnitAmount = "unit_amount",
            Prorated = true,
            ScalingFactor = 0,
        };

        string expectedUnitAmount = "unit_amount";
        bool expectedProrated = true;
        double expectedScalingFactor = 0;

        Assert.Equal(expectedUnitAmount, model.UnitAmount);
        Assert.Equal(expectedProrated, model.Prorated);
        Assert.Equal(expectedScalingFactor, model.ScalingFactor);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UnitConfig
        {
            UnitAmount = "unit_amount",
            Prorated = true,
            ScalingFactor = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnitConfig>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UnitConfig
        {
            UnitAmount = "unit_amount",
            Prorated = true,
            ScalingFactor = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnitConfig>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedUnitAmount = "unit_amount";
        bool expectedProrated = true;
        double expectedScalingFactor = 0;

        Assert.Equal(expectedUnitAmount, deserialized.UnitAmount);
        Assert.Equal(expectedProrated, deserialized.Prorated);
        Assert.Equal(expectedScalingFactor, deserialized.ScalingFactor);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UnitConfig
        {
            UnitAmount = "unit_amount",
            Prorated = true,
            ScalingFactor = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnitConfig { UnitAmount = "unit_amount", ScalingFactor = 0 };

        Assert.Null(model.Prorated);
        Assert.False(model.RawData.ContainsKey("prorated"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnitConfig { UnitAmount = "unit_amount", ScalingFactor = 0 };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new UnitConfig
        {
            UnitAmount = "unit_amount",
            ScalingFactor = 0,

            // Null should be interpreted as omitted for these properties
            Prorated = null,
        };

        Assert.Null(model.Prorated);
        Assert.False(model.RawData.ContainsKey("prorated"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnitConfig
        {
            UnitAmount = "unit_amount",
            ScalingFactor = 0,

            // Null should be interpreted as omitted for these properties
            Prorated = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UnitConfig { UnitAmount = "unit_amount", Prorated = true };

        Assert.Null(model.ScalingFactor);
        Assert.False(model.RawData.ContainsKey("scaling_factor"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UnitConfig { UnitAmount = "unit_amount", Prorated = true };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UnitConfig
        {
            UnitAmount = "unit_amount",
            Prorated = true,

            ScalingFactor = null,
        };

        Assert.Null(model.ScalingFactor);
        Assert.True(model.RawData.ContainsKey("scaling_factor"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UnitConfig
        {
            UnitAmount = "unit_amount",
            Prorated = true,

            ScalingFactor = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UnitConfig
        {
            UnitAmount = "unit_amount",
            Prorated = true,
            ScalingFactor = 0,
        };

        UnitConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}
