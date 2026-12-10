using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Ledger = Orb.Models.Customers.Credits.Ledger;

namespace Orb.Tests.Models.Customers.Credits.Ledger;

public class AmendmentLedgerEntryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Ledger::AmendmentLedgerEntry
        {
            ID = "id",
            Actor = new Ledger::LedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::Type.User,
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
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::AmendmentLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::AmendmentLedgerEntryEntryType.Amendment,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
        };

        string expectedID = "id";
        Ledger::Actor expectedActor = new Ledger::LedgerEntryUserActor()
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = Ledger::Type.User,
        };
        double expectedAmount = 0;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Ledger::AffectedBlock expectedCreditBlock = new()
        {
            ID = "id",
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = Ledger::AffectedBlockFilterField.PriceID,
                    Operator = Ledger::AffectedBlockFilterOperator.Includes,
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
        ApiEnum<string, Ledger::AmendmentLedgerEntryEntryStatus> expectedEntryStatus =
            Ledger::AmendmentLedgerEntryEntryStatus.Committed;
        ApiEnum<string, Ledger::AmendmentLedgerEntryEntryType> expectedEntryType =
            Ledger::AmendmentLedgerEntryEntryType.Amendment;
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
        var model = new Ledger::AmendmentLedgerEntry
        {
            ID = "id",
            Actor = new Ledger::LedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::Type.User,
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
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::AmendmentLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::AmendmentLedgerEntryEntryType.Amendment,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Ledger::AmendmentLedgerEntry>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Ledger::AmendmentLedgerEntry
        {
            ID = "id",
            Actor = new Ledger::LedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::Type.User,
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
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::AmendmentLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::AmendmentLedgerEntryEntryType.Amendment,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Ledger::AmendmentLedgerEntry>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        Ledger::Actor expectedActor = new Ledger::LedgerEntryUserActor()
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = Ledger::Type.User,
        };
        double expectedAmount = 0;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Ledger::AffectedBlock expectedCreditBlock = new()
        {
            ID = "id",
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = Ledger::AffectedBlockFilterField.PriceID,
                    Operator = Ledger::AffectedBlockFilterOperator.Includes,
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
        ApiEnum<string, Ledger::AmendmentLedgerEntryEntryStatus> expectedEntryStatus =
            Ledger::AmendmentLedgerEntryEntryStatus.Committed;
        ApiEnum<string, Ledger::AmendmentLedgerEntryEntryType> expectedEntryType =
            Ledger::AmendmentLedgerEntryEntryType.Amendment;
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
        var model = new Ledger::AmendmentLedgerEntry
        {
            ID = "id",
            Actor = new Ledger::LedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::Type.User,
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
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::AmendmentLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::AmendmentLedgerEntryEntryType.Amendment,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Ledger::AmendmentLedgerEntry
        {
            ID = "id",
            Actor = new Ledger::LedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::Type.User,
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
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::AmendmentLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::AmendmentLedgerEntryEntryType.Amendment,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
        };

        Ledger::AmendmentLedgerEntry copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ActorTest : TestBase
{
    [Fact]
    public void LedgerEntryUserValidationWorks()
    {
        Ledger::Actor value = new Ledger::LedgerEntryUserActor()
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = Ledger::Type.User,
        };
        value.Validate();
    }

    [Fact]
    public void LedgerEntryApiKeyValidationWorks()
    {
        Ledger::Actor value = new Ledger::LedgerEntryApiKeyActor()
        {
            ID = "id",
            Name = "name",
            Type = Ledger::LedgerEntryApiKeyActorType.ApiKey,
        };
        value.Validate();
    }

    [Fact]
    public void LedgerEntryUserSerializationRoundtripWorks()
    {
        Ledger::Actor value = new Ledger::LedgerEntryUserActor()
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = Ledger::Type.User,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Ledger::Actor>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void LedgerEntryApiKeySerializationRoundtripWorks()
    {
        Ledger::Actor value = new Ledger::LedgerEntryApiKeyActor()
        {
            ID = "id",
            Name = "name",
            Type = Ledger::LedgerEntryApiKeyActorType.ApiKey,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Ledger::Actor>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class LedgerEntryUserActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Ledger::LedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = Ledger::Type.User,
        };

        string expectedID = "id";
        string expectedEmail = "email";
        string expectedName = "name";
        ApiEnum<string, Ledger::Type> expectedType = Ledger::Type.User;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedEmail, model.Email);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Ledger::LedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = Ledger::Type.User,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Ledger::LedgerEntryUserActor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Ledger::LedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = Ledger::Type.User,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Ledger::LedgerEntryUserActor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedEmail = "email";
        string expectedName = "name";
        ApiEnum<string, Ledger::Type> expectedType = Ledger::Type.User;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedEmail, deserialized.Email);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Ledger::LedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = Ledger::Type.User,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Ledger::LedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = Ledger::Type.User,
        };

        Ledger::LedgerEntryUserActor copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TypeTest : TestBase
{
    [Theory]
    [InlineData(Ledger::Type.User)]
    public void Validation_Works(Ledger::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Ledger::Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Ledger::Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Ledger::Type.User)]
    public void SerializationRoundtrip_Works(Ledger::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Ledger::Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Ledger::Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Ledger::Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Ledger::Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class LedgerEntryApiKeyActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Ledger::LedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = Ledger::LedgerEntryApiKeyActorType.ApiKey,
        };

        string expectedID = "id";
        string expectedName = "name";
        ApiEnum<string, Ledger::LedgerEntryApiKeyActorType> expectedType =
            Ledger::LedgerEntryApiKeyActorType.ApiKey;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Ledger::LedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = Ledger::LedgerEntryApiKeyActorType.ApiKey,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Ledger::LedgerEntryApiKeyActor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Ledger::LedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = Ledger::LedgerEntryApiKeyActorType.ApiKey,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Ledger::LedgerEntryApiKeyActor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedName = "name";
        ApiEnum<string, Ledger::LedgerEntryApiKeyActorType> expectedType =
            Ledger::LedgerEntryApiKeyActorType.ApiKey;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Ledger::LedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = Ledger::LedgerEntryApiKeyActorType.ApiKey,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Ledger::LedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = Ledger::LedgerEntryApiKeyActorType.ApiKey,
        };

        Ledger::LedgerEntryApiKeyActor copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class LedgerEntryApiKeyActorTypeTest : TestBase
{
    [Theory]
    [InlineData(Ledger::LedgerEntryApiKeyActorType.ApiKey)]
    public void Validation_Works(Ledger::LedgerEntryApiKeyActorType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Ledger::LedgerEntryApiKeyActorType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Ledger::LedgerEntryApiKeyActorType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Ledger::LedgerEntryApiKeyActorType.ApiKey)]
    public void SerializationRoundtrip_Works(Ledger::LedgerEntryApiKeyActorType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Ledger::LedgerEntryApiKeyActorType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Ledger::LedgerEntryApiKeyActorType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Ledger::LedgerEntryApiKeyActorType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Ledger::LedgerEntryApiKeyActorType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class AmendmentLedgerEntryEntryStatusTest : TestBase
{
    [Theory]
    [InlineData(Ledger::AmendmentLedgerEntryEntryStatus.Committed)]
    [InlineData(Ledger::AmendmentLedgerEntryEntryStatus.Pending)]
    public void Validation_Works(Ledger::AmendmentLedgerEntryEntryStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Ledger::AmendmentLedgerEntryEntryStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Ledger::AmendmentLedgerEntryEntryStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Ledger::AmendmentLedgerEntryEntryStatus.Committed)]
    [InlineData(Ledger::AmendmentLedgerEntryEntryStatus.Pending)]
    public void SerializationRoundtrip_Works(Ledger::AmendmentLedgerEntryEntryStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Ledger::AmendmentLedgerEntryEntryStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Ledger::AmendmentLedgerEntryEntryStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Ledger::AmendmentLedgerEntryEntryStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Ledger::AmendmentLedgerEntryEntryStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class AmendmentLedgerEntryEntryTypeTest : TestBase
{
    [Theory]
    [InlineData(Ledger::AmendmentLedgerEntryEntryType.Amendment)]
    public void Validation_Works(Ledger::AmendmentLedgerEntryEntryType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Ledger::AmendmentLedgerEntryEntryType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Ledger::AmendmentLedgerEntryEntryType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Ledger::AmendmentLedgerEntryEntryType.Amendment)]
    public void SerializationRoundtrip_Works(Ledger::AmendmentLedgerEntryEntryType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Ledger::AmendmentLedgerEntryEntryType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Ledger::AmendmentLedgerEntryEntryType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Ledger::AmendmentLedgerEntryEntryType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Ledger::AmendmentLedgerEntryEntryType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
