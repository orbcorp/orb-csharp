using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Account.BillingEntities;

namespace Orb.Tests.Models.Account.BillingEntities;

public class BillingEntityTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BillingEntity
        {
            ID = "id",
            Address = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
            ExternalBillingEntityID = "external_billing_entity_id",
            InvoiceSettings = new()
            {
                AutoCollection = true,
                AutomaticTaxEnabled = true,
                EmailDelivery = true,
                ManualIssuance = true,
                Memo = "memo",
                NetTerms = 0,
            },
            IsDefault = true,
            LegalName = "legal_name",
            Name = "name",
            PaymentGatewayConnections =
            [
                new()
                {
                    IsDefault = true,
                    PaymentGatewayConnectionID = "payment_gateway_connection_id",
                    PaymentProviderType =
                        BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
                },
            ],
            Status = BillingEntityStatus.Active,
            TaxRegistrations =
            [
                new()
                {
                    AppliesTo = "applies_to",
                    Code = "code",
                    Value = "value",
                },
            ],
        };

        string expectedID = "id";
        Address expectedAddress = new()
        {
            City = "city",
            Country = "country",
            Line1 = "line1",
            Line2 = "line2",
            PostalCode = "postal_code",
            State = "state",
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedDefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id";
        string expectedExternalBillingEntityID = "external_billing_entity_id";
        BillingEntityInvoiceSettings expectedInvoiceSettings = new()
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };
        bool expectedIsDefault = true;
        string expectedLegalName = "legal_name";
        string expectedName = "name";
        List<BillingEntityPaymentGatewayConnection> expectedPaymentGatewayConnections =
        [
            new()
            {
                IsDefault = true,
                PaymentGatewayConnectionID = "payment_gateway_connection_id",
                PaymentProviderType =
                    BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
            },
        ];
        ApiEnum<string, BillingEntityStatus> expectedStatus = BillingEntityStatus.Active;
        List<BillingEntityTaxRegistration> expectedTaxRegistrations =
        [
            new()
            {
                AppliesTo = "applies_to",
                Code = "code",
                Value = "value",
            },
        ];

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAddress, model.Address);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(
            expectedDefaultPaymentGatewayConnectionID,
            model.DefaultPaymentGatewayConnectionID
        );
        Assert.Equal(expectedExternalBillingEntityID, model.ExternalBillingEntityID);
        Assert.Equal(expectedInvoiceSettings, model.InvoiceSettings);
        Assert.Equal(expectedIsDefault, model.IsDefault);
        Assert.Equal(expectedLegalName, model.LegalName);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(
            expectedPaymentGatewayConnections.Count,
            model.PaymentGatewayConnections.Count
        );
        for (int i = 0; i < expectedPaymentGatewayConnections.Count; i++)
        {
            Assert.Equal(expectedPaymentGatewayConnections[i], model.PaymentGatewayConnections[i]);
        }
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedTaxRegistrations.Count, model.TaxRegistrations.Count);
        for (int i = 0; i < expectedTaxRegistrations.Count; i++)
        {
            Assert.Equal(expectedTaxRegistrations[i], model.TaxRegistrations[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BillingEntity
        {
            ID = "id",
            Address = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
            ExternalBillingEntityID = "external_billing_entity_id",
            InvoiceSettings = new()
            {
                AutoCollection = true,
                AutomaticTaxEnabled = true,
                EmailDelivery = true,
                ManualIssuance = true,
                Memo = "memo",
                NetTerms = 0,
            },
            IsDefault = true,
            LegalName = "legal_name",
            Name = "name",
            PaymentGatewayConnections =
            [
                new()
                {
                    IsDefault = true,
                    PaymentGatewayConnectionID = "payment_gateway_connection_id",
                    PaymentProviderType =
                        BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
                },
            ],
            Status = BillingEntityStatus.Active,
            TaxRegistrations =
            [
                new()
                {
                    AppliesTo = "applies_to",
                    Code = "code",
                    Value = "value",
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingEntity>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BillingEntity
        {
            ID = "id",
            Address = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
            ExternalBillingEntityID = "external_billing_entity_id",
            InvoiceSettings = new()
            {
                AutoCollection = true,
                AutomaticTaxEnabled = true,
                EmailDelivery = true,
                ManualIssuance = true,
                Memo = "memo",
                NetTerms = 0,
            },
            IsDefault = true,
            LegalName = "legal_name",
            Name = "name",
            PaymentGatewayConnections =
            [
                new()
                {
                    IsDefault = true,
                    PaymentGatewayConnectionID = "payment_gateway_connection_id",
                    PaymentProviderType =
                        BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
                },
            ],
            Status = BillingEntityStatus.Active,
            TaxRegistrations =
            [
                new()
                {
                    AppliesTo = "applies_to",
                    Code = "code",
                    Value = "value",
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingEntity>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        Address expectedAddress = new()
        {
            City = "city",
            Country = "country",
            Line1 = "line1",
            Line2 = "line2",
            PostalCode = "postal_code",
            State = "state",
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedDefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id";
        string expectedExternalBillingEntityID = "external_billing_entity_id";
        BillingEntityInvoiceSettings expectedInvoiceSettings = new()
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };
        bool expectedIsDefault = true;
        string expectedLegalName = "legal_name";
        string expectedName = "name";
        List<BillingEntityPaymentGatewayConnection> expectedPaymentGatewayConnections =
        [
            new()
            {
                IsDefault = true,
                PaymentGatewayConnectionID = "payment_gateway_connection_id",
                PaymentProviderType =
                    BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
            },
        ];
        ApiEnum<string, BillingEntityStatus> expectedStatus = BillingEntityStatus.Active;
        List<BillingEntityTaxRegistration> expectedTaxRegistrations =
        [
            new()
            {
                AppliesTo = "applies_to",
                Code = "code",
                Value = "value",
            },
        ];

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAddress, deserialized.Address);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(
            expectedDefaultPaymentGatewayConnectionID,
            deserialized.DefaultPaymentGatewayConnectionID
        );
        Assert.Equal(expectedExternalBillingEntityID, deserialized.ExternalBillingEntityID);
        Assert.Equal(expectedInvoiceSettings, deserialized.InvoiceSettings);
        Assert.Equal(expectedIsDefault, deserialized.IsDefault);
        Assert.Equal(expectedLegalName, deserialized.LegalName);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(
            expectedPaymentGatewayConnections.Count,
            deserialized.PaymentGatewayConnections.Count
        );
        for (int i = 0; i < expectedPaymentGatewayConnections.Count; i++)
        {
            Assert.Equal(
                expectedPaymentGatewayConnections[i],
                deserialized.PaymentGatewayConnections[i]
            );
        }
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedTaxRegistrations.Count, deserialized.TaxRegistrations.Count);
        for (int i = 0; i < expectedTaxRegistrations.Count; i++)
        {
            Assert.Equal(expectedTaxRegistrations[i], deserialized.TaxRegistrations[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BillingEntity
        {
            ID = "id",
            Address = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
            ExternalBillingEntityID = "external_billing_entity_id",
            InvoiceSettings = new()
            {
                AutoCollection = true,
                AutomaticTaxEnabled = true,
                EmailDelivery = true,
                ManualIssuance = true,
                Memo = "memo",
                NetTerms = 0,
            },
            IsDefault = true,
            LegalName = "legal_name",
            Name = "name",
            PaymentGatewayConnections =
            [
                new()
                {
                    IsDefault = true,
                    PaymentGatewayConnectionID = "payment_gateway_connection_id",
                    PaymentProviderType =
                        BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
                },
            ],
            Status = BillingEntityStatus.Active,
            TaxRegistrations =
            [
                new()
                {
                    AppliesTo = "applies_to",
                    Code = "code",
                    Value = "value",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BillingEntity
        {
            ID = "id",
            Address = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
            ExternalBillingEntityID = "external_billing_entity_id",
            InvoiceSettings = new()
            {
                AutoCollection = true,
                AutomaticTaxEnabled = true,
                EmailDelivery = true,
                ManualIssuance = true,
                Memo = "memo",
                NetTerms = 0,
            },
            IsDefault = true,
            LegalName = "legal_name",
            Name = "name",
            PaymentGatewayConnections =
            [
                new()
                {
                    IsDefault = true,
                    PaymentGatewayConnectionID = "payment_gateway_connection_id",
                    PaymentProviderType =
                        BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
                },
            ],
            Status = BillingEntityStatus.Active,
            TaxRegistrations =
            [
                new()
                {
                    AppliesTo = "applies_to",
                    Code = "code",
                    Value = "value",
                },
            ],
        };

        BillingEntity copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BillingEntityInvoiceSettingsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BillingEntityInvoiceSettings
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
        var model = new BillingEntityInvoiceSettings
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingEntityInvoiceSettings>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BillingEntityInvoiceSettings
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingEntityInvoiceSettings>(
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
        var model = new BillingEntityInvoiceSettings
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
    public void CopyConstructor_Works()
    {
        var model = new BillingEntityInvoiceSettings
        {
            AutoCollection = true,
            AutomaticTaxEnabled = true,
            EmailDelivery = true,
            ManualIssuance = true,
            Memo = "memo",
            NetTerms = 0,
        };

        BillingEntityInvoiceSettings copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BillingEntityPaymentGatewayConnectionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BillingEntityPaymentGatewayConnection
        {
            IsDefault = true,
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            PaymentProviderType = BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
        };

        bool expectedIsDefault = true;
        string expectedPaymentGatewayConnectionID = "payment_gateway_connection_id";
        ApiEnum<
            string,
            BillingEntityPaymentGatewayConnectionPaymentProviderType
        > expectedPaymentProviderType =
            BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe;

        Assert.Equal(expectedIsDefault, model.IsDefault);
        Assert.Equal(expectedPaymentGatewayConnectionID, model.PaymentGatewayConnectionID);
        Assert.Equal(expectedPaymentProviderType, model.PaymentProviderType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BillingEntityPaymentGatewayConnection
        {
            IsDefault = true,
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            PaymentProviderType = BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingEntityPaymentGatewayConnection>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BillingEntityPaymentGatewayConnection
        {
            IsDefault = true,
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            PaymentProviderType = BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingEntityPaymentGatewayConnection>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedIsDefault = true;
        string expectedPaymentGatewayConnectionID = "payment_gateway_connection_id";
        ApiEnum<
            string,
            BillingEntityPaymentGatewayConnectionPaymentProviderType
        > expectedPaymentProviderType =
            BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe;

        Assert.Equal(expectedIsDefault, deserialized.IsDefault);
        Assert.Equal(expectedPaymentGatewayConnectionID, deserialized.PaymentGatewayConnectionID);
        Assert.Equal(expectedPaymentProviderType, deserialized.PaymentProviderType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BillingEntityPaymentGatewayConnection
        {
            IsDefault = true,
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            PaymentProviderType = BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BillingEntityPaymentGatewayConnection
        {
            IsDefault = true,
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            PaymentProviderType = BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
        };

        BillingEntityPaymentGatewayConnection copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BillingEntityPaymentGatewayConnectionPaymentProviderTypeTest : TestBase
{
    [Theory]
    [InlineData(BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe)]
    [InlineData(BillingEntityPaymentGatewayConnectionPaymentProviderType.Adyen)]
    public void Validation_Works(BillingEntityPaymentGatewayConnectionPaymentProviderType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillingEntityPaymentGatewayConnectionPaymentProviderType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BillingEntityPaymentGatewayConnectionPaymentProviderType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe)]
    [InlineData(BillingEntityPaymentGatewayConnectionPaymentProviderType.Adyen)]
    public void SerializationRoundtrip_Works(
        BillingEntityPaymentGatewayConnectionPaymentProviderType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillingEntityPaymentGatewayConnectionPaymentProviderType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BillingEntityPaymentGatewayConnectionPaymentProviderType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, BillingEntityPaymentGatewayConnectionPaymentProviderType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, BillingEntityPaymentGatewayConnectionPaymentProviderType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class BillingEntityStatusTest : TestBase
{
    [Theory]
    [InlineData(BillingEntityStatus.Active)]
    [InlineData(BillingEntityStatus.Archived)]
    public void Validation_Works(BillingEntityStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillingEntityStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BillingEntityStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BillingEntityStatus.Active)]
    [InlineData(BillingEntityStatus.Archived)]
    public void SerializationRoundtrip_Works(BillingEntityStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillingEntityStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BillingEntityStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BillingEntityStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BillingEntityStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class BillingEntityTaxRegistrationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BillingEntityTaxRegistration
        {
            AppliesTo = "applies_to",
            Code = "code",
            Value = "value",
        };

        string expectedAppliesTo = "applies_to";
        string expectedCode = "code";
        string expectedValue = "value";

        Assert.Equal(expectedAppliesTo, model.AppliesTo);
        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedValue, model.Value);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BillingEntityTaxRegistration
        {
            AppliesTo = "applies_to",
            Code = "code",
            Value = "value",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingEntityTaxRegistration>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BillingEntityTaxRegistration
        {
            AppliesTo = "applies_to",
            Code = "code",
            Value = "value",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingEntityTaxRegistration>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAppliesTo = "applies_to";
        string expectedCode = "code";
        string expectedValue = "value";

        Assert.Equal(expectedAppliesTo, deserialized.AppliesTo);
        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedValue, deserialized.Value);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BillingEntityTaxRegistration
        {
            AppliesTo = "applies_to",
            Code = "code",
            Value = "value",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BillingEntityTaxRegistration
        {
            AppliesTo = "applies_to",
            Code = "code",
            Value = "value",
        };

        BillingEntityTaxRegistration copied = new(model);

        Assert.Equal(model, copied);
    }
}
