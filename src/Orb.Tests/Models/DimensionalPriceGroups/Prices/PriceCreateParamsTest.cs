using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.DimensionalPriceGroups.Prices;

namespace Orb.Tests.Models.DimensionalPriceGroups.Prices;

public class PriceCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PriceCreateParams
        {
            DimensionalPriceGroupID = "dimensional_price_group_id",
            Cadence = Cadence.OneTime,
            Currency = "USD",
            ItemID = "item_id",
            ModelType = ModelType.Unit,
            Prices =
            [
                new()
                {
                    Amounts = [0],
                    DimensionValues = ["string"],
                    Name = "name",
                },
            ],
            Tiers = [new() { FirstUnit = 0, LastUnit = 0 }],
        };

        string expectedDimensionalPriceGroupID = "dimensional_price_group_id";
        ApiEnum<string, Cadence> expectedCadence = Cadence.OneTime;
        string expectedCurrency = "USD";
        string expectedItemID = "item_id";
        ApiEnum<string, ModelType> expectedModelType = ModelType.Unit;
        List<Price> expectedPrices =
        [
            new()
            {
                Amounts = [0],
                DimensionValues = ["string"],
                Name = "name",
            },
        ];
        List<Tier> expectedTiers = [new() { FirstUnit = 0, LastUnit = 0 }];

        Assert.Equal(expectedDimensionalPriceGroupID, parameters.DimensionalPriceGroupID);
        Assert.Equal(expectedCadence, parameters.Cadence);
        Assert.Equal(expectedCurrency, parameters.Currency);
        Assert.Equal(expectedItemID, parameters.ItemID);
        Assert.Equal(expectedModelType, parameters.ModelType);
        Assert.Equal(expectedPrices.Count, parameters.Prices.Count);
        for (int i = 0; i < expectedPrices.Count; i++)
        {
            Assert.Equal(expectedPrices[i], parameters.Prices[i]);
        }
        Assert.NotNull(parameters.Tiers);
        Assert.Equal(expectedTiers.Count, parameters.Tiers.Count);
        for (int i = 0; i < expectedTiers.Count; i++)
        {
            Assert.Equal(expectedTiers[i], parameters.Tiers[i]);
        }
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PriceCreateParams
        {
            DimensionalPriceGroupID = "dimensional_price_group_id",
            Cadence = Cadence.OneTime,
            Currency = "USD",
            ItemID = "item_id",
            ModelType = ModelType.Unit,
            Prices =
            [
                new()
                {
                    Amounts = [0],
                    DimensionValues = ["string"],
                    Name = "name",
                },
            ],
        };

        Assert.Null(parameters.Tiers);
        Assert.False(parameters.RawBodyData.ContainsKey("tiers"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new PriceCreateParams
        {
            DimensionalPriceGroupID = "dimensional_price_group_id",
            Cadence = Cadence.OneTime,
            Currency = "USD",
            ItemID = "item_id",
            ModelType = ModelType.Unit,
            Prices =
            [
                new()
                {
                    Amounts = [0],
                    DimensionValues = ["string"],
                    Name = "name",
                },
            ],

            Tiers = null,
        };

        Assert.Null(parameters.Tiers);
        Assert.True(parameters.RawBodyData.ContainsKey("tiers"));
    }

    [Fact]
    public void Url_Works()
    {
        PriceCreateParams parameters = new()
        {
            DimensionalPriceGroupID = "dimensional_price_group_id",
            Cadence = Cadence.OneTime,
            Currency = "USD",
            ItemID = "item_id",
            ModelType = ModelType.Unit,
            Prices =
            [
                new()
                {
                    Amounts = [0],
                    DimensionValues = ["string"],
                    Name = "name",
                },
            ],
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/dimensional_price_groups/dimensional_price_group_id/prices"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PriceCreateParams
        {
            DimensionalPriceGroupID = "dimensional_price_group_id",
            Cadence = Cadence.OneTime,
            Currency = "USD",
            ItemID = "item_id",
            ModelType = ModelType.Unit,
            Prices =
            [
                new()
                {
                    Amounts = [0],
                    DimensionValues = ["string"],
                    Name = "name",
                },
            ],
            Tiers = [new() { FirstUnit = 0, LastUnit = 0 }],
        };

        PriceCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class CadenceTest : TestBase
{
    [Theory]
    [InlineData(Cadence.OneTime)]
    [InlineData(Cadence.Monthly)]
    [InlineData(Cadence.Quarterly)]
    [InlineData(Cadence.SemiAnnual)]
    [InlineData(Cadence.Annual)]
    public void Validation_Works(Cadence rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cadence> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cadence>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Cadence.OneTime)]
    [InlineData(Cadence.Monthly)]
    [InlineData(Cadence.Quarterly)]
    [InlineData(Cadence.SemiAnnual)]
    [InlineData(Cadence.Annual)]
    public void SerializationRoundtrip_Works(Cadence rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Cadence> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cadence>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Cadence>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Cadence>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ModelTypeTest : TestBase
{
    [Theory]
    [InlineData(ModelType.Unit)]
    [InlineData(ModelType.Tiered)]
    public void Validation_Works(ModelType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ModelType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ModelType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ModelType.Unit)]
    [InlineData(ModelType.Tiered)]
    public void SerializationRoundtrip_Works(ModelType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ModelType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ModelType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ModelType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ModelType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class PriceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Price
        {
            Amounts = [0],
            DimensionValues = ["string"],
            Name = "name",
        };

        List<double> expectedAmounts = [0];
        List<string> expectedDimensionValues = ["string"];
        string expectedName = "name";

        Assert.Equal(expectedAmounts.Count, model.Amounts.Count);
        for (int i = 0; i < expectedAmounts.Count; i++)
        {
            Assert.Equal(expectedAmounts[i], model.Amounts[i]);
        }
        Assert.Equal(expectedDimensionValues.Count, model.DimensionValues.Count);
        for (int i = 0; i < expectedDimensionValues.Count; i++)
        {
            Assert.Equal(expectedDimensionValues[i], model.DimensionValues[i]);
        }
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Price
        {
            Amounts = [0],
            DimensionValues = ["string"],
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Price>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Price
        {
            Amounts = [0],
            DimensionValues = ["string"],
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Price>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        List<double> expectedAmounts = [0];
        List<string> expectedDimensionValues = ["string"];
        string expectedName = "name";

        Assert.Equal(expectedAmounts.Count, deserialized.Amounts.Count);
        for (int i = 0; i < expectedAmounts.Count; i++)
        {
            Assert.Equal(expectedAmounts[i], deserialized.Amounts[i]);
        }
        Assert.Equal(expectedDimensionValues.Count, deserialized.DimensionValues.Count);
        for (int i = 0; i < expectedDimensionValues.Count; i++)
        {
            Assert.Equal(expectedDimensionValues[i], deserialized.DimensionValues[i]);
        }
        Assert.Equal(expectedName, deserialized.Name);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Price
        {
            Amounts = [0],
            DimensionValues = ["string"],
            Name = "name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Price { Amounts = [0], DimensionValues = ["string"] };

        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Price { Amounts = [0], DimensionValues = ["string"] };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Price
        {
            Amounts = [0],
            DimensionValues = ["string"],

            Name = null,
        };

        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Price
        {
            Amounts = [0],
            DimensionValues = ["string"],

            Name = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Price
        {
            Amounts = [0],
            DimensionValues = ["string"],
            Name = "name",
        };

        Price copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TierTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Tier { FirstUnit = 0, LastUnit = 0 };

        double expectedFirstUnit = 0;
        double expectedLastUnit = 0;

        Assert.Equal(expectedFirstUnit, model.FirstUnit);
        Assert.Equal(expectedLastUnit, model.LastUnit);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Tier { FirstUnit = 0, LastUnit = 0 };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tier>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Tier { FirstUnit = 0, LastUnit = 0 };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tier>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        double expectedFirstUnit = 0;
        double expectedLastUnit = 0;

        Assert.Equal(expectedFirstUnit, deserialized.FirstUnit);
        Assert.Equal(expectedLastUnit, deserialized.LastUnit);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Tier { FirstUnit = 0, LastUnit = 0 };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Tier { FirstUnit = 0 };

        Assert.Null(model.LastUnit);
        Assert.False(model.RawData.ContainsKey("last_unit"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Tier { FirstUnit = 0 };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Tier
        {
            FirstUnit = 0,

            LastUnit = null,
        };

        Assert.Null(model.LastUnit);
        Assert.True(model.RawData.ContainsKey("last_unit"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Tier
        {
            FirstUnit = 0,

            LastUnit = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Tier { FirstUnit = 0, LastUnit = 0 };

        Tier copied = new(model);

        Assert.Equal(model, copied);
    }
}
