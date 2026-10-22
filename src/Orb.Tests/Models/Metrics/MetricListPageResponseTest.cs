using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models;
using Orb.Models.Items;
using Orb.Models.Metrics;

namespace Orb.Tests.Models.Metrics;

public class MetricListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MetricListPageResponse
        {
            Data =
            [
                new()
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
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        List<BillableMetric> expectedData =
        [
            new()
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
        ];
        PaginationMetadata expectedPaginationMetadata = new()
        {
            HasMore = true,
            NextCursor = "next_cursor",
        };

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
        Assert.Equal(expectedPaginationMetadata, model.PaginationMetadata);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MetricListPageResponse
        {
            Data =
            [
                new()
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
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MetricListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MetricListPageResponse
        {
            Data =
            [
                new()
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
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MetricListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BillableMetric> expectedData =
        [
            new()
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
        ];
        PaginationMetadata expectedPaginationMetadata = new()
        {
            HasMore = true,
            NextCursor = "next_cursor",
        };

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
        Assert.Equal(expectedPaginationMetadata, deserialized.PaginationMetadata);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MetricListPageResponse
        {
            Data =
            [
                new()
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
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MetricListPageResponse
        {
            Data =
            [
                new()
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
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        MetricListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
