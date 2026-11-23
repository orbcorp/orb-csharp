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
            InvoiceSettings = new()
            {
                AutoCollection = true,
                AutomaticTaxEnabled = true,
                EmailDelivery = true,
                ManualIssuance = true,
                Memo = "memo",
                NetTerms = 0,
            },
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
        InvoiceSettings expectedInvoiceSettings = new()
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };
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
            InvoiceSettings = new()
            {
                AutoCollection = true,
                AutomaticTaxEnabled = true,
                EmailDelivery = true,
                ManualIssuance = true,
                Memo = "memo",
                NetTerms = 0,
            },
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
            InvoiceSettings = new()
            {
                AutoCollection = true,
                AutomaticTaxEnabled = true,
                EmailDelivery = true,
                ManualIssuance = true,
                Memo = "memo",
                NetTerms = 0,
            },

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
            InvoiceSettings = new()
            {
                AutoCollection = true,
                AutomaticTaxEnabled = true,
                EmailDelivery = true,
                ManualIssuance = true,
                Memo = "memo",
                NetTerms = 0,
            },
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
        var model = new InvoiceSettings
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };

        bool expectedAutoCollection = true;
        bool expectedAutomaticTaxEnabled = true;
        bool expectedEmailDelivery = true;
        bool expectedManualIssuance = true;
        string expectedMemo = "memo";
        long expectedNetTerms = 0;

        Assert.Equal(expectedAutoCollection, model.AutoCollection);
        Assert.Equal(expectedAutomaticTaxEnabled, model.AutomaticTaxEnabled);
        Assert.Equal(expectedEmailDelivery, model.EmailDelivery);
        Assert.Equal(expectedManualIssuance, model.ManualIssuance);
        Assert.Equal(expectedMemo, model.Memo);
        Assert.Equal(expectedNetTerms, model.NetTerms);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceSettings
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };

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
        var model = new InvoiceSettings
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<InvoiceSettings>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedAutoCollection = true;
        bool expectedAutomaticTaxEnabled = true;
        bool expectedEmailDelivery = true;
        bool expectedManualIssuance = true;
        string expectedMemo = "memo";
        long expectedNetTerms = 0;

        Assert.Equal(expectedAutoCollection, deserialized.AutoCollection);
        Assert.Equal(expectedAutomaticTaxEnabled, deserialized.AutomaticTaxEnabled);
        Assert.Equal(expectedEmailDelivery, deserialized.EmailDelivery);
        Assert.Equal(expectedManualIssuance, deserialized.ManualIssuance);
        Assert.Equal(expectedMemo, deserialized.Memo);
        Assert.Equal(expectedNetTerms, deserialized.NetTerms);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceSettings
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new InvoiceSettings { };

        Assert.Null(model.AutoCollection);
        Assert.False(model.RawData.ContainsKey("auto_collection"));
        Assert.Null(model.AutomaticTaxEnabled);
        Assert.False(model.RawData.ContainsKey("automatic_tax_enabled"));
        Assert.Null(model.EmailDelivery);
        Assert.False(model.RawData.ContainsKey("email_delivery"));
        Assert.Null(model.ManualIssuance);
        Assert.False(model.RawData.ContainsKey("manual_issuance"));
        Assert.Null(model.Memo);
        Assert.False(model.RawData.ContainsKey("memo"));
        Assert.Null(model.NetTerms);
        Assert.False(model.RawData.ContainsKey("net_terms"));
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
        var model = new InvoiceSettings
        {
            AutoCollection = null,
            AutomaticTaxEnabled = null,
            EmailDelivery = null,
            ManualIssuance = null,
            Memo = null,
            NetTerms = null,
        };

        Assert.Null(model.AutoCollection);
        Assert.True(model.RawData.ContainsKey("auto_collection"));
        Assert.Null(model.AutomaticTaxEnabled);
        Assert.True(model.RawData.ContainsKey("automatic_tax_enabled"));
        Assert.Null(model.EmailDelivery);
        Assert.True(model.RawData.ContainsKey("email_delivery"));
        Assert.Null(model.ManualIssuance);
        Assert.True(model.RawData.ContainsKey("manual_issuance"));
        Assert.Null(model.Memo);
        Assert.True(model.RawData.ContainsKey("memo"));
        Assert.Null(model.NetTerms);
        Assert.True(model.RawData.ContainsKey("net_terms"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new InvoiceSettings
        {
            AutoCollection = null,
            AutomaticTaxEnabled = null,
            EmailDelivery = null,
            ManualIssuance = null,
            Memo = null,
            NetTerms = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceSettings
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };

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
