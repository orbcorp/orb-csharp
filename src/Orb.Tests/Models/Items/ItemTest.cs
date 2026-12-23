using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Items;

namespace Orb.Tests.Models.Items;

public class ItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Item
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalConnections =
            [
                new()
                {
                    ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
                    ExternalEntityID = "external_entity_id",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<ItemExternalConnection> expectedExternalConnections =
        [
            new()
            {
                ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
                ExternalEntityID = "external_entity_id",
            },
        ];
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "name";
        DateTimeOffset expectedArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedExternalConnections.Count, model.ExternalConnections.Count);
        for (int i = 0; i < expectedExternalConnections.Count; i++)
        {
            Assert.Equal(expectedExternalConnections[i], model.ExternalConnections[i]);
        }
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedArchivedAt, model.ArchivedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Item
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalConnections =
            [
                new()
                {
                    ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
                    ExternalEntityID = "external_entity_id",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Item>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Item
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalConnections =
            [
                new()
                {
                    ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
                    ExternalEntityID = "external_entity_id",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Item>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<ItemExternalConnection> expectedExternalConnections =
        [
            new()
            {
                ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
                ExternalEntityID = "external_entity_id",
            },
        ];
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "name";
        DateTimeOffset expectedArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedExternalConnections.Count, deserialized.ExternalConnections.Count);
        for (int i = 0; i < expectedExternalConnections.Count; i++)
        {
            Assert.Equal(expectedExternalConnections[i], deserialized.ExternalConnections[i]);
        }
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedArchivedAt, deserialized.ArchivedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Item
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalConnections =
            [
                new()
                {
                    ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
                    ExternalEntityID = "external_entity_id",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Item
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalConnections =
            [
                new()
                {
                    ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
                    ExternalEntityID = "external_entity_id",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
        };

        Assert.Null(model.ArchivedAt);
        Assert.False(model.RawData.ContainsKey("archived_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Item
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalConnections =
            [
                new()
                {
                    ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
                    ExternalEntityID = "external_entity_id",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Item
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalConnections =
            [
                new()
                {
                    ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
                    ExternalEntityID = "external_entity_id",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",

            ArchivedAt = null,
        };

        Assert.Null(model.ArchivedAt);
        Assert.True(model.RawData.ContainsKey("archived_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Item
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalConnections =
            [
                new()
                {
                    ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
                    ExternalEntityID = "external_entity_id",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",

            ArchivedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Item
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalConnections =
            [
                new()
                {
                    ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
                    ExternalEntityID = "external_entity_id",
                },
            ],
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Item copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ItemExternalConnectionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ItemExternalConnection
        {
            ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
            ExternalEntityID = "external_entity_id",
        };

        ApiEnum<
            string,
            ItemExternalConnectionExternalConnectionName
        > expectedExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe;
        string expectedExternalEntityID = "external_entity_id";

        Assert.Equal(expectedExternalConnectionName, model.ExternalConnectionName);
        Assert.Equal(expectedExternalEntityID, model.ExternalEntityID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ItemExternalConnection
        {
            ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
            ExternalEntityID = "external_entity_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ItemExternalConnection>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ItemExternalConnection
        {
            ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
            ExternalEntityID = "external_entity_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ItemExternalConnection>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            ItemExternalConnectionExternalConnectionName
        > expectedExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe;
        string expectedExternalEntityID = "external_entity_id";

        Assert.Equal(expectedExternalConnectionName, deserialized.ExternalConnectionName);
        Assert.Equal(expectedExternalEntityID, deserialized.ExternalEntityID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ItemExternalConnection
        {
            ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
            ExternalEntityID = "external_entity_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ItemExternalConnection
        {
            ExternalConnectionName = ItemExternalConnectionExternalConnectionName.Stripe,
            ExternalEntityID = "external_entity_id",
        };

        ItemExternalConnection copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ItemExternalConnectionExternalConnectionNameTest : TestBase
{
    [Theory]
    [InlineData(ItemExternalConnectionExternalConnectionName.Stripe)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Quickbooks)]
    [InlineData(ItemExternalConnectionExternalConnectionName.BillCom)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Netsuite)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Taxjar)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Avalara)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Anrok)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Numeral)]
    [InlineData(ItemExternalConnectionExternalConnectionName.StripeTax)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Taxwire)]
    public void Validation_Works(ItemExternalConnectionExternalConnectionName rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ItemExternalConnectionExternalConnectionName> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, ItemExternalConnectionExternalConnectionName>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ItemExternalConnectionExternalConnectionName.Stripe)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Quickbooks)]
    [InlineData(ItemExternalConnectionExternalConnectionName.BillCom)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Netsuite)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Taxjar)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Avalara)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Anrok)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Numeral)]
    [InlineData(ItemExternalConnectionExternalConnectionName.StripeTax)]
    [InlineData(ItemExternalConnectionExternalConnectionName.Taxwire)]
    public void SerializationRoundtrip_Works(ItemExternalConnectionExternalConnectionName rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ItemExternalConnectionExternalConnectionName> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, ItemExternalConnectionExternalConnectionName>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, ItemExternalConnectionExternalConnectionName>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, ItemExternalConnectionExternalConnectionName>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
