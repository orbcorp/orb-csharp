using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Items;
using Orb.Models.Metrics;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class BillableMetricEditedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BillableMetricEditedWebhookEvent
        {
            ID = "id",
            BillableMetric = new()
            {
                ID = "id",
                Description = "description",
                Item = new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalConnections =
                    [
                        new()
                        {
                            ExternalConnectionName =
                                ItemExternalConnectionExternalConnectionName.Stripe,
                            ExternalEntityID = "external_entity_id",
                        },
                    ],
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                Sql = "sql",
                Status = BillableMetricStatus.Active,
                ParameterDefinitions =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = BillableMetricEditedWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new PreviousAttributes()
                {
                    Description = "description",
                    ItemID = "item_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    Sql = "sql",
                    Status = PreviousAttributesStatus.Active,
                }
            ),
            Type = BillableMetricEditedWebhookEventType.BillableMetricEdited,
        };

        string expectedID = "id";
        BillableMetric expectedBillableMetric = new()
        {
            ID = "id",
            Description = "description",
            Item = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalConnections =
                [
                    new()
                    {
                        ExternalConnectionName =
                            ItemExternalConnectionExternalConnectionName.Stripe,
                        ExternalEntityID = "external_entity_id",
                    },
                ],
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            Sql = "sql",
            Status = BillableMetricStatus.Active,
            ParameterDefinitions =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, BillableMetricEditedWebhookEventPayloadStyle> expectedPayloadStyle =
            BillableMetricEditedWebhookEventPayloadStyle.Expanded;
        Properties expectedProperties = new(
            new PreviousAttributes()
            {
                Description = "description",
                ItemID = "item_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                Sql = "sql",
                Status = PreviousAttributesStatus.Active,
            }
        );
        ApiEnum<string, BillableMetricEditedWebhookEventType> expectedType =
            BillableMetricEditedWebhookEventType.BillableMetricEdited;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedBillableMetric, model.BillableMetric);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BillableMetricEditedWebhookEvent
        {
            ID = "id",
            BillableMetric = new()
            {
                ID = "id",
                Description = "description",
                Item = new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalConnections =
                    [
                        new()
                        {
                            ExternalConnectionName =
                                ItemExternalConnectionExternalConnectionName.Stripe,
                            ExternalEntityID = "external_entity_id",
                        },
                    ],
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                Sql = "sql",
                Status = BillableMetricStatus.Active,
                ParameterDefinitions =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = BillableMetricEditedWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new PreviousAttributes()
                {
                    Description = "description",
                    ItemID = "item_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    Sql = "sql",
                    Status = PreviousAttributesStatus.Active,
                }
            ),
            Type = BillableMetricEditedWebhookEventType.BillableMetricEdited,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillableMetricEditedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BillableMetricEditedWebhookEvent
        {
            ID = "id",
            BillableMetric = new()
            {
                ID = "id",
                Description = "description",
                Item = new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalConnections =
                    [
                        new()
                        {
                            ExternalConnectionName =
                                ItemExternalConnectionExternalConnectionName.Stripe,
                            ExternalEntityID = "external_entity_id",
                        },
                    ],
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                Sql = "sql",
                Status = BillableMetricStatus.Active,
                ParameterDefinitions =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = BillableMetricEditedWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new PreviousAttributes()
                {
                    Description = "description",
                    ItemID = "item_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    Sql = "sql",
                    Status = PreviousAttributesStatus.Active,
                }
            ),
            Type = BillableMetricEditedWebhookEventType.BillableMetricEdited,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillableMetricEditedWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        BillableMetric expectedBillableMetric = new()
        {
            ID = "id",
            Description = "description",
            Item = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalConnections =
                [
                    new()
                    {
                        ExternalConnectionName =
                            ItemExternalConnectionExternalConnectionName.Stripe,
                        ExternalEntityID = "external_entity_id",
                    },
                ],
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            Sql = "sql",
            Status = BillableMetricStatus.Active,
            ParameterDefinitions =
            [
                new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
            ],
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, BillableMetricEditedWebhookEventPayloadStyle> expectedPayloadStyle =
            BillableMetricEditedWebhookEventPayloadStyle.Expanded;
        Properties expectedProperties = new(
            new PreviousAttributes()
            {
                Description = "description",
                ItemID = "item_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                Sql = "sql",
                Status = PreviousAttributesStatus.Active,
            }
        );
        ApiEnum<string, BillableMetricEditedWebhookEventType> expectedType =
            BillableMetricEditedWebhookEventType.BillableMetricEdited;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedBillableMetric, deserialized.BillableMetric);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BillableMetricEditedWebhookEvent
        {
            ID = "id",
            BillableMetric = new()
            {
                ID = "id",
                Description = "description",
                Item = new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalConnections =
                    [
                        new()
                        {
                            ExternalConnectionName =
                                ItemExternalConnectionExternalConnectionName.Stripe,
                            ExternalEntityID = "external_entity_id",
                        },
                    ],
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                Sql = "sql",
                Status = BillableMetricStatus.Active,
                ParameterDefinitions =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = BillableMetricEditedWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new PreviousAttributes()
                {
                    Description = "description",
                    ItemID = "item_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    Sql = "sql",
                    Status = PreviousAttributesStatus.Active,
                }
            ),
            Type = BillableMetricEditedWebhookEventType.BillableMetricEdited,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BillableMetricEditedWebhookEvent
        {
            ID = "id",
            BillableMetric = new()
            {
                ID = "id",
                Description = "description",
                Item = new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalConnections =
                    [
                        new()
                        {
                            ExternalConnectionName =
                                ItemExternalConnectionExternalConnectionName.Stripe,
                            ExternalEntityID = "external_entity_id",
                        },
                    ],
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                Sql = "sql",
                Status = BillableMetricStatus.Active,
                ParameterDefinitions =
                [
                    new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                ],
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = BillableMetricEditedWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new PreviousAttributes()
                {
                    Description = "description",
                    ItemID = "item_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    Sql = "sql",
                    Status = PreviousAttributesStatus.Active,
                }
            ),
            Type = BillableMetricEditedWebhookEventType.BillableMetricEdited,
        };

        BillableMetricEditedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BillableMetricEditedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(BillableMetricEditedWebhookEventPayloadStyle.Expanded)]
    [InlineData(BillableMetricEditedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(BillableMetricEditedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillableMetricEditedWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BillableMetricEditedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BillableMetricEditedWebhookEventPayloadStyle.Expanded)]
    [InlineData(BillableMetricEditedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(BillableMetricEditedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillableMetricEditedWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BillableMetricEditedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BillableMetricEditedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BillableMetricEditedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Properties
        {
            PreviousAttributes = new()
            {
                Description = "description",
                ItemID = "item_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                Sql = "sql",
                Status = PreviousAttributesStatus.Active,
            },
        };

        PreviousAttributes expectedPreviousAttributes = new()
        {
            Description = "description",
            ItemID = "item_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            Sql = "sql",
            Status = PreviousAttributesStatus.Active,
        };

        Assert.Equal(expectedPreviousAttributes, model.PreviousAttributes);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Properties
        {
            PreviousAttributes = new()
            {
                Description = "description",
                ItemID = "item_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                Sql = "sql",
                Status = PreviousAttributesStatus.Active,
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Properties>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Properties
        {
            PreviousAttributes = new()
            {
                Description = "description",
                ItemID = "item_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                Sql = "sql",
                Status = PreviousAttributesStatus.Active,
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Properties>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        PreviousAttributes expectedPreviousAttributes = new()
        {
            Description = "description",
            ItemID = "item_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            Sql = "sql",
            Status = PreviousAttributesStatus.Active,
        };

        Assert.Equal(expectedPreviousAttributes, deserialized.PreviousAttributes);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Properties
        {
            PreviousAttributes = new()
            {
                Description = "description",
                ItemID = "item_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                Sql = "sql",
                Status = PreviousAttributesStatus.Active,
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Properties
        {
            PreviousAttributes = new()
            {
                Description = "description",
                ItemID = "item_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                Sql = "sql",
                Status = PreviousAttributesStatus.Active,
            },
        };

        Properties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PreviousAttributesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PreviousAttributes
        {
            Description = "description",
            ItemID = "item_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            Sql = "sql",
            Status = PreviousAttributesStatus.Active,
        };

        string expectedDescription = "description";
        string expectedItemID = "item_id";
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "name";
        string expectedSql = "sql";
        ApiEnum<string, PreviousAttributesStatus> expectedStatus = PreviousAttributesStatus.Active;

        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedSql, model.Sql);
        Assert.Equal(expectedStatus, model.Status);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PreviousAttributes
        {
            Description = "description",
            ItemID = "item_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            Sql = "sql",
            Status = PreviousAttributesStatus.Active,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PreviousAttributes>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PreviousAttributes
        {
            Description = "description",
            ItemID = "item_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            Sql = "sql",
            Status = PreviousAttributesStatus.Active,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PreviousAttributes>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedDescription = "description";
        string expectedItemID = "item_id";
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "name";
        string expectedSql = "sql";
        ApiEnum<string, PreviousAttributesStatus> expectedStatus = PreviousAttributesStatus.Active;

        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedSql, deserialized.Sql);
        Assert.Equal(expectedStatus, deserialized.Status);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PreviousAttributes
        {
            Description = "description",
            ItemID = "item_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            Sql = "sql",
            Status = PreviousAttributesStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new PreviousAttributes { };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.ItemID);
        Assert.False(model.RawData.ContainsKey("item_id"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.Sql);
        Assert.False(model.RawData.ContainsKey("sql"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new PreviousAttributes { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new PreviousAttributes
        {
            Description = null,
            ItemID = null,
            Metadata = null,
            Name = null,
            Sql = null,
            Status = null,
        };

        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
        Assert.Null(model.ItemID);
        Assert.True(model.RawData.ContainsKey("item_id"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
        Assert.Null(model.Sql);
        Assert.True(model.RawData.ContainsKey("sql"));
        Assert.Null(model.Status);
        Assert.True(model.RawData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new PreviousAttributes
        {
            Description = null,
            ItemID = null,
            Metadata = null,
            Name = null,
            Sql = null,
            Status = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PreviousAttributes
        {
            Description = "description",
            ItemID = "item_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            Sql = "sql",
            Status = PreviousAttributesStatus.Active,
        };

        PreviousAttributes copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PreviousAttributesStatusTest : TestBase
{
    [Theory]
    [InlineData(PreviousAttributesStatus.Active)]
    [InlineData(PreviousAttributesStatus.Archived)]
    [InlineData(PreviousAttributesStatus.Draft)]
    public void Validation_Works(PreviousAttributesStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PreviousAttributesStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PreviousAttributesStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PreviousAttributesStatus.Active)]
    [InlineData(PreviousAttributesStatus.Archived)]
    [InlineData(PreviousAttributesStatus.Draft)]
    public void SerializationRoundtrip_Works(PreviousAttributesStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PreviousAttributesStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PreviousAttributesStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PreviousAttributesStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PreviousAttributesStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class BillableMetricEditedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(BillableMetricEditedWebhookEventType.BillableMetricEdited)]
    public void Validation_Works(BillableMetricEditedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillableMetricEditedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BillableMetricEditedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BillableMetricEditedWebhookEventType.BillableMetricEdited)]
    public void SerializationRoundtrip_Works(BillableMetricEditedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillableMetricEditedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BillableMetricEditedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BillableMetricEditedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BillableMetricEditedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
