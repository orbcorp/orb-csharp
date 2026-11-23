using System;
using Orb.Models.Account.BillingEntities;

namespace Orb.Tests.Models.Account.BillingEntities;

public class BillingEntityUnarchiveByExternalIDParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BillingEntityUnarchiveByExternalIDParams
        {
            ExternalBillingEntityID = "external_billing_entity_id",
        };

        string expectedExternalBillingEntityID = "external_billing_entity_id";

        Assert.Equal(expectedExternalBillingEntityID, parameters.ExternalBillingEntityID);
    }

    [Fact]
    public void Url_Works()
    {
        BillingEntityUnarchiveByExternalIDParams parameters = new()
        {
            ExternalBillingEntityID = "external_billing_entity_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/account/billing_entities/external_billing_entity_id/external_billing_entity_id/unarchive"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new BillingEntityUnarchiveByExternalIDParams
        {
            ExternalBillingEntityID = "external_billing_entity_id",
        };

        BillingEntityUnarchiveByExternalIDParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
