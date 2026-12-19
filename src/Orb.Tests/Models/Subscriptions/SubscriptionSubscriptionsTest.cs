using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models;
using Orb.Models.Customers;
using Orb.Models.Subscriptions;
using Plans = Orb.Models.Plans;

namespace Orb.Tests.Models.Subscriptions;

public class SubscriptionSubscriptionsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionSubscriptions
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    ActivePlanPhaseOrder = 0,
                    AdjustmentIntervals =
                    [
                        new()
                        {
                            ID = "id",
                            Adjustment = new PlanPhaseUsageDiscountAdjustment()
                            {
                                ID = "id",
                                AdjustmentType =
                                    PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                        Operator =
                                            PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                IsInvoiceLevel = true,
                                PlanPhaseOrder = 0,
                                Reason = "reason",
                                ReplacesAdjustmentID = "replaces_adjustment_id",
                                UsageDiscount = 0,
                            },
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    AutoCollection = true,
                    AutoIssuance = true,
                    BillingCycleAnchorConfiguration = new()
                    {
                        Day = 1,
                        Month = 1,
                        Year = 0,
                    },
                    BillingCycleDay = 1,
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CurrentBillingPeriodEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CurrentBillingPeriodStartDate = DateTimeOffset.Parse(
                        "2019-12-27T18:11:19.117Z"
                    ),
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
                            Children =
                            [
                                new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                            ],
                            Parent = new()
                            {
                                ID = "id",
                                ExternalCustomerID = "external_customer_id",
                            },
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
                    },
                    DefaultInvoiceMemo = "default_invoice_memo",
                    DiscountIntervals =
                    [
                        new AmountDiscountInterval()
                        {
                            AmountDiscount = "amount_discount",
                            AppliesToPriceIntervalIds = ["string"],
                            DiscountType = AmountDiscountIntervalDiscountType.Amount,
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = AmountDiscountIntervalFilterField.PriceID,
                                    Operator = AmountDiscountIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    FixedFeeQuantitySchedule =
                    [
                        new()
                        {
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            PriceID = "price_id",
                            Quantity = 0,
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    InvoicingThreshold = "invoicing_threshold",
                    MaximumIntervals =
                    [
                        new()
                        {
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = MaximumIntervalFilterField.PriceID,
                                    Operator = MaximumIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MaximumAmount = "maximum_amount",
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    MinimumIntervals =
                    [
                        new()
                        {
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = MinimumIntervalFilterField.PriceID,
                                    Operator = MinimumIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MinimumAmount = "minimum_amount",
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Name = "name",
                    NetTerms = 0,
                    PendingSubscriptionChange = new("id"),
                    Plan = new()
                    {
                        ID = "id",
                        Adjustments =
                        [
                            new PlanPhaseUsageDiscountAdjustment()
                            {
                                ID = "id",
                                AdjustmentType =
                                    PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                        Operator =
                                            PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                IsInvoiceLevel = true,
                                PlanPhaseOrder = 0,
                                Reason = "reason",
                                ReplacesAdjustmentID = "replaces_adjustment_id",
                                UsageDiscount = 0,
                            },
                        ],
                        BasePlan = new()
                        {
                            ID = "m2t5akQeh2obwxeU",
                            ExternalPlanID = "m2t5akQeh2obwxeU",
                            Name = "Example plan",
                            BillingEntityID = "billing_entity_id",
                        },
                        BasePlanID = "base_plan_id",
                        BillingEntityID = "billing_entity_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DefaultInvoiceMemo = "default_invoice_memo",
                        Description = "description",
                        Discount = new PercentageDiscount()
                        {
                            DiscountType = PercentageDiscountDiscountType.Percentage,
                            PercentageDiscountValue = 0.15,
                            AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                            Filters =
                            [
                                new()
                                {
                                    Field = PercentageDiscountFilterField.PriceID,
                                    Operator = PercentageDiscountFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            Reason = "reason",
                        },
                        ExternalPlanID = "external_plan_id",
                        HasDraft = true,
                        InvoicingCurrency = "invoicing_currency",
                        Maximum = new()
                        {
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = MaximumFilterField.PriceID,
                                    Operator = MaximumFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MaximumAmount = "maximum_amount",
                        },
                        MaximumAmount = "maximum_amount",
                        Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                        Minimum = new()
                        {
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = MinimumFilterField.PriceID,
                                    Operator = MinimumFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MinimumAmount = "minimum_amount",
                        },
                        MinimumAmount = "minimum_amount",
                        Name = "name",
                        NetTerms = 0,
                        PlanPhases =
                        [
                            new()
                            {
                                ID = "id",
                                Description = "description",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                Duration = 0,
                                DurationUnit = Plans::PlanPlanPhaseDurationUnit.Daily,
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                Order = 0,
                                PriceIds = ["string"],
                            },
                        ],
                        Prices =
                        [
                            new Unit()
                            {
                                ID = "id",
                                BillableMetric = new("id"),
                                BillingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                BillingMode = BillingMode.InAdvance,
                                Cadence = UnitCadence.OneTime,
                                CompositePriceFilters =
                                [
                                    new()
                                    {
                                        Field = CompositePriceFilterField.PriceID,
                                        Operator = CompositePriceFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                ConversionRate = 0,
                                ConversionRateConfig = new SharedUnitConversionRateConfig()
                                {
                                    ConversionRateType =
                                        SharedUnitConversionRateConfigConversionRateType.Unit,
                                    UnitConfig = new("unit_amount"),
                                },
                                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                CreditAllocation = new()
                                {
                                    AllowsRollover = true,
                                    Currency = "currency",
                                    CustomExpiration = new()
                                    {
                                        Duration = 0,
                                        DurationUnit = CustomExpirationDurationUnit.Day,
                                    },
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = AllocationFilterField.PriceID,
                                            Operator = AllocationFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    LicenseTypeID = "license_type_id",
                                },
                                Currency = "currency",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                ExternalPriceID = "external_price_id",
                                FixedPriceQuantity = 0,
                                InvoiceGroupingKey = "invoice_grouping_key",
                                InvoicingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                Item = new() { ID = "id", Name = "name" },
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                PlanPhaseOrder = 0,
                                PriceType = UnitPriceType.UsagePrice,
                                ReplacesPriceID = "replaces_price_id",
                                UnitConfig = new()
                                {
                                    UnitAmount = "unit_amount",
                                    Prorated = true,
                                    ScalingFactor = 0,
                                },
                                DimensionalPriceConfiguration = new()
                                {
                                    DimensionValues = ["string"],
                                    DimensionalPriceGroupID = "dimensional_price_group_id",
                                },
                                LicenseType = new()
                                {
                                    ID = "id",
                                    GroupingKey = "grouping_key",
                                    Name = "name",
                                },
                            },
                        ],
                        Product = new()
                        {
                            ID = "id",
                            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Name = "name",
                        },
                        Status = Plans::PlanStatus.Active,
                        TrialConfig = new()
                        {
                            TrialPeriod = 0,
                            TrialPeriodUnit = Plans::TrialPeriodUnit.Days,
                        },
                        Version = 0,
                    },
                    PriceIntervals =
                    [
                        new()
                        {
                            ID = "id",
                            BillingCycleDay = 0,
                            CanDeferBilling = true,
                            CurrentBillingPeriodEndDate = DateTimeOffset.Parse(
                                "2019-12-27T18:11:19.117Z"
                            ),
                            CurrentBillingPeriodStartDate = DateTimeOffset.Parse(
                                "2019-12-27T18:11:19.117Z"
                            ),
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filter = "filter",
                            FixedFeeQuantityTransitions =
                            [
                                new()
                                {
                                    EffectiveDate = DateTimeOffset.Parse(
                                        "2019-12-27T18:11:19.117Z"
                                    ),
                                    PriceID = "price_id",
                                    Quantity = 0,
                                },
                            ],
                            Price = new Unit()
                            {
                                ID = "id",
                                BillableMetric = new("id"),
                                BillingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                BillingMode = BillingMode.InAdvance,
                                Cadence = UnitCadence.OneTime,
                                CompositePriceFilters =
                                [
                                    new()
                                    {
                                        Field = CompositePriceFilterField.PriceID,
                                        Operator = CompositePriceFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                ConversionRate = 0,
                                ConversionRateConfig = new SharedUnitConversionRateConfig()
                                {
                                    ConversionRateType =
                                        SharedUnitConversionRateConfigConversionRateType.Unit,
                                    UnitConfig = new("unit_amount"),
                                },
                                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                CreditAllocation = new()
                                {
                                    AllowsRollover = true,
                                    Currency = "currency",
                                    CustomExpiration = new()
                                    {
                                        Duration = 0,
                                        DurationUnit = CustomExpirationDurationUnit.Day,
                                    },
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = AllocationFilterField.PriceID,
                                            Operator = AllocationFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    LicenseTypeID = "license_type_id",
                                },
                                Currency = "currency",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                ExternalPriceID = "external_price_id",
                                FixedPriceQuantity = 0,
                                InvoiceGroupingKey = "invoice_grouping_key",
                                InvoicingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                Item = new() { ID = "id", Name = "name" },
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                PlanPhaseOrder = 0,
                                PriceType = UnitPriceType.UsagePrice,
                                ReplacesPriceID = "replaces_price_id",
                                UnitConfig = new()
                                {
                                    UnitAmount = "unit_amount",
                                    Prorated = true,
                                    ScalingFactor = 0,
                                },
                                DimensionalPriceConfiguration = new()
                                {
                                    DimensionValues = ["string"],
                                    DimensionalPriceGroupID = "dimensional_price_group_id",
                                },
                                LicenseType = new()
                                {
                                    ID = "id",
                                    GroupingKey = "grouping_key",
                                    Name = "name",
                                },
                            },
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            UsageCustomerIds = ["string"],
                            MetricParameterOverrides = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        },
                    ],
                    RedeemedCoupon = new()
                    {
                        CouponID = "coupon_id",
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                    StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Status = SubscriptionStatus.Active,
                    TrialInfo = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        List<Subscription> expectedData =
        [
            new()
            {
                ID = "id",
                ActivePlanPhaseOrder = 0,
                AdjustmentIntervals =
                [
                    new()
                    {
                        ID = "id",
                        Adjustment = new PlanPhaseUsageDiscountAdjustment()
                        {
                            ID = "id",
                            AdjustmentType =
                                PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                    Operator =
                                        PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            IsInvoiceLevel = true,
                            PlanPhaseOrder = 0,
                            Reason = "reason",
                            ReplacesAdjustmentID = "replaces_adjustment_id",
                            UsageDiscount = 0,
                        },
                        AppliesToPriceIntervalIds = ["string"],
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                AutoCollection = true,
                AutoIssuance = true,
                BillingCycleAnchorConfiguration = new()
                {
                    Day = 1,
                    Month = 1,
                    Year = 0,
                },
                BillingCycleDay = 1,
                BillingEntityID = "billing_entity_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CurrentBillingPeriodEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CurrentBillingPeriodStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
                        Children =
                        [
                            new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                        ],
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
                },
                DefaultInvoiceMemo = "default_invoice_memo",
                DiscountIntervals =
                [
                    new AmountDiscountInterval()
                    {
                        AmountDiscount = "amount_discount",
                        AppliesToPriceIntervalIds = ["string"],
                        DiscountType = AmountDiscountIntervalDiscountType.Amount,
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Filters =
                        [
                            new()
                            {
                                Field = AmountDiscountIntervalFilterField.PriceID,
                                Operator = AmountDiscountIntervalFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                FixedFeeQuantitySchedule =
                [
                    new()
                    {
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PriceID = "price_id",
                        Quantity = 0,
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                InvoicingThreshold = "invoicing_threshold",
                MaximumIntervals =
                [
                    new()
                    {
                        AppliesToPriceIntervalIds = ["string"],
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Filters =
                        [
                            new()
                            {
                                Field = MaximumIntervalFilterField.PriceID,
                                Operator = MaximumIntervalFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        MaximumAmount = "maximum_amount",
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                MinimumIntervals =
                [
                    new()
                    {
                        AppliesToPriceIntervalIds = ["string"],
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Filters =
                        [
                            new()
                            {
                                Field = MinimumIntervalFilterField.PriceID,
                                Operator = MinimumIntervalFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        MinimumAmount = "minimum_amount",
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                Name = "name",
                NetTerms = 0,
                PendingSubscriptionChange = new("id"),
                Plan = new()
                {
                    ID = "id",
                    Adjustments =
                    [
                        new PlanPhaseUsageDiscountAdjustment()
                        {
                            ID = "id",
                            AdjustmentType =
                                PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                    Operator =
                                        PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            IsInvoiceLevel = true,
                            PlanPhaseOrder = 0,
                            Reason = "reason",
                            ReplacesAdjustmentID = "replaces_adjustment_id",
                            UsageDiscount = 0,
                        },
                    ],
                    BasePlan = new()
                    {
                        ID = "m2t5akQeh2obwxeU",
                        ExternalPlanID = "m2t5akQeh2obwxeU",
                        Name = "Example plan",
                        BillingEntityID = "billing_entity_id",
                    },
                    BasePlanID = "base_plan_id",
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DefaultInvoiceMemo = "default_invoice_memo",
                    Description = "description",
                    Discount = new PercentageDiscount()
                    {
                        DiscountType = PercentageDiscountDiscountType.Percentage,
                        PercentageDiscountValue = 0.15,
                        AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                        Filters =
                        [
                            new()
                            {
                                Field = PercentageDiscountFilterField.PriceID,
                                Operator = PercentageDiscountFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        Reason = "reason",
                    },
                    ExternalPlanID = "external_plan_id",
                    HasDraft = true,
                    InvoicingCurrency = "invoicing_currency",
                    Maximum = new()
                    {
                        AppliesToPriceIds = ["string"],
                        Filters =
                        [
                            new()
                            {
                                Field = MaximumFilterField.PriceID,
                                Operator = MaximumFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        MaximumAmount = "maximum_amount",
                    },
                    MaximumAmount = "maximum_amount",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Minimum = new()
                    {
                        AppliesToPriceIds = ["string"],
                        Filters =
                        [
                            new()
                            {
                                Field = MinimumFilterField.PriceID,
                                Operator = MinimumFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        MinimumAmount = "minimum_amount",
                    },
                    MinimumAmount = "minimum_amount",
                    Name = "name",
                    NetTerms = 0,
                    PlanPhases =
                    [
                        new()
                        {
                            ID = "id",
                            Description = "description",
                            Discount = new PercentageDiscount()
                            {
                                DiscountType = PercentageDiscountDiscountType.Percentage,
                                PercentageDiscountValue = 0.15,
                                AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PercentageDiscountFilterField.PriceID,
                                        Operator = PercentageDiscountFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                Reason = "reason",
                            },
                            Duration = 0,
                            DurationUnit = Plans::PlanPlanPhaseDurationUnit.Daily,
                            Maximum = new()
                            {
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = MaximumFilterField.PriceID,
                                        Operator = MaximumFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                MaximumAmount = "maximum_amount",
                            },
                            MaximumAmount = "maximum_amount",
                            Minimum = new()
                            {
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = MinimumFilterField.PriceID,
                                        Operator = MinimumFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                MinimumAmount = "minimum_amount",
                            },
                            MinimumAmount = "minimum_amount",
                            Name = "name",
                            Order = 0,
                            PriceIds = ["string"],
                        },
                    ],
                    Prices =
                    [
                        new Unit()
                        {
                            ID = "id",
                            BillableMetric = new("id"),
                            BillingCycleConfiguration = new()
                            {
                                Duration = 0,
                                DurationUnit = DurationUnit.Day,
                            },
                            BillingMode = BillingMode.InAdvance,
                            Cadence = UnitCadence.OneTime,
                            CompositePriceFilters =
                            [
                                new()
                                {
                                    Field = CompositePriceFilterField.PriceID,
                                    Operator = CompositePriceFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            ConversionRate = 0,
                            ConversionRateConfig = new SharedUnitConversionRateConfig()
                            {
                                ConversionRateType =
                                    SharedUnitConversionRateConfigConversionRateType.Unit,
                                UnitConfig = new("unit_amount"),
                            },
                            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            CreditAllocation = new()
                            {
                                AllowsRollover = true,
                                Currency = "currency",
                                CustomExpiration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = CustomExpirationDurationUnit.Day,
                                },
                                Filters =
                                [
                                    new()
                                    {
                                        Field = AllocationFilterField.PriceID,
                                        Operator = AllocationFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                LicenseTypeID = "license_type_id",
                            },
                            Currency = "currency",
                            Discount = new PercentageDiscount()
                            {
                                DiscountType = PercentageDiscountDiscountType.Percentage,
                                PercentageDiscountValue = 0.15,
                                AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PercentageDiscountFilterField.PriceID,
                                        Operator = PercentageDiscountFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                Reason = "reason",
                            },
                            ExternalPriceID = "external_price_id",
                            FixedPriceQuantity = 0,
                            InvoiceGroupingKey = "invoice_grouping_key",
                            InvoicingCycleConfiguration = new()
                            {
                                Duration = 0,
                                DurationUnit = DurationUnit.Day,
                            },
                            Item = new() { ID = "id", Name = "name" },
                            Maximum = new()
                            {
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = MaximumFilterField.PriceID,
                                        Operator = MaximumFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                MaximumAmount = "maximum_amount",
                            },
                            MaximumAmount = "maximum_amount",
                            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                            Minimum = new()
                            {
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = MinimumFilterField.PriceID,
                                        Operator = MinimumFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                MinimumAmount = "minimum_amount",
                            },
                            MinimumAmount = "minimum_amount",
                            Name = "name",
                            PlanPhaseOrder = 0,
                            PriceType = UnitPriceType.UsagePrice,
                            ReplacesPriceID = "replaces_price_id",
                            UnitConfig = new()
                            {
                                UnitAmount = "unit_amount",
                                Prorated = true,
                                ScalingFactor = 0,
                            },
                            DimensionalPriceConfiguration = new()
                            {
                                DimensionValues = ["string"],
                                DimensionalPriceGroupID = "dimensional_price_group_id",
                            },
                            LicenseType = new()
                            {
                                ID = "id",
                                GroupingKey = "grouping_key",
                                Name = "name",
                            },
                        },
                    ],
                    Product = new()
                    {
                        ID = "id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                    },
                    Status = Plans::PlanStatus.Active,
                    TrialConfig = new()
                    {
                        TrialPeriod = 0,
                        TrialPeriodUnit = Plans::TrialPeriodUnit.Days,
                    },
                    Version = 0,
                },
                PriceIntervals =
                [
                    new()
                    {
                        ID = "id",
                        BillingCycleDay = 0,
                        CanDeferBilling = true,
                        CurrentBillingPeriodEndDate = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        CurrentBillingPeriodStartDate = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Filter = "filter",
                        FixedFeeQuantityTransitions =
                        [
                            new()
                            {
                                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                PriceID = "price_id",
                                Quantity = 0,
                            },
                        ],
                        Price = new Unit()
                        {
                            ID = "id",
                            BillableMetric = new("id"),
                            BillingCycleConfiguration = new()
                            {
                                Duration = 0,
                                DurationUnit = DurationUnit.Day,
                            },
                            BillingMode = BillingMode.InAdvance,
                            Cadence = UnitCadence.OneTime,
                            CompositePriceFilters =
                            [
                                new()
                                {
                                    Field = CompositePriceFilterField.PriceID,
                                    Operator = CompositePriceFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            ConversionRate = 0,
                            ConversionRateConfig = new SharedUnitConversionRateConfig()
                            {
                                ConversionRateType =
                                    SharedUnitConversionRateConfigConversionRateType.Unit,
                                UnitConfig = new("unit_amount"),
                            },
                            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            CreditAllocation = new()
                            {
                                AllowsRollover = true,
                                Currency = "currency",
                                CustomExpiration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = CustomExpirationDurationUnit.Day,
                                },
                                Filters =
                                [
                                    new()
                                    {
                                        Field = AllocationFilterField.PriceID,
                                        Operator = AllocationFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                LicenseTypeID = "license_type_id",
                            },
                            Currency = "currency",
                            Discount = new PercentageDiscount()
                            {
                                DiscountType = PercentageDiscountDiscountType.Percentage,
                                PercentageDiscountValue = 0.15,
                                AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PercentageDiscountFilterField.PriceID,
                                        Operator = PercentageDiscountFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                Reason = "reason",
                            },
                            ExternalPriceID = "external_price_id",
                            FixedPriceQuantity = 0,
                            InvoiceGroupingKey = "invoice_grouping_key",
                            InvoicingCycleConfiguration = new()
                            {
                                Duration = 0,
                                DurationUnit = DurationUnit.Day,
                            },
                            Item = new() { ID = "id", Name = "name" },
                            Maximum = new()
                            {
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = MaximumFilterField.PriceID,
                                        Operator = MaximumFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                MaximumAmount = "maximum_amount",
                            },
                            MaximumAmount = "maximum_amount",
                            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                            Minimum = new()
                            {
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = MinimumFilterField.PriceID,
                                        Operator = MinimumFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                MinimumAmount = "minimum_amount",
                            },
                            MinimumAmount = "minimum_amount",
                            Name = "name",
                            PlanPhaseOrder = 0,
                            PriceType = UnitPriceType.UsagePrice,
                            ReplacesPriceID = "replaces_price_id",
                            UnitConfig = new()
                            {
                                UnitAmount = "unit_amount",
                                Prorated = true,
                                ScalingFactor = 0,
                            },
                            DimensionalPriceConfiguration = new()
                            {
                                DimensionValues = ["string"],
                                DimensionalPriceGroupID = "dimensional_price_group_id",
                            },
                            LicenseType = new()
                            {
                                ID = "id",
                                GroupingKey = "grouping_key",
                                Name = "name",
                            },
                        },
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        UsageCustomerIds = ["string"],
                        MetricParameterOverrides = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    },
                ],
                RedeemedCoupon = new()
                {
                    CouponID = "coupon_id",
                    EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
                StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = SubscriptionStatus.Active,
                TrialInfo = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
            },
        ];
        PaginationMetadata expectedPaginationMetadata = new()
        {
            HasMore = true,
            NextCursor = "next_cursor",
        };

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
        Assert.Equal(expectedPaginationMetadata, model.PaginationMetadata);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionSubscriptions
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    ActivePlanPhaseOrder = 0,
                    AdjustmentIntervals =
                    [
                        new()
                        {
                            ID = "id",
                            Adjustment = new PlanPhaseUsageDiscountAdjustment()
                            {
                                ID = "id",
                                AdjustmentType =
                                    PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                        Operator =
                                            PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                IsInvoiceLevel = true,
                                PlanPhaseOrder = 0,
                                Reason = "reason",
                                ReplacesAdjustmentID = "replaces_adjustment_id",
                                UsageDiscount = 0,
                            },
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    AutoCollection = true,
                    AutoIssuance = true,
                    BillingCycleAnchorConfiguration = new()
                    {
                        Day = 1,
                        Month = 1,
                        Year = 0,
                    },
                    BillingCycleDay = 1,
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CurrentBillingPeriodEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CurrentBillingPeriodStartDate = DateTimeOffset.Parse(
                        "2019-12-27T18:11:19.117Z"
                    ),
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
                            Children =
                            [
                                new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                            ],
                            Parent = new()
                            {
                                ID = "id",
                                ExternalCustomerID = "external_customer_id",
                            },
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
                    },
                    DefaultInvoiceMemo = "default_invoice_memo",
                    DiscountIntervals =
                    [
                        new AmountDiscountInterval()
                        {
                            AmountDiscount = "amount_discount",
                            AppliesToPriceIntervalIds = ["string"],
                            DiscountType = AmountDiscountIntervalDiscountType.Amount,
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = AmountDiscountIntervalFilterField.PriceID,
                                    Operator = AmountDiscountIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    FixedFeeQuantitySchedule =
                    [
                        new()
                        {
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            PriceID = "price_id",
                            Quantity = 0,
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    InvoicingThreshold = "invoicing_threshold",
                    MaximumIntervals =
                    [
                        new()
                        {
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = MaximumIntervalFilterField.PriceID,
                                    Operator = MaximumIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MaximumAmount = "maximum_amount",
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    MinimumIntervals =
                    [
                        new()
                        {
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = MinimumIntervalFilterField.PriceID,
                                    Operator = MinimumIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MinimumAmount = "minimum_amount",
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Name = "name",
                    NetTerms = 0,
                    PendingSubscriptionChange = new("id"),
                    Plan = new()
                    {
                        ID = "id",
                        Adjustments =
                        [
                            new PlanPhaseUsageDiscountAdjustment()
                            {
                                ID = "id",
                                AdjustmentType =
                                    PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                        Operator =
                                            PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                IsInvoiceLevel = true,
                                PlanPhaseOrder = 0,
                                Reason = "reason",
                                ReplacesAdjustmentID = "replaces_adjustment_id",
                                UsageDiscount = 0,
                            },
                        ],
                        BasePlan = new()
                        {
                            ID = "m2t5akQeh2obwxeU",
                            ExternalPlanID = "m2t5akQeh2obwxeU",
                            Name = "Example plan",
                            BillingEntityID = "billing_entity_id",
                        },
                        BasePlanID = "base_plan_id",
                        BillingEntityID = "billing_entity_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DefaultInvoiceMemo = "default_invoice_memo",
                        Description = "description",
                        Discount = new PercentageDiscount()
                        {
                            DiscountType = PercentageDiscountDiscountType.Percentage,
                            PercentageDiscountValue = 0.15,
                            AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                            Filters =
                            [
                                new()
                                {
                                    Field = PercentageDiscountFilterField.PriceID,
                                    Operator = PercentageDiscountFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            Reason = "reason",
                        },
                        ExternalPlanID = "external_plan_id",
                        HasDraft = true,
                        InvoicingCurrency = "invoicing_currency",
                        Maximum = new()
                        {
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = MaximumFilterField.PriceID,
                                    Operator = MaximumFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MaximumAmount = "maximum_amount",
                        },
                        MaximumAmount = "maximum_amount",
                        Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                        Minimum = new()
                        {
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = MinimumFilterField.PriceID,
                                    Operator = MinimumFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MinimumAmount = "minimum_amount",
                        },
                        MinimumAmount = "minimum_amount",
                        Name = "name",
                        NetTerms = 0,
                        PlanPhases =
                        [
                            new()
                            {
                                ID = "id",
                                Description = "description",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                Duration = 0,
                                DurationUnit = Plans::PlanPlanPhaseDurationUnit.Daily,
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                Order = 0,
                                PriceIds = ["string"],
                            },
                        ],
                        Prices =
                        [
                            new Unit()
                            {
                                ID = "id",
                                BillableMetric = new("id"),
                                BillingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                BillingMode = BillingMode.InAdvance,
                                Cadence = UnitCadence.OneTime,
                                CompositePriceFilters =
                                [
                                    new()
                                    {
                                        Field = CompositePriceFilterField.PriceID,
                                        Operator = CompositePriceFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                ConversionRate = 0,
                                ConversionRateConfig = new SharedUnitConversionRateConfig()
                                {
                                    ConversionRateType =
                                        SharedUnitConversionRateConfigConversionRateType.Unit,
                                    UnitConfig = new("unit_amount"),
                                },
                                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                CreditAllocation = new()
                                {
                                    AllowsRollover = true,
                                    Currency = "currency",
                                    CustomExpiration = new()
                                    {
                                        Duration = 0,
                                        DurationUnit = CustomExpirationDurationUnit.Day,
                                    },
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = AllocationFilterField.PriceID,
                                            Operator = AllocationFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    LicenseTypeID = "license_type_id",
                                },
                                Currency = "currency",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                ExternalPriceID = "external_price_id",
                                FixedPriceQuantity = 0,
                                InvoiceGroupingKey = "invoice_grouping_key",
                                InvoicingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                Item = new() { ID = "id", Name = "name" },
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                PlanPhaseOrder = 0,
                                PriceType = UnitPriceType.UsagePrice,
                                ReplacesPriceID = "replaces_price_id",
                                UnitConfig = new()
                                {
                                    UnitAmount = "unit_amount",
                                    Prorated = true,
                                    ScalingFactor = 0,
                                },
                                DimensionalPriceConfiguration = new()
                                {
                                    DimensionValues = ["string"],
                                    DimensionalPriceGroupID = "dimensional_price_group_id",
                                },
                                LicenseType = new()
                                {
                                    ID = "id",
                                    GroupingKey = "grouping_key",
                                    Name = "name",
                                },
                            },
                        ],
                        Product = new()
                        {
                            ID = "id",
                            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Name = "name",
                        },
                        Status = Plans::PlanStatus.Active,
                        TrialConfig = new()
                        {
                            TrialPeriod = 0,
                            TrialPeriodUnit = Plans::TrialPeriodUnit.Days,
                        },
                        Version = 0,
                    },
                    PriceIntervals =
                    [
                        new()
                        {
                            ID = "id",
                            BillingCycleDay = 0,
                            CanDeferBilling = true,
                            CurrentBillingPeriodEndDate = DateTimeOffset.Parse(
                                "2019-12-27T18:11:19.117Z"
                            ),
                            CurrentBillingPeriodStartDate = DateTimeOffset.Parse(
                                "2019-12-27T18:11:19.117Z"
                            ),
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filter = "filter",
                            FixedFeeQuantityTransitions =
                            [
                                new()
                                {
                                    EffectiveDate = DateTimeOffset.Parse(
                                        "2019-12-27T18:11:19.117Z"
                                    ),
                                    PriceID = "price_id",
                                    Quantity = 0,
                                },
                            ],
                            Price = new Unit()
                            {
                                ID = "id",
                                BillableMetric = new("id"),
                                BillingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                BillingMode = BillingMode.InAdvance,
                                Cadence = UnitCadence.OneTime,
                                CompositePriceFilters =
                                [
                                    new()
                                    {
                                        Field = CompositePriceFilterField.PriceID,
                                        Operator = CompositePriceFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                ConversionRate = 0,
                                ConversionRateConfig = new SharedUnitConversionRateConfig()
                                {
                                    ConversionRateType =
                                        SharedUnitConversionRateConfigConversionRateType.Unit,
                                    UnitConfig = new("unit_amount"),
                                },
                                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                CreditAllocation = new()
                                {
                                    AllowsRollover = true,
                                    Currency = "currency",
                                    CustomExpiration = new()
                                    {
                                        Duration = 0,
                                        DurationUnit = CustomExpirationDurationUnit.Day,
                                    },
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = AllocationFilterField.PriceID,
                                            Operator = AllocationFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    LicenseTypeID = "license_type_id",
                                },
                                Currency = "currency",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                ExternalPriceID = "external_price_id",
                                FixedPriceQuantity = 0,
                                InvoiceGroupingKey = "invoice_grouping_key",
                                InvoicingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                Item = new() { ID = "id", Name = "name" },
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                PlanPhaseOrder = 0,
                                PriceType = UnitPriceType.UsagePrice,
                                ReplacesPriceID = "replaces_price_id",
                                UnitConfig = new()
                                {
                                    UnitAmount = "unit_amount",
                                    Prorated = true,
                                    ScalingFactor = 0,
                                },
                                DimensionalPriceConfiguration = new()
                                {
                                    DimensionValues = ["string"],
                                    DimensionalPriceGroupID = "dimensional_price_group_id",
                                },
                                LicenseType = new()
                                {
                                    ID = "id",
                                    GroupingKey = "grouping_key",
                                    Name = "name",
                                },
                            },
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            UsageCustomerIds = ["string"],
                            MetricParameterOverrides = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        },
                    ],
                    RedeemedCoupon = new()
                    {
                        CouponID = "coupon_id",
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                    StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Status = SubscriptionStatus.Active,
                    TrialInfo = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionSubscriptions>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionSubscriptions
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    ActivePlanPhaseOrder = 0,
                    AdjustmentIntervals =
                    [
                        new()
                        {
                            ID = "id",
                            Adjustment = new PlanPhaseUsageDiscountAdjustment()
                            {
                                ID = "id",
                                AdjustmentType =
                                    PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                        Operator =
                                            PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                IsInvoiceLevel = true,
                                PlanPhaseOrder = 0,
                                Reason = "reason",
                                ReplacesAdjustmentID = "replaces_adjustment_id",
                                UsageDiscount = 0,
                            },
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    AutoCollection = true,
                    AutoIssuance = true,
                    BillingCycleAnchorConfiguration = new()
                    {
                        Day = 1,
                        Month = 1,
                        Year = 0,
                    },
                    BillingCycleDay = 1,
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CurrentBillingPeriodEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CurrentBillingPeriodStartDate = DateTimeOffset.Parse(
                        "2019-12-27T18:11:19.117Z"
                    ),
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
                            Children =
                            [
                                new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                            ],
                            Parent = new()
                            {
                                ID = "id",
                                ExternalCustomerID = "external_customer_id",
                            },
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
                    },
                    DefaultInvoiceMemo = "default_invoice_memo",
                    DiscountIntervals =
                    [
                        new AmountDiscountInterval()
                        {
                            AmountDiscount = "amount_discount",
                            AppliesToPriceIntervalIds = ["string"],
                            DiscountType = AmountDiscountIntervalDiscountType.Amount,
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = AmountDiscountIntervalFilterField.PriceID,
                                    Operator = AmountDiscountIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    FixedFeeQuantitySchedule =
                    [
                        new()
                        {
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            PriceID = "price_id",
                            Quantity = 0,
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    InvoicingThreshold = "invoicing_threshold",
                    MaximumIntervals =
                    [
                        new()
                        {
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = MaximumIntervalFilterField.PriceID,
                                    Operator = MaximumIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MaximumAmount = "maximum_amount",
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    MinimumIntervals =
                    [
                        new()
                        {
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = MinimumIntervalFilterField.PriceID,
                                    Operator = MinimumIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MinimumAmount = "minimum_amount",
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Name = "name",
                    NetTerms = 0,
                    PendingSubscriptionChange = new("id"),
                    Plan = new()
                    {
                        ID = "id",
                        Adjustments =
                        [
                            new PlanPhaseUsageDiscountAdjustment()
                            {
                                ID = "id",
                                AdjustmentType =
                                    PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                        Operator =
                                            PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                IsInvoiceLevel = true,
                                PlanPhaseOrder = 0,
                                Reason = "reason",
                                ReplacesAdjustmentID = "replaces_adjustment_id",
                                UsageDiscount = 0,
                            },
                        ],
                        BasePlan = new()
                        {
                            ID = "m2t5akQeh2obwxeU",
                            ExternalPlanID = "m2t5akQeh2obwxeU",
                            Name = "Example plan",
                            BillingEntityID = "billing_entity_id",
                        },
                        BasePlanID = "base_plan_id",
                        BillingEntityID = "billing_entity_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DefaultInvoiceMemo = "default_invoice_memo",
                        Description = "description",
                        Discount = new PercentageDiscount()
                        {
                            DiscountType = PercentageDiscountDiscountType.Percentage,
                            PercentageDiscountValue = 0.15,
                            AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                            Filters =
                            [
                                new()
                                {
                                    Field = PercentageDiscountFilterField.PriceID,
                                    Operator = PercentageDiscountFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            Reason = "reason",
                        },
                        ExternalPlanID = "external_plan_id",
                        HasDraft = true,
                        InvoicingCurrency = "invoicing_currency",
                        Maximum = new()
                        {
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = MaximumFilterField.PriceID,
                                    Operator = MaximumFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MaximumAmount = "maximum_amount",
                        },
                        MaximumAmount = "maximum_amount",
                        Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                        Minimum = new()
                        {
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = MinimumFilterField.PriceID,
                                    Operator = MinimumFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MinimumAmount = "minimum_amount",
                        },
                        MinimumAmount = "minimum_amount",
                        Name = "name",
                        NetTerms = 0,
                        PlanPhases =
                        [
                            new()
                            {
                                ID = "id",
                                Description = "description",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                Duration = 0,
                                DurationUnit = Plans::PlanPlanPhaseDurationUnit.Daily,
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                Order = 0,
                                PriceIds = ["string"],
                            },
                        ],
                        Prices =
                        [
                            new Unit()
                            {
                                ID = "id",
                                BillableMetric = new("id"),
                                BillingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                BillingMode = BillingMode.InAdvance,
                                Cadence = UnitCadence.OneTime,
                                CompositePriceFilters =
                                [
                                    new()
                                    {
                                        Field = CompositePriceFilterField.PriceID,
                                        Operator = CompositePriceFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                ConversionRate = 0,
                                ConversionRateConfig = new SharedUnitConversionRateConfig()
                                {
                                    ConversionRateType =
                                        SharedUnitConversionRateConfigConversionRateType.Unit,
                                    UnitConfig = new("unit_amount"),
                                },
                                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                CreditAllocation = new()
                                {
                                    AllowsRollover = true,
                                    Currency = "currency",
                                    CustomExpiration = new()
                                    {
                                        Duration = 0,
                                        DurationUnit = CustomExpirationDurationUnit.Day,
                                    },
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = AllocationFilterField.PriceID,
                                            Operator = AllocationFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    LicenseTypeID = "license_type_id",
                                },
                                Currency = "currency",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                ExternalPriceID = "external_price_id",
                                FixedPriceQuantity = 0,
                                InvoiceGroupingKey = "invoice_grouping_key",
                                InvoicingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                Item = new() { ID = "id", Name = "name" },
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                PlanPhaseOrder = 0,
                                PriceType = UnitPriceType.UsagePrice,
                                ReplacesPriceID = "replaces_price_id",
                                UnitConfig = new()
                                {
                                    UnitAmount = "unit_amount",
                                    Prorated = true,
                                    ScalingFactor = 0,
                                },
                                DimensionalPriceConfiguration = new()
                                {
                                    DimensionValues = ["string"],
                                    DimensionalPriceGroupID = "dimensional_price_group_id",
                                },
                                LicenseType = new()
                                {
                                    ID = "id",
                                    GroupingKey = "grouping_key",
                                    Name = "name",
                                },
                            },
                        ],
                        Product = new()
                        {
                            ID = "id",
                            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Name = "name",
                        },
                        Status = Plans::PlanStatus.Active,
                        TrialConfig = new()
                        {
                            TrialPeriod = 0,
                            TrialPeriodUnit = Plans::TrialPeriodUnit.Days,
                        },
                        Version = 0,
                    },
                    PriceIntervals =
                    [
                        new()
                        {
                            ID = "id",
                            BillingCycleDay = 0,
                            CanDeferBilling = true,
                            CurrentBillingPeriodEndDate = DateTimeOffset.Parse(
                                "2019-12-27T18:11:19.117Z"
                            ),
                            CurrentBillingPeriodStartDate = DateTimeOffset.Parse(
                                "2019-12-27T18:11:19.117Z"
                            ),
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filter = "filter",
                            FixedFeeQuantityTransitions =
                            [
                                new()
                                {
                                    EffectiveDate = DateTimeOffset.Parse(
                                        "2019-12-27T18:11:19.117Z"
                                    ),
                                    PriceID = "price_id",
                                    Quantity = 0,
                                },
                            ],
                            Price = new Unit()
                            {
                                ID = "id",
                                BillableMetric = new("id"),
                                BillingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                BillingMode = BillingMode.InAdvance,
                                Cadence = UnitCadence.OneTime,
                                CompositePriceFilters =
                                [
                                    new()
                                    {
                                        Field = CompositePriceFilterField.PriceID,
                                        Operator = CompositePriceFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                ConversionRate = 0,
                                ConversionRateConfig = new SharedUnitConversionRateConfig()
                                {
                                    ConversionRateType =
                                        SharedUnitConversionRateConfigConversionRateType.Unit,
                                    UnitConfig = new("unit_amount"),
                                },
                                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                CreditAllocation = new()
                                {
                                    AllowsRollover = true,
                                    Currency = "currency",
                                    CustomExpiration = new()
                                    {
                                        Duration = 0,
                                        DurationUnit = CustomExpirationDurationUnit.Day,
                                    },
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = AllocationFilterField.PriceID,
                                            Operator = AllocationFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    LicenseTypeID = "license_type_id",
                                },
                                Currency = "currency",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                ExternalPriceID = "external_price_id",
                                FixedPriceQuantity = 0,
                                InvoiceGroupingKey = "invoice_grouping_key",
                                InvoicingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                Item = new() { ID = "id", Name = "name" },
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                PlanPhaseOrder = 0,
                                PriceType = UnitPriceType.UsagePrice,
                                ReplacesPriceID = "replaces_price_id",
                                UnitConfig = new()
                                {
                                    UnitAmount = "unit_amount",
                                    Prorated = true,
                                    ScalingFactor = 0,
                                },
                                DimensionalPriceConfiguration = new()
                                {
                                    DimensionValues = ["string"],
                                    DimensionalPriceGroupID = "dimensional_price_group_id",
                                },
                                LicenseType = new()
                                {
                                    ID = "id",
                                    GroupingKey = "grouping_key",
                                    Name = "name",
                                },
                            },
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            UsageCustomerIds = ["string"],
                            MetricParameterOverrides = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        },
                    ],
                    RedeemedCoupon = new()
                    {
                        CouponID = "coupon_id",
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                    StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Status = SubscriptionStatus.Active,
                    TrialInfo = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionSubscriptions>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Subscription> expectedData =
        [
            new()
            {
                ID = "id",
                ActivePlanPhaseOrder = 0,
                AdjustmentIntervals =
                [
                    new()
                    {
                        ID = "id",
                        Adjustment = new PlanPhaseUsageDiscountAdjustment()
                        {
                            ID = "id",
                            AdjustmentType =
                                PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                    Operator =
                                        PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            IsInvoiceLevel = true,
                            PlanPhaseOrder = 0,
                            Reason = "reason",
                            ReplacesAdjustmentID = "replaces_adjustment_id",
                            UsageDiscount = 0,
                        },
                        AppliesToPriceIntervalIds = ["string"],
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                AutoCollection = true,
                AutoIssuance = true,
                BillingCycleAnchorConfiguration = new()
                {
                    Day = 1,
                    Month = 1,
                    Year = 0,
                },
                BillingCycleDay = 1,
                BillingEntityID = "billing_entity_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CurrentBillingPeriodEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CurrentBillingPeriodStartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
                        Children =
                        [
                            new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                        ],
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
                },
                DefaultInvoiceMemo = "default_invoice_memo",
                DiscountIntervals =
                [
                    new AmountDiscountInterval()
                    {
                        AmountDiscount = "amount_discount",
                        AppliesToPriceIntervalIds = ["string"],
                        DiscountType = AmountDiscountIntervalDiscountType.Amount,
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Filters =
                        [
                            new()
                            {
                                Field = AmountDiscountIntervalFilterField.PriceID,
                                Operator = AmountDiscountIntervalFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                FixedFeeQuantitySchedule =
                [
                    new()
                    {
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PriceID = "price_id",
                        Quantity = 0,
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                InvoicingThreshold = "invoicing_threshold",
                MaximumIntervals =
                [
                    new()
                    {
                        AppliesToPriceIntervalIds = ["string"],
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Filters =
                        [
                            new()
                            {
                                Field = MaximumIntervalFilterField.PriceID,
                                Operator = MaximumIntervalFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        MaximumAmount = "maximum_amount",
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                MinimumIntervals =
                [
                    new()
                    {
                        AppliesToPriceIntervalIds = ["string"],
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Filters =
                        [
                            new()
                            {
                                Field = MinimumIntervalFilterField.PriceID,
                                Operator = MinimumIntervalFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        MinimumAmount = "minimum_amount",
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                Name = "name",
                NetTerms = 0,
                PendingSubscriptionChange = new("id"),
                Plan = new()
                {
                    ID = "id",
                    Adjustments =
                    [
                        new PlanPhaseUsageDiscountAdjustment()
                        {
                            ID = "id",
                            AdjustmentType =
                                PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                    Operator =
                                        PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            IsInvoiceLevel = true,
                            PlanPhaseOrder = 0,
                            Reason = "reason",
                            ReplacesAdjustmentID = "replaces_adjustment_id",
                            UsageDiscount = 0,
                        },
                    ],
                    BasePlan = new()
                    {
                        ID = "m2t5akQeh2obwxeU",
                        ExternalPlanID = "m2t5akQeh2obwxeU",
                        Name = "Example plan",
                        BillingEntityID = "billing_entity_id",
                    },
                    BasePlanID = "base_plan_id",
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DefaultInvoiceMemo = "default_invoice_memo",
                    Description = "description",
                    Discount = new PercentageDiscount()
                    {
                        DiscountType = PercentageDiscountDiscountType.Percentage,
                        PercentageDiscountValue = 0.15,
                        AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                        Filters =
                        [
                            new()
                            {
                                Field = PercentageDiscountFilterField.PriceID,
                                Operator = PercentageDiscountFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        Reason = "reason",
                    },
                    ExternalPlanID = "external_plan_id",
                    HasDraft = true,
                    InvoicingCurrency = "invoicing_currency",
                    Maximum = new()
                    {
                        AppliesToPriceIds = ["string"],
                        Filters =
                        [
                            new()
                            {
                                Field = MaximumFilterField.PriceID,
                                Operator = MaximumFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        MaximumAmount = "maximum_amount",
                    },
                    MaximumAmount = "maximum_amount",
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    Minimum = new()
                    {
                        AppliesToPriceIds = ["string"],
                        Filters =
                        [
                            new()
                            {
                                Field = MinimumFilterField.PriceID,
                                Operator = MinimumFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        MinimumAmount = "minimum_amount",
                    },
                    MinimumAmount = "minimum_amount",
                    Name = "name",
                    NetTerms = 0,
                    PlanPhases =
                    [
                        new()
                        {
                            ID = "id",
                            Description = "description",
                            Discount = new PercentageDiscount()
                            {
                                DiscountType = PercentageDiscountDiscountType.Percentage,
                                PercentageDiscountValue = 0.15,
                                AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PercentageDiscountFilterField.PriceID,
                                        Operator = PercentageDiscountFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                Reason = "reason",
                            },
                            Duration = 0,
                            DurationUnit = Plans::PlanPlanPhaseDurationUnit.Daily,
                            Maximum = new()
                            {
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = MaximumFilterField.PriceID,
                                        Operator = MaximumFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                MaximumAmount = "maximum_amount",
                            },
                            MaximumAmount = "maximum_amount",
                            Minimum = new()
                            {
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = MinimumFilterField.PriceID,
                                        Operator = MinimumFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                MinimumAmount = "minimum_amount",
                            },
                            MinimumAmount = "minimum_amount",
                            Name = "name",
                            Order = 0,
                            PriceIds = ["string"],
                        },
                    ],
                    Prices =
                    [
                        new Unit()
                        {
                            ID = "id",
                            BillableMetric = new("id"),
                            BillingCycleConfiguration = new()
                            {
                                Duration = 0,
                                DurationUnit = DurationUnit.Day,
                            },
                            BillingMode = BillingMode.InAdvance,
                            Cadence = UnitCadence.OneTime,
                            CompositePriceFilters =
                            [
                                new()
                                {
                                    Field = CompositePriceFilterField.PriceID,
                                    Operator = CompositePriceFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            ConversionRate = 0,
                            ConversionRateConfig = new SharedUnitConversionRateConfig()
                            {
                                ConversionRateType =
                                    SharedUnitConversionRateConfigConversionRateType.Unit,
                                UnitConfig = new("unit_amount"),
                            },
                            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            CreditAllocation = new()
                            {
                                AllowsRollover = true,
                                Currency = "currency",
                                CustomExpiration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = CustomExpirationDurationUnit.Day,
                                },
                                Filters =
                                [
                                    new()
                                    {
                                        Field = AllocationFilterField.PriceID,
                                        Operator = AllocationFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                LicenseTypeID = "license_type_id",
                            },
                            Currency = "currency",
                            Discount = new PercentageDiscount()
                            {
                                DiscountType = PercentageDiscountDiscountType.Percentage,
                                PercentageDiscountValue = 0.15,
                                AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PercentageDiscountFilterField.PriceID,
                                        Operator = PercentageDiscountFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                Reason = "reason",
                            },
                            ExternalPriceID = "external_price_id",
                            FixedPriceQuantity = 0,
                            InvoiceGroupingKey = "invoice_grouping_key",
                            InvoicingCycleConfiguration = new()
                            {
                                Duration = 0,
                                DurationUnit = DurationUnit.Day,
                            },
                            Item = new() { ID = "id", Name = "name" },
                            Maximum = new()
                            {
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = MaximumFilterField.PriceID,
                                        Operator = MaximumFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                MaximumAmount = "maximum_amount",
                            },
                            MaximumAmount = "maximum_amount",
                            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                            Minimum = new()
                            {
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = MinimumFilterField.PriceID,
                                        Operator = MinimumFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                MinimumAmount = "minimum_amount",
                            },
                            MinimumAmount = "minimum_amount",
                            Name = "name",
                            PlanPhaseOrder = 0,
                            PriceType = UnitPriceType.UsagePrice,
                            ReplacesPriceID = "replaces_price_id",
                            UnitConfig = new()
                            {
                                UnitAmount = "unit_amount",
                                Prorated = true,
                                ScalingFactor = 0,
                            },
                            DimensionalPriceConfiguration = new()
                            {
                                DimensionValues = ["string"],
                                DimensionalPriceGroupID = "dimensional_price_group_id",
                            },
                            LicenseType = new()
                            {
                                ID = "id",
                                GroupingKey = "grouping_key",
                                Name = "name",
                            },
                        },
                    ],
                    Product = new()
                    {
                        ID = "id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                    },
                    Status = Plans::PlanStatus.Active,
                    TrialConfig = new()
                    {
                        TrialPeriod = 0,
                        TrialPeriodUnit = Plans::TrialPeriodUnit.Days,
                    },
                    Version = 0,
                },
                PriceIntervals =
                [
                    new()
                    {
                        ID = "id",
                        BillingCycleDay = 0,
                        CanDeferBilling = true,
                        CurrentBillingPeriodEndDate = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        CurrentBillingPeriodStartDate = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Filter = "filter",
                        FixedFeeQuantityTransitions =
                        [
                            new()
                            {
                                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                PriceID = "price_id",
                                Quantity = 0,
                            },
                        ],
                        Price = new Unit()
                        {
                            ID = "id",
                            BillableMetric = new("id"),
                            BillingCycleConfiguration = new()
                            {
                                Duration = 0,
                                DurationUnit = DurationUnit.Day,
                            },
                            BillingMode = BillingMode.InAdvance,
                            Cadence = UnitCadence.OneTime,
                            CompositePriceFilters =
                            [
                                new()
                                {
                                    Field = CompositePriceFilterField.PriceID,
                                    Operator = CompositePriceFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            ConversionRate = 0,
                            ConversionRateConfig = new SharedUnitConversionRateConfig()
                            {
                                ConversionRateType =
                                    SharedUnitConversionRateConfigConversionRateType.Unit,
                                UnitConfig = new("unit_amount"),
                            },
                            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            CreditAllocation = new()
                            {
                                AllowsRollover = true,
                                Currency = "currency",
                                CustomExpiration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = CustomExpirationDurationUnit.Day,
                                },
                                Filters =
                                [
                                    new()
                                    {
                                        Field = AllocationFilterField.PriceID,
                                        Operator = AllocationFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                LicenseTypeID = "license_type_id",
                            },
                            Currency = "currency",
                            Discount = new PercentageDiscount()
                            {
                                DiscountType = PercentageDiscountDiscountType.Percentage,
                                PercentageDiscountValue = 0.15,
                                AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PercentageDiscountFilterField.PriceID,
                                        Operator = PercentageDiscountFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                Reason = "reason",
                            },
                            ExternalPriceID = "external_price_id",
                            FixedPriceQuantity = 0,
                            InvoiceGroupingKey = "invoice_grouping_key",
                            InvoicingCycleConfiguration = new()
                            {
                                Duration = 0,
                                DurationUnit = DurationUnit.Day,
                            },
                            Item = new() { ID = "id", Name = "name" },
                            Maximum = new()
                            {
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = MaximumFilterField.PriceID,
                                        Operator = MaximumFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                MaximumAmount = "maximum_amount",
                            },
                            MaximumAmount = "maximum_amount",
                            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                            Minimum = new()
                            {
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = MinimumFilterField.PriceID,
                                        Operator = MinimumFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                MinimumAmount = "minimum_amount",
                            },
                            MinimumAmount = "minimum_amount",
                            Name = "name",
                            PlanPhaseOrder = 0,
                            PriceType = UnitPriceType.UsagePrice,
                            ReplacesPriceID = "replaces_price_id",
                            UnitConfig = new()
                            {
                                UnitAmount = "unit_amount",
                                Prorated = true,
                                ScalingFactor = 0,
                            },
                            DimensionalPriceConfiguration = new()
                            {
                                DimensionValues = ["string"],
                                DimensionalPriceGroupID = "dimensional_price_group_id",
                            },
                            LicenseType = new()
                            {
                                ID = "id",
                                GroupingKey = "grouping_key",
                                Name = "name",
                            },
                        },
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        UsageCustomerIds = ["string"],
                        MetricParameterOverrides = new Dictionary<string, JsonElement>()
                        {
                            { "foo", JsonSerializer.SerializeToElement("bar") },
                        },
                    },
                ],
                RedeemedCoupon = new()
                {
                    CouponID = "coupon_id",
                    EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
                StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = SubscriptionStatus.Active,
                TrialInfo = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
            },
        ];
        PaginationMetadata expectedPaginationMetadata = new()
        {
            HasMore = true,
            NextCursor = "next_cursor",
        };

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
        Assert.Equal(expectedPaginationMetadata, deserialized.PaginationMetadata);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SubscriptionSubscriptions
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    ActivePlanPhaseOrder = 0,
                    AdjustmentIntervals =
                    [
                        new()
                        {
                            ID = "id",
                            Adjustment = new PlanPhaseUsageDiscountAdjustment()
                            {
                                ID = "id",
                                AdjustmentType =
                                    PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                        Operator =
                                            PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                IsInvoiceLevel = true,
                                PlanPhaseOrder = 0,
                                Reason = "reason",
                                ReplacesAdjustmentID = "replaces_adjustment_id",
                                UsageDiscount = 0,
                            },
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    AutoCollection = true,
                    AutoIssuance = true,
                    BillingCycleAnchorConfiguration = new()
                    {
                        Day = 1,
                        Month = 1,
                        Year = 0,
                    },
                    BillingCycleDay = 1,
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CurrentBillingPeriodEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CurrentBillingPeriodStartDate = DateTimeOffset.Parse(
                        "2019-12-27T18:11:19.117Z"
                    ),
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
                            Children =
                            [
                                new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                            ],
                            Parent = new()
                            {
                                ID = "id",
                                ExternalCustomerID = "external_customer_id",
                            },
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
                    },
                    DefaultInvoiceMemo = "default_invoice_memo",
                    DiscountIntervals =
                    [
                        new AmountDiscountInterval()
                        {
                            AmountDiscount = "amount_discount",
                            AppliesToPriceIntervalIds = ["string"],
                            DiscountType = AmountDiscountIntervalDiscountType.Amount,
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = AmountDiscountIntervalFilterField.PriceID,
                                    Operator = AmountDiscountIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    FixedFeeQuantitySchedule =
                    [
                        new()
                        {
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            PriceID = "price_id",
                            Quantity = 0,
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    InvoicingThreshold = "invoicing_threshold",
                    MaximumIntervals =
                    [
                        new()
                        {
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = MaximumIntervalFilterField.PriceID,
                                    Operator = MaximumIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MaximumAmount = "maximum_amount",
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    MinimumIntervals =
                    [
                        new()
                        {
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = MinimumIntervalFilterField.PriceID,
                                    Operator = MinimumIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MinimumAmount = "minimum_amount",
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Name = "name",
                    NetTerms = 0,
                    PendingSubscriptionChange = new("id"),
                    Plan = new()
                    {
                        ID = "id",
                        Adjustments =
                        [
                            new PlanPhaseUsageDiscountAdjustment()
                            {
                                ID = "id",
                                AdjustmentType =
                                    PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                        Operator =
                                            PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                IsInvoiceLevel = true,
                                PlanPhaseOrder = 0,
                                Reason = "reason",
                                ReplacesAdjustmentID = "replaces_adjustment_id",
                                UsageDiscount = 0,
                            },
                        ],
                        BasePlan = new()
                        {
                            ID = "m2t5akQeh2obwxeU",
                            ExternalPlanID = "m2t5akQeh2obwxeU",
                            Name = "Example plan",
                            BillingEntityID = "billing_entity_id",
                        },
                        BasePlanID = "base_plan_id",
                        BillingEntityID = "billing_entity_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DefaultInvoiceMemo = "default_invoice_memo",
                        Description = "description",
                        Discount = new PercentageDiscount()
                        {
                            DiscountType = PercentageDiscountDiscountType.Percentage,
                            PercentageDiscountValue = 0.15,
                            AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                            Filters =
                            [
                                new()
                                {
                                    Field = PercentageDiscountFilterField.PriceID,
                                    Operator = PercentageDiscountFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            Reason = "reason",
                        },
                        ExternalPlanID = "external_plan_id",
                        HasDraft = true,
                        InvoicingCurrency = "invoicing_currency",
                        Maximum = new()
                        {
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = MaximumFilterField.PriceID,
                                    Operator = MaximumFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MaximumAmount = "maximum_amount",
                        },
                        MaximumAmount = "maximum_amount",
                        Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                        Minimum = new()
                        {
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = MinimumFilterField.PriceID,
                                    Operator = MinimumFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MinimumAmount = "minimum_amount",
                        },
                        MinimumAmount = "minimum_amount",
                        Name = "name",
                        NetTerms = 0,
                        PlanPhases =
                        [
                            new()
                            {
                                ID = "id",
                                Description = "description",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                Duration = 0,
                                DurationUnit = Plans::PlanPlanPhaseDurationUnit.Daily,
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                Order = 0,
                                PriceIds = ["string"],
                            },
                        ],
                        Prices =
                        [
                            new Unit()
                            {
                                ID = "id",
                                BillableMetric = new("id"),
                                BillingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                BillingMode = BillingMode.InAdvance,
                                Cadence = UnitCadence.OneTime,
                                CompositePriceFilters =
                                [
                                    new()
                                    {
                                        Field = CompositePriceFilterField.PriceID,
                                        Operator = CompositePriceFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                ConversionRate = 0,
                                ConversionRateConfig = new SharedUnitConversionRateConfig()
                                {
                                    ConversionRateType =
                                        SharedUnitConversionRateConfigConversionRateType.Unit,
                                    UnitConfig = new("unit_amount"),
                                },
                                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                CreditAllocation = new()
                                {
                                    AllowsRollover = true,
                                    Currency = "currency",
                                    CustomExpiration = new()
                                    {
                                        Duration = 0,
                                        DurationUnit = CustomExpirationDurationUnit.Day,
                                    },
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = AllocationFilterField.PriceID,
                                            Operator = AllocationFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    LicenseTypeID = "license_type_id",
                                },
                                Currency = "currency",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                ExternalPriceID = "external_price_id",
                                FixedPriceQuantity = 0,
                                InvoiceGroupingKey = "invoice_grouping_key",
                                InvoicingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                Item = new() { ID = "id", Name = "name" },
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                PlanPhaseOrder = 0,
                                PriceType = UnitPriceType.UsagePrice,
                                ReplacesPriceID = "replaces_price_id",
                                UnitConfig = new()
                                {
                                    UnitAmount = "unit_amount",
                                    Prorated = true,
                                    ScalingFactor = 0,
                                },
                                DimensionalPriceConfiguration = new()
                                {
                                    DimensionValues = ["string"],
                                    DimensionalPriceGroupID = "dimensional_price_group_id",
                                },
                                LicenseType = new()
                                {
                                    ID = "id",
                                    GroupingKey = "grouping_key",
                                    Name = "name",
                                },
                            },
                        ],
                        Product = new()
                        {
                            ID = "id",
                            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Name = "name",
                        },
                        Status = Plans::PlanStatus.Active,
                        TrialConfig = new()
                        {
                            TrialPeriod = 0,
                            TrialPeriodUnit = Plans::TrialPeriodUnit.Days,
                        },
                        Version = 0,
                    },
                    PriceIntervals =
                    [
                        new()
                        {
                            ID = "id",
                            BillingCycleDay = 0,
                            CanDeferBilling = true,
                            CurrentBillingPeriodEndDate = DateTimeOffset.Parse(
                                "2019-12-27T18:11:19.117Z"
                            ),
                            CurrentBillingPeriodStartDate = DateTimeOffset.Parse(
                                "2019-12-27T18:11:19.117Z"
                            ),
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filter = "filter",
                            FixedFeeQuantityTransitions =
                            [
                                new()
                                {
                                    EffectiveDate = DateTimeOffset.Parse(
                                        "2019-12-27T18:11:19.117Z"
                                    ),
                                    PriceID = "price_id",
                                    Quantity = 0,
                                },
                            ],
                            Price = new Unit()
                            {
                                ID = "id",
                                BillableMetric = new("id"),
                                BillingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                BillingMode = BillingMode.InAdvance,
                                Cadence = UnitCadence.OneTime,
                                CompositePriceFilters =
                                [
                                    new()
                                    {
                                        Field = CompositePriceFilterField.PriceID,
                                        Operator = CompositePriceFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                ConversionRate = 0,
                                ConversionRateConfig = new SharedUnitConversionRateConfig()
                                {
                                    ConversionRateType =
                                        SharedUnitConversionRateConfigConversionRateType.Unit,
                                    UnitConfig = new("unit_amount"),
                                },
                                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                CreditAllocation = new()
                                {
                                    AllowsRollover = true,
                                    Currency = "currency",
                                    CustomExpiration = new()
                                    {
                                        Duration = 0,
                                        DurationUnit = CustomExpirationDurationUnit.Day,
                                    },
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = AllocationFilterField.PriceID,
                                            Operator = AllocationFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    LicenseTypeID = "license_type_id",
                                },
                                Currency = "currency",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                ExternalPriceID = "external_price_id",
                                FixedPriceQuantity = 0,
                                InvoiceGroupingKey = "invoice_grouping_key",
                                InvoicingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                Item = new() { ID = "id", Name = "name" },
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                PlanPhaseOrder = 0,
                                PriceType = UnitPriceType.UsagePrice,
                                ReplacesPriceID = "replaces_price_id",
                                UnitConfig = new()
                                {
                                    UnitAmount = "unit_amount",
                                    Prorated = true,
                                    ScalingFactor = 0,
                                },
                                DimensionalPriceConfiguration = new()
                                {
                                    DimensionValues = ["string"],
                                    DimensionalPriceGroupID = "dimensional_price_group_id",
                                },
                                LicenseType = new()
                                {
                                    ID = "id",
                                    GroupingKey = "grouping_key",
                                    Name = "name",
                                },
                            },
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            UsageCustomerIds = ["string"],
                            MetricParameterOverrides = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        },
                    ],
                    RedeemedCoupon = new()
                    {
                        CouponID = "coupon_id",
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                    StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Status = SubscriptionStatus.Active,
                    TrialInfo = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionSubscriptions
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    ActivePlanPhaseOrder = 0,
                    AdjustmentIntervals =
                    [
                        new()
                        {
                            ID = "id",
                            Adjustment = new PlanPhaseUsageDiscountAdjustment()
                            {
                                ID = "id",
                                AdjustmentType =
                                    PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                        Operator =
                                            PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                IsInvoiceLevel = true,
                                PlanPhaseOrder = 0,
                                Reason = "reason",
                                ReplacesAdjustmentID = "replaces_adjustment_id",
                                UsageDiscount = 0,
                            },
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    AutoCollection = true,
                    AutoIssuance = true,
                    BillingCycleAnchorConfiguration = new()
                    {
                        Day = 1,
                        Month = 1,
                        Year = 0,
                    },
                    BillingCycleDay = 1,
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CurrentBillingPeriodEndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CurrentBillingPeriodStartDate = DateTimeOffset.Parse(
                        "2019-12-27T18:11:19.117Z"
                    ),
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
                            Children =
                            [
                                new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                            ],
                            Parent = new()
                            {
                                ID = "id",
                                ExternalCustomerID = "external_customer_id",
                            },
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
                    },
                    DefaultInvoiceMemo = "default_invoice_memo",
                    DiscountIntervals =
                    [
                        new AmountDiscountInterval()
                        {
                            AmountDiscount = "amount_discount",
                            AppliesToPriceIntervalIds = ["string"],
                            DiscountType = AmountDiscountIntervalDiscountType.Amount,
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = AmountDiscountIntervalFilterField.PriceID,
                                    Operator = AmountDiscountIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    FixedFeeQuantitySchedule =
                    [
                        new()
                        {
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            PriceID = "price_id",
                            Quantity = 0,
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    InvoicingThreshold = "invoicing_threshold",
                    MaximumIntervals =
                    [
                        new()
                        {
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = MaximumIntervalFilterField.PriceID,
                                    Operator = MaximumIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MaximumAmount = "maximum_amount",
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                    MinimumIntervals =
                    [
                        new()
                        {
                            AppliesToPriceIntervalIds = ["string"],
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filters =
                            [
                                new()
                                {
                                    Field = MinimumIntervalFilterField.PriceID,
                                    Operator = MinimumIntervalFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MinimumAmount = "minimum_amount",
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        },
                    ],
                    Name = "name",
                    NetTerms = 0,
                    PendingSubscriptionChange = new("id"),
                    Plan = new()
                    {
                        ID = "id",
                        Adjustments =
                        [
                            new PlanPhaseUsageDiscountAdjustment()
                            {
                                ID = "id",
                                AdjustmentType =
                                    PlanPhaseUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                                AppliesToPriceIds = ["string"],
                                Filters =
                                [
                                    new()
                                    {
                                        Field = PlanPhaseUsageDiscountAdjustmentFilterField.PriceID,
                                        Operator =
                                            PlanPhaseUsageDiscountAdjustmentFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                IsInvoiceLevel = true,
                                PlanPhaseOrder = 0,
                                Reason = "reason",
                                ReplacesAdjustmentID = "replaces_adjustment_id",
                                UsageDiscount = 0,
                            },
                        ],
                        BasePlan = new()
                        {
                            ID = "m2t5akQeh2obwxeU",
                            ExternalPlanID = "m2t5akQeh2obwxeU",
                            Name = "Example plan",
                            BillingEntityID = "billing_entity_id",
                        },
                        BasePlanID = "base_plan_id",
                        BillingEntityID = "billing_entity_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DefaultInvoiceMemo = "default_invoice_memo",
                        Description = "description",
                        Discount = new PercentageDiscount()
                        {
                            DiscountType = PercentageDiscountDiscountType.Percentage,
                            PercentageDiscountValue = 0.15,
                            AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                            Filters =
                            [
                                new()
                                {
                                    Field = PercentageDiscountFilterField.PriceID,
                                    Operator = PercentageDiscountFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            Reason = "reason",
                        },
                        ExternalPlanID = "external_plan_id",
                        HasDraft = true,
                        InvoicingCurrency = "invoicing_currency",
                        Maximum = new()
                        {
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = MaximumFilterField.PriceID,
                                    Operator = MaximumFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MaximumAmount = "maximum_amount",
                        },
                        MaximumAmount = "maximum_amount",
                        Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                        Minimum = new()
                        {
                            AppliesToPriceIds = ["string"],
                            Filters =
                            [
                                new()
                                {
                                    Field = MinimumFilterField.PriceID,
                                    Operator = MinimumFilterOperator.Includes,
                                    Values = ["string"],
                                },
                            ],
                            MinimumAmount = "minimum_amount",
                        },
                        MinimumAmount = "minimum_amount",
                        Name = "name",
                        NetTerms = 0,
                        PlanPhases =
                        [
                            new()
                            {
                                ID = "id",
                                Description = "description",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                Duration = 0,
                                DurationUnit = Plans::PlanPlanPhaseDurationUnit.Daily,
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                Order = 0,
                                PriceIds = ["string"],
                            },
                        ],
                        Prices =
                        [
                            new Unit()
                            {
                                ID = "id",
                                BillableMetric = new("id"),
                                BillingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                BillingMode = BillingMode.InAdvance,
                                Cadence = UnitCadence.OneTime,
                                CompositePriceFilters =
                                [
                                    new()
                                    {
                                        Field = CompositePriceFilterField.PriceID,
                                        Operator = CompositePriceFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                ConversionRate = 0,
                                ConversionRateConfig = new SharedUnitConversionRateConfig()
                                {
                                    ConversionRateType =
                                        SharedUnitConversionRateConfigConversionRateType.Unit,
                                    UnitConfig = new("unit_amount"),
                                },
                                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                CreditAllocation = new()
                                {
                                    AllowsRollover = true,
                                    Currency = "currency",
                                    CustomExpiration = new()
                                    {
                                        Duration = 0,
                                        DurationUnit = CustomExpirationDurationUnit.Day,
                                    },
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = AllocationFilterField.PriceID,
                                            Operator = AllocationFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    LicenseTypeID = "license_type_id",
                                },
                                Currency = "currency",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                ExternalPriceID = "external_price_id",
                                FixedPriceQuantity = 0,
                                InvoiceGroupingKey = "invoice_grouping_key",
                                InvoicingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                Item = new() { ID = "id", Name = "name" },
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                PlanPhaseOrder = 0,
                                PriceType = UnitPriceType.UsagePrice,
                                ReplacesPriceID = "replaces_price_id",
                                UnitConfig = new()
                                {
                                    UnitAmount = "unit_amount",
                                    Prorated = true,
                                    ScalingFactor = 0,
                                },
                                DimensionalPriceConfiguration = new()
                                {
                                    DimensionValues = ["string"],
                                    DimensionalPriceGroupID = "dimensional_price_group_id",
                                },
                                LicenseType = new()
                                {
                                    ID = "id",
                                    GroupingKey = "grouping_key",
                                    Name = "name",
                                },
                            },
                        ],
                        Product = new()
                        {
                            ID = "id",
                            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Name = "name",
                        },
                        Status = Plans::PlanStatus.Active,
                        TrialConfig = new()
                        {
                            TrialPeriod = 0,
                            TrialPeriodUnit = Plans::TrialPeriodUnit.Days,
                        },
                        Version = 0,
                    },
                    PriceIntervals =
                    [
                        new()
                        {
                            ID = "id",
                            BillingCycleDay = 0,
                            CanDeferBilling = true,
                            CurrentBillingPeriodEndDate = DateTimeOffset.Parse(
                                "2019-12-27T18:11:19.117Z"
                            ),
                            CurrentBillingPeriodStartDate = DateTimeOffset.Parse(
                                "2019-12-27T18:11:19.117Z"
                            ),
                            EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Filter = "filter",
                            FixedFeeQuantityTransitions =
                            [
                                new()
                                {
                                    EffectiveDate = DateTimeOffset.Parse(
                                        "2019-12-27T18:11:19.117Z"
                                    ),
                                    PriceID = "price_id",
                                    Quantity = 0,
                                },
                            ],
                            Price = new Unit()
                            {
                                ID = "id",
                                BillableMetric = new("id"),
                                BillingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                BillingMode = BillingMode.InAdvance,
                                Cadence = UnitCadence.OneTime,
                                CompositePriceFilters =
                                [
                                    new()
                                    {
                                        Field = CompositePriceFilterField.PriceID,
                                        Operator = CompositePriceFilterOperator.Includes,
                                        Values = ["string"],
                                    },
                                ],
                                ConversionRate = 0,
                                ConversionRateConfig = new SharedUnitConversionRateConfig()
                                {
                                    ConversionRateType =
                                        SharedUnitConversionRateConfigConversionRateType.Unit,
                                    UnitConfig = new("unit_amount"),
                                },
                                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                                CreditAllocation = new()
                                {
                                    AllowsRollover = true,
                                    Currency = "currency",
                                    CustomExpiration = new()
                                    {
                                        Duration = 0,
                                        DurationUnit = CustomExpirationDurationUnit.Day,
                                    },
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = AllocationFilterField.PriceID,
                                            Operator = AllocationFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    LicenseTypeID = "license_type_id",
                                },
                                Currency = "currency",
                                Discount = new PercentageDiscount()
                                {
                                    DiscountType = PercentageDiscountDiscountType.Percentage,
                                    PercentageDiscountValue = 0.15,
                                    AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = PercentageDiscountFilterField.PriceID,
                                            Operator = PercentageDiscountFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    Reason = "reason",
                                },
                                ExternalPriceID = "external_price_id",
                                FixedPriceQuantity = 0,
                                InvoiceGroupingKey = "invoice_grouping_key",
                                InvoicingCycleConfiguration = new()
                                {
                                    Duration = 0,
                                    DurationUnit = DurationUnit.Day,
                                },
                                Item = new() { ID = "id", Name = "name" },
                                Maximum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MaximumFilterField.PriceID,
                                            Operator = MaximumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MaximumAmount = "maximum_amount",
                                },
                                MaximumAmount = "maximum_amount",
                                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                                Minimum = new()
                                {
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field = MinimumFilterField.PriceID,
                                            Operator = MinimumFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    MinimumAmount = "minimum_amount",
                                },
                                MinimumAmount = "minimum_amount",
                                Name = "name",
                                PlanPhaseOrder = 0,
                                PriceType = UnitPriceType.UsagePrice,
                                ReplacesPriceID = "replaces_price_id",
                                UnitConfig = new()
                                {
                                    UnitAmount = "unit_amount",
                                    Prorated = true,
                                    ScalingFactor = 0,
                                },
                                DimensionalPriceConfiguration = new()
                                {
                                    DimensionValues = ["string"],
                                    DimensionalPriceGroupID = "dimensional_price_group_id",
                                },
                                LicenseType = new()
                                {
                                    ID = "id",
                                    GroupingKey = "grouping_key",
                                    Name = "name",
                                },
                            },
                            StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            UsageCustomerIds = ["string"],
                            MetricParameterOverrides = new Dictionary<string, JsonElement>()
                            {
                                { "foo", JsonSerializer.SerializeToElement("bar") },
                            },
                        },
                    ],
                    RedeemedCoupon = new()
                    {
                        CouponID = "coupon_id",
                        EndDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                    StartDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Status = SubscriptionStatus.Active,
                    TrialInfo = new(DateTimeOffset.Parse("2019-12-27T18:11:19.117Z")),
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        SubscriptionSubscriptions copied = new(model);

        Assert.Equal(model, copied);
    }
}
