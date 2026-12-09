using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Subscriptions = Orb.Models.Subscriptions;

namespace Orb.Tests.Models.Subscriptions;

public class SubscriptionPriceIntervalsParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new Subscriptions::SubscriptionPriceIntervalsParams
        {
            SubscriptionID = "subscription_id",
            Add =
            [
                new()
                {
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                    AllocationPrice = new()
                    {
                        Amount = "10.00",
                        Cadence = Cadence.Monthly,
                        Currency = "USD",
                        CustomExpiration = new()
                        {
                            Duration = 0,
                            DurationUnit = CustomExpirationDurationUnit.Day,
                        },
                        ExpiresAtEndOfCadence = true,
                        Filters =
                        [
                            new()
                            {
                                Field = NewAllocationPriceFilterField.ItemID,
                                Operator = NewAllocationPriceFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        ItemID = "item_id",
                        LicenseTypeID = "license_type_id",
                        Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                        PerUnitCostBasis = "per_unit_cost_basis",
                    },
                    CanDeferBilling = true,
                    Discounts = [new Subscriptions::Amount(0)],
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                    ExternalPriceID = "external_price_id",
                    Filter = "my_property > 100 AND my_other_property = 'bar'",
                    FixedFeeQuantityTransitions =
                    [
                        new()
                        {
                            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Quantity = 5,
                        },
                    ],
                    MaximumAmount = 0,
                    MetricParameterOverrides = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    MinimumAmount = 0,
                    Price = new NewFloatingUnitPrice()
                    {
                        Cadence = NewFloatingUnitPriceCadence.OneTime,
                        Currency = "currency",
                        ItemID = "item_id",
                        ModelType = NewFloatingUnitPriceModelType.Unit,
                        Name = "Annual fee",
                        UnitConfig = new()
                        {
                            UnitAmount = "unit_amount",
                            Prorated = true,
                            ScalingFactor = 0,
                        },
                        BillableMetricID = "billable_metric_id",
                        BilledInAdvance = true,
                        BillingCycleConfiguration = new()
                        {
                            Duration = 0,
                            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                        },
                        ConversionRate = 0,
                        ConversionRateConfig = new SharedUnitConversionRateConfig()
                        {
                            ConversionRateType =
                                SharedUnitConversionRateConfigConversionRateType.Unit,
                            UnitConfig = new("unit_amount"),
                        },
                        DimensionalPriceConfiguration = new()
                        {
                            DimensionValues = ["x"],
                            DimensionalPriceGroupID = "dimensional_price_group_id",
                            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
                        },
                        ExternalPriceID = "external_price_id",
                        FixedPriceQuantity = 0,
                        InvoiceGroupingKey = "x",
                        InvoicingCycleConfiguration = new()
                        {
                            Duration = 0,
                            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                        },
                        LicenseTypeID = "license_type_id",
                        Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                    },
                    PriceID = "h74gfhdjvn7ujokd",
                    UsageCustomerIds = ["string"],
                },
            ],
            AddAdjustments =
            [
                new()
                {
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                    Adjustment = new NewPercentageDiscount()
                    {
                        AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                        PercentageDiscount = 0,
                        AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                        AppliesToItemIds = ["item_1", "item_2"],
                        AppliesToPriceIds = ["price_1", "price_2"],
                        Currency = "currency",
                        Filters =
                        [
                            new()
                            {
                                Field = NewPercentageDiscountFilterField.PriceID,
                                Operator = NewPercentageDiscountFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        IsInvoiceLevel = true,
                        PriceType = NewPercentageDiscountPriceType.Usage,
                    },
                    AdjustmentID = "h74gfhdjvn7ujokd",
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                },
            ],
            AllowInvoiceCreditOrVoid = true,
            CanDeferBilling = true,
            Edit =
            [
                new()
                {
                    PriceIntervalID = "sdfs6wdjvn7ujokd",
                    BillingCycleDay = 0,
                    CanDeferBilling = true,
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                    Filter = "my_property > 100 AND my_other_property = 'bar'",
                    FixedFeeQuantityTransitions =
                    [
                        new()
                        {
                            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Quantity = 5,
                        },
                    ],
                    MetricParameterOverrides = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                    UsageCustomerIds = ["string"],
                },
            ],
            EditAdjustments =
            [
                new()
                {
                    AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                },
            ],
        };

        string expectedSubscriptionID = "subscription_id";
        List<Subscriptions::Add> expectedAdd =
        [
            new()
            {
                StartDate = BillingCycleRelativeDate.StartOfTerm,
                AllocationPrice = new()
                {
                    Amount = "10.00",
                    Cadence = Cadence.Monthly,
                    Currency = "USD",
                    CustomExpiration = new()
                    {
                        Duration = 0,
                        DurationUnit = CustomExpirationDurationUnit.Day,
                    },
                    ExpiresAtEndOfCadence = true,
                    Filters =
                    [
                        new()
                        {
                            Field = NewAllocationPriceFilterField.ItemID,
                            Operator = NewAllocationPriceFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    ItemID = "item_id",
                    LicenseTypeID = "license_type_id",
                    Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                    PerUnitCostBasis = "per_unit_cost_basis",
                },
                CanDeferBilling = true,
                Discounts = [new Subscriptions::Amount(0)],
                EndDate = BillingCycleRelativeDate.StartOfTerm,
                ExternalPriceID = "external_price_id",
                Filter = "my_property > 100 AND my_other_property = 'bar'",
                FixedFeeQuantityTransitions =
                [
                    new()
                    {
                        EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Quantity = 5,
                    },
                ],
                MaximumAmount = 0,
                MetricParameterOverrides = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                MinimumAmount = 0,
                Price = new NewFloatingUnitPrice()
                {
                    Cadence = NewFloatingUnitPriceCadence.OneTime,
                    Currency = "currency",
                    ItemID = "item_id",
                    ModelType = NewFloatingUnitPriceModelType.Unit,
                    Name = "Annual fee",
                    UnitConfig = new()
                    {
                        UnitAmount = "unit_amount",
                        Prorated = true,
                        ScalingFactor = 0,
                    },
                    BillableMetricID = "billable_metric_id",
                    BilledInAdvance = true,
                    BillingCycleConfiguration = new()
                    {
                        Duration = 0,
                        DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                    },
                    ConversionRate = 0,
                    ConversionRateConfig = new SharedUnitConversionRateConfig()
                    {
                        ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                        UnitConfig = new("unit_amount"),
                    },
                    DimensionalPriceConfiguration = new()
                    {
                        DimensionValues = ["x"],
                        DimensionalPriceGroupID = "dimensional_price_group_id",
                        ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
                    },
                    ExternalPriceID = "external_price_id",
                    FixedPriceQuantity = 0,
                    InvoiceGroupingKey = "x",
                    InvoicingCycleConfiguration = new()
                    {
                        Duration = 0,
                        DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                    },
                    LicenseTypeID = "license_type_id",
                    Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                },
                PriceID = "h74gfhdjvn7ujokd",
                UsageCustomerIds = ["string"],
            },
        ];
        List<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustment> expectedAddAdjustments =
        [
            new()
            {
                StartDate = BillingCycleRelativeDate.StartOfTerm,
                Adjustment = new NewPercentageDiscount()
                {
                    AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                    PercentageDiscount = 0,
                    AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                    AppliesToItemIds = ["item_1", "item_2"],
                    AppliesToPriceIds = ["price_1", "price_2"],
                    Currency = "currency",
                    Filters =
                    [
                        new()
                        {
                            Field = NewPercentageDiscountFilterField.PriceID,
                            Operator = NewPercentageDiscountFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    IsInvoiceLevel = true,
                    PriceType = NewPercentageDiscountPriceType.Usage,
                },
                AdjustmentID = "h74gfhdjvn7ujokd",
                EndDate = BillingCycleRelativeDate.StartOfTerm,
            },
        ];
        bool expectedAllowInvoiceCreditOrVoid = true;
        bool expectedCanDeferBilling = true;
        List<Subscriptions::Edit> expectedEdit =
        [
            new()
            {
                PriceIntervalID = "sdfs6wdjvn7ujokd",
                BillingCycleDay = 0,
                CanDeferBilling = true,
                EndDate = BillingCycleRelativeDate.StartOfTerm,
                Filter = "my_property > 100 AND my_other_property = 'bar'",
                FixedFeeQuantityTransitions =
                [
                    new()
                    {
                        EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Quantity = 5,
                    },
                ],
                MetricParameterOverrides = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                StartDate = BillingCycleRelativeDate.StartOfTerm,
                UsageCustomerIds = ["string"],
            },
        ];
        List<Subscriptions::EditAdjustment> expectedEditAdjustments =
        [
            new()
            {
                AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
                EndDate = BillingCycleRelativeDate.StartOfTerm,
                StartDate = BillingCycleRelativeDate.StartOfTerm,
            },
        ];

        Assert.Equal(expectedSubscriptionID, parameters.SubscriptionID);
        Assert.NotNull(parameters.Add);
        Assert.Equal(expectedAdd.Count, parameters.Add.Count);
        for (int i = 0; i < expectedAdd.Count; i++)
        {
            Assert.Equal(expectedAdd[i], parameters.Add[i]);
        }
        Assert.NotNull(parameters.AddAdjustments);
        Assert.Equal(expectedAddAdjustments.Count, parameters.AddAdjustments.Count);
        for (int i = 0; i < expectedAddAdjustments.Count; i++)
        {
            Assert.Equal(expectedAddAdjustments[i], parameters.AddAdjustments[i]);
        }
        Assert.Equal(expectedAllowInvoiceCreditOrVoid, parameters.AllowInvoiceCreditOrVoid);
        Assert.Equal(expectedCanDeferBilling, parameters.CanDeferBilling);
        Assert.NotNull(parameters.Edit);
        Assert.Equal(expectedEdit.Count, parameters.Edit.Count);
        for (int i = 0; i < expectedEdit.Count; i++)
        {
            Assert.Equal(expectedEdit[i], parameters.Edit[i]);
        }
        Assert.NotNull(parameters.EditAdjustments);
        Assert.Equal(expectedEditAdjustments.Count, parameters.EditAdjustments.Count);
        for (int i = 0; i < expectedEditAdjustments.Count; i++)
        {
            Assert.Equal(expectedEditAdjustments[i], parameters.EditAdjustments[i]);
        }
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new Subscriptions::SubscriptionPriceIntervalsParams
        {
            SubscriptionID = "subscription_id",
            AllowInvoiceCreditOrVoid = true,
            CanDeferBilling = true,
        };

        Assert.Null(parameters.Add);
        Assert.False(parameters.RawBodyData.ContainsKey("add"));
        Assert.Null(parameters.AddAdjustments);
        Assert.False(parameters.RawBodyData.ContainsKey("add_adjustments"));
        Assert.Null(parameters.Edit);
        Assert.False(parameters.RawBodyData.ContainsKey("edit"));
        Assert.Null(parameters.EditAdjustments);
        Assert.False(parameters.RawBodyData.ContainsKey("edit_adjustments"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new Subscriptions::SubscriptionPriceIntervalsParams
        {
            SubscriptionID = "subscription_id",
            AllowInvoiceCreditOrVoid = true,
            CanDeferBilling = true,

            // Null should be interpreted as omitted for these properties
            Add = null,
            AddAdjustments = null,
            Edit = null,
            EditAdjustments = null,
        };

        Assert.Null(parameters.Add);
        Assert.False(parameters.RawBodyData.ContainsKey("add"));
        Assert.Null(parameters.AddAdjustments);
        Assert.False(parameters.RawBodyData.ContainsKey("add_adjustments"));
        Assert.Null(parameters.Edit);
        Assert.False(parameters.RawBodyData.ContainsKey("edit"));
        Assert.Null(parameters.EditAdjustments);
        Assert.False(parameters.RawBodyData.ContainsKey("edit_adjustments"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new Subscriptions::SubscriptionPriceIntervalsParams
        {
            SubscriptionID = "subscription_id",
            Add =
            [
                new()
                {
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                    AllocationPrice = new()
                    {
                        Amount = "10.00",
                        Cadence = Cadence.Monthly,
                        Currency = "USD",
                        CustomExpiration = new()
                        {
                            Duration = 0,
                            DurationUnit = CustomExpirationDurationUnit.Day,
                        },
                        ExpiresAtEndOfCadence = true,
                        Filters =
                        [
                            new()
                            {
                                Field = NewAllocationPriceFilterField.ItemID,
                                Operator = NewAllocationPriceFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        ItemID = "item_id",
                        LicenseTypeID = "license_type_id",
                        Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                        PerUnitCostBasis = "per_unit_cost_basis",
                    },
                    CanDeferBilling = true,
                    Discounts = [new Subscriptions::Amount(0)],
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                    ExternalPriceID = "external_price_id",
                    Filter = "my_property > 100 AND my_other_property = 'bar'",
                    FixedFeeQuantityTransitions =
                    [
                        new()
                        {
                            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Quantity = 5,
                        },
                    ],
                    MaximumAmount = 0,
                    MetricParameterOverrides = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    MinimumAmount = 0,
                    Price = new NewFloatingUnitPrice()
                    {
                        Cadence = NewFloatingUnitPriceCadence.OneTime,
                        Currency = "currency",
                        ItemID = "item_id",
                        ModelType = NewFloatingUnitPriceModelType.Unit,
                        Name = "Annual fee",
                        UnitConfig = new()
                        {
                            UnitAmount = "unit_amount",
                            Prorated = true,
                            ScalingFactor = 0,
                        },
                        BillableMetricID = "billable_metric_id",
                        BilledInAdvance = true,
                        BillingCycleConfiguration = new()
                        {
                            Duration = 0,
                            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                        },
                        ConversionRate = 0,
                        ConversionRateConfig = new SharedUnitConversionRateConfig()
                        {
                            ConversionRateType =
                                SharedUnitConversionRateConfigConversionRateType.Unit,
                            UnitConfig = new("unit_amount"),
                        },
                        DimensionalPriceConfiguration = new()
                        {
                            DimensionValues = ["x"],
                            DimensionalPriceGroupID = "dimensional_price_group_id",
                            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
                        },
                        ExternalPriceID = "external_price_id",
                        FixedPriceQuantity = 0,
                        InvoiceGroupingKey = "x",
                        InvoicingCycleConfiguration = new()
                        {
                            Duration = 0,
                            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                        },
                        LicenseTypeID = "license_type_id",
                        Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                    },
                    PriceID = "h74gfhdjvn7ujokd",
                    UsageCustomerIds = ["string"],
                },
            ],
            AddAdjustments =
            [
                new()
                {
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                    Adjustment = new NewPercentageDiscount()
                    {
                        AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                        PercentageDiscount = 0,
                        AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                        AppliesToItemIds = ["item_1", "item_2"],
                        AppliesToPriceIds = ["price_1", "price_2"],
                        Currency = "currency",
                        Filters =
                        [
                            new()
                            {
                                Field = NewPercentageDiscountFilterField.PriceID,
                                Operator = NewPercentageDiscountFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        IsInvoiceLevel = true,
                        PriceType = NewPercentageDiscountPriceType.Usage,
                    },
                    AdjustmentID = "h74gfhdjvn7ujokd",
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                },
            ],
            Edit =
            [
                new()
                {
                    PriceIntervalID = "sdfs6wdjvn7ujokd",
                    BillingCycleDay = 0,
                    CanDeferBilling = true,
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                    Filter = "my_property > 100 AND my_other_property = 'bar'",
                    FixedFeeQuantityTransitions =
                    [
                        new()
                        {
                            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Quantity = 5,
                        },
                    ],
                    MetricParameterOverrides = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                    UsageCustomerIds = ["string"],
                },
            ],
            EditAdjustments =
            [
                new()
                {
                    AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                },
            ],
        };

        Assert.Null(parameters.AllowInvoiceCreditOrVoid);
        Assert.False(parameters.RawBodyData.ContainsKey("allow_invoice_credit_or_void"));
        Assert.Null(parameters.CanDeferBilling);
        Assert.False(parameters.RawBodyData.ContainsKey("can_defer_billing"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new Subscriptions::SubscriptionPriceIntervalsParams
        {
            SubscriptionID = "subscription_id",
            Add =
            [
                new()
                {
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                    AllocationPrice = new()
                    {
                        Amount = "10.00",
                        Cadence = Cadence.Monthly,
                        Currency = "USD",
                        CustomExpiration = new()
                        {
                            Duration = 0,
                            DurationUnit = CustomExpirationDurationUnit.Day,
                        },
                        ExpiresAtEndOfCadence = true,
                        Filters =
                        [
                            new()
                            {
                                Field = NewAllocationPriceFilterField.ItemID,
                                Operator = NewAllocationPriceFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        ItemID = "item_id",
                        LicenseTypeID = "license_type_id",
                        Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                        PerUnitCostBasis = "per_unit_cost_basis",
                    },
                    CanDeferBilling = true,
                    Discounts = [new Subscriptions::Amount(0)],
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                    ExternalPriceID = "external_price_id",
                    Filter = "my_property > 100 AND my_other_property = 'bar'",
                    FixedFeeQuantityTransitions =
                    [
                        new()
                        {
                            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Quantity = 5,
                        },
                    ],
                    MaximumAmount = 0,
                    MetricParameterOverrides = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    MinimumAmount = 0,
                    Price = new NewFloatingUnitPrice()
                    {
                        Cadence = NewFloatingUnitPriceCadence.OneTime,
                        Currency = "currency",
                        ItemID = "item_id",
                        ModelType = NewFloatingUnitPriceModelType.Unit,
                        Name = "Annual fee",
                        UnitConfig = new()
                        {
                            UnitAmount = "unit_amount",
                            Prorated = true,
                            ScalingFactor = 0,
                        },
                        BillableMetricID = "billable_metric_id",
                        BilledInAdvance = true,
                        BillingCycleConfiguration = new()
                        {
                            Duration = 0,
                            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                        },
                        ConversionRate = 0,
                        ConversionRateConfig = new SharedUnitConversionRateConfig()
                        {
                            ConversionRateType =
                                SharedUnitConversionRateConfigConversionRateType.Unit,
                            UnitConfig = new("unit_amount"),
                        },
                        DimensionalPriceConfiguration = new()
                        {
                            DimensionValues = ["x"],
                            DimensionalPriceGroupID = "dimensional_price_group_id",
                            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
                        },
                        ExternalPriceID = "external_price_id",
                        FixedPriceQuantity = 0,
                        InvoiceGroupingKey = "x",
                        InvoicingCycleConfiguration = new()
                        {
                            Duration = 0,
                            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                        },
                        LicenseTypeID = "license_type_id",
                        Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                    },
                    PriceID = "h74gfhdjvn7ujokd",
                    UsageCustomerIds = ["string"],
                },
            ],
            AddAdjustments =
            [
                new()
                {
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                    Adjustment = new NewPercentageDiscount()
                    {
                        AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                        PercentageDiscount = 0,
                        AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                        AppliesToItemIds = ["item_1", "item_2"],
                        AppliesToPriceIds = ["price_1", "price_2"],
                        Currency = "currency",
                        Filters =
                        [
                            new()
                            {
                                Field = NewPercentageDiscountFilterField.PriceID,
                                Operator = NewPercentageDiscountFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        IsInvoiceLevel = true,
                        PriceType = NewPercentageDiscountPriceType.Usage,
                    },
                    AdjustmentID = "h74gfhdjvn7ujokd",
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                },
            ],
            Edit =
            [
                new()
                {
                    PriceIntervalID = "sdfs6wdjvn7ujokd",
                    BillingCycleDay = 0,
                    CanDeferBilling = true,
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                    Filter = "my_property > 100 AND my_other_property = 'bar'",
                    FixedFeeQuantityTransitions =
                    [
                        new()
                        {
                            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Quantity = 5,
                        },
                    ],
                    MetricParameterOverrides = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                    UsageCustomerIds = ["string"],
                },
            ],
            EditAdjustments =
            [
                new()
                {
                    AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                },
            ],

            AllowInvoiceCreditOrVoid = null,
            CanDeferBilling = null,
        };

        Assert.Null(parameters.AllowInvoiceCreditOrVoid);
        Assert.True(parameters.RawBodyData.ContainsKey("allow_invoice_credit_or_void"));
        Assert.Null(parameters.CanDeferBilling);
        Assert.True(parameters.RawBodyData.ContainsKey("can_defer_billing"));
    }

    [Fact]
    public void Url_Works()
    {
        Subscriptions::SubscriptionPriceIntervalsParams parameters = new()
        {
            SubscriptionID = "subscription_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.withorb.com/v1/subscriptions/subscription_id/price_intervals"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new Subscriptions::SubscriptionPriceIntervalsParams
        {
            SubscriptionID = "subscription_id",
            Add =
            [
                new()
                {
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                    AllocationPrice = new()
                    {
                        Amount = "10.00",
                        Cadence = Cadence.Monthly,
                        Currency = "USD",
                        CustomExpiration = new()
                        {
                            Duration = 0,
                            DurationUnit = CustomExpirationDurationUnit.Day,
                        },
                        ExpiresAtEndOfCadence = true,
                        Filters =
                        [
                            new()
                            {
                                Field = NewAllocationPriceFilterField.ItemID,
                                Operator = NewAllocationPriceFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        ItemID = "item_id",
                        LicenseTypeID = "license_type_id",
                        Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                        PerUnitCostBasis = "per_unit_cost_basis",
                    },
                    CanDeferBilling = true,
                    Discounts = [new Subscriptions::Amount(0)],
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                    ExternalPriceID = "external_price_id",
                    Filter = "my_property > 100 AND my_other_property = 'bar'",
                    FixedFeeQuantityTransitions =
                    [
                        new()
                        {
                            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Quantity = 5,
                        },
                    ],
                    MaximumAmount = 0,
                    MetricParameterOverrides = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    MinimumAmount = 0,
                    Price = new NewFloatingUnitPrice()
                    {
                        Cadence = NewFloatingUnitPriceCadence.OneTime,
                        Currency = "currency",
                        ItemID = "item_id",
                        ModelType = NewFloatingUnitPriceModelType.Unit,
                        Name = "Annual fee",
                        UnitConfig = new()
                        {
                            UnitAmount = "unit_amount",
                            Prorated = true,
                            ScalingFactor = 0,
                        },
                        BillableMetricID = "billable_metric_id",
                        BilledInAdvance = true,
                        BillingCycleConfiguration = new()
                        {
                            Duration = 0,
                            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                        },
                        ConversionRate = 0,
                        ConversionRateConfig = new SharedUnitConversionRateConfig()
                        {
                            ConversionRateType =
                                SharedUnitConversionRateConfigConversionRateType.Unit,
                            UnitConfig = new("unit_amount"),
                        },
                        DimensionalPriceConfiguration = new()
                        {
                            DimensionValues = ["x"],
                            DimensionalPriceGroupID = "dimensional_price_group_id",
                            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
                        },
                        ExternalPriceID = "external_price_id",
                        FixedPriceQuantity = 0,
                        InvoiceGroupingKey = "x",
                        InvoicingCycleConfiguration = new()
                        {
                            Duration = 0,
                            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                        },
                        LicenseTypeID = "license_type_id",
                        Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                    },
                    PriceID = "h74gfhdjvn7ujokd",
                    UsageCustomerIds = ["string"],
                },
            ],
            AddAdjustments =
            [
                new()
                {
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                    Adjustment = new NewPercentageDiscount()
                    {
                        AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                        PercentageDiscount = 0,
                        AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                        AppliesToItemIds = ["item_1", "item_2"],
                        AppliesToPriceIds = ["price_1", "price_2"],
                        Currency = "currency",
                        Filters =
                        [
                            new()
                            {
                                Field = NewPercentageDiscountFilterField.PriceID,
                                Operator = NewPercentageDiscountFilterOperator.Includes,
                                Values = ["string"],
                            },
                        ],
                        IsInvoiceLevel = true,
                        PriceType = NewPercentageDiscountPriceType.Usage,
                    },
                    AdjustmentID = "h74gfhdjvn7ujokd",
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                },
            ],
            AllowInvoiceCreditOrVoid = true,
            CanDeferBilling = true,
            Edit =
            [
                new()
                {
                    PriceIntervalID = "sdfs6wdjvn7ujokd",
                    BillingCycleDay = 0,
                    CanDeferBilling = true,
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                    Filter = "my_property > 100 AND my_other_property = 'bar'",
                    FixedFeeQuantityTransitions =
                    [
                        new()
                        {
                            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Quantity = 5,
                        },
                    ],
                    MetricParameterOverrides = new Dictionary<string, JsonElement>()
                    {
                        { "foo", JsonSerializer.SerializeToElement("bar") },
                    },
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                    UsageCustomerIds = ["string"],
                },
            ],
            EditAdjustments =
            [
                new()
                {
                    AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
                    EndDate = BillingCycleRelativeDate.StartOfTerm,
                    StartDate = BillingCycleRelativeDate.StartOfTerm,
                },
            ],
        };

        Subscriptions::SubscriptionPriceIntervalsParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class AddTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::Add
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            AllocationPrice = new()
            {
                Amount = "10.00",
                Cadence = Cadence.Monthly,
                Currency = "USD",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ExpiresAtEndOfCadence = true,
                Filters =
                [
                    new()
                    {
                        Field = NewAllocationPriceFilterField.ItemID,
                        Operator = NewAllocationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ItemID = "item_id",
                LicenseTypeID = "license_type_id",
                Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            CanDeferBilling = true,
            Discounts = [new Subscriptions::Amount(0)],
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            ExternalPriceID = "external_price_id",
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MaximumAmount = 0,
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            MinimumAmount = 0,
            Price = new NewFloatingUnitPrice()
            {
                Cadence = NewFloatingUnitPriceCadence.OneTime,
                Currency = "currency",
                ItemID = "item_id",
                ModelType = NewFloatingUnitPriceModelType.Unit,
                Name = "Annual fee",
                UnitConfig = new()
                {
                    UnitAmount = "unit_amount",
                    Prorated = true,
                    ScalingFactor = 0,
                },
                BillableMetricID = "billable_metric_id",
                BilledInAdvance = true,
                BillingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                ConversionRate = 0,
                ConversionRateConfig = new SharedUnitConversionRateConfig()
                {
                    ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                    UnitConfig = new("unit_amount"),
                },
                DimensionalPriceConfiguration = new()
                {
                    DimensionValues = ["x"],
                    DimensionalPriceGroupID = "dimensional_price_group_id",
                    ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
                },
                ExternalPriceID = "external_price_id",
                FixedPriceQuantity = 0,
                InvoiceGroupingKey = "x",
                InvoicingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                LicenseTypeID = "license_type_id",
                Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            },
            PriceID = "h74gfhdjvn7ujokd",
            UsageCustomerIds = ["string"],
        };

        Subscriptions::StartDate expectedStartDate = BillingCycleRelativeDate.StartOfTerm;
        NewAllocationPrice expectedAllocationPrice = new()
        {
            Amount = "10.00",
            Cadence = Cadence.Monthly,
            Currency = "USD",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ExpiresAtEndOfCadence = true,
            Filters =
            [
                new()
                {
                    Field = NewAllocationPriceFilterField.ItemID,
                    Operator = NewAllocationPriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ItemID = "item_id",
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
        };
        bool expectedCanDeferBilling = true;
        List<Subscriptions::Discount> expectedDiscounts = [new Subscriptions::Amount(0)];
        Subscriptions::EndDate expectedEndDate = BillingCycleRelativeDate.StartOfTerm;
        string expectedExternalPriceID = "external_price_id";
        string expectedFilter = "my_property > 100 AND my_other_property = 'bar'";
        List<Subscriptions::FixedFeeQuantityTransition> expectedFixedFeeQuantityTransitions =
        [
            new()
            {
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Quantity = 5,
            },
        ];
        double expectedMaximumAmount = 0;
        Dictionary<string, JsonElement> expectedMetricParameterOverrides = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        double expectedMinimumAmount = 0;
        Subscriptions::PriceModel expectedPrice = new NewFloatingUnitPrice()
        {
            Cadence = NewFloatingUnitPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingUnitPriceModelType.Unit,
            Name = "Annual fee",
            UnitConfig = new()
            {
                UnitAmount = "unit_amount",
                Prorated = true,
                ScalingFactor = 0,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string expectedPriceID = "h74gfhdjvn7ujokd";
        List<string> expectedUsageCustomerIds = ["string"];

        Assert.Equal(expectedStartDate, model.StartDate);
        Assert.Equal(expectedAllocationPrice, model.AllocationPrice);
        Assert.Equal(expectedCanDeferBilling, model.CanDeferBilling);
        Assert.NotNull(model.Discounts);
        Assert.Equal(expectedDiscounts.Count, model.Discounts.Count);
        for (int i = 0; i < expectedDiscounts.Count; i++)
        {
            Assert.Equal(expectedDiscounts[i], model.Discounts[i]);
        }
        Assert.Equal(expectedEndDate, model.EndDate);
        Assert.Equal(expectedExternalPriceID, model.ExternalPriceID);
        Assert.Equal(expectedFilter, model.Filter);
        Assert.NotNull(model.FixedFeeQuantityTransitions);
        Assert.Equal(
            expectedFixedFeeQuantityTransitions.Count,
            model.FixedFeeQuantityTransitions.Count
        );
        for (int i = 0; i < expectedFixedFeeQuantityTransitions.Count; i++)
        {
            Assert.Equal(
                expectedFixedFeeQuantityTransitions[i],
                model.FixedFeeQuantityTransitions[i]
            );
        }
        Assert.Equal(expectedMaximumAmount, model.MaximumAmount);
        Assert.NotNull(model.MetricParameterOverrides);
        Assert.Equal(expectedMetricParameterOverrides.Count, model.MetricParameterOverrides.Count);
        foreach (var item in expectedMetricParameterOverrides)
        {
            Assert.True(model.MetricParameterOverrides.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, model.MetricParameterOverrides[item.Key]));
        }
        Assert.Equal(expectedMinimumAmount, model.MinimumAmount);
        Assert.Equal(expectedPrice, model.Price);
        Assert.Equal(expectedPriceID, model.PriceID);
        Assert.NotNull(model.UsageCustomerIds);
        Assert.Equal(expectedUsageCustomerIds.Count, model.UsageCustomerIds.Count);
        for (int i = 0; i < expectedUsageCustomerIds.Count; i++)
        {
            Assert.Equal(expectedUsageCustomerIds[i], model.UsageCustomerIds[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::Add
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            AllocationPrice = new()
            {
                Amount = "10.00",
                Cadence = Cadence.Monthly,
                Currency = "USD",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ExpiresAtEndOfCadence = true,
                Filters =
                [
                    new()
                    {
                        Field = NewAllocationPriceFilterField.ItemID,
                        Operator = NewAllocationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ItemID = "item_id",
                LicenseTypeID = "license_type_id",
                Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            CanDeferBilling = true,
            Discounts = [new Subscriptions::Amount(0)],
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            ExternalPriceID = "external_price_id",
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MaximumAmount = 0,
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            MinimumAmount = 0,
            Price = new NewFloatingUnitPrice()
            {
                Cadence = NewFloatingUnitPriceCadence.OneTime,
                Currency = "currency",
                ItemID = "item_id",
                ModelType = NewFloatingUnitPriceModelType.Unit,
                Name = "Annual fee",
                UnitConfig = new()
                {
                    UnitAmount = "unit_amount",
                    Prorated = true,
                    ScalingFactor = 0,
                },
                BillableMetricID = "billable_metric_id",
                BilledInAdvance = true,
                BillingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                ConversionRate = 0,
                ConversionRateConfig = new SharedUnitConversionRateConfig()
                {
                    ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                    UnitConfig = new("unit_amount"),
                },
                DimensionalPriceConfiguration = new()
                {
                    DimensionValues = ["x"],
                    DimensionalPriceGroupID = "dimensional_price_group_id",
                    ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
                },
                ExternalPriceID = "external_price_id",
                FixedPriceQuantity = 0,
                InvoiceGroupingKey = "x",
                InvoicingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                LicenseTypeID = "license_type_id",
                Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            },
            PriceID = "h74gfhdjvn7ujokd",
            UsageCustomerIds = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Add>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::Add
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            AllocationPrice = new()
            {
                Amount = "10.00",
                Cadence = Cadence.Monthly,
                Currency = "USD",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ExpiresAtEndOfCadence = true,
                Filters =
                [
                    new()
                    {
                        Field = NewAllocationPriceFilterField.ItemID,
                        Operator = NewAllocationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ItemID = "item_id",
                LicenseTypeID = "license_type_id",
                Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            CanDeferBilling = true,
            Discounts = [new Subscriptions::Amount(0)],
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            ExternalPriceID = "external_price_id",
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MaximumAmount = 0,
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            MinimumAmount = 0,
            Price = new NewFloatingUnitPrice()
            {
                Cadence = NewFloatingUnitPriceCadence.OneTime,
                Currency = "currency",
                ItemID = "item_id",
                ModelType = NewFloatingUnitPriceModelType.Unit,
                Name = "Annual fee",
                UnitConfig = new()
                {
                    UnitAmount = "unit_amount",
                    Prorated = true,
                    ScalingFactor = 0,
                },
                BillableMetricID = "billable_metric_id",
                BilledInAdvance = true,
                BillingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                ConversionRate = 0,
                ConversionRateConfig = new SharedUnitConversionRateConfig()
                {
                    ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                    UnitConfig = new("unit_amount"),
                },
                DimensionalPriceConfiguration = new()
                {
                    DimensionValues = ["x"],
                    DimensionalPriceGroupID = "dimensional_price_group_id",
                    ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
                },
                ExternalPriceID = "external_price_id",
                FixedPriceQuantity = 0,
                InvoiceGroupingKey = "x",
                InvoicingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                LicenseTypeID = "license_type_id",
                Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            },
            PriceID = "h74gfhdjvn7ujokd",
            UsageCustomerIds = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Add>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Subscriptions::StartDate expectedStartDate = BillingCycleRelativeDate.StartOfTerm;
        NewAllocationPrice expectedAllocationPrice = new()
        {
            Amount = "10.00",
            Cadence = Cadence.Monthly,
            Currency = "USD",
            CustomExpiration = new()
            {
                Duration = 0,
                DurationUnit = CustomExpirationDurationUnit.Day,
            },
            ExpiresAtEndOfCadence = true,
            Filters =
            [
                new()
                {
                    Field = NewAllocationPriceFilterField.ItemID,
                    Operator = NewAllocationPriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            ItemID = "item_id",
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
        };
        bool expectedCanDeferBilling = true;
        List<Subscriptions::Discount> expectedDiscounts = [new Subscriptions::Amount(0)];
        Subscriptions::EndDate expectedEndDate = BillingCycleRelativeDate.StartOfTerm;
        string expectedExternalPriceID = "external_price_id";
        string expectedFilter = "my_property > 100 AND my_other_property = 'bar'";
        List<Subscriptions::FixedFeeQuantityTransition> expectedFixedFeeQuantityTransitions =
        [
            new()
            {
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Quantity = 5,
            },
        ];
        double expectedMaximumAmount = 0;
        Dictionary<string, JsonElement> expectedMetricParameterOverrides = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        double expectedMinimumAmount = 0;
        Subscriptions::PriceModel expectedPrice = new NewFloatingUnitPrice()
        {
            Cadence = NewFloatingUnitPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingUnitPriceModelType.Unit,
            Name = "Annual fee",
            UnitConfig = new()
            {
                UnitAmount = "unit_amount",
                Prorated = true,
                ScalingFactor = 0,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string expectedPriceID = "h74gfhdjvn7ujokd";
        List<string> expectedUsageCustomerIds = ["string"];

        Assert.Equal(expectedStartDate, deserialized.StartDate);
        Assert.Equal(expectedAllocationPrice, deserialized.AllocationPrice);
        Assert.Equal(expectedCanDeferBilling, deserialized.CanDeferBilling);
        Assert.NotNull(deserialized.Discounts);
        Assert.Equal(expectedDiscounts.Count, deserialized.Discounts.Count);
        for (int i = 0; i < expectedDiscounts.Count; i++)
        {
            Assert.Equal(expectedDiscounts[i], deserialized.Discounts[i]);
        }
        Assert.Equal(expectedEndDate, deserialized.EndDate);
        Assert.Equal(expectedExternalPriceID, deserialized.ExternalPriceID);
        Assert.Equal(expectedFilter, deserialized.Filter);
        Assert.NotNull(deserialized.FixedFeeQuantityTransitions);
        Assert.Equal(
            expectedFixedFeeQuantityTransitions.Count,
            deserialized.FixedFeeQuantityTransitions.Count
        );
        for (int i = 0; i < expectedFixedFeeQuantityTransitions.Count; i++)
        {
            Assert.Equal(
                expectedFixedFeeQuantityTransitions[i],
                deserialized.FixedFeeQuantityTransitions[i]
            );
        }
        Assert.Equal(expectedMaximumAmount, deserialized.MaximumAmount);
        Assert.NotNull(deserialized.MetricParameterOverrides);
        Assert.Equal(
            expectedMetricParameterOverrides.Count,
            deserialized.MetricParameterOverrides.Count
        );
        foreach (var item in expectedMetricParameterOverrides)
        {
            Assert.True(deserialized.MetricParameterOverrides.TryGetValue(item.Key, out var value));

            Assert.True(
                JsonElement.DeepEquals(value, deserialized.MetricParameterOverrides[item.Key])
            );
        }
        Assert.Equal(expectedMinimumAmount, deserialized.MinimumAmount);
        Assert.Equal(expectedPrice, deserialized.Price);
        Assert.Equal(expectedPriceID, deserialized.PriceID);
        Assert.NotNull(deserialized.UsageCustomerIds);
        Assert.Equal(expectedUsageCustomerIds.Count, deserialized.UsageCustomerIds.Count);
        for (int i = 0; i < expectedUsageCustomerIds.Count; i++)
        {
            Assert.Equal(expectedUsageCustomerIds[i], deserialized.UsageCustomerIds[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::Add
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            AllocationPrice = new()
            {
                Amount = "10.00",
                Cadence = Cadence.Monthly,
                Currency = "USD",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ExpiresAtEndOfCadence = true,
                Filters =
                [
                    new()
                    {
                        Field = NewAllocationPriceFilterField.ItemID,
                        Operator = NewAllocationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ItemID = "item_id",
                LicenseTypeID = "license_type_id",
                Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            CanDeferBilling = true,
            Discounts = [new Subscriptions::Amount(0)],
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            ExternalPriceID = "external_price_id",
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MaximumAmount = 0,
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            MinimumAmount = 0,
            Price = new NewFloatingUnitPrice()
            {
                Cadence = NewFloatingUnitPriceCadence.OneTime,
                Currency = "currency",
                ItemID = "item_id",
                ModelType = NewFloatingUnitPriceModelType.Unit,
                Name = "Annual fee",
                UnitConfig = new()
                {
                    UnitAmount = "unit_amount",
                    Prorated = true,
                    ScalingFactor = 0,
                },
                BillableMetricID = "billable_metric_id",
                BilledInAdvance = true,
                BillingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                ConversionRate = 0,
                ConversionRateConfig = new SharedUnitConversionRateConfig()
                {
                    ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                    UnitConfig = new("unit_amount"),
                },
                DimensionalPriceConfiguration = new()
                {
                    DimensionValues = ["x"],
                    DimensionalPriceGroupID = "dimensional_price_group_id",
                    ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
                },
                ExternalPriceID = "external_price_id",
                FixedPriceQuantity = 0,
                InvoiceGroupingKey = "x",
                InvoicingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                LicenseTypeID = "license_type_id",
                Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            },
            PriceID = "h74gfhdjvn7ujokd",
            UsageCustomerIds = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::Add { StartDate = BillingCycleRelativeDate.StartOfTerm };

        Assert.Null(model.AllocationPrice);
        Assert.False(model.RawData.ContainsKey("allocation_price"));
        Assert.Null(model.CanDeferBilling);
        Assert.False(model.RawData.ContainsKey("can_defer_billing"));
        Assert.Null(model.Discounts);
        Assert.False(model.RawData.ContainsKey("discounts"));
        Assert.Null(model.EndDate);
        Assert.False(model.RawData.ContainsKey("end_date"));
        Assert.Null(model.ExternalPriceID);
        Assert.False(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.Filter);
        Assert.False(model.RawData.ContainsKey("filter"));
        Assert.Null(model.FixedFeeQuantityTransitions);
        Assert.False(model.RawData.ContainsKey("fixed_fee_quantity_transitions"));
        Assert.Null(model.MaximumAmount);
        Assert.False(model.RawData.ContainsKey("maximum_amount"));
        Assert.Null(model.MetricParameterOverrides);
        Assert.False(model.RawData.ContainsKey("metric_parameter_overrides"));
        Assert.Null(model.MinimumAmount);
        Assert.False(model.RawData.ContainsKey("minimum_amount"));
        Assert.Null(model.Price);
        Assert.False(model.RawData.ContainsKey("price"));
        Assert.Null(model.PriceID);
        Assert.False(model.RawData.ContainsKey("price_id"));
        Assert.Null(model.UsageCustomerIds);
        Assert.False(model.RawData.ContainsKey("usage_customer_ids"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::Add { StartDate = BillingCycleRelativeDate.StartOfTerm };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::Add
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,

            AllocationPrice = null,
            CanDeferBilling = null,
            Discounts = null,
            EndDate = null,
            ExternalPriceID = null,
            Filter = null,
            FixedFeeQuantityTransitions = null,
            MaximumAmount = null,
            MetricParameterOverrides = null,
            MinimumAmount = null,
            Price = null,
            PriceID = null,
            UsageCustomerIds = null,
        };

        Assert.Null(model.AllocationPrice);
        Assert.True(model.RawData.ContainsKey("allocation_price"));
        Assert.Null(model.CanDeferBilling);
        Assert.True(model.RawData.ContainsKey("can_defer_billing"));
        Assert.Null(model.Discounts);
        Assert.True(model.RawData.ContainsKey("discounts"));
        Assert.Null(model.EndDate);
        Assert.True(model.RawData.ContainsKey("end_date"));
        Assert.Null(model.ExternalPriceID);
        Assert.True(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.Filter);
        Assert.True(model.RawData.ContainsKey("filter"));
        Assert.Null(model.FixedFeeQuantityTransitions);
        Assert.True(model.RawData.ContainsKey("fixed_fee_quantity_transitions"));
        Assert.Null(model.MaximumAmount);
        Assert.True(model.RawData.ContainsKey("maximum_amount"));
        Assert.Null(model.MetricParameterOverrides);
        Assert.True(model.RawData.ContainsKey("metric_parameter_overrides"));
        Assert.Null(model.MinimumAmount);
        Assert.True(model.RawData.ContainsKey("minimum_amount"));
        Assert.Null(model.Price);
        Assert.True(model.RawData.ContainsKey("price"));
        Assert.Null(model.PriceID);
        Assert.True(model.RawData.ContainsKey("price_id"));
        Assert.Null(model.UsageCustomerIds);
        Assert.True(model.RawData.ContainsKey("usage_customer_ids"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::Add
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,

            AllocationPrice = null,
            CanDeferBilling = null,
            Discounts = null,
            EndDate = null,
            ExternalPriceID = null,
            Filter = null,
            FixedFeeQuantityTransitions = null,
            MaximumAmount = null,
            MetricParameterOverrides = null,
            MinimumAmount = null,
            Price = null,
            PriceID = null,
            UsageCustomerIds = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::Add
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            AllocationPrice = new()
            {
                Amount = "10.00",
                Cadence = Cadence.Monthly,
                Currency = "USD",
                CustomExpiration = new()
                {
                    Duration = 0,
                    DurationUnit = CustomExpirationDurationUnit.Day,
                },
                ExpiresAtEndOfCadence = true,
                Filters =
                [
                    new()
                    {
                        Field = NewAllocationPriceFilterField.ItemID,
                        Operator = NewAllocationPriceFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                ItemID = "item_id",
                LicenseTypeID = "license_type_id",
                Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            CanDeferBilling = true,
            Discounts = [new Subscriptions::Amount(0)],
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            ExternalPriceID = "external_price_id",
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MaximumAmount = 0,
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            MinimumAmount = 0,
            Price = new NewFloatingUnitPrice()
            {
                Cadence = NewFloatingUnitPriceCadence.OneTime,
                Currency = "currency",
                ItemID = "item_id",
                ModelType = NewFloatingUnitPriceModelType.Unit,
                Name = "Annual fee",
                UnitConfig = new()
                {
                    UnitAmount = "unit_amount",
                    Prorated = true,
                    ScalingFactor = 0,
                },
                BillableMetricID = "billable_metric_id",
                BilledInAdvance = true,
                BillingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                ConversionRate = 0,
                ConversionRateConfig = new SharedUnitConversionRateConfig()
                {
                    ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                    UnitConfig = new("unit_amount"),
                },
                DimensionalPriceConfiguration = new()
                {
                    DimensionValues = ["x"],
                    DimensionalPriceGroupID = "dimensional_price_group_id",
                    ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
                },
                ExternalPriceID = "external_price_id",
                FixedPriceQuantity = 0,
                InvoiceGroupingKey = "x",
                InvoicingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                LicenseTypeID = "license_type_id",
                Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            },
            PriceID = "h74gfhdjvn7ujokd",
            UsageCustomerIds = ["string"],
        };

        Subscriptions::Add copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class StartDateTest : TestBase
{
    [Fact]
    public void DateTimeValidationWorks()
    {
        Subscriptions::StartDate value = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        value.Validate();
    }

    [Fact]
    public void BillingCycleRelativeValidationWorks()
    {
        Subscriptions::StartDate value = BillingCycleRelativeDate.StartOfTerm;
        value.Validate();
    }

    [Fact]
    public void DateTimeSerializationRoundtripWorks()
    {
        Subscriptions::StartDate value = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::StartDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BillingCycleRelativeSerializationRoundtripWorks()
    {
        Subscriptions::StartDate value = BillingCycleRelativeDate.StartOfTerm;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::StartDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class DiscountTest : TestBase
{
    [Fact]
    public void AmountValidationWorks()
    {
        Subscriptions::Discount value = new Subscriptions::Amount(0);
        value.Validate();
    }

    [Fact]
    public void PercentageValidationWorks()
    {
        Subscriptions::Discount value = new Subscriptions::Percentage(0.15);
        value.Validate();
    }

    [Fact]
    public void UsageValidationWorks()
    {
        Subscriptions::Discount value = new Subscriptions::Usage(2);
        value.Validate();
    }

    [Fact]
    public void AmountSerializationRoundtripWorks()
    {
        Subscriptions::Discount value = new Subscriptions::Amount(0);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Discount>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PercentageSerializationRoundtripWorks()
    {
        Subscriptions::Discount value = new Subscriptions::Percentage(0.15);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Discount>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UsageSerializationRoundtripWorks()
    {
        Subscriptions::Discount value = new Subscriptions::Usage(2);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Discount>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class AmountTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::Amount { AmountDiscount = 0 };

        double expectedAmountDiscount = 0;
        JsonElement expectedDiscountType = JsonSerializer.SerializeToElement("amount");

        Assert.Equal(expectedAmountDiscount, model.AmountDiscount);
        Assert.True(JsonElement.DeepEquals(expectedDiscountType, model.DiscountType));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::Amount { AmountDiscount = 0 };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Amount>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::Amount { AmountDiscount = 0 };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Amount>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        double expectedAmountDiscount = 0;
        JsonElement expectedDiscountType = JsonSerializer.SerializeToElement("amount");

        Assert.Equal(expectedAmountDiscount, deserialized.AmountDiscount);
        Assert.True(JsonElement.DeepEquals(expectedDiscountType, deserialized.DiscountType));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::Amount { AmountDiscount = 0 };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::Amount { AmountDiscount = 0 };

        Subscriptions::Amount copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PercentageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::Percentage { PercentageDiscount = 0.15 };

        JsonElement expectedDiscountType = JsonSerializer.SerializeToElement("percentage");
        double expectedPercentageDiscount = 0.15;

        Assert.True(JsonElement.DeepEquals(expectedDiscountType, model.DiscountType));
        Assert.Equal(expectedPercentageDiscount, model.PercentageDiscount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::Percentage { PercentageDiscount = 0.15 };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Percentage>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::Percentage { PercentageDiscount = 0.15 };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Percentage>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedDiscountType = JsonSerializer.SerializeToElement("percentage");
        double expectedPercentageDiscount = 0.15;

        Assert.True(JsonElement.DeepEquals(expectedDiscountType, deserialized.DiscountType));
        Assert.Equal(expectedPercentageDiscount, deserialized.PercentageDiscount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::Percentage { PercentageDiscount = 0.15 };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::Percentage { PercentageDiscount = 0.15 };

        Subscriptions::Percentage copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UsageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::Usage { UsageDiscount = 2 };

        JsonElement expectedDiscountType = JsonSerializer.SerializeToElement("usage");
        double expectedUsageDiscount = 2;

        Assert.True(JsonElement.DeepEquals(expectedDiscountType, model.DiscountType));
        Assert.Equal(expectedUsageDiscount, model.UsageDiscount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::Usage { UsageDiscount = 2 };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Usage>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::Usage { UsageDiscount = 2 };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Usage>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedDiscountType = JsonSerializer.SerializeToElement("usage");
        double expectedUsageDiscount = 2;

        Assert.True(JsonElement.DeepEquals(expectedDiscountType, deserialized.DiscountType));
        Assert.Equal(expectedUsageDiscount, deserialized.UsageDiscount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::Usage { UsageDiscount = 2 };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::Usage { UsageDiscount = 2 };

        Subscriptions::Usage copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class EndDateTest : TestBase
{
    [Fact]
    public void DateTimeValidationWorks()
    {
        Subscriptions::EndDate value = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        value.Validate();
    }

    [Fact]
    public void BillingCycleRelativeValidationWorks()
    {
        Subscriptions::EndDate value = BillingCycleRelativeDate.StartOfTerm;
        value.Validate();
    }

    [Fact]
    public void DateTimeSerializationRoundtripWorks()
    {
        Subscriptions::EndDate value = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::EndDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BillingCycleRelativeSerializationRoundtripWorks()
    {
        Subscriptions::EndDate value = BillingCycleRelativeDate.StartOfTerm;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::EndDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class FixedFeeQuantityTransitionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::FixedFeeQuantityTransition
        {
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Quantity = 5,
        };

        DateTimeOffset expectedEffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        double expectedQuantity = 5;

        Assert.Equal(expectedEffectiveDate, model.EffectiveDate);
        Assert.Equal(expectedQuantity, model.Quantity);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::FixedFeeQuantityTransition
        {
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Quantity = 5,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::FixedFeeQuantityTransition>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::FixedFeeQuantityTransition
        {
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Quantity = 5,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::FixedFeeQuantityTransition>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedEffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        double expectedQuantity = 5;

        Assert.Equal(expectedEffectiveDate, deserialized.EffectiveDate);
        Assert.Equal(expectedQuantity, deserialized.Quantity);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::FixedFeeQuantityTransition
        {
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Quantity = 5,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::FixedFeeQuantityTransition
        {
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Quantity = 5,
        };

        Subscriptions::FixedFeeQuantityTransition copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelTest : TestBase
{
    [Fact]
    public void NewFloatingUnitValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingUnitPrice()
        {
            Cadence = NewFloatingUnitPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingUnitPriceModelType.Unit,
            Name = "Annual fee",
            UnitConfig = new()
            {
                UnitAmount = "unit_amount",
                Prorated = true,
                ScalingFactor = 0,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingTieredValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingTieredPrice()
        {
            Cadence = NewFloatingTieredPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingTieredPriceModelType.Tiered,
            Name = "Annual fee",
            TieredConfig = new()
            {
                Tiers =
                [
                    new()
                    {
                        FirstUnit = 0,
                        UnitAmount = "unit_amount",
                        LastUnit = 0,
                    },
                ],
                Prorated = true,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingBulkValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingBulkPrice()
        {
            BulkConfig = new([new() { UnitAmount = "unit_amount", MaximumUnits = 0 }]),
            Cadence = NewFloatingBulkPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = ModelType.Bulk,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void BulkWithFiltersValidationWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelBulkWithFilters()
        {
            BulkWithFiltersConfig = new()
            {
                Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
                Tiers =
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ],
            },
            Cadence = Subscriptions::PriceModelBulkWithFiltersCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingPackageValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingPackagePrice()
        {
            Cadence = NewFloatingPackagePriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingPackagePriceModelType.Package,
            Name = "Annual fee",
            PackageConfig = new() { PackageAmount = "package_amount", PackageSize = 1 },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingMatrixValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingMatrixPrice()
        {
            Cadence = NewFloatingMatrixPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                MatrixValues =
                [
                    new()
                    {
                        DimensionValues = ["string"],
                        UnitAmount = "unit_amount",
                        ScalingFactor = 0,
                    },
                ],
                ScalingFactor = 0,
            },
            ModelType = NewFloatingMatrixPriceModelType.Matrix,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingThresholdTotalAmountValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingThresholdTotalAmountPrice()
        {
            Cadence = NewFloatingThresholdTotalAmountPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingThresholdTotalAmountPriceModelType.ThresholdTotalAmount,
            Name = "Annual fee",
            ThresholdTotalAmountConfig = new()
            {
                ConsumptionTable =
                [
                    new() { Threshold = "threshold", TotalAmount = "total_amount" },
                    new() { Threshold = "threshold", TotalAmount = "total_amount" },
                ],
                Prorate = true,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingTieredPackageValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingTieredPackagePrice()
        {
            Cadence = NewFloatingTieredPackagePriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingTieredPackagePriceModelType.TieredPackage,
            Name = "Annual fee",
            TieredPackageConfig = new()
            {
                PackageSize = "package_size",
                Tiers =
                [
                    new() { PerUnit = "per_unit", TierLowerBound = "tier_lower_bound" },
                    new() { PerUnit = "per_unit", TierLowerBound = "tier_lower_bound" },
                ],
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingTieredWithMinimumValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingTieredWithMinimumPrice()
        {
            Cadence = NewFloatingTieredWithMinimumPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingTieredWithMinimumPriceModelType.TieredWithMinimum,
            Name = "Annual fee",
            TieredWithMinimumConfig = new()
            {
                Tiers =
                [
                    new()
                    {
                        MinimumAmount = "minimum_amount",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                    new()
                    {
                        MinimumAmount = "minimum_amount",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
                HideZeroAmountTiers = true,
                Prorate = true,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingGroupedTieredValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingGroupedTieredPrice()
        {
            Cadence = NewFloatingGroupedTieredPriceCadence.OneTime,
            Currency = "currency",
            GroupedTieredConfig = new()
            {
                GroupingKey = "x",
                Tiers =
                [
                    new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" },
                    new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" },
                ],
            },
            ItemID = "item_id",
            ModelType = NewFloatingGroupedTieredPriceModelType.GroupedTiered,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void GroupedTieredMatrixValidationWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelGroupedTieredMatrix()
        {
            Cadence = Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime,
            Currency = "currency",
            GroupedTieredMatrixConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimension = "x",
                Tiers =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingTieredPackageWithMinimumValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingTieredPackageWithMinimumPrice()
        {
            Cadence = NewFloatingTieredPackageWithMinimumPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingTieredPackageWithMinimumPriceModelType.TieredPackageWithMinimum,
            Name = "Annual fee",
            TieredPackageWithMinimumConfig = new()
            {
                PackageSize = 0,
                Tiers =
                [
                    new()
                    {
                        MinimumAmount = "minimum_amount",
                        PerUnit = "per_unit",
                        TierLowerBound = "tier_lower_bound",
                    },
                    new()
                    {
                        MinimumAmount = "minimum_amount",
                        PerUnit = "per_unit",
                        TierLowerBound = "tier_lower_bound",
                    },
                ],
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingPackageWithAllocationValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingPackageWithAllocationPrice()
        {
            Cadence = NewFloatingPackageWithAllocationPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingPackageWithAllocationPriceModelType.PackageWithAllocation,
            Name = "Annual fee",
            PackageWithAllocationConfig = new()
            {
                Allocation = "allocation",
                PackageAmount = "package_amount",
                PackageSize = "package_size",
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingUnitWithPercentValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingUnitWithPercentPrice()
        {
            Cadence = NewFloatingUnitWithPercentPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingUnitWithPercentPriceModelType.UnitWithPercent,
            Name = "Annual fee",
            UnitWithPercentConfig = new() { Percent = "percent", UnitAmount = "unit_amount" },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingMatrixWithAllocationValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingMatrixWithAllocationPrice()
        {
            Cadence = NewFloatingMatrixWithAllocationPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixWithAllocationConfig = new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                MatrixValues =
                [
                    new()
                    {
                        DimensionValues = ["string"],
                        UnitAmount = "unit_amount",
                        ScalingFactor = "scaling_factor",
                    },
                ],
                ScalingFactor = "scaling_factor",
            },
            ModelType = NewFloatingMatrixWithAllocationPriceModelType.MatrixWithAllocation,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void TieredMatrixWithAllocationValidationWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelTieredMatrixWithAllocation()
        {
            Cadence = Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            TieredMatrixWithAllocationConfig = new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void MatrixWithThresholdDiscountsValidationWorks()
    {
        Subscriptions::PriceModel value =
            new Subscriptions::PriceModelMatrixWithThresholdDiscounts()
            {
                Cadence = Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime,
                Currency = "currency",
                ItemID = "item_id",
                MatrixWithThresholdDiscountsConfig = new()
                {
                    DefaultUnitAmount = "default_unit_amount",
                    FirstDimension = "first_dimension",
                    MatrixValues =
                    [
                        new()
                        {
                            FirstDimensionValue = "first_dimension_value",
                            UnitAmount = "unit_amount",
                            SecondDimensionValue = "second_dimension_value",
                        },
                    ],
                    SecondDimension = "second_dimension",
                    ThresholdDiscountGroups =
                    [
                        new()
                        {
                            AboveThresholdDiscountPercentage =
                                "above_threshold_discount_percentage",
                            BelowThresholdDiscountPercentage =
                                "below_threshold_discount_percentage",
                            CellCoordinates = "cell_coordinates",
                            ThresholdAmount = "threshold_amount",
                            Description = "description",
                        },
                    ],
                },
                Name = "Annual fee",
                BillableMetricID = "billable_metric_id",
                BilledInAdvance = true,
                BillingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                ConversionRate = 0,
                ConversionRateConfig = new SharedUnitConversionRateConfig()
                {
                    ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                    UnitConfig = new("unit_amount"),
                },
                DimensionalPriceConfiguration = new()
                {
                    DimensionValues = ["x"],
                    DimensionalPriceGroupID = "dimensional_price_group_id",
                    ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
                },
                ExternalPriceID = "external_price_id",
                FixedPriceQuantity = 0,
                InvoiceGroupingKey = "x",
                InvoicingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                LicenseTypeID = "license_type_id",
                Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            };
        value.Validate();
    }

    [Fact]
    public void NewFloatingTieredWithProrationValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingTieredWithProrationPrice()
        {
            Cadence = NewFloatingTieredWithProrationPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingTieredWithProrationPriceModelType.TieredWithProration,
            Name = "Annual fee",
            TieredWithProrationConfig = new(
                [new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" }]
            ),
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingUnitWithProrationValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingUnitWithProrationPrice()
        {
            Cadence = NewFloatingUnitWithProrationPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingUnitWithProrationPriceModelType.UnitWithProration,
            Name = "Annual fee",
            UnitWithProrationConfig = new("unit_amount"),
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingGroupedAllocationValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingGroupedAllocationPrice()
        {
            Cadence = NewFloatingGroupedAllocationPriceCadence.OneTime,
            Currency = "currency",
            GroupedAllocationConfig = new()
            {
                Allocation = "allocation",
                GroupingKey = "x",
                OverageUnitRate = "overage_unit_rate",
            },
            ItemID = "item_id",
            ModelType = NewFloatingGroupedAllocationPriceModelType.GroupedAllocation,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingBulkWithProrationValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingBulkWithProrationPrice()
        {
            BulkWithProrationConfig = new(
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ]
            ),
            Cadence = NewFloatingBulkWithProrationPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingBulkWithProrationPriceModelType.BulkWithProration,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingGroupedWithProratedMinimumValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingGroupedWithProratedMinimumPrice()
        {
            Cadence = NewFloatingGroupedWithProratedMinimumPriceCadence.OneTime,
            Currency = "currency",
            GroupedWithProratedMinimumConfig = new()
            {
                GroupingKey = "x",
                Minimum = "minimum",
                UnitRate = "unit_rate",
            },
            ItemID = "item_id",
            ModelType =
                NewFloatingGroupedWithProratedMinimumPriceModelType.GroupedWithProratedMinimum,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingGroupedWithMeteredMinimumValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingGroupedWithMeteredMinimumPrice()
        {
            Cadence = NewFloatingGroupedWithMeteredMinimumPriceCadence.OneTime,
            Currency = "currency",
            GroupedWithMeteredMinimumConfig = new()
            {
                GroupingKey = "x",
                MinimumUnitAmount = "minimum_unit_amount",
                PricingKey = "pricing_key",
                ScalingFactors =
                [
                    new() { ScalingFactorValue = "scaling_factor", ScalingValue = "scaling_value" },
                ],
                ScalingKey = "scaling_key",
                UnitAmounts =
                [
                    new() { PricingValue = "pricing_value", UnitAmountValue = "unit_amount" },
                ],
            },
            ItemID = "item_id",
            ModelType =
                NewFloatingGroupedWithMeteredMinimumPriceModelType.GroupedWithMeteredMinimum,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void GroupedWithMinMaxThresholdsValidationWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelGroupedWithMinMaxThresholds()
        {
            Cadence = Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime,
            Currency = "currency",
            GroupedWithMinMaxThresholdsConfig = new()
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingMatrixWithDisplayNameValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingMatrixWithDisplayNamePrice()
        {
            Cadence = NewFloatingMatrixWithDisplayNamePriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixWithDisplayNameConfig = new()
            {
                Dimension = "dimension",
                UnitAmounts =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        DisplayName = "display_name",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            ModelType = NewFloatingMatrixWithDisplayNamePriceModelType.MatrixWithDisplayName,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingGroupedTieredPackageValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingGroupedTieredPackagePrice()
        {
            Cadence = NewFloatingGroupedTieredPackagePriceCadence.OneTime,
            Currency = "currency",
            GroupedTieredPackageConfig = new()
            {
                GroupingKey = "x",
                PackageSize = "package_size",
                Tiers =
                [
                    new() { PerUnit = "per_unit", TierLowerBound = "tier_lower_bound" },
                    new() { PerUnit = "per_unit", TierLowerBound = "tier_lower_bound" },
                ],
            },
            ItemID = "item_id",
            ModelType = NewFloatingGroupedTieredPackagePriceModelType.GroupedTieredPackage,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingMaxGroupTieredPackageValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingMaxGroupTieredPackagePrice()
        {
            Cadence = NewFloatingMaxGroupTieredPackagePriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MaxGroupTieredPackageConfig = new()
            {
                GroupingKey = "x",
                PackageSize = "package_size",
                Tiers =
                [
                    new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" },
                    new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" },
                ],
            },
            ModelType = NewFloatingMaxGroupTieredPackagePriceModelType.MaxGroupTieredPackage,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingScalableMatrixWithUnitPricingValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingScalableMatrixWithUnitPricingPrice()
        {
            Cadence = NewFloatingScalableMatrixWithUnitPricingPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType =
                NewFloatingScalableMatrixWithUnitPricingPriceModelType.ScalableMatrixWithUnitPricing,
            Name = "Annual fee",
            ScalableMatrixWithUnitPricingConfig = new()
            {
                FirstDimension = "first_dimension",
                MatrixScalingFactors =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        ScalingFactor = "scaling_factor",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                UnitPrice = "unit_price",
                GroupingKey = "x",
                Prorate = true,
                SecondDimension = "second_dimension",
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingScalableMatrixWithTieredPricingValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingScalableMatrixWithTieredPricingPrice()
        {
            Cadence = NewFloatingScalableMatrixWithTieredPricingPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType =
                NewFloatingScalableMatrixWithTieredPricingPriceModelType.ScalableMatrixWithTieredPricing,
            Name = "Annual fee",
            ScalableMatrixWithTieredPricingConfig = new()
            {
                FirstDimension = "first_dimension",
                MatrixScalingFactors =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        ScalingFactor = "scaling_factor",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                Tiers =
                [
                    new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" },
                    new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" },
                ],
                SecondDimension = "second_dimension",
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingCumulativeGroupedBulkValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingCumulativeGroupedBulkPrice()
        {
            Cadence = NewFloatingCumulativeGroupedBulkPriceCadence.OneTime,
            CumulativeGroupedBulkConfig = new()
            {
                DimensionValues =
                [
                    new()
                    {
                        GroupingKey = "x",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
                Group = "group",
            },
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingCumulativeGroupedBulkPriceModelType.CumulativeGroupedBulk,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void CumulativeGroupedAllocationValidationWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelCumulativeGroupedAllocation()
        {
            Cadence = Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime,
            CumulativeGroupedAllocationConfig = new()
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            },
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void DailyCreditAllowanceValidationWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelDailyCreditAllowance()
        {
            Cadence = Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime,
            Currency = "currency",
            DailyCreditAllowanceConfig = new()
            {
                DailyAllowance = "daily_allowance",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                EventDayProperty = "x",
                MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void MeteredAllowanceValidationWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelMeteredAllowance()
        {
            Cadence = Subscriptions::PriceModelMeteredAllowanceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MeteredAllowanceConfig = new()
            {
                AllowanceGroupingValue = "x",
                ConsumptionGroupingValue = "x",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
                AllowanceDisplayName = "x",
                ConsumptionDisplayName = "x",
            },
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingMinimumCompositeValidationWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingMinimumCompositePrice()
        {
            Cadence = NewFloatingMinimumCompositePriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MinimumCompositeConfig = new() { MinimumAmount = "minimum_amount", Prorated = true },
            ModelType = NewFloatingMinimumCompositePriceModelType.MinimumComposite,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void PercentValidationWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelPercent()
        {
            Cadence = Subscriptions::PriceModelPercentCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            PercentConfig = new()
            {
                Percent = 1,
                MaximumAmount = "maximum_amount",
                MinimumAmount = "minimum_amount",
                Prorated = true,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void EventOutputValidationWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelEventOutput()
        {
            Cadence = Subscriptions::PriceModelEventOutputCadence.OneTime,
            Currency = "currency",
            EventOutputConfig = new()
            {
                UnitRatingKey = "x",
                DefaultUnitRate = "default_unit_rate",
                GroupingKey = "grouping_key",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void UnitWithMultiplierValidationWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelUnitWithMultiplier()
        {
            Cadence = Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            UnitWithMultiplierConfig = new()
            {
                DefaultDisplayName = "x",
                DisplayNameKey = "x",
                MultiplierKey = "x",
                UnitAmount = "unit_amount",
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        value.Validate();
    }

    [Fact]
    public void NewFloatingUnitSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingUnitPrice()
        {
            Cadence = NewFloatingUnitPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingUnitPriceModelType.Unit,
            Name = "Annual fee",
            UnitConfig = new()
            {
                UnitAmount = "unit_amount",
                Prorated = true,
                ScalingFactor = 0,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingTieredSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingTieredPrice()
        {
            Cadence = NewFloatingTieredPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingTieredPriceModelType.Tiered,
            Name = "Annual fee",
            TieredConfig = new()
            {
                Tiers =
                [
                    new()
                    {
                        FirstUnit = 0,
                        UnitAmount = "unit_amount",
                        LastUnit = 0,
                    },
                ],
                Prorated = true,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingBulkSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingBulkPrice()
        {
            BulkConfig = new([new() { UnitAmount = "unit_amount", MaximumUnits = 0 }]),
            Cadence = NewFloatingBulkPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = ModelType.Bulk,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BulkWithFiltersSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelBulkWithFilters()
        {
            BulkWithFiltersConfig = new()
            {
                Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
                Tiers =
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ],
            },
            Cadence = Subscriptions::PriceModelBulkWithFiltersCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingPackageSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingPackagePrice()
        {
            Cadence = NewFloatingPackagePriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingPackagePriceModelType.Package,
            Name = "Annual fee",
            PackageConfig = new() { PackageAmount = "package_amount", PackageSize = 1 },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingMatrixSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingMatrixPrice()
        {
            Cadence = NewFloatingMatrixPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                MatrixValues =
                [
                    new()
                    {
                        DimensionValues = ["string"],
                        UnitAmount = "unit_amount",
                        ScalingFactor = 0,
                    },
                ],
                ScalingFactor = 0,
            },
            ModelType = NewFloatingMatrixPriceModelType.Matrix,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingThresholdTotalAmountSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingThresholdTotalAmountPrice()
        {
            Cadence = NewFloatingThresholdTotalAmountPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingThresholdTotalAmountPriceModelType.ThresholdTotalAmount,
            Name = "Annual fee",
            ThresholdTotalAmountConfig = new()
            {
                ConsumptionTable =
                [
                    new() { Threshold = "threshold", TotalAmount = "total_amount" },
                    new() { Threshold = "threshold", TotalAmount = "total_amount" },
                ],
                Prorate = true,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingTieredPackageSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingTieredPackagePrice()
        {
            Cadence = NewFloatingTieredPackagePriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingTieredPackagePriceModelType.TieredPackage,
            Name = "Annual fee",
            TieredPackageConfig = new()
            {
                PackageSize = "package_size",
                Tiers =
                [
                    new() { PerUnit = "per_unit", TierLowerBound = "tier_lower_bound" },
                    new() { PerUnit = "per_unit", TierLowerBound = "tier_lower_bound" },
                ],
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingTieredWithMinimumSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingTieredWithMinimumPrice()
        {
            Cadence = NewFloatingTieredWithMinimumPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingTieredWithMinimumPriceModelType.TieredWithMinimum,
            Name = "Annual fee",
            TieredWithMinimumConfig = new()
            {
                Tiers =
                [
                    new()
                    {
                        MinimumAmount = "minimum_amount",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                    new()
                    {
                        MinimumAmount = "minimum_amount",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
                HideZeroAmountTiers = true,
                Prorate = true,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingGroupedTieredSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingGroupedTieredPrice()
        {
            Cadence = NewFloatingGroupedTieredPriceCadence.OneTime,
            Currency = "currency",
            GroupedTieredConfig = new()
            {
                GroupingKey = "x",
                Tiers =
                [
                    new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" },
                    new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" },
                ],
            },
            ItemID = "item_id",
            ModelType = NewFloatingGroupedTieredPriceModelType.GroupedTiered,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void GroupedTieredMatrixSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelGroupedTieredMatrix()
        {
            Cadence = Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime,
            Currency = "currency",
            GroupedTieredMatrixConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimension = "x",
                Tiers =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingTieredPackageWithMinimumSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingTieredPackageWithMinimumPrice()
        {
            Cadence = NewFloatingTieredPackageWithMinimumPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingTieredPackageWithMinimumPriceModelType.TieredPackageWithMinimum,
            Name = "Annual fee",
            TieredPackageWithMinimumConfig = new()
            {
                PackageSize = 0,
                Tiers =
                [
                    new()
                    {
                        MinimumAmount = "minimum_amount",
                        PerUnit = "per_unit",
                        TierLowerBound = "tier_lower_bound",
                    },
                    new()
                    {
                        MinimumAmount = "minimum_amount",
                        PerUnit = "per_unit",
                        TierLowerBound = "tier_lower_bound",
                    },
                ],
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingPackageWithAllocationSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingPackageWithAllocationPrice()
        {
            Cadence = NewFloatingPackageWithAllocationPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingPackageWithAllocationPriceModelType.PackageWithAllocation,
            Name = "Annual fee",
            PackageWithAllocationConfig = new()
            {
                Allocation = "allocation",
                PackageAmount = "package_amount",
                PackageSize = "package_size",
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingUnitWithPercentSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingUnitWithPercentPrice()
        {
            Cadence = NewFloatingUnitWithPercentPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingUnitWithPercentPriceModelType.UnitWithPercent,
            Name = "Annual fee",
            UnitWithPercentConfig = new() { Percent = "percent", UnitAmount = "unit_amount" },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingMatrixWithAllocationSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingMatrixWithAllocationPrice()
        {
            Cadence = NewFloatingMatrixWithAllocationPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixWithAllocationConfig = new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                MatrixValues =
                [
                    new()
                    {
                        DimensionValues = ["string"],
                        UnitAmount = "unit_amount",
                        ScalingFactor = "scaling_factor",
                    },
                ],
                ScalingFactor = "scaling_factor",
            },
            ModelType = NewFloatingMatrixWithAllocationPriceModelType.MatrixWithAllocation,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TieredMatrixWithAllocationSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelTieredMatrixWithAllocation()
        {
            Cadence = Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            TieredMatrixWithAllocationConfig = new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MatrixWithThresholdDiscountsSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value =
            new Subscriptions::PriceModelMatrixWithThresholdDiscounts()
            {
                Cadence = Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime,
                Currency = "currency",
                ItemID = "item_id",
                MatrixWithThresholdDiscountsConfig = new()
                {
                    DefaultUnitAmount = "default_unit_amount",
                    FirstDimension = "first_dimension",
                    MatrixValues =
                    [
                        new()
                        {
                            FirstDimensionValue = "first_dimension_value",
                            UnitAmount = "unit_amount",
                            SecondDimensionValue = "second_dimension_value",
                        },
                    ],
                    SecondDimension = "second_dimension",
                    ThresholdDiscountGroups =
                    [
                        new()
                        {
                            AboveThresholdDiscountPercentage =
                                "above_threshold_discount_percentage",
                            BelowThresholdDiscountPercentage =
                                "below_threshold_discount_percentage",
                            CellCoordinates = "cell_coordinates",
                            ThresholdAmount = "threshold_amount",
                            Description = "description",
                        },
                    ],
                },
                Name = "Annual fee",
                BillableMetricID = "billable_metric_id",
                BilledInAdvance = true,
                BillingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                ConversionRate = 0,
                ConversionRateConfig = new SharedUnitConversionRateConfig()
                {
                    ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                    UnitConfig = new("unit_amount"),
                },
                DimensionalPriceConfiguration = new()
                {
                    DimensionValues = ["x"],
                    DimensionalPriceGroupID = "dimensional_price_group_id",
                    ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
                },
                ExternalPriceID = "external_price_id",
                FixedPriceQuantity = 0,
                InvoiceGroupingKey = "x",
                InvoicingCycleConfiguration = new()
                {
                    Duration = 0,
                    DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
                },
                LicenseTypeID = "license_type_id",
                Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingTieredWithProrationSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingTieredWithProrationPrice()
        {
            Cadence = NewFloatingTieredWithProrationPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingTieredWithProrationPriceModelType.TieredWithProration,
            Name = "Annual fee",
            TieredWithProrationConfig = new(
                [new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" }]
            ),
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingUnitWithProrationSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingUnitWithProrationPrice()
        {
            Cadence = NewFloatingUnitWithProrationPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingUnitWithProrationPriceModelType.UnitWithProration,
            Name = "Annual fee",
            UnitWithProrationConfig = new("unit_amount"),
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingGroupedAllocationSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingGroupedAllocationPrice()
        {
            Cadence = NewFloatingGroupedAllocationPriceCadence.OneTime,
            Currency = "currency",
            GroupedAllocationConfig = new()
            {
                Allocation = "allocation",
                GroupingKey = "x",
                OverageUnitRate = "overage_unit_rate",
            },
            ItemID = "item_id",
            ModelType = NewFloatingGroupedAllocationPriceModelType.GroupedAllocation,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingBulkWithProrationSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingBulkWithProrationPrice()
        {
            BulkWithProrationConfig = new(
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ]
            ),
            Cadence = NewFloatingBulkWithProrationPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingBulkWithProrationPriceModelType.BulkWithProration,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingGroupedWithProratedMinimumSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingGroupedWithProratedMinimumPrice()
        {
            Cadence = NewFloatingGroupedWithProratedMinimumPriceCadence.OneTime,
            Currency = "currency",
            GroupedWithProratedMinimumConfig = new()
            {
                GroupingKey = "x",
                Minimum = "minimum",
                UnitRate = "unit_rate",
            },
            ItemID = "item_id",
            ModelType =
                NewFloatingGroupedWithProratedMinimumPriceModelType.GroupedWithProratedMinimum,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingGroupedWithMeteredMinimumSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingGroupedWithMeteredMinimumPrice()
        {
            Cadence = NewFloatingGroupedWithMeteredMinimumPriceCadence.OneTime,
            Currency = "currency",
            GroupedWithMeteredMinimumConfig = new()
            {
                GroupingKey = "x",
                MinimumUnitAmount = "minimum_unit_amount",
                PricingKey = "pricing_key",
                ScalingFactors =
                [
                    new() { ScalingFactorValue = "scaling_factor", ScalingValue = "scaling_value" },
                ],
                ScalingKey = "scaling_key",
                UnitAmounts =
                [
                    new() { PricingValue = "pricing_value", UnitAmountValue = "unit_amount" },
                ],
            },
            ItemID = "item_id",
            ModelType =
                NewFloatingGroupedWithMeteredMinimumPriceModelType.GroupedWithMeteredMinimum,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void GroupedWithMinMaxThresholdsSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelGroupedWithMinMaxThresholds()
        {
            Cadence = Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime,
            Currency = "currency",
            GroupedWithMinMaxThresholdsConfig = new()
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingMatrixWithDisplayNameSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingMatrixWithDisplayNamePrice()
        {
            Cadence = NewFloatingMatrixWithDisplayNamePriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixWithDisplayNameConfig = new()
            {
                Dimension = "dimension",
                UnitAmounts =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        DisplayName = "display_name",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            ModelType = NewFloatingMatrixWithDisplayNamePriceModelType.MatrixWithDisplayName,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingGroupedTieredPackageSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingGroupedTieredPackagePrice()
        {
            Cadence = NewFloatingGroupedTieredPackagePriceCadence.OneTime,
            Currency = "currency",
            GroupedTieredPackageConfig = new()
            {
                GroupingKey = "x",
                PackageSize = "package_size",
                Tiers =
                [
                    new() { PerUnit = "per_unit", TierLowerBound = "tier_lower_bound" },
                    new() { PerUnit = "per_unit", TierLowerBound = "tier_lower_bound" },
                ],
            },
            ItemID = "item_id",
            ModelType = NewFloatingGroupedTieredPackagePriceModelType.GroupedTieredPackage,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingMaxGroupTieredPackageSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingMaxGroupTieredPackagePrice()
        {
            Cadence = NewFloatingMaxGroupTieredPackagePriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MaxGroupTieredPackageConfig = new()
            {
                GroupingKey = "x",
                PackageSize = "package_size",
                Tiers =
                [
                    new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" },
                    new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" },
                ],
            },
            ModelType = NewFloatingMaxGroupTieredPackagePriceModelType.MaxGroupTieredPackage,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingScalableMatrixWithUnitPricingSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingScalableMatrixWithUnitPricingPrice()
        {
            Cadence = NewFloatingScalableMatrixWithUnitPricingPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType =
                NewFloatingScalableMatrixWithUnitPricingPriceModelType.ScalableMatrixWithUnitPricing,
            Name = "Annual fee",
            ScalableMatrixWithUnitPricingConfig = new()
            {
                FirstDimension = "first_dimension",
                MatrixScalingFactors =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        ScalingFactor = "scaling_factor",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                UnitPrice = "unit_price",
                GroupingKey = "x",
                Prorate = true,
                SecondDimension = "second_dimension",
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingScalableMatrixWithTieredPricingSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingScalableMatrixWithTieredPricingPrice()
        {
            Cadence = NewFloatingScalableMatrixWithTieredPricingPriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            ModelType =
                NewFloatingScalableMatrixWithTieredPricingPriceModelType.ScalableMatrixWithTieredPricing,
            Name = "Annual fee",
            ScalableMatrixWithTieredPricingConfig = new()
            {
                FirstDimension = "first_dimension",
                MatrixScalingFactors =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        ScalingFactor = "scaling_factor",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                Tiers =
                [
                    new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" },
                    new() { TierLowerBound = "tier_lower_bound", UnitAmount = "unit_amount" },
                ],
                SecondDimension = "second_dimension",
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingCumulativeGroupedBulkSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingCumulativeGroupedBulkPrice()
        {
            Cadence = NewFloatingCumulativeGroupedBulkPriceCadence.OneTime,
            CumulativeGroupedBulkConfig = new()
            {
                DimensionValues =
                [
                    new()
                    {
                        GroupingKey = "x",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
                Group = "group",
            },
            Currency = "currency",
            ItemID = "item_id",
            ModelType = NewFloatingCumulativeGroupedBulkPriceModelType.CumulativeGroupedBulk,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CumulativeGroupedAllocationSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelCumulativeGroupedAllocation()
        {
            Cadence = Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime,
            CumulativeGroupedAllocationConfig = new()
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            },
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DailyCreditAllowanceSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelDailyCreditAllowance()
        {
            Cadence = Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime,
            Currency = "currency",
            DailyCreditAllowanceConfig = new()
            {
                DailyAllowance = "daily_allowance",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                EventDayProperty = "x",
                MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MeteredAllowanceSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelMeteredAllowance()
        {
            Cadence = Subscriptions::PriceModelMeteredAllowanceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MeteredAllowanceConfig = new()
            {
                AllowanceGroupingValue = "x",
                ConsumptionGroupingValue = "x",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
                AllowanceDisplayName = "x",
                ConsumptionDisplayName = "x",
            },
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewFloatingMinimumCompositeSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new NewFloatingMinimumCompositePrice()
        {
            Cadence = NewFloatingMinimumCompositePriceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MinimumCompositeConfig = new() { MinimumAmount = "minimum_amount", Prorated = true },
            ModelType = NewFloatingMinimumCompositePriceModelType.MinimumComposite,
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PercentSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelPercent()
        {
            Cadence = Subscriptions::PriceModelPercentCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            PercentConfig = new()
            {
                Percent = 1,
                MaximumAmount = "maximum_amount",
                MinimumAmount = "minimum_amount",
                Prorated = true,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EventOutputSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelEventOutput()
        {
            Cadence = Subscriptions::PriceModelEventOutputCadence.OneTime,
            Currency = "currency",
            EventOutputConfig = new()
            {
                UnitRatingKey = "x",
                DefaultUnitRate = "default_unit_rate",
                GroupingKey = "grouping_key",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UnitWithMultiplierSerializationRoundtripWorks()
    {
        Subscriptions::PriceModel value = new Subscriptions::PriceModelUnitWithMultiplier()
        {
            Cadence = Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            UnitWithMultiplierConfig = new()
            {
                DefaultDisplayName = "x",
                DisplayNameKey = "x",
                MultiplierKey = "x",
                UnitAmount = "unit_amount",
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModel>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelBulkWithFiltersTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFilters
        {
            BulkWithFiltersConfig = new()
            {
                Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
                Tiers =
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ],
            },
            Cadence = Subscriptions::PriceModelBulkWithFiltersCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfig expectedBulkWithFiltersConfig =
            new()
            {
                Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
                Tiers =
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ],
            };
        ApiEnum<string, Subscriptions::PriceModelBulkWithFiltersCadence> expectedCadence =
            Subscriptions::PriceModelBulkWithFiltersCadence.OneTime;
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("bulk_with_filters");
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelBulkWithFiltersConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedBulkWithFiltersConfig, model.BulkWithFiltersConfig);
        Assert.Equal(expectedCadence, model.Cadence);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, model.ModelType));
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedBillableMetricID, model.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, model.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, model.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, model.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, model.ConversionRateConfig);
        Assert.Equal(expectedDimensionalPriceConfiguration, model.DimensionalPriceConfiguration);
        Assert.Equal(expectedExternalPriceID, model.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, model.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, model.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, model.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFilters
        {
            BulkWithFiltersConfig = new()
            {
                Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
                Tiers =
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ],
            },
            Cadence = Subscriptions::PriceModelBulkWithFiltersCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModelBulkWithFilters>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFilters
        {
            BulkWithFiltersConfig = new()
            {
                Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
                Tiers =
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ],
            },
            Cadence = Subscriptions::PriceModelBulkWithFiltersCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModelBulkWithFilters>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfig expectedBulkWithFiltersConfig =
            new()
            {
                Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
                Tiers =
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ],
            };
        ApiEnum<string, Subscriptions::PriceModelBulkWithFiltersCadence> expectedCadence =
            Subscriptions::PriceModelBulkWithFiltersCadence.OneTime;
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("bulk_with_filters");
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelBulkWithFiltersConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedBulkWithFiltersConfig, deserialized.BulkWithFiltersConfig);
        Assert.Equal(expectedCadence, deserialized.Cadence);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, deserialized.ModelType));
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedBillableMetricID, deserialized.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, deserialized.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, deserialized.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, deserialized.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, deserialized.ConversionRateConfig);
        Assert.Equal(
            expectedDimensionalPriceConfiguration,
            deserialized.DimensionalPriceConfiguration
        );
        Assert.Equal(expectedExternalPriceID, deserialized.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, deserialized.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, deserialized.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, deserialized.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFilters
        {
            BulkWithFiltersConfig = new()
            {
                Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
                Tiers =
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ],
            },
            Cadence = Subscriptions::PriceModelBulkWithFiltersCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFilters
        {
            BulkWithFiltersConfig = new()
            {
                Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
                Tiers =
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ],
            },
            Cadence = Subscriptions::PriceModelBulkWithFiltersCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
        };

        Assert.Null(model.BillableMetricID);
        Assert.False(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.False(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.False(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.False(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.False(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.False(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.False(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.False(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.False(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFilters
        {
            BulkWithFiltersConfig = new()
            {
                Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
                Tiers =
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ],
            },
            Cadence = Subscriptions::PriceModelBulkWithFiltersCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFilters
        {
            BulkWithFiltersConfig = new()
            {
                Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
                Tiers =
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ],
            },
            Cadence = Subscriptions::PriceModelBulkWithFiltersCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        Assert.Null(model.BillableMetricID);
        Assert.True(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.True(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.True(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.True(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.True(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.True(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.True(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.True(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.True(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFilters
        {
            BulkWithFiltersConfig = new()
            {
                Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
                Tiers =
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ],
            },
            Cadence = Subscriptions::PriceModelBulkWithFiltersCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFilters
        {
            BulkWithFiltersConfig = new()
            {
                Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
                Tiers =
                [
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                    new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                ],
            },
            Cadence = Subscriptions::PriceModelBulkWithFiltersCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        Subscriptions::PriceModelBulkWithFilters copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelBulkWithFiltersBulkWithFiltersConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfig
        {
            Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
            Tiers =
            [
                new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
            ],
        };

        List<Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigFilter> expectedFilters =
        [
            new() { PropertyKey = "x", PropertyValue = "x" },
        ];
        List<Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier> expectedTiers =
        [
            new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
            new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
        ];

        Assert.Equal(expectedFilters.Count, model.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], model.Filters[i]);
        }
        Assert.Equal(expectedTiers.Count, model.Tiers.Count);
        for (int i = 0; i < expectedTiers.Count; i++)
        {
            Assert.Equal(expectedTiers[i], model.Tiers[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfig
        {
            Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
            Tiers =
            [
                new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfig>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfig
        {
            Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
            Tiers =
            [
                new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfig>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigFilter> expectedFilters =
        [
            new() { PropertyKey = "x", PropertyValue = "x" },
        ];
        List<Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier> expectedTiers =
        [
            new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
            new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
        ];

        Assert.Equal(expectedFilters.Count, deserialized.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], deserialized.Filters[i]);
        }
        Assert.Equal(expectedTiers.Count, deserialized.Tiers.Count);
        for (int i = 0; i < expectedTiers.Count; i++)
        {
            Assert.Equal(expectedTiers[i], deserialized.Tiers[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfig
        {
            Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
            Tiers =
            [
                new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfig
        {
            Filters = [new() { PropertyKey = "x", PropertyValue = "x" }],
            Tiers =
            [
                new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
                new() { UnitAmount = "unit_amount", TierLowerBound = "tier_lower_bound" },
            ],
        };

        Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelBulkWithFiltersBulkWithFiltersConfigFilterTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigFilter
        {
            PropertyKey = "x",
            PropertyValue = "x",
        };

        string expectedPropertyKey = "x";
        string expectedPropertyValue = "x";

        Assert.Equal(expectedPropertyKey, model.PropertyKey);
        Assert.Equal(expectedPropertyValue, model.PropertyValue);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigFilter
        {
            PropertyKey = "x",
            PropertyValue = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigFilter>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigFilter
        {
            PropertyKey = "x",
            PropertyValue = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigFilter>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedPropertyKey = "x";
        string expectedPropertyValue = "x";

        Assert.Equal(expectedPropertyKey, deserialized.PropertyKey);
        Assert.Equal(expectedPropertyValue, deserialized.PropertyValue);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigFilter
        {
            PropertyKey = "x",
            PropertyValue = "x",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigFilter
        {
            PropertyKey = "x",
            PropertyValue = "x",
        };

        Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigFilter copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelBulkWithFiltersBulkWithFiltersConfigTierTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier
        {
            UnitAmount = "unit_amount",
            TierLowerBound = "tier_lower_bound",
        };

        string expectedUnitAmount = "unit_amount";
        string expectedTierLowerBound = "tier_lower_bound";

        Assert.Equal(expectedUnitAmount, model.UnitAmount);
        Assert.Equal(expectedTierLowerBound, model.TierLowerBound);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier
        {
            UnitAmount = "unit_amount",
            TierLowerBound = "tier_lower_bound",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier
        {
            UnitAmount = "unit_amount",
            TierLowerBound = "tier_lower_bound",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedUnitAmount = "unit_amount";
        string expectedTierLowerBound = "tier_lower_bound";

        Assert.Equal(expectedUnitAmount, deserialized.UnitAmount);
        Assert.Equal(expectedTierLowerBound, deserialized.TierLowerBound);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier
        {
            UnitAmount = "unit_amount",
            TierLowerBound = "tier_lower_bound",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier
        {
            UnitAmount = "unit_amount",
        };

        Assert.Null(model.TierLowerBound);
        Assert.False(model.RawData.ContainsKey("tier_lower_bound"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier
        {
            UnitAmount = "unit_amount",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier
        {
            UnitAmount = "unit_amount",

            TierLowerBound = null,
        };

        Assert.Null(model.TierLowerBound);
        Assert.True(model.RawData.ContainsKey("tier_lower_bound"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier
        {
            UnitAmount = "unit_amount",

            TierLowerBound = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier
        {
            UnitAmount = "unit_amount",
            TierLowerBound = "tier_lower_bound",
        };

        Subscriptions::PriceModelBulkWithFiltersBulkWithFiltersConfigTier copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelBulkWithFiltersCadenceTest : TestBase
{
    [Theory]
    [InlineData(Subscriptions::PriceModelBulkWithFiltersCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelBulkWithFiltersCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelBulkWithFiltersCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelBulkWithFiltersCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelBulkWithFiltersCadence.Annual)]
    [InlineData(Subscriptions::PriceModelBulkWithFiltersCadence.Custom)]
    public void Validation_Works(Subscriptions::PriceModelBulkWithFiltersCadence rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelBulkWithFiltersCadence> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelBulkWithFiltersCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Subscriptions::PriceModelBulkWithFiltersCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelBulkWithFiltersCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelBulkWithFiltersCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelBulkWithFiltersCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelBulkWithFiltersCadence.Annual)]
    [InlineData(Subscriptions::PriceModelBulkWithFiltersCadence.Custom)]
    public void SerializationRoundtrip_Works(
        Subscriptions::PriceModelBulkWithFiltersCadence rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelBulkWithFiltersCadence> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelBulkWithFiltersCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelBulkWithFiltersCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelBulkWithFiltersCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelBulkWithFiltersConversionRateConfigTest : TestBase
{
    [Fact]
    public void UnitValidationWorks()
    {
        Subscriptions::PriceModelBulkWithFiltersConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        value.Validate();
    }

    [Fact]
    public void TieredValidationWorks()
    {
        Subscriptions::PriceModelBulkWithFiltersConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        value.Validate();
    }

    [Fact]
    public void UnitSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelBulkWithFiltersConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelBulkWithFiltersConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TieredSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelBulkWithFiltersConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelBulkWithFiltersConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelGroupedTieredMatrixTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrix
        {
            Cadence = Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime,
            Currency = "currency",
            GroupedTieredMatrixConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimension = "x",
                Tiers =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        ApiEnum<string, Subscriptions::PriceModelGroupedTieredMatrixCadence> expectedCadence =
            Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime;
        string expectedCurrency = "currency";
        Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfig expectedGroupedTieredMatrixConfig =
            new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimension = "x",
                Tiers =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            };
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("grouped_tiered_matrix");
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelGroupedTieredMatrixConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, model.Cadence);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedGroupedTieredMatrixConfig, model.GroupedTieredMatrixConfig);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, model.ModelType));
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedBillableMetricID, model.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, model.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, model.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, model.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, model.ConversionRateConfig);
        Assert.Equal(expectedDimensionalPriceConfiguration, model.DimensionalPriceConfiguration);
        Assert.Equal(expectedExternalPriceID, model.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, model.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, model.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, model.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrix
        {
            Cadence = Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime,
            Currency = "currency",
            GroupedTieredMatrixConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimension = "x",
                Tiers =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedTieredMatrix>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrix
        {
            Cadence = Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime,
            Currency = "currency",
            GroupedTieredMatrixConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimension = "x",
                Tiers =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedTieredMatrix>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Subscriptions::PriceModelGroupedTieredMatrixCadence> expectedCadence =
            Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime;
        string expectedCurrency = "currency";
        Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfig expectedGroupedTieredMatrixConfig =
            new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimension = "x",
                Tiers =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            };
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("grouped_tiered_matrix");
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelGroupedTieredMatrixConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, deserialized.Cadence);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedGroupedTieredMatrixConfig, deserialized.GroupedTieredMatrixConfig);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, deserialized.ModelType));
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedBillableMetricID, deserialized.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, deserialized.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, deserialized.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, deserialized.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, deserialized.ConversionRateConfig);
        Assert.Equal(
            expectedDimensionalPriceConfiguration,
            deserialized.DimensionalPriceConfiguration
        );
        Assert.Equal(expectedExternalPriceID, deserialized.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, deserialized.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, deserialized.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, deserialized.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrix
        {
            Cadence = Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime,
            Currency = "currency",
            GroupedTieredMatrixConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimension = "x",
                Tiers =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrix
        {
            Cadence = Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime,
            Currency = "currency",
            GroupedTieredMatrixConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimension = "x",
                Tiers =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            ItemID = "item_id",
            Name = "Annual fee",
        };

        Assert.Null(model.BillableMetricID);
        Assert.False(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.False(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.False(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.False(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.False(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.False(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.False(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.False(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.False(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrix
        {
            Cadence = Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime,
            Currency = "currency",
            GroupedTieredMatrixConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimension = "x",
                Tiers =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            ItemID = "item_id",
            Name = "Annual fee",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrix
        {
            Cadence = Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime,
            Currency = "currency",
            GroupedTieredMatrixConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimension = "x",
                Tiers =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            ItemID = "item_id",
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        Assert.Null(model.BillableMetricID);
        Assert.True(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.True(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.True(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.True(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.True(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.True(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.True(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.True(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.True(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrix
        {
            Cadence = Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime,
            Currency = "currency",
            GroupedTieredMatrixConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimension = "x",
                Tiers =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            ItemID = "item_id",
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrix
        {
            Cadence = Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime,
            Currency = "currency",
            GroupedTieredMatrixConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                Dimension = "x",
                Tiers =
                [
                    new()
                    {
                        DimensionValue = "dimension_value",
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        Subscriptions::PriceModelGroupedTieredMatrix copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelGroupedTieredMatrixCadenceTest : TestBase
{
    [Theory]
    [InlineData(Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelGroupedTieredMatrixCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelGroupedTieredMatrixCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelGroupedTieredMatrixCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelGroupedTieredMatrixCadence.Annual)]
    [InlineData(Subscriptions::PriceModelGroupedTieredMatrixCadence.Custom)]
    public void Validation_Works(Subscriptions::PriceModelGroupedTieredMatrixCadence rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelGroupedTieredMatrixCadence> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelGroupedTieredMatrixCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Subscriptions::PriceModelGroupedTieredMatrixCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelGroupedTieredMatrixCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelGroupedTieredMatrixCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelGroupedTieredMatrixCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelGroupedTieredMatrixCadence.Annual)]
    [InlineData(Subscriptions::PriceModelGroupedTieredMatrixCadence.Custom)]
    public void SerializationRoundtrip_Works(
        Subscriptions::PriceModelGroupedTieredMatrixCadence rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelGroupedTieredMatrixCadence> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelGroupedTieredMatrixCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelGroupedTieredMatrixCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelGroupedTieredMatrixCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelGroupedTieredMatrixGroupedTieredMatrixConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimension = "x",
            Tiers =
            [
                new()
                {
                    DimensionValue = "dimension_value",
                    TierLowerBound = "tier_lower_bound",
                    UnitAmount = "unit_amount",
                },
            ],
        };

        string expectedDefaultUnitAmount = "default_unit_amount";
        string expectedDimension = "x";
        List<Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfigTier> expectedTiers =
        [
            new()
            {
                DimensionValue = "dimension_value",
                TierLowerBound = "tier_lower_bound",
                UnitAmount = "unit_amount",
            },
        ];

        Assert.Equal(expectedDefaultUnitAmount, model.DefaultUnitAmount);
        Assert.Equal(expectedDimension, model.Dimension);
        Assert.Equal(expectedTiers.Count, model.Tiers.Count);
        for (int i = 0; i < expectedTiers.Count; i++)
        {
            Assert.Equal(expectedTiers[i], model.Tiers[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimension = "x",
            Tiers =
            [
                new()
                {
                    DimensionValue = "dimension_value",
                    TierLowerBound = "tier_lower_bound",
                    UnitAmount = "unit_amount",
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfig>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimension = "x",
            Tiers =
            [
                new()
                {
                    DimensionValue = "dimension_value",
                    TierLowerBound = "tier_lower_bound",
                    UnitAmount = "unit_amount",
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfig>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedDefaultUnitAmount = "default_unit_amount";
        string expectedDimension = "x";
        List<Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfigTier> expectedTiers =
        [
            new()
            {
                DimensionValue = "dimension_value",
                TierLowerBound = "tier_lower_bound",
                UnitAmount = "unit_amount",
            },
        ];

        Assert.Equal(expectedDefaultUnitAmount, deserialized.DefaultUnitAmount);
        Assert.Equal(expectedDimension, deserialized.Dimension);
        Assert.Equal(expectedTiers.Count, deserialized.Tiers.Count);
        for (int i = 0; i < expectedTiers.Count; i++)
        {
            Assert.Equal(expectedTiers[i], deserialized.Tiers[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimension = "x",
            Tiers =
            [
                new()
                {
                    DimensionValue = "dimension_value",
                    TierLowerBound = "tier_lower_bound",
                    UnitAmount = "unit_amount",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfig
        {
            DefaultUnitAmount = "default_unit_amount",
            Dimension = "x",
            Tiers =
            [
                new()
                {
                    DimensionValue = "dimension_value",
                    TierLowerBound = "tier_lower_bound",
                    UnitAmount = "unit_amount",
                },
            ],
        };

        Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelGroupedTieredMatrixGroupedTieredMatrixConfigTierTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfigTier
        {
            DimensionValue = "dimension_value",
            TierLowerBound = "tier_lower_bound",
            UnitAmount = "unit_amount",
        };

        string expectedDimensionValue = "dimension_value";
        string expectedTierLowerBound = "tier_lower_bound";
        string expectedUnitAmount = "unit_amount";

        Assert.Equal(expectedDimensionValue, model.DimensionValue);
        Assert.Equal(expectedTierLowerBound, model.TierLowerBound);
        Assert.Equal(expectedUnitAmount, model.UnitAmount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfigTier
        {
            DimensionValue = "dimension_value",
            TierLowerBound = "tier_lower_bound",
            UnitAmount = "unit_amount",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfigTier>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfigTier
        {
            DimensionValue = "dimension_value",
            TierLowerBound = "tier_lower_bound",
            UnitAmount = "unit_amount",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfigTier>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedDimensionValue = "dimension_value";
        string expectedTierLowerBound = "tier_lower_bound";
        string expectedUnitAmount = "unit_amount";

        Assert.Equal(expectedDimensionValue, deserialized.DimensionValue);
        Assert.Equal(expectedTierLowerBound, deserialized.TierLowerBound);
        Assert.Equal(expectedUnitAmount, deserialized.UnitAmount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfigTier
        {
            DimensionValue = "dimension_value",
            TierLowerBound = "tier_lower_bound",
            UnitAmount = "unit_amount",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfigTier
        {
            DimensionValue = "dimension_value",
            TierLowerBound = "tier_lower_bound",
            UnitAmount = "unit_amount",
        };

        Subscriptions::PriceModelGroupedTieredMatrixGroupedTieredMatrixConfigTier copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class PriceModelGroupedTieredMatrixConversionRateConfigTest : TestBase
{
    [Fact]
    public void UnitValidationWorks()
    {
        Subscriptions::PriceModelGroupedTieredMatrixConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        value.Validate();
    }

    [Fact]
    public void TieredValidationWorks()
    {
        Subscriptions::PriceModelGroupedTieredMatrixConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        value.Validate();
    }

    [Fact]
    public void UnitSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelGroupedTieredMatrixConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedTieredMatrixConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TieredSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelGroupedTieredMatrixConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedTieredMatrixConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelTieredMatrixWithAllocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelTieredMatrixWithAllocation
        {
            Cadence = Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            TieredMatrixWithAllocationConfig = new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        ApiEnum<
            string,
            Subscriptions::PriceModelTieredMatrixWithAllocationCadence
        > expectedCadence = Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime;
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement(
            "tiered_matrix_with_allocation"
        );
        string expectedName = "Annual fee";
        Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfig expectedTieredMatrixWithAllocationConfig =
            new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            };
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelTieredMatrixWithAllocationConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, model.Cadence);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, model.ModelType));
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(
            expectedTieredMatrixWithAllocationConfig,
            model.TieredMatrixWithAllocationConfig
        );
        Assert.Equal(expectedBillableMetricID, model.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, model.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, model.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, model.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, model.ConversionRateConfig);
        Assert.Equal(expectedDimensionalPriceConfiguration, model.DimensionalPriceConfiguration);
        Assert.Equal(expectedExternalPriceID, model.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, model.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, model.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, model.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelTieredMatrixWithAllocation
        {
            Cadence = Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            TieredMatrixWithAllocationConfig = new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelTieredMatrixWithAllocation>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelTieredMatrixWithAllocation
        {
            Cadence = Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            TieredMatrixWithAllocationConfig = new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelTieredMatrixWithAllocation>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Subscriptions::PriceModelTieredMatrixWithAllocationCadence
        > expectedCadence = Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime;
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement(
            "tiered_matrix_with_allocation"
        );
        string expectedName = "Annual fee";
        Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfig expectedTieredMatrixWithAllocationConfig =
            new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            };
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelTieredMatrixWithAllocationConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, deserialized.Cadence);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, deserialized.ModelType));
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(
            expectedTieredMatrixWithAllocationConfig,
            deserialized.TieredMatrixWithAllocationConfig
        );
        Assert.Equal(expectedBillableMetricID, deserialized.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, deserialized.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, deserialized.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, deserialized.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, deserialized.ConversionRateConfig);
        Assert.Equal(
            expectedDimensionalPriceConfiguration,
            deserialized.DimensionalPriceConfiguration
        );
        Assert.Equal(expectedExternalPriceID, deserialized.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, deserialized.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, deserialized.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, deserialized.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelTieredMatrixWithAllocation
        {
            Cadence = Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            TieredMatrixWithAllocationConfig = new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelTieredMatrixWithAllocation
        {
            Cadence = Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            TieredMatrixWithAllocationConfig = new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
        };

        Assert.Null(model.BillableMetricID);
        Assert.False(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.False(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.False(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.False(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.False(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.False(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.False(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.False(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.False(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelTieredMatrixWithAllocation
        {
            Cadence = Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            TieredMatrixWithAllocationConfig = new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelTieredMatrixWithAllocation
        {
            Cadence = Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            TieredMatrixWithAllocationConfig = new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        Assert.Null(model.BillableMetricID);
        Assert.True(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.True(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.True(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.True(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.True(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.True(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.True(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.True(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.True(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelTieredMatrixWithAllocation
        {
            Cadence = Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            TieredMatrixWithAllocationConfig = new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelTieredMatrixWithAllocation
        {
            Cadence = Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            TieredMatrixWithAllocationConfig = new()
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        Subscriptions::PriceModelTieredMatrixWithAllocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelTieredMatrixWithAllocationCadenceTest : TestBase
{
    [Theory]
    [InlineData(Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelTieredMatrixWithAllocationCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelTieredMatrixWithAllocationCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelTieredMatrixWithAllocationCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelTieredMatrixWithAllocationCadence.Annual)]
    [InlineData(Subscriptions::PriceModelTieredMatrixWithAllocationCadence.Custom)]
    public void Validation_Works(
        Subscriptions::PriceModelTieredMatrixWithAllocationCadence rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelTieredMatrixWithAllocationCadence> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelTieredMatrixWithAllocationCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Subscriptions::PriceModelTieredMatrixWithAllocationCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelTieredMatrixWithAllocationCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelTieredMatrixWithAllocationCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelTieredMatrixWithAllocationCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelTieredMatrixWithAllocationCadence.Annual)]
    [InlineData(Subscriptions::PriceModelTieredMatrixWithAllocationCadence.Custom)]
    public void SerializationRoundtrip_Works(
        Subscriptions::PriceModelTieredMatrixWithAllocationCadence rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelTieredMatrixWithAllocationCadence> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelTieredMatrixWithAllocationCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelTieredMatrixWithAllocationCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelTieredMatrixWithAllocationCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfig
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            };

        string expectedAllocation = "allocation";
        string expectedDefaultUnitAmount = "default_unit_amount";
        List<string> expectedDimensions = ["x"];
        List<Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfigTier> expectedTiers =
        [
            new()
            {
                DimensionValues = ["x"],
                TierLowerBound = "tier_lower_bound",
                UnitAmount = "unit_amount",
            },
        ];

        Assert.Equal(expectedAllocation, model.Allocation);
        Assert.Equal(expectedDefaultUnitAmount, model.DefaultUnitAmount);
        Assert.Equal(expectedDimensions.Count, model.Dimensions.Count);
        for (int i = 0; i < expectedDimensions.Count; i++)
        {
            Assert.Equal(expectedDimensions[i], model.Dimensions[i]);
        }
        Assert.Equal(expectedTiers.Count, model.Tiers.Count);
        for (int i = 0; i < expectedTiers.Count; i++)
        {
            Assert.Equal(expectedTiers[i], model.Tiers[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfig
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfig>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfig
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfig>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedAllocation = "allocation";
        string expectedDefaultUnitAmount = "default_unit_amount";
        List<string> expectedDimensions = ["x"];
        List<Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfigTier> expectedTiers =
        [
            new()
            {
                DimensionValues = ["x"],
                TierLowerBound = "tier_lower_bound",
                UnitAmount = "unit_amount",
            },
        ];

        Assert.Equal(expectedAllocation, deserialized.Allocation);
        Assert.Equal(expectedDefaultUnitAmount, deserialized.DefaultUnitAmount);
        Assert.Equal(expectedDimensions.Count, deserialized.Dimensions.Count);
        for (int i = 0; i < expectedDimensions.Count; i++)
        {
            Assert.Equal(expectedDimensions[i], deserialized.Dimensions[i]);
        }
        Assert.Equal(expectedTiers.Count, deserialized.Tiers.Count);
        for (int i = 0; i < expectedTiers.Count; i++)
        {
            Assert.Equal(expectedTiers[i], deserialized.Tiers[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfig
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfig
            {
                Allocation = "allocation",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["x"],
                Tiers =
                [
                    new()
                    {
                        DimensionValues = ["x"],
                        TierLowerBound = "tier_lower_bound",
                        UnitAmount = "unit_amount",
                    },
                ],
            };

        Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfig copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfigTierTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfigTier
            {
                DimensionValues = ["x"],
                TierLowerBound = "tier_lower_bound",
                UnitAmount = "unit_amount",
            };

        List<string> expectedDimensionValues = ["x"];
        string expectedTierLowerBound = "tier_lower_bound";
        string expectedUnitAmount = "unit_amount";

        Assert.Equal(expectedDimensionValues.Count, model.DimensionValues.Count);
        for (int i = 0; i < expectedDimensionValues.Count; i++)
        {
            Assert.Equal(expectedDimensionValues[i], model.DimensionValues[i]);
        }
        Assert.Equal(expectedTierLowerBound, model.TierLowerBound);
        Assert.Equal(expectedUnitAmount, model.UnitAmount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfigTier
            {
                DimensionValues = ["x"],
                TierLowerBound = "tier_lower_bound",
                UnitAmount = "unit_amount",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfigTier>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfigTier
            {
                DimensionValues = ["x"],
                TierLowerBound = "tier_lower_bound",
                UnitAmount = "unit_amount",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfigTier>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<string> expectedDimensionValues = ["x"];
        string expectedTierLowerBound = "tier_lower_bound";
        string expectedUnitAmount = "unit_amount";

        Assert.Equal(expectedDimensionValues.Count, deserialized.DimensionValues.Count);
        for (int i = 0; i < expectedDimensionValues.Count; i++)
        {
            Assert.Equal(expectedDimensionValues[i], deserialized.DimensionValues[i]);
        }
        Assert.Equal(expectedTierLowerBound, deserialized.TierLowerBound);
        Assert.Equal(expectedUnitAmount, deserialized.UnitAmount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfigTier
            {
                DimensionValues = ["x"],
                TierLowerBound = "tier_lower_bound",
                UnitAmount = "unit_amount",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfigTier
            {
                DimensionValues = ["x"],
                TierLowerBound = "tier_lower_bound",
                UnitAmount = "unit_amount",
            };

        Subscriptions::PriceModelTieredMatrixWithAllocationTieredMatrixWithAllocationConfigTier copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelTieredMatrixWithAllocationConversionRateConfigTest : TestBase
{
    [Fact]
    public void UnitValidationWorks()
    {
        Subscriptions::PriceModelTieredMatrixWithAllocationConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        value.Validate();
    }

    [Fact]
    public void TieredValidationWorks()
    {
        Subscriptions::PriceModelTieredMatrixWithAllocationConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        value.Validate();
    }

    [Fact]
    public void UnitSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelTieredMatrixWithAllocationConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelTieredMatrixWithAllocationConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TieredSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelTieredMatrixWithAllocationConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelTieredMatrixWithAllocationConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelMatrixWithThresholdDiscountsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelMatrixWithThresholdDiscounts
        {
            Cadence = Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixWithThresholdDiscountsConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            },
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        ApiEnum<
            string,
            Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence
        > expectedCadence = Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime;
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig expectedMatrixWithThresholdDiscountsConfig =
            new()
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            };
        JsonElement expectedModelType = JsonSerializer.SerializeToElement(
            "matrix_with_threshold_discounts"
        );
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelMatrixWithThresholdDiscountsConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, model.Cadence);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.Equal(
            expectedMatrixWithThresholdDiscountsConfig,
            model.MatrixWithThresholdDiscountsConfig
        );
        Assert.True(JsonElement.DeepEquals(expectedModelType, model.ModelType));
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedBillableMetricID, model.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, model.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, model.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, model.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, model.ConversionRateConfig);
        Assert.Equal(expectedDimensionalPriceConfiguration, model.DimensionalPriceConfiguration);
        Assert.Equal(expectedExternalPriceID, model.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, model.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, model.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, model.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelMatrixWithThresholdDiscounts
        {
            Cadence = Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixWithThresholdDiscountsConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            },
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMatrixWithThresholdDiscounts>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelMatrixWithThresholdDiscounts
        {
            Cadence = Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixWithThresholdDiscountsConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            },
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMatrixWithThresholdDiscounts>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence
        > expectedCadence = Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime;
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig expectedMatrixWithThresholdDiscountsConfig =
            new()
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            };
        JsonElement expectedModelType = JsonSerializer.SerializeToElement(
            "matrix_with_threshold_discounts"
        );
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelMatrixWithThresholdDiscountsConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, deserialized.Cadence);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.Equal(
            expectedMatrixWithThresholdDiscountsConfig,
            deserialized.MatrixWithThresholdDiscountsConfig
        );
        Assert.True(JsonElement.DeepEquals(expectedModelType, deserialized.ModelType));
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedBillableMetricID, deserialized.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, deserialized.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, deserialized.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, deserialized.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, deserialized.ConversionRateConfig);
        Assert.Equal(
            expectedDimensionalPriceConfiguration,
            deserialized.DimensionalPriceConfiguration
        );
        Assert.Equal(expectedExternalPriceID, deserialized.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, deserialized.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, deserialized.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, deserialized.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelMatrixWithThresholdDiscounts
        {
            Cadence = Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixWithThresholdDiscountsConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            },
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelMatrixWithThresholdDiscounts
        {
            Cadence = Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixWithThresholdDiscountsConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            },
            Name = "Annual fee",
        };

        Assert.Null(model.BillableMetricID);
        Assert.False(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.False(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.False(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.False(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.False(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.False(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.False(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.False(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.False(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelMatrixWithThresholdDiscounts
        {
            Cadence = Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixWithThresholdDiscountsConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            },
            Name = "Annual fee",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelMatrixWithThresholdDiscounts
        {
            Cadence = Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixWithThresholdDiscountsConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            },
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        Assert.Null(model.BillableMetricID);
        Assert.True(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.True(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.True(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.True(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.True(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.True(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.True(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.True(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.True(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelMatrixWithThresholdDiscounts
        {
            Cadence = Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixWithThresholdDiscountsConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            },
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelMatrixWithThresholdDiscounts
        {
            Cadence = Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MatrixWithThresholdDiscountsConfig = new()
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            },
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        Subscriptions::PriceModelMatrixWithThresholdDiscounts copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelMatrixWithThresholdDiscountsCadenceTest : TestBase
{
    [Theory]
    [InlineData(Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.Annual)]
    [InlineData(Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.Custom)]
    public void Validation_Works(
        Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.Annual)]
    [InlineData(Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence.Custom)]
    public void SerializationRoundtrip_Works(
        Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelMatrixWithThresholdDiscountsCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            };

        string expectedDefaultUnitAmount = "default_unit_amount";
        string expectedFirstDimension = "first_dimension";
        List<Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue> expectedMatrixValues =
        [
            new()
            {
                FirstDimensionValue = "first_dimension_value",
                UnitAmount = "unit_amount",
                SecondDimensionValue = "second_dimension_value",
            },
        ];
        string expectedSecondDimension = "second_dimension";
        List<Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup> expectedThresholdDiscountGroups =
        [
            new()
            {
                AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                CellCoordinates = "cell_coordinates",
                ThresholdAmount = "threshold_amount",
                Description = "description",
            },
        ];

        Assert.Equal(expectedDefaultUnitAmount, model.DefaultUnitAmount);
        Assert.Equal(expectedFirstDimension, model.FirstDimension);
        Assert.Equal(expectedMatrixValues.Count, model.MatrixValues.Count);
        for (int i = 0; i < expectedMatrixValues.Count; i++)
        {
            Assert.Equal(expectedMatrixValues[i], model.MatrixValues[i]);
        }
        Assert.Equal(expectedSecondDimension, model.SecondDimension);
        Assert.NotNull(model.ThresholdDiscountGroups);
        Assert.Equal(expectedThresholdDiscountGroups.Count, model.ThresholdDiscountGroups.Count);
        for (int i = 0; i < expectedThresholdDiscountGroups.Count; i++)
        {
            Assert.Equal(expectedThresholdDiscountGroups[i], model.ThresholdDiscountGroups[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedDefaultUnitAmount = "default_unit_amount";
        string expectedFirstDimension = "first_dimension";
        List<Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue> expectedMatrixValues =
        [
            new()
            {
                FirstDimensionValue = "first_dimension_value",
                UnitAmount = "unit_amount",
                SecondDimensionValue = "second_dimension_value",
            },
        ];
        string expectedSecondDimension = "second_dimension";
        List<Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup> expectedThresholdDiscountGroups =
        [
            new()
            {
                AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                CellCoordinates = "cell_coordinates",
                ThresholdAmount = "threshold_amount",
                Description = "description",
            },
        ];

        Assert.Equal(expectedDefaultUnitAmount, deserialized.DefaultUnitAmount);
        Assert.Equal(expectedFirstDimension, deserialized.FirstDimension);
        Assert.Equal(expectedMatrixValues.Count, deserialized.MatrixValues.Count);
        for (int i = 0; i < expectedMatrixValues.Count; i++)
        {
            Assert.Equal(expectedMatrixValues[i], deserialized.MatrixValues[i]);
        }
        Assert.Equal(expectedSecondDimension, deserialized.SecondDimension);
        Assert.NotNull(deserialized.ThresholdDiscountGroups);
        Assert.Equal(
            expectedThresholdDiscountGroups.Count,
            deserialized.ThresholdDiscountGroups.Count
        );
        for (int i = 0; i < expectedThresholdDiscountGroups.Count; i++)
        {
            Assert.Equal(
                expectedThresholdDiscountGroups[i],
                deserialized.ThresholdDiscountGroups[i]
            );
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
            };

        Assert.Null(model.ThresholdDiscountGroups);
        Assert.False(model.RawData.ContainsKey("threshold_discount_groups"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",

                // Null should be interpreted as omitted for these properties
                ThresholdDiscountGroups = null,
            };

        Assert.Null(model.ThresholdDiscountGroups);
        Assert.False(model.RawData.ContainsKey("threshold_discount_groups"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",

                // Null should be interpreted as omitted for these properties
                ThresholdDiscountGroups = null,
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            };

        Assert.Null(model.SecondDimension);
        Assert.False(model.RawData.ContainsKey("second_dimension"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],

                SecondDimension = null,
            };

        Assert.Null(model.SecondDimension);
        Assert.True(model.RawData.ContainsKey("second_dimension"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],

                SecondDimension = null,
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig
            {
                DefaultUnitAmount = "default_unit_amount",
                FirstDimension = "first_dimension",
                MatrixValues =
                [
                    new()
                    {
                        FirstDimensionValue = "first_dimension_value",
                        UnitAmount = "unit_amount",
                        SecondDimensionValue = "second_dimension_value",
                    },
                ],
                SecondDimension = "second_dimension",
                ThresholdDiscountGroups =
                [
                    new()
                    {
                        AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                        BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                        CellCoordinates = "cell_coordinates",
                        ThresholdAmount = "threshold_amount",
                        Description = "description",
                    },
                ],
            };

        Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfig copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValueTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue
            {
                FirstDimensionValue = "first_dimension_value",
                UnitAmount = "unit_amount",
                SecondDimensionValue = "second_dimension_value",
            };

        string expectedFirstDimensionValue = "first_dimension_value";
        string expectedUnitAmount = "unit_amount";
        string expectedSecondDimensionValue = "second_dimension_value";

        Assert.Equal(expectedFirstDimensionValue, model.FirstDimensionValue);
        Assert.Equal(expectedUnitAmount, model.UnitAmount);
        Assert.Equal(expectedSecondDimensionValue, model.SecondDimensionValue);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue
            {
                FirstDimensionValue = "first_dimension_value",
                UnitAmount = "unit_amount",
                SecondDimensionValue = "second_dimension_value",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue
            {
                FirstDimensionValue = "first_dimension_value",
                UnitAmount = "unit_amount",
                SecondDimensionValue = "second_dimension_value",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedFirstDimensionValue = "first_dimension_value";
        string expectedUnitAmount = "unit_amount";
        string expectedSecondDimensionValue = "second_dimension_value";

        Assert.Equal(expectedFirstDimensionValue, deserialized.FirstDimensionValue);
        Assert.Equal(expectedUnitAmount, deserialized.UnitAmount);
        Assert.Equal(expectedSecondDimensionValue, deserialized.SecondDimensionValue);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue
            {
                FirstDimensionValue = "first_dimension_value",
                UnitAmount = "unit_amount",
                SecondDimensionValue = "second_dimension_value",
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue
            {
                FirstDimensionValue = "first_dimension_value",
                UnitAmount = "unit_amount",
            };

        Assert.Null(model.SecondDimensionValue);
        Assert.False(model.RawData.ContainsKey("second_dimension_value"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue
            {
                FirstDimensionValue = "first_dimension_value",
                UnitAmount = "unit_amount",
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue
            {
                FirstDimensionValue = "first_dimension_value",
                UnitAmount = "unit_amount",

                SecondDimensionValue = null,
            };

        Assert.Null(model.SecondDimensionValue);
        Assert.True(model.RawData.ContainsKey("second_dimension_value"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue
            {
                FirstDimensionValue = "first_dimension_value",
                UnitAmount = "unit_amount",

                SecondDimensionValue = null,
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue
            {
                FirstDimensionValue = "first_dimension_value",
                UnitAmount = "unit_amount",
                SecondDimensionValue = "second_dimension_value",
            };

        Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigMatrixValue copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroupTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup
            {
                AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                CellCoordinates = "cell_coordinates",
                ThresholdAmount = "threshold_amount",
                Description = "description",
            };

        string expectedAboveThresholdDiscountPercentage = "above_threshold_discount_percentage";
        string expectedBelowThresholdDiscountPercentage = "below_threshold_discount_percentage";
        string expectedCellCoordinates = "cell_coordinates";
        string expectedThresholdAmount = "threshold_amount";
        string expectedDescription = "description";

        Assert.Equal(
            expectedAboveThresholdDiscountPercentage,
            model.AboveThresholdDiscountPercentage
        );
        Assert.Equal(
            expectedBelowThresholdDiscountPercentage,
            model.BelowThresholdDiscountPercentage
        );
        Assert.Equal(expectedCellCoordinates, model.CellCoordinates);
        Assert.Equal(expectedThresholdAmount, model.ThresholdAmount);
        Assert.Equal(expectedDescription, model.Description);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup
            {
                AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                CellCoordinates = "cell_coordinates",
                ThresholdAmount = "threshold_amount",
                Description = "description",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup
            {
                AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                CellCoordinates = "cell_coordinates",
                ThresholdAmount = "threshold_amount",
                Description = "description",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedAboveThresholdDiscountPercentage = "above_threshold_discount_percentage";
        string expectedBelowThresholdDiscountPercentage = "below_threshold_discount_percentage";
        string expectedCellCoordinates = "cell_coordinates";
        string expectedThresholdAmount = "threshold_amount";
        string expectedDescription = "description";

        Assert.Equal(
            expectedAboveThresholdDiscountPercentage,
            deserialized.AboveThresholdDiscountPercentage
        );
        Assert.Equal(
            expectedBelowThresholdDiscountPercentage,
            deserialized.BelowThresholdDiscountPercentage
        );
        Assert.Equal(expectedCellCoordinates, deserialized.CellCoordinates);
        Assert.Equal(expectedThresholdAmount, deserialized.ThresholdAmount);
        Assert.Equal(expectedDescription, deserialized.Description);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup
            {
                AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                CellCoordinates = "cell_coordinates",
                ThresholdAmount = "threshold_amount",
                Description = "description",
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup
            {
                AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                CellCoordinates = "cell_coordinates",
                ThresholdAmount = "threshold_amount",
            };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup
            {
                AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                CellCoordinates = "cell_coordinates",
                ThresholdAmount = "threshold_amount",
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup
            {
                AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                CellCoordinates = "cell_coordinates",
                ThresholdAmount = "threshold_amount",

                Description = null,
            };

        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup
            {
                AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                CellCoordinates = "cell_coordinates",
                ThresholdAmount = "threshold_amount",

                Description = null,
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup
            {
                AboveThresholdDiscountPercentage = "above_threshold_discount_percentage",
                BelowThresholdDiscountPercentage = "below_threshold_discount_percentage",
                CellCoordinates = "cell_coordinates",
                ThresholdAmount = "threshold_amount",
                Description = "description",
            };

        Subscriptions::PriceModelMatrixWithThresholdDiscountsMatrixWithThresholdDiscountsConfigThresholdDiscountGroup copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelMatrixWithThresholdDiscountsConversionRateConfigTest : TestBase
{
    [Fact]
    public void UnitValidationWorks()
    {
        Subscriptions::PriceModelMatrixWithThresholdDiscountsConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        value.Validate();
    }

    [Fact]
    public void TieredValidationWorks()
    {
        Subscriptions::PriceModelMatrixWithThresholdDiscountsConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        value.Validate();
    }

    [Fact]
    public void UnitSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelMatrixWithThresholdDiscountsConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMatrixWithThresholdDiscountsConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TieredSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelMatrixWithThresholdDiscountsConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMatrixWithThresholdDiscountsConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelGroupedWithMinMaxThresholdsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelGroupedWithMinMaxThresholds
        {
            Cadence = Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime,
            Currency = "currency",
            GroupedWithMinMaxThresholdsConfig = new()
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        ApiEnum<
            string,
            Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence
        > expectedCadence = Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime;
        string expectedCurrency = "currency";
        Subscriptions::PriceModelGroupedWithMinMaxThresholdsGroupedWithMinMaxThresholdsConfig expectedGroupedWithMinMaxThresholdsConfig =
            new()
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            };
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement(
            "grouped_with_min_max_thresholds"
        );
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelGroupedWithMinMaxThresholdsConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, model.Cadence);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(
            expectedGroupedWithMinMaxThresholdsConfig,
            model.GroupedWithMinMaxThresholdsConfig
        );
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, model.ModelType));
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedBillableMetricID, model.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, model.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, model.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, model.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, model.ConversionRateConfig);
        Assert.Equal(expectedDimensionalPriceConfiguration, model.DimensionalPriceConfiguration);
        Assert.Equal(expectedExternalPriceID, model.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, model.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, model.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, model.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelGroupedWithMinMaxThresholds
        {
            Cadence = Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime,
            Currency = "currency",
            GroupedWithMinMaxThresholdsConfig = new()
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedWithMinMaxThresholds>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelGroupedWithMinMaxThresholds
        {
            Cadence = Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime,
            Currency = "currency",
            GroupedWithMinMaxThresholdsConfig = new()
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedWithMinMaxThresholds>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence
        > expectedCadence = Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime;
        string expectedCurrency = "currency";
        Subscriptions::PriceModelGroupedWithMinMaxThresholdsGroupedWithMinMaxThresholdsConfig expectedGroupedWithMinMaxThresholdsConfig =
            new()
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            };
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement(
            "grouped_with_min_max_thresholds"
        );
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelGroupedWithMinMaxThresholdsConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, deserialized.Cadence);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(
            expectedGroupedWithMinMaxThresholdsConfig,
            deserialized.GroupedWithMinMaxThresholdsConfig
        );
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, deserialized.ModelType));
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedBillableMetricID, deserialized.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, deserialized.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, deserialized.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, deserialized.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, deserialized.ConversionRateConfig);
        Assert.Equal(
            expectedDimensionalPriceConfiguration,
            deserialized.DimensionalPriceConfiguration
        );
        Assert.Equal(expectedExternalPriceID, deserialized.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, deserialized.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, deserialized.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, deserialized.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelGroupedWithMinMaxThresholds
        {
            Cadence = Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime,
            Currency = "currency",
            GroupedWithMinMaxThresholdsConfig = new()
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelGroupedWithMinMaxThresholds
        {
            Cadence = Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime,
            Currency = "currency",
            GroupedWithMinMaxThresholdsConfig = new()
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            },
            ItemID = "item_id",
            Name = "Annual fee",
        };

        Assert.Null(model.BillableMetricID);
        Assert.False(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.False(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.False(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.False(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.False(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.False(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.False(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.False(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.False(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelGroupedWithMinMaxThresholds
        {
            Cadence = Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime,
            Currency = "currency",
            GroupedWithMinMaxThresholdsConfig = new()
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            },
            ItemID = "item_id",
            Name = "Annual fee",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelGroupedWithMinMaxThresholds
        {
            Cadence = Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime,
            Currency = "currency",
            GroupedWithMinMaxThresholdsConfig = new()
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            },
            ItemID = "item_id",
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        Assert.Null(model.BillableMetricID);
        Assert.True(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.True(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.True(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.True(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.True(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.True(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.True(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.True(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.True(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelGroupedWithMinMaxThresholds
        {
            Cadence = Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime,
            Currency = "currency",
            GroupedWithMinMaxThresholdsConfig = new()
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            },
            ItemID = "item_id",
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelGroupedWithMinMaxThresholds
        {
            Cadence = Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime,
            Currency = "currency",
            GroupedWithMinMaxThresholdsConfig = new()
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        Subscriptions::PriceModelGroupedWithMinMaxThresholds copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelGroupedWithMinMaxThresholdsCadenceTest : TestBase
{
    [Theory]
    [InlineData(Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.Annual)]
    [InlineData(Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.Custom)]
    public void Validation_Works(
        Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.Annual)]
    [InlineData(Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence.Custom)]
    public void SerializationRoundtrip_Works(
        Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelGroupedWithMinMaxThresholdsCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelGroupedWithMinMaxThresholdsGroupedWithMinMaxThresholdsConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelGroupedWithMinMaxThresholdsGroupedWithMinMaxThresholdsConfig
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            };

        string expectedGroupingKey = "x";
        string expectedMaximumCharge = "maximum_charge";
        string expectedMinimumCharge = "minimum_charge";
        string expectedPerUnitRate = "per_unit_rate";

        Assert.Equal(expectedGroupingKey, model.GroupingKey);
        Assert.Equal(expectedMaximumCharge, model.MaximumCharge);
        Assert.Equal(expectedMinimumCharge, model.MinimumCharge);
        Assert.Equal(expectedPerUnitRate, model.PerUnitRate);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelGroupedWithMinMaxThresholdsGroupedWithMinMaxThresholdsConfig
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedWithMinMaxThresholdsGroupedWithMinMaxThresholdsConfig>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Subscriptions::PriceModelGroupedWithMinMaxThresholdsGroupedWithMinMaxThresholdsConfig
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedWithMinMaxThresholdsGroupedWithMinMaxThresholdsConfig>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedGroupingKey = "x";
        string expectedMaximumCharge = "maximum_charge";
        string expectedMinimumCharge = "minimum_charge";
        string expectedPerUnitRate = "per_unit_rate";

        Assert.Equal(expectedGroupingKey, deserialized.GroupingKey);
        Assert.Equal(expectedMaximumCharge, deserialized.MaximumCharge);
        Assert.Equal(expectedMinimumCharge, deserialized.MinimumCharge);
        Assert.Equal(expectedPerUnitRate, deserialized.PerUnitRate);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new Subscriptions::PriceModelGroupedWithMinMaxThresholdsGroupedWithMinMaxThresholdsConfig
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new Subscriptions::PriceModelGroupedWithMinMaxThresholdsGroupedWithMinMaxThresholdsConfig
            {
                GroupingKey = "x",
                MaximumCharge = "maximum_charge",
                MinimumCharge = "minimum_charge",
                PerUnitRate = "per_unit_rate",
            };

        Subscriptions::PriceModelGroupedWithMinMaxThresholdsGroupedWithMinMaxThresholdsConfig copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelGroupedWithMinMaxThresholdsConversionRateConfigTest : TestBase
{
    [Fact]
    public void UnitValidationWorks()
    {
        Subscriptions::PriceModelGroupedWithMinMaxThresholdsConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        value.Validate();
    }

    [Fact]
    public void TieredValidationWorks()
    {
        Subscriptions::PriceModelGroupedWithMinMaxThresholdsConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        value.Validate();
    }

    [Fact]
    public void UnitSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelGroupedWithMinMaxThresholdsConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedWithMinMaxThresholdsConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TieredSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelGroupedWithMinMaxThresholdsConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelGroupedWithMinMaxThresholdsConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelCumulativeGroupedAllocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelCumulativeGroupedAllocation
        {
            Cadence = Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime,
            CumulativeGroupedAllocationConfig = new()
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            },
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        ApiEnum<
            string,
            Subscriptions::PriceModelCumulativeGroupedAllocationCadence
        > expectedCadence = Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime;
        Subscriptions::PriceModelCumulativeGroupedAllocationCumulativeGroupedAllocationConfig expectedCumulativeGroupedAllocationConfig =
            new()
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            };
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement(
            "cumulative_grouped_allocation"
        );
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelCumulativeGroupedAllocationConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, model.Cadence);
        Assert.Equal(
            expectedCumulativeGroupedAllocationConfig,
            model.CumulativeGroupedAllocationConfig
        );
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, model.ModelType));
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedBillableMetricID, model.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, model.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, model.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, model.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, model.ConversionRateConfig);
        Assert.Equal(expectedDimensionalPriceConfiguration, model.DimensionalPriceConfiguration);
        Assert.Equal(expectedExternalPriceID, model.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, model.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, model.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, model.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelCumulativeGroupedAllocation
        {
            Cadence = Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime,
            CumulativeGroupedAllocationConfig = new()
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            },
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelCumulativeGroupedAllocation>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelCumulativeGroupedAllocation
        {
            Cadence = Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime,
            CumulativeGroupedAllocationConfig = new()
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            },
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelCumulativeGroupedAllocation>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Subscriptions::PriceModelCumulativeGroupedAllocationCadence
        > expectedCadence = Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime;
        Subscriptions::PriceModelCumulativeGroupedAllocationCumulativeGroupedAllocationConfig expectedCumulativeGroupedAllocationConfig =
            new()
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            };
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement(
            "cumulative_grouped_allocation"
        );
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelCumulativeGroupedAllocationConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, deserialized.Cadence);
        Assert.Equal(
            expectedCumulativeGroupedAllocationConfig,
            deserialized.CumulativeGroupedAllocationConfig
        );
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, deserialized.ModelType));
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedBillableMetricID, deserialized.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, deserialized.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, deserialized.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, deserialized.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, deserialized.ConversionRateConfig);
        Assert.Equal(
            expectedDimensionalPriceConfiguration,
            deserialized.DimensionalPriceConfiguration
        );
        Assert.Equal(expectedExternalPriceID, deserialized.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, deserialized.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, deserialized.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, deserialized.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelCumulativeGroupedAllocation
        {
            Cadence = Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime,
            CumulativeGroupedAllocationConfig = new()
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            },
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelCumulativeGroupedAllocation
        {
            Cadence = Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime,
            CumulativeGroupedAllocationConfig = new()
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            },
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
        };

        Assert.Null(model.BillableMetricID);
        Assert.False(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.False(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.False(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.False(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.False(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.False(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.False(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.False(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.False(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelCumulativeGroupedAllocation
        {
            Cadence = Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime,
            CumulativeGroupedAllocationConfig = new()
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            },
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelCumulativeGroupedAllocation
        {
            Cadence = Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime,
            CumulativeGroupedAllocationConfig = new()
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            },
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        Assert.Null(model.BillableMetricID);
        Assert.True(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.True(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.True(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.True(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.True(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.True(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.True(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.True(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.True(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelCumulativeGroupedAllocation
        {
            Cadence = Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime,
            CumulativeGroupedAllocationConfig = new()
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            },
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelCumulativeGroupedAllocation
        {
            Cadence = Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime,
            CumulativeGroupedAllocationConfig = new()
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            },
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        Subscriptions::PriceModelCumulativeGroupedAllocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelCumulativeGroupedAllocationCadenceTest : TestBase
{
    [Theory]
    [InlineData(Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelCumulativeGroupedAllocationCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelCumulativeGroupedAllocationCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelCumulativeGroupedAllocationCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelCumulativeGroupedAllocationCadence.Annual)]
    [InlineData(Subscriptions::PriceModelCumulativeGroupedAllocationCadence.Custom)]
    public void Validation_Works(
        Subscriptions::PriceModelCumulativeGroupedAllocationCadence rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelCumulativeGroupedAllocationCadence> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelCumulativeGroupedAllocationCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Subscriptions::PriceModelCumulativeGroupedAllocationCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelCumulativeGroupedAllocationCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelCumulativeGroupedAllocationCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelCumulativeGroupedAllocationCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelCumulativeGroupedAllocationCadence.Annual)]
    [InlineData(Subscriptions::PriceModelCumulativeGroupedAllocationCadence.Custom)]
    public void SerializationRoundtrip_Works(
        Subscriptions::PriceModelCumulativeGroupedAllocationCadence rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelCumulativeGroupedAllocationCadence> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelCumulativeGroupedAllocationCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelCumulativeGroupedAllocationCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelCumulativeGroupedAllocationCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelCumulativeGroupedAllocationCumulativeGroupedAllocationConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelCumulativeGroupedAllocationCumulativeGroupedAllocationConfig
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            };

        string expectedCumulativeAllocation = "cumulative_allocation";
        string expectedGroupAllocation = "group_allocation";
        string expectedGroupingKey = "x";
        string expectedUnitAmount = "unit_amount";

        Assert.Equal(expectedCumulativeAllocation, model.CumulativeAllocation);
        Assert.Equal(expectedGroupAllocation, model.GroupAllocation);
        Assert.Equal(expectedGroupingKey, model.GroupingKey);
        Assert.Equal(expectedUnitAmount, model.UnitAmount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelCumulativeGroupedAllocationCumulativeGroupedAllocationConfig
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelCumulativeGroupedAllocationCumulativeGroupedAllocationConfig>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Subscriptions::PriceModelCumulativeGroupedAllocationCumulativeGroupedAllocationConfig
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelCumulativeGroupedAllocationCumulativeGroupedAllocationConfig>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedCumulativeAllocation = "cumulative_allocation";
        string expectedGroupAllocation = "group_allocation";
        string expectedGroupingKey = "x";
        string expectedUnitAmount = "unit_amount";

        Assert.Equal(expectedCumulativeAllocation, deserialized.CumulativeAllocation);
        Assert.Equal(expectedGroupAllocation, deserialized.GroupAllocation);
        Assert.Equal(expectedGroupingKey, deserialized.GroupingKey);
        Assert.Equal(expectedUnitAmount, deserialized.UnitAmount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new Subscriptions::PriceModelCumulativeGroupedAllocationCumulativeGroupedAllocationConfig
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new Subscriptions::PriceModelCumulativeGroupedAllocationCumulativeGroupedAllocationConfig
            {
                CumulativeAllocation = "cumulative_allocation",
                GroupAllocation = "group_allocation",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
            };

        Subscriptions::PriceModelCumulativeGroupedAllocationCumulativeGroupedAllocationConfig copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelCumulativeGroupedAllocationConversionRateConfigTest : TestBase
{
    [Fact]
    public void UnitValidationWorks()
    {
        Subscriptions::PriceModelCumulativeGroupedAllocationConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        value.Validate();
    }

    [Fact]
    public void TieredValidationWorks()
    {
        Subscriptions::PriceModelCumulativeGroupedAllocationConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        value.Validate();
    }

    [Fact]
    public void UnitSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelCumulativeGroupedAllocationConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelCumulativeGroupedAllocationConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TieredSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelCumulativeGroupedAllocationConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelCumulativeGroupedAllocationConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelDailyCreditAllowanceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowance
        {
            Cadence = Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime,
            Currency = "currency",
            DailyCreditAllowanceConfig = new()
            {
                DailyAllowance = "daily_allowance",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                EventDayProperty = "x",
                MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        ApiEnum<string, Subscriptions::PriceModelDailyCreditAllowanceCadence> expectedCadence =
            Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime;
        string expectedCurrency = "currency";
        Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfig expectedDailyCreditAllowanceConfig =
            new()
            {
                DailyAllowance = "daily_allowance",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                EventDayProperty = "x",
                MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
            };
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("daily_credit_allowance");
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelDailyCreditAllowanceConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, model.Cadence);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedDailyCreditAllowanceConfig, model.DailyCreditAllowanceConfig);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, model.ModelType));
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedBillableMetricID, model.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, model.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, model.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, model.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, model.ConversionRateConfig);
        Assert.Equal(expectedDimensionalPriceConfiguration, model.DimensionalPriceConfiguration);
        Assert.Equal(expectedExternalPriceID, model.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, model.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, model.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, model.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowance
        {
            Cadence = Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime,
            Currency = "currency",
            DailyCreditAllowanceConfig = new()
            {
                DailyAllowance = "daily_allowance",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                EventDayProperty = "x",
                MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelDailyCreditAllowance>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowance
        {
            Cadence = Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime,
            Currency = "currency",
            DailyCreditAllowanceConfig = new()
            {
                DailyAllowance = "daily_allowance",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                EventDayProperty = "x",
                MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelDailyCreditAllowance>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<string, Subscriptions::PriceModelDailyCreditAllowanceCadence> expectedCadence =
            Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime;
        string expectedCurrency = "currency";
        Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfig expectedDailyCreditAllowanceConfig =
            new()
            {
                DailyAllowance = "daily_allowance",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                EventDayProperty = "x",
                MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
            };
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("daily_credit_allowance");
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelDailyCreditAllowanceConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, deserialized.Cadence);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedDailyCreditAllowanceConfig, deserialized.DailyCreditAllowanceConfig);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, deserialized.ModelType));
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedBillableMetricID, deserialized.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, deserialized.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, deserialized.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, deserialized.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, deserialized.ConversionRateConfig);
        Assert.Equal(
            expectedDimensionalPriceConfiguration,
            deserialized.DimensionalPriceConfiguration
        );
        Assert.Equal(expectedExternalPriceID, deserialized.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, deserialized.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, deserialized.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, deserialized.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowance
        {
            Cadence = Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime,
            Currency = "currency",
            DailyCreditAllowanceConfig = new()
            {
                DailyAllowance = "daily_allowance",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                EventDayProperty = "x",
                MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowance
        {
            Cadence = Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime,
            Currency = "currency",
            DailyCreditAllowanceConfig = new()
            {
                DailyAllowance = "daily_allowance",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                EventDayProperty = "x",
                MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
            },
            ItemID = "item_id",
            Name = "Annual fee",
        };

        Assert.Null(model.BillableMetricID);
        Assert.False(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.False(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.False(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.False(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.False(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.False(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.False(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.False(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.False(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowance
        {
            Cadence = Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime,
            Currency = "currency",
            DailyCreditAllowanceConfig = new()
            {
                DailyAllowance = "daily_allowance",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                EventDayProperty = "x",
                MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
            },
            ItemID = "item_id",
            Name = "Annual fee",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowance
        {
            Cadence = Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime,
            Currency = "currency",
            DailyCreditAllowanceConfig = new()
            {
                DailyAllowance = "daily_allowance",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                EventDayProperty = "x",
                MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
            },
            ItemID = "item_id",
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        Assert.Null(model.BillableMetricID);
        Assert.True(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.True(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.True(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.True(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.True(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.True(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.True(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.True(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.True(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowance
        {
            Cadence = Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime,
            Currency = "currency",
            DailyCreditAllowanceConfig = new()
            {
                DailyAllowance = "daily_allowance",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                EventDayProperty = "x",
                MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
            },
            ItemID = "item_id",
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowance
        {
            Cadence = Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime,
            Currency = "currency",
            DailyCreditAllowanceConfig = new()
            {
                DailyAllowance = "daily_allowance",
                DefaultUnitAmount = "default_unit_amount",
                Dimensions = ["string"],
                EventDayProperty = "x",
                MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        Subscriptions::PriceModelDailyCreditAllowance copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelDailyCreditAllowanceCadenceTest : TestBase
{
    [Theory]
    [InlineData(Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelDailyCreditAllowanceCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelDailyCreditAllowanceCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelDailyCreditAllowanceCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelDailyCreditAllowanceCadence.Annual)]
    [InlineData(Subscriptions::PriceModelDailyCreditAllowanceCadence.Custom)]
    public void Validation_Works(Subscriptions::PriceModelDailyCreditAllowanceCadence rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelDailyCreditAllowanceCadence> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelDailyCreditAllowanceCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Subscriptions::PriceModelDailyCreditAllowanceCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelDailyCreditAllowanceCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelDailyCreditAllowanceCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelDailyCreditAllowanceCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelDailyCreditAllowanceCadence.Annual)]
    [InlineData(Subscriptions::PriceModelDailyCreditAllowanceCadence.Custom)]
    public void SerializationRoundtrip_Works(
        Subscriptions::PriceModelDailyCreditAllowanceCadence rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelDailyCreditAllowanceCadence> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelDailyCreditAllowanceCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelDailyCreditAllowanceCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelDailyCreditAllowanceCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelDailyCreditAllowanceDailyCreditAllowanceConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfig
        {
            DailyAllowance = "daily_allowance",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            EventDayProperty = "x",
            MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
        };

        string expectedDailyAllowance = "daily_allowance";
        string expectedDefaultUnitAmount = "default_unit_amount";
        List<string?> expectedDimensions = ["string"];
        string expectedEventDayProperty = "x";
        List<Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfigMatrixValue> expectedMatrixValues =
        [
            new() { DimensionValues = ["string"], UnitAmount = "unit_amount" },
        ];

        Assert.Equal(expectedDailyAllowance, model.DailyAllowance);
        Assert.Equal(expectedDefaultUnitAmount, model.DefaultUnitAmount);
        Assert.Equal(expectedDimensions.Count, model.Dimensions.Count);
        for (int i = 0; i < expectedDimensions.Count; i++)
        {
            Assert.Equal(expectedDimensions[i], model.Dimensions[i]);
        }
        Assert.Equal(expectedEventDayProperty, model.EventDayProperty);
        Assert.Equal(expectedMatrixValues.Count, model.MatrixValues.Count);
        for (int i = 0; i < expectedMatrixValues.Count; i++)
        {
            Assert.Equal(expectedMatrixValues[i], model.MatrixValues[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfig
        {
            DailyAllowance = "daily_allowance",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            EventDayProperty = "x",
            MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfig>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfig
        {
            DailyAllowance = "daily_allowance",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            EventDayProperty = "x",
            MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfig>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedDailyAllowance = "daily_allowance";
        string expectedDefaultUnitAmount = "default_unit_amount";
        List<string?> expectedDimensions = ["string"];
        string expectedEventDayProperty = "x";
        List<Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfigMatrixValue> expectedMatrixValues =
        [
            new() { DimensionValues = ["string"], UnitAmount = "unit_amount" },
        ];

        Assert.Equal(expectedDailyAllowance, deserialized.DailyAllowance);
        Assert.Equal(expectedDefaultUnitAmount, deserialized.DefaultUnitAmount);
        Assert.Equal(expectedDimensions.Count, deserialized.Dimensions.Count);
        for (int i = 0; i < expectedDimensions.Count; i++)
        {
            Assert.Equal(expectedDimensions[i], deserialized.Dimensions[i]);
        }
        Assert.Equal(expectedEventDayProperty, deserialized.EventDayProperty);
        Assert.Equal(expectedMatrixValues.Count, deserialized.MatrixValues.Count);
        for (int i = 0; i < expectedMatrixValues.Count; i++)
        {
            Assert.Equal(expectedMatrixValues[i], deserialized.MatrixValues[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfig
        {
            DailyAllowance = "daily_allowance",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            EventDayProperty = "x",
            MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfig
        {
            DailyAllowance = "daily_allowance",
            DefaultUnitAmount = "default_unit_amount",
            Dimensions = ["string"],
            EventDayProperty = "x",
            MatrixValues = [new() { DimensionValues = ["string"], UnitAmount = "unit_amount" }],
        };

        Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelDailyCreditAllowanceDailyCreditAllowanceConfigMatrixValueTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfigMatrixValue
            {
                DimensionValues = ["string"],
                UnitAmount = "unit_amount",
            };

        List<string?> expectedDimensionValues = ["string"];
        string expectedUnitAmount = "unit_amount";

        Assert.Equal(expectedDimensionValues.Count, model.DimensionValues.Count);
        for (int i = 0; i < expectedDimensionValues.Count; i++)
        {
            Assert.Equal(expectedDimensionValues[i], model.DimensionValues[i]);
        }
        Assert.Equal(expectedUnitAmount, model.UnitAmount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfigMatrixValue
            {
                DimensionValues = ["string"],
                UnitAmount = "unit_amount",
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfigMatrixValue>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfigMatrixValue
            {
                DimensionValues = ["string"],
                UnitAmount = "unit_amount",
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfigMatrixValue>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<string?> expectedDimensionValues = ["string"];
        string expectedUnitAmount = "unit_amount";

        Assert.Equal(expectedDimensionValues.Count, deserialized.DimensionValues.Count);
        for (int i = 0; i < expectedDimensionValues.Count; i++)
        {
            Assert.Equal(expectedDimensionValues[i], deserialized.DimensionValues[i]);
        }
        Assert.Equal(expectedUnitAmount, deserialized.UnitAmount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfigMatrixValue
            {
                DimensionValues = ["string"],
                UnitAmount = "unit_amount",
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfigMatrixValue
            {
                DimensionValues = ["string"],
                UnitAmount = "unit_amount",
            };

        Subscriptions::PriceModelDailyCreditAllowanceDailyCreditAllowanceConfigMatrixValue copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelDailyCreditAllowanceConversionRateConfigTest : TestBase
{
    [Fact]
    public void UnitValidationWorks()
    {
        Subscriptions::PriceModelDailyCreditAllowanceConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        value.Validate();
    }

    [Fact]
    public void TieredValidationWorks()
    {
        Subscriptions::PriceModelDailyCreditAllowanceConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        value.Validate();
    }

    [Fact]
    public void UnitSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelDailyCreditAllowanceConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelDailyCreditAllowanceConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TieredSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelDailyCreditAllowanceConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelDailyCreditAllowanceConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelMeteredAllowanceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowance
        {
            Cadence = Subscriptions::PriceModelMeteredAllowanceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MeteredAllowanceConfig = new()
            {
                AllowanceGroupingValue = "x",
                ConsumptionGroupingValue = "x",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
                AllowanceDisplayName = "x",
                ConsumptionDisplayName = "x",
            },
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        ApiEnum<string, Subscriptions::PriceModelMeteredAllowanceCadence> expectedCadence =
            Subscriptions::PriceModelMeteredAllowanceCadence.OneTime;
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig expectedMeteredAllowanceConfig =
            new()
            {
                AllowanceGroupingValue = "x",
                ConsumptionGroupingValue = "x",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
                AllowanceDisplayName = "x",
                ConsumptionDisplayName = "x",
            };
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("metered_allowance");
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelMeteredAllowanceConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, model.Cadence);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.Equal(expectedMeteredAllowanceConfig, model.MeteredAllowanceConfig);
        Assert.True(JsonElement.DeepEquals(expectedModelType, model.ModelType));
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedBillableMetricID, model.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, model.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, model.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, model.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, model.ConversionRateConfig);
        Assert.Equal(expectedDimensionalPriceConfiguration, model.DimensionalPriceConfiguration);
        Assert.Equal(expectedExternalPriceID, model.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, model.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, model.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, model.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowance
        {
            Cadence = Subscriptions::PriceModelMeteredAllowanceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MeteredAllowanceConfig = new()
            {
                AllowanceGroupingValue = "x",
                ConsumptionGroupingValue = "x",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
                AllowanceDisplayName = "x",
                ConsumptionDisplayName = "x",
            },
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModelMeteredAllowance>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowance
        {
            Cadence = Subscriptions::PriceModelMeteredAllowanceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MeteredAllowanceConfig = new()
            {
                AllowanceGroupingValue = "x",
                ConsumptionGroupingValue = "x",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
                AllowanceDisplayName = "x",
                ConsumptionDisplayName = "x",
            },
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModelMeteredAllowance>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Subscriptions::PriceModelMeteredAllowanceCadence> expectedCadence =
            Subscriptions::PriceModelMeteredAllowanceCadence.OneTime;
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig expectedMeteredAllowanceConfig =
            new()
            {
                AllowanceGroupingValue = "x",
                ConsumptionGroupingValue = "x",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
                AllowanceDisplayName = "x",
                ConsumptionDisplayName = "x",
            };
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("metered_allowance");
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelMeteredAllowanceConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, deserialized.Cadence);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.Equal(expectedMeteredAllowanceConfig, deserialized.MeteredAllowanceConfig);
        Assert.True(JsonElement.DeepEquals(expectedModelType, deserialized.ModelType));
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedBillableMetricID, deserialized.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, deserialized.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, deserialized.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, deserialized.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, deserialized.ConversionRateConfig);
        Assert.Equal(
            expectedDimensionalPriceConfiguration,
            deserialized.DimensionalPriceConfiguration
        );
        Assert.Equal(expectedExternalPriceID, deserialized.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, deserialized.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, deserialized.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, deserialized.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowance
        {
            Cadence = Subscriptions::PriceModelMeteredAllowanceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MeteredAllowanceConfig = new()
            {
                AllowanceGroupingValue = "x",
                ConsumptionGroupingValue = "x",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
                AllowanceDisplayName = "x",
                ConsumptionDisplayName = "x",
            },
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowance
        {
            Cadence = Subscriptions::PriceModelMeteredAllowanceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MeteredAllowanceConfig = new()
            {
                AllowanceGroupingValue = "x",
                ConsumptionGroupingValue = "x",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
                AllowanceDisplayName = "x",
                ConsumptionDisplayName = "x",
            },
            Name = "Annual fee",
        };

        Assert.Null(model.BillableMetricID);
        Assert.False(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.False(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.False(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.False(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.False(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.False(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.False(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.False(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.False(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowance
        {
            Cadence = Subscriptions::PriceModelMeteredAllowanceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MeteredAllowanceConfig = new()
            {
                AllowanceGroupingValue = "x",
                ConsumptionGroupingValue = "x",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
                AllowanceDisplayName = "x",
                ConsumptionDisplayName = "x",
            },
            Name = "Annual fee",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowance
        {
            Cadence = Subscriptions::PriceModelMeteredAllowanceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MeteredAllowanceConfig = new()
            {
                AllowanceGroupingValue = "x",
                ConsumptionGroupingValue = "x",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
                AllowanceDisplayName = "x",
                ConsumptionDisplayName = "x",
            },
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        Assert.Null(model.BillableMetricID);
        Assert.True(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.True(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.True(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.True(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.True(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.True(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.True(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.True(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.True(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowance
        {
            Cadence = Subscriptions::PriceModelMeteredAllowanceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MeteredAllowanceConfig = new()
            {
                AllowanceGroupingValue = "x",
                ConsumptionGroupingValue = "x",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
                AllowanceDisplayName = "x",
                ConsumptionDisplayName = "x",
            },
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowance
        {
            Cadence = Subscriptions::PriceModelMeteredAllowanceCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            MeteredAllowanceConfig = new()
            {
                AllowanceGroupingValue = "x",
                ConsumptionGroupingValue = "x",
                GroupingKey = "x",
                UnitAmount = "unit_amount",
                AllowanceDisplayName = "x",
                ConsumptionDisplayName = "x",
            },
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        Subscriptions::PriceModelMeteredAllowance copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelMeteredAllowanceCadenceTest : TestBase
{
    [Theory]
    [InlineData(Subscriptions::PriceModelMeteredAllowanceCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelMeteredAllowanceCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelMeteredAllowanceCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelMeteredAllowanceCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelMeteredAllowanceCadence.Annual)]
    [InlineData(Subscriptions::PriceModelMeteredAllowanceCadence.Custom)]
    public void Validation_Works(Subscriptions::PriceModelMeteredAllowanceCadence rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelMeteredAllowanceCadence> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelMeteredAllowanceCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Subscriptions::PriceModelMeteredAllowanceCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelMeteredAllowanceCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelMeteredAllowanceCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelMeteredAllowanceCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelMeteredAllowanceCadence.Annual)]
    [InlineData(Subscriptions::PriceModelMeteredAllowanceCadence.Custom)]
    public void SerializationRoundtrip_Works(
        Subscriptions::PriceModelMeteredAllowanceCadence rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelMeteredAllowanceCadence> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelMeteredAllowanceCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelMeteredAllowanceCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelMeteredAllowanceCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelMeteredAllowanceMeteredAllowanceConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig
        {
            AllowanceGroupingValue = "x",
            ConsumptionGroupingValue = "x",
            GroupingKey = "x",
            UnitAmount = "unit_amount",
            AllowanceDisplayName = "x",
            ConsumptionDisplayName = "x",
        };

        string expectedAllowanceGroupingValue = "x";
        string expectedConsumptionGroupingValue = "x";
        string expectedGroupingKey = "x";
        string expectedUnitAmount = "unit_amount";
        string expectedAllowanceDisplayName = "x";
        string expectedConsumptionDisplayName = "x";

        Assert.Equal(expectedAllowanceGroupingValue, model.AllowanceGroupingValue);
        Assert.Equal(expectedConsumptionGroupingValue, model.ConsumptionGroupingValue);
        Assert.Equal(expectedGroupingKey, model.GroupingKey);
        Assert.Equal(expectedUnitAmount, model.UnitAmount);
        Assert.Equal(expectedAllowanceDisplayName, model.AllowanceDisplayName);
        Assert.Equal(expectedConsumptionDisplayName, model.ConsumptionDisplayName);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig
        {
            AllowanceGroupingValue = "x",
            ConsumptionGroupingValue = "x",
            GroupingKey = "x",
            UnitAmount = "unit_amount",
            AllowanceDisplayName = "x",
            ConsumptionDisplayName = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig
        {
            AllowanceGroupingValue = "x",
            ConsumptionGroupingValue = "x",
            GroupingKey = "x",
            UnitAmount = "unit_amount",
            AllowanceDisplayName = "x",
            ConsumptionDisplayName = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedAllowanceGroupingValue = "x";
        string expectedConsumptionGroupingValue = "x";
        string expectedGroupingKey = "x";
        string expectedUnitAmount = "unit_amount";
        string expectedAllowanceDisplayName = "x";
        string expectedConsumptionDisplayName = "x";

        Assert.Equal(expectedAllowanceGroupingValue, deserialized.AllowanceGroupingValue);
        Assert.Equal(expectedConsumptionGroupingValue, deserialized.ConsumptionGroupingValue);
        Assert.Equal(expectedGroupingKey, deserialized.GroupingKey);
        Assert.Equal(expectedUnitAmount, deserialized.UnitAmount);
        Assert.Equal(expectedAllowanceDisplayName, deserialized.AllowanceDisplayName);
        Assert.Equal(expectedConsumptionDisplayName, deserialized.ConsumptionDisplayName);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig
        {
            AllowanceGroupingValue = "x",
            ConsumptionGroupingValue = "x",
            GroupingKey = "x",
            UnitAmount = "unit_amount",
            AllowanceDisplayName = "x",
            ConsumptionDisplayName = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig
        {
            AllowanceGroupingValue = "x",
            ConsumptionGroupingValue = "x",
            GroupingKey = "x",
            UnitAmount = "unit_amount",
        };

        Assert.Null(model.AllowanceDisplayName);
        Assert.False(model.RawData.ContainsKey("allowance_display_name"));
        Assert.Null(model.ConsumptionDisplayName);
        Assert.False(model.RawData.ContainsKey("consumption_display_name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig
        {
            AllowanceGroupingValue = "x",
            ConsumptionGroupingValue = "x",
            GroupingKey = "x",
            UnitAmount = "unit_amount",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig
        {
            AllowanceGroupingValue = "x",
            ConsumptionGroupingValue = "x",
            GroupingKey = "x",
            UnitAmount = "unit_amount",

            // Null should be interpreted as omitted for these properties
            AllowanceDisplayName = null,
            ConsumptionDisplayName = null,
        };

        Assert.Null(model.AllowanceDisplayName);
        Assert.False(model.RawData.ContainsKey("allowance_display_name"));
        Assert.Null(model.ConsumptionDisplayName);
        Assert.False(model.RawData.ContainsKey("consumption_display_name"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig
        {
            AllowanceGroupingValue = "x",
            ConsumptionGroupingValue = "x",
            GroupingKey = "x",
            UnitAmount = "unit_amount",

            // Null should be interpreted as omitted for these properties
            AllowanceDisplayName = null,
            ConsumptionDisplayName = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig
        {
            AllowanceGroupingValue = "x",
            ConsumptionGroupingValue = "x",
            GroupingKey = "x",
            UnitAmount = "unit_amount",
            AllowanceDisplayName = "x",
            ConsumptionDisplayName = "x",
        };

        Subscriptions::PriceModelMeteredAllowanceMeteredAllowanceConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelMeteredAllowanceConversionRateConfigTest : TestBase
{
    [Fact]
    public void UnitValidationWorks()
    {
        Subscriptions::PriceModelMeteredAllowanceConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        value.Validate();
    }

    [Fact]
    public void TieredValidationWorks()
    {
        Subscriptions::PriceModelMeteredAllowanceConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        value.Validate();
    }

    [Fact]
    public void UnitSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelMeteredAllowanceConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMeteredAllowanceConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TieredSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelMeteredAllowanceConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelMeteredAllowanceConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelPercentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelPercent
        {
            Cadence = Subscriptions::PriceModelPercentCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            PercentConfig = new()
            {
                Percent = 1,
                MaximumAmount = "maximum_amount",
                MinimumAmount = "minimum_amount",
                Prorated = true,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        ApiEnum<string, Subscriptions::PriceModelPercentCadence> expectedCadence =
            Subscriptions::PriceModelPercentCadence.OneTime;
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("percent");
        string expectedName = "Annual fee";
        Subscriptions::PriceModelPercentPercentConfig expectedPercentConfig = new()
        {
            Percent = 1,
            MaximumAmount = "maximum_amount",
            MinimumAmount = "minimum_amount",
            Prorated = true,
        };
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelPercentConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, model.Cadence);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, model.ModelType));
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPercentConfig, model.PercentConfig);
        Assert.Equal(expectedBillableMetricID, model.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, model.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, model.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, model.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, model.ConversionRateConfig);
        Assert.Equal(expectedDimensionalPriceConfiguration, model.DimensionalPriceConfiguration);
        Assert.Equal(expectedExternalPriceID, model.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, model.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, model.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, model.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelPercent
        {
            Cadence = Subscriptions::PriceModelPercentCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            PercentConfig = new()
            {
                Percent = 1,
                MaximumAmount = "maximum_amount",
                MinimumAmount = "minimum_amount",
                Prorated = true,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModelPercent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelPercent
        {
            Cadence = Subscriptions::PriceModelPercentCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            PercentConfig = new()
            {
                Percent = 1,
                MaximumAmount = "maximum_amount",
                MinimumAmount = "minimum_amount",
                Prorated = true,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModelPercent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Subscriptions::PriceModelPercentCadence> expectedCadence =
            Subscriptions::PriceModelPercentCadence.OneTime;
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("percent");
        string expectedName = "Annual fee";
        Subscriptions::PriceModelPercentPercentConfig expectedPercentConfig = new()
        {
            Percent = 1,
            MaximumAmount = "maximum_amount",
            MinimumAmount = "minimum_amount",
            Prorated = true,
        };
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelPercentConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, deserialized.Cadence);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, deserialized.ModelType));
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPercentConfig, deserialized.PercentConfig);
        Assert.Equal(expectedBillableMetricID, deserialized.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, deserialized.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, deserialized.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, deserialized.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, deserialized.ConversionRateConfig);
        Assert.Equal(
            expectedDimensionalPriceConfiguration,
            deserialized.DimensionalPriceConfiguration
        );
        Assert.Equal(expectedExternalPriceID, deserialized.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, deserialized.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, deserialized.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, deserialized.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelPercent
        {
            Cadence = Subscriptions::PriceModelPercentCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            PercentConfig = new()
            {
                Percent = 1,
                MaximumAmount = "maximum_amount",
                MinimumAmount = "minimum_amount",
                Prorated = true,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelPercent
        {
            Cadence = Subscriptions::PriceModelPercentCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            PercentConfig = new()
            {
                Percent = 1,
                MaximumAmount = "maximum_amount",
                MinimumAmount = "minimum_amount",
                Prorated = true,
            },
        };

        Assert.Null(model.BillableMetricID);
        Assert.False(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.False(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.False(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.False(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.False(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.False(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.False(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.False(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.False(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelPercent
        {
            Cadence = Subscriptions::PriceModelPercentCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            PercentConfig = new()
            {
                Percent = 1,
                MaximumAmount = "maximum_amount",
                MinimumAmount = "minimum_amount",
                Prorated = true,
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelPercent
        {
            Cadence = Subscriptions::PriceModelPercentCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            PercentConfig = new()
            {
                Percent = 1,
                MaximumAmount = "maximum_amount",
                MinimumAmount = "minimum_amount",
                Prorated = true,
            },

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        Assert.Null(model.BillableMetricID);
        Assert.True(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.True(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.True(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.True(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.True(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.True(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.True(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.True(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.True(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelPercent
        {
            Cadence = Subscriptions::PriceModelPercentCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            PercentConfig = new()
            {
                Percent = 1,
                MaximumAmount = "maximum_amount",
                MinimumAmount = "minimum_amount",
                Prorated = true,
            },

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelPercent
        {
            Cadence = Subscriptions::PriceModelPercentCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            PercentConfig = new()
            {
                Percent = 1,
                MaximumAmount = "maximum_amount",
                MinimumAmount = "minimum_amount",
                Prorated = true,
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        Subscriptions::PriceModelPercent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelPercentCadenceTest : TestBase
{
    [Theory]
    [InlineData(Subscriptions::PriceModelPercentCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelPercentCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelPercentCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelPercentCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelPercentCadence.Annual)]
    [InlineData(Subscriptions::PriceModelPercentCadence.Custom)]
    public void Validation_Works(Subscriptions::PriceModelPercentCadence rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelPercentCadence> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelPercentCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Subscriptions::PriceModelPercentCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelPercentCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelPercentCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelPercentCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelPercentCadence.Annual)]
    [InlineData(Subscriptions::PriceModelPercentCadence.Custom)]
    public void SerializationRoundtrip_Works(Subscriptions::PriceModelPercentCadence rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelPercentCadence> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelPercentCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelPercentCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelPercentCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelPercentPercentConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelPercentPercentConfig
        {
            Percent = 1,
            MaximumAmount = "maximum_amount",
            MinimumAmount = "minimum_amount",
            Prorated = true,
        };

        double expectedPercent = 1;
        string expectedMaximumAmount = "maximum_amount";
        string expectedMinimumAmount = "minimum_amount";
        bool expectedProrated = true;

        Assert.Equal(expectedPercent, model.Percent);
        Assert.Equal(expectedMaximumAmount, model.MaximumAmount);
        Assert.Equal(expectedMinimumAmount, model.MinimumAmount);
        Assert.Equal(expectedProrated, model.Prorated);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelPercentPercentConfig
        {
            Percent = 1,
            MaximumAmount = "maximum_amount",
            MinimumAmount = "minimum_amount",
            Prorated = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelPercentPercentConfig>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelPercentPercentConfig
        {
            Percent = 1,
            MaximumAmount = "maximum_amount",
            MinimumAmount = "minimum_amount",
            Prorated = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelPercentPercentConfig>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        double expectedPercent = 1;
        string expectedMaximumAmount = "maximum_amount";
        string expectedMinimumAmount = "minimum_amount";
        bool expectedProrated = true;

        Assert.Equal(expectedPercent, deserialized.Percent);
        Assert.Equal(expectedMaximumAmount, deserialized.MaximumAmount);
        Assert.Equal(expectedMinimumAmount, deserialized.MinimumAmount);
        Assert.Equal(expectedProrated, deserialized.Prorated);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelPercentPercentConfig
        {
            Percent = 1,
            MaximumAmount = "maximum_amount",
            MinimumAmount = "minimum_amount",
            Prorated = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelPercentPercentConfig
        {
            Percent = 1,
            MaximumAmount = "maximum_amount",
            MinimumAmount = "minimum_amount",
        };

        Assert.Null(model.Prorated);
        Assert.False(model.RawData.ContainsKey("prorated"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelPercentPercentConfig
        {
            Percent = 1,
            MaximumAmount = "maximum_amount",
            MinimumAmount = "minimum_amount",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelPercentPercentConfig
        {
            Percent = 1,
            MaximumAmount = "maximum_amount",
            MinimumAmount = "minimum_amount",

            // Null should be interpreted as omitted for these properties
            Prorated = null,
        };

        Assert.Null(model.Prorated);
        Assert.False(model.RawData.ContainsKey("prorated"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelPercentPercentConfig
        {
            Percent = 1,
            MaximumAmount = "maximum_amount",
            MinimumAmount = "minimum_amount",

            // Null should be interpreted as omitted for these properties
            Prorated = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelPercentPercentConfig
        {
            Percent = 1,
            Prorated = true,
        };

        Assert.Null(model.MaximumAmount);
        Assert.False(model.RawData.ContainsKey("maximum_amount"));
        Assert.Null(model.MinimumAmount);
        Assert.False(model.RawData.ContainsKey("minimum_amount"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelPercentPercentConfig
        {
            Percent = 1,
            Prorated = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelPercentPercentConfig
        {
            Percent = 1,
            Prorated = true,

            MaximumAmount = null,
            MinimumAmount = null,
        };

        Assert.Null(model.MaximumAmount);
        Assert.True(model.RawData.ContainsKey("maximum_amount"));
        Assert.Null(model.MinimumAmount);
        Assert.True(model.RawData.ContainsKey("minimum_amount"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelPercentPercentConfig
        {
            Percent = 1,
            Prorated = true,

            MaximumAmount = null,
            MinimumAmount = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelPercentPercentConfig
        {
            Percent = 1,
            MaximumAmount = "maximum_amount",
            MinimumAmount = "minimum_amount",
            Prorated = true,
        };

        Subscriptions::PriceModelPercentPercentConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelPercentConversionRateConfigTest : TestBase
{
    [Fact]
    public void UnitValidationWorks()
    {
        Subscriptions::PriceModelPercentConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        value.Validate();
    }

    [Fact]
    public void TieredValidationWorks()
    {
        Subscriptions::PriceModelPercentConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        value.Validate();
    }

    [Fact]
    public void UnitSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelPercentConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelPercentConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TieredSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelPercentConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelPercentConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelEventOutputTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelEventOutput
        {
            Cadence = Subscriptions::PriceModelEventOutputCadence.OneTime,
            Currency = "currency",
            EventOutputConfig = new()
            {
                UnitRatingKey = "x",
                DefaultUnitRate = "default_unit_rate",
                GroupingKey = "grouping_key",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        ApiEnum<string, Subscriptions::PriceModelEventOutputCadence> expectedCadence =
            Subscriptions::PriceModelEventOutputCadence.OneTime;
        string expectedCurrency = "currency";
        Subscriptions::PriceModelEventOutputEventOutputConfig expectedEventOutputConfig = new()
        {
            UnitRatingKey = "x",
            DefaultUnitRate = "default_unit_rate",
            GroupingKey = "grouping_key",
        };
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("event_output");
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelEventOutputConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, model.Cadence);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedEventOutputConfig, model.EventOutputConfig);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, model.ModelType));
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedBillableMetricID, model.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, model.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, model.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, model.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, model.ConversionRateConfig);
        Assert.Equal(expectedDimensionalPriceConfiguration, model.DimensionalPriceConfiguration);
        Assert.Equal(expectedExternalPriceID, model.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, model.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, model.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, model.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelEventOutput
        {
            Cadence = Subscriptions::PriceModelEventOutputCadence.OneTime,
            Currency = "currency",
            EventOutputConfig = new()
            {
                UnitRatingKey = "x",
                DefaultUnitRate = "default_unit_rate",
                GroupingKey = "grouping_key",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModelEventOutput>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelEventOutput
        {
            Cadence = Subscriptions::PriceModelEventOutputCadence.OneTime,
            Currency = "currency",
            EventOutputConfig = new()
            {
                UnitRatingKey = "x",
                DefaultUnitRate = "default_unit_rate",
                GroupingKey = "grouping_key",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModelEventOutput>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Subscriptions::PriceModelEventOutputCadence> expectedCadence =
            Subscriptions::PriceModelEventOutputCadence.OneTime;
        string expectedCurrency = "currency";
        Subscriptions::PriceModelEventOutputEventOutputConfig expectedEventOutputConfig = new()
        {
            UnitRatingKey = "x",
            DefaultUnitRate = "default_unit_rate",
            GroupingKey = "grouping_key",
        };
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("event_output");
        string expectedName = "Annual fee";
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelEventOutputConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, deserialized.Cadence);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedEventOutputConfig, deserialized.EventOutputConfig);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, deserialized.ModelType));
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedBillableMetricID, deserialized.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, deserialized.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, deserialized.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, deserialized.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, deserialized.ConversionRateConfig);
        Assert.Equal(
            expectedDimensionalPriceConfiguration,
            deserialized.DimensionalPriceConfiguration
        );
        Assert.Equal(expectedExternalPriceID, deserialized.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, deserialized.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, deserialized.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, deserialized.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelEventOutput
        {
            Cadence = Subscriptions::PriceModelEventOutputCadence.OneTime,
            Currency = "currency",
            EventOutputConfig = new()
            {
                UnitRatingKey = "x",
                DefaultUnitRate = "default_unit_rate",
                GroupingKey = "grouping_key",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelEventOutput
        {
            Cadence = Subscriptions::PriceModelEventOutputCadence.OneTime,
            Currency = "currency",
            EventOutputConfig = new()
            {
                UnitRatingKey = "x",
                DefaultUnitRate = "default_unit_rate",
                GroupingKey = "grouping_key",
            },
            ItemID = "item_id",
            Name = "Annual fee",
        };

        Assert.Null(model.BillableMetricID);
        Assert.False(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.False(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.False(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.False(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.False(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.False(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.False(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.False(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.False(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelEventOutput
        {
            Cadence = Subscriptions::PriceModelEventOutputCadence.OneTime,
            Currency = "currency",
            EventOutputConfig = new()
            {
                UnitRatingKey = "x",
                DefaultUnitRate = "default_unit_rate",
                GroupingKey = "grouping_key",
            },
            ItemID = "item_id",
            Name = "Annual fee",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelEventOutput
        {
            Cadence = Subscriptions::PriceModelEventOutputCadence.OneTime,
            Currency = "currency",
            EventOutputConfig = new()
            {
                UnitRatingKey = "x",
                DefaultUnitRate = "default_unit_rate",
                GroupingKey = "grouping_key",
            },
            ItemID = "item_id",
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        Assert.Null(model.BillableMetricID);
        Assert.True(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.True(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.True(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.True(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.True(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.True(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.True(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.True(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.True(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelEventOutput
        {
            Cadence = Subscriptions::PriceModelEventOutputCadence.OneTime,
            Currency = "currency",
            EventOutputConfig = new()
            {
                UnitRatingKey = "x",
                DefaultUnitRate = "default_unit_rate",
                GroupingKey = "grouping_key",
            },
            ItemID = "item_id",
            Name = "Annual fee",

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelEventOutput
        {
            Cadence = Subscriptions::PriceModelEventOutputCadence.OneTime,
            Currency = "currency",
            EventOutputConfig = new()
            {
                UnitRatingKey = "x",
                DefaultUnitRate = "default_unit_rate",
                GroupingKey = "grouping_key",
            },
            ItemID = "item_id",
            Name = "Annual fee",
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        Subscriptions::PriceModelEventOutput copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelEventOutputCadenceTest : TestBase
{
    [Theory]
    [InlineData(Subscriptions::PriceModelEventOutputCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelEventOutputCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelEventOutputCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelEventOutputCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelEventOutputCadence.Annual)]
    [InlineData(Subscriptions::PriceModelEventOutputCadence.Custom)]
    public void Validation_Works(Subscriptions::PriceModelEventOutputCadence rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelEventOutputCadence> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelEventOutputCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Subscriptions::PriceModelEventOutputCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelEventOutputCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelEventOutputCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelEventOutputCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelEventOutputCadence.Annual)]
    [InlineData(Subscriptions::PriceModelEventOutputCadence.Custom)]
    public void SerializationRoundtrip_Works(Subscriptions::PriceModelEventOutputCadence rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelEventOutputCadence> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelEventOutputCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelEventOutputCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelEventOutputCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelEventOutputEventOutputConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelEventOutputEventOutputConfig
        {
            UnitRatingKey = "x",
            DefaultUnitRate = "default_unit_rate",
            GroupingKey = "grouping_key",
        };

        string expectedUnitRatingKey = "x";
        string expectedDefaultUnitRate = "default_unit_rate";
        string expectedGroupingKey = "grouping_key";

        Assert.Equal(expectedUnitRatingKey, model.UnitRatingKey);
        Assert.Equal(expectedDefaultUnitRate, model.DefaultUnitRate);
        Assert.Equal(expectedGroupingKey, model.GroupingKey);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelEventOutputEventOutputConfig
        {
            UnitRatingKey = "x",
            DefaultUnitRate = "default_unit_rate",
            GroupingKey = "grouping_key",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelEventOutputEventOutputConfig>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelEventOutputEventOutputConfig
        {
            UnitRatingKey = "x",
            DefaultUnitRate = "default_unit_rate",
            GroupingKey = "grouping_key",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelEventOutputEventOutputConfig>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedUnitRatingKey = "x";
        string expectedDefaultUnitRate = "default_unit_rate";
        string expectedGroupingKey = "grouping_key";

        Assert.Equal(expectedUnitRatingKey, deserialized.UnitRatingKey);
        Assert.Equal(expectedDefaultUnitRate, deserialized.DefaultUnitRate);
        Assert.Equal(expectedGroupingKey, deserialized.GroupingKey);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelEventOutputEventOutputConfig
        {
            UnitRatingKey = "x",
            DefaultUnitRate = "default_unit_rate",
            GroupingKey = "grouping_key",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelEventOutputEventOutputConfig
        {
            UnitRatingKey = "x",
        };

        Assert.Null(model.DefaultUnitRate);
        Assert.False(model.RawData.ContainsKey("default_unit_rate"));
        Assert.Null(model.GroupingKey);
        Assert.False(model.RawData.ContainsKey("grouping_key"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelEventOutputEventOutputConfig
        {
            UnitRatingKey = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelEventOutputEventOutputConfig
        {
            UnitRatingKey = "x",

            DefaultUnitRate = null,
            GroupingKey = null,
        };

        Assert.Null(model.DefaultUnitRate);
        Assert.True(model.RawData.ContainsKey("default_unit_rate"));
        Assert.Null(model.GroupingKey);
        Assert.True(model.RawData.ContainsKey("grouping_key"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelEventOutputEventOutputConfig
        {
            UnitRatingKey = "x",

            DefaultUnitRate = null,
            GroupingKey = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelEventOutputEventOutputConfig
        {
            UnitRatingKey = "x",
            DefaultUnitRate = "default_unit_rate",
            GroupingKey = "grouping_key",
        };

        Subscriptions::PriceModelEventOutputEventOutputConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelEventOutputConversionRateConfigTest : TestBase
{
    [Fact]
    public void UnitValidationWorks()
    {
        Subscriptions::PriceModelEventOutputConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        value.Validate();
    }

    [Fact]
    public void TieredValidationWorks()
    {
        Subscriptions::PriceModelEventOutputConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        value.Validate();
    }

    [Fact]
    public void UnitSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelEventOutputConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelEventOutputConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TieredSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelEventOutputConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelEventOutputConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelUnitWithMultiplierTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplier
        {
            Cadence = Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            UnitWithMultiplierConfig = new()
            {
                DefaultDisplayName = "x",
                DisplayNameKey = "x",
                MultiplierKey = "x",
                UnitAmount = "unit_amount",
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        ApiEnum<string, Subscriptions::PriceModelUnitWithMultiplierCadence> expectedCadence =
            Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime;
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("unit_with_multiplier");
        string expectedName = "Annual fee";
        Subscriptions::PriceModelUnitWithMultiplierUnitWithMultiplierConfig expectedUnitWithMultiplierConfig =
            new()
            {
                DefaultDisplayName = "x",
                DisplayNameKey = "x",
                MultiplierKey = "x",
                UnitAmount = "unit_amount",
            };
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelUnitWithMultiplierConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, model.Cadence);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, model.ModelType));
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedUnitWithMultiplierConfig, model.UnitWithMultiplierConfig);
        Assert.Equal(expectedBillableMetricID, model.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, model.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, model.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, model.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, model.ConversionRateConfig);
        Assert.Equal(expectedDimensionalPriceConfiguration, model.DimensionalPriceConfiguration);
        Assert.Equal(expectedExternalPriceID, model.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, model.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, model.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, model.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, model.LicenseTypeID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplier
        {
            Cadence = Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            UnitWithMultiplierConfig = new()
            {
                DefaultDisplayName = "x",
                DisplayNameKey = "x",
                MultiplierKey = "x",
                UnitAmount = "unit_amount",
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModelUnitWithMultiplier>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplier
        {
            Cadence = Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            UnitWithMultiplierConfig = new()
            {
                DefaultDisplayName = "x",
                DisplayNameKey = "x",
                MultiplierKey = "x",
                UnitAmount = "unit_amount",
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::PriceModelUnitWithMultiplier>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Subscriptions::PriceModelUnitWithMultiplierCadence> expectedCadence =
            Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime;
        string expectedCurrency = "currency";
        string expectedItemID = "item_id";
        JsonElement expectedModelType = JsonSerializer.SerializeToElement("unit_with_multiplier");
        string expectedName = "Annual fee";
        Subscriptions::PriceModelUnitWithMultiplierUnitWithMultiplierConfig expectedUnitWithMultiplierConfig =
            new()
            {
                DefaultDisplayName = "x",
                DisplayNameKey = "x",
                MultiplierKey = "x",
                UnitAmount = "unit_amount",
            };
        string expectedBillableMetricID = "billable_metric_id";
        bool expectedBilledInAdvance = true;
        NewBillingCycleConfiguration expectedBillingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        double expectedConversionRate = 0;
        Subscriptions::PriceModelUnitWithMultiplierConversionRateConfig expectedConversionRateConfig =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        NewDimensionalPriceConfiguration expectedDimensionalPriceConfiguration = new()
        {
            DimensionValues = ["x"],
            DimensionalPriceGroupID = "dimensional_price_group_id",
            ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
        };
        string expectedExternalPriceID = "external_price_id";
        double expectedFixedPriceQuantity = 0;
        string expectedInvoiceGroupingKey = "x";
        NewBillingCycleConfiguration expectedInvoicingCycleConfiguration = new()
        {
            Duration = 0,
            DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
        };
        string expectedLicenseTypeID = "license_type_id";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };

        Assert.Equal(expectedCadence, deserialized.Cadence);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.True(JsonElement.DeepEquals(expectedModelType, deserialized.ModelType));
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedUnitWithMultiplierConfig, deserialized.UnitWithMultiplierConfig);
        Assert.Equal(expectedBillableMetricID, deserialized.BillableMetricID);
        Assert.Equal(expectedBilledInAdvance, deserialized.BilledInAdvance);
        Assert.Equal(expectedBillingCycleConfiguration, deserialized.BillingCycleConfiguration);
        Assert.Equal(expectedConversionRate, deserialized.ConversionRate);
        Assert.Equal(expectedConversionRateConfig, deserialized.ConversionRateConfig);
        Assert.Equal(
            expectedDimensionalPriceConfiguration,
            deserialized.DimensionalPriceConfiguration
        );
        Assert.Equal(expectedExternalPriceID, deserialized.ExternalPriceID);
        Assert.Equal(expectedFixedPriceQuantity, deserialized.FixedPriceQuantity);
        Assert.Equal(expectedInvoiceGroupingKey, deserialized.InvoiceGroupingKey);
        Assert.Equal(expectedInvoicingCycleConfiguration, deserialized.InvoicingCycleConfiguration);
        Assert.Equal(expectedLicenseTypeID, deserialized.LicenseTypeID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplier
        {
            Cadence = Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            UnitWithMultiplierConfig = new()
            {
                DefaultDisplayName = "x",
                DisplayNameKey = "x",
                MultiplierKey = "x",
                UnitAmount = "unit_amount",
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplier
        {
            Cadence = Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            UnitWithMultiplierConfig = new()
            {
                DefaultDisplayName = "x",
                DisplayNameKey = "x",
                MultiplierKey = "x",
                UnitAmount = "unit_amount",
            },
        };

        Assert.Null(model.BillableMetricID);
        Assert.False(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.False(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.False(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.False(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.False(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.False(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.False(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.False(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.False(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.False(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplier
        {
            Cadence = Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            UnitWithMultiplierConfig = new()
            {
                DefaultDisplayName = "x",
                DisplayNameKey = "x",
                MultiplierKey = "x",
                UnitAmount = "unit_amount",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplier
        {
            Cadence = Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            UnitWithMultiplierConfig = new()
            {
                DefaultDisplayName = "x",
                DisplayNameKey = "x",
                MultiplierKey = "x",
                UnitAmount = "unit_amount",
            },

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        Assert.Null(model.BillableMetricID);
        Assert.True(model.RawData.ContainsKey("billable_metric_id"));
        Assert.Null(model.BilledInAdvance);
        Assert.True(model.RawData.ContainsKey("billed_in_advance"));
        Assert.Null(model.BillingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("billing_cycle_configuration"));
        Assert.Null(model.ConversionRate);
        Assert.True(model.RawData.ContainsKey("conversion_rate"));
        Assert.Null(model.ConversionRateConfig);
        Assert.True(model.RawData.ContainsKey("conversion_rate_config"));
        Assert.Null(model.DimensionalPriceConfiguration);
        Assert.True(model.RawData.ContainsKey("dimensional_price_configuration"));
        Assert.Null(model.ExternalPriceID);
        Assert.True(model.RawData.ContainsKey("external_price_id"));
        Assert.Null(model.FixedPriceQuantity);
        Assert.True(model.RawData.ContainsKey("fixed_price_quantity"));
        Assert.Null(model.InvoiceGroupingKey);
        Assert.True(model.RawData.ContainsKey("invoice_grouping_key"));
        Assert.Null(model.InvoicingCycleConfiguration);
        Assert.True(model.RawData.ContainsKey("invoicing_cycle_configuration"));
        Assert.Null(model.LicenseTypeID);
        Assert.True(model.RawData.ContainsKey("license_type_id"));
        Assert.Null(model.Metadata);
        Assert.True(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplier
        {
            Cadence = Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            UnitWithMultiplierConfig = new()
            {
                DefaultDisplayName = "x",
                DisplayNameKey = "x",
                MultiplierKey = "x",
                UnitAmount = "unit_amount",
            },

            BillableMetricID = null,
            BilledInAdvance = null,
            BillingCycleConfiguration = null,
            ConversionRate = null,
            ConversionRateConfig = null,
            DimensionalPriceConfiguration = null,
            ExternalPriceID = null,
            FixedPriceQuantity = null,
            InvoiceGroupingKey = null,
            InvoicingCycleConfiguration = null,
            LicenseTypeID = null,
            Metadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplier
        {
            Cadence = Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime,
            Currency = "currency",
            ItemID = "item_id",
            Name = "Annual fee",
            UnitWithMultiplierConfig = new()
            {
                DefaultDisplayName = "x",
                DisplayNameKey = "x",
                MultiplierKey = "x",
                UnitAmount = "unit_amount",
            },
            BillableMetricID = "billable_metric_id",
            BilledInAdvance = true,
            BillingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            ConversionRate = 0,
            ConversionRateConfig = new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            },
            DimensionalPriceConfiguration = new()
            {
                DimensionValues = ["x"],
                DimensionalPriceGroupID = "dimensional_price_group_id",
                ExternalDimensionalPriceGroupID = "external_dimensional_price_group_id",
            },
            ExternalPriceID = "external_price_id",
            FixedPriceQuantity = 0,
            InvoiceGroupingKey = "x",
            InvoicingCycleConfiguration = new()
            {
                Duration = 0,
                DurationUnit = NewBillingCycleConfigurationDurationUnit.Day,
            },
            LicenseTypeID = "license_type_id",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
        };

        Subscriptions::PriceModelUnitWithMultiplier copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelUnitWithMultiplierCadenceTest : TestBase
{
    [Theory]
    [InlineData(Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelUnitWithMultiplierCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelUnitWithMultiplierCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelUnitWithMultiplierCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelUnitWithMultiplierCadence.Annual)]
    [InlineData(Subscriptions::PriceModelUnitWithMultiplierCadence.Custom)]
    public void Validation_Works(Subscriptions::PriceModelUnitWithMultiplierCadence rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelUnitWithMultiplierCadence> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelUnitWithMultiplierCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Subscriptions::PriceModelUnitWithMultiplierCadence.OneTime)]
    [InlineData(Subscriptions::PriceModelUnitWithMultiplierCadence.Monthly)]
    [InlineData(Subscriptions::PriceModelUnitWithMultiplierCadence.Quarterly)]
    [InlineData(Subscriptions::PriceModelUnitWithMultiplierCadence.SemiAnnual)]
    [InlineData(Subscriptions::PriceModelUnitWithMultiplierCadence.Annual)]
    [InlineData(Subscriptions::PriceModelUnitWithMultiplierCadence.Custom)]
    public void SerializationRoundtrip_Works(
        Subscriptions::PriceModelUnitWithMultiplierCadence rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::PriceModelUnitWithMultiplierCadence> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelUnitWithMultiplierCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelUnitWithMultiplierCadence>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::PriceModelUnitWithMultiplierCadence>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PriceModelUnitWithMultiplierUnitWithMultiplierConfigTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplierUnitWithMultiplierConfig
        {
            DefaultDisplayName = "x",
            DisplayNameKey = "x",
            MultiplierKey = "x",
            UnitAmount = "unit_amount",
        };

        string expectedDefaultDisplayName = "x";
        string expectedDisplayNameKey = "x";
        string expectedMultiplierKey = "x";
        string expectedUnitAmount = "unit_amount";

        Assert.Equal(expectedDefaultDisplayName, model.DefaultDisplayName);
        Assert.Equal(expectedDisplayNameKey, model.DisplayNameKey);
        Assert.Equal(expectedMultiplierKey, model.MultiplierKey);
        Assert.Equal(expectedUnitAmount, model.UnitAmount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplierUnitWithMultiplierConfig
        {
            DefaultDisplayName = "x",
            DisplayNameKey = "x",
            MultiplierKey = "x",
            UnitAmount = "unit_amount",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelUnitWithMultiplierUnitWithMultiplierConfig>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplierUnitWithMultiplierConfig
        {
            DefaultDisplayName = "x",
            DisplayNameKey = "x",
            MultiplierKey = "x",
            UnitAmount = "unit_amount",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelUnitWithMultiplierUnitWithMultiplierConfig>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedDefaultDisplayName = "x";
        string expectedDisplayNameKey = "x";
        string expectedMultiplierKey = "x";
        string expectedUnitAmount = "unit_amount";

        Assert.Equal(expectedDefaultDisplayName, deserialized.DefaultDisplayName);
        Assert.Equal(expectedDisplayNameKey, deserialized.DisplayNameKey);
        Assert.Equal(expectedMultiplierKey, deserialized.MultiplierKey);
        Assert.Equal(expectedUnitAmount, deserialized.UnitAmount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplierUnitWithMultiplierConfig
        {
            DefaultDisplayName = "x",
            DisplayNameKey = "x",
            MultiplierKey = "x",
            UnitAmount = "unit_amount",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::PriceModelUnitWithMultiplierUnitWithMultiplierConfig
        {
            DefaultDisplayName = "x",
            DisplayNameKey = "x",
            MultiplierKey = "x",
            UnitAmount = "unit_amount",
        };

        Subscriptions::PriceModelUnitWithMultiplierUnitWithMultiplierConfig copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PriceModelUnitWithMultiplierConversionRateConfigTest : TestBase
{
    [Fact]
    public void UnitValidationWorks()
    {
        Subscriptions::PriceModelUnitWithMultiplierConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        value.Validate();
    }

    [Fact]
    public void TieredValidationWorks()
    {
        Subscriptions::PriceModelUnitWithMultiplierConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        value.Validate();
    }

    [Fact]
    public void UnitSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelUnitWithMultiplierConversionRateConfig value =
            new SharedUnitConversionRateConfig()
            {
                ConversionRateType = SharedUnitConversionRateConfigConversionRateType.Unit,
                UnitConfig = new("unit_amount"),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelUnitWithMultiplierConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TieredSerializationRoundtripWorks()
    {
        Subscriptions::PriceModelUnitWithMultiplierConversionRateConfig value =
            new SharedTieredConversionRateConfig()
            {
                ConversionRateType = ConversionRateType.Tiered,
                TieredConfig = new(
                    [
                        new()
                        {
                            FirstUnit = 0,
                            UnitAmount = "unit_amount",
                            LastUnit = 0,
                        },
                    ]
                ),
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::PriceModelUnitWithMultiplierConversionRateConfig>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionPriceIntervalsParamsAddAdjustmentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustment
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            Adjustment = new NewPercentageDiscount()
            {
                AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                PercentageDiscount = 0,
                AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewPercentageDiscountFilterField.PriceID,
                        Operator = NewPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewPercentageDiscountPriceType.Usage,
            },
            AdjustmentID = "h74gfhdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,
        };

        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentStartDate expectedStartDate =
            BillingCycleRelativeDate.StartOfTerm;
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment expectedAdjustment =
            new NewPercentageDiscount()
            {
                AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                PercentageDiscount = 0,
                AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewPercentageDiscountFilterField.PriceID,
                        Operator = NewPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewPercentageDiscountPriceType.Usage,
            };
        string expectedAdjustmentID = "h74gfhdjvn7ujokd";
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentEndDate expectedEndDate =
            BillingCycleRelativeDate.StartOfTerm;

        Assert.Equal(expectedStartDate, model.StartDate);
        Assert.Equal(expectedAdjustment, model.Adjustment);
        Assert.Equal(expectedAdjustmentID, model.AdjustmentID);
        Assert.Equal(expectedEndDate, model.EndDate);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustment
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            Adjustment = new NewPercentageDiscount()
            {
                AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                PercentageDiscount = 0,
                AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewPercentageDiscountFilterField.PriceID,
                        Operator = NewPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewPercentageDiscountPriceType.Usage,
            },
            AdjustmentID = "h74gfhdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustment>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustment
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            Adjustment = new NewPercentageDiscount()
            {
                AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                PercentageDiscount = 0,
                AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewPercentageDiscountFilterField.PriceID,
                        Operator = NewPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewPercentageDiscountPriceType.Usage,
            },
            AdjustmentID = "h74gfhdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustment>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentStartDate expectedStartDate =
            BillingCycleRelativeDate.StartOfTerm;
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment expectedAdjustment =
            new NewPercentageDiscount()
            {
                AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                PercentageDiscount = 0,
                AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewPercentageDiscountFilterField.PriceID,
                        Operator = NewPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewPercentageDiscountPriceType.Usage,
            };
        string expectedAdjustmentID = "h74gfhdjvn7ujokd";
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentEndDate expectedEndDate =
            BillingCycleRelativeDate.StartOfTerm;

        Assert.Equal(expectedStartDate, deserialized.StartDate);
        Assert.Equal(expectedAdjustment, deserialized.Adjustment);
        Assert.Equal(expectedAdjustmentID, deserialized.AdjustmentID);
        Assert.Equal(expectedEndDate, deserialized.EndDate);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustment
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            Adjustment = new NewPercentageDiscount()
            {
                AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                PercentageDiscount = 0,
                AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewPercentageDiscountFilterField.PriceID,
                        Operator = NewPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewPercentageDiscountPriceType.Usage,
            },
            AdjustmentID = "h74gfhdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustment
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,
        };

        Assert.Null(model.Adjustment);
        Assert.False(model.RawData.ContainsKey("adjustment"));
        Assert.Null(model.AdjustmentID);
        Assert.False(model.RawData.ContainsKey("adjustment_id"));
        Assert.Null(model.EndDate);
        Assert.False(model.RawData.ContainsKey("end_date"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustment
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustment
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,

            Adjustment = null,
            AdjustmentID = null,
            EndDate = null,
        };

        Assert.Null(model.Adjustment);
        Assert.True(model.RawData.ContainsKey("adjustment"));
        Assert.Null(model.AdjustmentID);
        Assert.True(model.RawData.ContainsKey("adjustment_id"));
        Assert.Null(model.EndDate);
        Assert.True(model.RawData.ContainsKey("end_date"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustment
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,

            Adjustment = null,
            AdjustmentID = null,
            EndDate = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustment
        {
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            Adjustment = new NewPercentageDiscount()
            {
                AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                PercentageDiscount = 0,
                AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewPercentageDiscountFilterField.PriceID,
                        Operator = NewPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewPercentageDiscountPriceType.Usage,
            },
            AdjustmentID = "h74gfhdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,
        };

        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustment copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionPriceIntervalsParamsAddAdjustmentStartDateTest : TestBase
{
    [Fact]
    public void DateTimeValidationWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentStartDate value =
            DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        value.Validate();
    }

    [Fact]
    public void BillingCycleRelativeValidationWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentStartDate value =
            BillingCycleRelativeDate.StartOfTerm;
        value.Validate();
    }

    [Fact]
    public void DateTimeSerializationRoundtripWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentStartDate value =
            DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentStartDate>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BillingCycleRelativeSerializationRoundtripWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentStartDate value =
            BillingCycleRelativeDate.StartOfTerm;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentStartDate>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTest : TestBase
{
    [Fact]
    public void NewPercentageDiscountValidationWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment value =
            new NewPercentageDiscount()
            {
                AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                PercentageDiscount = 0,
                AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewPercentageDiscountFilterField.PriceID,
                        Operator = NewPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewPercentageDiscountPriceType.Usage,
            };
        value.Validate();
    }

    [Fact]
    public void NewUsageDiscountValidationWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment value =
            new NewUsageDiscount()
            {
                AdjustmentType = NewUsageDiscountAdjustmentType.UsageDiscount,
                UsageDiscount = 0,
                AppliesToAll = NewUsageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewUsageDiscountFilterField.PriceID,
                        Operator = NewUsageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewUsageDiscountPriceType.Usage,
            };
        value.Validate();
    }

    [Fact]
    public void NewAmountDiscountValidationWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment value =
            new NewAmountDiscount()
            {
                AdjustmentType = NewAmountDiscountAdjustmentType.AmountDiscount,
                AmountDiscount = "amount_discount",
                AppliesToAll = AppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewAmountDiscountFilterField.PriceID,
                        Operator = NewAmountDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = PriceType.Usage,
            };
        value.Validate();
    }

    [Fact]
    public void NewMinimumValidationWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment value =
            new NewMinimum()
            {
                AdjustmentType = NewMinimumAdjustmentType.Minimum,
                ItemID = "item_id",
                MinimumAmount = "minimum_amount",
                AppliesToAll = NewMinimumAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewMinimumFilterField.PriceID,
                        Operator = NewMinimumFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewMinimumPriceType.Usage,
                Prorated = true,
            };
        value.Validate();
    }

    [Fact]
    public void NewMaximumValidationWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment value =
            new NewMaximum()
            {
                AdjustmentType = NewMaximumAdjustmentType.Maximum,
                MaximumAmount = "maximum_amount",
                AppliesToAll = NewMaximumAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewMaximumFilterField.PriceID,
                        Operator = NewMaximumFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewMaximumPriceType.Usage,
            };
        value.Validate();
    }

    [Fact]
    public void TieredPercentageDiscountValidationWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment value =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount()
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                AppliesToAll =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                        Operator =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage,
            };
        value.Validate();
    }

    [Fact]
    public void NewPercentageDiscountSerializationRoundtripWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment value =
            new NewPercentageDiscount()
            {
                AdjustmentType = NewPercentageDiscountAdjustmentType.PercentageDiscount,
                PercentageDiscount = 0,
                AppliesToAll = NewPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewPercentageDiscountFilterField.PriceID,
                        Operator = NewPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewPercentageDiscountPriceType.Usage,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewUsageDiscountSerializationRoundtripWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment value =
            new NewUsageDiscount()
            {
                AdjustmentType = NewUsageDiscountAdjustmentType.UsageDiscount,
                UsageDiscount = 0,
                AppliesToAll = NewUsageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewUsageDiscountFilterField.PriceID,
                        Operator = NewUsageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewUsageDiscountPriceType.Usage,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewAmountDiscountSerializationRoundtripWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment value =
            new NewAmountDiscount()
            {
                AdjustmentType = NewAmountDiscountAdjustmentType.AmountDiscount,
                AmountDiscount = "amount_discount",
                AppliesToAll = AppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewAmountDiscountFilterField.PriceID,
                        Operator = NewAmountDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = PriceType.Usage,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewMinimumSerializationRoundtripWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment value =
            new NewMinimum()
            {
                AdjustmentType = NewMinimumAdjustmentType.Minimum,
                ItemID = "item_id",
                MinimumAmount = "minimum_amount",
                AppliesToAll = NewMinimumAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewMinimumFilterField.PriceID,
                        Operator = NewMinimumFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewMinimumPriceType.Usage,
                Prorated = true,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NewMaximumSerializationRoundtripWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment value =
            new NewMaximum()
            {
                AdjustmentType = NewMaximumAdjustmentType.Maximum,
                MaximumAmount = "maximum_amount",
                AppliesToAll = NewMaximumAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field = NewMaximumFilterField.PriceID,
                        Operator = NewMaximumFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType = NewMaximumPriceType.Usage,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void TieredPercentageDiscountSerializationRoundtripWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment value =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount()
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                AppliesToAll =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                        Operator =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustment>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                AppliesToAll =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                        Operator =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage,
            };

        JsonElement expectedAdjustmentType = JsonSerializer.SerializeToElement(
            "tiered_percentage_discount"
        );
        List<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier> expectedTiers =
        [
            new()
            {
                LowerBound = 0,
                Percentage = 0,
                UpperBound = 0,
            },
            new()
            {
                LowerBound = 0,
                Percentage = 0,
                UpperBound = 0,
            },
        ];
        ApiEnum<
            bool,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
        > expectedAppliesToAll =
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True;
        List<string> expectedAppliesToItemIds = ["item_1", "item_2"];
        List<string> expectedAppliesToPriceIds = ["price_1", "price_2"];
        string expectedCurrency = "currency";
        List<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilter> expectedFilters =
        [
            new()
            {
                Field =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                Operator =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        bool expectedIsInvoiceLevel = true;
        ApiEnum<
            string,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType
        > expectedPriceType =
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage;

        Assert.True(JsonElement.DeepEquals(expectedAdjustmentType, model.AdjustmentType));
        Assert.Equal(expectedTiers.Count, model.Tiers.Count);
        for (int i = 0; i < expectedTiers.Count; i++)
        {
            Assert.Equal(expectedTiers[i], model.Tiers[i]);
        }
        Assert.Equal(expectedAppliesToAll, model.AppliesToAll);
        Assert.NotNull(model.AppliesToItemIds);
        Assert.Equal(expectedAppliesToItemIds.Count, model.AppliesToItemIds.Count);
        for (int i = 0; i < expectedAppliesToItemIds.Count; i++)
        {
            Assert.Equal(expectedAppliesToItemIds[i], model.AppliesToItemIds[i]);
        }
        Assert.NotNull(model.AppliesToPriceIds);
        Assert.Equal(expectedAppliesToPriceIds.Count, model.AppliesToPriceIds.Count);
        for (int i = 0; i < expectedAppliesToPriceIds.Count; i++)
        {
            Assert.Equal(expectedAppliesToPriceIds[i], model.AppliesToPriceIds[i]);
        }
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.NotNull(model.Filters);
        Assert.Equal(expectedFilters.Count, model.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], model.Filters[i]);
        }
        Assert.Equal(expectedIsInvoiceLevel, model.IsInvoiceLevel);
        Assert.Equal(expectedPriceType, model.PriceType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                AppliesToAll =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                        Operator =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage,
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                AppliesToAll =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                        Operator =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage,
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        JsonElement expectedAdjustmentType = JsonSerializer.SerializeToElement(
            "tiered_percentage_discount"
        );
        List<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier> expectedTiers =
        [
            new()
            {
                LowerBound = 0,
                Percentage = 0,
                UpperBound = 0,
            },
            new()
            {
                LowerBound = 0,
                Percentage = 0,
                UpperBound = 0,
            },
        ];
        ApiEnum<
            bool,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
        > expectedAppliesToAll =
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True;
        List<string> expectedAppliesToItemIds = ["item_1", "item_2"];
        List<string> expectedAppliesToPriceIds = ["price_1", "price_2"];
        string expectedCurrency = "currency";
        List<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilter> expectedFilters =
        [
            new()
            {
                Field =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                Operator =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        bool expectedIsInvoiceLevel = true;
        ApiEnum<
            string,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType
        > expectedPriceType =
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage;

        Assert.True(JsonElement.DeepEquals(expectedAdjustmentType, deserialized.AdjustmentType));
        Assert.Equal(expectedTiers.Count, deserialized.Tiers.Count);
        for (int i = 0; i < expectedTiers.Count; i++)
        {
            Assert.Equal(expectedTiers[i], deserialized.Tiers[i]);
        }
        Assert.Equal(expectedAppliesToAll, deserialized.AppliesToAll);
        Assert.NotNull(deserialized.AppliesToItemIds);
        Assert.Equal(expectedAppliesToItemIds.Count, deserialized.AppliesToItemIds.Count);
        for (int i = 0; i < expectedAppliesToItemIds.Count; i++)
        {
            Assert.Equal(expectedAppliesToItemIds[i], deserialized.AppliesToItemIds[i]);
        }
        Assert.NotNull(deserialized.AppliesToPriceIds);
        Assert.Equal(expectedAppliesToPriceIds.Count, deserialized.AppliesToPriceIds.Count);
        for (int i = 0; i < expectedAppliesToPriceIds.Count; i++)
        {
            Assert.Equal(expectedAppliesToPriceIds[i], deserialized.AppliesToPriceIds[i]);
        }
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.NotNull(deserialized.Filters);
        Assert.Equal(expectedFilters.Count, deserialized.Filters.Count);
        for (int i = 0; i < expectedFilters.Count; i++)
        {
            Assert.Equal(expectedFilters[i], deserialized.Filters[i]);
        }
        Assert.Equal(expectedIsInvoiceLevel, deserialized.IsInvoiceLevel);
        Assert.Equal(expectedPriceType, deserialized.PriceType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                AppliesToAll =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                        Operator =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage,
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                AppliesToAll =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                        Operator =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PriceType =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage,
            };

        Assert.Null(model.IsInvoiceLevel);
        Assert.False(model.RawData.ContainsKey("is_invoice_level"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                AppliesToAll =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                        Operator =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PriceType =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage,
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                AppliesToAll =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                        Operator =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PriceType =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage,

                // Null should be interpreted as omitted for these properties
                IsInvoiceLevel = null,
            };

        Assert.Null(model.IsInvoiceLevel);
        Assert.False(model.RawData.ContainsKey("is_invoice_level"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                AppliesToAll =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                        Operator =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PriceType =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage,

                // Null should be interpreted as omitted for these properties
                IsInvoiceLevel = null,
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                IsInvoiceLevel = true,
            };

        Assert.Null(model.AppliesToAll);
        Assert.False(model.RawData.ContainsKey("applies_to_all"));
        Assert.Null(model.AppliesToItemIds);
        Assert.False(model.RawData.ContainsKey("applies_to_item_ids"));
        Assert.Null(model.AppliesToPriceIds);
        Assert.False(model.RawData.ContainsKey("applies_to_price_ids"));
        Assert.Null(model.Currency);
        Assert.False(model.RawData.ContainsKey("currency"));
        Assert.Null(model.Filters);
        Assert.False(model.RawData.ContainsKey("filters"));
        Assert.Null(model.PriceType);
        Assert.False(model.RawData.ContainsKey("price_type"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                IsInvoiceLevel = true,
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                IsInvoiceLevel = true,

                AppliesToAll = null,
                AppliesToItemIds = null,
                AppliesToPriceIds = null,
                Currency = null,
                Filters = null,
                PriceType = null,
            };

        Assert.Null(model.AppliesToAll);
        Assert.True(model.RawData.ContainsKey("applies_to_all"));
        Assert.Null(model.AppliesToItemIds);
        Assert.True(model.RawData.ContainsKey("applies_to_item_ids"));
        Assert.Null(model.AppliesToPriceIds);
        Assert.True(model.RawData.ContainsKey("applies_to_price_ids"));
        Assert.Null(model.Currency);
        Assert.True(model.RawData.ContainsKey("currency"));
        Assert.Null(model.Filters);
        Assert.True(model.RawData.ContainsKey("filters"));
        Assert.Null(model.PriceType);
        Assert.True(model.RawData.ContainsKey("price_type"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                IsInvoiceLevel = true,

                AppliesToAll = null,
                AppliesToItemIds = null,
                AppliesToPriceIds = null,
                Currency = null,
                Filters = null,
                PriceType = null,
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount
            {
                Tiers =
                [
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                    new()
                    {
                        LowerBound = 0,
                        Percentage = 0,
                        UpperBound = 0,
                    },
                ],
                AppliesToAll =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True,
                AppliesToItemIds = ["item_1", "item_2"],
                AppliesToPriceIds = ["price_1", "price_2"],
                Currency = "currency",
                Filters =
                [
                    new()
                    {
                        Field =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                        Operator =
                            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                IsInvoiceLevel = true,
                PriceType =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage,
            };

        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscount copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTierTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier
            {
                LowerBound = 0,
                Percentage = 0,
                UpperBound = 0,
            };

        double expectedLowerBound = 0;
        double expectedPercentage = 0;
        double expectedUpperBound = 0;

        Assert.Equal(expectedLowerBound, model.LowerBound);
        Assert.Equal(expectedPercentage, model.Percentage);
        Assert.Equal(expectedUpperBound, model.UpperBound);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier
            {
                LowerBound = 0,
                Percentage = 0,
                UpperBound = 0,
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier
            {
                LowerBound = 0,
                Percentage = 0,
                UpperBound = 0,
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        double expectedLowerBound = 0;
        double expectedPercentage = 0;
        double expectedUpperBound = 0;

        Assert.Equal(expectedLowerBound, deserialized.LowerBound);
        Assert.Equal(expectedPercentage, deserialized.Percentage);
        Assert.Equal(expectedUpperBound, deserialized.UpperBound);
    }

    [Fact]
    public void Validation_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier
            {
                LowerBound = 0,
                Percentage = 0,
                UpperBound = 0,
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier
            {
                LowerBound = 0,
                Percentage = 0,
            };

        Assert.Null(model.UpperBound);
        Assert.False(model.RawData.ContainsKey("upper_bound"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier
            {
                LowerBound = 0,
                Percentage = 0,
            };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier
            {
                LowerBound = 0,
                Percentage = 0,

                UpperBound = null,
            };

        Assert.Null(model.UpperBound);
        Assert.True(model.RawData.ContainsKey("upper_bound"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier
            {
                LowerBound = 0,
                Percentage = 0,

                UpperBound = null,
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier
            {
                LowerBound = 0,
                Percentage = 0,
                UpperBound = 0,
            };

        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountTier copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAllTest
    : TestBase
{
    [Theory]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True
    )]
    public void Validation_Works(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            bool,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                bool,
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll.True
    )]
    public void SerializationRoundtrip_Works(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            bool,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                bool,
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                bool,
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                bool,
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilter
            {
                Field =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                Operator =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                Values = ["string"],
            };

        ApiEnum<
            string,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField
        > expectedField =
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID;
        ApiEnum<
            string,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
        > expectedOperator =
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes;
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
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilter
            {
                Field =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                Operator =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                Values = ["string"],
            };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilter>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilter
            {
                Field =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                Operator =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                Values = ["string"],
            };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilter>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField
        > expectedField =
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID;
        ApiEnum<
            string,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
        > expectedOperator =
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes;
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
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilter
            {
                Field =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                Operator =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                Values = ["string"],
            };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model =
            new Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilter
            {
                Field =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID,
                Operator =
                    Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes,
                Values = ["string"],
            };

        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilter copied =
            new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterFieldTest
    : TestBase
{
    [Theory]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.ItemID
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceType
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.Currency
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PricingUnitID
    )]
    public void Validation_Works(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceID
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.ItemID
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PriceType
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.Currency
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField.PricingUnitID
    )]
    public void SerializationRoundtrip_Works(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField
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
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperatorTest
    : TestBase
{
    [Theory]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Excludes
    )]
    public void Validation_Works(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Includes
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator.Excludes
    )]
    public void SerializationRoundtrip_Works(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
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
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceTypeTest
    : TestBase
{
    [Theory]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.FixedInAdvance
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.FixedInArrears
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Fixed
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.InArrears
    )]
    public void Validation_Works(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Usage
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.FixedInAdvance
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.FixedInArrears
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.Fixed
    )]
    [InlineData(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType.InArrears
    )]
    public void SerializationRoundtrip_Works(
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType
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
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SubscriptionPriceIntervalsParamsAddAdjustmentEndDateTest : TestBase
{
    [Fact]
    public void DateTimeValidationWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentEndDate value =
            DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        value.Validate();
    }

    [Fact]
    public void BillingCycleRelativeValidationWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentEndDate value =
            BillingCycleRelativeDate.StartOfTerm;
        value.Validate();
    }

    [Fact]
    public void DateTimeSerializationRoundtripWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentEndDate value =
            DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentEndDate>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BillingCycleRelativeSerializationRoundtripWorks()
    {
        Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentEndDate value =
            BillingCycleRelativeDate.StartOfTerm;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentEndDate>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class EditTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::Edit
        {
            PriceIntervalID = "sdfs6wdjvn7ujokd",
            BillingCycleDay = 0,
            CanDeferBilling = true,
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            UsageCustomerIds = ["string"],
        };

        string expectedPriceIntervalID = "sdfs6wdjvn7ujokd";
        long expectedBillingCycleDay = 0;
        bool expectedCanDeferBilling = true;
        Subscriptions::EditEndDate expectedEndDate = BillingCycleRelativeDate.StartOfTerm;
        string expectedFilter = "my_property > 100 AND my_other_property = 'bar'";
        List<Subscriptions::EditFixedFeeQuantityTransition> expectedFixedFeeQuantityTransitions =
        [
            new()
            {
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Quantity = 5,
            },
        ];
        Dictionary<string, JsonElement> expectedMetricParameterOverrides = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        Subscriptions::EditStartDate expectedStartDate = BillingCycleRelativeDate.StartOfTerm;
        List<string> expectedUsageCustomerIds = ["string"];

        Assert.Equal(expectedPriceIntervalID, model.PriceIntervalID);
        Assert.Equal(expectedBillingCycleDay, model.BillingCycleDay);
        Assert.Equal(expectedCanDeferBilling, model.CanDeferBilling);
        Assert.Equal(expectedEndDate, model.EndDate);
        Assert.Equal(expectedFilter, model.Filter);
        Assert.NotNull(model.FixedFeeQuantityTransitions);
        Assert.Equal(
            expectedFixedFeeQuantityTransitions.Count,
            model.FixedFeeQuantityTransitions.Count
        );
        for (int i = 0; i < expectedFixedFeeQuantityTransitions.Count; i++)
        {
            Assert.Equal(
                expectedFixedFeeQuantityTransitions[i],
                model.FixedFeeQuantityTransitions[i]
            );
        }
        Assert.NotNull(model.MetricParameterOverrides);
        Assert.Equal(expectedMetricParameterOverrides.Count, model.MetricParameterOverrides.Count);
        foreach (var item in expectedMetricParameterOverrides)
        {
            Assert.True(model.MetricParameterOverrides.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, model.MetricParameterOverrides[item.Key]));
        }
        Assert.Equal(expectedStartDate, model.StartDate);
        Assert.NotNull(model.UsageCustomerIds);
        Assert.Equal(expectedUsageCustomerIds.Count, model.UsageCustomerIds.Count);
        for (int i = 0; i < expectedUsageCustomerIds.Count; i++)
        {
            Assert.Equal(expectedUsageCustomerIds[i], model.UsageCustomerIds[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::Edit
        {
            PriceIntervalID = "sdfs6wdjvn7ujokd",
            BillingCycleDay = 0,
            CanDeferBilling = true,
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            UsageCustomerIds = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Edit>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::Edit
        {
            PriceIntervalID = "sdfs6wdjvn7ujokd",
            BillingCycleDay = 0,
            CanDeferBilling = true,
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            UsageCustomerIds = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Edit>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedPriceIntervalID = "sdfs6wdjvn7ujokd";
        long expectedBillingCycleDay = 0;
        bool expectedCanDeferBilling = true;
        Subscriptions::EditEndDate expectedEndDate = BillingCycleRelativeDate.StartOfTerm;
        string expectedFilter = "my_property > 100 AND my_other_property = 'bar'";
        List<Subscriptions::EditFixedFeeQuantityTransition> expectedFixedFeeQuantityTransitions =
        [
            new()
            {
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Quantity = 5,
            },
        ];
        Dictionary<string, JsonElement> expectedMetricParameterOverrides = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        Subscriptions::EditStartDate expectedStartDate = BillingCycleRelativeDate.StartOfTerm;
        List<string> expectedUsageCustomerIds = ["string"];

        Assert.Equal(expectedPriceIntervalID, deserialized.PriceIntervalID);
        Assert.Equal(expectedBillingCycleDay, deserialized.BillingCycleDay);
        Assert.Equal(expectedCanDeferBilling, deserialized.CanDeferBilling);
        Assert.Equal(expectedEndDate, deserialized.EndDate);
        Assert.Equal(expectedFilter, deserialized.Filter);
        Assert.NotNull(deserialized.FixedFeeQuantityTransitions);
        Assert.Equal(
            expectedFixedFeeQuantityTransitions.Count,
            deserialized.FixedFeeQuantityTransitions.Count
        );
        for (int i = 0; i < expectedFixedFeeQuantityTransitions.Count; i++)
        {
            Assert.Equal(
                expectedFixedFeeQuantityTransitions[i],
                deserialized.FixedFeeQuantityTransitions[i]
            );
        }
        Assert.NotNull(deserialized.MetricParameterOverrides);
        Assert.Equal(
            expectedMetricParameterOverrides.Count,
            deserialized.MetricParameterOverrides.Count
        );
        foreach (var item in expectedMetricParameterOverrides)
        {
            Assert.True(deserialized.MetricParameterOverrides.TryGetValue(item.Key, out var value));

            Assert.True(
                JsonElement.DeepEquals(value, deserialized.MetricParameterOverrides[item.Key])
            );
        }
        Assert.Equal(expectedStartDate, deserialized.StartDate);
        Assert.NotNull(deserialized.UsageCustomerIds);
        Assert.Equal(expectedUsageCustomerIds.Count, deserialized.UsageCustomerIds.Count);
        for (int i = 0; i < expectedUsageCustomerIds.Count; i++)
        {
            Assert.Equal(expectedUsageCustomerIds[i], deserialized.UsageCustomerIds[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::Edit
        {
            PriceIntervalID = "sdfs6wdjvn7ujokd",
            BillingCycleDay = 0,
            CanDeferBilling = true,
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            UsageCustomerIds = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::Edit
        {
            PriceIntervalID = "sdfs6wdjvn7ujokd",
            BillingCycleDay = 0,
            CanDeferBilling = true,
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            UsageCustomerIds = ["string"],
        };

        Assert.Null(model.StartDate);
        Assert.False(model.RawData.ContainsKey("start_date"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::Edit
        {
            PriceIntervalID = "sdfs6wdjvn7ujokd",
            BillingCycleDay = 0,
            CanDeferBilling = true,
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            UsageCustomerIds = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Subscriptions::Edit
        {
            PriceIntervalID = "sdfs6wdjvn7ujokd",
            BillingCycleDay = 0,
            CanDeferBilling = true,
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            UsageCustomerIds = ["string"],

            // Null should be interpreted as omitted for these properties
            StartDate = null,
        };

        Assert.Null(model.StartDate);
        Assert.False(model.RawData.ContainsKey("start_date"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::Edit
        {
            PriceIntervalID = "sdfs6wdjvn7ujokd",
            BillingCycleDay = 0,
            CanDeferBilling = true,
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            UsageCustomerIds = ["string"],

            // Null should be interpreted as omitted for these properties
            StartDate = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::Edit
        {
            PriceIntervalID = "sdfs6wdjvn7ujokd",
            StartDate = BillingCycleRelativeDate.StartOfTerm,
        };

        Assert.Null(model.BillingCycleDay);
        Assert.False(model.RawData.ContainsKey("billing_cycle_day"));
        Assert.Null(model.CanDeferBilling);
        Assert.False(model.RawData.ContainsKey("can_defer_billing"));
        Assert.Null(model.EndDate);
        Assert.False(model.RawData.ContainsKey("end_date"));
        Assert.Null(model.Filter);
        Assert.False(model.RawData.ContainsKey("filter"));
        Assert.Null(model.FixedFeeQuantityTransitions);
        Assert.False(model.RawData.ContainsKey("fixed_fee_quantity_transitions"));
        Assert.Null(model.MetricParameterOverrides);
        Assert.False(model.RawData.ContainsKey("metric_parameter_overrides"));
        Assert.Null(model.UsageCustomerIds);
        Assert.False(model.RawData.ContainsKey("usage_customer_ids"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::Edit
        {
            PriceIntervalID = "sdfs6wdjvn7ujokd",
            StartDate = BillingCycleRelativeDate.StartOfTerm,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::Edit
        {
            PriceIntervalID = "sdfs6wdjvn7ujokd",
            StartDate = BillingCycleRelativeDate.StartOfTerm,

            BillingCycleDay = null,
            CanDeferBilling = null,
            EndDate = null,
            Filter = null,
            FixedFeeQuantityTransitions = null,
            MetricParameterOverrides = null,
            UsageCustomerIds = null,
        };

        Assert.Null(model.BillingCycleDay);
        Assert.True(model.RawData.ContainsKey("billing_cycle_day"));
        Assert.Null(model.CanDeferBilling);
        Assert.True(model.RawData.ContainsKey("can_defer_billing"));
        Assert.Null(model.EndDate);
        Assert.True(model.RawData.ContainsKey("end_date"));
        Assert.Null(model.Filter);
        Assert.True(model.RawData.ContainsKey("filter"));
        Assert.Null(model.FixedFeeQuantityTransitions);
        Assert.True(model.RawData.ContainsKey("fixed_fee_quantity_transitions"));
        Assert.Null(model.MetricParameterOverrides);
        Assert.True(model.RawData.ContainsKey("metric_parameter_overrides"));
        Assert.Null(model.UsageCustomerIds);
        Assert.True(model.RawData.ContainsKey("usage_customer_ids"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::Edit
        {
            PriceIntervalID = "sdfs6wdjvn7ujokd",
            StartDate = BillingCycleRelativeDate.StartOfTerm,

            BillingCycleDay = null,
            CanDeferBilling = null,
            EndDate = null,
            Filter = null,
            FixedFeeQuantityTransitions = null,
            MetricParameterOverrides = null,
            UsageCustomerIds = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::Edit
        {
            PriceIntervalID = "sdfs6wdjvn7ujokd",
            BillingCycleDay = 0,
            CanDeferBilling = true,
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            Filter = "my_property > 100 AND my_other_property = 'bar'",
            FixedFeeQuantityTransitions =
            [
                new()
                {
                    EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Quantity = 5,
                },
            ],
            MetricParameterOverrides = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            StartDate = BillingCycleRelativeDate.StartOfTerm,
            UsageCustomerIds = ["string"],
        };

        Subscriptions::Edit copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class EditEndDateTest : TestBase
{
    [Fact]
    public void DateTimeValidationWorks()
    {
        Subscriptions::EditEndDate value = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        value.Validate();
    }

    [Fact]
    public void BillingCycleRelativeValidationWorks()
    {
        Subscriptions::EditEndDate value = BillingCycleRelativeDate.StartOfTerm;
        value.Validate();
    }

    [Fact]
    public void DateTimeSerializationRoundtripWorks()
    {
        Subscriptions::EditEndDate value = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::EditEndDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BillingCycleRelativeSerializationRoundtripWorks()
    {
        Subscriptions::EditEndDate value = BillingCycleRelativeDate.StartOfTerm;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::EditEndDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class EditFixedFeeQuantityTransitionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::EditFixedFeeQuantityTransition
        {
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Quantity = 5,
        };

        DateTimeOffset expectedEffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        double expectedQuantity = 5;

        Assert.Equal(expectedEffectiveDate, model.EffectiveDate);
        Assert.Equal(expectedQuantity, model.Quantity);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::EditFixedFeeQuantityTransition
        {
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Quantity = 5,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::EditFixedFeeQuantityTransition>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::EditFixedFeeQuantityTransition
        {
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Quantity = 5,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::EditFixedFeeQuantityTransition>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedEffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        double expectedQuantity = 5;

        Assert.Equal(expectedEffectiveDate, deserialized.EffectiveDate);
        Assert.Equal(expectedQuantity, deserialized.Quantity);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::EditFixedFeeQuantityTransition
        {
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Quantity = 5,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::EditFixedFeeQuantityTransition
        {
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Quantity = 5,
        };

        Subscriptions::EditFixedFeeQuantityTransition copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class EditStartDateTest : TestBase
{
    [Fact]
    public void DateTimeValidationWorks()
    {
        Subscriptions::EditStartDate value = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        value.Validate();
    }

    [Fact]
    public void BillingCycleRelativeValidationWorks()
    {
        Subscriptions::EditStartDate value = BillingCycleRelativeDate.StartOfTerm;
        value.Validate();
    }

    [Fact]
    public void DateTimeSerializationRoundtripWorks()
    {
        Subscriptions::EditStartDate value = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::EditStartDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BillingCycleRelativeSerializationRoundtripWorks()
    {
        Subscriptions::EditStartDate value = BillingCycleRelativeDate.StartOfTerm;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::EditStartDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class EditAdjustmentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::EditAdjustment
        {
            AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            StartDate = BillingCycleRelativeDate.StartOfTerm,
        };

        string expectedAdjustmentIntervalID = "sdfs6wdjvn7ujokd";
        Subscriptions::EditAdjustmentEndDate expectedEndDate = BillingCycleRelativeDate.StartOfTerm;
        Subscriptions::EditAdjustmentStartDate expectedStartDate =
            BillingCycleRelativeDate.StartOfTerm;

        Assert.Equal(expectedAdjustmentIntervalID, model.AdjustmentIntervalID);
        Assert.Equal(expectedEndDate, model.EndDate);
        Assert.Equal(expectedStartDate, model.StartDate);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::EditAdjustment
        {
            AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            StartDate = BillingCycleRelativeDate.StartOfTerm,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::EditAdjustment>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::EditAdjustment
        {
            AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            StartDate = BillingCycleRelativeDate.StartOfTerm,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::EditAdjustment>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAdjustmentIntervalID = "sdfs6wdjvn7ujokd";
        Subscriptions::EditAdjustmentEndDate expectedEndDate = BillingCycleRelativeDate.StartOfTerm;
        Subscriptions::EditAdjustmentStartDate expectedStartDate =
            BillingCycleRelativeDate.StartOfTerm;

        Assert.Equal(expectedAdjustmentIntervalID, deserialized.AdjustmentIntervalID);
        Assert.Equal(expectedEndDate, deserialized.EndDate);
        Assert.Equal(expectedStartDate, deserialized.StartDate);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::EditAdjustment
        {
            AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            StartDate = BillingCycleRelativeDate.StartOfTerm,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::EditAdjustment
        {
            AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,
        };

        Assert.Null(model.StartDate);
        Assert.False(model.RawData.ContainsKey("start_date"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::EditAdjustment
        {
            AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Subscriptions::EditAdjustment
        {
            AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,

            // Null should be interpreted as omitted for these properties
            StartDate = null,
        };

        Assert.Null(model.StartDate);
        Assert.False(model.RawData.ContainsKey("start_date"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::EditAdjustment
        {
            AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,

            // Null should be interpreted as omitted for these properties
            StartDate = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::EditAdjustment
        {
            AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
            StartDate = BillingCycleRelativeDate.StartOfTerm,
        };

        Assert.Null(model.EndDate);
        Assert.False(model.RawData.ContainsKey("end_date"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::EditAdjustment
        {
            AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
            StartDate = BillingCycleRelativeDate.StartOfTerm,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::EditAdjustment
        {
            AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
            StartDate = BillingCycleRelativeDate.StartOfTerm,

            EndDate = null,
        };

        Assert.Null(model.EndDate);
        Assert.True(model.RawData.ContainsKey("end_date"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::EditAdjustment
        {
            AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
            StartDate = BillingCycleRelativeDate.StartOfTerm,

            EndDate = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::EditAdjustment
        {
            AdjustmentIntervalID = "sdfs6wdjvn7ujokd",
            EndDate = BillingCycleRelativeDate.StartOfTerm,
            StartDate = BillingCycleRelativeDate.StartOfTerm,
        };

        Subscriptions::EditAdjustment copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class EditAdjustmentEndDateTest : TestBase
{
    [Fact]
    public void DateTimeValidationWorks()
    {
        Subscriptions::EditAdjustmentEndDate value = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        value.Validate();
    }

    [Fact]
    public void BillingCycleRelativeValidationWorks()
    {
        Subscriptions::EditAdjustmentEndDate value = BillingCycleRelativeDate.StartOfTerm;
        value.Validate();
    }

    [Fact]
    public void DateTimeSerializationRoundtripWorks()
    {
        Subscriptions::EditAdjustmentEndDate value = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::EditAdjustmentEndDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BillingCycleRelativeSerializationRoundtripWorks()
    {
        Subscriptions::EditAdjustmentEndDate value = BillingCycleRelativeDate.StartOfTerm;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::EditAdjustmentEndDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class EditAdjustmentStartDateTest : TestBase
{
    [Fact]
    public void DateTimeValidationWorks()
    {
        Subscriptions::EditAdjustmentStartDate value = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        value.Validate();
    }

    [Fact]
    public void BillingCycleRelativeValidationWorks()
    {
        Subscriptions::EditAdjustmentStartDate value = BillingCycleRelativeDate.StartOfTerm;
        value.Validate();
    }

    [Fact]
    public void DateTimeSerializationRoundtripWorks()
    {
        Subscriptions::EditAdjustmentStartDate value = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::EditAdjustmentStartDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void BillingCycleRelativeSerializationRoundtripWorks()
    {
        Subscriptions::EditAdjustmentStartDate value = BillingCycleRelativeDate.StartOfTerm;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::EditAdjustmentStartDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
