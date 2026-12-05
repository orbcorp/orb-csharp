using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models.Licenses;

namespace Orb.Tests.Models.Licenses;

public class LicenseBulkSetStateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new LicenseBulkSetStateParams
        {
            Operations =
            [
                new()
                {
                    Active = true,
                    ExternalLicenseID = "x",
                    LicenseTypeID = "license_type_id",
                    Date = "2026-01-27",
                },
            ],
            SubscriptionID = "subscription_id",
        };

        List<Operation> expectedOperations =
        [
            new()
            {
                Active = true,
                ExternalLicenseID = "x",
                LicenseTypeID = "license_type_id",
                Date = "2026-01-27",
            },
        ];
        string expectedSubscriptionID = "subscription_id";

        Assert.Equal(expectedOperations.Count, parameters.Operations.Count);
        for (int i = 0; i < expectedOperations.Count; i++)
        {
            Assert.Equal(expectedOperations[i], parameters.Operations[i]);
        }
        Assert.Equal(expectedSubscriptionID, parameters.SubscriptionID);
    }

    [Fact]
    public void Url_Works()
    {
        LicenseBulkSetStateParams parameters = new()
        {
            Operations =
            [
                new()
                {
                    Active = true,
                    ExternalLicenseID = "x",
                    LicenseTypeID = "license_type_id",
                    Date = "2026-01-27",
                },
            ],
            SubscriptionID = "subscription_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/licenses/bulk"), url));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new LicenseBulkSetStateParams
        {
            Operations =
            [
                new()
                {
                    Active = true,
                    ExternalLicenseID = "x",
                    LicenseTypeID = "license_type_id",
                    Date = "2026-01-27",
                },
            ],
            SubscriptionID = "subscription_id",
        };

        LicenseBulkSetStateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class OperationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Operation
        {
            Active = true,
            ExternalLicenseID = "x",
            LicenseTypeID = "license_type_id",
            Date = "2026-01-27",
        };

        bool expectedActive = true;
        string expectedExternalLicenseID = "x";
        string expectedLicenseTypeID = "license_type_id";
        string expectedDate = "2026-01-27";

        Assert.Equal(expectedActive, model.Active);
        Assert.Equal(expectedExternalLicenseID, model.ExternalLicenseID);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.Equal(expectedDate, model.Date);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Operation
        {
            Active = true,
            ExternalLicenseID = "x",
            LicenseTypeID = "license_type_id",
            Date = "2026-01-27",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Operation>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Operation
        {
            Active = true,
            ExternalLicenseID = "x",
            LicenseTypeID = "license_type_id",
            Date = "2026-01-27",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Operation>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedActive = true;
        string expectedExternalLicenseID = "x";
        string expectedLicenseTypeID = "license_type_id";
        string expectedDate = "2026-01-27";

        Assert.Equal(expectedActive, deserialized.Active);
        Assert.Equal(expectedExternalLicenseID, deserialized.ExternalLicenseID);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.Equal(expectedDate, deserialized.Date);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Operation
        {
            Active = true,
            ExternalLicenseID = "x",
            LicenseTypeID = "license_type_id",
            Date = "2026-01-27",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Operation
        {
            Active = true,
            ExternalLicenseID = "x",
            LicenseTypeID = "license_type_id",
        };

        Assert.Null(model.Date);
        Assert.False(model.RawData.ContainsKey("date"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Operation
        {
            Active = true,
            ExternalLicenseID = "x",
            LicenseTypeID = "license_type_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Operation
        {
            Active = true,
            ExternalLicenseID = "x",
            LicenseTypeID = "license_type_id",

            Date = null,
        };

        Assert.Null(model.Date);
        Assert.True(model.RawData.ContainsKey("date"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Operation
        {
            Active = true,
            ExternalLicenseID = "x",
            LicenseTypeID = "license_type_id",

            Date = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Operation
        {
            Active = true,
            ExternalLicenseID = "x",
            LicenseTypeID = "license_type_id",
            Date = "2026-01-27",
        };

        Operation copied = new(model);

        Assert.Equal(model, copied);
    }
}
