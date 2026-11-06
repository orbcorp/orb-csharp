using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.CreditBlocks;

namespace Orb.Tests.Models.CreditBlocks;

public class CreditBlockUpdateResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockUpdateResponse
        {
            ID = "id",
            Balance = 0,
            CreditBlockSource = CreditBlockUpdateResponseCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockUpdateResponseStatus.Active,
            CreditAllocation = new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                        Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };

        string expectedID = "id";
        double expectedBalance = 0;
        ApiEnum<string, CreditBlockUpdateResponseCreditBlockSource> expectedCreditBlockSource =
            CreditBlockUpdateResponseCreditBlockSource.Allocation;
        DateTimeOffset expectedEffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<CreditBlockUpdateResponseFilter> expectedFilters =
        [
            new()
            {
                Field = CreditBlockUpdateResponseFilterField.PriceID,
                Operator = CreditBlockUpdateResponseFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        double expectedMaximumInitialBalance = 0;
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedPerUnitCostBasis = "per_unit_cost_basis";
        ApiEnum<string, CreditBlockUpdateResponseStatus> expectedStatus =
            CreditBlockUpdateResponseStatus.Active;
        CreditBlockUpdateResponseCreditAllocation expectedCreditAllocation = new()
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };
        CreditBlockUpdateResponseCreditCommitment expectedCreditCommitment = new()
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedBalance, model.Balance);
        Assert.Equal(expectedCreditBlockSource, model.CreditBlockSource);
        Assert.Equal(expectedEffectiveDate, model.EffectiveDate);
        Assert.Equal(expectedExpiryDate, model.ExpiryDate);
        Assert.Equal(expectedFilters.Count, model.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], model.Filters[i]);
        }
        Assert.Equal(expectedMaximumInitialBalance, model.MaximumInitialBalance);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedPerUnitCostBasis, model.PerUnitCostBasis);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedCreditAllocation, model.CreditAllocation);
        Assert.Equal(expectedCreditCommitment, model.CreditCommitment);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditBlockUpdateResponse
        {
            ID = "id",
            Balance = 0,
            CreditBlockSource = CreditBlockUpdateResponseCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockUpdateResponseStatus.Active,
            CreditAllocation = new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                        Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBlockUpdateResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockUpdateResponse
        {
            ID = "id",
            Balance = 0,
            CreditBlockSource = CreditBlockUpdateResponseCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockUpdateResponseStatus.Active,
            CreditAllocation = new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                        Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBlockUpdateResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        double expectedBalance = 0;
        ApiEnum<string, CreditBlockUpdateResponseCreditBlockSource> expectedCreditBlockSource =
            CreditBlockUpdateResponseCreditBlockSource.Allocation;
        DateTimeOffset expectedEffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<CreditBlockUpdateResponseFilter> expectedFilters =
        [
            new()
            {
                Field = CreditBlockUpdateResponseFilterField.PriceID,
                Operator = CreditBlockUpdateResponseFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        double expectedMaximumInitialBalance = 0;
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedPerUnitCostBasis = "per_unit_cost_basis";
        ApiEnum<string, CreditBlockUpdateResponseStatus> expectedStatus =
            CreditBlockUpdateResponseStatus.Active;
        CreditBlockUpdateResponseCreditAllocation expectedCreditAllocation = new()
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };
        CreditBlockUpdateResponseCreditCommitment expectedCreditCommitment = new()
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedBalance, deserialized.Balance);
        Assert.Equal(expectedCreditBlockSource, deserialized.CreditBlockSource);
        Assert.Equal(expectedEffectiveDate, deserialized.EffectiveDate);
        Assert.Equal(expectedExpiryDate, deserialized.ExpiryDate);
        Assert.Equal(expectedFilters.Count, deserialized.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], deserialized.Filters[i]);
        }
        Assert.Equal(expectedMaximumInitialBalance, deserialized.MaximumInitialBalance);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedPerUnitCostBasis, deserialized.PerUnitCostBasis);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedCreditAllocation, deserialized.CreditAllocation);
        Assert.Equal(expectedCreditCommitment, deserialized.CreditCommitment);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditBlockUpdateResponse
        {
            ID = "id",
            Balance = 0,
            CreditBlockSource = CreditBlockUpdateResponseCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockUpdateResponseStatus.Active,
            CreditAllocation = new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                        Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CreditBlockUpdateResponse
        {
            ID = "id",
            Balance = 0,
            CreditBlockSource = CreditBlockUpdateResponseCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockUpdateResponseStatus.Active,
        };

        Assert.Null(model.CreditAllocation);
        Assert.False(model.RawData.ContainsKey("credit_allocation"));
        Assert.Null(model.CreditCommitment);
        Assert.False(model.RawData.ContainsKey("credit_commitment"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CreditBlockUpdateResponse
        {
            ID = "id",
            Balance = 0,
            CreditBlockSource = CreditBlockUpdateResponseCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockUpdateResponseStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CreditBlockUpdateResponse
        {
            ID = "id",
            Balance = 0,
            CreditBlockSource = CreditBlockUpdateResponseCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockUpdateResponseStatus.Active,

            CreditAllocation = null,
            CreditCommitment = null,
        };

        Assert.Null(model.CreditAllocation);
        Assert.True(model.RawData.ContainsKey("credit_allocation"));
        Assert.Null(model.CreditCommitment);
        Assert.True(model.RawData.ContainsKey("credit_commitment"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CreditBlockUpdateResponse
        {
            ID = "id",
            Balance = 0,
            CreditBlockSource = CreditBlockUpdateResponseCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockUpdateResponseStatus.Active,

            CreditAllocation = null,
            CreditCommitment = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockUpdateResponse
        {
            ID = "id",
            Balance = 0,
            CreditBlockSource = CreditBlockUpdateResponseCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockUpdateResponseStatus.Active,
            CreditAllocation = new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                        Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };

        CreditBlockUpdateResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockUpdateResponseCreditBlockSourceTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockUpdateResponseCreditBlockSource.Allocation)]
    [InlineData(CreditBlockUpdateResponseCreditBlockSource.TopUp)]
    [InlineData(CreditBlockUpdateResponseCreditBlockSource.Commitment)]
    [InlineData(CreditBlockUpdateResponseCreditBlockSource.Manual)]
    public void Validation_Works(CreditBlockUpdateResponseCreditBlockSource rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockUpdateResponseCreditBlockSource> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseCreditBlockSource>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockUpdateResponseCreditBlockSource.Allocation)]
    [InlineData(CreditBlockUpdateResponseCreditBlockSource.TopUp)]
    [InlineData(CreditBlockUpdateResponseCreditBlockSource.Commitment)]
    [InlineData(CreditBlockUpdateResponseCreditBlockSource.Manual)]
    public void SerializationRoundtrip_Works(CreditBlockUpdateResponseCreditBlockSource rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockUpdateResponseCreditBlockSource> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseCreditBlockSource>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseCreditBlockSource>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseCreditBlockSource>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockUpdateResponseFilterTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockUpdateResponseFilter
        {
            Field = CreditBlockUpdateResponseFilterField.PriceID,
            Operator = CreditBlockUpdateResponseFilterOperator.Includes,
            Values = ["string"],
        };

        ApiEnum<string, CreditBlockUpdateResponseFilterField> expectedField =
            CreditBlockUpdateResponseFilterField.PriceID;
        ApiEnum<string, CreditBlockUpdateResponseFilterOperator> expectedOperator =
            CreditBlockUpdateResponseFilterOperator.Includes;
        List<string> expectedValues = ["string"];

        Assert.Equal(expectedField, model.Field);
        Assert.Equal(expectedOperator, model.Operator);
        Assert.Equal(expectedValues.Count, model.Values.Count);
        for (int i = 0; i < expectedValues.Count; i++)
        {
            Assert.Equal(expectedValues[i], model.Values[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditBlockUpdateResponseFilter
        {
            Field = CreditBlockUpdateResponseFilterField.PriceID,
            Operator = CreditBlockUpdateResponseFilterOperator.Includes,
            Values = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBlockUpdateResponseFilter>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockUpdateResponseFilter
        {
            Field = CreditBlockUpdateResponseFilterField.PriceID,
            Operator = CreditBlockUpdateResponseFilterOperator.Includes,
            Values = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBlockUpdateResponseFilter>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, CreditBlockUpdateResponseFilterField> expectedField =
            CreditBlockUpdateResponseFilterField.PriceID;
        ApiEnum<string, CreditBlockUpdateResponseFilterOperator> expectedOperator =
            CreditBlockUpdateResponseFilterOperator.Includes;
        List<string> expectedValues = ["string"];

        Assert.Equal(expectedField, deserialized.Field);
        Assert.Equal(expectedOperator, deserialized.Operator);
        Assert.Equal(expectedValues.Count, deserialized.Values.Count);
        for (int i = 0; i < expectedValues.Count; i++)
        {
            Assert.Equal(expectedValues[i], deserialized.Values[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditBlockUpdateResponseFilter
        {
            Field = CreditBlockUpdateResponseFilterField.PriceID,
            Operator = CreditBlockUpdateResponseFilterOperator.Includes,
            Values = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockUpdateResponseFilter
        {
            Field = CreditBlockUpdateResponseFilterField.PriceID,
            Operator = CreditBlockUpdateResponseFilterOperator.Includes,
            Values = ["string"],
        };

        CreditBlockUpdateResponseFilter copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockUpdateResponseFilterFieldTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockUpdateResponseFilterField.PriceID)]
    [InlineData(CreditBlockUpdateResponseFilterField.ItemID)]
    [InlineData(CreditBlockUpdateResponseFilterField.PriceType)]
    [InlineData(CreditBlockUpdateResponseFilterField.Currency)]
    [InlineData(CreditBlockUpdateResponseFilterField.PricingUnitID)]
    public void Validation_Works(CreditBlockUpdateResponseFilterField rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockUpdateResponseFilterField> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseFilterField>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockUpdateResponseFilterField.PriceID)]
    [InlineData(CreditBlockUpdateResponseFilterField.ItemID)]
    [InlineData(CreditBlockUpdateResponseFilterField.PriceType)]
    [InlineData(CreditBlockUpdateResponseFilterField.Currency)]
    [InlineData(CreditBlockUpdateResponseFilterField.PricingUnitID)]
    public void SerializationRoundtrip_Works(CreditBlockUpdateResponseFilterField rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockUpdateResponseFilterField> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseFilterField>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseFilterField>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseFilterField>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockUpdateResponseFilterOperatorTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockUpdateResponseFilterOperator.Includes)]
    [InlineData(CreditBlockUpdateResponseFilterOperator.Excludes)]
    public void Validation_Works(CreditBlockUpdateResponseFilterOperator rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockUpdateResponseFilterOperator> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseFilterOperator>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockUpdateResponseFilterOperator.Includes)]
    [InlineData(CreditBlockUpdateResponseFilterOperator.Excludes)]
    public void SerializationRoundtrip_Works(CreditBlockUpdateResponseFilterOperator rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockUpdateResponseFilterOperator> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseFilterOperator>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseFilterOperator>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseFilterOperator>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockUpdateResponseStatusTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockUpdateResponseStatus.Active)]
    [InlineData(CreditBlockUpdateResponseStatus.PendingPayment)]
    [InlineData(CreditBlockUpdateResponseStatus.Deleted)]
    public void Validation_Works(CreditBlockUpdateResponseStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockUpdateResponseStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, CreditBlockUpdateResponseStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockUpdateResponseStatus.Active)]
    [InlineData(CreditBlockUpdateResponseStatus.PendingPayment)]
    [InlineData(CreditBlockUpdateResponseStatus.Deleted)]
    public void SerializationRoundtrip_Works(CreditBlockUpdateResponseStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockUpdateResponseStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, CreditBlockUpdateResponseStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockUpdateResponseCreditAllocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };

        bool expectedAllowsRollover = true;
        string expectedCurrency = "currency";
        CustomExpiration expectedCustomExpiration = new()
        {
            Duration = 0,
            DurationUnit = CustomExpirationDurationUnit.Day,
        };
        string expectedItemID = "item_id";
        List<CreditBlockUpdateResponseCreditAllocationFilter> expectedFilters =
        [
            new()
            {
                Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        string expectedLicenseTypeID = "license_type_id";

        Assert.Equal(expectedAllowsRollover, model.AllowsRollover);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomExpiration, model.CustomExpiration);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.NotNull(model.Filters);
        Assert.Equal(expectedFilters.Count, model.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], model.Filters[i]);
        }
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBlockUpdateResponseCreditAllocation>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBlockUpdateResponseCreditAllocation>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedAllowsRollover = true;
        string expectedCurrency = "currency";
        CustomExpiration expectedCustomExpiration = new()
        {
            Duration = 0,
            DurationUnit = CustomExpirationDurationUnit.Day,
        };
        string expectedItemID = "item_id";
        List<CreditBlockUpdateResponseCreditAllocationFilter> expectedFilters =
        [
            new()
            {
                Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        string expectedLicenseTypeID = "license_type_id";

        Assert.Equal(expectedAllowsRollover, deserialized.AllowsRollover);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomExpiration, deserialized.CustomExpiration);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.NotNull(deserialized.Filters);
        Assert.Equal(expectedFilters.Count, deserialized.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], deserialized.Filters[i]);
        }
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            LicenseTypeID = "license_type_id",
        };

        Assert.Null(model.Filters);
        Assert.False(model.RawData.ContainsKey("filters"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            LicenseTypeID = "license_type_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            LicenseTypeID = "license_type_id",

            // Null should be interpreted as omitted for these properties
            Filters = null,
        };

        Assert.Null(model.Filters);
        Assert.False(model.RawData.ContainsKey("filters"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            LicenseTypeID = "license_type_id",

            // Null should be interpreted as omitted for these properties
            Filters = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
        };

        Assert.Null(model.LicenseTypeID);
        Assert.False(model.RawData.ContainsKey("license_type_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],

            LicenseTypeID = null,
        };

        Assert.Null(model.LicenseTypeID);
        Assert.True(model.RawData.ContainsKey("license_type_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],

            LicenseTypeID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
                    Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };

        CreditBlockUpdateResponseCreditAllocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockUpdateResponseCreditAllocationFilterTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocationFilter
        {
            Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
            Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
            Values = ["string"],
        };

        ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterField> expectedField =
            CreditBlockUpdateResponseCreditAllocationFilterField.PriceID;
        ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterOperator> expectedOperator =
            CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes;
        List<string> expectedValues = ["string"];

        Assert.Equal(expectedField, model.Field);
        Assert.Equal(expectedOperator, model.Operator);
        Assert.Equal(expectedValues.Count, model.Values.Count);
        for (int i = 0; i < expectedValues.Count; i++)
        {
            Assert.Equal(expectedValues[i], model.Values[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocationFilter
        {
            Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
            Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
            Values = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockUpdateResponseCreditAllocationFilter>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocationFilter
        {
            Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
            Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
            Values = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockUpdateResponseCreditAllocationFilter>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterField> expectedField =
            CreditBlockUpdateResponseCreditAllocationFilterField.PriceID;
        ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterOperator> expectedOperator =
            CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes;
        List<string> expectedValues = ["string"];

        Assert.Equal(expectedField, deserialized.Field);
        Assert.Equal(expectedOperator, deserialized.Operator);
        Assert.Equal(expectedValues.Count, deserialized.Values.Count);
        for (int i = 0; i < expectedValues.Count; i++)
        {
            Assert.Equal(expectedValues[i], deserialized.Values[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocationFilter
        {
            Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
            Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
            Values = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockUpdateResponseCreditAllocationFilter
        {
            Field = CreditBlockUpdateResponseCreditAllocationFilterField.PriceID,
            Operator = CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes,
            Values = ["string"],
        };

        CreditBlockUpdateResponseCreditAllocationFilter copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockUpdateResponseCreditAllocationFilterFieldTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterField.PriceID)]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterField.ItemID)]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterField.PriceType)]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterField.Currency)]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterField.PricingUnitID)]
    public void Validation_Works(CreditBlockUpdateResponseCreditAllocationFilterField rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterField> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterField>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterField.PriceID)]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterField.ItemID)]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterField.PriceType)]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterField.Currency)]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterField.PricingUnitID)]
    public void SerializationRoundtrip_Works(
        CreditBlockUpdateResponseCreditAllocationFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterField> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterField>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterField>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterField>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockUpdateResponseCreditAllocationFilterOperatorTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes)]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterOperator.Excludes)]
    public void Validation_Works(CreditBlockUpdateResponseCreditAllocationFilterOperator rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterOperator> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterOperator>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterOperator.Includes)]
    [InlineData(CreditBlockUpdateResponseCreditAllocationFilterOperator.Excludes)]
    public void SerializationRoundtrip_Works(
        CreditBlockUpdateResponseCreditAllocationFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterOperator> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterOperator>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterOperator>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockUpdateResponseCreditAllocationFilterOperator>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockUpdateResponseCreditCommitmentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockUpdateResponseCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        string expectedID = "id";
        string expectedSubscriptionID = "subscription_id";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditBlockUpdateResponseCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBlockUpdateResponseCreditCommitment>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockUpdateResponseCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBlockUpdateResponseCreditCommitment>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedSubscriptionID = "subscription_id";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditBlockUpdateResponseCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CreditBlockUpdateResponseCreditCommitment { ID = "id" };

        Assert.Null(model.SubscriptionID);
        Assert.False(model.RawData.ContainsKey("subscription_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CreditBlockUpdateResponseCreditCommitment { ID = "id" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CreditBlockUpdateResponseCreditCommitment
        {
            ID = "id",

            SubscriptionID = null,
        };

        Assert.Null(model.SubscriptionID);
        Assert.True(model.RawData.ContainsKey("subscription_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CreditBlockUpdateResponseCreditCommitment
        {
            ID = "id",

            SubscriptionID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockUpdateResponseCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        CreditBlockUpdateResponseCreditCommitment copied = new(model);

        Assert.Equal(model, copied);
    }
}
