using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Webhooks;
using Customers = Orb.Models.Customers;

namespace Orb.Tests.Models.Webhooks;

public class CustomerCreatedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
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
                PaymentProvider = Customers::CustomerPaymentProvider.Quickbooks,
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
                            ProviderType = Customers::AccountingProviderProviderType.Quickbooks,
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
                    PaymentMethodType = Customers::PaymentMethodType.Card,
                    ProviderType = "provider_type",
                },
                InvoicingProviderConfiguration = new()
                {
                    InvoicingProviders =
                    [
                        new()
                        {
                            ProviderType =
                                Customers::CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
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
                                Customers::CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                            DefaultSharedPaymentToken = "default_shared_payment_token",
                            ExcludedPaymentMethodTypes = ["string"],
                        },
                    ],
                },
                ReportingConfiguration = new(true),
            },
            PayloadStyle = CustomerCreatedWebhookEventPayloadStyle.Expanded,
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = CustomerCreatedWebhookEventType.CustomerCreated,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Customers::Customer expectedCustomer = new()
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
            PaymentProvider = Customers::CustomerPaymentProvider.Quickbooks,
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
                        ProviderType = Customers::AccountingProviderProviderType.Quickbooks,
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
                PaymentMethodType = Customers::PaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            InvoicingProviderConfiguration = new()
            {
                InvoicingProviders =
                [
                    new()
                    {
                        ProviderType =
                            Customers::CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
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
                            Customers::CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                        DefaultSharedPaymentToken = "default_shared_payment_token",
                        ExcludedPaymentMethodTypes = ["string"],
                    },
                ],
            },
            ReportingConfiguration = new(true),
        };
        ApiEnum<string, CustomerCreatedWebhookEventPayloadStyle> expectedPayloadStyle =
            CustomerCreatedWebhookEventPayloadStyle.Expanded;
        JsonElement expectedProperties = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, CustomerCreatedWebhookEventType> expectedType =
            CustomerCreatedWebhookEventType.CustomerCreated;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.True(JsonElement.DeepEquals(expectedProperties, model.Properties));
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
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
                PaymentProvider = Customers::CustomerPaymentProvider.Quickbooks,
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
                            ProviderType = Customers::AccountingProviderProviderType.Quickbooks,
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
                    PaymentMethodType = Customers::PaymentMethodType.Card,
                    ProviderType = "provider_type",
                },
                InvoicingProviderConfiguration = new()
                {
                    InvoicingProviders =
                    [
                        new()
                        {
                            ProviderType =
                                Customers::CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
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
                                Customers::CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                            DefaultSharedPaymentToken = "default_shared_payment_token",
                            ExcludedPaymentMethodTypes = ["string"],
                        },
                    ],
                },
                ReportingConfiguration = new(true),
            },
            PayloadStyle = CustomerCreatedWebhookEventPayloadStyle.Expanded,
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = CustomerCreatedWebhookEventType.CustomerCreated,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerCreatedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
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
                PaymentProvider = Customers::CustomerPaymentProvider.Quickbooks,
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
                            ProviderType = Customers::AccountingProviderProviderType.Quickbooks,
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
                    PaymentMethodType = Customers::PaymentMethodType.Card,
                    ProviderType = "provider_type",
                },
                InvoicingProviderConfiguration = new()
                {
                    InvoicingProviders =
                    [
                        new()
                        {
                            ProviderType =
                                Customers::CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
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
                                Customers::CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                            DefaultSharedPaymentToken = "default_shared_payment_token",
                            ExcludedPaymentMethodTypes = ["string"],
                        },
                    ],
                },
                ReportingConfiguration = new(true),
            },
            PayloadStyle = CustomerCreatedWebhookEventPayloadStyle.Expanded,
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = CustomerCreatedWebhookEventType.CustomerCreated,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerCreatedWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Customers::Customer expectedCustomer = new()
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
            PaymentProvider = Customers::CustomerPaymentProvider.Quickbooks,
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
                        ProviderType = Customers::AccountingProviderProviderType.Quickbooks,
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
                PaymentMethodType = Customers::PaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            InvoicingProviderConfiguration = new()
            {
                InvoicingProviders =
                [
                    new()
                    {
                        ProviderType =
                            Customers::CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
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
                            Customers::CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                        DefaultSharedPaymentToken = "default_shared_payment_token",
                        ExcludedPaymentMethodTypes = ["string"],
                    },
                ],
            },
            ReportingConfiguration = new(true),
        };
        ApiEnum<string, CustomerCreatedWebhookEventPayloadStyle> expectedPayloadStyle =
            CustomerCreatedWebhookEventPayloadStyle.Expanded;
        JsonElement expectedProperties = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, CustomerCreatedWebhookEventType> expectedType =
            CustomerCreatedWebhookEventType.CustomerCreated;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.True(JsonElement.DeepEquals(expectedProperties, deserialized.Properties));
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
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
                PaymentProvider = Customers::CustomerPaymentProvider.Quickbooks,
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
                            ProviderType = Customers::AccountingProviderProviderType.Quickbooks,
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
                    PaymentMethodType = Customers::PaymentMethodType.Card,
                    ProviderType = "provider_type",
                },
                InvoicingProviderConfiguration = new()
                {
                    InvoicingProviders =
                    [
                        new()
                        {
                            ProviderType =
                                Customers::CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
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
                                Customers::CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                            DefaultSharedPaymentToken = "default_shared_payment_token",
                            ExcludedPaymentMethodTypes = ["string"],
                        },
                    ],
                },
                ReportingConfiguration = new(true),
            },
            PayloadStyle = CustomerCreatedWebhookEventPayloadStyle.Expanded,
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = CustomerCreatedWebhookEventType.CustomerCreated,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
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
                PaymentProvider = Customers::CustomerPaymentProvider.Quickbooks,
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
                            ProviderType = Customers::AccountingProviderProviderType.Quickbooks,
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
                    PaymentMethodType = Customers::PaymentMethodType.Card,
                    ProviderType = "provider_type",
                },
                InvoicingProviderConfiguration = new()
                {
                    InvoicingProviders =
                    [
                        new()
                        {
                            ProviderType =
                                Customers::CustomerInvoicingProviderConfigurationInvoicingProviderProviderType.Stripe,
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
                                Customers::CustomerPaymentConfigurationPaymentProviderProviderType.Stripe,
                            DefaultSharedPaymentToken = "default_shared_payment_token",
                            ExcludedPaymentMethodTypes = ["string"],
                        },
                    ],
                },
                ReportingConfiguration = new(true),
            },
            PayloadStyle = CustomerCreatedWebhookEventPayloadStyle.Expanded,
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = CustomerCreatedWebhookEventType.CustomerCreated,
        };

        CustomerCreatedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreatedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(CustomerCreatedWebhookEventPayloadStyle.Expanded)]
    [InlineData(CustomerCreatedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(CustomerCreatedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreatedWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreatedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerCreatedWebhookEventPayloadStyle.Expanded)]
    [InlineData(CustomerCreatedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(CustomerCreatedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreatedWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreatedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreatedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreatedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerCreatedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(CustomerCreatedWebhookEventType.CustomerCreated)]
    public void Validation_Works(CustomerCreatedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreatedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, CustomerCreatedWebhookEventType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerCreatedWebhookEventType.CustomerCreated)]
    public void SerializationRoundtrip_Works(CustomerCreatedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreatedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreatedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, CustomerCreatedWebhookEventType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreatedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
