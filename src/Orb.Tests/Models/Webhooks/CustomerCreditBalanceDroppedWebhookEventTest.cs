using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Webhooks;
using Customers = Orb.Models.Customers;

namespace Orb.Tests.Models.Webhooks;

public class CustomerCreditBalanceDroppedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEvent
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
            PayloadStyle = CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Expanded,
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
                    Type =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                            Field =
                                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                BalanceThreshold = "balance_threshold",
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditBalanceDroppedWebhookEventType.CustomerCreditBalanceDropped,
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
        ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventPayloadStyle> expectedPayloadStyle =
            CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Expanded;
        CustomerCreditBalanceDroppedWebhookEventProperties expectedProperties = new()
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
                Type =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            BalanceThreshold = "balance_threshold",
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };
        ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventType> expectedType =
            CustomerCreditBalanceDroppedWebhookEventType.CustomerCreditBalanceDropped;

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
        var model = new CustomerCreditBalanceDroppedWebhookEvent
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
            PayloadStyle = CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Expanded,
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
                    Type =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                            Field =
                                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                BalanceThreshold = "balance_threshold",
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditBalanceDroppedWebhookEventType.CustomerCreditBalanceDropped,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEvent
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
            PayloadStyle = CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Expanded,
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
                    Type =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                            Field =
                                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                BalanceThreshold = "balance_threshold",
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditBalanceDroppedWebhookEventType.CustomerCreditBalanceDropped,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEvent>(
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
        ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventPayloadStyle> expectedPayloadStyle =
            CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Expanded;
        CustomerCreditBalanceDroppedWebhookEventProperties expectedProperties = new()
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
                Type =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            BalanceThreshold = "balance_threshold",
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };
        ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventType> expectedType =
            CustomerCreditBalanceDroppedWebhookEventType.CustomerCreditBalanceDropped;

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
        var model = new CustomerCreditBalanceDroppedWebhookEvent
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
            PayloadStyle = CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Expanded,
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
                    Type =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                            Field =
                                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                BalanceThreshold = "balance_threshold",
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditBalanceDroppedWebhookEventType.CustomerCreditBalanceDropped,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEvent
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
            PayloadStyle = CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Expanded,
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
                    Type =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
                            Field =
                                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                            Operator =
                                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
                BalanceThreshold = "balance_threshold",
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditBalanceDroppedWebhookEventType.CustomerCreditBalanceDropped,
        };

        CustomerCreditBalanceDroppedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Expanded)]
    [InlineData(CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(CustomerCreditBalanceDroppedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Expanded)]
    [InlineData(CustomerCreditBalanceDroppedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        CustomerCreditBalanceDroppedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventProperties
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
                Type =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            BalanceThreshold = "balance_threshold",
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };

        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration expectedAlertConfiguration =
            new()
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
                Type =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        string expectedBalanceThreshold = "balance_threshold";
        CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit expectedPricingUnit = new()
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        Assert.Equal(expectedAlertConfiguration, model.AlertConfiguration);
        Assert.Equal(expectedBalanceThreshold, model.BalanceThreshold);
        Assert.Equal(expectedPricingUnit, model.PricingUnit);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventProperties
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
                Type =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            BalanceThreshold = "balance_threshold",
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
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventProperties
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
                Type =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            BalanceThreshold = "balance_threshold",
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
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration expectedAlertConfiguration =
            new()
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
                Type =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        string expectedBalanceThreshold = "balance_threshold";
        CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit expectedPricingUnit = new()
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        Assert.Equal(expectedAlertConfiguration, deserialized.AlertConfiguration);
        Assert.Equal(expectedBalanceThreshold, deserialized.BalanceThreshold);
        Assert.Equal(expectedPricingUnit, deserialized.PricingUnit);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventProperties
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
                Type =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            BalanceThreshold = "balance_threshold",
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
        var model = new CustomerCreditBalanceDroppedWebhookEventProperties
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
                Type =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
                BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
                GroupingKeys = ["string"],
                LicenseType = new("id"),
                PriceFilters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                        Operator =
                            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
            BalanceThreshold = "balance_threshold",
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };

        CustomerCreditBalanceDroppedWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration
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
            Type =
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        bool expectedEnabled = true;
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric expectedMetric =
            new("id");
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan expectedPlan =
            new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            };
        SubscriptionMinified expectedSubscription = new("VDGsT23osdLb84KD");
        List<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold> expectedThresholds =
        [
            new("value"),
        ];
        ApiEnum<
            string,
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType
        > expectedType =
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted;
        List<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus> expectedBalanceAlertStatus =
        [
            new() { InAlert = true, ThresholdValue = "threshold_value" },
        ];
        List<string> expectedGroupingKeys = ["string"];
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType expectedLicenseType =
            new("id");
        List<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter> expectedPriceFilters =
        [
            new()
            {
                Field =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        List<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride> expectedThresholdOverrides =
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration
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
            Type =
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration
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
            Type =
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "XuxCbt7x9L82yyeF";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "currency";
        CustomerMinified expectedCustomer = new()
        {
            ID = "id",
            ExternalCustomerID = "external_customer_id",
        };
        bool expectedEnabled = true;
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric expectedMetric =
            new("id");
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan expectedPlan =
            new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                PlanVersion = "plan_version",
                BillingEntityID = "billing_entity_id",
            };
        SubscriptionMinified expectedSubscription = new("VDGsT23osdLb84KD");
        List<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold> expectedThresholds =
        [
            new("value"),
        ];
        ApiEnum<
            string,
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType
        > expectedType =
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted;
        List<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus> expectedBalanceAlertStatus =
        [
            new() { InAlert = true, ThresholdValue = "threshold_value" },
        ];
        List<string> expectedGroupingKeys = ["string"];
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType expectedLicenseType =
            new("id");
        List<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter> expectedPriceFilters =
        [
            new()
            {
                Field =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        List<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride> expectedThresholdOverrides =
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration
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
            Type =
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration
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
            Type =
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration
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
            Type =
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration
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
            Type =
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,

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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration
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
            Type =
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,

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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration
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
            Type =
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted,
            BalanceAlertStatus = [new() { InAlert = true, ThresholdValue = "threshold_value" }],
            GroupingKeys = ["string"],
            LicenseType = new("id"),
            PriceFilters =
            [
                new()
                {
                    Field =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                    Operator =
                        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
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

        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfiguration copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetricTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric
        {
            ID = "id",
        };

        string expectedID = "id";

        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric
        {
            ID = "id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric
        {
            ID = "id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric>(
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric
        {
            ID = "id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric
        {
            ID = "id",
        };

        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationMetric copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlanTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan>(
                element,
                ModelBase.SerializerOptions
            );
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            PlanVersion = "plan_version",
            BillingEntityID = "billing_entity_id",
        };

        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPlan copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        string expectedValue = "value";

        Assert.Equal(expectedValue, model.Value);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold>(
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
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold
            {
                Value = "value",
            };

        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThreshold copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationTypeTest : TestBase
{
    [Theory]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.UsageExceeded
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CostExceeded
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.SpendExceeded
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached
    )]
    public void Validation_Works(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDepleted
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceDropped
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CreditBalanceRecovered
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.UsageExceeded
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.CostExceeded
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.SpendExceeded
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType.LicenseBalanceThresholdReached
    )]
    public void SerializationRoundtrip_Works(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType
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
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatusTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        bool expectedInAlert = true;
        string expectedThresholdValue = "threshold_value";

        Assert.Equal(expectedInAlert, model.InAlert);
        Assert.Equal(expectedThresholdValue, model.ThresholdValue);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus>(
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
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus
            {
                InAlert = true,
                ThresholdValue = "threshold_value",
            };

        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationBalanceAlertStatus copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseTypeTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        string expectedID = "id";

        Assert.Equal(expectedID, model.ID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType>(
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
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType
            {
                ID = "id",
            };

        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationLicenseType copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        ApiEnum<
            string,
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField
        > expectedField =
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID;
        ApiEnum<
            string,
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > expectedOperator =
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes;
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
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField
        > expectedField =
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID;
        ApiEnum<
            string,
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > expectedOperator =
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes;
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
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter
            {
                Field =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID,
                Operator =
                    CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes,
                Values = ["string"],
            };

        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilter copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterFieldTest
    : TestBase
{
    [Theory]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID
    )]
    public void Validation_Works(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceID
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.ItemID
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PriceType
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.Currency
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField.PricingUnitID
    )]
    public void SerializationRoundtrip_Works(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField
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
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperatorTest
    : TestBase
{
    [Theory]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes
    )]
    public void Validation_Works(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Includes
    )]
    [InlineData(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator.Excludes
    )]
    public void SerializationRoundtrip_Works(
        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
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
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        List<string> expectedGroupValues = ["string"];
        List<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> expectedThresholds =
        [
            new("value"),
        ];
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
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<string> expectedGroupValues = ["string"];
        List<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold> expectedThresholds =
        [
            new("value"),
        ];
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
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride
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
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
            };

        Assert.Null(model.GroupKeys);
        Assert.False(model.RawData.ContainsKey("group_keys"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride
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
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride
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
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride
            {
                GroupValues = ["string"],
                Thresholds = [new("value")],
                GroupKeys = ["string"],
            };

        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverride copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThresholdTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        string expectedValue = "value";

        Assert.Equal(expectedValue, model.Value);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold>(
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
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold
            {
                Value = "value",
            };

        CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationThresholdOverrideThreshold copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnitTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit>(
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit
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
        var model = new CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        CustomerCreditBalanceDroppedWebhookEventPropertiesPricingUnit copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditBalanceDroppedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(CustomerCreditBalanceDroppedWebhookEventType.CustomerCreditBalanceDropped)]
    public void Validation_Works(CustomerCreditBalanceDroppedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerCreditBalanceDroppedWebhookEventType.CustomerCreditBalanceDropped)]
    public void SerializationRoundtrip_Works(CustomerCreditBalanceDroppedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditBalanceDroppedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
