using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Customers;

namespace Orb.Tests.Models.Customers;

public class CustomerUpdateByExternalIDParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CustomerUpdateByExternalIDParams
        {
            ID = "external_customer_id",
            AccountingSyncConfiguration = new()
            {
                AccountingProviders =
                [
                    new()
                    {
                        ExternalProviderID = "external_provider_id",
                        ProviderType = AccountingProviderConfigProviderType.Quickbooks,
                    },
                ],
                Excluded = true,
            },
            AdditionalEmails = ["string"],
            AutoCollection = true,
            AutoIssuance = true,
            BillingAddress = new()
            {
                Country = "x",
                City = "city",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            BillingEntityID = "billing_entity_id",
            Currency = "currency",
            DefaultPaymentMethodID = "default_payment_method_id",
            Email = "dev@stainless.com",
            EmailDelivery = true,
            ExternalCustomerID = "external_customer_id",
            Hierarchy = new()
            {
                ChildCustomerIds = ["string"],
                ParentCustomerID = "parent_customer_id",
            },
            InvoicingProviderConfiguration = new()
            {
                InvoicingProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                        CustomFields = [new() { Name = "x", Value = "x" }],
                        Footer = "x",
                        PaymentMethodTypes = ["string"],
                        RenderingTemplate = "x",
                    },
                ],
            },
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Name = "name",
            PaymentConfiguration = new()
            {
                PaymentProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
                        DefaultSharedPaymentToken = "default_shared_payment_token",
                        ExcludedPaymentMethodTypes = ["string"],
                    },
                ],
            },
            PaymentProvider = CustomerUpdateByExternalIDParamsPaymentProvider.Quickbooks,
            PaymentProviderID = "payment_provider_id",
            ReportingConfiguration = new(true),
            ShippingAddress = new()
            {
                Country = "x",
                City = "city",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            TaxConfiguration = new NewAvalaraTaxConfiguration()
            {
                TaxExempt = true,
                TaxProvider = TaxProvider.Avalara,
                AutomaticTaxEnabled = true,
                TaxExemptionCode = "tax_exemption_code",
            },
            TaxID = new()
            {
                Country = Country.Ad,
                Type = CustomerTaxIDType.AdNrt,
                Value = "value",
            },
            TaxIds =
            [
                new()
                {
                    Country = Country.Ad,
                    Type = CustomerTaxIDType.AdNrt,
                    Value = "value",
                },
            ],
        };

        string expectedID = "external_customer_id";
        NewAccountingSyncConfiguration expectedAccountingSyncConfiguration = new()
        {
            AccountingProviders =
            [
                new()
                {
                    ExternalProviderID = "external_provider_id",
                    ProviderType = AccountingProviderConfigProviderType.Quickbooks,
                },
            ],
            Excluded = true,
        };
        List<string> expectedAdditionalEmails = ["string"];
        bool expectedAutoCollection = true;
        bool expectedAutoIssuance = true;
        AddressInput expectedBillingAddress = new()
        {
            Country = "x",
            City = "city",
            Line1 = "line1",
            Line2 = "line2",
            PostalCode = "postal_code",
            State = "state",
        };
        string expectedBillingEntityID = "billing_entity_id";
        string expectedCurrency = "currency";
        string expectedDefaultPaymentMethodID = "default_payment_method_id";
        string expectedEmail = "dev@stainless.com";
        bool expectedEmailDelivery = true;
        string expectedExternalCustomerID = "external_customer_id";
        CustomerHierarchyConfig expectedHierarchy = new()
        {
            ChildCustomerIds = ["string"],
            ParentCustomerID = "parent_customer_id",
        };
        CustomerUpdateByExternalIDParamsInvoicingProviderConfiguration expectedInvoicingProviderConfiguration =
            new()
            {
                InvoicingProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                        CustomFields = [new() { Name = "x", Value = "x" }],
                        Footer = "x",
                        PaymentMethodTypes = ["string"],
                        RenderingTemplate = "x",
                    },
                ],
            };
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "name";
        CustomerUpdateByExternalIDParamsPaymentConfiguration expectedPaymentConfiguration = new()
        {
            PaymentProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
                    DefaultSharedPaymentToken = "default_shared_payment_token",
                    ExcludedPaymentMethodTypes = ["string"],
                },
            ],
        };
        ApiEnum<string, CustomerUpdateByExternalIDParamsPaymentProvider> expectedPaymentProvider =
            CustomerUpdateByExternalIDParamsPaymentProvider.Quickbooks;
        string expectedPaymentProviderID = "payment_provider_id";
        NewReportingConfiguration expectedReportingConfiguration = new(true);
        AddressInput expectedShippingAddress = new()
        {
            Country = "x",
            City = "city",
            Line1 = "line1",
            Line2 = "line2",
            PostalCode = "postal_code",
            State = "state",
        };
        CustomerUpdateByExternalIDParamsTaxConfiguration expectedTaxConfiguration =
            new NewAvalaraTaxConfiguration()
            {
                TaxExempt = true,
                TaxProvider = TaxProvider.Avalara,
                AutomaticTaxEnabled = true,
                TaxExemptionCode = "tax_exemption_code",
            };
        CustomerTaxID expectedTaxID = new()
        {
            Country = Country.Ad,
            Type = CustomerTaxIDType.AdNrt,
            Value = "value",
        };
        List<CustomerTaxID> expectedTaxIds =
        [
            new()
            {
                Country = Country.Ad,
                Type = CustomerTaxIDType.AdNrt,
                Value = "value",
            },
        ];

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedAccountingSyncConfiguration, parameters.AccountingSyncConfiguration);
        Assert.NotNull(parameters.AdditionalEmails);
        Assert.Equal(expectedAdditionalEmails.Count, parameters.AdditionalEmails.Count);
        for (int i = 0; i < expectedAdditionalEmails.Count; i++)
        {
            Assert.Equal(expectedAdditionalEmails[i], parameters.AdditionalEmails[i]);
        }
        Assert.Equal(expectedAutoCollection, parameters.AutoCollection);
        Assert.Equal(expectedAutoIssuance, parameters.AutoIssuance);
        Assert.Equal(expectedBillingAddress, parameters.BillingAddress);
        Assert.Equal(expectedBillingEntityID, parameters.BillingEntityID);
        Assert.Equal(expectedCurrency, parameters.Currency);
        Assert.Equal(expectedDefaultPaymentMethodID, parameters.DefaultPaymentMethodID);
        Assert.Equal(expectedEmail, parameters.Email);
        Assert.Equal(expectedEmailDelivery, parameters.EmailDelivery);
        Assert.Equal(expectedExternalCustomerID, parameters.ExternalCustomerID);
        Assert.Equal(expectedHierarchy, parameters.Hierarchy);
        Assert.Equal(
            expectedInvoicingProviderConfiguration,
            parameters.InvoicingProviderConfiguration
        );
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedPaymentConfiguration, parameters.PaymentConfiguration);
        Assert.Equal(expectedPaymentProvider, parameters.PaymentProvider);
        Assert.Equal(expectedPaymentProviderID, parameters.PaymentProviderID);
        Assert.Equal(expectedReportingConfiguration, parameters.ReportingConfiguration);
        Assert.Equal(expectedShippingAddress, parameters.ShippingAddress);
        Assert.Equal(expectedTaxConfiguration, parameters.TaxConfiguration);
        Assert.Equal(expectedTaxID, parameters.TaxID);
        Assert.NotNull(parameters.TaxIds);
        Assert.Equal(expectedTaxIds.Count, parameters.TaxIds.Count);
        for (int i = 0; i < expectedTaxIds.Count; i++)
        {
            Assert.Equal(expectedTaxIds[i], parameters.TaxIds[i]);
        }
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new CustomerUpdateByExternalIDParams { ID = "external_customer_id" };

        Assert.Null(parameters.AccountingSyncConfiguration);
        Assert.False(parameters.RawBodyData.ContainsKey("accounting_sync_configuration"));
        Assert.Null(parameters.AdditionalEmails);
        Assert.False(parameters.RawBodyData.ContainsKey("additional_emails"));
        Assert.Null(parameters.AutoCollection);
        Assert.False(parameters.RawBodyData.ContainsKey("auto_collection"));
        Assert.Null(parameters.AutoIssuance);
        Assert.False(parameters.RawBodyData.ContainsKey("auto_issuance"));
        Assert.Null(parameters.BillingAddress);
        Assert.False(parameters.RawBodyData.ContainsKey("billing_address"));
        Assert.Null(parameters.BillingEntityID);
        Assert.False(parameters.RawBodyData.ContainsKey("billing_entity_id"));
        Assert.Null(parameters.Currency);
        Assert.False(parameters.RawBodyData.ContainsKey("currency"));
        Assert.Null(parameters.DefaultPaymentMethodID);
        Assert.False(parameters.RawBodyData.ContainsKey("default_payment_method_id"));
        Assert.Null(parameters.Email);
        Assert.False(parameters.RawBodyData.ContainsKey("email"));
        Assert.Null(parameters.EmailDelivery);
        Assert.False(parameters.RawBodyData.ContainsKey("email_delivery"));
        Assert.Null(parameters.ExternalCustomerID);
        Assert.False(parameters.RawBodyData.ContainsKey("external_customer_id"));
        Assert.Null(parameters.Hierarchy);
        Assert.False(parameters.RawBodyData.ContainsKey("hierarchy"));
        Assert.Null(parameters.InvoicingProviderConfiguration);
        Assert.False(parameters.RawBodyData.ContainsKey("invoicing_provider_configuration"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.PaymentConfiguration);
        Assert.False(parameters.RawBodyData.ContainsKey("payment_configuration"));
        Assert.Null(parameters.PaymentProvider);
        Assert.False(parameters.RawBodyData.ContainsKey("payment_provider"));
        Assert.Null(parameters.PaymentProviderID);
        Assert.False(parameters.RawBodyData.ContainsKey("payment_provider_id"));
        Assert.Null(parameters.ReportingConfiguration);
        Assert.False(parameters.RawBodyData.ContainsKey("reporting_configuration"));
        Assert.Null(parameters.ShippingAddress);
        Assert.False(parameters.RawBodyData.ContainsKey("shipping_address"));
        Assert.Null(parameters.TaxConfiguration);
        Assert.False(parameters.RawBodyData.ContainsKey("tax_configuration"));
        Assert.Null(parameters.TaxID);
        Assert.False(parameters.RawBodyData.ContainsKey("tax_id"));
        Assert.Null(parameters.TaxIds);
        Assert.False(parameters.RawBodyData.ContainsKey("tax_ids"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new CustomerUpdateByExternalIDParams
        {
            ID = "external_customer_id",

            AccountingSyncConfiguration = null,
            AdditionalEmails = null,
            AutoCollection = null,
            AutoIssuance = null,
            BillingAddress = null,
            BillingEntityID = null,
            Currency = null,
            DefaultPaymentMethodID = null,
            Email = null,
            EmailDelivery = null,
            ExternalCustomerID = null,
            Hierarchy = null,
            InvoicingProviderConfiguration = null,
            Metadata = null,
            Name = null,
            PaymentConfiguration = null,
            PaymentProvider = null,
            PaymentProviderID = null,
            ReportingConfiguration = null,
            ShippingAddress = null,
            TaxConfiguration = null,
            TaxID = null,
            TaxIds = null,
        };

        Assert.Null(parameters.AccountingSyncConfiguration);
        Assert.True(parameters.RawBodyData.ContainsKey("accounting_sync_configuration"));
        Assert.Null(parameters.AdditionalEmails);
        Assert.True(parameters.RawBodyData.ContainsKey("additional_emails"));
        Assert.Null(parameters.AutoCollection);
        Assert.True(parameters.RawBodyData.ContainsKey("auto_collection"));
        Assert.Null(parameters.AutoIssuance);
        Assert.True(parameters.RawBodyData.ContainsKey("auto_issuance"));
        Assert.Null(parameters.BillingAddress);
        Assert.True(parameters.RawBodyData.ContainsKey("billing_address"));
        Assert.Null(parameters.BillingEntityID);
        Assert.True(parameters.RawBodyData.ContainsKey("billing_entity_id"));
        Assert.Null(parameters.Currency);
        Assert.True(parameters.RawBodyData.ContainsKey("currency"));
        Assert.Null(parameters.DefaultPaymentMethodID);
        Assert.True(parameters.RawBodyData.ContainsKey("default_payment_method_id"));
        Assert.Null(parameters.Email);
        Assert.True(parameters.RawBodyData.ContainsKey("email"));
        Assert.Null(parameters.EmailDelivery);
        Assert.True(parameters.RawBodyData.ContainsKey("email_delivery"));
        Assert.Null(parameters.ExternalCustomerID);
        Assert.True(parameters.RawBodyData.ContainsKey("external_customer_id"));
        Assert.Null(parameters.Hierarchy);
        Assert.True(parameters.RawBodyData.ContainsKey("hierarchy"));
        Assert.Null(parameters.InvoicingProviderConfiguration);
        Assert.True(parameters.RawBodyData.ContainsKey("invoicing_provider_configuration"));
        Assert.Null(parameters.Metadata);
        Assert.True(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.PaymentConfiguration);
        Assert.True(parameters.RawBodyData.ContainsKey("payment_configuration"));
        Assert.Null(parameters.PaymentProvider);
        Assert.True(parameters.RawBodyData.ContainsKey("payment_provider"));
        Assert.Null(parameters.PaymentProviderID);
        Assert.True(parameters.RawBodyData.ContainsKey("payment_provider_id"));
        Assert.Null(parameters.ReportingConfiguration);
        Assert.True(parameters.RawBodyData.ContainsKey("reporting_configuration"));
        Assert.Null(parameters.ShippingAddress);
        Assert.True(parameters.RawBodyData.ContainsKey("shipping_address"));
        Assert.Null(parameters.TaxConfiguration);
        Assert.True(parameters.RawBodyData.ContainsKey("tax_configuration"));
        Assert.Null(parameters.TaxID);
        Assert.True(parameters.RawBodyData.ContainsKey("tax_id"));
        Assert.Null(parameters.TaxIds);
        Assert.True(parameters.RawBodyData.ContainsKey("tax_ids"));
    }

    [Fact]
    public void Url_Works()
    {
        CustomerUpdateByExternalIDParams parameters = new() { ID = "external_customer_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/customers/external_customer_id/external_customer_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CustomerUpdateByExternalIDParams
        {
            ID = "external_customer_id",
            AccountingSyncConfiguration = new()
            {
                AccountingProviders =
                [
                    new()
                    {
                        ExternalProviderID = "external_provider_id",
                        ProviderType = AccountingProviderConfigProviderType.Quickbooks,
                    },
                ],
                Excluded = true,
            },
            AdditionalEmails = ["string"],
            AutoCollection = true,
            AutoIssuance = true,
            BillingAddress = new()
            {
                Country = "x",
                City = "city",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            BillingEntityID = "billing_entity_id",
            Currency = "currency",
            DefaultPaymentMethodID = "default_payment_method_id",
            Email = "dev@stainless.com",
            EmailDelivery = true,
            ExternalCustomerID = "external_customer_id",
            Hierarchy = new()
            {
                ChildCustomerIds = ["string"],
                ParentCustomerID = "parent_customer_id",
            },
            InvoicingProviderConfiguration = new()
            {
                InvoicingProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                        CustomFields = [new() { Name = "x", Value = "x" }],
                        Footer = "x",
                        PaymentMethodTypes = ["string"],
                        RenderingTemplate = "x",
                    },
                ],
            },
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            Name = "name",
            PaymentConfiguration = new()
            {
                PaymentProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
                        DefaultSharedPaymentToken = "default_shared_payment_token",
                        ExcludedPaymentMethodTypes = ["string"],
                    },
                ],
            },
            PaymentProvider = CustomerUpdateByExternalIDParamsPaymentProvider.Quickbooks,
            PaymentProviderID = "payment_provider_id",
            ReportingConfiguration = new(true),
            ShippingAddress = new()
            {
                Country = "x",
                City = "city",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            TaxConfiguration = new NewAvalaraTaxConfiguration()
            {
                TaxExempt = true,
                TaxProvider = TaxProvider.Avalara,
                AutomaticTaxEnabled = true,
                TaxExemptionCode = "tax_exemption_code",
            },
            TaxID = new()
            {
                Country = Country.Ad,
                Type = CustomerTaxIDType.AdNrt,
                Value = "value",
            },
            TaxIds =
            [
                new()
                {
                    Country = Country.Ad,
                    Type = CustomerTaxIDType.AdNrt,
                    Value = "value",
                },
            ],
        };

        CustomerUpdateByExternalIDParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsInvoicingProviderConfiguration
        {
            InvoicingProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                    CustomFields = [new() { Name = "x", Value = "x" }],
                    Footer = "x",
                    PaymentMethodTypes = ["string"],
                    RenderingTemplate = "x",
                },
            ],
        };

        List<CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider> expectedInvoicingProviders =
        [
            new()
            {
                ProviderType =
                    CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                CustomFields = [new() { Name = "x", Value = "x" }],
                Footer = "x",
                PaymentMethodTypes = ["string"],
                RenderingTemplate = "x",
            },
        ];

        Assert.NotNull(model.InvoicingProviders);
        Assert.Equal(expectedInvoicingProviders.Count, model.InvoicingProviders.Count);
        for (int i = 0; i < expectedInvoicingProviders.Count; i++)
        {
            Assert.Equal(expectedInvoicingProviders[i], model.InvoicingProviders[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsInvoicingProviderConfiguration
        {
            InvoicingProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                    CustomFields = [new() { Name = "x", Value = "x" }],
                    Footer = "x",
                    PaymentMethodTypes = ["string"],
                    RenderingTemplate = "x",
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsInvoicingProviderConfiguration>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsInvoicingProviderConfiguration
        {
            InvoicingProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                    CustomFields = [new() { Name = "x", Value = "x" }],
                    Footer = "x",
                    PaymentMethodTypes = ["string"],
                    RenderingTemplate = "x",
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsInvoicingProviderConfiguration>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider> expectedInvoicingProviders =
        [
            new()
            {
                ProviderType =
                    CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                CustomFields = [new() { Name = "x", Value = "x" }],
                Footer = "x",
                PaymentMethodTypes = ["string"],
                RenderingTemplate = "x",
            },
        ];

        Assert.NotNull(deserialized.InvoicingProviders);
        Assert.Equal(expectedInvoicingProviders.Count, deserialized.InvoicingProviders.Count);
        for (int i = 0; i < expectedInvoicingProviders.Count; i++)
        {
            Assert.Equal(expectedInvoicingProviders[i], deserialized.InvoicingProviders[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsInvoicingProviderConfiguration
        {
            InvoicingProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                    CustomFields = [new() { Name = "x", Value = "x" }],
                    Footer = "x",
                    PaymentMethodTypes = ["string"],
                    RenderingTemplate = "x",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsInvoicingProviderConfiguration { };

        Assert.Null(model.InvoicingProviders);
        Assert.False(model.RawData.ContainsKey("invoicing_providers"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsInvoicingProviderConfiguration { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsInvoicingProviderConfiguration
        {
            // Null should be interpreted as omitted for these properties
            InvoicingProviders = null,
        };

        Assert.Null(model.InvoicingProviders);
        Assert.False(model.RawData.ContainsKey("invoicing_providers"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsInvoicingProviderConfiguration
        {
            // Null should be interpreted as omitted for these properties
            InvoicingProviders = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsInvoicingProviderConfiguration
        {
            InvoicingProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                    CustomFields = [new() { Name = "x", Value = "x" }],
                    Footer = "x",
                    PaymentMethodTypes = ["string"],
                    RenderingTemplate = "x",
                },
            ],
        };

        CustomerUpdateByExternalIDParamsInvoicingProviderConfiguration copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider
            {
                ProviderType =
                    CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                CustomFields = [new() { Name = "x", Value = "x" }],
                Footer = "x",
                PaymentMethodTypes = ["string"],
                RenderingTemplate = "x",
            };

        ApiEnum<
            string,
            CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType
        > expectedProviderType =
            CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe;
        List<CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderCustomField> expectedCustomFields =
        [
            new() { Name = "x", Value = "x" },
        ];
        string expectedFooter = "x";
        List<string> expectedPaymentMethodTypes = ["string"];
        string expectedRenderingTemplate = "x";

        Assert.Equal(expectedProviderType, model.ProviderType);
        Assert.NotNull(model.CustomFields);
        Assert.Equal(expectedCustomFields.Count, model.CustomFields.Count);
        for (int i = 0; i < expectedCustomFields.Count; i++)
        {
            Assert.Equal(expectedCustomFields[i], model.CustomFields[i]);
        }
        Assert.Equal(expectedFooter, model.Footer);
        Assert.NotNull(model.PaymentMethodTypes);
        Assert.Equal(expectedPaymentMethodTypes.Count, model.PaymentMethodTypes.Count);
        for (int i = 0; i < expectedPaymentMethodTypes.Count; i++)
        {
            Assert.Equal(expectedPaymentMethodTypes[i], model.PaymentMethodTypes[i]);
        }
        Assert.Equal(expectedRenderingTemplate, model.RenderingTemplate);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider
            {
                ProviderType =
                    CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                CustomFields = [new() { Name = "x", Value = "x" }],
                Footer = "x",
                PaymentMethodTypes = ["string"],
                RenderingTemplate = "x",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider
            {
                ProviderType =
                    CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                CustomFields = [new() { Name = "x", Value = "x" }],
                Footer = "x",
                PaymentMethodTypes = ["string"],
                RenderingTemplate = "x",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType
        > expectedProviderType =
            CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe;
        List<CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderCustomField> expectedCustomFields =
        [
            new() { Name = "x", Value = "x" },
        ];
        string expectedFooter = "x";
        List<string> expectedPaymentMethodTypes = ["string"];
        string expectedRenderingTemplate = "x";

        Assert.Equal(expectedProviderType, deserialized.ProviderType);
        Assert.NotNull(deserialized.CustomFields);
        Assert.Equal(expectedCustomFields.Count, deserialized.CustomFields.Count);
        for (int i = 0; i < expectedCustomFields.Count; i++)
        {
            Assert.Equal(expectedCustomFields[i], deserialized.CustomFields[i]);
        }
        Assert.Equal(expectedFooter, deserialized.Footer);
        Assert.NotNull(deserialized.PaymentMethodTypes);
        Assert.Equal(expectedPaymentMethodTypes.Count, deserialized.PaymentMethodTypes.Count);
        for (int i = 0; i < expectedPaymentMethodTypes.Count; i++)
        {
            Assert.Equal(expectedPaymentMethodTypes[i], deserialized.PaymentMethodTypes[i]);
        }
        Assert.Equal(expectedRenderingTemplate, deserialized.RenderingTemplate);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider
            {
                ProviderType =
                    CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                CustomFields = [new() { Name = "x", Value = "x" }],
                Footer = "x",
                PaymentMethodTypes = ["string"],
                RenderingTemplate = "x",
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider
            {
                ProviderType =
                    CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
            };

        Assert.Null(model.CustomFields);
        Assert.False(model.RawData.ContainsKey("custom_fields"));
        Assert.Null(model.Footer);
        Assert.False(model.RawData.ContainsKey("footer"));
        Assert.Null(model.PaymentMethodTypes);
        Assert.False(model.RawData.ContainsKey("payment_method_types"));
        Assert.Null(model.RenderingTemplate);
        Assert.False(model.RawData.ContainsKey("rendering_template"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider
            {
                ProviderType =
                    CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider
            {
                ProviderType =
                    CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,

                CustomFields = null,
                Footer = null,
                PaymentMethodTypes = null,
                RenderingTemplate = null,
            };

        Assert.Null(model.CustomFields);
        Assert.True(model.RawData.ContainsKey("custom_fields"));
        Assert.Null(model.Footer);
        Assert.True(model.RawData.ContainsKey("footer"));
        Assert.Null(model.PaymentMethodTypes);
        Assert.True(model.RawData.ContainsKey("payment_method_types"));
        Assert.Null(model.RenderingTemplate);
        Assert.True(model.RawData.ContainsKey("rendering_template"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider
            {
                ProviderType =
                    CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,

                CustomFields = null,
                Footer = null,
                PaymentMethodTypes = null,
                RenderingTemplate = null,
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider
            {
                ProviderType =
                    CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                CustomFields = [new() { Name = "x", Value = "x" }],
                Footer = "x",
                PaymentMethodTypes = ["string"],
                RenderingTemplate = "x",
            };

        CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProvider copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderTypeTest
    : TestBase
{
    [Theory]
    [InlineData(
        CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe
    )]
    public void Validation_Works(
        CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe
    )]
    public void SerializationRoundtrip_Works(
        CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType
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
                CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderCustomFieldTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderCustomField
            {
                Name = "x",
                Value = "x",
            };

        string expectedName = "x";
        string expectedValue = "x";

        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedValue, model.Value);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderCustomField
            {
                Name = "x",
                Value = "x",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderCustomField>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderCustomField
            {
                Name = "x",
                Value = "x",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderCustomField>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedName = "x";
        string expectedValue = "x";

        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedValue, deserialized.Value);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderCustomField
            {
                Name = "x",
                Value = "x",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderCustomField
            {
                Name = "x",
                Value = "x",
            };

        CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderCustomField copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerUpdateByExternalIDParamsPaymentConfigurationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfiguration
        {
            PaymentProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
                    DefaultSharedPaymentToken = "default_shared_payment_token",
                    ExcludedPaymentMethodTypes = ["string"],
                },
            ],
        };

        List<CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider> expectedPaymentProviders =
        [
            new()
            {
                ProviderType =
                    CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
                DefaultSharedPaymentToken = "default_shared_payment_token",
                ExcludedPaymentMethodTypes = ["string"],
            },
        ];

        Assert.NotNull(model.PaymentProviders);
        Assert.Equal(expectedPaymentProviders.Count, model.PaymentProviders.Count);
        for (int i = 0; i < expectedPaymentProviders.Count; i++)
        {
            Assert.Equal(expectedPaymentProviders[i], model.PaymentProviders[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfiguration
        {
            PaymentProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
                    DefaultSharedPaymentToken = "default_shared_payment_token",
                    ExcludedPaymentMethodTypes = ["string"],
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsPaymentConfiguration>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfiguration
        {
            PaymentProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
                    DefaultSharedPaymentToken = "default_shared_payment_token",
                    ExcludedPaymentMethodTypes = ["string"],
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsPaymentConfiguration>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider> expectedPaymentProviders =
        [
            new()
            {
                ProviderType =
                    CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
                DefaultSharedPaymentToken = "default_shared_payment_token",
                ExcludedPaymentMethodTypes = ["string"],
            },
        ];

        Assert.NotNull(deserialized.PaymentProviders);
        Assert.Equal(expectedPaymentProviders.Count, deserialized.PaymentProviders.Count);
        for (int i = 0; i < expectedPaymentProviders.Count; i++)
        {
            Assert.Equal(expectedPaymentProviders[i], deserialized.PaymentProviders[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfiguration
        {
            PaymentProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
                    DefaultSharedPaymentToken = "default_shared_payment_token",
                    ExcludedPaymentMethodTypes = ["string"],
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfiguration { };

        Assert.Null(model.PaymentProviders);
        Assert.False(model.RawData.ContainsKey("payment_providers"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfiguration { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfiguration
        {
            // Null should be interpreted as omitted for these properties
            PaymentProviders = null,
        };

        Assert.Null(model.PaymentProviders);
        Assert.False(model.RawData.ContainsKey("payment_providers"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfiguration
        {
            // Null should be interpreted as omitted for these properties
            PaymentProviders = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfiguration
        {
            PaymentProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
                    DefaultSharedPaymentToken = "default_shared_payment_token",
                    ExcludedPaymentMethodTypes = ["string"],
                },
            ],
        };

        CustomerUpdateByExternalIDParamsPaymentConfiguration copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider
        {
            ProviderType =
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
            ExcludedPaymentMethodTypes = ["string"],
        };

        ApiEnum<
            string,
            CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType
        > expectedProviderType =
            CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe;
        string expectedDefaultSharedPaymentToken = "default_shared_payment_token";
        List<string> expectedExcludedPaymentMethodTypes = ["string"];

        Assert.Equal(expectedProviderType, model.ProviderType);
        Assert.Equal(expectedDefaultSharedPaymentToken, model.DefaultSharedPaymentToken);
        Assert.NotNull(model.ExcludedPaymentMethodTypes);
        Assert.Equal(
            expectedExcludedPaymentMethodTypes.Count,
            model.ExcludedPaymentMethodTypes.Count
        );
        for (int i = 0; i < expectedExcludedPaymentMethodTypes.Count; i++)
        {
            Assert.Equal(
                expectedExcludedPaymentMethodTypes[i],
                model.ExcludedPaymentMethodTypes[i]
            );
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider
        {
            ProviderType =
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
            ExcludedPaymentMethodTypes = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider
        {
            ProviderType =
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
            ExcludedPaymentMethodTypes = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType
        > expectedProviderType =
            CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe;
        string expectedDefaultSharedPaymentToken = "default_shared_payment_token";
        List<string> expectedExcludedPaymentMethodTypes = ["string"];

        Assert.Equal(expectedProviderType, deserialized.ProviderType);
        Assert.Equal(expectedDefaultSharedPaymentToken, deserialized.DefaultSharedPaymentToken);
        Assert.NotNull(deserialized.ExcludedPaymentMethodTypes);
        Assert.Equal(
            expectedExcludedPaymentMethodTypes.Count,
            deserialized.ExcludedPaymentMethodTypes.Count
        );
        for (int i = 0; i < expectedExcludedPaymentMethodTypes.Count; i++)
        {
            Assert.Equal(
                expectedExcludedPaymentMethodTypes[i],
                deserialized.ExcludedPaymentMethodTypes[i]
            );
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider
        {
            ProviderType =
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
            ExcludedPaymentMethodTypes = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider
        {
            ProviderType =
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
        };

        Assert.Null(model.ExcludedPaymentMethodTypes);
        Assert.False(model.RawData.ContainsKey("excluded_payment_method_types"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider
        {
            ProviderType =
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider
        {
            ProviderType =
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",

            // Null should be interpreted as omitted for these properties
            ExcludedPaymentMethodTypes = null,
        };

        Assert.Null(model.ExcludedPaymentMethodTypes);
        Assert.False(model.RawData.ContainsKey("excluded_payment_method_types"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider
        {
            ProviderType =
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",

            // Null should be interpreted as omitted for these properties
            ExcludedPaymentMethodTypes = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider
        {
            ProviderType =
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            ExcludedPaymentMethodTypes = ["string"],
        };

        Assert.Null(model.DefaultSharedPaymentToken);
        Assert.False(model.RawData.ContainsKey("default_shared_payment_token"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider
        {
            ProviderType =
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            ExcludedPaymentMethodTypes = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider
        {
            ProviderType =
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            ExcludedPaymentMethodTypes = ["string"],

            DefaultSharedPaymentToken = null,
        };

        Assert.Null(model.DefaultSharedPaymentToken);
        Assert.True(model.RawData.ContainsKey("default_shared_payment_token"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider
        {
            ProviderType =
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            ExcludedPaymentMethodTypes = ["string"],

            DefaultSharedPaymentToken = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider
        {
            ProviderType =
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
            ExcludedPaymentMethodTypes = ["string"],
        };

        CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProvider copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderTypeTest
    : TestBase
{
    [Theory]
    [InlineData(
        CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe
    )]
    public void Validation_Works(
        CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType.Stripe
    )]
    public void SerializationRoundtrip_Works(
        CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType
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
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerUpdateByExternalIDParamsPaymentProviderTest : TestBase
{
    [Theory]
    [InlineData(CustomerUpdateByExternalIDParamsPaymentProvider.Quickbooks)]
    [InlineData(CustomerUpdateByExternalIDParamsPaymentProvider.BillCom)]
    [InlineData(CustomerUpdateByExternalIDParamsPaymentProvider.StripeCharge)]
    [InlineData(CustomerUpdateByExternalIDParamsPaymentProvider.StripeInvoice)]
    [InlineData(CustomerUpdateByExternalIDParamsPaymentProvider.Netsuite)]
    [InlineData(CustomerUpdateByExternalIDParamsPaymentProvider.Adyen)]
    public void Validation_Works(CustomerUpdateByExternalIDParamsPaymentProvider rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerUpdateByExternalIDParamsPaymentProvider> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerUpdateByExternalIDParamsPaymentProvider>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerUpdateByExternalIDParamsPaymentProvider.Quickbooks)]
    [InlineData(CustomerUpdateByExternalIDParamsPaymentProvider.BillCom)]
    [InlineData(CustomerUpdateByExternalIDParamsPaymentProvider.StripeCharge)]
    [InlineData(CustomerUpdateByExternalIDParamsPaymentProvider.StripeInvoice)]
    [InlineData(CustomerUpdateByExternalIDParamsPaymentProvider.Netsuite)]
    [InlineData(CustomerUpdateByExternalIDParamsPaymentProvider.Adyen)]
    public void SerializationRoundtrip_Works(
        CustomerUpdateByExternalIDParamsPaymentProvider rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerUpdateByExternalIDParamsPaymentProvider> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerUpdateByExternalIDParamsPaymentProvider>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerUpdateByExternalIDParamsPaymentProvider>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerUpdateByExternalIDParamsPaymentProvider>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerUpdateByExternalIDParamsTaxConfigurationTest : TestBase
{
    [Fact]
    public void NewAvalaraValidationWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value = new NewAvalaraTaxConfiguration()
        {
            TaxExempt = true,
            TaxProvider = TaxProvider.Avalara,
            AutomaticTaxEnabled = true,
            TaxExemptionCode = "tax_exemption_code",
        };
        value.Validate();
    }

    [Fact]
    public void NewTaxJarValidationWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value = new NewTaxJarConfiguration()
        {
            TaxExempt = true,
            TaxProvider = NewTaxJarConfigurationTaxProvider.Taxjar,
            AutomaticTaxEnabled = true,
        };
        value.Validate();
    }

    [Fact]
    public void NewSphereValidationWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value = new NewSphereConfiguration()
        {
            TaxExempt = true,
            TaxProvider = NewSphereConfigurationTaxProvider.Sphere,
            AutomaticTaxEnabled = true,
        };
        value.Validate();
    }

    [Fact]
    public void NumeralValidationWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value =
            new CustomerUpdateByExternalIDParamsTaxConfigurationNumeral()
            {
                TaxExempt = true,
                AutomaticTaxEnabled = true,
            };
        value.Validate();
    }

    [Fact]
    public void AnrokValidationWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value =
            new CustomerUpdateByExternalIDParamsTaxConfigurationAnrok()
            {
                TaxExempt = true,
                AutomaticTaxEnabled = true,
            };
        value.Validate();
    }

    [Fact]
    public void StripeValidationWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value =
            new CustomerUpdateByExternalIDParamsTaxConfigurationStripe()
            {
                TaxExempt = true,
                AutomaticTaxEnabled = true,
            };
        value.Validate();
    }

    [Fact]
    public void TaxwireValidationWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value =
            new CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire()
            {
                TaxExempt = true,
                AutomaticTaxEnabled = true,
            };
        value.Validate();
    }

    [Fact]
    public void NewAvalaraSerializationRoundtripWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value = new NewAvalaraTaxConfiguration()
        {
            TaxExempt = true,
            TaxProvider = TaxProvider.Avalara,
            AutomaticTaxEnabled = true,
            TaxExemptionCode = "tax_exemption_code",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfiguration>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewTaxJarSerializationRoundtripWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value = new NewTaxJarConfiguration()
        {
            TaxExempt = true,
            TaxProvider = NewTaxJarConfigurationTaxProvider.Taxjar,
            AutomaticTaxEnabled = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfiguration>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewSphereSerializationRoundtripWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value = new NewSphereConfiguration()
        {
            TaxExempt = true,
            TaxProvider = NewSphereConfigurationTaxProvider.Sphere,
            AutomaticTaxEnabled = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfiguration>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NumeralSerializationRoundtripWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value =
            new CustomerUpdateByExternalIDParamsTaxConfigurationNumeral()
            {
                TaxExempt = true,
                AutomaticTaxEnabled = true,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfiguration>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AnrokSerializationRoundtripWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value =
            new CustomerUpdateByExternalIDParamsTaxConfigurationAnrok()
            {
                TaxExempt = true,
                AutomaticTaxEnabled = true,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfiguration>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StripeSerializationRoundtripWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value =
            new CustomerUpdateByExternalIDParamsTaxConfigurationStripe()
            {
                TaxExempt = true,
                AutomaticTaxEnabled = true,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfiguration>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TaxwireSerializationRoundtripWorks()
    {
        CustomerUpdateByExternalIDParamsTaxConfiguration value =
            new CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire()
            {
                TaxExempt = true,
                AutomaticTaxEnabled = true,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfiguration>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class CustomerUpdateByExternalIDParamsTaxConfigurationNumeralTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationNumeral
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        bool expectedTaxExempt = true;
        JsonElement expectedTaxProvider = JsonSerializer.SerializeToElement("numeral");
        bool expectedAutomaticTaxEnabled = true;

        Assert.Equal(expectedTaxExempt, model.TaxExempt);
        Assert.True(JsonElement.DeepEquals(expectedTaxProvider, model.TaxProvider));
        Assert.Equal(expectedAutomaticTaxEnabled, model.AutomaticTaxEnabled);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationNumeral
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfigurationNumeral>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationNumeral
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfigurationNumeral>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        bool expectedTaxExempt = true;
        JsonElement expectedTaxProvider = JsonSerializer.SerializeToElement("numeral");
        bool expectedAutomaticTaxEnabled = true;

        Assert.Equal(expectedTaxExempt, deserialized.TaxExempt);
        Assert.True(JsonElement.DeepEquals(expectedTaxProvider, deserialized.TaxProvider));
        Assert.Equal(expectedAutomaticTaxEnabled, deserialized.AutomaticTaxEnabled);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationNumeral
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationNumeral
        {
            TaxExempt = true,
        };

        Assert.Null(model.AutomaticTaxEnabled);
        Assert.False(model.RawData.ContainsKey("automatic_tax_enabled"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationNumeral
        {
            TaxExempt = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationNumeral
        {
            TaxExempt = true,

            AutomaticTaxEnabled = null,
        };

        Assert.Null(model.AutomaticTaxEnabled);
        Assert.True(model.RawData.ContainsKey("automatic_tax_enabled"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationNumeral
        {
            TaxExempt = true,

            AutomaticTaxEnabled = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationNumeral
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        CustomerUpdateByExternalIDParamsTaxConfigurationNumeral copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerUpdateByExternalIDParamsTaxConfigurationAnrokTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationAnrok
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        bool expectedTaxExempt = true;
        JsonElement expectedTaxProvider = JsonSerializer.SerializeToElement("anrok");
        bool expectedAutomaticTaxEnabled = true;

        Assert.Equal(expectedTaxExempt, model.TaxExempt);
        Assert.True(JsonElement.DeepEquals(expectedTaxProvider, model.TaxProvider));
        Assert.Equal(expectedAutomaticTaxEnabled, model.AutomaticTaxEnabled);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationAnrok
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfigurationAnrok>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationAnrok
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfigurationAnrok>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        bool expectedTaxExempt = true;
        JsonElement expectedTaxProvider = JsonSerializer.SerializeToElement("anrok");
        bool expectedAutomaticTaxEnabled = true;

        Assert.Equal(expectedTaxExempt, deserialized.TaxExempt);
        Assert.True(JsonElement.DeepEquals(expectedTaxProvider, deserialized.TaxProvider));
        Assert.Equal(expectedAutomaticTaxEnabled, deserialized.AutomaticTaxEnabled);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationAnrok
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationAnrok { TaxExempt = true };

        Assert.Null(model.AutomaticTaxEnabled);
        Assert.False(model.RawData.ContainsKey("automatic_tax_enabled"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationAnrok { TaxExempt = true };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationAnrok
        {
            TaxExempt = true,

            AutomaticTaxEnabled = null,
        };

        Assert.Null(model.AutomaticTaxEnabled);
        Assert.True(model.RawData.ContainsKey("automatic_tax_enabled"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationAnrok
        {
            TaxExempt = true,

            AutomaticTaxEnabled = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationAnrok
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        CustomerUpdateByExternalIDParamsTaxConfigurationAnrok copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerUpdateByExternalIDParamsTaxConfigurationStripeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationStripe
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        bool expectedTaxExempt = true;
        JsonElement expectedTaxProvider = JsonSerializer.SerializeToElement("stripe");
        bool expectedAutomaticTaxEnabled = true;

        Assert.Equal(expectedTaxExempt, model.TaxExempt);
        Assert.True(JsonElement.DeepEquals(expectedTaxProvider, model.TaxProvider));
        Assert.Equal(expectedAutomaticTaxEnabled, model.AutomaticTaxEnabled);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationStripe
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfigurationStripe>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationStripe
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfigurationStripe>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        bool expectedTaxExempt = true;
        JsonElement expectedTaxProvider = JsonSerializer.SerializeToElement("stripe");
        bool expectedAutomaticTaxEnabled = true;

        Assert.Equal(expectedTaxExempt, deserialized.TaxExempt);
        Assert.True(JsonElement.DeepEquals(expectedTaxProvider, deserialized.TaxProvider));
        Assert.Equal(expectedAutomaticTaxEnabled, deserialized.AutomaticTaxEnabled);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationStripe
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationStripe { TaxExempt = true };

        Assert.Null(model.AutomaticTaxEnabled);
        Assert.False(model.RawData.ContainsKey("automatic_tax_enabled"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationStripe { TaxExempt = true };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationStripe
        {
            TaxExempt = true,

            AutomaticTaxEnabled = null,
        };

        Assert.Null(model.AutomaticTaxEnabled);
        Assert.True(model.RawData.ContainsKey("automatic_tax_enabled"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationStripe
        {
            TaxExempt = true,

            AutomaticTaxEnabled = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationStripe
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        CustomerUpdateByExternalIDParamsTaxConfigurationStripe copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerUpdateByExternalIDParamsTaxConfigurationTaxwireTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        bool expectedTaxExempt = true;
        JsonElement expectedTaxProvider = JsonSerializer.SerializeToElement("taxwire");
        bool expectedAutomaticTaxEnabled = true;

        Assert.Equal(expectedTaxExempt, model.TaxExempt);
        Assert.True(JsonElement.DeepEquals(expectedTaxProvider, model.TaxProvider));
        Assert.Equal(expectedAutomaticTaxEnabled, model.AutomaticTaxEnabled);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        bool expectedTaxExempt = true;
        JsonElement expectedTaxProvider = JsonSerializer.SerializeToElement("taxwire");
        bool expectedAutomaticTaxEnabled = true;

        Assert.Equal(expectedTaxExempt, deserialized.TaxExempt);
        Assert.True(JsonElement.DeepEquals(expectedTaxProvider, deserialized.TaxProvider));
        Assert.Equal(expectedAutomaticTaxEnabled, deserialized.AutomaticTaxEnabled);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire
        {
            TaxExempt = true,
        };

        Assert.Null(model.AutomaticTaxEnabled);
        Assert.False(model.RawData.ContainsKey("automatic_tax_enabled"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire
        {
            TaxExempt = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire
        {
            TaxExempt = true,

            AutomaticTaxEnabled = null,
        };

        Assert.Null(model.AutomaticTaxEnabled);
        Assert.True(model.RawData.ContainsKey("automatic_tax_enabled"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire
        {
            TaxExempt = true,

            AutomaticTaxEnabled = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire
        {
            TaxExempt = true,
            AutomaticTaxEnabled = true,
        };

        CustomerUpdateByExternalIDParamsTaxConfigurationTaxwire copied = new(model);

        Assert.Equal(model, copied);
    }
}
