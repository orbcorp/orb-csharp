using System.Collections.Generic;
using System.Threading.Tasks;
using Orb.Models;
using Plans = Orb.Models.Plans;

namespace Orb.Tests.Services;

public class PlanServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var plan = await this.client.Plans.Create(
            new()
            {
                Currency = "currency",
                Name = "name",
                Prices =
                [
                    new()
                    {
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
                        LicenseAllocationPrice = new()
                        {
                            Cadence = Plans::Cadence.OneTime,
                            ItemID = "item_id",
                            LicenseAllocations =
                            [
                                new()
                                {
                                    Amount = "amount",
                                    Currency = "currency",
                                    WriteOffOverage = true,
                                },
                            ],
                            ModelType = Plans::ModelType.Unit,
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
                            Currency = "currency",
                            DimensionalPriceConfiguration = new()
                            {
                                DimensionValues = ["x"],
                                DimensionalPriceGroupID = "dimensional_price_group_id",
                                ExternalDimensionalPriceGroupID =
                                    "external_dimensional_price_group_id",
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
                            ReferenceID = "reference_id",
                        },
                        PlanPhaseOrder = 0,
                        PriceValue = new NewPlanUnitPrice()
                        {
                            Cadence = NewPlanUnitPriceCadence.OneTime,
                            ItemID = "item_id",
                            ModelType = NewPlanUnitPriceModelType.Unit,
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
                            Currency = "currency",
                            DimensionalPriceConfiguration = new()
                            {
                                DimensionValues = ["x"],
                                DimensionalPriceGroupID = "dimensional_price_group_id",
                                ExternalDimensionalPriceGroupID =
                                    "external_dimensional_price_group_id",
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
                            ReferenceID = "reference_id",
                        },
                    },
                ],
            },
            TestContext.Current.CancellationToken
        );
        plan.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var plan = await this.client.Plans.Update(
            "plan_id",
            new(),
            TestContext.Current.CancellationToken
        );
        plan.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Plans.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task CreatePlanVersion_Works()
    {
        var planVersion = await this.client.Plans.CreatePlanVersion(
            "plan_id",
            new() { Version = 0 },
            TestContext.Current.CancellationToken
        );
        planVersion.Validate();
    }

    [Fact]
    public async Task Fetch_Works()
    {
        var plan = await this.client.Plans.Fetch(
            "plan_id",
            new(),
            TestContext.Current.CancellationToken
        );
        plan.Validate();
    }

    [Fact]
    public async Task FetchPlanVersion_Works()
    {
        var planVersion = await this.client.Plans.FetchPlanVersion(
            "version",
            new() { PlanID = "plan_id" },
            TestContext.Current.CancellationToken
        );
        planVersion.Validate();
    }

    [Fact]
    public async Task SetDefaultPlanVersion_Works()
    {
        var plan = await this.client.Plans.SetDefaultPlanVersion(
            "plan_id",
            new() { Version = 0 },
            TestContext.Current.CancellationToken
        );
        plan.Validate();
    }
}
