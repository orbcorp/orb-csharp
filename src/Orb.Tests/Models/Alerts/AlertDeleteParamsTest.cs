using System;
using Orb.Models.Alerts;

namespace Orb.Tests.Models.Alerts;

public class AlertDeleteParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new AlertDeleteParams { AlertConfigurationID = "alert_configuration_id" };

        string expectedAlertConfigurationID = "alert_configuration_id";

        Assert.Equal(expectedAlertConfigurationID, parameters.AlertConfigurationID);
    }

    [Fact]
    public void Url_Works()
    {
        AlertDeleteParams parameters = new() { AlertConfigurationID = "alert_configuration_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.withorb.com/v1/alerts/alert_configuration_id"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new AlertDeleteParams { AlertConfigurationID = "alert_configuration_id" };

        AlertDeleteParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
