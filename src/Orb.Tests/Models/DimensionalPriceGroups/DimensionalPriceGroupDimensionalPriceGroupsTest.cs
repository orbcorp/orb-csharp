using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models;
using Orb.Models.DimensionalPriceGroups;

namespace Orb.Tests.Models.DimensionalPriceGroups;

public class DimensionalPriceGroupDimensionalPriceGroupsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DimensionalPriceGroupDimensionalPriceGroups
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    BillableMetricID = "billable_metric_id",
                    Dimensions = ["region", "instance_type"],
                    ExternalDimensionalPriceGroupID = "my_dimensional_price_group_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    PriceCount = 0,
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        List<DimensionalPriceGroup> expectedData =
        [
            new()
            {
                ID = "id",
                BillableMetricID = "billable_metric_id",
                Dimensions = ["region", "instance_type"],
                ExternalDimensionalPriceGroupID = "my_dimensional_price_group_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                PriceCount = 0,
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
        var model = new DimensionalPriceGroupDimensionalPriceGroups
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    BillableMetricID = "billable_metric_id",
                    Dimensions = ["region", "instance_type"],
                    ExternalDimensionalPriceGroupID = "my_dimensional_price_group_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    PriceCount = 0,
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DimensionalPriceGroupDimensionalPriceGroups>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DimensionalPriceGroupDimensionalPriceGroups
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    BillableMetricID = "billable_metric_id",
                    Dimensions = ["region", "instance_type"],
                    ExternalDimensionalPriceGroupID = "my_dimensional_price_group_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    PriceCount = 0,
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DimensionalPriceGroupDimensionalPriceGroups>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<DimensionalPriceGroup> expectedData =
        [
            new()
            {
                ID = "id",
                BillableMetricID = "billable_metric_id",
                Dimensions = ["region", "instance_type"],
                ExternalDimensionalPriceGroupID = "my_dimensional_price_group_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                PriceCount = 0,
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
        var model = new DimensionalPriceGroupDimensionalPriceGroups
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    BillableMetricID = "billable_metric_id",
                    Dimensions = ["region", "instance_type"],
                    ExternalDimensionalPriceGroupID = "my_dimensional_price_group_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    PriceCount = 0,
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DimensionalPriceGroupDimensionalPriceGroups
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    BillableMetricID = "billable_metric_id",
                    Dimensions = ["region", "instance_type"],
                    ExternalDimensionalPriceGroupID = "my_dimensional_price_group_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    PriceCount = 0,
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        DimensionalPriceGroupDimensionalPriceGroups copied = new(model);

        Assert.Equal(model, copied);
    }
}
