using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Webhooks;
using Customers = Orb.Models.Customers;

namespace Orb.Tests.Models.Webhooks;

public class CustomerAccountingSyncSucceededWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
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
            PayloadStyle = CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type = CustomerAccountingSyncSucceededWebhookEventType.CustomerAccountingSyncSucceeded,
        };

        string expectedID = "id";
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord expectedAccountingSyncRecord =
            new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            };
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
        ApiEnum<
            string,
            CustomerAccountingSyncSucceededWebhookEventPayloadStyle
        > expectedPayloadStyle = CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Expanded;
        CustomerAccountingSyncSucceededWebhookEventProperties expectedProperties = new(
            "connection_type"
        );
        ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventType> expectedType =
            CustomerAccountingSyncSucceededWebhookEventType.CustomerAccountingSyncSucceeded;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAccountingSyncRecord, model.AccountingSyncRecord);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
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
            PayloadStyle = CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type = CustomerAccountingSyncSucceededWebhookEventType.CustomerAccountingSyncSucceeded,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerAccountingSyncSucceededWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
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
            PayloadStyle = CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type = CustomerAccountingSyncSucceededWebhookEventType.CustomerAccountingSyncSucceeded,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerAccountingSyncSucceededWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord expectedAccountingSyncRecord =
            new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            };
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
        ApiEnum<
            string,
            CustomerAccountingSyncSucceededWebhookEventPayloadStyle
        > expectedPayloadStyle = CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Expanded;
        CustomerAccountingSyncSucceededWebhookEventProperties expectedProperties = new(
            "connection_type"
        );
        ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventType> expectedType =
            CustomerAccountingSyncSucceededWebhookEventType.CustomerAccountingSyncSucceeded;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAccountingSyncRecord, deserialized.AccountingSyncRecord);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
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
            PayloadStyle = CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type = CustomerAccountingSyncSucceededWebhookEventType.CustomerAccountingSyncSucceeded,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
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
            PayloadStyle = CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type = CustomerAccountingSyncSucceededWebhookEventType.CustomerAccountingSyncSucceeded,
        };

        CustomerAccountingSyncSucceededWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
        };

        string expectedID = "id";
        string expectedCustomerID = "customer_id";
        ApiEnum<
            string,
            CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > expectedRecordType =
            CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer;
        Dictionary<string, JsonElement> expectedErrorDetails = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        string expectedProviderCustomerID = "provider_customer_id";
        string expectedStatus = "status";
        string expectedSyncAction = "sync_action";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedRecordType, model.RecordType);
        Assert.NotNull(model.ErrorDetails);
        Assert.Equal(expectedErrorDetails.Count, model.ErrorDetails.Count);
        foreach (var item in expectedErrorDetails)
        {
            Assert.True(model.ErrorDetails.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, model.ErrorDetails[item.Key]));
        }
        Assert.Equal(expectedProviderCustomerID, model.ProviderCustomerID);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSyncAction, model.SyncAction);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedCustomerID = "customer_id";
        ApiEnum<
            string,
            CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > expectedRecordType =
            CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer;
        Dictionary<string, JsonElement> expectedErrorDetails = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        string expectedProviderCustomerID = "provider_customer_id";
        string expectedStatus = "status";
        string expectedSyncAction = "sync_action";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedRecordType, deserialized.RecordType);
        Assert.NotNull(deserialized.ErrorDetails);
        Assert.Equal(expectedErrorDetails.Count, deserialized.ErrorDetails.Count);
        foreach (var item in expectedErrorDetails)
        {
            Assert.True(deserialized.ErrorDetails.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, deserialized.ErrorDetails[item.Key]));
        }
        Assert.Equal(expectedProviderCustomerID, deserialized.ProviderCustomerID);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSyncAction, deserialized.SyncAction);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
        };

        Assert.Null(model.ErrorDetails);
        Assert.False(model.RawData.ContainsKey("error_details"));
        Assert.Null(model.ProviderCustomerID);
        Assert.False(model.RawData.ContainsKey("provider_customer_id"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
        Assert.Null(model.SyncAction);
        Assert.False(model.RawData.ContainsKey("sync_action"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,

            ErrorDetails = null,
            ProviderCustomerID = null,
            Status = null,
            SyncAction = null,
        };

        Assert.Null(model.ErrorDetails);
        Assert.True(model.RawData.ContainsKey("error_details"));
        Assert.Null(model.ProviderCustomerID);
        Assert.True(model.RawData.ContainsKey("provider_customer_id"));
        Assert.Null(model.Status);
        Assert.True(model.RawData.ContainsKey("status"));
        Assert.Null(model.SyncAction);
        Assert.True(model.RawData.ContainsKey("sync_action"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,

            ErrorDetails = null,
            ProviderCustomerID = null,
            Status = null,
            SyncAction = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
        };

        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeTest
    : TestBase
{
    [Theory]
    [InlineData(CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer)]
    [InlineData(CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice)]
    [InlineData(
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction
    )]
    [InlineData(
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction
    )]
    [InlineData(
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote
    )]
    [InlineData(
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription
    )]
    [InlineData(
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder
    )]
    [InlineData(CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block)]
    public void Validation_Works(
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer)]
    [InlineData(CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice)]
    [InlineData(
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction
    )]
    [InlineData(
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction
    )]
    [InlineData(
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote
    )]
    [InlineData(
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription
    )]
    [InlineData(
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder
    )]
    [InlineData(CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block)]
    public void SerializationRoundtrip_Works(
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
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
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerAccountingSyncSucceededWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Expanded)]
    [InlineData(CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(CustomerAccountingSyncSucceededWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Expanded)]
    [InlineData(CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        CustomerAccountingSyncSucceededWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerAccountingSyncSucceededWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        string expectedConnectionType = "connection_type";

        Assert.Equal(expectedConnectionType, model.ConnectionType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerAccountingSyncSucceededWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerAccountingSyncSucceededWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedConnectionType = "connection_type";

        Assert.Equal(expectedConnectionType, deserialized.ConnectionType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        CustomerAccountingSyncSucceededWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerAccountingSyncSucceededWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(CustomerAccountingSyncSucceededWebhookEventType.CustomerAccountingSyncSucceeded)]
    public void Validation_Works(CustomerAccountingSyncSucceededWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerAccountingSyncSucceededWebhookEventType.CustomerAccountingSyncSucceeded)]
    public void SerializationRoundtrip_Works(
        CustomerAccountingSyncSucceededWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
