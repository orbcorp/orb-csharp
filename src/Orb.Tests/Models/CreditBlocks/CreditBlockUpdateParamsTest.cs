using System;
using System.Collections.Generic;
using Orb.Models.CreditBlocks;

namespace Orb.Tests.Models.CreditBlocks;

public class CreditBlockUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CreditBlockUpdateParams
        {
            BlockID = "block_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string expectedBlockID = "block_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedBlockID, parameters.BlockID);
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new CreditBlockUpdateParams { BlockID = "block_id" };

        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new CreditBlockUpdateParams
        {
            BlockID = "block_id",

            Metadata = null,
        };

        Assert.Null(parameters.Metadata);
        Assert.True(parameters.RawBodyData.ContainsKey("metadata"));
    }

    [Fact]
    public void Url_Works()
    {
        CreditBlockUpdateParams parameters = new() { BlockID = "block_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/credit_blocks/block_id"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CreditBlockUpdateParams
        {
            BlockID = "block_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        CreditBlockUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
