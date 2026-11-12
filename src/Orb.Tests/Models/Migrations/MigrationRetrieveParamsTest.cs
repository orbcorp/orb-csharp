using System;
using Orb.Models.Migrations;

namespace Orb.Tests.Models.Migrations;

public class MigrationRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new MigrationRetrieveParams { MigrationID = "migration_id" };

        string expectedMigrationID = "migration_id";

        Assert.Equal(expectedMigrationID, parameters.MigrationID);
    }

    [Fact]
    public void Url_Works()
    {
        MigrationRetrieveParams parameters = new() { MigrationID = "migration_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/migrations/migration_id"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new MigrationRetrieveParams { MigrationID = "migration_id" };

        MigrationRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
