using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Orb.Models;

namespace Orb.Tests.Services;

public class PriceServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var price = await this.client.Prices.Create(
            new()
            {
                Body = new NewFloatingUnitPrice()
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
            },
            TestContext.Current.CancellationToken
        );
        price.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var price = await this.client.Prices.Update(
            "price_id",
            new(),
            TestContext.Current.CancellationToken
        );
        price.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Prices.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task Evaluate_Works()
    {
        var response = await this.client.Prices.Evaluate(
            "price_id",
            new()
            {
                TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task EvaluateMultiple_Works()
    {
        var response = await this.client.Prices.EvaluateMultiple(
            new()
            {
                TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task EvaluatePreviewEvents_Works()
    {
        var response = await this.client.Prices.EvaluatePreviewEvents(
            new()
            {
                TimeframeEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TimeframeStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task Fetch_Works()
    {
        var price = await this.client.Prices.Fetch(
            "price_id",
            new(),
            TestContext.Current.CancellationToken
        );
        price.Validate();
    }
}
