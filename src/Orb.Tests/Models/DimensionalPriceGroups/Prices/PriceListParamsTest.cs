using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.DimensionalPriceGroups.Prices;

namespace Orb.Tests.Models.DimensionalPriceGroups.Prices;

public class PriceListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PriceListParams
        {
            DimensionalPriceGroupID = "dimensional_price_group_id",
            Cursor = "cursor",
            Limit = 1,
            Status = Status.Active,
        };

        string expectedDimensionalPriceGroupID = "dimensional_price_group_id";
        string expectedCursor = "cursor";
        long expectedLimit = 1;
        ApiEnum<string, Status> expectedStatus = Status.Active;

        Assert.Equal(expectedDimensionalPriceGroupID, parameters.DimensionalPriceGroupID);
        Assert.Equal(expectedCursor, parameters.Cursor);
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedStatus, parameters.Status);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PriceListParams
        {
            DimensionalPriceGroupID = "dimensional_price_group_id",
            Cursor = "cursor",
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new PriceListParams
        {
            DimensionalPriceGroupID = "dimensional_price_group_id",
            Cursor = "cursor",

            // Null should be interpreted as omitted for these properties
            Limit = null,
            Status = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
        Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PriceListParams
        {
            DimensionalPriceGroupID = "dimensional_price_group_id",
            Limit = 1,
            Status = Status.Active,
        };

        Assert.Null(parameters.Cursor);
        Assert.False(parameters.RawQueryData.ContainsKey("cursor"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new PriceListParams
        {
            DimensionalPriceGroupID = "dimensional_price_group_id",
            Limit = 1,
            Status = Status.Active,

            Cursor = null,
        };

        Assert.Null(parameters.Cursor);
        Assert.True(parameters.RawQueryData.ContainsKey("cursor"));
    }

    [Fact]
    public void Url_Works()
    {
        PriceListParams parameters = new()
        {
            DimensionalPriceGroupID = "dimensional_price_group_id",
            Cursor = "cursor",
            Limit = 1,
            Status = Status.Active,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/dimensional_price_groups/dimensional_price_group_id/prices?cursor=cursor&limit=1&status=active"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PriceListParams
        {
            DimensionalPriceGroupID = "dimensional_price_group_id",
            Cursor = "cursor",
            Limit = 1,
            Status = Status.Active,
        };

        PriceListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class StatusTest : TestBase
{
    [Theory]
    [InlineData(Status.Active)]
    [InlineData(Status.Archived)]
    [InlineData(Status.All)]
    public void Validation_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Status.Active)]
    [InlineData(Status.Archived)]
    [InlineData(Status.All)]
    public void SerializationRoundtrip_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
