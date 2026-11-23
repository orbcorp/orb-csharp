using System;
using Orb.Models.Account.BillingEntities;

namespace Orb.Tests.Models.Account.BillingEntities;

public class BillingEntityArchiveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BillingEntityArchiveParams { BillingEntityID = "billing_entity_id" };

        string expectedBillingEntityID = "billing_entity_id";

        Assert.Equal(expectedBillingEntityID, parameters.BillingEntityID);
    }

    [Fact]
    public void Url_Works()
    {
        BillingEntityArchiveParams parameters = new() { BillingEntityID = "billing_entity_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/account/billing_entities/billing_entity_id/archive"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new BillingEntityArchiveParams { BillingEntityID = "billing_entity_id" };

        BillingEntityArchiveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
