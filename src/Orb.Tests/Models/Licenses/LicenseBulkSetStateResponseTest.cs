using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Licenses;

namespace Orb.Tests.Models.Licenses;

public class LicenseBulkSetStateResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new LicenseBulkSetStateResponse
        {
            Data =
            [
                new()
                {
                    ExternalLicenseID = "external_license_id",
                    License = new()
                    {
                        ID = "id",
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ExternalLicenseID = "external_license_id",
                        LicenseTypeID = "license_type_id",
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = LicenseStatus.Active,
                        SubscriptionID = "subscription_id",
                    },
                    LicenseTypeID = "license_type_id",
                    Result = Result.Created,
                },
            ],
        };

        List<Data> expectedData =
        [
            new()
            {
                ExternalLicenseID = "external_license_id",
                License = new()
                {
                    ID = "id",
                    EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalLicenseID = "external_license_id",
                    LicenseTypeID = "license_type_id",
                    StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Status = LicenseStatus.Active,
                    SubscriptionID = "subscription_id",
                },
                LicenseTypeID = "license_type_id",
                Result = Result.Created,
            },
        ];

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new LicenseBulkSetStateResponse
        {
            Data =
            [
                new()
                {
                    ExternalLicenseID = "external_license_id",
                    License = new()
                    {
                        ID = "id",
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ExternalLicenseID = "external_license_id",
                        LicenseTypeID = "license_type_id",
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = LicenseStatus.Active,
                        SubscriptionID = "subscription_id",
                    },
                    LicenseTypeID = "license_type_id",
                    Result = Result.Created,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<LicenseBulkSetStateResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new LicenseBulkSetStateResponse
        {
            Data =
            [
                new()
                {
                    ExternalLicenseID = "external_license_id",
                    License = new()
                    {
                        ID = "id",
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ExternalLicenseID = "external_license_id",
                        LicenseTypeID = "license_type_id",
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = LicenseStatus.Active,
                        SubscriptionID = "subscription_id",
                    },
                    LicenseTypeID = "license_type_id",
                    Result = Result.Created,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<LicenseBulkSetStateResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Data> expectedData =
        [
            new()
            {
                ExternalLicenseID = "external_license_id",
                License = new()
                {
                    ID = "id",
                    EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalLicenseID = "external_license_id",
                    LicenseTypeID = "license_type_id",
                    StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Status = LicenseStatus.Active,
                    SubscriptionID = "subscription_id",
                },
                LicenseTypeID = "license_type_id",
                Result = Result.Created,
            },
        ];

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new LicenseBulkSetStateResponse
        {
            Data =
            [
                new()
                {
                    ExternalLicenseID = "external_license_id",
                    License = new()
                    {
                        ID = "id",
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ExternalLicenseID = "external_license_id",
                        LicenseTypeID = "license_type_id",
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = LicenseStatus.Active,
                        SubscriptionID = "subscription_id",
                    },
                    LicenseTypeID = "license_type_id",
                    Result = Result.Created,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new LicenseBulkSetStateResponse
        {
            Data =
            [
                new()
                {
                    ExternalLicenseID = "external_license_id",
                    License = new()
                    {
                        ID = "id",
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ExternalLicenseID = "external_license_id",
                        LicenseTypeID = "license_type_id",
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = LicenseStatus.Active,
                        SubscriptionID = "subscription_id",
                    },
                    LicenseTypeID = "license_type_id",
                    Result = Result.Created,
                },
            ],
        };

        LicenseBulkSetStateResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DataTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Data
        {
            ExternalLicenseID = "external_license_id",
            License = new()
            {
                ID = "id",
                EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
                LicenseTypeID = "license_type_id",
                StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = LicenseStatus.Active,
                SubscriptionID = "subscription_id",
            },
            LicenseTypeID = "license_type_id",
            Result = Result.Created,
        };

        string expectedExternalLicenseID = "external_license_id";
        License expectedLicense = new()
        {
            ID = "id",
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
            LicenseTypeID = "license_type_id",
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = LicenseStatus.Active,
            SubscriptionID = "subscription_id",
        };
        string expectedLicenseTypeID = "license_type_id";
        ApiEnum<string, Result> expectedResult = Result.Created;

        Assert.Equal(expectedExternalLicenseID, model.ExternalLicenseID);
        Assert.Equal(expectedLicense, model.License);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.Equal(expectedResult, model.Result);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Data
        {
            ExternalLicenseID = "external_license_id",
            License = new()
            {
                ID = "id",
                EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
                LicenseTypeID = "license_type_id",
                StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = LicenseStatus.Active,
                SubscriptionID = "subscription_id",
            },
            LicenseTypeID = "license_type_id",
            Result = Result.Created,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Data
        {
            ExternalLicenseID = "external_license_id",
            License = new()
            {
                ID = "id",
                EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
                LicenseTypeID = "license_type_id",
                StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = LicenseStatus.Active,
                SubscriptionID = "subscription_id",
            },
            LicenseTypeID = "license_type_id",
            Result = Result.Created,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedExternalLicenseID = "external_license_id";
        License expectedLicense = new()
        {
            ID = "id",
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
            LicenseTypeID = "license_type_id",
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = LicenseStatus.Active,
            SubscriptionID = "subscription_id",
        };
        string expectedLicenseTypeID = "license_type_id";
        ApiEnum<string, Result> expectedResult = Result.Created;

        Assert.Equal(expectedExternalLicenseID, deserialized.ExternalLicenseID);
        Assert.Equal(expectedLicense, deserialized.License);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.Equal(expectedResult, deserialized.Result);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Data
        {
            ExternalLicenseID = "external_license_id",
            License = new()
            {
                ID = "id",
                EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
                LicenseTypeID = "license_type_id",
                StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = LicenseStatus.Active,
                SubscriptionID = "subscription_id",
            },
            LicenseTypeID = "license_type_id",
            Result = Result.Created,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Data
        {
            ExternalLicenseID = "external_license_id",
            License = new()
            {
                ID = "id",
                EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
                LicenseTypeID = "license_type_id",
                StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = LicenseStatus.Active,
                SubscriptionID = "subscription_id",
            },
            LicenseTypeID = "license_type_id",
            Result = Result.Created,
        };

        Data copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class LicenseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new License
        {
            ID = "id",
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
            LicenseTypeID = "license_type_id",
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = LicenseStatus.Active,
            SubscriptionID = "subscription_id",
        };

        string expectedID = "id";
        DateTimeOffset expectedEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedExternalLicenseID = "external_license_id";
        string expectedLicenseTypeID = "license_type_id";
        DateTimeOffset expectedStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, LicenseStatus> expectedStatus = LicenseStatus.Active;
        string expectedSubscriptionID = "subscription_id";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedEndDate, model.EndDate);
        Assert.Equal(expectedExternalLicenseID, model.ExternalLicenseID);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.Equal(expectedStartDate, model.StartDate);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new License
        {
            ID = "id",
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
            LicenseTypeID = "license_type_id",
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = LicenseStatus.Active,
            SubscriptionID = "subscription_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<License>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new License
        {
            ID = "id",
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
            LicenseTypeID = "license_type_id",
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = LicenseStatus.Active,
            SubscriptionID = "subscription_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<License>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedExternalLicenseID = "external_license_id";
        string expectedLicenseTypeID = "license_type_id";
        DateTimeOffset expectedStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, LicenseStatus> expectedStatus = LicenseStatus.Active;
        string expectedSubscriptionID = "subscription_id";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedEndDate, deserialized.EndDate);
        Assert.Equal(expectedExternalLicenseID, deserialized.ExternalLicenseID);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.Equal(expectedStartDate, deserialized.StartDate);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new License
        {
            ID = "id",
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
            LicenseTypeID = "license_type_id",
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = LicenseStatus.Active,
            SubscriptionID = "subscription_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new License
        {
            ID = "id",
            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
            LicenseTypeID = "license_type_id",
            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = LicenseStatus.Active,
            SubscriptionID = "subscription_id",
        };

        License copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class LicenseStatusTest : TestBase
{
    [Theory]
    [InlineData(LicenseStatus.Active)]
    [InlineData(LicenseStatus.Inactive)]
    public void Validation_Works(LicenseStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, LicenseStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, LicenseStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(LicenseStatus.Active)]
    [InlineData(LicenseStatus.Inactive)]
    public void SerializationRoundtrip_Works(LicenseStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, LicenseStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, LicenseStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, LicenseStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, LicenseStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ResultTest : TestBase
{
    [Theory]
    [InlineData(Result.Created)]
    [InlineData(Result.Reactivated)]
    [InlineData(Result.Deactivated)]
    [InlineData(Result.Unchanged)]
    public void Validation_Works(Result rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Result> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Result>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Result.Created)]
    [InlineData(Result.Reactivated)]
    [InlineData(Result.Deactivated)]
    [InlineData(Result.Unchanged)]
    public void SerializationRoundtrip_Works(Result rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Result> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Result>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Result>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Result>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
