using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;
using Customers = Orb.Models.Customers;
using Models = Orb.Models;

namespace Orb.Tests.Models.Webhooks;

public class CustomerCreditBalanceDepletedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditBalanceDepletedWebhookEvent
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
                    Country = Models::Country.Ad,
                    Type = Models::CustomerTaxIDType.AdNrt,
                    Value = "value",
                },
                TaxIds =
                [
                    new()
                    {
                        Country = Models::Country.Ad,
                        Type = Models::CustomerTaxIDType.AdNrt,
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
            PayloadStyle = CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                AlertConfiguration = new()
                {
                    ID = "XuxCbt7x9L82yyeF",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                    Enabled = true,
                    Metric = new("id"),
                    Plan = new()
                    {
                        ID = "m2t5akQeh2obwxeU",
                        ExternalPlanID = "m2t5akQeh2obwxeU",
                        Name = "Example plan",
                        PlanVersion = "plan_version",
                        BillingEntityID = "billing_entity_id",
                    },
                    Subscription = new("VDGsT23osdLb84KD"),
                    Thresholds = [new("value")],
                    Type = AlertConfigurationType.CreditBalanceDepleted,
                    BalanceAlertStatus =
                    [
                        new() { InAlert = true, ThresholdValue = "threshold_value" },
                    ],
                    GroupingKeys = ["string"],
                    LicenseType = new("id"),
                    PriceFilters =
                    [
                        new()
                        {
                            Field = PriceFilterField.PriceID,
                            Operator = PriceFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    ThresholdOverrides =
                    [
                        new()
                        {
                            GroupValues = ["string"],
                            Thresholds = [new("value")],
                            GroupKeys = ["string"],
                        },
                    ],
                },
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditBalanceDepletedWebhookEventType.CustomerCreditBalanceDepleted,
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
                Country = Models::Country.Ad,
                Type = Models::CustomerTaxIDType.AdNrt,
                Value = "value",
            },
            TaxIds =
            [
                new()
                {
                    Country = Models::Country.Ad,
                    Type = Models::CustomerTaxIDType.AdNrt,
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
            CustomerCreditBalanceDepletedWebhookEventPayloadStyle
        > expectedPayloadStyle = CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Expanded;
        CustomerCreditBalanceDepletedWebhookEventProperties expectedProperties = new()
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type = AlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field = PriceFilterField.PriceID,
                        Operator = PriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };
        ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventType> expectedType =
            CustomerCreditBalanceDepletedWebhookEventType.CustomerCreditBalanceDepleted;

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
        var model = new CustomerCreditBalanceDepletedWebhookEvent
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
                    Country = Models::Country.Ad,
                    Type = Models::CustomerTaxIDType.AdNrt,
                    Value = "value",
                },
                TaxIds =
                [
                    new()
                    {
                        Country = Models::Country.Ad,
                        Type = Models::CustomerTaxIDType.AdNrt,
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
            PayloadStyle = CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                AlertConfiguration = new()
                {
                    ID = "XuxCbt7x9L82yyeF",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                    Enabled = true,
                    Metric = new("id"),
                    Plan = new()
                    {
                        ID = "m2t5akQeh2obwxeU",
                        ExternalPlanID = "m2t5akQeh2obwxeU",
                        Name = "Example plan",
                        PlanVersion = "plan_version",
                        BillingEntityID = "billing_entity_id",
                    },
                    Subscription = new("VDGsT23osdLb84KD"),
                    Thresholds = [new("value")],
                    Type = AlertConfigurationType.CreditBalanceDepleted,
                    BalanceAlertStatus =
                    [
                        new() { InAlert = true, ThresholdValue = "threshold_value" },
                    ],
                    GroupingKeys = ["string"],
                    LicenseType = new("id"),
                    PriceFilters =
                    [
                        new()
                        {
                            Field = PriceFilterField.PriceID,
                            Operator = PriceFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    ThresholdOverrides =
                    [
                        new()
                        {
                            GroupValues = ["string"],
                            Thresholds = [new("value")],
                            GroupKeys = ["string"],
                        },
                    ],
                },
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditBalanceDepletedWebhookEventType.CustomerCreditBalanceDepleted,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerCreditBalanceDepletedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditBalanceDepletedWebhookEvent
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
                    Country = Models::Country.Ad,
                    Type = Models::CustomerTaxIDType.AdNrt,
                    Value = "value",
                },
                TaxIds =
                [
                    new()
                    {
                        Country = Models::Country.Ad,
                        Type = Models::CustomerTaxIDType.AdNrt,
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
            PayloadStyle = CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                AlertConfiguration = new()
                {
                    ID = "XuxCbt7x9L82yyeF",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                    Enabled = true,
                    Metric = new("id"),
                    Plan = new()
                    {
                        ID = "m2t5akQeh2obwxeU",
                        ExternalPlanID = "m2t5akQeh2obwxeU",
                        Name = "Example plan",
                        PlanVersion = "plan_version",
                        BillingEntityID = "billing_entity_id",
                    },
                    Subscription = new("VDGsT23osdLb84KD"),
                    Thresholds = [new("value")],
                    Type = AlertConfigurationType.CreditBalanceDepleted,
                    BalanceAlertStatus =
                    [
                        new() { InAlert = true, ThresholdValue = "threshold_value" },
                    ],
                    GroupingKeys = ["string"],
                    LicenseType = new("id"),
                    PriceFilters =
                    [
                        new()
                        {
                            Field = PriceFilterField.PriceID,
                            Operator = PriceFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    ThresholdOverrides =
                    [
                        new()
                        {
                            GroupValues = ["string"],
                            Thresholds = [new("value")],
                            GroupKeys = ["string"],
                        },
                    ],
                },
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditBalanceDepletedWebhookEventType.CustomerCreditBalanceDepleted,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerCreditBalanceDepletedWebhookEvent>(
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
                Country = Models::Country.Ad,
                Type = Models::CustomerTaxIDType.AdNrt,
                Value = "value",
            },
            TaxIds =
            [
                new()
                {
                    Country = Models::Country.Ad,
                    Type = Models::CustomerTaxIDType.AdNrt,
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
            CustomerCreditBalanceDepletedWebhookEventPayloadStyle
        > expectedPayloadStyle = CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Expanded;
        CustomerCreditBalanceDepletedWebhookEventProperties expectedProperties = new()
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type = AlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field = PriceFilterField.PriceID,
                        Operator = PriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };
        ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventType> expectedType =
            CustomerCreditBalanceDepletedWebhookEventType.CustomerCreditBalanceDepleted;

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
        var model = new CustomerCreditBalanceDepletedWebhookEvent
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
                    Country = Models::Country.Ad,
                    Type = Models::CustomerTaxIDType.AdNrt,
                    Value = "value",
                },
                TaxIds =
                [
                    new()
                    {
                        Country = Models::Country.Ad,
                        Type = Models::CustomerTaxIDType.AdNrt,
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
            PayloadStyle = CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                AlertConfiguration = new()
                {
                    ID = "XuxCbt7x9L82yyeF",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                    Enabled = true,
                    Metric = new("id"),
                    Plan = new()
                    {
                        ID = "m2t5akQeh2obwxeU",
                        ExternalPlanID = "m2t5akQeh2obwxeU",
                        Name = "Example plan",
                        PlanVersion = "plan_version",
                        BillingEntityID = "billing_entity_id",
                    },
                    Subscription = new("VDGsT23osdLb84KD"),
                    Thresholds = [new("value")],
                    Type = AlertConfigurationType.CreditBalanceDepleted,
                    BalanceAlertStatus =
                    [
                        new() { InAlert = true, ThresholdValue = "threshold_value" },
                    ],
                    GroupingKeys = ["string"],
                    LicenseType = new("id"),
                    PriceFilters =
                    [
                        new()
                        {
                            Field = PriceFilterField.PriceID,
                            Operator = PriceFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    ThresholdOverrides =
                    [
                        new()
                        {
                            GroupValues = ["string"],
                            Thresholds = [new("value")],
                            GroupKeys = ["string"],
                        },
                    ],
                },
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditBalanceDepletedWebhookEventType.CustomerCreditBalanceDepleted,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerCreditBalanceDepletedWebhookEvent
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
                    Country = Models::Country.Ad,
                    Type = Models::CustomerTaxIDType.AdNrt,
                    Value = "value",
                },
                TaxIds =
                [
                    new()
                    {
                        Country = Models::Country.Ad,
                        Type = Models::CustomerTaxIDType.AdNrt,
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
            PayloadStyle = CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                AlertConfiguration = new()
                {
                    ID = "XuxCbt7x9L82yyeF",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                    Enabled = true,
                    Metric = new("id"),
                    Plan = new()
                    {
                        ID = "m2t5akQeh2obwxeU",
                        ExternalPlanID = "m2t5akQeh2obwxeU",
                        Name = "Example plan",
                        PlanVersion = "plan_version",
                        BillingEntityID = "billing_entity_id",
                    },
                    Subscription = new("VDGsT23osdLb84KD"),
                    Thresholds = [new("value")],
                    Type = AlertConfigurationType.CreditBalanceDepleted,
                    BalanceAlertStatus =
                    [
                        new() { InAlert = true, ThresholdValue = "threshold_value" },
                    ],
                    GroupingKeys = ["string"],
                    LicenseType = new("id"),
                    PriceFilters =
                    [
                        new()
                        {
                            Field = PriceFilterField.PriceID,
                            Operator = PriceFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    ThresholdOverrides =
                    [
                        new()
                        {
                            GroupValues = ["string"],
                            Thresholds = [new("value")],
                            GroupKeys = ["string"],
                        },
                    ],
                },
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditBalanceDepletedWebhookEventType.CustomerCreditBalanceDepleted,
        };

        CustomerCreditBalanceDepletedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDepletedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Expanded)]
    [InlineData(CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(CustomerCreditBalanceDepletedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Expanded)]
    [InlineData(CustomerCreditBalanceDepletedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        CustomerCreditBalanceDepletedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerCreditBalanceDepletedWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditBalanceDepletedWebhookEventProperties
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type = AlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field = PriceFilterField.PriceID,
                        Operator = PriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };

        AlertConfiguration expectedAlertConfiguration = new()
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type = AlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field = PriceFilterField.PriceID,
                    Operator = PriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ThresholdOverrides =
            [
                new()
                {
                    GroupValues = ["string"],
                    Thresholds = [new("value")],
                    GroupKeys = ["string"],
                },
            ],
        };
        PricingUnit expectedPricingUnit = new()
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        Assert.Equal(expectedAlertConfiguration, model.AlertConfiguration);
        Assert.Equal(expectedPricingUnit, model.PricingUnit);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerCreditBalanceDepletedWebhookEventProperties
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type = AlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field = PriceFilterField.PriceID,
                        Operator = PriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDepletedWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditBalanceDepletedWebhookEventProperties
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type = AlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field = PriceFilterField.PriceID,
                        Operator = PriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDepletedWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        AlertConfiguration expectedAlertConfiguration = new()
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type = AlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field = PriceFilterField.PriceID,
                    Operator = PriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ThresholdOverrides =
            [
                new()
                {
                    GroupValues = ["string"],
                    Thresholds = [new("value")],
                    GroupKeys = ["string"],
                },
            ],
        };
        PricingUnit expectedPricingUnit = new()
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        Assert.Equal(expectedAlertConfiguration, deserialized.AlertConfiguration);
        Assert.Equal(expectedPricingUnit, deserialized.PricingUnit);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerCreditBalanceDepletedWebhookEventProperties
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type = AlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field = PriceFilterField.PriceID,
                        Operator = PriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerCreditBalanceDepletedWebhookEventProperties
        {
            AlertConfiguration = new()
            {
                ID = "XuxCbt7x9L82yyeF",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Enabled = true,
                Metric = new("id"),
                Plan = new()
                {
                    ID = "m2t5akQeh2obwxeU",
                    ExternalPlanID = "m2t5akQeh2obwxeU",
                    Name = "Example plan",
                    PlanVersion = "plan_version",
                    BillingEntityID = "billing_entity_id",
                },
                Subscription = new("VDGsT23osdLb84KD"),
                Thresholds = [new("value")],
                Type = AlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field = PriceFilterField.PriceID,
                        Operator = PriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ThresholdOverrides =
                [
                    new()
                    {
                        GroupValues = ["string"],
                        Thresholds = [new("value")],
                        GroupKeys = ["string"],
                    },
                ],
            },
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };

        CustomerCreditBalanceDepletedWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AlertConfigurationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type = AlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field = PriceFilterField.PriceID,
                    Operator = PriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ThresholdOverrides =
            [
                new()
                {
                    GroupValues = ["string"],
                    Thresholds = [new("value")],
                    GroupKeys = ["string"],
                },
            ],
        };

        string expectedID = "XuxCbt7x9L82yyeF";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "currency";
        Models::CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        bool expectedEnabled = true;
        Metric expectedMetric = new("id");
        Plan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };
        Models::SubscriptionMinified expectedSubscription = new("VDGsT23osdLb84KD");
        List<Threshold> expectedThresholds = [new("value")];
        ApiEnum<string, AlertConfigurationType> expectedType =
            AlertConfigurationType.CreditBalanceDepleted;
        List<BalanceAlertStatus> expectedBalanceAlertStatus =
        [
            new() { InAlert = true, ThresholdValue = "threshold_value" },
        ];
        List<string> expectedGroupingKeys = ["string"];
        LicenseType expectedLicenseType = new("id");
        List<PriceFilter> expectedPriceFilters =
        [
            new()
            {
                Field = PriceFilterField.PriceID,
                Operator = PriceFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        List<ThresholdOverride> expectedThresholdOverrides =
        [
            new()
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            },
        ];

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedEnabled, model.Enabled);
        Assert.Equal(expectedMetric, model.Metric);
        Assert.Equal(expectedPlan, model.Plan);
        Assert.Equal(expectedSubscription, model.Subscription);
        Assert.NotNull(model.Thresholds);
        Assert.Equal(expectedThresholds.Count, model.Thresholds.Count);
        for (int i = 0; i < expectedThresholds.Count; i++)
        {
            Assert.Equal(expectedThresholds[i], model.Thresholds[i]);
        }
        Assert.Equal(expectedType, model.Type);
        Assert.NotNull(model.BalanceAlertStatus);
        Assert.Equal(expectedBalanceAlertStatus.Count, model.BalanceAlertStatus.Count);
        for (int i = 0; i < expectedBalanceAlertStatus.Count; i++)
        {
            Assert.Equal(expectedBalanceAlertStatus[i], model.BalanceAlertStatus[i]);
        }
        Assert.NotNull(model.GroupingKeys);
        Assert.Equal(expectedGroupingKeys.Count, model.GroupingKeys.Count);
        for (int i = 0; i < expectedGroupingKeys.Count; i++)
        {
            Assert.Equal(expectedGroupingKeys[i], model.GroupingKeys[i]);
        }
        Assert.Equal(expectedLicenseType, model.LicenseType);
        Assert.NotNull(model.PriceFilters);
        Assert.Equal(expectedPriceFilters.Count, model.PriceFilters.Count);
        for (int i = 0; i < expectedPriceFilters.Count; i++)
        {
            Assert.Equal(expectedPriceFilters[i], model.PriceFilters[i]);
        }
        Assert.NotNull(model.ThresholdOverrides);
        Assert.Equal(expectedThresholdOverrides.Count, model.ThresholdOverrides.Count);
        for (int i = 0; i < expectedThresholdOverrides.Count; i++)
        {
            Assert.Equal(expectedThresholdOverrides[i], model.ThresholdOverrides[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type = AlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field = PriceFilterField.PriceID,
                    Operator = PriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ThresholdOverrides =
            [
                new()
                {
                    GroupValues = ["string"],
                    Thresholds = [new("value")],
                    GroupKeys = ["string"],
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AlertConfiguration>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type = AlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field = PriceFilterField.PriceID,
                    Operator = PriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ThresholdOverrides =
            [
                new()
                {
                    GroupValues = ["string"],
                    Thresholds = [new("value")],
                    GroupKeys = ["string"],
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AlertConfiguration>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "XuxCbt7x9L82yyeF";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "currency";
        Models::CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        bool expectedEnabled = true;
        Metric expectedMetric = new("id");
        Plan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };
        Models::SubscriptionMinified expectedSubscription = new("VDGsT23osdLb84KD");
        List<Threshold> expectedThresholds = [new("value")];
        ApiEnum<string, AlertConfigurationType> expectedType =
            AlertConfigurationType.CreditBalanceDepleted;
        List<BalanceAlertStatus> expectedBalanceAlertStatus =
        [
            new() { InAlert = true, ThresholdValue = "threshold_value" },
        ];
        List<string> expectedGroupingKeys = ["string"];
        LicenseType expectedLicenseType = new("id");
        List<PriceFilter> expectedPriceFilters =
        [
            new()
            {
                Field = PriceFilterField.PriceID,
                Operator = PriceFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        List<ThresholdOverride> expectedThresholdOverrides =
        [
            new()
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            },
        ];

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedEnabled, deserialized.Enabled);
        Assert.Equal(expectedMetric, deserialized.Metric);
        Assert.Equal(expectedPlan, deserialized.Plan);
        Assert.Equal(expectedSubscription, deserialized.Subscription);
        Assert.NotNull(deserialized.Thresholds);
        Assert.Equal(expectedThresholds.Count, deserialized.Thresholds.Count);
        for (int i = 0; i < expectedThresholds.Count; i++)
        {
            Assert.Equal(expectedThresholds[i], deserialized.Thresholds[i]);
        }
        Assert.Equal(expectedType, deserialized.Type);
        Assert.NotNull(deserialized.BalanceAlertStatus);
        Assert.Equal(expectedBalanceAlertStatus.Count, deserialized.BalanceAlertStatus.Count);
        for (int i = 0; i < expectedBalanceAlertStatus.Count; i++)
        {
            Assert.Equal(expectedBalanceAlertStatus[i], deserialized.BalanceAlertStatus[i]);
        }
        Assert.NotNull(deserialized.GroupingKeys);
        Assert.Equal(expectedGroupingKeys.Count, deserialized.GroupingKeys.Count);
        for (int i = 0; i < expectedGroupingKeys.Count; i++)
        {
            Assert.Equal(expectedGroupingKeys[i], deserialized.GroupingKeys[i]);
        }
        Assert.Equal(expectedLicenseType, deserialized.LicenseType);
        Assert.NotNull(deserialized.PriceFilters);
        Assert.Equal(expectedPriceFilters.Count, deserialized.PriceFilters.Count);
        for (int i = 0; i < expectedPriceFilters.Count; i++)
        {
            Assert.Equal(expectedPriceFilters[i], deserialized.PriceFilters[i]);
        }
        Assert.NotNull(deserialized.ThresholdOverrides);
        Assert.Equal(expectedThresholdOverrides.Count, deserialized.ThresholdOverrides.Count);
        for (int i = 0; i < expectedThresholdOverrides.Count; i++)
        {
            Assert.Equal(expectedThresholdOverrides[i], deserialized.ThresholdOverrides[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type = AlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field = PriceFilterField.PriceID,
                    Operator = PriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ThresholdOverrides =
            [
                new()
                {
                    GroupValues = ["string"],
                    Thresholds = [new("value")],
                    GroupKeys = ["string"],
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type = AlertConfigurationType.CreditBalanceDepleted,
        };

        Assert.Null(model.BalanceAlertStatus);
        Assert.False(model.RawData.ContainsKey("balance_alert_status"));
        Assert.Null(model.GroupingKeys);
        Assert.False(model.RawData.ContainsKey("grouping_keys"));
        Assert.Null(model.LicenseType);
        Assert.False(model.RawData.ContainsKey("license_type"));
        Assert.Null(model.PriceFilters);
        Assert.False(model.RawData.ContainsKey("price_filters"));
        Assert.Null(model.ThresholdOverrides);
        Assert.False(model.RawData.ContainsKey("threshold_overrides"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type = AlertConfigurationType.CreditBalanceDepleted,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type = AlertConfigurationType.CreditBalanceDepleted,

            BalanceAlertStatus = null,
            GroupingKeys = null,
            LicenseType = null,
            PriceFilters = null,
            ThresholdOverrides = null,
        };

        Assert.Null(model.BalanceAlertStatus);
        Assert.True(model.RawData.ContainsKey("balance_alert_status"));
        Assert.Null(model.GroupingKeys);
        Assert.True(model.RawData.ContainsKey("grouping_keys"));
        Assert.Null(model.LicenseType);
        Assert.True(model.RawData.ContainsKey("license_type"));
        Assert.Null(model.PriceFilters);
        Assert.True(model.RawData.ContainsKey("price_filters"));
        Assert.Null(model.ThresholdOverrides);
        Assert.True(model.RawData.ContainsKey("threshold_overrides"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type = AlertConfigurationType.CreditBalanceDepleted,

            BalanceAlertStatus = null,
            GroupingKeys = null,
            LicenseType = null,
            PriceFilters = null,
            ThresholdOverrides = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AlertConfiguration
        {
            ID = "XuxCbt7x9L82yyeF",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Enabled = true,
            Metric = new("id"),
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            },
            Subscription = new("VDGsT23osdLb84KD"),
            Thresholds = [new("value")],
            Type = AlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field = PriceFilterField.PriceID,
                    Operator = PriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ThresholdOverrides =
            [
                new()
                {
                    GroupValues = ["string"],
                    Thresholds = [new("value")],
                    GroupKeys = ["string"],
                },
            ],
        };

        AlertConfiguration copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MetricTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Metric { ID = "id" };

        string expectedID = "id";

        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Metric { ID = "id" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Metric>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Metric { ID = "id" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Metric>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedID = "id";

        Assert.Equal(expectedID, deserialized.ID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Metric { ID = "id" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Metric { ID = "id" };

        Metric copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PlanTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Plan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        string expectedID = "m2t5akQeh2obwxeU";
        string expectedExternalPlanID = "m2t5akQeh2obwxeU";
        string expectedName = "Example plan";
        string expectedPlanVersion = "plan_version";
        string expectedBillingEntityID = "billing_entity_id";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedExternalPlanID, model.ExternalPlanID);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPlanVersion, model.PlanVersion);
        Assert.Equal(expectedBillingEntityID, model.BillingEntityID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Plan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Plan>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Plan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Plan>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedID = "m2t5akQeh2obwxeU";
        string expectedExternalPlanID = "m2t5akQeh2obwxeU";
        string expectedName = "Example plan";
        string expectedPlanVersion = "plan_version";
        string expectedBillingEntityID = "billing_entity_id";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedExternalPlanID, deserialized.ExternalPlanID);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPlanVersion, deserialized.PlanVersion);
        Assert.Equal(expectedBillingEntityID, deserialized.BillingEntityID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Plan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Plan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
        };

        Assert.Null(model.BillingEntityID);
        Assert.False(model.RawData.ContainsKey("billing_entity_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Plan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Plan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",

            BillingEntityID = null,
        };

        Assert.Null(model.BillingEntityID);
        Assert.True(model.RawData.ContainsKey("billing_entity_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Plan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",

            BillingEntityID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Plan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        Plan copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ThresholdTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Threshold { Value = "value" };

        string expectedValue = "value";

        Assert.Equal(expectedValue, model.Value);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Threshold { Value = "value" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Threshold>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Threshold { Value = "value" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Threshold>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedValue = "value";

        Assert.Equal(expectedValue, deserialized.Value);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Threshold { Value = "value" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Threshold { Value = "value" };

        Threshold copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AlertConfigurationTypeTest : TestBase
{
    [Theory]
    [InlineData(AlertConfigurationType.CreditBalanceDepleted)]
    [InlineData(AlertConfigurationType.CreditBalanceDropped)]
    [InlineData(AlertConfigurationType.CreditBalanceRecovered)]
    [InlineData(AlertConfigurationType.UsageExceeded)]
    [InlineData(AlertConfigurationType.CostExceeded)]
    [InlineData(AlertConfigurationType.SpendExceeded)]
    [InlineData(AlertConfigurationType.LicenseBalanceThresholdReached)]
    public void Validation_Works(AlertConfigurationType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AlertConfigurationType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AlertConfigurationType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AlertConfigurationType.CreditBalanceDepleted)]
    [InlineData(AlertConfigurationType.CreditBalanceDropped)]
    [InlineData(AlertConfigurationType.CreditBalanceRecovered)]
    [InlineData(AlertConfigurationType.UsageExceeded)]
    [InlineData(AlertConfigurationType.CostExceeded)]
    [InlineData(AlertConfigurationType.SpendExceeded)]
    [InlineData(AlertConfigurationType.LicenseBalanceThresholdReached)]
    public void SerializationRoundtrip_Works(AlertConfigurationType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AlertConfigurationType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AlertConfigurationType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AlertConfigurationType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AlertConfigurationType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class BalanceAlertStatusTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BalanceAlertStatus { InAlert = true, ThresholdValue = "threshold_value" };

        bool expectedInAlert = true;
        string expectedThresholdValue = "threshold_value";

        Assert.Equal(expectedInAlert, model.InAlert);
        Assert.Equal(expectedThresholdValue, model.ThresholdValue);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BalanceAlertStatus { InAlert = true, ThresholdValue = "threshold_value" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BalanceAlertStatus>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BalanceAlertStatus { InAlert = true, ThresholdValue = "threshold_value" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BalanceAlertStatus>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedInAlert = true;
        string expectedThresholdValue = "threshold_value";

        Assert.Equal(expectedInAlert, deserialized.InAlert);
        Assert.Equal(expectedThresholdValue, deserialized.ThresholdValue);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BalanceAlertStatus { InAlert = true, ThresholdValue = "threshold_value" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BalanceAlertStatus { InAlert = true, ThresholdValue = "threshold_value" };

        BalanceAlertStatus copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class LicenseTypeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new LicenseType { ID = "id" };

        string expectedID = "id";

        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new LicenseType { ID = "id" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<LicenseType>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new LicenseType { ID = "id" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<LicenseType>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";

        Assert.Equal(expectedID, deserialized.ID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new LicenseType { ID = "id" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new LicenseType { ID = "id" };

        LicenseType copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceFilterTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PriceFilter
        {
            Field = PriceFilterField.PriceID,
            Operator = PriceFilterOperator.Includes,
            Values = ["string"],
        };

        ApiEnum<string, PriceFilterField> expectedField = PriceFilterField.PriceID;
        ApiEnum<string, PriceFilterOperator> expectedOperator = PriceFilterOperator.Includes;
        List<string> expectedValues = ["string"];

        Assert.Equal(expectedField, model.Field);
        Assert.Equal(expectedOperator, model.Operator);
        Assert.Equal(expectedValues.Count, model.Values.Count);
        for (int i = 0; i < expectedValues.Count; i++)
        {
            Assert.Equal(expectedValues[i], model.Values[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PriceFilter
        {
            Field = PriceFilterField.PriceID,
            Operator = PriceFilterOperator.Includes,
            Values = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PriceFilter>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PriceFilter
        {
            Field = PriceFilterField.PriceID,
            Operator = PriceFilterOperator.Includes,
            Values = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PriceFilter>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, PriceFilterField> expectedField = PriceFilterField.PriceID;
        ApiEnum<string, PriceFilterOperator> expectedOperator = PriceFilterOperator.Includes;
        List<string> expectedValues = ["string"];

        Assert.Equal(expectedField, deserialized.Field);
        Assert.Equal(expectedOperator, deserialized.Operator);
        Assert.Equal(expectedValues.Count, deserialized.Values.Count);
        for (int i = 0; i < expectedValues.Count; i++)
        {
            Assert.Equal(expectedValues[i], deserialized.Values[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PriceFilter
        {
            Field = PriceFilterField.PriceID,
            Operator = PriceFilterOperator.Includes,
            Values = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PriceFilter
        {
            Field = PriceFilterField.PriceID,
            Operator = PriceFilterOperator.Includes,
            Values = ["string"],
        };

        PriceFilter copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceFilterFieldTest : TestBase
{
    [Theory]
    [InlineData(PriceFilterField.PriceID)]
    [InlineData(PriceFilterField.ItemID)]
    [InlineData(PriceFilterField.PriceType)]
    [InlineData(PriceFilterField.Currency)]
    [InlineData(PriceFilterField.PricingUnitID)]
    public void Validation_Works(PriceFilterField rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PriceFilterField> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PriceFilterField>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PriceFilterField.PriceID)]
    [InlineData(PriceFilterField.ItemID)]
    [InlineData(PriceFilterField.PriceType)]
    [InlineData(PriceFilterField.Currency)]
    [InlineData(PriceFilterField.PricingUnitID)]
    public void SerializationRoundtrip_Works(PriceFilterField rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PriceFilterField> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PriceFilterField>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PriceFilterField>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PriceFilterField>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class PriceFilterOperatorTest : TestBase
{
    [Theory]
    [InlineData(PriceFilterOperator.Includes)]
    [InlineData(PriceFilterOperator.Excludes)]
    public void Validation_Works(PriceFilterOperator rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PriceFilterOperator> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PriceFilterOperator>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PriceFilterOperator.Includes)]
    [InlineData(PriceFilterOperator.Excludes)]
    public void SerializationRoundtrip_Works(PriceFilterOperator rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PriceFilterOperator> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PriceFilterOperator>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PriceFilterOperator>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PriceFilterOperator>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ThresholdOverrideTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ThresholdOverride
        {
            GroupValues = ["string"],
            Thresholds = [new("value")],
            GroupKeys = ["string"],
        };

        List<string> expectedGroupValues = ["string"];
        List<ThresholdOverrideThreshold> expectedThresholds = [new("value")];
        List<string> expectedGroupKeys = ["string"];

        Assert.Equal(expectedGroupValues.Count, model.GroupValues.Count);
        for (int i = 0; i < expectedGroupValues.Count; i++)
        {
            Assert.Equal(expectedGroupValues[i], model.GroupValues[i]);
        }
        Assert.Equal(expectedThresholds.Count, model.Thresholds.Count);
        for (int i = 0; i < expectedThresholds.Count; i++)
        {
            Assert.Equal(expectedThresholds[i], model.Thresholds[i]);
        }
        Assert.NotNull(model.GroupKeys);
        Assert.Equal(expectedGroupKeys.Count, model.GroupKeys.Count);
        for (int i = 0; i < expectedGroupKeys.Count; i++)
        {
            Assert.Equal(expectedGroupKeys[i], model.GroupKeys[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ThresholdOverride
        {
            GroupValues = ["string"],
            Thresholds = [new("value")],
            GroupKeys = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ThresholdOverride>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ThresholdOverride
        {
            GroupValues = ["string"],
            Thresholds = [new("value")],
            GroupKeys = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ThresholdOverride>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<string> expectedGroupValues = ["string"];
        List<ThresholdOverrideThreshold> expectedThresholds = [new("value")];
        List<string> expectedGroupKeys = ["string"];

        Assert.Equal(expectedGroupValues.Count, deserialized.GroupValues.Count);
        for (int i = 0; i < expectedGroupValues.Count; i++)
        {
            Assert.Equal(expectedGroupValues[i], deserialized.GroupValues[i]);
        }
        Assert.Equal(expectedThresholds.Count, deserialized.Thresholds.Count);
        for (int i = 0; i < expectedThresholds.Count; i++)
        {
            Assert.Equal(expectedThresholds[i], deserialized.Thresholds[i]);
        }
        Assert.NotNull(deserialized.GroupKeys);
        Assert.Equal(expectedGroupKeys.Count, deserialized.GroupKeys.Count);
        for (int i = 0; i < expectedGroupKeys.Count; i++)
        {
            Assert.Equal(expectedGroupKeys[i], deserialized.GroupKeys[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ThresholdOverride
        {
            GroupValues = ["string"],
            Thresholds = [new("value")],
            GroupKeys = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ThresholdOverride { GroupValues = ["string"], Thresholds = [new("value")] };

        Assert.Null(model.GroupKeys);
        Assert.False(model.RawData.ContainsKey("group_keys"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ThresholdOverride { GroupValues = ["string"], Thresholds = [new("value")] };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ThresholdOverride
        {
            GroupValues = ["string"],
            Thresholds = [new("value")],

            GroupKeys = null,
        };

        Assert.Null(model.GroupKeys);
        Assert.True(model.RawData.ContainsKey("group_keys"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ThresholdOverride
        {
            GroupValues = ["string"],
            Thresholds = [new("value")],

            GroupKeys = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ThresholdOverride
        {
            GroupValues = ["string"],
            Thresholds = [new("value")],
            GroupKeys = ["string"],
        };

        ThresholdOverride copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ThresholdOverrideThresholdTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ThresholdOverrideThreshold { Value = "value" };

        string expectedValue = "value";

        Assert.Equal(expectedValue, model.Value);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ThresholdOverrideThreshold { Value = "value" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ThresholdOverrideThreshold>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ThresholdOverrideThreshold { Value = "value" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ThresholdOverrideThreshold>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedValue = "value";

        Assert.Equal(expectedValue, deserialized.Value);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ThresholdOverrideThreshold { Value = "value" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ThresholdOverrideThreshold { Value = "value" };

        ThresholdOverrideThreshold copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PricingUnitTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PricingUnit
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        string expectedID = "id";
        string expectedDisplayName = "display_name";
        string expectedName = "name";
        string expectedSymbol = "symbol";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedDisplayName, model.DisplayName);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedSymbol, model.Symbol);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PricingUnit
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PricingUnit>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PricingUnit
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PricingUnit>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedDisplayName = "display_name";
        string expectedName = "name";
        string expectedSymbol = "symbol";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedDisplayName, deserialized.DisplayName);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedSymbol, deserialized.Symbol);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PricingUnit
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PricingUnit
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        PricingUnit copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDepletedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(CustomerCreditBalanceDepletedWebhookEventType.CustomerCreditBalanceDepleted)]
    public void Validation_Works(CustomerCreditBalanceDepletedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerCreditBalanceDepletedWebhookEventType.CustomerCreditBalanceDepleted)]
    public void SerializationRoundtrip_Works(CustomerCreditBalanceDepletedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDepletedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
