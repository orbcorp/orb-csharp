using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Customers.Credits.Ledger;

namespace Orb.Tests.Models.Customers.Credits.Ledger;

public class VoidInitiatedLedgerEntryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new VoidInitiatedLedgerEntry
        {
            ID = "id",
            Actor = new VoidInitiatedLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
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
            EntryStatus = VoidInitiatedLedgerEntryEntryStatus.Committed,
            EntryType = VoidInitiatedLedgerEntryEntryType.VoidInitiated,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            NewBlockExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartingBalance = 0,
            VoidAmount = 0,
            VoidReason = "void_reason",
        };

        string expectedID = "id";
        VoidInitiatedLedgerEntryActor expectedActor =
            new VoidInitiatedLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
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
        ApiEnum<string, VoidInitiatedLedgerEntryEntryStatus> expectedEntryStatus =
            VoidInitiatedLedgerEntryEntryStatus.Committed;
        ApiEnum<string, VoidInitiatedLedgerEntryEntryType> expectedEntryType =
            VoidInitiatedLedgerEntryEntryType.VoidInitiated;
        long expectedLedgerSequenceNumber = 0;
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        DateTimeOffset expectedNewBlockExpiryDate = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        double expectedStartingBalance = 0;
        double expectedVoidAmount = 0;
        string expectedVoidReason = "void_reason";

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
        Assert.Equal(expectedNewBlockExpiryDate, model.NewBlockExpiryDate);
        Assert.Equal(expectedStartingBalance, model.StartingBalance);
        Assert.Equal(expectedVoidAmount, model.VoidAmount);
        Assert.Equal(expectedVoidReason, model.VoidReason);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new VoidInitiatedLedgerEntry
        {
            ID = "id",
            Actor = new VoidInitiatedLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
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
            EntryStatus = VoidInitiatedLedgerEntryEntryStatus.Committed,
            EntryType = VoidInitiatedLedgerEntryEntryType.VoidInitiated,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            NewBlockExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartingBalance = 0,
            VoidAmount = 0,
            VoidReason = "void_reason",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<VoidInitiatedLedgerEntry>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new VoidInitiatedLedgerEntry
        {
            ID = "id",
            Actor = new VoidInitiatedLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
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
            EntryStatus = VoidInitiatedLedgerEntryEntryStatus.Committed,
            EntryType = VoidInitiatedLedgerEntryEntryType.VoidInitiated,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            NewBlockExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartingBalance = 0,
            VoidAmount = 0,
            VoidReason = "void_reason",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<VoidInitiatedLedgerEntry>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        VoidInitiatedLedgerEntryActor expectedActor =
            new VoidInitiatedLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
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
        ApiEnum<string, VoidInitiatedLedgerEntryEntryStatus> expectedEntryStatus =
            VoidInitiatedLedgerEntryEntryStatus.Committed;
        ApiEnum<string, VoidInitiatedLedgerEntryEntryType> expectedEntryType =
            VoidInitiatedLedgerEntryEntryType.VoidInitiated;
        long expectedLedgerSequenceNumber = 0;
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        DateTimeOffset expectedNewBlockExpiryDate = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        double expectedStartingBalance = 0;
        double expectedVoidAmount = 0;
        string expectedVoidReason = "void_reason";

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
        Assert.Equal(expectedNewBlockExpiryDate, deserialized.NewBlockExpiryDate);
        Assert.Equal(expectedStartingBalance, deserialized.StartingBalance);
        Assert.Equal(expectedVoidAmount, deserialized.VoidAmount);
        Assert.Equal(expectedVoidReason, deserialized.VoidReason);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new VoidInitiatedLedgerEntry
        {
            ID = "id",
            Actor = new VoidInitiatedLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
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
            EntryStatus = VoidInitiatedLedgerEntryEntryStatus.Committed,
            EntryType = VoidInitiatedLedgerEntryEntryType.VoidInitiated,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            NewBlockExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartingBalance = 0,
            VoidAmount = 0,
            VoidReason = "void_reason",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new VoidInitiatedLedgerEntry
        {
            ID = "id",
            Actor = new VoidInitiatedLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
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
            EntryStatus = VoidInitiatedLedgerEntryEntryStatus.Committed,
            EntryType = VoidInitiatedLedgerEntryEntryType.VoidInitiated,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            NewBlockExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartingBalance = 0,
            VoidAmount = 0,
            VoidReason = "void_reason",
        };

        VoidInitiatedLedgerEntry copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class VoidInitiatedLedgerEntryActorTest : TestBase
{
    [Fact]
    public void LedgerEntryUserValidationWorks()
    {
        VoidInitiatedLedgerEntryActor value =
            new VoidInitiatedLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
            };
        value.Validate();
    }

    [Fact]
    public void LedgerEntryApiKeyValidationWorks()
    {
        VoidInitiatedLedgerEntryActor value =
            new VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor()
            {
                ID = "id",
                Name = "name",
                Type = VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
            };
        value.Validate();
    }

    [Fact]
    public void LedgerEntryUserSerializationRoundtripWorks()
    {
        VoidInitiatedLedgerEntryActor value =
            new VoidInitiatedLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<VoidInitiatedLedgerEntryActor>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void LedgerEntryApiKeySerializationRoundtripWorks()
    {
        VoidInitiatedLedgerEntryActor value =
            new VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor()
            {
                ID = "id",
                Name = "name",
                Type = VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<VoidInitiatedLedgerEntryActor>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class VoidInitiatedLedgerEntryActorLedgerEntryUserActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new VoidInitiatedLedgerEntryActorLedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
        };

        string expectedID = "id";
        string expectedEmail = "email";
        string expectedName = "name";
        ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryUserActorType> expectedType =
            VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedEmail, model.Email);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new VoidInitiatedLedgerEntryActorLedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<VoidInitiatedLedgerEntryActorLedgerEntryUserActor>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new VoidInitiatedLedgerEntryActorLedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<VoidInitiatedLedgerEntryActorLedgerEntryUserActor>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedEmail = "email";
        string expectedName = "name";
        ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryUserActorType> expectedType =
            VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedEmail, deserialized.Email);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new VoidInitiatedLedgerEntryActorLedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new VoidInitiatedLedgerEntryActorLedgerEntryUserActor
        {
            ID = "id",
            Email = "email",
            Name = "name",
            Type = VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
        };

        VoidInitiatedLedgerEntryActorLedgerEntryUserActor copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class VoidInitiatedLedgerEntryActorLedgerEntryUserActorTypeTest : TestBase
{
    [Theory]
    [InlineData(VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User)]
    public void Validation_Works(VoidInitiatedLedgerEntryActorLedgerEntryUserActorType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryUserActorType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryUserActorType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User)]
    public void SerializationRoundtrip_Works(
        VoidInitiatedLedgerEntryActorLedgerEntryUserActorType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryUserActorType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryUserActorType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryUserActorType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryUserActorType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
        };

        string expectedID = "id";
        string expectedName = "name";
        ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType> expectedType =
            VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedName = "name";
        ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType> expectedType =
            VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor
        {
            ID = "id",
            Name = "name",
            Type = VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
        };

        VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorTypeTest : TestBase
{
    [Theory]
    [InlineData(VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey)]
    public void Validation_Works(VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey)]
    public void SerializationRoundtrip_Works(
        VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class VoidInitiatedLedgerEntryEntryStatusTest : TestBase
{
    [Theory]
    [InlineData(VoidInitiatedLedgerEntryEntryStatus.Committed)]
    [InlineData(VoidInitiatedLedgerEntryEntryStatus.Pending)]
    public void Validation_Works(VoidInitiatedLedgerEntryEntryStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, VoidInitiatedLedgerEntryEntryStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryEntryStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(VoidInitiatedLedgerEntryEntryStatus.Committed)]
    [InlineData(VoidInitiatedLedgerEntryEntryStatus.Pending)]
    public void SerializationRoundtrip_Works(VoidInitiatedLedgerEntryEntryStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, VoidInitiatedLedgerEntryEntryStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryEntryStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryEntryStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryEntryStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class VoidInitiatedLedgerEntryEntryTypeTest : TestBase
{
    [Theory]
    [InlineData(VoidInitiatedLedgerEntryEntryType.VoidInitiated)]
    public void Validation_Works(VoidInitiatedLedgerEntryEntryType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, VoidInitiatedLedgerEntryEntryType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, VoidInitiatedLedgerEntryEntryType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(VoidInitiatedLedgerEntryEntryType.VoidInitiated)]
    public void SerializationRoundtrip_Works(VoidInitiatedLedgerEntryEntryType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, VoidInitiatedLedgerEntryEntryType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryEntryType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, VoidInitiatedLedgerEntryEntryType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, VoidInitiatedLedgerEntryEntryType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
