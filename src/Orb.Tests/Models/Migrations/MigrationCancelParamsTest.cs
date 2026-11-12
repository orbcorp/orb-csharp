using System;
using Orb.Models.Migrations;

namespace Orb.Tests.Models.Migrations;

public class MigrationCancelParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new MigrationCancelParams { MigrationID = "migration_id" };

        string expectedMigrationID = "migration_id";

        Assert.Equal(expectedMigrationID, parameters.MigrationID);
    }

    [Fact]
    public void Url_Works()
    {
        MigrationCancelParams parameters = new() { MigrationID = "migration_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.withorb.com/v1/migrations/migration_id/cancel"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new MigrationCancelParams { MigrationID = "migration_id" };

        MigrationCancelParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
