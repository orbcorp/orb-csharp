using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Account.BillingEntities;
using Orb.Models.Customers;

namespace Orb.Tests.Models.Account.BillingEntities;

public class BillingEntityUpdateByExternalIDParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BillingEntityUpdateByExternalIDParams
        {
            ExternalBillingEntityID = "external_billing_entity_id",
            Address = new()
            {
                Country = "x",
                City = "city",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
            InvoiceSettings = new()
            {
                AutoCollection = true,
                AutomaticTaxEnabled = true,
                EmailDelivery = true,
                ManualIssuance = true,
                Memo = "memo",
                NetTerms = 0,
            },
            LegalName = "x",
            Name = "x",
            PaymentGatewayConnections =
            [
                new()
                {
                    PaymentGatewayConnectionID = "payment_gateway_connection_id",
                    PaymentProviderType =
                        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe,
                },
            ],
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

        string expectedExternalBillingEntityID = "external_billing_entity_id";
        AddressInput expectedAddress = new()
        {
            Country = "x",
            City = "city",
            Line1 = "line1",
            Line2 = "line2",
            PostalCode = "postal_code",
            State = "state",
        };
        string expectedDefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id";
        BillingEntityUpdateByExternalIDParamsInvoiceSettings expectedInvoiceSettings = new()
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };
        string expectedLegalName = "x";
        string expectedName = "x";
        List<BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection> expectedPaymentGatewayConnections =
        [
            new()
            {
                PaymentGatewayConnectionID = "payment_gateway_connection_id",
                PaymentProviderType =
                    BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe,
            },
        ];
        List<BillingEntityUpdateByExternalIDParamsTaxRegistration> expectedTaxRegistrations =
        [
            new()
            {
                Code = "x",
                Value = "x",
                AppliesTo = "applies_to",
            },
        ];

        Assert.Equal(expectedExternalBillingEntityID, parameters.ExternalBillingEntityID);
        Assert.Equal(expectedAddress, parameters.Address);
        Assert.Equal(
            expectedDefaultPaymentGatewayConnectionID,
            parameters.DefaultPaymentGatewayConnectionID
        );
        Assert.Equal(expectedInvoiceSettings, parameters.InvoiceSettings);
        Assert.Equal(expectedLegalName, parameters.LegalName);
        Assert.Equal(expectedName, parameters.Name);
        Assert.NotNull(parameters.PaymentGatewayConnections);
        Assert.Equal(
            expectedPaymentGatewayConnections.Count,
            parameters.PaymentGatewayConnections.Count
        );
        for (int i = 0; i < expectedPaymentGatewayConnections.Count; i++)
        {
            Assert.Equal(
                expectedPaymentGatewayConnections[i],
                parameters.PaymentGatewayConnections[i]
            );
        }
        Assert.NotNull(parameters.TaxRegistrations);
        Assert.Equal(expectedTaxRegistrations.Count, parameters.TaxRegistrations.Count);
        for (int i = 0; i < expectedTaxRegistrations.Count; i++)
        {
            Assert.Equal(expectedTaxRegistrations[i], parameters.TaxRegistrations[i]);
        }
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new BillingEntityUpdateByExternalIDParams
        {
            ExternalBillingEntityID = "external_billing_entity_id",
        };

        Assert.Null(parameters.Address);
        Assert.False(parameters.RawBodyData.ContainsKey("address"));
        Assert.Null(parameters.DefaultPaymentGatewayConnectionID);
        Assert.False(parameters.RawBodyData.ContainsKey("default_payment_gateway_connection_id"));
        Assert.Null(parameters.InvoiceSettings);
        Assert.False(parameters.RawBodyData.ContainsKey("invoice_settings"));
        Assert.Null(parameters.LegalName);
        Assert.False(parameters.RawBodyData.ContainsKey("legal_name"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.PaymentGatewayConnections);
        Assert.False(parameters.RawBodyData.ContainsKey("payment_gateway_connections"));
        Assert.Null(parameters.TaxRegistrations);
        Assert.False(parameters.RawBodyData.ContainsKey("tax_registrations"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new BillingEntityUpdateByExternalIDParams
        {
            ExternalBillingEntityID = "external_billing_entity_id",

            Address = null,
            DefaultPaymentGatewayConnectionID = null,
            InvoiceSettings = null,
            LegalName = null,
            Name = null,
            PaymentGatewayConnections = null,
            TaxRegistrations = null,
        };

        Assert.Null(parameters.Address);
        Assert.True(parameters.RawBodyData.ContainsKey("address"));
        Assert.Null(parameters.DefaultPaymentGatewayConnectionID);
        Assert.True(parameters.RawBodyData.ContainsKey("default_payment_gateway_connection_id"));
        Assert.Null(parameters.InvoiceSettings);
        Assert.True(parameters.RawBodyData.ContainsKey("invoice_settings"));
        Assert.Null(parameters.LegalName);
        Assert.True(parameters.RawBodyData.ContainsKey("legal_name"));
        Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.PaymentGatewayConnections);
        Assert.True(parameters.RawBodyData.ContainsKey("payment_gateway_connections"));
        Assert.Null(parameters.TaxRegistrations);
        Assert.True(parameters.RawBodyData.ContainsKey("tax_registrations"));
    }

    [Fact]
    public void Url_Works()
    {
        BillingEntityUpdateByExternalIDParams parameters = new()
        {
            ExternalBillingEntityID = "external_billing_entity_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/account/billing_entities/external_billing_entity_id/external_billing_entity_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new BillingEntityUpdateByExternalIDParams
        {
            ExternalBillingEntityID = "external_billing_entity_id",
            Address = new()
            {
                Country = "x",
                City = "city",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
            InvoiceSettings = new()
            {
                AutoCollection = true,
                AutomaticTaxEnabled = true,
                EmailDelivery = true,
                ManualIssuance = true,
                Memo = "memo",
                NetTerms = 0,
            },
            LegalName = "x",
            Name = "x",
            PaymentGatewayConnections =
            [
                new()
                {
                    PaymentGatewayConnectionID = "payment_gateway_connection_id",
                    PaymentProviderType =
                        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe,
                },
            ],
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

        BillingEntityUpdateByExternalIDParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class BillingEntityUpdateByExternalIDParamsInvoiceSettingsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BillingEntityUpdateByExternalIDParamsInvoiceSettings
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
        var model = new BillingEntityUpdateByExternalIDParamsInvoiceSettings
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BillingEntityUpdateByExternalIDParamsInvoiceSettings>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BillingEntityUpdateByExternalIDParamsInvoiceSettings
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BillingEntityUpdateByExternalIDParamsInvoiceSettings>(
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
        var model = new BillingEntityUpdateByExternalIDParamsInvoiceSettings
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
        var model = new BillingEntityUpdateByExternalIDParamsInvoiceSettings { };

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
        var model = new BillingEntityUpdateByExternalIDParamsInvoiceSettings { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BillingEntityUpdateByExternalIDParamsInvoiceSettings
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
        var model = new BillingEntityUpdateByExternalIDParamsInvoiceSettings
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
        var model = new BillingEntityUpdateByExternalIDParamsInvoiceSettings
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };

        BillingEntityUpdateByExternalIDParamsInvoiceSettings copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection
        {
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            PaymentProviderType =
                BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe,
        };

        string expectedPaymentGatewayConnectionID = "payment_gateway_connection_id";
        ApiEnum<
            string,
            BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType
        > expectedPaymentProviderType =
            BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe;

        Assert.Equal(expectedPaymentGatewayConnectionID, model.PaymentGatewayConnectionID);
        Assert.Equal(expectedPaymentProviderType, model.PaymentProviderType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection
        {
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            PaymentProviderType =
                BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection
        {
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            PaymentProviderType =
                BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedPaymentGatewayConnectionID = "payment_gateway_connection_id";
        ApiEnum<
            string,
            BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType
        > expectedPaymentProviderType =
            BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe;

        Assert.Equal(expectedPaymentGatewayConnectionID, deserialized.PaymentGatewayConnectionID);
        Assert.Equal(expectedPaymentProviderType, deserialized.PaymentProviderType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection
        {
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            PaymentProviderType =
                BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection
        {
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            PaymentProviderType =
                BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe,
        };

        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnection copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderTypeTest
    : TestBase
{
    [Theory]
    [InlineData(
        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe
    )]
    [InlineData(
        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Adyen
    )]
    public void Validation_Works(
        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Stripe
    )]
    [InlineData(
        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType.Adyen
    )]
    public void SerializationRoundtrip_Works(
        BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class BillingEntityUpdateByExternalIDParamsTaxRegistrationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BillingEntityUpdateByExternalIDParamsTaxRegistration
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
        var model = new BillingEntityUpdateByExternalIDParamsTaxRegistration
        {
            Code = "x",
            Value = "x",
            AppliesTo = "applies_to",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BillingEntityUpdateByExternalIDParamsTaxRegistration>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BillingEntityUpdateByExternalIDParamsTaxRegistration
        {
            Code = "x",
            Value = "x",
            AppliesTo = "applies_to",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<BillingEntityUpdateByExternalIDParamsTaxRegistration>(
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
        var model = new BillingEntityUpdateByExternalIDParamsTaxRegistration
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
        var model = new BillingEntityUpdateByExternalIDParamsTaxRegistration
        {
            Code = "x",
            Value = "x",
        };

        Assert.Null(model.AppliesTo);
        Assert.False(model.RawData.ContainsKey("applies_to"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BillingEntityUpdateByExternalIDParamsTaxRegistration
        {
            Code = "x",
            Value = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BillingEntityUpdateByExternalIDParamsTaxRegistration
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
        var model = new BillingEntityUpdateByExternalIDParamsTaxRegistration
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
        var model = new BillingEntityUpdateByExternalIDParamsTaxRegistration
        {
            Code = "x",
            Value = "x",
            AppliesTo = "applies_to",
        };

        BillingEntityUpdateByExternalIDParamsTaxRegistration copied = new(model);

        Assert.Equal(model, copied);
    }
}
