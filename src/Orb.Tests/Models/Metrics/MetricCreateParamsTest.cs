using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Metrics;

namespace Orb.Tests.Models.Metrics;

public class MetricCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new MetricCreateParams
        {
            Description = "Sum of bytes downloaded in fast mode",
            ItemID = "item_id",
            Name = "Bytes downloaded",
            Sql = "SELECT sum(bytes_downloaded) FROM events WHERE download_speed = 'fast'",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Status = Status.Active,
        };

        string expectedDescription = "Sum of bytes downloaded in fast mode";
        string expectedItemID = "item_id";
        string expectedName = "Bytes downloaded";
        string expectedSql =
            "SELECT sum(bytes_downloaded) FROM events WHERE download_speed = 'fast'";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };
        ApiEnum<string, Status> expectedStatus = Status.Active;

        Assert.Equal(expectedDescription, parameters.Description);
        Assert.Equal(expectedItemID, parameters.ItemID);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedSql, parameters.Sql);
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedStatus, parameters.Status);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new MetricCreateParams
        {
            Description = "Sum of bytes downloaded in fast mode",
            ItemID = "item_id",
            Name = "Bytes downloaded",
            Sql = "SELECT sum(bytes_downloaded) FROM events WHERE download_speed = 'fast'",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        Assert.Null(parameters.Status);
        Assert.False(parameters.RawBodyData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new MetricCreateParams
        {
            Description = "Sum of bytes downloaded in fast mode",
            ItemID = "item_id",
            Name = "Bytes downloaded",
            Sql = "SELECT sum(bytes_downloaded) FROM events WHERE download_speed = 'fast'",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },

            // Null should be interpreted as omitted for these properties
            Status = null,
        };

        Assert.Null(parameters.Status);
        Assert.False(parameters.RawBodyData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new MetricCreateParams
        {
            Description = "Sum of bytes downloaded in fast mode",
            ItemID = "item_id",
            Name = "Bytes downloaded",
            Sql = "SELECT sum(bytes_downloaded) FROM events WHERE download_speed = 'fast'",
            Status = Status.Active,
        };

        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new MetricCreateParams
        {
            Description = "Sum of bytes downloaded in fast mode",
            ItemID = "item_id",
            Name = "Bytes downloaded",
            Sql = "SELECT sum(bytes_downloaded) FROM events WHERE download_speed = 'fast'",
            Status = Status.Active,

            Metadata = null,
        };

        Assert.Null(parameters.Metadata);
        Assert.True(parameters.RawBodyData.ContainsKey("metadata"));
    }

    [Fact]
    public void Url_Works()
    {
        MetricCreateParams parameters = new()
        {
            Description = "Sum of bytes downloaded in fast mode",
            ItemID = "item_id",
            Name = "Bytes downloaded",
            Sql = "SELECT sum(bytes_downloaded) FROM events WHERE download_speed = 'fast'",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/metrics"), url));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new MetricCreateParams
        {
            Description = "Sum of bytes downloaded in fast mode",
            ItemID = "item_id",
            Name = "Bytes downloaded",
            Sql = "SELECT sum(bytes_downloaded) FROM events WHERE download_speed = 'fast'",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Status = Status.Active,
        };

        MetricCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class StatusTest : TestBase
{
    [Theory]
    [InlineData(Status.Active)]
    [InlineData(Status.Draft)]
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
    [InlineData(Status.Draft)]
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
