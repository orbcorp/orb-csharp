using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;

namespace Orb.Tests.Models;

public class TaxAmountTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TaxAmount
        {
            Amount = "amount",
            TaxRateDescription = "tax_rate_description",
            TaxRatePercentage = "tax_rate_percentage",
            TaxReason = TaxReason.Taxed,
        };

        string expectedAmount = "amount";
        string expectedTaxRateDescription = "tax_rate_description";
        string expectedTaxRatePercentage = "tax_rate_percentage";
        ApiEnum<string, TaxReason> expectedTaxReason = TaxReason.Taxed;

        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedTaxRateDescription, model.TaxRateDescription);
        Assert.Equal(expectedTaxRatePercentage, model.TaxRatePercentage);
        Assert.Equal(expectedTaxReason, model.TaxReason);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TaxAmount
        {
            Amount = "amount",
            TaxRateDescription = "tax_rate_description",
            TaxRatePercentage = "tax_rate_percentage",
            TaxReason = TaxReason.Taxed,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TaxAmount>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TaxAmount
        {
            Amount = "amount",
            TaxRateDescription = "tax_rate_description",
            TaxRatePercentage = "tax_rate_percentage",
            TaxReason = TaxReason.Taxed,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TaxAmount>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAmount = "amount";
        string expectedTaxRateDescription = "tax_rate_description";
        string expectedTaxRatePercentage = "tax_rate_percentage";
        ApiEnum<string, TaxReason> expectedTaxReason = TaxReason.Taxed;

        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedTaxRateDescription, deserialized.TaxRateDescription);
        Assert.Equal(expectedTaxRatePercentage, deserialized.TaxRatePercentage);
        Assert.Equal(expectedTaxReason, deserialized.TaxReason);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TaxAmount
        {
            Amount = "amount",
            TaxRateDescription = "tax_rate_description",
            TaxRatePercentage = "tax_rate_percentage",
            TaxReason = TaxReason.Taxed,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TaxAmount
        {
            Amount = "amount",
            TaxRateDescription = "tax_rate_description",
            TaxRatePercentage = "tax_rate_percentage",
        };

        Assert.Null(model.TaxReason);
        Assert.False(model.RawData.ContainsKey("tax_reason"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TaxAmount
        {
            Amount = "amount",
            TaxRateDescription = "tax_rate_description",
            TaxRatePercentage = "tax_rate_percentage",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TaxAmount
        {
            Amount = "amount",
            TaxRateDescription = "tax_rate_description",
            TaxRatePercentage = "tax_rate_percentage",

            TaxReason = null,
        };

        Assert.Null(model.TaxReason);
        Assert.True(model.RawData.ContainsKey("tax_reason"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TaxAmount
        {
            Amount = "amount",
            TaxRateDescription = "tax_rate_description",
            TaxRatePercentage = "tax_rate_percentage",

            TaxReason = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TaxAmount
        {
            Amount = "amount",
            TaxRateDescription = "tax_rate_description",
            TaxRatePercentage = "tax_rate_percentage",
            TaxReason = TaxReason.Taxed,
        };

        TaxAmount copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TaxReasonTest : TestBase
{
    [Theory]
    [InlineData(TaxReason.Taxed)]
    [InlineData(TaxReason.ReverseCharge)]
    [InlineData(TaxReason.CustomerExempt)]
    [InlineData(TaxReason.ProductExempt)]
    [InlineData(TaxReason.NotRegistered)]
    [InlineData(TaxReason.ZeroRated)]
    [InlineData(TaxReason.NotTaxedOther)]
    public void Validation_Works(TaxReason rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TaxReason> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TaxReason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TaxReason.Taxed)]
    [InlineData(TaxReason.ReverseCharge)]
    [InlineData(TaxReason.CustomerExempt)]
    [InlineData(TaxReason.ProductExempt)]
    [InlineData(TaxReason.NotRegistered)]
    [InlineData(TaxReason.ZeroRated)]
    [InlineData(TaxReason.NotTaxedOther)]
    public void SerializationRoundtrip_Works(TaxReason rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TaxReason> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TaxReason>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TaxReason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TaxReason>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
