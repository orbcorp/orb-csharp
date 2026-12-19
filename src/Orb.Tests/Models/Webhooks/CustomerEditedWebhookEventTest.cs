using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Webhooks;
using Customers = Orb.Models.Customers;

namespace Orb.Tests.Models.Webhooks;

public class CustomerEditedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerEditedWebhookEvent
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
            PayloadStyle = CustomerEditedWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new CustomerEditedWebhookEventPropertiesPreviousAttributes()
                {
                    AutoCollection = true,
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = "country",
                        Line1 = "line1",
                        Line2 = "line2",
                        PostalCode = "postal_code",
                        State = "state",
                    },
                    BillingEntityID = "billing_entity_id",
                    DefaultPaymentMethodID = "default_payment_method_id",
                    Email = "email",
                    EmailDelivery = true,
                    ExternalCustomerID = "external_customer_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    PaymentProvider = "payment_provider",
                    PaymentProviderID = "payment_provider_id",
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
                }
            ),
            Type = CustomerEditedWebhookEventType.CustomerEdited,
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
        ApiEnum<string, CustomerEditedWebhookEventPayloadStyle> expectedPayloadStyle =
            CustomerEditedWebhookEventPayloadStyle.Expanded;
        CustomerEditedWebhookEventProperties expectedProperties = new(
            new CustomerEditedWebhookEventPropertiesPreviousAttributes()
            {
                AutoCollection = true,
                BillingAddress = new()
                {
                    City = "city",
                    Country = "country",
                    Line1 = "line1",
                    Line2 = "line2",
                    PostalCode = "postal_code",
                    State = "state",
                },
                BillingEntityID = "billing_entity_id",
                DefaultPaymentMethodID = "default_payment_method_id",
                Email = "email",
                EmailDelivery = true,
                ExternalCustomerID = "external_customer_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                PaymentProvider = "payment_provider",
                PaymentProviderID = "payment_provider_id",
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
            }
        );
        ApiEnum<string, CustomerEditedWebhookEventType> expectedType =
            CustomerEditedWebhookEventType.CustomerEdited;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerEditedWebhookEvent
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
            PayloadStyle = CustomerEditedWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new CustomerEditedWebhookEventPropertiesPreviousAttributes()
                {
                    AutoCollection = true,
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = "country",
                        Line1 = "line1",
                        Line2 = "line2",
                        PostalCode = "postal_code",
                        State = "state",
                    },
                    BillingEntityID = "billing_entity_id",
                    DefaultPaymentMethodID = "default_payment_method_id",
                    Email = "email",
                    EmailDelivery = true,
                    ExternalCustomerID = "external_customer_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    PaymentProvider = "payment_provider",
                    PaymentProviderID = "payment_provider_id",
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
                }
            ),
            Type = CustomerEditedWebhookEventType.CustomerEdited,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerEditedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerEditedWebhookEvent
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
            PayloadStyle = CustomerEditedWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new CustomerEditedWebhookEventPropertiesPreviousAttributes()
                {
                    AutoCollection = true,
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = "country",
                        Line1 = "line1",
                        Line2 = "line2",
                        PostalCode = "postal_code",
                        State = "state",
                    },
                    BillingEntityID = "billing_entity_id",
                    DefaultPaymentMethodID = "default_payment_method_id",
                    Email = "email",
                    EmailDelivery = true,
                    ExternalCustomerID = "external_customer_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    PaymentProvider = "payment_provider",
                    PaymentProviderID = "payment_provider_id",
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
                }
            ),
            Type = CustomerEditedWebhookEventType.CustomerEdited,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerEditedWebhookEvent>(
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
        ApiEnum<string, CustomerEditedWebhookEventPayloadStyle> expectedPayloadStyle =
            CustomerEditedWebhookEventPayloadStyle.Expanded;
        CustomerEditedWebhookEventProperties expectedProperties = new(
            new CustomerEditedWebhookEventPropertiesPreviousAttributes()
            {
                AutoCollection = true,
                BillingAddress = new()
                {
                    City = "city",
                    Country = "country",
                    Line1 = "line1",
                    Line2 = "line2",
                    PostalCode = "postal_code",
                    State = "state",
                },
                BillingEntityID = "billing_entity_id",
                DefaultPaymentMethodID = "default_payment_method_id",
                Email = "email",
                EmailDelivery = true,
                ExternalCustomerID = "external_customer_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                PaymentProvider = "payment_provider",
                PaymentProviderID = "payment_provider_id",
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
            }
        );
        ApiEnum<string, CustomerEditedWebhookEventType> expectedType =
            CustomerEditedWebhookEventType.CustomerEdited;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerEditedWebhookEvent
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
            PayloadStyle = CustomerEditedWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new CustomerEditedWebhookEventPropertiesPreviousAttributes()
                {
                    AutoCollection = true,
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = "country",
                        Line1 = "line1",
                        Line2 = "line2",
                        PostalCode = "postal_code",
                        State = "state",
                    },
                    BillingEntityID = "billing_entity_id",
                    DefaultPaymentMethodID = "default_payment_method_id",
                    Email = "email",
                    EmailDelivery = true,
                    ExternalCustomerID = "external_customer_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    PaymentProvider = "payment_provider",
                    PaymentProviderID = "payment_provider_id",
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
                }
            ),
            Type = CustomerEditedWebhookEventType.CustomerEdited,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerEditedWebhookEvent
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
            PayloadStyle = CustomerEditedWebhookEventPayloadStyle.Expanded,
            Properties = new(
                new CustomerEditedWebhookEventPropertiesPreviousAttributes()
                {
                    AutoCollection = true,
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = "country",
                        Line1 = "line1",
                        Line2 = "line2",
                        PostalCode = "postal_code",
                        State = "state",
                    },
                    BillingEntityID = "billing_entity_id",
                    DefaultPaymentMethodID = "default_payment_method_id",
                    Email = "email",
                    EmailDelivery = true,
                    ExternalCustomerID = "external_customer_id",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Name = "name",
                    PaymentProvider = "payment_provider",
                    PaymentProviderID = "payment_provider_id",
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
                }
            ),
            Type = CustomerEditedWebhookEventType.CustomerEdited,
        };

        CustomerEditedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerEditedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(CustomerEditedWebhookEventPayloadStyle.Expanded)]
    [InlineData(CustomerEditedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(CustomerEditedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerEditedWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerEditedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerEditedWebhookEventPayloadStyle.Expanded)]
    [InlineData(CustomerEditedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(CustomerEditedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerEditedWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerEditedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerEditedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerEditedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerEditedWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerEditedWebhookEventProperties
        {
            PreviousAttributes = new()
            {
                AutoCollection = true,
                BillingAddress = new()
                {
                    City = "city",
                    Country = "country",
                    Line1 = "line1",
                    Line2 = "line2",
                    PostalCode = "postal_code",
                    State = "state",
                },
                BillingEntityID = "billing_entity_id",
                DefaultPaymentMethodID = "default_payment_method_id",
                Email = "email",
                EmailDelivery = true,
                ExternalCustomerID = "external_customer_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                PaymentProvider = "payment_provider",
                PaymentProviderID = "payment_provider_id",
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
            },
        };

        CustomerEditedWebhookEventPropertiesPreviousAttributes expectedPreviousAttributes = new()
        {
            AutoCollection = true,
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            BillingEntityID = "billing_entity_id",
            DefaultPaymentMethodID = "default_payment_method_id",
            Email = "email",
            EmailDelivery = true,
            ExternalCustomerID = "external_customer_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = "payment_provider",
            PaymentProviderID = "payment_provider_id",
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
        };

        Assert.Equal(expectedPreviousAttributes, model.PreviousAttributes);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerEditedWebhookEventProperties
        {
            PreviousAttributes = new()
            {
                AutoCollection = true,
                BillingAddress = new()
                {
                    City = "city",
                    Country = "country",
                    Line1 = "line1",
                    Line2 = "line2",
                    PostalCode = "postal_code",
                    State = "state",
                },
                BillingEntityID = "billing_entity_id",
                DefaultPaymentMethodID = "default_payment_method_id",
                Email = "email",
                EmailDelivery = true,
                ExternalCustomerID = "external_customer_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                PaymentProvider = "payment_provider",
                PaymentProviderID = "payment_provider_id",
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
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerEditedWebhookEventProperties>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerEditedWebhookEventProperties
        {
            PreviousAttributes = new()
            {
                AutoCollection = true,
                BillingAddress = new()
                {
                    City = "city",
                    Country = "country",
                    Line1 = "line1",
                    Line2 = "line2",
                    PostalCode = "postal_code",
                    State = "state",
                },
                BillingEntityID = "billing_entity_id",
                DefaultPaymentMethodID = "default_payment_method_id",
                Email = "email",
                EmailDelivery = true,
                ExternalCustomerID = "external_customer_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                PaymentProvider = "payment_provider",
                PaymentProviderID = "payment_provider_id",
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
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerEditedWebhookEventProperties>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        CustomerEditedWebhookEventPropertiesPreviousAttributes expectedPreviousAttributes = new()
        {
            AutoCollection = true,
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            BillingEntityID = "billing_entity_id",
            DefaultPaymentMethodID = "default_payment_method_id",
            Email = "email",
            EmailDelivery = true,
            ExternalCustomerID = "external_customer_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = "payment_provider",
            PaymentProviderID = "payment_provider_id",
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
        };

        Assert.Equal(expectedPreviousAttributes, deserialized.PreviousAttributes);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerEditedWebhookEventProperties
        {
            PreviousAttributes = new()
            {
                AutoCollection = true,
                BillingAddress = new()
                {
                    City = "city",
                    Country = "country",
                    Line1 = "line1",
                    Line2 = "line2",
                    PostalCode = "postal_code",
                    State = "state",
                },
                BillingEntityID = "billing_entity_id",
                DefaultPaymentMethodID = "default_payment_method_id",
                Email = "email",
                EmailDelivery = true,
                ExternalCustomerID = "external_customer_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                PaymentProvider = "payment_provider",
                PaymentProviderID = "payment_provider_id",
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
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerEditedWebhookEventProperties
        {
            PreviousAttributes = new()
            {
                AutoCollection = true,
                BillingAddress = new()
                {
                    City = "city",
                    Country = "country",
                    Line1 = "line1",
                    Line2 = "line2",
                    PostalCode = "postal_code",
                    State = "state",
                },
                BillingEntityID = "billing_entity_id",
                DefaultPaymentMethodID = "default_payment_method_id",
                Email = "email",
                EmailDelivery = true,
                ExternalCustomerID = "external_customer_id",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                Name = "name",
                PaymentProvider = "payment_provider",
                PaymentProviderID = "payment_provider_id",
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
            },
        };

        CustomerEditedWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerEditedWebhookEventPropertiesPreviousAttributesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerEditedWebhookEventPropertiesPreviousAttributes
        {
            AutoCollection = true,
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            BillingEntityID = "billing_entity_id",
            DefaultPaymentMethodID = "default_payment_method_id",
            Email = "email",
            EmailDelivery = true,
            ExternalCustomerID = "external_customer_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = "payment_provider",
            PaymentProviderID = "payment_provider_id",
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
        };

        bool expectedAutoCollection = true;
        Address expectedBillingAddress = new()
        {
            City = "city",
            Country = "country",
            Line1 = "line1",
            Line2 = "line2",
            PostalCode = "postal_code",
            State = "state",
        };
        string expectedBillingEntityID = "billing_entity_id";
        string expectedDefaultPaymentMethodID = "default_payment_method_id";
        string expectedEmail = "email";
        bool expectedEmailDelivery = true;
        string expectedExternalCustomerID = "external_customer_id";
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "name";
        string expectedPaymentProvider = "payment_provider";
        string expectedPaymentProviderID = "payment_provider_id";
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

        Assert.Equal(expectedAutoCollection, model.AutoCollection);
        Assert.Equal(expectedBillingAddress, model.BillingAddress);
        Assert.Equal(expectedBillingEntityID, model.BillingEntityID);
        Assert.Equal(expectedDefaultPaymentMethodID, model.DefaultPaymentMethodID);
        Assert.Equal(expectedEmail, model.Email);
        Assert.Equal(expectedEmailDelivery, model.EmailDelivery);
        Assert.Equal(expectedExternalCustomerID, model.ExternalCustomerID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPaymentProvider, model.PaymentProvider);
        Assert.Equal(expectedPaymentProviderID, model.PaymentProviderID);
        Assert.Equal(expectedShippingAddress, model.ShippingAddress);
        Assert.Equal(expectedTaxID, model.TaxID);
        Assert.NotNull(model.TaxIds);
        Assert.Equal(expectedTaxIds.Count, model.TaxIds.Count);
        for (int i = 0; i < expectedTaxIds.Count; i++)
        {
            Assert.Equal(expectedTaxIds[i], model.TaxIds[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerEditedWebhookEventPropertiesPreviousAttributes
        {
            AutoCollection = true,
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            BillingEntityID = "billing_entity_id",
            DefaultPaymentMethodID = "default_payment_method_id",
            Email = "email",
            EmailDelivery = true,
            ExternalCustomerID = "external_customer_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = "payment_provider",
            PaymentProviderID = "payment_provider_id",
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerEditedWebhookEventPropertiesPreviousAttributes>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerEditedWebhookEventPropertiesPreviousAttributes
        {
            AutoCollection = true,
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            BillingEntityID = "billing_entity_id",
            DefaultPaymentMethodID = "default_payment_method_id",
            Email = "email",
            EmailDelivery = true,
            ExternalCustomerID = "external_customer_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = "payment_provider",
            PaymentProviderID = "payment_provider_id",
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerEditedWebhookEventPropertiesPreviousAttributes>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        bool expectedAutoCollection = true;
        Address expectedBillingAddress = new()
        {
            City = "city",
            Country = "country",
            Line1 = "line1",
            Line2 = "line2",
            PostalCode = "postal_code",
            State = "state",
        };
        string expectedBillingEntityID = "billing_entity_id";
        string expectedDefaultPaymentMethodID = "default_payment_method_id";
        string expectedEmail = "email";
        bool expectedEmailDelivery = true;
        string expectedExternalCustomerID = "external_customer_id";
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedName = "name";
        string expectedPaymentProvider = "payment_provider";
        string expectedPaymentProviderID = "payment_provider_id";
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

        Assert.Equal(expectedAutoCollection, deserialized.AutoCollection);
        Assert.Equal(expectedBillingAddress, deserialized.BillingAddress);
        Assert.Equal(expectedBillingEntityID, deserialized.BillingEntityID);
        Assert.Equal(expectedDefaultPaymentMethodID, deserialized.DefaultPaymentMethodID);
        Assert.Equal(expectedEmail, deserialized.Email);
        Assert.Equal(expectedEmailDelivery, deserialized.EmailDelivery);
        Assert.Equal(expectedExternalCustomerID, deserialized.ExternalCustomerID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPaymentProvider, deserialized.PaymentProvider);
        Assert.Equal(expectedPaymentProviderID, deserialized.PaymentProviderID);
        Assert.Equal(expectedShippingAddress, deserialized.ShippingAddress);
        Assert.Equal(expectedTaxID, deserialized.TaxID);
        Assert.NotNull(deserialized.TaxIds);
        Assert.Equal(expectedTaxIds.Count, deserialized.TaxIds.Count);
        for (int i = 0; i < expectedTaxIds.Count; i++)
        {
            Assert.Equal(expectedTaxIds[i], deserialized.TaxIds[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerEditedWebhookEventPropertiesPreviousAttributes
        {
            AutoCollection = true,
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            BillingEntityID = "billing_entity_id",
            DefaultPaymentMethodID = "default_payment_method_id",
            Email = "email",
            EmailDelivery = true,
            ExternalCustomerID = "external_customer_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = "payment_provider",
            PaymentProviderID = "payment_provider_id",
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerEditedWebhookEventPropertiesPreviousAttributes { };

        Assert.Null(model.AutoCollection);
        Assert.False(model.RawData.ContainsKey("auto_collection"));
        Assert.Null(model.BillingAddress);
        Assert.False(model.RawData.ContainsKey("billing_address"));
        Assert.Null(model.BillingEntityID);
        Assert.False(model.RawData.ContainsKey("billing_entity_id"));
        Assert.Null(model.DefaultPaymentMethodID);
        Assert.False(model.RawData.ContainsKey("default_payment_method_id"));
        Assert.Null(model.Email);
        Assert.False(model.RawData.ContainsKey("email"));
        Assert.Null(model.EmailDelivery);
        Assert.False(model.RawData.ContainsKey("email_delivery"));
        Assert.Null(model.ExternalCustomerID);
        Assert.False(model.RawData.ContainsKey("external_customer_id"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.PaymentProvider);
        Assert.False(model.RawData.ContainsKey("payment_provider"));
        Assert.Null(model.PaymentProviderID);
        Assert.False(model.RawData.ContainsKey("payment_provider_id"));
        Assert.Null(model.ShippingAddress);
        Assert.False(model.RawData.ContainsKey("shipping_address"));
        Assert.Null(model.TaxID);
        Assert.False(model.RawData.ContainsKey("tax_id"));
        Assert.Null(model.TaxIds);
        Assert.False(model.RawData.ContainsKey("tax_ids"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerEditedWebhookEventPropertiesPreviousAttributes { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CustomerEditedWebhookEventPropertiesPreviousAttributes
        {
            AutoCollection = null,
            BillingAddress = null,
            BillingEntityID = null,
            DefaultPaymentMethodID = null,
            Email = null,
            EmailDelivery = null,
            ExternalCustomerID = null,
            Metadata = null,
            Name = null,
            PaymentProvider = null,
            PaymentProviderID = null,
            ShippingAddress = null,
            TaxID = null,
            TaxIds = null,
        };

        Assert.Null(model.AutoCollection);
        Assert.True(model.RawData.ContainsKey("auto_collection"));
        Assert.Null(model.BillingAddress);
        Assert.True(model.RawData.ContainsKey("billing_address"));
        Assert.Null(model.BillingEntityID);
        Assert.True(model.RawData.ContainsKey("billing_entity_id"));
        Assert.Null(model.DefaultPaymentMethodID);
        Assert.True(model.RawData.ContainsKey("default_payment_method_id"));
        Assert.Null(model.Email);
        Assert.True(model.RawData.ContainsKey("email"));
        Assert.Null(model.EmailDelivery);
        Assert.True(model.RawData.ContainsKey("email_delivery"));
        Assert.Null(model.ExternalCustomerID);
        Assert.True(model.RawData.ContainsKey("external_customer_id"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
        Assert.Null(model.PaymentProvider);
        Assert.True(model.RawData.ContainsKey("payment_provider"));
        Assert.Null(model.PaymentProviderID);
        Assert.True(model.RawData.ContainsKey("payment_provider_id"));
        Assert.Null(model.ShippingAddress);
        Assert.True(model.RawData.ContainsKey("shipping_address"));
        Assert.Null(model.TaxID);
        Assert.True(model.RawData.ContainsKey("tax_id"));
        Assert.Null(model.TaxIds);
        Assert.True(model.RawData.ContainsKey("tax_ids"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerEditedWebhookEventPropertiesPreviousAttributes
        {
            AutoCollection = null,
            BillingAddress = null,
            BillingEntityID = null,
            DefaultPaymentMethodID = null,
            Email = null,
            EmailDelivery = null,
            ExternalCustomerID = null,
            Metadata = null,
            Name = null,
            PaymentProvider = null,
            PaymentProviderID = null,
            ShippingAddress = null,
            TaxID = null,
            TaxIds = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerEditedWebhookEventPropertiesPreviousAttributes
        {
            AutoCollection = true,
            BillingAddress = new()
            {
                City = "city",
                Country = "country",
                Line1 = "line1",
                Line2 = "line2",
                PostalCode = "postal_code",
                State = "state",
            },
            BillingEntityID = "billing_entity_id",
            DefaultPaymentMethodID = "default_payment_method_id",
            Email = "email",
            EmailDelivery = true,
            ExternalCustomerID = "external_customer_id",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            Name = "name",
            PaymentProvider = "payment_provider",
            PaymentProviderID = "payment_provider_id",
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
        };

        CustomerEditedWebhookEventPropertiesPreviousAttributes copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerEditedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(CustomerEditedWebhookEventType.CustomerEdited)]
    public void Validation_Works(CustomerEditedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerEditedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, CustomerEditedWebhookEventType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerEditedWebhookEventType.CustomerEdited)]
    public void SerializationRoundtrip_Works(CustomerEditedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerEditedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerEditedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, CustomerEditedWebhookEventType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerEditedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
