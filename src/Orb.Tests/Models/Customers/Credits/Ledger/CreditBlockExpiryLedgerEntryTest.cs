using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Customers.Credits.Ledger;

namespace Orb.Tests.Models.Customers.Credits.Ledger;

public class CreditBlockExpiryLedgerEntryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockExpiryLedgerEntry
        {
            ID = "id",
            Actor = new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = AffectedBlockFilterField.PriceID,
                        Operator = AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = CreditBlockExpiryLedgerEntryEntryStatus.Committed,
            EntryType = CreditBlockExpiryLedgerEntryEntryType.CreditBlockExpiry,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
        };

        string expectedID = "id";
        CreditBlockExpiryLedgerEntryActor expectedActor =
            new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
            };
        double expectedAmount = 0;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        AffectedBlock expectedCreditBlock = new()
        {
            ID = "id",
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = AffectedBlockFilterField.PriceID,
                    Operator = AffectedBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            PerUnitCostBasis = "per_unit_cost_basis",
        };
        string expectedCurrency = "currency";
        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        string expectedDescription = "description";
        double expectedEndingBalance = 0;
        ApiEnum<string, CreditBlockExpiryLedgerEntryEntryStatus> expectedEntryStatus =
            CreditBlockExpiryLedgerEntryEntryStatus.Committed;
        ApiEnum<string, CreditBlockExpiryLedgerEntryEntryType> expectedEntryType =
            CreditBlockExpiryLedgerEntryEntryType.CreditBlockExpiry;
        long expectedLedgerSequenceNumber = 0;
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        double expectedStartingBalance = 0;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedActor, model.Actor);
        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreditBlock, model.CreditBlock);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedEndingBalance, model.EndingBalance);
        Assert.Equal(expectedEntryStatus, model.EntryStatus);
        Assert.Equal(expectedEntryType, model.EntryType);
        Assert.Equal(expectedLedgerSequenceNumber, model.LedgerSequenceNumber);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedStartingBalance, model.StartingBalance);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditBlockExpiryLedgerEntry
        {
            ID = "id",
            Actor = new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = AffectedBlockFilterField.PriceID,
                        Operator = AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = CreditBlockExpiryLedgerEntryEntryStatus.Committed,
            EntryType = CreditBlockExpiryLedgerEntryEntryType.CreditBlockExpiry,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBlockExpiryLedgerEntry>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockExpiryLedgerEntry
        {
            ID = "id",
            Actor = new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = AffectedBlockFilterField.PriceID,
                        Operator = AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = CreditBlockExpiryLedgerEntryEntryStatus.Committed,
            EntryType = CreditBlockExpiryLedgerEntryEntryType.CreditBlockExpiry,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBlockExpiryLedgerEntry>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        CreditBlockExpiryLedgerEntryActor expectedActor =
            new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
            };
        double expectedAmount = 0;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        AffectedBlock expectedCreditBlock = new()
        {
            ID = "id",
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = AffectedBlockFilterField.PriceID,
                    Operator = AffectedBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            PerUnitCostBasis = "per_unit_cost_basis",
        };
        string expectedCurrency = "currency";
        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        string expectedDescription = "description";
        double expectedEndingBalance = 0;
        ApiEnum<string, CreditBlockExpiryLedgerEntryEntryStatus> expectedEntryStatus =
            CreditBlockExpiryLedgerEntryEntryStatus.Committed;
        ApiEnum<string, CreditBlockExpiryLedgerEntryEntryType> expectedEntryType =
            CreditBlockExpiryLedgerEntryEntryType.CreditBlockExpiry;
        long expectedLedgerSequenceNumber = 0;
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        double expectedStartingBalance = 0;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedActor, deserialized.Actor);
        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreditBlock, deserialized.CreditBlock);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedEndingBalance, deserialized.EndingBalance);
        Assert.Equal(expectedEntryStatus, deserialized.EntryStatus);
        Assert.Equal(expectedEntryType, deserialized.EntryType);
        Assert.Equal(expectedLedgerSequenceNumber, deserialized.LedgerSequenceNumber);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedStartingBalance, deserialized.StartingBalance);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditBlockExpiryLedgerEntry
        {
            ID = "id",
            Actor = new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = AffectedBlockFilterField.PriceID,
                        Operator = AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = CreditBlockExpiryLedgerEntryEntryStatus.Committed,
            EntryType = CreditBlockExpiryLedgerEntryEntryType.CreditBlockExpiry,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockExpiryLedgerEntry
        {
            ID = "id",
            Actor = new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = AffectedBlockFilterField.PriceID,
                        Operator = AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = CreditBlockExpiryLedgerEntryEntryStatus.Committed,
            EntryType = CreditBlockExpiryLedgerEntryEntryType.CreditBlockExpiry,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
        };

        CreditBlockExpiryLedgerEntry copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockExpiryLedgerEntryActorTest : TestBase
{
    [Fact]
    public void LedgerEntryUserValidationWorks()
    {
        CreditBlockExpiryLedgerEntryActor value =
            new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
            };
        value.Validate();
    }

    [Fact]
    public void LedgerEntryApiKeyValidationWorks()
    {
        CreditBlockExpiryLedgerEntryActor value =
            new CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActor()
            {
                ID = "id",
                Name = "name",
                Type = CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
            };
        value.Validate();
    }

    [Fact]
    public void LedgerEntryUserSerializationRoundtripWorks()
    {
        CreditBlockExpiryLedgerEntryActor value =
            new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBlockExpiryLedgerEntryActor>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void LedgerEntryApiKeySerializationRoundtripWorks()
    {
        CreditBlockExpiryLedgerEntryActor value =
            new CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActor()
            {
                ID = "id",
                Name = "name",
                Type = CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBlockExpiryLedgerEntryActor>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
        };

        string expectedID = "id";
        string expectedEmail = "email";
        string expectedName = "name";
        ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType> expectedType =
            CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedEmail, model.Email);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedEmail = "email";
        string expectedName = "name";
        ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType> expectedType =
            CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedEmail, deserialized.Email);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
        };

        CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorTypeTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User)]
    public void Validation_Works(CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User)]
    public void SerializationRoundtrip_Works(
        CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
        };

        string expectedID = "id";
        string expectedName = "name";
        ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType> expectedType =
            CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActor>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActor>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedName = "name";
        ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType> expectedType =
            CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
        };

        CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActor copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorTypeTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey)]
    public void Validation_Works(
        CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey)]
    public void SerializationRoundtrip_Works(
        CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockExpiryLedgerEntryEntryStatusTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockExpiryLedgerEntryEntryStatus.Committed)]
    [InlineData(CreditBlockExpiryLedgerEntryEntryStatus.Pending)]
    public void Validation_Works(CreditBlockExpiryLedgerEntryEntryStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockExpiryLedgerEntryEntryStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryEntryStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockExpiryLedgerEntryEntryStatus.Committed)]
    [InlineData(CreditBlockExpiryLedgerEntryEntryStatus.Pending)]
    public void SerializationRoundtrip_Works(CreditBlockExpiryLedgerEntryEntryStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockExpiryLedgerEntryEntryStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryEntryStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryEntryStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryEntryStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockExpiryLedgerEntryEntryTypeTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockExpiryLedgerEntryEntryType.CreditBlockExpiry)]
    public void Validation_Works(CreditBlockExpiryLedgerEntryEntryType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockExpiryLedgerEntryEntryType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryEntryType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockExpiryLedgerEntryEntryType.CreditBlockExpiry)]
    public void SerializationRoundtrip_Works(CreditBlockExpiryLedgerEntryEntryType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockExpiryLedgerEntryEntryType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryEntryType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryEntryType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockExpiryLedgerEntryEntryType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
