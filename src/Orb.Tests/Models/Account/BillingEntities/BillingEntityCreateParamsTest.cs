using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models.Account.BillingEntities;
using Orb.Models.Customers;

namespace Orb.Tests.Models.Account.BillingEntities;

public class BillingEntityCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BillingEntityCreateParams
        {
            Address = new()
            {
                Country = "x",
                City = "city",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            LegalName = "x",
            Name = "x",
            ExternalBillingEntityID = "x",
            InvoiceSettings = new() { Memo = "memo" },
            TaxRegistrations =
            [
                new()
                {
                    Code = "x",
                    Value = "x",
                    AppliesTo = "applies_to",
                },
            ],
        };

        AddressInput expectedAddress = new()
        {
            Country = "x",
            City = "city",
            Line1 = "line1",
            Line2 = "line2",
            PostalCode = "postal_code",
            State = "state",
        };
        string expectedLegalName = "x";
        string expectedName = "x";
        string expectedExternalBillingEntityID = "x";
        InvoiceSettings expectedInvoiceSettings = new() { Memo = "memo" };
        List<TaxRegistration> expectedTaxRegistrations =
        [
            new()
            {
                Code = "x",
                Value = "x",
                AppliesTo = "applies_to",
            },
        ];

        Assert.Equal(expectedAddress, parameters.Address);
        Assert.Equal(expectedLegalName, parameters.LegalName);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedExternalBillingEntityID, parameters.ExternalBillingEntityID);
        Assert.Equal(expectedInvoiceSettings, parameters.InvoiceSettings);
        Assert.NotNull(parameters.TaxRegistrations);
        Assert.Equal(expectedTaxRegistrations.Count, parameters.TaxRegistrations.Count);
        for (int i = 0; i < expectedTaxRegistrations.Count; i++)
        {
            Assert.Equal(expectedTaxRegistrations[i], parameters.TaxRegistrations[i]);
        }
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new BillingEntityCreateParams
        {
            Address = new()
            {
                Country = "x",
                City = "city",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            LegalName = "x",
            Name = "x",
            ExternalBillingEntityID = "x",
            InvoiceSettings = new() { Memo = "memo" },
        };

        Assert.Null(parameters.TaxRegistrations);
        Assert.False(parameters.RawBodyData.ContainsKey("tax_registrations"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new BillingEntityCreateParams
        {
            Address = new()
            {
                Country = "x",
                City = "city",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            LegalName = "x",
            Name = "x",
            ExternalBillingEntityID = "x",
            InvoiceSettings = new() { Memo = "memo" },

            // Null should be interpreted as omitted for these properties
            TaxRegistrations = null,
        };

        Assert.Null(parameters.TaxRegistrations);
        Assert.False(parameters.RawBodyData.ContainsKey("tax_registrations"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new BillingEntityCreateParams
        {
            Address = new()
            {
                Country = "x",
                City = "city",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            LegalName = "x",
            Name = "x",
            TaxRegistrations =
            [
                new()
                {
                    Code = "x",
                    Value = "x",
                    AppliesTo = "applies_to",
                },
            ],
        };

        Assert.Null(parameters.ExternalBillingEntityID);
        Assert.False(parameters.RawBodyData.ContainsKey("external_billing_entity_id"));
        Assert.Null(parameters.InvoiceSettings);
        Assert.False(parameters.RawBodyData.ContainsKey("invoice_settings"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new BillingEntityCreateParams
        {
            Address = new()
            {
                Country = "x",
                City = "city",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            LegalName = "x",
            Name = "x",
            TaxRegistrations =
            [
                new()
                {
                    Code = "x",
                    Value = "x",
                    AppliesTo = "applies_to",
                },
            ],

            ExternalBillingEntityID = null,
            InvoiceSettings = null,
        };

        Assert.Null(parameters.ExternalBillingEntityID);
        Assert.True(parameters.RawBodyData.ContainsKey("external_billing_entity_id"));
        Assert.Null(parameters.InvoiceSettings);
        Assert.True(parameters.RawBodyData.ContainsKey("invoice_settings"));
    }

    [Fact]
    public void Url_Works()
    {
        BillingEntityCreateParams parameters = new()
        {
            Address = new()
            {
                Country = "x",
                City = "city",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            LegalName = "x",
            Name = "x",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/account/billing_entities"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new BillingEntityCreateParams
        {
            Address = new()
            {
                Country = "x",
                City = "city",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            LegalName = "x",
            Name = "x",
            ExternalBillingEntityID = "x",
            InvoiceSettings = new() { Memo = "memo" },
            TaxRegistrations =
            [
                new()
                {
                    Code = "x",
                    Value = "x",
                    AppliesTo = "applies_to",
                },
            ],
        };

        BillingEntityCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class InvoiceSettingsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceSettings { Memo = "memo" };

        string expectedMemo = "memo";

        Assert.Equal(expectedMemo, model.Memo);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceSettings { Memo = "memo" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<InvoiceSettings>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceSettings { Memo = "memo" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<InvoiceSettings>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedMemo = "memo";

        Assert.Equal(expectedMemo, deserialized.Memo);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceSettings { Memo = "memo" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new InvoiceSettings { };

        Assert.Null(model.Memo);
        Assert.False(model.RawData.ContainsKey("memo"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new InvoiceSettings { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new InvoiceSettings { Memo = null };

        Assert.Null(model.Memo);
        Assert.True(model.RawData.ContainsKey("memo"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new InvoiceSettings { Memo = null };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceSettings { Memo = "memo" };

        InvoiceSettings copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TaxRegistrationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TaxRegistration
        {
            Code = "x",
            Value = "x",
            AppliesTo = "applies_to",
        };

        string expectedCode = "x";
        string expectedValue = "x";
        string expectedAppliesTo = "applies_to";

        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedValue, model.Value);
        Assert.Equal(expectedAppliesTo, model.AppliesTo);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TaxRegistration
        {
            Code = "x",
            Value = "x",
            AppliesTo = "applies_to",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TaxRegistration>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TaxRegistration
        {
            Code = "x",
            Value = "x",
            AppliesTo = "applies_to",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TaxRegistration>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCode = "x";
        string expectedValue = "x";
        string expectedAppliesTo = "applies_to";

        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedValue, deserialized.Value);
        Assert.Equal(expectedAppliesTo, deserialized.AppliesTo);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TaxRegistration
        {
            Code = "x",
            Value = "x",
            AppliesTo = "applies_to",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TaxRegistration { Code = "x", Value = "x" };

        Assert.Null(model.AppliesTo);
        Assert.False(model.RawData.ContainsKey("applies_to"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TaxRegistration { Code = "x", Value = "x" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TaxRegistration
        {
            Code = "x",
            Value = "x",

            AppliesTo = null,
        };

        Assert.Null(model.AppliesTo);
        Assert.True(model.RawData.ContainsKey("applies_to"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TaxRegistration
        {
            Code = "x",
            Value = "x",

            AppliesTo = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TaxRegistration
        {
            Code = "x",
            Value = "x",
            AppliesTo = "applies_to",
        };

        TaxRegistration copied = new(model);

        Assert.Equal(model, copied);
    }
}
