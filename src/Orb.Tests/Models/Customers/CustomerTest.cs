using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Customers;

namespace Orb.Tests.Models.Customers;

public class CustomerTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Customer
        {
            ID = "id",
            AdditionalEmails = ["string"],
            AutoCollection = true,
            AutoIssuance = true,
            Balance = "balance",
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Email = "email",
            EmailDelivery = true,
            ExemptFromAutomatedTax = true,
            ExternalCustomerID = "external_customer_id",
            Hierarchy = new()
            {
                Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
                Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = CustomerPaymentProvider.Quickbooks,
            PaymentProviderID = "payment_provider_id",
            PortalUrl = "portal_url",
            ShippingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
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
            Timezone = "timezone",
            AccountingSyncConfiguration = new()
            {
                AccountingProviders =
                [
                    new()
                    {
                        ExternalProviderID = "external_provider_id",
                        ProviderType = AccountingProviderProviderType.Quickbooks,
                    },
                ],
                Excluded = true,
            },
            AutomaticTaxEnabled = true,
            BillingEntityID = "billing_entity_id",
            DefaultPaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType = PaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            InvoicingProviderConfiguration = new()
            {
                InvoicingProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                        CustomFields = [new() { Name = "x", Value = "x" }],
                        Footer = "x",
                        PaymentMethodTypes = ["string"],
                        RenderingTemplate = "x",
                    },
                ],
            },
            PaymentConfiguration = new()
            {
                PaymentProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                        DefaultSharedPaymentToken = "default_shared_payment_token",
                        ExcludedPaymentMethodTypes = ["string"],
                    },
                ],
            },
            ReportingConfiguration = new(true),
        };

        string expectedID = "id";
        List<string> expectedAdditionalEmails = ["string"];
        bool expectedAutoCollection = true;
        bool expectedAutoIssuance = true;
        string expectedBalance = "balance";
        Address expectedBillingAddress = new()
        {
            City = "city",
            Country = "country",
            Line1 = "line1",
            Line2 = "line2",
            PostalCode = "postal_code",
            State = "state",
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "currency";
        string expectedEmail = "email";
        bool expectedEmailDelivery = true;
        bool expectedExemptFromAutomatedTax = true;
        string expectedExternalCustomerID = "external_customer_id";
        Hierarchy expectedHierarchy = new()
        {
            Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
            Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
        };
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "name";
        ApiEnum<string, CustomerPaymentProvider> expectedPaymentProvider =
            CustomerPaymentProvider.Quickbooks;
        string expectedPaymentProviderID = "payment_provider_id";
        string expectedPortalUrl = "portal_url";
        Address expectedShippingAddress = new()
        {
            City = "city",
            Country = "country",
            Line1 = "line1",
            Line2 = "line2",
            PostalCode = "postal_code",
            State = "state",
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
        string expectedTimezone = "timezone";
        AccountingSyncConfiguration expectedAccountingSyncConfiguration = new()
        {
            AccountingProviders =
            [
                new()
                {
                    ExternalProviderID = "external_provider_id",
                    ProviderType = AccountingProviderProviderType.Quickbooks,
                },
            ],
            Excluded = true,
        };
        bool expectedAutomaticTaxEnabled = true;
        string expectedBillingEntityID = "billing_entity_id";
        DefaultPaymentMethod expectedDefaultPaymentMethod = new()
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };
        CustomerInvoicingProviderConfiguration expectedInvoicingProviderConfiguration = new()
        {
            InvoicingProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                    CustomFields = [new() { Name = "x", Value = "x" }],
                    Footer = "x",
                    PaymentMethodTypes = ["string"],
                    RenderingTemplate = "x",
                },
            ],
        };
        CustomerPaymentConfiguration expectedPaymentConfiguration = new()
        {
            PaymentProviders =
            [
                new()
                {
                    ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                    DefaultSharedPaymentToken = "default_shared_payment_token",
                    ExcludedPaymentMethodTypes = ["string"],
                },
            ],
        };
        ReportingConfiguration expectedReportingConfiguration = new(true);

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAdditionalEmails.Count, model.AdditionalEmails.Count);
        for (int i = 0; i < expectedAdditionalEmails.Count; i++)
        {
            Assert.Equal(expectedAdditionalEmails[i], model.AdditionalEmails[i]);
        }
        Assert.Equal(expectedAutoCollection, model.AutoCollection);
        Assert.Equal(expectedAutoIssuance, model.AutoIssuance);
        Assert.Equal(expectedBalance, model.Balance);
        Assert.Equal(expectedBillingAddress, model.BillingAddress);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedEmail, model.Email);
        Assert.Equal(expectedEmailDelivery, model.EmailDelivery);
        Assert.Equal(expectedExemptFromAutomatedTax, model.ExemptFromAutomatedTax);
        Assert.Equal(expectedExternalCustomerID, model.ExternalCustomerID);
        Assert.Equal(expectedHierarchy, model.Hierarchy);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPaymentProvider, model.PaymentProvider);
        Assert.Equal(expectedPaymentProviderID, model.PaymentProviderID);
        Assert.Equal(expectedPortalUrl, model.PortalUrl);
        Assert.Equal(expectedShippingAddress, model.ShippingAddress);
        Assert.Equal(expectedTaxID, model.TaxID);
        Assert.Equal(expectedTaxIds.Count, model.TaxIds.Count);
        for (int i = 0; i < expectedTaxIds.Count; i++)
        {
            Assert.Equal(expectedTaxIds[i], model.TaxIds[i]);
        }
        Assert.Equal(expectedTimezone, model.Timezone);
        Assert.Equal(expectedAccountingSyncConfiguration, model.AccountingSyncConfiguration);
        Assert.Equal(expectedAutomaticTaxEnabled, model.AutomaticTaxEnabled);
        Assert.Equal(expectedBillingEntityID, model.BillingEntityID);
        Assert.Equal(expectedDefaultPaymentMethod, model.DefaultPaymentMethod);
        Assert.Equal(expectedInvoicingProviderConfiguration, model.InvoicingProviderConfiguration);
        Assert.Equal(expectedPaymentConfiguration, model.PaymentConfiguration);
        Assert.Equal(expectedReportingConfiguration, model.ReportingConfiguration);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Customer
        {
            ID = "id",
            AdditionalEmails = ["string"],
            AutoCollection = true,
            AutoIssuance = true,
            Balance = "balance",
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Email = "email",
            EmailDelivery = true,
            ExemptFromAutomatedTax = true,
            ExternalCustomerID = "external_customer_id",
            Hierarchy = new()
            {
                Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
                Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = CustomerPaymentProvider.Quickbooks,
            PaymentProviderID = "payment_provider_id",
            PortalUrl = "portal_url",
            ShippingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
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
            Timezone = "timezone",
            AccountingSyncConfiguration = new()
            {
                AccountingProviders =
                [
                    new()
                    {
                        ExternalProviderID = "external_provider_id",
                        ProviderType = AccountingProviderProviderType.Quickbooks,
                    },
                ],
                Excluded = true,
            },
            AutomaticTaxEnabled = true,
            BillingEntityID = "billing_entity_id",
            DefaultPaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType = PaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            InvoicingProviderConfiguration = new()
            {
                InvoicingProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                        CustomFields = [new() { Name = "x", Value = "x" }],
                        Footer = "x",
                        PaymentMethodTypes = ["string"],
                        RenderingTemplate = "x",
                    },
                ],
            },
            PaymentConfiguration = new()
            {
                PaymentProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                        DefaultSharedPaymentToken = "default_shared_payment_token",
                        ExcludedPaymentMethodTypes = ["string"],
                    },
                ],
            },
            ReportingConfiguration = new(true),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Customer>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Customer
        {
            ID = "id",
            AdditionalEmails = ["string"],
            AutoCollection = true,
            AutoIssuance = true,
            Balance = "balance",
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Email = "email",
            EmailDelivery = true,
            ExemptFromAutomatedTax = true,
            ExternalCustomerID = "external_customer_id",
            Hierarchy = new()
            {
                Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
                Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = CustomerPaymentProvider.Quickbooks,
            PaymentProviderID = "payment_provider_id",
            PortalUrl = "portal_url",
            ShippingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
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
            Timezone = "timezone",
            AccountingSyncConfiguration = new()
            {
                AccountingProviders =
                [
                    new()
                    {
                        ExternalProviderID = "external_provider_id",
                        ProviderType = AccountingProviderProviderType.Quickbooks,
                    },
                ],
                Excluded = true,
            },
            AutomaticTaxEnabled = true,
            BillingEntityID = "billing_entity_id",
            DefaultPaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType = PaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            InvoicingProviderConfiguration = new()
            {
                InvoicingProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                        CustomFields = [new() { Name = "x", Value = "x" }],
                        Footer = "x",
                        PaymentMethodTypes = ["string"],
                        RenderingTemplate = "x",
                    },
                ],
            },
            PaymentConfiguration = new()
            {
                PaymentProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                        DefaultSharedPaymentToken = "default_shared_payment_token",
                        ExcludedPaymentMethodTypes = ["string"],
                    },
                ],
            },
            ReportingConfiguration = new(true),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Customer>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        List<string> expectedAdditionalEmails = ["string"];
        bool expectedAutoCollection = true;
        bool expectedAutoIssuance = true;
        string expectedBalance = "balance";
        Address expectedBillingAddress = new()
        {
            City = "city",
            Country = "country",
            Line1 = "line1",
            Line2 = "line2",
            PostalCode = "postal_code",
            State = "state",
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "currency";
        string expectedEmail = "email";
        bool expectedEmailDelivery = true;
        bool expectedExemptFromAutomatedTax = true;
        string expectedExternalCustomerID = "external_customer_id";
        Hierarchy expectedHierarchy = new()
        {
            Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
            Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
        };
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "name";
        ApiEnum<string, CustomerPaymentProvider> expectedPaymentProvider =
            CustomerPaymentProvider.Quickbooks;
        string expectedPaymentProviderID = "payment_provider_id";
        string expectedPortalUrl = "portal_url";
        Address expectedShippingAddress = new()
        {
            City = "city",
            Country = "country",
            Line1 = "line1",
            Line2 = "line2",
            PostalCode = "postal_code",
            State = "state",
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
        string expectedTimezone = "timezone";
        AccountingSyncConfiguration expectedAccountingSyncConfiguration = new()
        {
            AccountingProviders =
            [
                new()
                {
                    ExternalProviderID = "external_provider_id",
                    ProviderType = AccountingProviderProviderType.Quickbooks,
                },
            ],
            Excluded = true,
        };
        bool expectedAutomaticTaxEnabled = true;
        string expectedBillingEntityID = "billing_entity_id";
        DefaultPaymentMethod expectedDefaultPaymentMethod = new()
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };
        CustomerInvoicingProviderConfiguration expectedInvoicingProviderConfiguration = new()
        {
            InvoicingProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                    CustomFields = [new() { Name = "x", Value = "x" }],
                    Footer = "x",
                    PaymentMethodTypes = ["string"],
                    RenderingTemplate = "x",
                },
            ],
        };
        CustomerPaymentConfiguration expectedPaymentConfiguration = new()
        {
            PaymentProviders =
            [
                new()
                {
                    ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                    DefaultSharedPaymentToken = "default_shared_payment_token",
                    ExcludedPaymentMethodTypes = ["string"],
                },
            ],
        };
        ReportingConfiguration expectedReportingConfiguration = new(true);

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAdditionalEmails.Count, deserialized.AdditionalEmails.Count);
        for (int i = 0; i < expectedAdditionalEmails.Count; i++)
        {
            Assert.Equal(expectedAdditionalEmails[i], deserialized.AdditionalEmails[i]);
        }
        Assert.Equal(expectedAutoCollection, deserialized.AutoCollection);
        Assert.Equal(expectedAutoIssuance, deserialized.AutoIssuance);
        Assert.Equal(expectedBalance, deserialized.Balance);
        Assert.Equal(expectedBillingAddress, deserialized.BillingAddress);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedEmail, deserialized.Email);
        Assert.Equal(expectedEmailDelivery, deserialized.EmailDelivery);
        Assert.Equal(expectedExemptFromAutomatedTax, deserialized.ExemptFromAutomatedTax);
        Assert.Equal(expectedExternalCustomerID, deserialized.ExternalCustomerID);
        Assert.Equal(expectedHierarchy, deserialized.Hierarchy);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPaymentProvider, deserialized.PaymentProvider);
        Assert.Equal(expectedPaymentProviderID, deserialized.PaymentProviderID);
        Assert.Equal(expectedPortalUrl, deserialized.PortalUrl);
        Assert.Equal(expectedShippingAddress, deserialized.ShippingAddress);
        Assert.Equal(expectedTaxID, deserialized.TaxID);
        Assert.Equal(expectedTaxIds.Count, deserialized.TaxIds.Count);
        for (int i = 0; i < expectedTaxIds.Count; i++)
        {
            Assert.Equal(expectedTaxIds[i], deserialized.TaxIds[i]);
        }
        Assert.Equal(expectedTimezone, deserialized.Timezone);
        Assert.Equal(expectedAccountingSyncConfiguration, deserialized.AccountingSyncConfiguration);
        Assert.Equal(expectedAutomaticTaxEnabled, deserialized.AutomaticTaxEnabled);
        Assert.Equal(expectedBillingEntityID, deserialized.BillingEntityID);
        Assert.Equal(expectedDefaultPaymentMethod, deserialized.DefaultPaymentMethod);
        Assert.Equal(
            expectedInvoicingProviderConfiguration,
            deserialized.InvoicingProviderConfiguration
        );
        Assert.Equal(expectedPaymentConfiguration, deserialized.PaymentConfiguration);
        Assert.Equal(expectedReportingConfiguration, deserialized.ReportingConfiguration);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Customer
        {
            ID = "id",
            AdditionalEmails = ["string"],
            AutoCollection = true,
            AutoIssuance = true,
            Balance = "balance",
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Email = "email",
            EmailDelivery = true,
            ExemptFromAutomatedTax = true,
            ExternalCustomerID = "external_customer_id",
            Hierarchy = new()
            {
                Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
                Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = CustomerPaymentProvider.Quickbooks,
            PaymentProviderID = "payment_provider_id",
            PortalUrl = "portal_url",
            ShippingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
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
            Timezone = "timezone",
            AccountingSyncConfiguration = new()
            {
                AccountingProviders =
                [
                    new()
                    {
                        ExternalProviderID = "external_provider_id",
                        ProviderType = AccountingProviderProviderType.Quickbooks,
                    },
                ],
                Excluded = true,
            },
            AutomaticTaxEnabled = true,
            BillingEntityID = "billing_entity_id",
            DefaultPaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType = PaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            InvoicingProviderConfiguration = new()
            {
                InvoicingProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                        CustomFields = [new() { Name = "x", Value = "x" }],
                        Footer = "x",
                        PaymentMethodTypes = ["string"],
                        RenderingTemplate = "x",
                    },
                ],
            },
            PaymentConfiguration = new()
            {
                PaymentProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                        DefaultSharedPaymentToken = "default_shared_payment_token",
                        ExcludedPaymentMethodTypes = ["string"],
                    },
                ],
            },
            ReportingConfiguration = new(true),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Customer
        {
            ID = "id",
            AdditionalEmails = ["string"],
            AutoCollection = true,
            AutoIssuance = true,
            Balance = "balance",
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Email = "email",
            EmailDelivery = true,
            ExemptFromAutomatedTax = true,
            ExternalCustomerID = "external_customer_id",
            Hierarchy = new()
            {
                Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
                Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = CustomerPaymentProvider.Quickbooks,
            PaymentProviderID = "payment_provider_id",
            PortalUrl = "portal_url",
            ShippingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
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
            Timezone = "timezone",
        };

        Assert.Null(model.AccountingSyncConfiguration);
        Assert.False(model.RawData.ContainsKey("accounting_sync_configuration"));
        Assert.Null(model.AutomaticTaxEnabled);
        Assert.False(model.RawData.ContainsKey("automatic_tax_enabled"));
        Assert.Null(model.BillingEntityID);
        Assert.False(model.RawData.ContainsKey("billing_entity_id"));
        Assert.Null(model.DefaultPaymentMethod);
        Assert.False(model.RawData.ContainsKey("default_payment_method"));
        Assert.Null(model.InvoicingProviderConfiguration);
        Assert.False(model.RawData.ContainsKey("invoicing_provider_configuration"));
        Assert.Null(model.PaymentConfiguration);
        Assert.False(model.RawData.ContainsKey("payment_configuration"));
        Assert.Null(model.ReportingConfiguration);
        Assert.False(model.RawData.ContainsKey("reporting_configuration"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Customer
        {
            ID = "id",
            AdditionalEmails = ["string"],
            AutoCollection = true,
            AutoIssuance = true,
            Balance = "balance",
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Email = "email",
            EmailDelivery = true,
            ExemptFromAutomatedTax = true,
            ExternalCustomerID = "external_customer_id",
            Hierarchy = new()
            {
                Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
                Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = CustomerPaymentProvider.Quickbooks,
            PaymentProviderID = "payment_provider_id",
            PortalUrl = "portal_url",
            ShippingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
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
            Timezone = "timezone",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Customer
        {
            ID = "id",
            AdditionalEmails = ["string"],
            AutoCollection = true,
            AutoIssuance = true,
            Balance = "balance",
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Email = "email",
            EmailDelivery = true,
            ExemptFromAutomatedTax = true,
            ExternalCustomerID = "external_customer_id",
            Hierarchy = new()
            {
                Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
                Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = CustomerPaymentProvider.Quickbooks,
            PaymentProviderID = "payment_provider_id",
            PortalUrl = "portal_url",
            ShippingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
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
            Timezone = "timezone",

            AccountingSyncConfiguration = null,
            AutomaticTaxEnabled = null,
            BillingEntityID = null,
            DefaultPaymentMethod = null,
            InvoicingProviderConfiguration = null,
            PaymentConfiguration = null,
            ReportingConfiguration = null,
        };

        Assert.Null(model.AccountingSyncConfiguration);
        Assert.True(model.RawData.ContainsKey("accounting_sync_configuration"));
        Assert.Null(model.AutomaticTaxEnabled);
        Assert.True(model.RawData.ContainsKey("automatic_tax_enabled"));
        Assert.Null(model.BillingEntityID);
        Assert.True(model.RawData.ContainsKey("billing_entity_id"));
        Assert.Null(model.DefaultPaymentMethod);
        Assert.True(model.RawData.ContainsKey("default_payment_method"));
        Assert.Null(model.InvoicingProviderConfiguration);
        Assert.True(model.RawData.ContainsKey("invoicing_provider_configuration"));
        Assert.Null(model.PaymentConfiguration);
        Assert.True(model.RawData.ContainsKey("payment_configuration"));
        Assert.Null(model.ReportingConfiguration);
        Assert.True(model.RawData.ContainsKey("reporting_configuration"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Customer
        {
            ID = "id",
            AdditionalEmails = ["string"],
            AutoCollection = true,
            AutoIssuance = true,
            Balance = "balance",
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Email = "email",
            EmailDelivery = true,
            ExemptFromAutomatedTax = true,
            ExternalCustomerID = "external_customer_id",
            Hierarchy = new()
            {
                Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
                Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = CustomerPaymentProvider.Quickbooks,
            PaymentProviderID = "payment_provider_id",
            PortalUrl = "portal_url",
            ShippingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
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
            Timezone = "timezone",

            AccountingSyncConfiguration = null,
            AutomaticTaxEnabled = null,
            BillingEntityID = null,
            DefaultPaymentMethod = null,
            InvoicingProviderConfiguration = null,
            PaymentConfiguration = null,
            ReportingConfiguration = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Customer
        {
            ID = "id",
            AdditionalEmails = ["string"],
            AutoCollection = true,
            AutoIssuance = true,
            Balance = "balance",
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Email = "email",
            EmailDelivery = true,
            ExemptFromAutomatedTax = true,
            ExternalCustomerID = "external_customer_id",
            Hierarchy = new()
            {
                Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
                Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            },
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = CustomerPaymentProvider.Quickbooks,
            PaymentProviderID = "payment_provider_id",
            PortalUrl = "portal_url",
            ShippingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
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
            Timezone = "timezone",
            AccountingSyncConfiguration = new()
            {
                AccountingProviders =
                [
                    new()
                    {
                        ExternalProviderID = "external_provider_id",
                        ProviderType = AccountingProviderProviderType.Quickbooks,
                    },
                ],
                Excluded = true,
            },
            AutomaticTaxEnabled = true,
            BillingEntityID = "billing_entity_id",
            DefaultPaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType = PaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            InvoicingProviderConfiguration = new()
            {
                InvoicingProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                        CustomFields = [new() { Name = "x", Value = "x" }],
                        Footer = "x",
                        PaymentMethodTypes = ["string"],
                        RenderingTemplate = "x",
                    },
                ],
            },
            PaymentConfiguration = new()
            {
                PaymentProviders =
                [
                    new()
                    {
                        ProviderType =
                            CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                        DefaultSharedPaymentToken = "default_shared_payment_token",
                        ExcludedPaymentMethodTypes = ["string"],
                    },
                ],
            },
            ReportingConfiguration = new(true),
        };

        Customer copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class HierarchyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Hierarchy
        {
            Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
            Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
        };

        List<CustomerMinified> expectedChildren =
        [
            new() { ID = "id", ExternalCustomerID = "external_customer_id" },
        ];
        CustomerMinified expectedParent = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };

        Assert.Equal(expectedChildren.Count, model.Children.Count);
        for (int i = 0; i < expectedChildren.Count; i++)
        {
            Assert.Equal(expectedChildren[i], model.Children[i]);
        }
        Assert.Equal(expectedParent, model.Parent);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Hierarchy
        {
            Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
            Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Hierarchy>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Hierarchy
        {
            Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
            Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Hierarchy>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<CustomerMinified> expectedChildren =
        [
            new() { ID = "id", ExternalCustomerID = "external_customer_id" },
        ];
        CustomerMinified expectedParent = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };

        Assert.Equal(expectedChildren.Count, deserialized.Children.Count);
        for (int i = 0; i < expectedChildren.Count; i++)
        {
            Assert.Equal(expectedChildren[i], deserialized.Children[i]);
        }
        Assert.Equal(expectedParent, deserialized.Parent);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Hierarchy
        {
            Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
            Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Hierarchy
        {
            Children = [new() { ID = "id", ExternalCustomerID = "external_customer_id" }],
            Parent = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
        };

        Hierarchy copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerPaymentProviderTest : TestBase
{
    [Theory]
    [InlineData(CustomerPaymentProvider.Quickbooks)]
    [InlineData(CustomerPaymentProvider.BillCom)]
    [InlineData(CustomerPaymentProvider.StripeCharge)]
    [InlineData(CustomerPaymentProvider.StripeInvoice)]
    [InlineData(CustomerPaymentProvider.Netsuite)]
    [InlineData(CustomerPaymentProvider.Adyen)]
    public void Validation_Works(CustomerPaymentProvider rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerPaymentProvider> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, CustomerPaymentProvider>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerPaymentProvider.Quickbooks)]
    [InlineData(CustomerPaymentProvider.BillCom)]
    [InlineData(CustomerPaymentProvider.StripeCharge)]
    [InlineData(CustomerPaymentProvider.StripeInvoice)]
    [InlineData(CustomerPaymentProvider.Netsuite)]
    [InlineData(CustomerPaymentProvider.Adyen)]
    public void SerializationRoundtrip_Works(CustomerPaymentProvider rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerPaymentProvider> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, CustomerPaymentProvider>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, CustomerPaymentProvider>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, CustomerPaymentProvider>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class AccountingSyncConfigurationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AccountingSyncConfiguration
        {
            AccountingProviders =
            [
                new()
                {
                    ExternalProviderID = "external_provider_id",
                    ProviderType = AccountingProviderProviderType.Quickbooks,
                },
            ],
            Excluded = true,
        };

        List<AccountingProvider> expectedAccountingProviders =
        [
            new()
            {
                ExternalProviderID = "external_provider_id",
                ProviderType = AccountingProviderProviderType.Quickbooks,
            },
        ];
        bool expectedExcluded = true;

        Assert.Equal(expectedAccountingProviders.Count, model.AccountingProviders.Count);
        for (int i = 0; i < expectedAccountingProviders.Count; i++)
        {
            Assert.Equal(expectedAccountingProviders[i], model.AccountingProviders[i]);
        }
        Assert.Equal(expectedExcluded, model.Excluded);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AccountingSyncConfiguration
        {
            AccountingProviders =
            [
                new()
                {
                    ExternalProviderID = "external_provider_id",
                    ProviderType = AccountingProviderProviderType.Quickbooks,
                },
            ],
            Excluded = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AccountingSyncConfiguration>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AccountingSyncConfiguration
        {
            AccountingProviders =
            [
                new()
                {
                    ExternalProviderID = "external_provider_id",
                    ProviderType = AccountingProviderProviderType.Quickbooks,
                },
            ],
            Excluded = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AccountingSyncConfiguration>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<AccountingProvider> expectedAccountingProviders =
        [
            new()
            {
                ExternalProviderID = "external_provider_id",
                ProviderType = AccountingProviderProviderType.Quickbooks,
            },
        ];
        bool expectedExcluded = true;

        Assert.Equal(expectedAccountingProviders.Count, deserialized.AccountingProviders.Count);
        for (int i = 0; i < expectedAccountingProviders.Count; i++)
        {
            Assert.Equal(expectedAccountingProviders[i], deserialized.AccountingProviders[i]);
        }
        Assert.Equal(expectedExcluded, deserialized.Excluded);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AccountingSyncConfiguration
        {
            AccountingProviders =
            [
                new()
                {
                    ExternalProviderID = "external_provider_id",
                    ProviderType = AccountingProviderProviderType.Quickbooks,
                },
            ],
            Excluded = true,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AccountingSyncConfiguration
        {
            AccountingProviders =
            [
                new()
                {
                    ExternalProviderID = "external_provider_id",
                    ProviderType = AccountingProviderProviderType.Quickbooks,
                },
            ],
            Excluded = true,
        };

        AccountingSyncConfiguration copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AccountingProviderTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AccountingProvider
        {
            ExternalProviderID = "external_provider_id",
            ProviderType = AccountingProviderProviderType.Quickbooks,
        };

        string expectedExternalProviderID = "external_provider_id";
        ApiEnum<string, AccountingProviderProviderType> expectedProviderType =
            AccountingProviderProviderType.Quickbooks;

        Assert.Equal(expectedExternalProviderID, model.ExternalProviderID);
        Assert.Equal(expectedProviderType, model.ProviderType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AccountingProvider
        {
            ExternalProviderID = "external_provider_id",
            ProviderType = AccountingProviderProviderType.Quickbooks,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AccountingProvider>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AccountingProvider
        {
            ExternalProviderID = "external_provider_id",
            ProviderType = AccountingProviderProviderType.Quickbooks,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AccountingProvider>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedExternalProviderID = "external_provider_id";
        ApiEnum<string, AccountingProviderProviderType> expectedProviderType =
            AccountingProviderProviderType.Quickbooks;

        Assert.Equal(expectedExternalProviderID, deserialized.ExternalProviderID);
        Assert.Equal(expectedProviderType, deserialized.ProviderType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AccountingProvider
        {
            ExternalProviderID = "external_provider_id",
            ProviderType = AccountingProviderProviderType.Quickbooks,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AccountingProvider
        {
            ExternalProviderID = "external_provider_id",
            ProviderType = AccountingProviderProviderType.Quickbooks,
        };

        AccountingProvider copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AccountingProviderProviderTypeTest : TestBase
{
    [Theory]
    [InlineData(AccountingProviderProviderType.Quickbooks)]
    [InlineData(AccountingProviderProviderType.Netsuite)]
    public void Validation_Works(AccountingProviderProviderType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AccountingProviderProviderType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AccountingProviderProviderType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AccountingProviderProviderType.Quickbooks)]
    [InlineData(AccountingProviderProviderType.Netsuite)]
    public void SerializationRoundtrip_Works(AccountingProviderProviderType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AccountingProviderProviderType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, AccountingProviderProviderType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AccountingProviderProviderType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, AccountingProviderProviderType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class DefaultPaymentMethodTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DefaultPaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        bool expectedDefault = true;
        string expectedExternalPaymentMethodID = "external_payment_method_id";
        ApiEnum<string, PaymentMethodType> expectedPaymentMethodType = PaymentMethodType.Card;
        string expectedProviderType = "provider_type";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedDefault, model.Default);
        Assert.Equal(expectedExternalPaymentMethodID, model.ExternalPaymentMethodID);
        Assert.Equal(expectedPaymentMethodType, model.PaymentMethodType);
        Assert.Equal(expectedProviderType, model.ProviderType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DefaultPaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DefaultPaymentMethod>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DefaultPaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DefaultPaymentMethod>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        bool expectedDefault = true;
        string expectedExternalPaymentMethodID = "external_payment_method_id";
        ApiEnum<string, PaymentMethodType> expectedPaymentMethodType = PaymentMethodType.Card;
        string expectedProviderType = "provider_type";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedDefault, deserialized.Default);
        Assert.Equal(expectedExternalPaymentMethodID, deserialized.ExternalPaymentMethodID);
        Assert.Equal(expectedPaymentMethodType, deserialized.PaymentMethodType);
        Assert.Equal(expectedProviderType, deserialized.ProviderType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DefaultPaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DefaultPaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        DefaultPaymentMethod copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PaymentMethodTypeTest : TestBase
{
    [Theory]
    [InlineData(PaymentMethodType.Card)]
    [InlineData(PaymentMethodType.UsBankAccount)]
    [InlineData(PaymentMethodType.Link)]
    [InlineData(PaymentMethodType.AmazonPay)]
    [InlineData(PaymentMethodType.Crypto)]
    public void Validation_Works(PaymentMethodType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PaymentMethodType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PaymentMethodType.Card)]
    [InlineData(PaymentMethodType.UsBankAccount)]
    [InlineData(PaymentMethodType.Link)]
    [InlineData(PaymentMethodType.AmazonPay)]
    [InlineData(PaymentMethodType.Crypto)]
    public void SerializationRoundtrip_Works(PaymentMethodType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PaymentMethodType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PaymentMethodType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PaymentMethodType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CustomerInvoicingProviderConfigurationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerInvoicingProviderConfiguration
        {
            InvoicingProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                    CustomFields = [new() { Name = "x", Value = "x" }],
                    Footer = "x",
                    PaymentMethodTypes = ["string"],
                    RenderingTemplate = "x",
                },
            ],
        };

        List<CustomerInvoicingProviderConfigurationInvoicingProvider> expectedInvoicingProviders =
        [
            new()
            {
                ProviderType =
                    CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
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
        var model = new CustomerInvoicingProviderConfiguration
        {
            InvoicingProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                    CustomFields = [new() { Name = "x", Value = "x" }],
                    Footer = "x",
                    PaymentMethodTypes = ["string"],
                    RenderingTemplate = "x",
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerInvoicingProviderConfiguration>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerInvoicingProviderConfiguration
        {
            InvoicingProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                    CustomFields = [new() { Name = "x", Value = "x" }],
                    Footer = "x",
                    PaymentMethodTypes = ["string"],
                    RenderingTemplate = "x",
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerInvoicingProviderConfiguration>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<CustomerInvoicingProviderConfigurationInvoicingProvider> expectedInvoicingProviders =
        [
            new()
            {
                ProviderType =
                    CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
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
        var model = new CustomerInvoicingProviderConfiguration
        {
            InvoicingProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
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
        var model = new CustomerInvoicingProviderConfiguration { };

        Assert.Null(model.InvoicingProviders);
        Assert.False(model.RawData.ContainsKey("invoicing_providers"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerInvoicingProviderConfiguration { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new CustomerInvoicingProviderConfiguration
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
        var model = new CustomerInvoicingProviderConfiguration
        {
            // Null should be interpreted as omitted for these properties
            InvoicingProviders = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerInvoicingProviderConfiguration
        {
            InvoicingProviders =
            [
                new()
                {
                    ProviderType =
                        CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
                    CustomFields = [new() { Name = "x", Value = "x" }],
                    Footer = "x",
                    PaymentMethodTypes = ["string"],
                    RenderingTemplate = "x",
                },
            ],
        };

        CustomerInvoicingProviderConfiguration copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerInvoicingProviderConfigurationInvoicingProviderTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerInvoicingProviderConfigurationInvoicingProvider
        {
            ProviderType =
                CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
            CustomFields = [new() { Name = "x", Value = "x" }],
            Footer = "x",
            PaymentMethodTypes = ["string"],
            RenderingTemplate = "x",
        };

        ApiEnum<
            string,
            CustomerInvoicingProviderConfigurationInvoicingProviderProviderType
        > expectedProviderType =
            CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe;
        List<CustomerInvoicingProviderConfigurationInvoicingProviderCustomField> expectedCustomFields =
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
        var model = new CustomerInvoicingProviderConfigurationInvoicingProvider
        {
            ProviderType =
                CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
            CustomFields = [new() { Name = "x", Value = "x" }],
            Footer = "x",
            PaymentMethodTypes = ["string"],
            RenderingTemplate = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerInvoicingProviderConfigurationInvoicingProvider>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerInvoicingProviderConfigurationInvoicingProvider
        {
            ProviderType =
                CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
            CustomFields = [new() { Name = "x", Value = "x" }],
            Footer = "x",
            PaymentMethodTypes = ["string"],
            RenderingTemplate = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerInvoicingProviderConfigurationInvoicingProvider>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            CustomerInvoicingProviderConfigurationInvoicingProviderProviderType
        > expectedProviderType =
            CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe;
        List<CustomerInvoicingProviderConfigurationInvoicingProviderCustomField> expectedCustomFields =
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
        var model = new CustomerInvoicingProviderConfigurationInvoicingProvider
        {
            ProviderType =
                CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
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
        var model = new CustomerInvoicingProviderConfigurationInvoicingProvider
        {
            ProviderType =
                CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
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
        var model = new CustomerInvoicingProviderConfigurationInvoicingProvider
        {
            ProviderType =
                CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CustomerInvoicingProviderConfigurationInvoicingProvider
        {
            ProviderType =
                CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,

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
        var model = new CustomerInvoicingProviderConfigurationInvoicingProvider
        {
            ProviderType =
                CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,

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
        var model = new CustomerInvoicingProviderConfigurationInvoicingProvider
        {
            ProviderType =
                CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
            CustomFields = [new() { Name = "x", Value = "x" }],
            Footer = "x",
            PaymentMethodTypes = ["string"],
            RenderingTemplate = "x",
        };

        CustomerInvoicingProviderConfigurationInvoicingProvider copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerInvoicingProviderConfigurationInvoicingProviderProviderTypeTest : TestBase
{
    [Theory]
    [InlineData(CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe)]
    public void Validation_Works(
        CustomerInvoicingProviderConfigurationInvoicingProviderProviderType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerInvoicingProviderConfigurationInvoicingProviderProviderType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerInvoicingProviderConfigurationInvoicingProviderProviderType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe)]
    public void SerializationRoundtrip_Works(
        CustomerInvoicingProviderConfigurationInvoicingProviderProviderType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerInvoicingProviderConfigurationInvoicingProviderProviderType> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerInvoicingProviderConfigurationInvoicingProviderProviderType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerInvoicingProviderConfigurationInvoicingProviderProviderType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerInvoicingProviderConfigurationInvoicingProviderProviderType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerInvoicingProviderConfigurationInvoicingProviderCustomFieldTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerInvoicingProviderConfigurationInvoicingProviderCustomField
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
        var model = new CustomerInvoicingProviderConfigurationInvoicingProviderCustomField
        {
            Name = "x",
            Value = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerInvoicingProviderConfigurationInvoicingProviderCustomField>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerInvoicingProviderConfigurationInvoicingProviderCustomField
        {
            Name = "x",
            Value = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerInvoicingProviderConfigurationInvoicingProviderCustomField>(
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
        var model = new CustomerInvoicingProviderConfigurationInvoicingProviderCustomField
        {
            Name = "x",
            Value = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerInvoicingProviderConfigurationInvoicingProviderCustomField
        {
            Name = "x",
            Value = "x",
        };

        CustomerInvoicingProviderConfigurationInvoicingProviderCustomField copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerPaymentConfigurationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerPaymentConfiguration
        {
            PaymentProviders =
            [
                new()
                {
                    ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                    DefaultSharedPaymentToken = "default_shared_payment_token",
                    ExcludedPaymentMethodTypes = ["string"],
                },
            ],
        };

        List<CustomerPaymentConfigurationPaymentProvider> expectedPaymentProviders =
        [
            new()
            {
                ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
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
        var model = new CustomerPaymentConfiguration
        {
            PaymentProviders =
            [
                new()
                {
                    ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                    DefaultSharedPaymentToken = "default_shared_payment_token",
                    ExcludedPaymentMethodTypes = ["string"],
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerPaymentConfiguration>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerPaymentConfiguration
        {
            PaymentProviders =
            [
                new()
                {
                    ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                    DefaultSharedPaymentToken = "default_shared_payment_token",
                    ExcludedPaymentMethodTypes = ["string"],
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerPaymentConfiguration>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<CustomerPaymentConfigurationPaymentProvider> expectedPaymentProviders =
        [
            new()
            {
                ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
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
        var model = new CustomerPaymentConfiguration
        {
            PaymentProviders =
            [
                new()
                {
                    ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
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
        var model = new CustomerPaymentConfiguration { };

        Assert.Null(model.PaymentProviders);
        Assert.False(model.RawData.ContainsKey("payment_providers"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerPaymentConfiguration { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new CustomerPaymentConfiguration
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
        var model = new CustomerPaymentConfiguration
        {
            // Null should be interpreted as omitted for these properties
            PaymentProviders = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerPaymentConfiguration
        {
            PaymentProviders =
            [
                new()
                {
                    ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                    DefaultSharedPaymentToken = "default_shared_payment_token",
                    ExcludedPaymentMethodTypes = ["string"],
                },
            ],
        };

        CustomerPaymentConfiguration copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerPaymentConfigurationPaymentProviderTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerPaymentConfigurationPaymentProvider
        {
            ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
            ExcludedPaymentMethodTypes = ["string"],
        };

        ApiEnum<
            string,
            CustomerPaymentConfigurationPaymentProviderProviderType
        > expectedProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe;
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
        var model = new CustomerPaymentConfigurationPaymentProvider
        {
            ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
            ExcludedPaymentMethodTypes = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerPaymentConfigurationPaymentProvider>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerPaymentConfigurationPaymentProvider
        {
            ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
            ExcludedPaymentMethodTypes = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerPaymentConfigurationPaymentProvider>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            CustomerPaymentConfigurationPaymentProviderProviderType
        > expectedProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe;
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
        var model = new CustomerPaymentConfigurationPaymentProvider
        {
            ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
            ExcludedPaymentMethodTypes = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerPaymentConfigurationPaymentProvider
        {
            ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
        };

        Assert.Null(model.ExcludedPaymentMethodTypes);
        Assert.False(model.RawData.ContainsKey("excluded_payment_method_types"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerPaymentConfigurationPaymentProvider
        {
            ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new CustomerPaymentConfigurationPaymentProvider
        {
            ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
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
        var model = new CustomerPaymentConfigurationPaymentProvider
        {
            ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",

            // Null should be interpreted as omitted for these properties
            ExcludedPaymentMethodTypes = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerPaymentConfigurationPaymentProvider
        {
            ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
            ExcludedPaymentMethodTypes = ["string"],
        };

        Assert.Null(model.DefaultSharedPaymentToken);
        Assert.False(model.RawData.ContainsKey("default_shared_payment_token"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerPaymentConfigurationPaymentProvider
        {
            ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
            ExcludedPaymentMethodTypes = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CustomerPaymentConfigurationPaymentProvider
        {
            ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
            ExcludedPaymentMethodTypes = ["string"],

            DefaultSharedPaymentToken = null,
        };

        Assert.Null(model.DefaultSharedPaymentToken);
        Assert.True(model.RawData.ContainsKey("default_shared_payment_token"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerPaymentConfigurationPaymentProvider
        {
            ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
            ExcludedPaymentMethodTypes = ["string"],

            DefaultSharedPaymentToken = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerPaymentConfigurationPaymentProvider
        {
            ProviderType = CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
            DefaultSharedPaymentToken = "default_shared_payment_token",
            ExcludedPaymentMethodTypes = ["string"],
        };

        CustomerPaymentConfigurationPaymentProvider copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerPaymentConfigurationPaymentProviderProviderTypeTest : TestBase
{
    [Theory]
    [InlineData(CustomerPaymentConfigurationPaymentProviderProviderType.Stripe)]
    public void Validation_Works(CustomerPaymentConfigurationPaymentProviderProviderType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerPaymentConfigurationPaymentProviderProviderType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerPaymentConfigurationPaymentProviderProviderType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerPaymentConfigurationPaymentProviderProviderType.Stripe)]
    public void SerializationRoundtrip_Works(
        CustomerPaymentConfigurationPaymentProviderProviderType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerPaymentConfigurationPaymentProviderProviderType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerPaymentConfigurationPaymentProviderProviderType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerPaymentConfigurationPaymentProviderProviderType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerPaymentConfigurationPaymentProviderProviderType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ReportingConfigurationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ReportingConfiguration { Exempt = true };

        bool expectedExempt = true;

        Assert.Equal(expectedExempt, model.Exempt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ReportingConfiguration { Exempt = true };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ReportingConfiguration>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ReportingConfiguration { Exempt = true };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ReportingConfiguration>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedExempt = true;

        Assert.Equal(expectedExempt, deserialized.Exempt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ReportingConfiguration { Exempt = true };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ReportingConfiguration { Exempt = true };

        ReportingConfiguration copied = new(model);

        Assert.Equal(model, copied);
    }
}
