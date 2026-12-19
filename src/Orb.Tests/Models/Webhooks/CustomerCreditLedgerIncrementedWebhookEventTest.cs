using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Webhooks;
using Customers = Orb.Models.Customers;

namespace Orb.Tests.Models.Webhooks;

public class CustomerCreditLedgerIncrementedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEvent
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
            PayloadStyle = CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Block = new()
                {
                    ID = "id",
                    Balance = "balance",
                    CreditBlockSource =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Filters =
                    [
                        new()
                        {
                            Field =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                            Operator =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    MaximumInitialBalance = "maximum_initial_balance",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    PerUnitCostBasis = "per_unit_cost_basis",
                    Status =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
                    CreditAllocation = new()
                    {
                        AllowsRollover = true,
                        Currency = "currency",
                        CustomExpiration = new()
                        {
                            Duration = 0,
                            DurationUnit = CustomExpirationDurationUnit.Day,
                        },
                        ItemID = "item_id",
                        Filters =
                        [
                            new()
                            {
                                Field =
                                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                                Operator =
                                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        LicenseTypeID = "license_type_id",
                    },
                    CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
                },
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditLedgerIncrementedWebhookEventType.CustomerCreditLedgerIncremented,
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
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPayloadStyle
        > expectedPayloadStyle = CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Expanded;
        CustomerCreditLedgerIncrementedWebhookEventProperties expectedProperties = new()
        {
            Block = new()
            {
                ID = "id",
                Balance = "balance",
                CreditBlockSource =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                MaximumInitialBalance = "maximum_initial_balance",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
                Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
                CreditAllocation = new()
                {
                    AllowsRollover = true,
                    Currency = "currency",
                    CustomExpiration = new()
                    {
                        Duration = 0,
                        DurationUnit = CustomExpirationDurationUnit.Day,
                    },
                    ItemID = "item_id",
                    Filters =
                    [
                        new()
                        {
                            Field =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                            Operator =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    LicenseTypeID = "license_type_id",
                },
                CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
            },
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };
        ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventType> expectedType =
            CustomerCreditLedgerIncrementedWebhookEventType.CustomerCreditLedgerIncremented;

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
        var model = new CustomerCreditLedgerIncrementedWebhookEvent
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
            PayloadStyle = CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Block = new()
                {
                    ID = "id",
                    Balance = "balance",
                    CreditBlockSource =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Filters =
                    [
                        new()
                        {
                            Field =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                            Operator =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    MaximumInitialBalance = "maximum_initial_balance",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    PerUnitCostBasis = "per_unit_cost_basis",
                    Status =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
                    CreditAllocation = new()
                    {
                        AllowsRollover = true,
                        Currency = "currency",
                        CustomExpiration = new()
                        {
                            Duration = 0,
                            DurationUnit = CustomExpirationDurationUnit.Day,
                        },
                        ItemID = "item_id",
                        Filters =
                        [
                            new()
                            {
                                Field =
                                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                                Operator =
                                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        LicenseTypeID = "license_type_id",
                    },
                    CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
                },
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditLedgerIncrementedWebhookEventType.CustomerCreditLedgerIncremented,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEvent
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
            PayloadStyle = CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Block = new()
                {
                    ID = "id",
                    Balance = "balance",
                    CreditBlockSource =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Filters =
                    [
                        new()
                        {
                            Field =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                            Operator =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    MaximumInitialBalance = "maximum_initial_balance",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    PerUnitCostBasis = "per_unit_cost_basis",
                    Status =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
                    CreditAllocation = new()
                    {
                        AllowsRollover = true,
                        Currency = "currency",
                        CustomExpiration = new()
                        {
                            Duration = 0,
                            DurationUnit = CustomExpirationDurationUnit.Day,
                        },
                        ItemID = "item_id",
                        Filters =
                        [
                            new()
                            {
                                Field =
                                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                                Operator =
                                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        LicenseTypeID = "license_type_id",
                    },
                    CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
                },
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditLedgerIncrementedWebhookEventType.CustomerCreditLedgerIncremented,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEvent>(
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
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPayloadStyle
        > expectedPayloadStyle = CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Expanded;
        CustomerCreditLedgerIncrementedWebhookEventProperties expectedProperties = new()
        {
            Block = new()
            {
                ID = "id",
                Balance = "balance",
                CreditBlockSource =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                MaximumInitialBalance = "maximum_initial_balance",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
                Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
                CreditAllocation = new()
                {
                    AllowsRollover = true,
                    Currency = "currency",
                    CustomExpiration = new()
                    {
                        Duration = 0,
                        DurationUnit = CustomExpirationDurationUnit.Day,
                    },
                    ItemID = "item_id",
                    Filters =
                    [
                        new()
                        {
                            Field =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                            Operator =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    LicenseTypeID = "license_type_id",
                },
                CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
            },
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };
        ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventType> expectedType =
            CustomerCreditLedgerIncrementedWebhookEventType.CustomerCreditLedgerIncremented;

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
        var model = new CustomerCreditLedgerIncrementedWebhookEvent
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
            PayloadStyle = CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Block = new()
                {
                    ID = "id",
                    Balance = "balance",
                    CreditBlockSource =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Filters =
                    [
                        new()
                        {
                            Field =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                            Operator =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    MaximumInitialBalance = "maximum_initial_balance",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    PerUnitCostBasis = "per_unit_cost_basis",
                    Status =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
                    CreditAllocation = new()
                    {
                        AllowsRollover = true,
                        Currency = "currency",
                        CustomExpiration = new()
                        {
                            Duration = 0,
                            DurationUnit = CustomExpirationDurationUnit.Day,
                        },
                        ItemID = "item_id",
                        Filters =
                        [
                            new()
                            {
                                Field =
                                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                                Operator =
                                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        LicenseTypeID = "license_type_id",
                    },
                    CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
                },
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditLedgerIncrementedWebhookEventType.CustomerCreditLedgerIncremented,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEvent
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
            PayloadStyle = CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Block = new()
                {
                    ID = "id",
                    Balance = "balance",
                    CreditBlockSource =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Filters =
                    [
                        new()
                        {
                            Field =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                            Operator =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    MaximumInitialBalance = "maximum_initial_balance",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    PerUnitCostBasis = "per_unit_cost_basis",
                    Status =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
                    CreditAllocation = new()
                    {
                        AllowsRollover = true,
                        Currency = "currency",
                        CustomExpiration = new()
                        {
                            Duration = 0,
                            DurationUnit = CustomExpirationDurationUnit.Day,
                        },
                        ItemID = "item_id",
                        Filters =
                        [
                            new()
                            {
                                Field =
                                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                                Operator =
                                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        LicenseTypeID = "license_type_id",
                    },
                    CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
                },
                PricingUnit = new()
                {
                    ID = "id",
                    DisplayName = "display_name",
                    Name = "name",
                    Symbol = "symbol",
                },
            },
            Type = CustomerCreditLedgerIncrementedWebhookEventType.CustomerCreditLedgerIncremented,
        };

        CustomerCreditLedgerIncrementedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Expanded)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(CustomerCreditLedgerIncrementedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Expanded)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        CustomerCreditLedgerIncrementedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventProperties
        {
            Block = new()
            {
                ID = "id",
                Balance = "balance",
                CreditBlockSource =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                MaximumInitialBalance = "maximum_initial_balance",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
                Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
                CreditAllocation = new()
                {
                    AllowsRollover = true,
                    Currency = "currency",
                    CustomExpiration = new()
                    {
                        Duration = 0,
                        DurationUnit = CustomExpirationDurationUnit.Day,
                    },
                    ItemID = "item_id",
                    Filters =
                    [
                        new()
                        {
                            Field =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                            Operator =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    LicenseTypeID = "license_type_id",
                },
                CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
            },
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };

        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock expectedBlock = new()
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
            CreditAllocation = new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };
        CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit expectedPricingUnit = new()
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        Assert.Equal(expectedBlock, model.Block);
        Assert.Equal(expectedPricingUnit, model.PricingUnit);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventProperties
        {
            Block = new()
            {
                ID = "id",
                Balance = "balance",
                CreditBlockSource =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                MaximumInitialBalance = "maximum_initial_balance",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
                Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
                CreditAllocation = new()
                {
                    AllowsRollover = true,
                    Currency = "currency",
                    CustomExpiration = new()
                    {
                        Duration = 0,
                        DurationUnit = CustomExpirationDurationUnit.Day,
                    },
                    ItemID = "item_id",
                    Filters =
                    [
                        new()
                        {
                            Field =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                            Operator =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    LicenseTypeID = "license_type_id",
                },
                CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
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
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventProperties
        {
            Block = new()
            {
                ID = "id",
                Balance = "balance",
                CreditBlockSource =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                MaximumInitialBalance = "maximum_initial_balance",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
                Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
                CreditAllocation = new()
                {
                    AllowsRollover = true,
                    Currency = "currency",
                    CustomExpiration = new()
                    {
                        Duration = 0,
                        DurationUnit = CustomExpirationDurationUnit.Day,
                    },
                    ItemID = "item_id",
                    Filters =
                    [
                        new()
                        {
                            Field =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                            Operator =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    LicenseTypeID = "license_type_id",
                },
                CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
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
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock expectedBlock = new()
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
            CreditAllocation = new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };
        CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit expectedPricingUnit = new()
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        Assert.Equal(expectedBlock, deserialized.Block);
        Assert.Equal(expectedPricingUnit, deserialized.PricingUnit);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventProperties
        {
            Block = new()
            {
                ID = "id",
                Balance = "balance",
                CreditBlockSource =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                MaximumInitialBalance = "maximum_initial_balance",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
                Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
                CreditAllocation = new()
                {
                    AllowsRollover = true,
                    Currency = "currency",
                    CustomExpiration = new()
                    {
                        Duration = 0,
                        DurationUnit = CustomExpirationDurationUnit.Day,
                    },
                    ItemID = "item_id",
                    Filters =
                    [
                        new()
                        {
                            Field =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                            Operator =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    LicenseTypeID = "license_type_id",
                },
                CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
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
        var model = new CustomerCreditLedgerIncrementedWebhookEventProperties
        {
            Block = new()
            {
                ID = "id",
                Balance = "balance",
                CreditBlockSource =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                MaximumInitialBalance = "maximum_initial_balance",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
                Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
                CreditAllocation = new()
                {
                    AllowsRollover = true,
                    Currency = "currency",
                    CustomExpiration = new()
                    {
                        Duration = 0,
                        DurationUnit = CustomExpirationDurationUnit.Day,
                    },
                    ItemID = "item_id",
                    Filters =
                    [
                        new()
                        {
                            Field =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                            Operator =
                                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    LicenseTypeID = "license_type_id",
                },
                CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
            },
            PricingUnit = new()
            {
                ID = "id",
                DisplayName = "display_name",
                Name = "name",
                Symbol = "symbol",
            },
        };

        CustomerCreditLedgerIncrementedWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
            CreditAllocation = new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };

        string expectedID = "id";
        string expectedBalance = "balance";
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource
        > expectedCreditBlockSource =
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation;
        DateTimeOffset expectedEffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter> expectedFilters =
        [
            new()
            {
                Field =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                Operator =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        string expectedMaximumInitialBalance = "maximum_initial_balance";
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedPerUnitCostBasis = "per_unit_cost_basis";
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus
        > expectedStatus = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active;
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation expectedCreditAllocation =
            new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            };
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment expectedCreditCommitment =
            new() { ID = "id", SubscriptionID = "subscription_id" };

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedBalance, model.Balance);
        Assert.Equal(expectedCreditBlockSource, model.CreditBlockSource);
        Assert.Equal(expectedEffectiveDate, model.EffectiveDate);
        Assert.Equal(expectedExpiryDate, model.ExpiryDate);
        Assert.Equal(expectedFilters.Count, model.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], model.Filters[i]);
        }
        Assert.Equal(expectedMaximumInitialBalance, model.MaximumInitialBalance);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedPerUnitCostBasis, model.PerUnitCostBasis);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedCreditAllocation, model.CreditAllocation);
        Assert.Equal(expectedCreditCommitment, model.CreditCommitment);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
            CreditAllocation = new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
            CreditAllocation = new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedBalance = "balance";
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource
        > expectedCreditBlockSource =
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation;
        DateTimeOffset expectedEffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter> expectedFilters =
        [
            new()
            {
                Field =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                Operator =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        string expectedMaximumInitialBalance = "maximum_initial_balance";
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedPerUnitCostBasis = "per_unit_cost_basis";
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus
        > expectedStatus = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active;
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation expectedCreditAllocation =
            new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            };
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment expectedCreditCommitment =
            new() { ID = "id", SubscriptionID = "subscription_id" };

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedBalance, deserialized.Balance);
        Assert.Equal(expectedCreditBlockSource, deserialized.CreditBlockSource);
        Assert.Equal(expectedEffectiveDate, deserialized.EffectiveDate);
        Assert.Equal(expectedExpiryDate, deserialized.ExpiryDate);
        Assert.Equal(expectedFilters.Count, deserialized.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], deserialized.Filters[i]);
        }
        Assert.Equal(expectedMaximumInitialBalance, deserialized.MaximumInitialBalance);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedPerUnitCostBasis, deserialized.PerUnitCostBasis);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedCreditAllocation, deserialized.CreditAllocation);
        Assert.Equal(expectedCreditCommitment, deserialized.CreditCommitment);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
            CreditAllocation = new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
        };

        Assert.Null(model.CreditAllocation);
        Assert.False(model.RawData.ContainsKey("credit_allocation"));
        Assert.Null(model.CreditCommitment);
        Assert.False(model.RawData.ContainsKey("credit_commitment"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,

            CreditAllocation = null,
            CreditCommitment = null,
        };

        Assert.Null(model.CreditAllocation);
        Assert.True(model.RawData.ContainsKey("credit_allocation"));
        Assert.Null(model.CreditCommitment);
        Assert.True(model.RawData.ContainsKey("credit_commitment"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,

            CreditAllocation = null,
            CreditCommitment = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active,
            CreditAllocation = new()
            {
                AllowsRollover = true,
                Currency = "currency",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ItemID = "item_id",
                Filters =
                [
                    new()
                    {
                        Field =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };

        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSourceTest
    : TestBase
{
    [Theory]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation
    )]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.TopUp)]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Commitment
    )]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Manual)]
    public void Validation_Works(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Allocation
    )]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.TopUp)]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Commitment
    )]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource.Manual)]
    public void SerializationRoundtrip_Works(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource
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
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter
        {
            Field = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
            Operator =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
            Values = ["string"],
        };

        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField
        > expectedField =
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID;
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator
        > expectedOperator =
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes;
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
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter
        {
            Field = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
            Operator =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
            Values = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter
        {
            Field = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
            Operator =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
            Values = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField
        > expectedField =
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID;
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator
        > expectedOperator =
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes;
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
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter
        {
            Field = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
            Operator =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
            Values = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter
        {
            Field = CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID,
            Operator =
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes,
            Values = ["string"],
        };

        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilter copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterFieldTest : TestBase
{
    [Theory]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.ItemID)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceType)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.Currency)]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PricingUnitID
    )]
    public void Validation_Works(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceID)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.ItemID)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PriceType)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.Currency)]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField.PricingUnitID
    )]
    public void SerializationRoundtrip_Works(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperatorTest : TestBase
{
    [Theory]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Excludes)]
    public void Validation_Works(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Includes)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator.Excludes)]
    public void SerializationRoundtrip_Works(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator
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
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatusTest : TestBase
{
    [Theory]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.PendingPayment)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Deleted)]
    public void Validation_Works(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Active)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.PendingPayment)]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus.Deleted)]
    public void SerializationRoundtrip_Works(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };

        bool expectedAllowsRollover = true;
        string expectedCurrency = "currency";
        CustomExpiration expectedCustomExpiration = new()
        {
            Duration = 0,
            DurationUnit = CustomExpirationDurationUnit.Day,
        };
        string expectedItemID = "item_id";
        List<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter> expectedFilters =
        [
            new()
            {
                Field =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                Operator =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        string expectedLicenseTypeID = "license_type_id";

        Assert.Equal(expectedAllowsRollover, model.AllowsRollover);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomExpiration, model.CustomExpiration);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.NotNull(model.Filters);
        Assert.Equal(expectedFilters.Count, model.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], model.Filters[i]);
        }
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        bool expectedAllowsRollover = true;
        string expectedCurrency = "currency";
        CustomExpiration expectedCustomExpiration = new()
        {
            Duration = 0,
            DurationUnit = CustomExpirationDurationUnit.Day,
        };
        string expectedItemID = "item_id";
        List<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter> expectedFilters =
        [
            new()
            {
                Field =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                Operator =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        string expectedLicenseTypeID = "license_type_id";

        Assert.Equal(expectedAllowsRollover, deserialized.AllowsRollover);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomExpiration, deserialized.CustomExpiration);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.NotNull(deserialized.Filters);
        Assert.Equal(expectedFilters.Count, deserialized.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], deserialized.Filters[i]);
        }
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            LicenseTypeID = "license_type_id",
        };

        Assert.Null(model.Filters);
        Assert.False(model.RawData.ContainsKey("filters"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            LicenseTypeID = "license_type_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            LicenseTypeID = "license_type_id",

            // Null should be interpreted as omitted for these properties
            Filters = null,
        };

        Assert.Null(model.Filters);
        Assert.False(model.RawData.ContainsKey("filters"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            LicenseTypeID = "license_type_id",

            // Null should be interpreted as omitted for these properties
            Filters = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
        };

        Assert.Null(model.LicenseTypeID);
        Assert.False(model.RawData.ContainsKey("license_type_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],

            LicenseTypeID = null,
        };

        Assert.Null(model.LicenseTypeID);
        Assert.True(model.RawData.ContainsKey("license_type_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],

            LicenseTypeID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation
        {
            AllowsRollover = true,
            Currency = "currency",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ItemID = "item_id",
            Filters =
            [
                new()
                {
                    Field =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };

        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocation copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter
            {
                Field =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                Operator =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                Values = ["string"],
            };

        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField
        > expectedField =
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID;
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator
        > expectedOperator =
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes;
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
            new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter
            {
                Field =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                Operator =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                Values = ["string"],
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter
            {
                Field =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                Operator =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                Values = ["string"],
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField
        > expectedField =
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID;
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator
        > expectedOperator =
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes;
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
            new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter
            {
                Field =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                Operator =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                Values = ["string"],
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter
            {
                Field =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID,
                Operator =
                    CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes,
                Values = ["string"],
            };

        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilter copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterFieldTest
    : TestBase
{
    [Theory]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID
    )]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.ItemID
    )]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceType
    )]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.Currency
    )]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PricingUnitID
    )]
    public void Validation_Works(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceID
    )]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.ItemID
    )]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PriceType
    )]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.Currency
    )]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField.PricingUnitID
    )]
    public void SerializationRoundtrip_Works(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField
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
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperatorTest
    : TestBase
{
    [Theory]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes
    )]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Excludes
    )]
    public void Validation_Works(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Includes
    )]
    [InlineData(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator.Excludes
    )]
    public void SerializationRoundtrip_Works(
        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator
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
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitmentTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        string expectedID = "id";
        string expectedSubscriptionID = "subscription_id";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedSubscriptionID = "subscription_id";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment
        {
            ID = "id",
        };

        Assert.Null(model.SubscriptionID);
        Assert.False(model.RawData.ContainsKey("subscription_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment
        {
            ID = "id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment
        {
            ID = "id",

            SubscriptionID = null,
        };

        Assert.Null(model.SubscriptionID);
        Assert.True(model.RawData.ContainsKey("subscription_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment
        {
            ID = "id",

            SubscriptionID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditCommitment copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnitTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit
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
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit>(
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
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit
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
        var model = new CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit
        {
            ID = "id",
            DisplayName = "display_name",
            Name = "name",
            Symbol = "symbol",
        };

        CustomerCreditLedgerIncrementedWebhookEventPropertiesPricingUnit copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CustomerCreditLedgerIncrementedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventType.CustomerCreditLedgerIncremented)]
    public void Validation_Works(CustomerCreditLedgerIncrementedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CustomerCreditLedgerIncrementedWebhookEventType.CustomerCreditLedgerIncremented)]
    public void SerializationRoundtrip_Works(
        CustomerCreditLedgerIncrementedWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CustomerCreditLedgerIncrementedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
