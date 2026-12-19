using System.Text.Json;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Account.PaymentGatewayConnections;
using Orb.Models.Customers.Costs;
using Orb.Models.Customers.Credits.TopUps;
using Orb.Models.Items;
using Orb.Models.WebhookEndpoints;
using Alerts = Orb.Models.Alerts;
using Backfills = Orb.Models.Events.Backfills;
using BalanceTransactions = Orb.Models.Customers.BalanceTransactions;
using BillingEntities = Orb.Models.Account.BillingEntities;
using CreditBlocks = Orb.Models.CreditBlocks;
using CreditNotes = Orb.Models.CreditNotes;
using Credits = Orb.Models.Customers.Credits;
using Customers = Orb.Models.Customers;
using DimensionalPriceGroupsPrices = Orb.Models.DimensionalPriceGroups.Prices;
using Draft = Orb.Models.Plans.ExternalPlanID.Draft;
using ExternalPlanID = Orb.Models.Plans.ExternalPlanID;
using InvoiceLineItems = Orb.Models.InvoiceLineItems;
using Invoices = Orb.Models.Invoices;
using Ledger = Orb.Models.Customers.Credits.Ledger;
using Licenses = Orb.Models.Licenses;
using Metrics = Orb.Models.Metrics;
using Migrations = Orb.Models.Plans.Migrations;
using ModelsMigrations = Orb.Models.Migrations;
using ModelsSubscriptions = Orb.Models.Subscriptions;
using PaymentGatewayConnections = Orb.Models.Customers.PaymentGatewayConnections;
using Plans = Orb.Models.Plans;
using PlansDraft = Orb.Models.Plans.Draft;
using Prices = Orb.Models.Prices;
using SubscriptionChanges = Orb.Models.SubscriptionChanges;
using Subscriptions = Orb.Models.Migrations.Subscriptions;
using Webhooks = Orb.Models.Webhooks;

namespace Orb.Core;

/// <summary>
/// The base class for all API objects with properties.
///
/// <para>API objects such as enums do not inherit from this class.</para>
/// </summary>
public abstract record class ModelBase
{
    protected ModelBase(ModelBase modelBase)
    {
        // Nothing to copy. Just so that subclasses can define copy constructors.
    }

    internal static readonly JsonSerializerOptions SerializerOptions = new()
    {
        Converters =
        {
            new FrozenDictionaryConverterFactory(),
            new ApiEnumConverter<string, Field>(),
            new ApiEnumConverter<string, Operator>(),
            new ApiEnumConverter<string, AllocationFilterField>(),
            new ApiEnumConverter<string, AllocationFilterOperator>(),
            new ApiEnumConverter<string, DiscountType>(),
            new ApiEnumConverter<string, AmountDiscountFilterField>(),
            new ApiEnumConverter<string, AmountDiscountFilterOperator>(),
            new ApiEnumConverter<string, AmountDiscountIntervalDiscountType>(),
            new ApiEnumConverter<string, AmountDiscountIntervalFilterField>(),
            new ApiEnumConverter<string, AmountDiscountIntervalFilterOperator>(),
            new ApiEnumConverter<string, DurationUnit>(),
            new ApiEnumConverter<string, BillingCycleRelativeDate>(),
            new ApiEnumConverter<string, Action>(),
            new ApiEnumConverter<string, Type>(),
            new ApiEnumConverter<string, InvoiceSource>(),
            new ApiEnumConverter<string, LineItemAdjustmentTieredPercentageDiscountFilterField>(),
            new ApiEnumConverter<
                string,
                LineItemAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<string, PaymentProvider>(),
            new ApiEnumConverter<string, Status>(),
            new ApiEnumConverter<string, DiscountDiscountType>(),
            new ApiEnumConverter<string, MaximumAmountAdjustmentDiscountType>(),
            new ApiEnumConverter<string, Reason>(),
            new ApiEnumConverter<string, SharedCreditNoteType>(),
            new ApiEnumConverter<string, SharedCreditNoteDiscountDiscountType>(),
            new ApiEnumConverter<string, CustomExpirationDurationUnit>(),
            new ApiEnumConverter<string, Country>(),
            new ApiEnumConverter<string, CustomerTaxIDType>(),
            new ApiEnumConverter<string, TieredPercentageFilterField>(),
            new ApiEnumConverter<string, TieredPercentageFilterOperator>(),
            new ApiEnumConverter<string, InvoiceCustomerBalanceTransactionAction>(),
            new ApiEnumConverter<string, InvoiceCustomerBalanceTransactionType>(),
            new ApiEnumConverter<string, InvoiceInvoiceSource>(),
            new ApiEnumConverter<
                string,
                InvoiceLineItemAdjustmentTieredPercentageDiscountFilterField
            >(),
            new ApiEnumConverter<
                string,
                InvoiceLineItemAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<string, InvoicePaymentAttemptPaymentProvider>(),
            new ApiEnumConverter<string, InvoiceStatus>(),
            new ApiEnumConverter<string, InvoiceLevelDiscountTieredPercentageFilterField>(),
            new ApiEnumConverter<string, InvoiceLevelDiscountTieredPercentageFilterOperator>(),
            new ApiEnumConverter<string, MatrixSubLineItemType>(),
            new ApiEnumConverter<string, MaximumFilterField>(),
            new ApiEnumConverter<string, MaximumFilterOperator>(),
            new ApiEnumConverter<string, MaximumIntervalFilterField>(),
            new ApiEnumConverter<string, MaximumIntervalFilterOperator>(),
            new ApiEnumConverter<string, MinimumFilterField>(),
            new ApiEnumConverter<string, MinimumFilterOperator>(),
            new ApiEnumConverter<string, MinimumIntervalFilterField>(),
            new ApiEnumConverter<string, MinimumIntervalFilterOperator>(),
            new ApiEnumConverter<string, AdjustmentType>(),
            new ApiEnumConverter<string, MonetaryAmountDiscountAdjustmentFilterField>(),
            new ApiEnumConverter<string, MonetaryAmountDiscountAdjustmentFilterOperator>(),
            new ApiEnumConverter<string, MonetaryMaximumAdjustmentAdjustmentType>(),
            new ApiEnumConverter<string, MonetaryMaximumAdjustmentFilterField>(),
            new ApiEnumConverter<string, MonetaryMaximumAdjustmentFilterOperator>(),
            new ApiEnumConverter<string, MonetaryMinimumAdjustmentAdjustmentType>(),
            new ApiEnumConverter<string, MonetaryMinimumAdjustmentFilterField>(),
            new ApiEnumConverter<string, MonetaryMinimumAdjustmentFilterOperator>(),
            new ApiEnumConverter<string, MonetaryPercentageDiscountAdjustmentAdjustmentType>(),
            new ApiEnumConverter<string, MonetaryPercentageDiscountAdjustmentFilterField>(),
            new ApiEnumConverter<string, MonetaryPercentageDiscountAdjustmentFilterOperator>(),
            new ApiEnumConverter<string, MonetaryUsageDiscountAdjustmentAdjustmentType>(),
            new ApiEnumConverter<string, MonetaryUsageDiscountAdjustmentFilterField>(),
            new ApiEnumConverter<string, MonetaryUsageDiscountAdjustmentFilterOperator>(),
            new ApiEnumConverter<string, Cadence>(),
            new ApiEnumConverter<string, NewAllocationPriceFilterField>(),
            new ApiEnumConverter<string, NewAllocationPriceFilterOperator>(),
            new ApiEnumConverter<string, NewAmountDiscountAdjustmentType>(),
            new ApiEnumConverter<bool, AppliesToAll>(),
            new ApiEnumConverter<string, NewAmountDiscountFilterField>(),
            new ApiEnumConverter<string, NewAmountDiscountFilterOperator>(),
            new ApiEnumConverter<string, PriceType>(),
            new ApiEnumConverter<string, NewBillingCycleConfigurationDurationUnit>(),
            new ApiEnumConverter<string, NewFloatingBulkPriceCadence>(),
            new ApiEnumConverter<string, ModelType>(),
            new ApiEnumConverter<string, NewFloatingBulkWithProrationPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingBulkWithProrationPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingCumulativeGroupedBulkPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingCumulativeGroupedBulkPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingGroupedAllocationPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingGroupedAllocationPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingGroupedTieredPackagePriceCadence>(),
            new ApiEnumConverter<string, NewFloatingGroupedTieredPackagePriceModelType>(),
            new ApiEnumConverter<string, NewFloatingGroupedTieredPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingGroupedTieredPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingGroupedWithMeteredMinimumPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingGroupedWithMeteredMinimumPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingGroupedWithProratedMinimumPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingGroupedWithProratedMinimumPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingMatrixPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingMatrixPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingMatrixWithAllocationPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingMatrixWithAllocationPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingMatrixWithDisplayNamePriceCadence>(),
            new ApiEnumConverter<string, NewFloatingMatrixWithDisplayNamePriceModelType>(),
            new ApiEnumConverter<string, NewFloatingMaxGroupTieredPackagePriceCadence>(),
            new ApiEnumConverter<string, NewFloatingMaxGroupTieredPackagePriceModelType>(),
            new ApiEnumConverter<string, NewFloatingMinimumCompositePriceCadence>(),
            new ApiEnumConverter<string, NewFloatingMinimumCompositePriceModelType>(),
            new ApiEnumConverter<string, NewFloatingPackagePriceCadence>(),
            new ApiEnumConverter<string, NewFloatingPackagePriceModelType>(),
            new ApiEnumConverter<string, NewFloatingPackageWithAllocationPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingPackageWithAllocationPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingScalableMatrixWithTieredPricingPriceCadence>(),
            new ApiEnumConverter<
                string,
                NewFloatingScalableMatrixWithTieredPricingPriceModelType
            >(),
            new ApiEnumConverter<string, NewFloatingScalableMatrixWithUnitPricingPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingScalableMatrixWithUnitPricingPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingThresholdTotalAmountPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingThresholdTotalAmountPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingTieredPackagePriceCadence>(),
            new ApiEnumConverter<string, NewFloatingTieredPackagePriceModelType>(),
            new ApiEnumConverter<string, NewFloatingTieredPackageWithMinimumPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingTieredPackageWithMinimumPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingTieredPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingTieredPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingTieredWithMinimumPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingTieredWithMinimumPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingTieredWithProrationPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingTieredWithProrationPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingUnitPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingUnitPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingUnitWithPercentPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingUnitWithPercentPriceModelType>(),
            new ApiEnumConverter<string, NewFloatingUnitWithProrationPriceCadence>(),
            new ApiEnumConverter<string, NewFloatingUnitWithProrationPriceModelType>(),
            new ApiEnumConverter<string, NewMaximumAdjustmentType>(),
            new ApiEnumConverter<bool, NewMaximumAppliesToAll>(),
            new ApiEnumConverter<string, NewMaximumFilterField>(),
            new ApiEnumConverter<string, NewMaximumFilterOperator>(),
            new ApiEnumConverter<string, NewMaximumPriceType>(),
            new ApiEnumConverter<string, NewMinimumAdjustmentType>(),
            new ApiEnumConverter<bool, NewMinimumAppliesToAll>(),
            new ApiEnumConverter<string, NewMinimumFilterField>(),
            new ApiEnumConverter<string, NewMinimumFilterOperator>(),
            new ApiEnumConverter<string, NewMinimumPriceType>(),
            new ApiEnumConverter<string, NewPercentageDiscountAdjustmentType>(),
            new ApiEnumConverter<bool, NewPercentageDiscountAppliesToAll>(),
            new ApiEnumConverter<string, NewPercentageDiscountFilterField>(),
            new ApiEnumConverter<string, NewPercentageDiscountFilterOperator>(),
            new ApiEnumConverter<string, NewPercentageDiscountPriceType>(),
            new ApiEnumConverter<string, NewPlanBulkPriceCadence>(),
            new ApiEnumConverter<string, NewPlanBulkPriceModelType>(),
            new ApiEnumConverter<string, NewPlanBulkWithProrationPriceCadence>(),
            new ApiEnumConverter<string, NewPlanBulkWithProrationPriceModelType>(),
            new ApiEnumConverter<string, NewPlanCumulativeGroupedBulkPriceCadence>(),
            new ApiEnumConverter<string, NewPlanCumulativeGroupedBulkPriceModelType>(),
            new ApiEnumConverter<string, NewPlanGroupedAllocationPriceCadence>(),
            new ApiEnumConverter<string, NewPlanGroupedAllocationPriceModelType>(),
            new ApiEnumConverter<string, NewPlanGroupedTieredPackagePriceCadence>(),
            new ApiEnumConverter<string, NewPlanGroupedTieredPackagePriceModelType>(),
            new ApiEnumConverter<string, NewPlanGroupedTieredPriceCadence>(),
            new ApiEnumConverter<string, NewPlanGroupedTieredPriceModelType>(),
            new ApiEnumConverter<string, NewPlanGroupedWithMeteredMinimumPriceCadence>(),
            new ApiEnumConverter<string, NewPlanGroupedWithMeteredMinimumPriceModelType>(),
            new ApiEnumConverter<string, NewPlanGroupedWithProratedMinimumPriceCadence>(),
            new ApiEnumConverter<string, NewPlanGroupedWithProratedMinimumPriceModelType>(),
            new ApiEnumConverter<string, NewPlanMatrixPriceCadence>(),
            new ApiEnumConverter<string, NewPlanMatrixPriceModelType>(),
            new ApiEnumConverter<string, NewPlanMatrixWithAllocationPriceCadence>(),
            new ApiEnumConverter<string, NewPlanMatrixWithAllocationPriceModelType>(),
            new ApiEnumConverter<string, NewPlanMatrixWithDisplayNamePriceCadence>(),
            new ApiEnumConverter<string, NewPlanMatrixWithDisplayNamePriceModelType>(),
            new ApiEnumConverter<string, NewPlanMaxGroupTieredPackagePriceCadence>(),
            new ApiEnumConverter<string, NewPlanMaxGroupTieredPackagePriceModelType>(),
            new ApiEnumConverter<string, NewPlanMinimumCompositePriceCadence>(),
            new ApiEnumConverter<string, NewPlanMinimumCompositePriceModelType>(),
            new ApiEnumConverter<string, NewPlanPackagePriceCadence>(),
            new ApiEnumConverter<string, NewPlanPackagePriceModelType>(),
            new ApiEnumConverter<string, NewPlanPackageWithAllocationPriceCadence>(),
            new ApiEnumConverter<string, NewPlanPackageWithAllocationPriceModelType>(),
            new ApiEnumConverter<string, NewPlanScalableMatrixWithTieredPricingPriceCadence>(),
            new ApiEnumConverter<string, NewPlanScalableMatrixWithTieredPricingPriceModelType>(),
            new ApiEnumConverter<string, NewPlanScalableMatrixWithUnitPricingPriceCadence>(),
            new ApiEnumConverter<string, NewPlanScalableMatrixWithUnitPricingPriceModelType>(),
            new ApiEnumConverter<string, NewPlanThresholdTotalAmountPriceCadence>(),
            new ApiEnumConverter<string, NewPlanThresholdTotalAmountPriceModelType>(),
            new ApiEnumConverter<string, NewPlanTieredPackagePriceCadence>(),
            new ApiEnumConverter<string, NewPlanTieredPackagePriceModelType>(),
            new ApiEnumConverter<string, NewPlanTieredPackageWithMinimumPriceCadence>(),
            new ApiEnumConverter<string, NewPlanTieredPackageWithMinimumPriceModelType>(),
            new ApiEnumConverter<string, NewPlanTieredPriceCadence>(),
            new ApiEnumConverter<string, NewPlanTieredPriceModelType>(),
            new ApiEnumConverter<string, NewPlanTieredWithMinimumPriceCadence>(),
            new ApiEnumConverter<string, NewPlanTieredWithMinimumPriceModelType>(),
            new ApiEnumConverter<string, NewPlanUnitPriceCadence>(),
            new ApiEnumConverter<string, NewPlanUnitPriceModelType>(),
            new ApiEnumConverter<string, NewPlanUnitWithPercentPriceCadence>(),
            new ApiEnumConverter<string, NewPlanUnitWithPercentPriceModelType>(),
            new ApiEnumConverter<string, NewPlanUnitWithProrationPriceCadence>(),
            new ApiEnumConverter<string, NewPlanUnitWithProrationPriceModelType>(),
            new ApiEnumConverter<string, NewUsageDiscountAdjustmentType>(),
            new ApiEnumConverter<bool, NewUsageDiscountAppliesToAll>(),
            new ApiEnumConverter<string, NewUsageDiscountFilterField>(),
            new ApiEnumConverter<string, NewUsageDiscountFilterOperator>(),
            new ApiEnumConverter<string, NewUsageDiscountPriceType>(),
            new ApiEnumConverter<string, OtherSubLineItemType>(),
            new ApiEnumConverter<string, PercentageDiscountDiscountType>(),
            new ApiEnumConverter<string, PercentageDiscountFilterField>(),
            new ApiEnumConverter<string, PercentageDiscountFilterOperator>(),
            new ApiEnumConverter<string, PercentageDiscountIntervalDiscountType>(),
            new ApiEnumConverter<string, PercentageDiscountIntervalFilterField>(),
            new ApiEnumConverter<string, PercentageDiscountIntervalFilterOperator>(),
            new ApiEnumConverter<string, PlanPhaseAmountDiscountAdjustmentAdjustmentType>(),
            new ApiEnumConverter<string, PlanPhaseAmountDiscountAdjustmentFilterField>(),
            new ApiEnumConverter<string, PlanPhaseAmountDiscountAdjustmentFilterOperator>(),
            new ApiEnumConverter<string, PlanPhaseMaximumAdjustmentAdjustmentType>(),
            new ApiEnumConverter<string, PlanPhaseMaximumAdjustmentFilterField>(),
            new ApiEnumConverter<string, PlanPhaseMaximumAdjustmentFilterOperator>(),
            new ApiEnumConverter<string, PlanPhaseMinimumAdjustmentAdjustmentType>(),
            new ApiEnumConverter<string, PlanPhaseMinimumAdjustmentFilterField>(),
            new ApiEnumConverter<string, PlanPhaseMinimumAdjustmentFilterOperator>(),
            new ApiEnumConverter<string, PlanPhasePercentageDiscountAdjustmentAdjustmentType>(),
            new ApiEnumConverter<string, PlanPhasePercentageDiscountAdjustmentFilterField>(),
            new ApiEnumConverter<string, PlanPhasePercentageDiscountAdjustmentFilterOperator>(),
            new ApiEnumConverter<string, PlanPhaseUsageDiscountAdjustmentAdjustmentType>(),
            new ApiEnumConverter<string, PlanPhaseUsageDiscountAdjustmentFilterField>(),
            new ApiEnumConverter<string, PlanPhaseUsageDiscountAdjustmentFilterOperator>(),
            new ApiEnumConverter<string, BillingMode>(),
            new ApiEnumConverter<string, UnitCadence>(),
            new ApiEnumConverter<string, CompositePriceFilterField>(),
            new ApiEnumConverter<string, CompositePriceFilterOperator>(),
            new ApiEnumConverter<string, UnitPriceType>(),
            new ApiEnumConverter<string, TieredBillingMode>(),
            new ApiEnumConverter<string, TieredCadence>(),
            new ApiEnumConverter<string, TieredCompositePriceFilterField>(),
            new ApiEnumConverter<string, TieredCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, TieredPriceType>(),
            new ApiEnumConverter<string, BulkBillingMode>(),
            new ApiEnumConverter<string, BulkCadence>(),
            new ApiEnumConverter<string, BulkCompositePriceFilterField>(),
            new ApiEnumConverter<string, BulkCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, BulkPriceType>(),
            new ApiEnumConverter<string, BulkWithFiltersBillingMode>(),
            new ApiEnumConverter<string, BulkWithFiltersCadence>(),
            new ApiEnumConverter<string, BulkWithFiltersCompositePriceFilterField>(),
            new ApiEnumConverter<string, BulkWithFiltersCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, BulkWithFiltersPriceType>(),
            new ApiEnumConverter<string, PackageBillingMode>(),
            new ApiEnumConverter<string, PackageCadence>(),
            new ApiEnumConverter<string, PackageCompositePriceFilterField>(),
            new ApiEnumConverter<string, PackageCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, PackagePriceType>(),
            new ApiEnumConverter<string, MatrixBillingMode>(),
            new ApiEnumConverter<string, MatrixCadence>(),
            new ApiEnumConverter<string, MatrixCompositePriceFilterField>(),
            new ApiEnumConverter<string, MatrixCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, MatrixPriceType>(),
            new ApiEnumConverter<string, ThresholdTotalAmountBillingMode>(),
            new ApiEnumConverter<string, ThresholdTotalAmountCadence>(),
            new ApiEnumConverter<string, ThresholdTotalAmountCompositePriceFilterField>(),
            new ApiEnumConverter<string, ThresholdTotalAmountCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, ThresholdTotalAmountPriceType>(),
            new ApiEnumConverter<string, TieredPackageBillingMode>(),
            new ApiEnumConverter<string, TieredPackageCadence>(),
            new ApiEnumConverter<string, TieredPackageCompositePriceFilterField>(),
            new ApiEnumConverter<string, TieredPackageCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, TieredPackagePriceType>(),
            new ApiEnumConverter<string, TieredWithMinimumBillingMode>(),
            new ApiEnumConverter<string, TieredWithMinimumCadence>(),
            new ApiEnumConverter<string, TieredWithMinimumCompositePriceFilterField>(),
            new ApiEnumConverter<string, TieredWithMinimumCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, TieredWithMinimumPriceType>(),
            new ApiEnumConverter<string, GroupedTieredBillingMode>(),
            new ApiEnumConverter<string, GroupedTieredCadence>(),
            new ApiEnumConverter<string, GroupedTieredCompositePriceFilterField>(),
            new ApiEnumConverter<string, GroupedTieredCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, GroupedTieredPriceType>(),
            new ApiEnumConverter<string, GroupedTieredMatrixBillingMode>(),
            new ApiEnumConverter<string, GroupedTieredMatrixCadence>(),
            new ApiEnumConverter<string, GroupedTieredMatrixCompositePriceFilterField>(),
            new ApiEnumConverter<string, GroupedTieredMatrixCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, GroupedTieredMatrixPriceType>(),
            new ApiEnumConverter<string, TieredPackageWithMinimumBillingMode>(),
            new ApiEnumConverter<string, TieredPackageWithMinimumCadence>(),
            new ApiEnumConverter<string, TieredPackageWithMinimumCompositePriceFilterField>(),
            new ApiEnumConverter<string, TieredPackageWithMinimumCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, TieredPackageWithMinimumPriceType>(),
            new ApiEnumConverter<string, PackageWithAllocationBillingMode>(),
            new ApiEnumConverter<string, PackageWithAllocationCadence>(),
            new ApiEnumConverter<string, PackageWithAllocationCompositePriceFilterField>(),
            new ApiEnumConverter<string, PackageWithAllocationCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, PackageWithAllocationPriceType>(),
            new ApiEnumConverter<string, UnitWithPercentBillingMode>(),
            new ApiEnumConverter<string, UnitWithPercentCadence>(),
            new ApiEnumConverter<string, UnitWithPercentCompositePriceFilterField>(),
            new ApiEnumConverter<string, UnitWithPercentCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, UnitWithPercentPriceType>(),
            new ApiEnumConverter<string, MatrixWithAllocationBillingMode>(),
            new ApiEnumConverter<string, MatrixWithAllocationCadence>(),
            new ApiEnumConverter<string, MatrixWithAllocationCompositePriceFilterField>(),
            new ApiEnumConverter<string, MatrixWithAllocationCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, MatrixWithAllocationPriceType>(),
            new ApiEnumConverter<string, TieredMatrixWithAllocationBillingMode>(),
            new ApiEnumConverter<string, TieredMatrixWithAllocationCadence>(),
            new ApiEnumConverter<string, TieredMatrixWithAllocationCompositePriceFilterField>(),
            new ApiEnumConverter<string, TieredMatrixWithAllocationCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, TieredMatrixWithAllocationPriceType>(),
            new ApiEnumConverter<string, MatrixWithThresholdDiscountsBillingMode>(),
            new ApiEnumConverter<string, MatrixWithThresholdDiscountsCadence>(),
            new ApiEnumConverter<string, MatrixWithThresholdDiscountsCompositePriceFilterField>(),
            new ApiEnumConverter<
                string,
                MatrixWithThresholdDiscountsCompositePriceFilterOperator
            >(),
            new ApiEnumConverter<string, MatrixWithThresholdDiscountsPriceType>(),
            new ApiEnumConverter<string, TieredWithProrationBillingMode>(),
            new ApiEnumConverter<string, TieredWithProrationCadence>(),
            new ApiEnumConverter<string, TieredWithProrationCompositePriceFilterField>(),
            new ApiEnumConverter<string, TieredWithProrationCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, TieredWithProrationPriceType>(),
            new ApiEnumConverter<string, UnitWithProrationBillingMode>(),
            new ApiEnumConverter<string, UnitWithProrationCadence>(),
            new ApiEnumConverter<string, UnitWithProrationCompositePriceFilterField>(),
            new ApiEnumConverter<string, UnitWithProrationCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, UnitWithProrationPriceType>(),
            new ApiEnumConverter<string, GroupedAllocationBillingMode>(),
            new ApiEnumConverter<string, GroupedAllocationCadence>(),
            new ApiEnumConverter<string, GroupedAllocationCompositePriceFilterField>(),
            new ApiEnumConverter<string, GroupedAllocationCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, GroupedAllocationPriceType>(),
            new ApiEnumConverter<string, BulkWithProrationBillingMode>(),
            new ApiEnumConverter<string, BulkWithProrationCadence>(),
            new ApiEnumConverter<string, BulkWithProrationCompositePriceFilterField>(),
            new ApiEnumConverter<string, BulkWithProrationCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, BulkWithProrationPriceType>(),
            new ApiEnumConverter<string, GroupedWithProratedMinimumBillingMode>(),
            new ApiEnumConverter<string, GroupedWithProratedMinimumCadence>(),
            new ApiEnumConverter<string, GroupedWithProratedMinimumCompositePriceFilterField>(),
            new ApiEnumConverter<string, GroupedWithProratedMinimumCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, GroupedWithProratedMinimumPriceType>(),
            new ApiEnumConverter<string, GroupedWithMeteredMinimumBillingMode>(),
            new ApiEnumConverter<string, GroupedWithMeteredMinimumCadence>(),
            new ApiEnumConverter<string, GroupedWithMeteredMinimumCompositePriceFilterField>(),
            new ApiEnumConverter<string, GroupedWithMeteredMinimumCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, GroupedWithMeteredMinimumPriceType>(),
            new ApiEnumConverter<string, GroupedWithMinMaxThresholdsBillingMode>(),
            new ApiEnumConverter<string, GroupedWithMinMaxThresholdsCadence>(),
            new ApiEnumConverter<string, GroupedWithMinMaxThresholdsCompositePriceFilterField>(),
            new ApiEnumConverter<string, GroupedWithMinMaxThresholdsCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, GroupedWithMinMaxThresholdsPriceType>(),
            new ApiEnumConverter<string, MatrixWithDisplayNameBillingMode>(),
            new ApiEnumConverter<string, MatrixWithDisplayNameCadence>(),
            new ApiEnumConverter<string, MatrixWithDisplayNameCompositePriceFilterField>(),
            new ApiEnumConverter<string, MatrixWithDisplayNameCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, MatrixWithDisplayNamePriceType>(),
            new ApiEnumConverter<string, GroupedTieredPackageBillingMode>(),
            new ApiEnumConverter<string, GroupedTieredPackageCadence>(),
            new ApiEnumConverter<string, GroupedTieredPackageCompositePriceFilterField>(),
            new ApiEnumConverter<string, GroupedTieredPackageCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, GroupedTieredPackagePriceType>(),
            new ApiEnumConverter<string, MaxGroupTieredPackageBillingMode>(),
            new ApiEnumConverter<string, MaxGroupTieredPackageCadence>(),
            new ApiEnumConverter<string, MaxGroupTieredPackageCompositePriceFilterField>(),
            new ApiEnumConverter<string, MaxGroupTieredPackageCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, MaxGroupTieredPackagePriceType>(),
            new ApiEnumConverter<string, ScalableMatrixWithUnitPricingBillingMode>(),
            new ApiEnumConverter<string, ScalableMatrixWithUnitPricingCadence>(),
            new ApiEnumConverter<string, ScalableMatrixWithUnitPricingCompositePriceFilterField>(),
            new ApiEnumConverter<
                string,
                ScalableMatrixWithUnitPricingCompositePriceFilterOperator
            >(),
            new ApiEnumConverter<string, ScalableMatrixWithUnitPricingPriceType>(),
            new ApiEnumConverter<string, ScalableMatrixWithTieredPricingBillingMode>(),
            new ApiEnumConverter<string, ScalableMatrixWithTieredPricingCadence>(),
            new ApiEnumConverter<
                string,
                ScalableMatrixWithTieredPricingCompositePriceFilterField
            >(),
            new ApiEnumConverter<
                string,
                ScalableMatrixWithTieredPricingCompositePriceFilterOperator
            >(),
            new ApiEnumConverter<string, ScalableMatrixWithTieredPricingPriceType>(),
            new ApiEnumConverter<string, CumulativeGroupedBulkBillingMode>(),
            new ApiEnumConverter<string, CumulativeGroupedBulkCadence>(),
            new ApiEnumConverter<string, CumulativeGroupedBulkCompositePriceFilterField>(),
            new ApiEnumConverter<string, CumulativeGroupedBulkCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, CumulativeGroupedBulkPriceType>(),
            new ApiEnumConverter<string, CumulativeGroupedAllocationBillingMode>(),
            new ApiEnumConverter<string, CumulativeGroupedAllocationCadence>(),
            new ApiEnumConverter<string, CumulativeGroupedAllocationCompositePriceFilterField>(),
            new ApiEnumConverter<string, CumulativeGroupedAllocationCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, CumulativeGroupedAllocationPriceType>(),
            new ApiEnumConverter<string, DailyCreditAllowanceBillingMode>(),
            new ApiEnumConverter<string, DailyCreditAllowanceCadence>(),
            new ApiEnumConverter<string, DailyCreditAllowanceCompositePriceFilterField>(),
            new ApiEnumConverter<string, DailyCreditAllowanceCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, DailyCreditAllowancePriceType>(),
            new ApiEnumConverter<string, MeteredAllowanceBillingMode>(),
            new ApiEnumConverter<string, MeteredAllowanceCadence>(),
            new ApiEnumConverter<string, MeteredAllowanceCompositePriceFilterField>(),
            new ApiEnumConverter<string, MeteredAllowanceCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, MeteredAllowancePriceType>(),
            new ApiEnumConverter<string, MinimumCompositeBillingMode>(),
            new ApiEnumConverter<string, MinimumCompositeCadence>(),
            new ApiEnumConverter<string, MinimumCompositeCompositePriceFilterField>(),
            new ApiEnumConverter<string, MinimumCompositeCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, MinimumCompositePriceType>(),
            new ApiEnumConverter<string, PercentBillingMode>(),
            new ApiEnumConverter<string, PercentCadence>(),
            new ApiEnumConverter<string, PercentCompositePriceFilterField>(),
            new ApiEnumConverter<string, PercentCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, PercentPriceType>(),
            new ApiEnumConverter<string, EventOutputBillingMode>(),
            new ApiEnumConverter<string, EventOutputCadence>(),
            new ApiEnumConverter<string, EventOutputCompositePriceFilterField>(),
            new ApiEnumConverter<string, EventOutputCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, EventOutputPriceType>(),
            new ApiEnumConverter<string, UnitWithMultiplierBillingMode>(),
            new ApiEnumConverter<string, UnitWithMultiplierCadence>(),
            new ApiEnumConverter<string, UnitWithMultiplierCompositePriceFilterField>(),
            new ApiEnumConverter<string, UnitWithMultiplierCompositePriceFilterOperator>(),
            new ApiEnumConverter<string, UnitWithMultiplierPriceType>(),
            new ApiEnumConverter<string, TaxReason>(),
            new ApiEnumConverter<string, TierSubLineItemType>(),
            new ApiEnumConverter<string, ConversionRateType>(),
            new ApiEnumConverter<string, TrialDiscountDiscountType>(),
            new ApiEnumConverter<string, TrialDiscountFilterField>(),
            new ApiEnumConverter<string, TrialDiscountFilterOperator>(),
            new ApiEnumConverter<string, SharedUnitConversionRateConfigConversionRateType>(),
            new ApiEnumConverter<string, UsageDiscountDiscountType>(),
            new ApiEnumConverter<string, UsageDiscountFilterField>(),
            new ApiEnumConverter<string, UsageDiscountFilterOperator>(),
            new ApiEnumConverter<string, UsageDiscountIntervalDiscountType>(),
            new ApiEnumConverter<string, UsageDiscountIntervalFilterField>(),
            new ApiEnumConverter<string, UsageDiscountIntervalFilterOperator>(),
            new ApiEnumConverter<string, Webhooks::Status>(),
            new ApiEnumConverter<string, Webhooks::PayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::Type>(),
            new ApiEnumConverter<string, Webhooks::BackfillRevertedWebhookEventBackfillStatus>(),
            new ApiEnumConverter<string, Webhooks::BackfillRevertedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::BackfillRevertedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::BillableMetricEditedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::PreviousAttributesStatus>(),
            new ApiEnumConverter<string, Webhooks::BillableMetricEditedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::RecordType>(),
            new ApiEnumConverter<string, Webhooks::CreditBlockSource>(),
            new ApiEnumConverter<string, Webhooks::Field>(),
            new ApiEnumConverter<string, Webhooks::Operator>(),
            new ApiEnumConverter<string, Webhooks::BlockStatus>(),
            new ApiEnumConverter<string, Webhooks::CreditAllocationFilterField>(),
            new ApiEnumConverter<string, Webhooks::CreditAllocationFilterOperator>(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditBlockAccountingSyncFailedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditBlockAccountingSyncFailedWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditBlockAccountingSyncSucceededWebhookEventBlockStatus
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditBlockAccountingSyncSucceededWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditNoteAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditNoteAccountingSyncFailedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditNoteAccountingSyncFailedWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditNoteAccountingSyncSucceededWebhookEventType
            >(),
            new ApiEnumConverter<string, Webhooks::CreditNoteIssuedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::CreditNoteIssuedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::CreditNoteMarkedAsVoidWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::CreditNoteMarkedAsVoidWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerAccountingSyncFailedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::CustomerAccountingSyncFailedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerAccountingSyncSucceededWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerAccountingSyncSucceededWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerBalanceTransactionCreatedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::Action>(),
            new ApiEnumConverter<string, Webhooks::BalanceTransactionType>(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerBalanceTransactionCreatedWebhookEventType
            >(),
            new ApiEnumConverter<string, Webhooks::CustomerCreatedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::CustomerCreatedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditBalanceDepletedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::AlertConfigurationType>(),
            new ApiEnumConverter<string, Webhooks::PriceFilterField>(),
            new ApiEnumConverter<string, Webhooks::PriceFilterOperator>(),
            new ApiEnumConverter<string, Webhooks::CustomerCreditBalanceDepletedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditBalanceDroppedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterField
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditBalanceDroppedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >(),
            new ApiEnumConverter<string, Webhooks::CustomerCreditBalanceDroppedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditBalanceRecoveredWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterField
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditBalanceRecoveredWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditBalanceRecoveredWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditLedgerIncrementedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditBlockSource
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterField
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockStatus
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterField
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditLedgerIncrementedWebhookEventPropertiesBlockCreditAllocationFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::CustomerCreditLedgerIncrementedWebhookEventType
            >(),
            new ApiEnumConverter<string, Webhooks::CustomerEditedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::CustomerEditedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::DataExportsTransferErrorWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::DataExportsTransferErrorWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::DataExportsTransferSuccessWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::DataExportsTransferSuccessWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::EventUnmatchedEventWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::EventUnmatchedEventWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::IngestionUnmatchedCustomerIdsWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceAccountingSyncFailedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::InvoiceAccountingSyncFailedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceAccountingSyncSucceededWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceAccountingSyncSucceededWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::ActionType>(),
            new ApiEnumConverter<string, Webhooks::Outcome>(),
            new ApiEnumConverter<string, Webhooks::RetryPaymentActionType>(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceAutomationScheduleStepExecutedWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceCostDataExportedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::InvoiceCostDataExportedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceDunningScheduleCreatedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::InvoiceDunningScheduleCreatedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceDunningScheduleEndedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::InvoiceDunningScheduleEndedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceDunningScheduleResetWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::InvoiceDunningScheduleResetWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceDunningScheduleStepExecutedWebhookEventType
            >(),
            new ApiEnumConverter<string, Webhooks::InvoiceEditedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::TieredPercentageDiscountFilterField>(),
            new ApiEnumConverter<string, Webhooks::TieredPercentageDiscountFilterOperator>(),
            new ApiEnumConverter<string, Webhooks::InvoiceEditedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::InvoiceIssueFailedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::InvoiceIssueFailedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::InvoiceIssuedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::InvoiceIssuedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::CustomerBalanceTransactionAction>(),
            new ApiEnumConverter<string, Webhooks::CustomerBalanceTransactionType>(),
            new ApiEnumConverter<string, Webhooks::InvoiceSource>(),
            new ApiEnumConverter<string, Webhooks::PaymentProvider>(),
            new ApiEnumConverter<string, Webhooks::InvoiceIssuedSummaryWebhookEventInvoiceStatus>(),
            new ApiEnumConverter<string, Webhooks::InvoiceIssuedSummaryWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::InvoiceIssuedSummaryWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::InvoiceManuallyMarkedAsPaidWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::InvoiceManuallyMarkedAsVoidWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::InvoicePaymentFailedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::InvoicePaymentFailedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoicePaymentProcessingWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::InvoicePaymentProcessingWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoicePaymentSucceededWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::InvoicePaymentSucceededWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::InvoiceSyncFailedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::InvoiceSyncFailedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::InvoiceSyncSucceededWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::InvoiceSyncSucceededWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::InvoiceUndoMarkAsPaidWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::InvoiceUndoMarkAsPaidWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceDueDateRecalculationCanceledWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceDueDateRecalculationCompletedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceDueDateRecalculationCompletedWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::InvoiceDueDateRecalculationStartedWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::MetricEventsDroppedByWatermarkWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::MetricEventsDroppedByWatermarkWebhookEventType
            >(),
            new ApiEnumConverter<string, Webhooks::PaymentMethodCreatedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::PaymentMethodType>(),
            new ApiEnumConverter<string, Webhooks::PaymentMethodCreatedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::PaymentMethodDeletedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<
                string,
                Webhooks::PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType
            >(),
            new ApiEnumConverter<string, Webhooks::PaymentMethodDeletedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::PlanCreatedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::PlanCreatedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::PlanDefaultVersionSetWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::PlanDefaultVersionSetWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::PlanEditedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<
                string,
                Webhooks::PlanEditedWebhookEventPropertiesPreviousAttributesStatus
            >(),
            new ApiEnumConverter<string, Webhooks::PlanEditedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::PlanVersionCreatedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::PlanVersionCreatedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::PriceEditedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::PriceEditedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::ResourceEventTestWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::ResourceEventTestWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SalesOrderAccountingSyncFailedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SalesOrderAccountingSyncFailedWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SalesOrderAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SalesOrderAccountingSyncSucceededWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SalesOrderAccountingSyncSucceededWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionAccountingSyncFailedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionAccountingSyncFailedWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionAccountingSyncSucceededWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionAccountingSyncSucceededWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionAlertDisabledWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterField
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionAlertDisabledWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >(),
            new ApiEnumConverter<string, Webhooks::Reason>(),
            new ApiEnumConverter<string, Webhooks::SubscriptionStatus>(),
            new ApiEnumConverter<string, Webhooks::SubscriptionAlertDisabledWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionCancellationScheduledWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionCancellationScheduledWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionCancellationUnscheduledWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionCancellationUnscheduledWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionCostExceededWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >(),
            new ApiEnumConverter<string, Webhooks::SubscriptionCostExceededWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::SubscriptionCreatedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::SubscriptionCreatedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::SubscriptionEditedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::SubscriptionEditedWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::SubscriptionEndedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::SubscriptionEndedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionFixedFeeQuantityUpdatedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionFixedFeeQuantityUpdatedWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionGroupedCostExceededWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionGroupedCostExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionGroupedCostExceededWebhookEventSubscriptionStatus
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionGroupedCostExceededWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionInvoicingThresholdExceededWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionLicenseAllocationResetWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionLicenseAllocationResetWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionLicenseBalanceThresholdReachedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterField
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionLicenseBalanceThresholdReachedWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionLicenseBalanceThresholdReachedWebhookEventSubscriptionStatus
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionLicenseBalanceThresholdReachedWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionPlanChangeScheduledWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionPlanChangeScheduledWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionPlanChangedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::SubscriptionPlanChangedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionPlanVersionChangeScheduledWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionPlanVersionChangeScheduledWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionPlanVersionChangedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionPlanVersionChangedWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionSpendExceededWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionSpendExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >(),
            new ApiEnumConverter<string, Webhooks::SubscriptionSpendExceededWebhookEventType>(),
            new ApiEnumConverter<string, Webhooks::SubscriptionStartedWebhookEventPayloadStyle>(),
            new ApiEnumConverter<string, Webhooks::SubscriptionStartedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionTrialEndedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::SubscriptionTrialEndedWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionUsageExceededWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionUsageExceededWebhookEventPropertiesAlertConfigurationType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionUsageExceededWebhookEventPropertiesAlertConfigurationPriceFilterField
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::SubscriptionUsageExceededWebhookEventPropertiesAlertConfigurationPriceFilterOperator
            >(),
            new ApiEnumConverter<string, Webhooks::SubscriptionUsageExceededWebhookEventType>(),
            new ApiEnumConverter<
                string,
                Webhooks::TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::TransactionAccountingSyncFailedWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<string, Webhooks::TransactionPaymentProvider>(),
            new ApiEnumConverter<
                string,
                Webhooks::TransactionAccountingSyncFailedWebhookEventType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::TransactionAccountingSyncSucceededWebhookEventPayloadStyle
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider
            >(),
            new ApiEnumConverter<
                string,
                Webhooks::TransactionAccountingSyncSucceededWebhookEventType
            >(),
            new ApiEnumConverter<string, CreditNotes::Reason>(),
            new ApiEnumConverter<
                string,
                BillingEntities::BillingEntityPaymentGatewayConnectionPaymentProviderType
            >(),
            new ApiEnumConverter<string, BillingEntities::BillingEntityStatus>(),
            new ApiEnumConverter<string, BillingEntities::PaymentProviderType>(),
            new ApiEnumConverter<string, BillingEntities::Status>(),
            new ApiEnumConverter<
                string,
                BillingEntities::BillingEntityUpdateByExternalIDParamsPaymentGatewayConnectionPaymentProviderType
            >(),
            new ApiEnumConverter<string, PaymentGatewayConnectionProviderType>(),
            new ApiEnumConverter<string, ProviderType>(),
            new ApiEnumConverter<string, Customers::AccountingProviderConfigProviderType>(),
            new ApiEnumConverter<string, Customers::CustomerPaymentProvider>(),
            new ApiEnumConverter<string, Customers::AccountingProviderProviderType>(),
            new ApiEnumConverter<string, Customers::PaymentMethodType>(),
            new ApiEnumConverter<
                string,
                Customers::CustomerInvoicingProviderConfigurationInvoicingProviderProviderType
            >(),
            new ApiEnumConverter<
                string,
                Customers::CustomerPaymentConfigurationPaymentProviderProviderType
            >(),
            new ApiEnumConverter<string, Customers::TaxProvider>(),
            new ApiEnumConverter<string, Customers::NewSphereConfigurationTaxProvider>(),
            new ApiEnumConverter<string, Customers::NewTaxJarConfigurationTaxProvider>(),
            new ApiEnumConverter<string, Customers::ProviderType>(),
            new ApiEnumConverter<string, Customers::PaymentProviderProviderType>(),
            new ApiEnumConverter<string, Customers::CustomerCreateParamsPaymentProvider>(),
            new ApiEnumConverter<
                string,
                Customers::CustomerUpdateParamsInvoicingProviderConfigurationInvoicingProviderProviderType
            >(),
            new ApiEnumConverter<
                string,
                Customers::CustomerUpdateParamsPaymentConfigurationPaymentProviderProviderType
            >(),
            new ApiEnumConverter<string, Customers::CustomerUpdateParamsPaymentProvider>(),
            new ApiEnumConverter<
                string,
                Customers::CustomerUpdateByExternalIDParamsInvoicingProviderConfigurationInvoicingProviderProviderType
            >(),
            new ApiEnumConverter<
                string,
                Customers::CustomerUpdateByExternalIDParamsPaymentConfigurationPaymentProviderProviderType
            >(),
            new ApiEnumConverter<
                string,
                Customers::CustomerUpdateByExternalIDParamsPaymentProvider
            >(),
            new ApiEnumConverter<string, ViewMode>(),
            new ApiEnumConverter<string, CostListByExternalIDParamsViewMode>(),
            new ApiEnumConverter<string, Credits::CreditBlockSource>(),
            new ApiEnumConverter<string, Credits::Field>(),
            new ApiEnumConverter<string, Credits::Operator>(),
            new ApiEnumConverter<string, Credits::Status>(),
            new ApiEnumConverter<string, Credits::CreditAllocationFilterField>(),
            new ApiEnumConverter<string, Credits::CreditAllocationFilterOperator>(),
            new ApiEnumConverter<
                string,
                Credits::CreditListByExternalIDResponseCreditBlockSource
            >(),
            new ApiEnumConverter<string, Credits::CreditListByExternalIDResponseFilterField>(),
            new ApiEnumConverter<string, Credits::CreditListByExternalIDResponseFilterOperator>(),
            new ApiEnumConverter<string, Credits::CreditListByExternalIDResponseStatus>(),
            new ApiEnumConverter<
                string,
                Credits::CreditListByExternalIDResponseCreditAllocationFilterField
            >(),
            new ApiEnumConverter<
                string,
                Credits::CreditListByExternalIDResponseCreditAllocationFilterOperator
            >(),
            new ApiEnumConverter<string, Ledger::AffectedBlockFilterField>(),
            new ApiEnumConverter<string, Ledger::AffectedBlockFilterOperator>(),
            new ApiEnumConverter<string, Ledger::Type>(),
            new ApiEnumConverter<string, Ledger::LedgerEntryApiKeyActorType>(),
            new ApiEnumConverter<string, Ledger::AmendmentLedgerEntryEntryStatus>(),
            new ApiEnumConverter<string, Ledger::AmendmentLedgerEntryEntryType>(),
            new ApiEnumConverter<
                string,
                Ledger::CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType
            >(),
            new ApiEnumConverter<
                string,
                Ledger::CreditBlockExpiryLedgerEntryActorLedgerEntryApiKeyActorType
            >(),
            new ApiEnumConverter<string, Ledger::CreditBlockExpiryLedgerEntryEntryStatus>(),
            new ApiEnumConverter<string, Ledger::CreditBlockExpiryLedgerEntryEntryType>(),
            new ApiEnumConverter<
                string,
                Ledger::DecrementLedgerEntryActorLedgerEntryUserActorType
            >(),
            new ApiEnumConverter<
                string,
                Ledger::DecrementLedgerEntryActorLedgerEntryApiKeyActorType
            >(),
            new ApiEnumConverter<string, Ledger::DecrementLedgerEntryEntryStatus>(),
            new ApiEnumConverter<string, Ledger::DecrementLedgerEntryEntryType>(),
            new ApiEnumConverter<
                string,
                Ledger::ExpirationChangeLedgerEntryActorLedgerEntryUserActorType
            >(),
            new ApiEnumConverter<
                string,
                Ledger::ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorType
            >(),
            new ApiEnumConverter<string, Ledger::ExpirationChangeLedgerEntryEntryStatus>(),
            new ApiEnumConverter<string, Ledger::ExpirationChangeLedgerEntryEntryType>(),
            new ApiEnumConverter<
                string,
                Ledger::IncrementLedgerEntryActorLedgerEntryUserActorType
            >(),
            new ApiEnumConverter<
                string,
                Ledger::IncrementLedgerEntryActorLedgerEntryApiKeyActorType
            >(),
            new ApiEnumConverter<string, Ledger::IncrementLedgerEntryEntryStatus>(),
            new ApiEnumConverter<string, Ledger::IncrementLedgerEntryEntryType>(),
            new ApiEnumConverter<
                string,
                Ledger::VoidInitiatedLedgerEntryActorLedgerEntryUserActorType
            >(),
            new ApiEnumConverter<
                string,
                Ledger::VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType
            >(),
            new ApiEnumConverter<string, Ledger::VoidInitiatedLedgerEntryEntryStatus>(),
            new ApiEnumConverter<string, Ledger::VoidInitiatedLedgerEntryEntryType>(),
            new ApiEnumConverter<string, Ledger::VoidLedgerEntryActorLedgerEntryUserActorType>(),
            new ApiEnumConverter<string, Ledger::VoidLedgerEntryActorLedgerEntryApiKeyActorType>(),
            new ApiEnumConverter<string, Ledger::VoidLedgerEntryEntryStatus>(),
            new ApiEnumConverter<string, Ledger::VoidLedgerEntryEntryType>(),
            new ApiEnumConverter<string, Ledger::EntryStatus>(),
            new ApiEnumConverter<string, Ledger::EntryType>(),
            new ApiEnumConverter<string, Ledger::Field>(),
            new ApiEnumConverter<string, Ledger::Operator>(),
            new ApiEnumConverter<string, Ledger::VoidReason>(),
            new ApiEnumConverter<
                string,
                Ledger::LedgerCreateEntryByExternalIDParamsBodyIncrementFilterField
            >(),
            new ApiEnumConverter<
                string,
                Ledger::LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                Ledger::LedgerCreateEntryByExternalIDParamsBodyVoidVoidReason
            >(),
            new ApiEnumConverter<string, Ledger::LedgerListByExternalIDParamsEntryStatus>(),
            new ApiEnumConverter<string, Ledger::LedgerListByExternalIDParamsEntryType>(),
            new ApiEnumConverter<string, TopUpCreateResponseExpiresAfterUnit>(),
            new ApiEnumConverter<string, TopUpListResponseExpiresAfterUnit>(),
            new ApiEnumConverter<string, TopUpCreateByExternalIDResponseExpiresAfterUnit>(),
            new ApiEnumConverter<string, TopUpListByExternalIDResponseExpiresAfterUnit>(),
            new ApiEnumConverter<string, ExpiresAfterUnit>(),
            new ApiEnumConverter<string, TopUpCreateByExternalIDParamsExpiresAfterUnit>(),
            new ApiEnumConverter<string, BalanceTransactions::Action>(),
            new ApiEnumConverter<
                string,
                BalanceTransactions::BalanceTransactionCreateResponseType
            >(),
            new ApiEnumConverter<
                string,
                BalanceTransactions::BalanceTransactionListResponseAction
            >(),
            new ApiEnumConverter<string, BalanceTransactions::BalanceTransactionListResponseType>(),
            new ApiEnumConverter<string, BalanceTransactions::Type>(),
            new ApiEnumConverter<string, PaymentGatewayConnections::ProviderType>(),
            new ApiEnumConverter<bool, PaymentGatewayConnections::IsDefault>(),
            new ApiEnumConverter<
                bool,
                PaymentGatewayConnections::PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault
            >(),
            new ApiEnumConverter<string, Backfills::BackfillCreateResponseStatus>(),
            new ApiEnumConverter<string, Backfills::BackfillListResponseStatus>(),
            new ApiEnumConverter<string, Backfills::BackfillCloseResponseStatus>(),
            new ApiEnumConverter<string, Backfills::BackfillFetchResponseStatus>(),
            new ApiEnumConverter<string, Backfills::BackfillRevertResponseStatus>(),
            new ApiEnumConverter<string, Backfills::Status>(),
            new ApiEnumConverter<string, InvoiceLineItems::Field>(),
            new ApiEnumConverter<string, InvoiceLineItems::Operator>(),
            new ApiEnumConverter<string, Invoices::InvoiceStatusFilter>(),
            new ApiEnumConverter<string, Invoices::Action>(),
            new ApiEnumConverter<string, Invoices::Type>(),
            new ApiEnumConverter<string, Invoices::InvoiceSource>(),
            new ApiEnumConverter<string, Invoices::Field>(),
            new ApiEnumConverter<string, Invoices::Operator>(),
            new ApiEnumConverter<string, Invoices::PaymentProvider>(),
            new ApiEnumConverter<string, Invoices::InvoiceFetchUpcomingResponseStatus>(),
            new ApiEnumConverter<
                string,
                Invoices::InvoiceIssueSummaryResponseCustomerBalanceTransactionAction
            >(),
            new ApiEnumConverter<
                string,
                Invoices::InvoiceIssueSummaryResponseCustomerBalanceTransactionType
            >(),
            new ApiEnumConverter<string, Invoices::InvoiceIssueSummaryResponseInvoiceSource>(),
            new ApiEnumConverter<
                string,
                Invoices::InvoiceIssueSummaryResponsePaymentAttemptPaymentProvider
            >(),
            new ApiEnumConverter<string, Invoices::InvoiceIssueSummaryResponseStatus>(),
            new ApiEnumConverter<
                string,
                Invoices::InvoiceListSummaryResponseCustomerBalanceTransactionAction
            >(),
            new ApiEnumConverter<
                string,
                Invoices::InvoiceListSummaryResponseCustomerBalanceTransactionType
            >(),
            new ApiEnumConverter<string, Invoices::InvoiceListSummaryResponseInvoiceSource>(),
            new ApiEnumConverter<
                string,
                Invoices::InvoiceListSummaryResponsePaymentAttemptPaymentProvider
            >(),
            new ApiEnumConverter<string, Invoices::InvoiceListSummaryResponseStatus>(),
            new ApiEnumConverter<string, Invoices::ModelType>(),
            new ApiEnumConverter<string, Invoices::DateType>(),
            new ApiEnumConverter<string, Invoices::InvoiceListSummaryParamsDateType>(),
            new ApiEnumConverter<string, ItemExternalConnectionExternalConnectionName>(),
            new ApiEnumConverter<string, ExternalConnectionName>(),
            new ApiEnumConverter<string, WebhookEndpointPayloadStyle>(),
            new ApiEnumConverter<string, WebhookEndpointWithSecretPayloadStyle>(),
            new ApiEnumConverter<string, PayloadStyle>(),
            new ApiEnumConverter<string, WebhookEndpointUpdateParamsPayloadStyle>(),
            new ApiEnumConverter<string, Metrics::BillableMetricStatus>(),
            new ApiEnumConverter<string, Metrics::Status>(),
            new ApiEnumConverter<string, Metrics::MetricListParamsStatus>(),
            new ApiEnumConverter<
                string,
                Plans::PlanAdjustmentTieredPercentageDiscountFilterField
            >(),
            new ApiEnumConverter<
                string,
                Plans::PlanAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<string, Plans::PlanPlanPhaseDurationUnit>(),
            new ApiEnumConverter<string, Plans::PlanStatus>(),
            new ApiEnumConverter<string, Plans::TrialPeriodUnit>(),
            new ApiEnumConverter<
                string,
                Plans::PlanVersionAdjustmentTieredPercentageDiscountFilterField
            >(),
            new ApiEnumConverter<
                string,
                Plans::PlanVersionAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<string, Plans::PlanVersionPhaseDurationUnit>(),
            new ApiEnumConverter<string, Plans::Cadence>(),
            new ApiEnumConverter<string, Plans::ModelType>(),
            new ApiEnumConverter<string, Plans::BulkWithFiltersCadence>(),
            new ApiEnumConverter<string, Plans::GroupedTieredMatrixCadence>(),
            new ApiEnumConverter<string, Plans::TieredMatrixWithAllocationCadence>(),
            new ApiEnumConverter<string, Plans::MatrixWithThresholdDiscountsCadence>(),
            new ApiEnumConverter<string, Plans::TieredWithProrationCadence>(),
            new ApiEnumConverter<string, Plans::GroupedWithMinMaxThresholdsCadence>(),
            new ApiEnumConverter<string, Plans::CumulativeGroupedAllocationCadence>(),
            new ApiEnumConverter<string, Plans::DailyCreditAllowanceCadence>(),
            new ApiEnumConverter<string, Plans::MeteredAllowanceCadence>(),
            new ApiEnumConverter<string, Plans::PercentCadence>(),
            new ApiEnumConverter<string, Plans::EventOutputCadence>(),
            new ApiEnumConverter<string, Plans::UnitWithMultiplierCadence>(),
            new ApiEnumConverter<bool, Plans::AppliesToAll>(),
            new ApiEnumConverter<string, Plans::Field>(),
            new ApiEnumConverter<string, Plans::Operator>(),
            new ApiEnumConverter<string, Plans::PriceType>(),
            new ApiEnumConverter<string, Plans::DurationUnit>(),
            new ApiEnumConverter<string, Plans::Status>(),
            new ApiEnumConverter<string, Plans::PlanListParamsStatus>(),
            new ApiEnumConverter<
                bool,
                Plans::AddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
            >(),
            new ApiEnumConverter<
                string,
                Plans::AddAdjustmentAdjustmentTieredPercentageDiscountFilterField
            >(),
            new ApiEnumConverter<
                string,
                Plans::AddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                Plans::AddAdjustmentAdjustmentTieredPercentageDiscountPriceType
            >(),
            new ApiEnumConverter<string, Plans::AddPriceLicenseAllocationPriceCadence>(),
            new ApiEnumConverter<string, Plans::AddPriceLicenseAllocationPriceModelType>(),
            new ApiEnumConverter<string, Plans::AddPricePriceBulkWithFiltersCadence>(),
            new ApiEnumConverter<string, Plans::AddPricePriceGroupedTieredMatrixCadence>(),
            new ApiEnumConverter<string, Plans::AddPricePriceTieredMatrixWithAllocationCadence>(),
            new ApiEnumConverter<string, Plans::AddPricePriceMatrixWithThresholdDiscountsCadence>(),
            new ApiEnumConverter<string, Plans::AddPricePriceTieredWithProrationCadence>(),
            new ApiEnumConverter<string, Plans::AddPricePriceGroupedWithMinMaxThresholdsCadence>(),
            new ApiEnumConverter<string, Plans::AddPricePriceCumulativeGroupedAllocationCadence>(),
            new ApiEnumConverter<string, Plans::AddPricePriceDailyCreditAllowanceCadence>(),
            new ApiEnumConverter<string, Plans::AddPricePriceMeteredAllowanceCadence>(),
            new ApiEnumConverter<string, Plans::AddPricePricePercentCadence>(),
            new ApiEnumConverter<string, Plans::AddPricePriceEventOutputCadence>(),
            new ApiEnumConverter<string, Plans::AddPricePriceUnitWithMultiplierCadence>(),
            new ApiEnumConverter<
                bool,
                Plans::ReplaceAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
            >(),
            new ApiEnumConverter<
                string,
                Plans::ReplaceAdjustmentAdjustmentTieredPercentageDiscountFilterField
            >(),
            new ApiEnumConverter<
                string,
                Plans::ReplaceAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                Plans::ReplaceAdjustmentAdjustmentTieredPercentageDiscountPriceType
            >(),
            new ApiEnumConverter<string, Plans::ReplacePriceLicenseAllocationPriceCadence>(),
            new ApiEnumConverter<string, Plans::ReplacePriceLicenseAllocationPriceModelType>(),
            new ApiEnumConverter<string, Plans::ReplacePricePriceBulkWithFiltersCadence>(),
            new ApiEnumConverter<string, Plans::ReplacePricePriceGroupedTieredMatrixCadence>(),
            new ApiEnumConverter<
                string,
                Plans::ReplacePricePriceTieredMatrixWithAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                Plans::ReplacePricePriceMatrixWithThresholdDiscountsCadence
            >(),
            new ApiEnumConverter<string, Plans::ReplacePricePriceTieredWithProrationCadence>(),
            new ApiEnumConverter<
                string,
                Plans::ReplacePricePriceGroupedWithMinMaxThresholdsCadence
            >(),
            new ApiEnumConverter<
                string,
                Plans::ReplacePricePriceCumulativeGroupedAllocationCadence
            >(),
            new ApiEnumConverter<string, Plans::ReplacePricePriceDailyCreditAllowanceCadence>(),
            new ApiEnumConverter<string, Plans::ReplacePricePriceMeteredAllowanceCadence>(),
            new ApiEnumConverter<string, Plans::ReplacePricePricePercentCadence>(),
            new ApiEnumConverter<string, Plans::ReplacePricePriceEventOutputCadence>(),
            new ApiEnumConverter<string, Plans::ReplacePricePriceUnitWithMultiplierCadence>(),
            new ApiEnumConverter<bool, ExternalPlanID::AppliesToAll>(),
            new ApiEnumConverter<string, ExternalPlanID::Field>(),
            new ApiEnumConverter<string, ExternalPlanID::Operator>(),
            new ApiEnumConverter<string, ExternalPlanID::PriceType>(),
            new ApiEnumConverter<string, ExternalPlanID::Cadence>(),
            new ApiEnumConverter<string, ExternalPlanID::ModelType>(),
            new ApiEnumConverter<string, ExternalPlanID::BulkWithFiltersCadence>(),
            new ApiEnumConverter<string, ExternalPlanID::GroupedTieredMatrixCadence>(),
            new ApiEnumConverter<string, ExternalPlanID::TieredMatrixWithAllocationCadence>(),
            new ApiEnumConverter<string, ExternalPlanID::MatrixWithThresholdDiscountsCadence>(),
            new ApiEnumConverter<string, ExternalPlanID::TieredWithProrationCadence>(),
            new ApiEnumConverter<string, ExternalPlanID::GroupedWithMinMaxThresholdsCadence>(),
            new ApiEnumConverter<string, ExternalPlanID::CumulativeGroupedAllocationCadence>(),
            new ApiEnumConverter<string, ExternalPlanID::DailyCreditAllowanceCadence>(),
            new ApiEnumConverter<string, ExternalPlanID::MeteredAllowanceCadence>(),
            new ApiEnumConverter<string, ExternalPlanID::PercentCadence>(),
            new ApiEnumConverter<string, ExternalPlanID::EventOutputCadence>(),
            new ApiEnumConverter<string, ExternalPlanID::UnitWithMultiplierCadence>(),
            new ApiEnumConverter<
                bool,
                ExternalPlanID::ReplaceAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
            >(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplaceAdjustmentAdjustmentTieredPercentageDiscountFilterField
            >(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplaceAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplaceAdjustmentAdjustmentTieredPercentageDiscountPriceType
            >(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplacePriceLicenseAllocationPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplacePriceLicenseAllocationPriceModelType
            >(),
            new ApiEnumConverter<string, ExternalPlanID::ReplacePricePriceBulkWithFiltersCadence>(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplacePricePriceGroupedTieredMatrixCadence
            >(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplacePricePriceTieredMatrixWithAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplacePricePriceMatrixWithThresholdDiscountsCadence
            >(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplacePricePriceTieredWithProrationCadence
            >(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplacePricePriceGroupedWithMinMaxThresholdsCadence
            >(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplacePricePriceCumulativeGroupedAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplacePricePriceDailyCreditAllowanceCadence
            >(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplacePricePriceMeteredAllowanceCadence
            >(),
            new ApiEnumConverter<string, ExternalPlanID::ReplacePricePricePercentCadence>(),
            new ApiEnumConverter<string, ExternalPlanID::ReplacePricePriceEventOutputCadence>(),
            new ApiEnumConverter<
                string,
                ExternalPlanID::ReplacePricePriceUnitWithMultiplierCadence
            >(),
            new ApiEnumConverter<bool, Draft::AppliesToAll>(),
            new ApiEnumConverter<string, Draft::Field>(),
            new ApiEnumConverter<string, Draft::Operator>(),
            new ApiEnumConverter<string, Draft::PriceType>(),
            new ApiEnumConverter<string, Draft::Cadence>(),
            new ApiEnumConverter<string, Draft::ModelType>(),
            new ApiEnumConverter<string, Draft::BulkWithFiltersCadence>(),
            new ApiEnumConverter<string, Draft::GroupedTieredMatrixCadence>(),
            new ApiEnumConverter<string, Draft::TieredMatrixWithAllocationCadence>(),
            new ApiEnumConverter<string, Draft::MatrixWithThresholdDiscountsCadence>(),
            new ApiEnumConverter<string, Draft::TieredWithProrationCadence>(),
            new ApiEnumConverter<string, Draft::GroupedWithMinMaxThresholdsCadence>(),
            new ApiEnumConverter<string, Draft::CumulativeGroupedAllocationCadence>(),
            new ApiEnumConverter<string, Draft::DailyCreditAllowanceCadence>(),
            new ApiEnumConverter<string, Draft::MeteredAllowanceCadence>(),
            new ApiEnumConverter<string, Draft::PercentCadence>(),
            new ApiEnumConverter<string, Draft::EventOutputCadence>(),
            new ApiEnumConverter<string, Draft::UnitWithMultiplierCadence>(),
            new ApiEnumConverter<
                bool,
                Draft::ReplaceAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
            >(),
            new ApiEnumConverter<
                string,
                Draft::ReplaceAdjustmentAdjustmentTieredPercentageDiscountFilterField
            >(),
            new ApiEnumConverter<
                string,
                Draft::ReplaceAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                Draft::ReplaceAdjustmentAdjustmentTieredPercentageDiscountPriceType
            >(),
            new ApiEnumConverter<string, Draft::ReplacePriceLicenseAllocationPriceCadence>(),
            new ApiEnumConverter<string, Draft::ReplacePriceLicenseAllocationPriceModelType>(),
            new ApiEnumConverter<string, Draft::ReplacePricePriceBulkWithFiltersCadence>(),
            new ApiEnumConverter<string, Draft::ReplacePricePriceGroupedTieredMatrixCadence>(),
            new ApiEnumConverter<
                string,
                Draft::ReplacePricePriceTieredMatrixWithAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                Draft::ReplacePricePriceMatrixWithThresholdDiscountsCadence
            >(),
            new ApiEnumConverter<string, Draft::ReplacePricePriceTieredWithProrationCadence>(),
            new ApiEnumConverter<
                string,
                Draft::ReplacePricePriceGroupedWithMinMaxThresholdsCadence
            >(),
            new ApiEnumConverter<
                string,
                Draft::ReplacePricePriceCumulativeGroupedAllocationCadence
            >(),
            new ApiEnumConverter<string, Draft::ReplacePricePriceDailyCreditAllowanceCadence>(),
            new ApiEnumConverter<string, Draft::ReplacePricePriceMeteredAllowanceCadence>(),
            new ApiEnumConverter<string, Draft::ReplacePricePricePercentCadence>(),
            new ApiEnumConverter<string, Draft::ReplacePricePriceEventOutputCadence>(),
            new ApiEnumConverter<string, Draft::ReplacePricePriceUnitWithMultiplierCadence>(),
            new ApiEnumConverter<
                string,
                PlansDraft::PlanVersionDraftAdjustmentTieredPercentageDiscountFilterField
            >(),
            new ApiEnumConverter<
                string,
                PlansDraft::PlanVersionDraftAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<bool, PlansDraft::AppliesToAll>(),
            new ApiEnumConverter<string, PlansDraft::Field>(),
            new ApiEnumConverter<string, PlansDraft::Operator>(),
            new ApiEnumConverter<string, PlansDraft::PriceType>(),
            new ApiEnumConverter<string, PlansDraft::Cadence>(),
            new ApiEnumConverter<string, PlansDraft::ModelType>(),
            new ApiEnumConverter<string, PlansDraft::BulkWithFiltersCadence>(),
            new ApiEnumConverter<string, PlansDraft::GroupedTieredMatrixCadence>(),
            new ApiEnumConverter<string, PlansDraft::TieredMatrixWithAllocationCadence>(),
            new ApiEnumConverter<string, PlansDraft::MatrixWithThresholdDiscountsCadence>(),
            new ApiEnumConverter<string, PlansDraft::TieredWithProrationCadence>(),
            new ApiEnumConverter<string, PlansDraft::GroupedWithMinMaxThresholdsCadence>(),
            new ApiEnumConverter<string, PlansDraft::CumulativeGroupedAllocationCadence>(),
            new ApiEnumConverter<string, PlansDraft::DailyCreditAllowanceCadence>(),
            new ApiEnumConverter<string, PlansDraft::MeteredAllowanceCadence>(),
            new ApiEnumConverter<string, PlansDraft::PercentCadence>(),
            new ApiEnumConverter<string, PlansDraft::EventOutputCadence>(),
            new ApiEnumConverter<string, PlansDraft::UnitWithMultiplierCadence>(),
            new ApiEnumConverter<
                bool,
                PlansDraft::ReplaceAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
            >(),
            new ApiEnumConverter<
                string,
                PlansDraft::ReplaceAdjustmentAdjustmentTieredPercentageDiscountFilterField
            >(),
            new ApiEnumConverter<
                string,
                PlansDraft::ReplaceAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                PlansDraft::ReplaceAdjustmentAdjustmentTieredPercentageDiscountPriceType
            >(),
            new ApiEnumConverter<string, PlansDraft::ReplacePriceLicenseAllocationPriceCadence>(),
            new ApiEnumConverter<string, PlansDraft::ReplacePriceLicenseAllocationPriceModelType>(),
            new ApiEnumConverter<string, PlansDraft::ReplacePricePriceBulkWithFiltersCadence>(),
            new ApiEnumConverter<string, PlansDraft::ReplacePricePriceGroupedTieredMatrixCadence>(),
            new ApiEnumConverter<
                string,
                PlansDraft::ReplacePricePriceTieredMatrixWithAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                PlansDraft::ReplacePricePriceMatrixWithThresholdDiscountsCadence
            >(),
            new ApiEnumConverter<string, PlansDraft::ReplacePricePriceTieredWithProrationCadence>(),
            new ApiEnumConverter<
                string,
                PlansDraft::ReplacePricePriceGroupedWithMinMaxThresholdsCadence
            >(),
            new ApiEnumConverter<
                string,
                PlansDraft::ReplacePricePriceCumulativeGroupedAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                PlansDraft::ReplacePricePriceDailyCreditAllowanceCadence
            >(),
            new ApiEnumConverter<string, PlansDraft::ReplacePricePriceMeteredAllowanceCadence>(),
            new ApiEnumConverter<string, PlansDraft::ReplacePricePricePercentCadence>(),
            new ApiEnumConverter<string, PlansDraft::ReplacePricePriceEventOutputCadence>(),
            new ApiEnumConverter<string, PlansDraft::ReplacePricePriceUnitWithMultiplierCadence>(),
            new ApiEnumConverter<string, Migrations::UnionMember2>(),
            new ApiEnumConverter<string, Migrations::Status>(),
            new ApiEnumConverter<
                string,
                Migrations::MigrationListResponseEffectiveTimeUnionMember2
            >(),
            new ApiEnumConverter<string, Migrations::MigrationListResponseStatus>(),
            new ApiEnumConverter<
                string,
                Migrations::MigrationCancelResponseEffectiveTimeUnionMember2
            >(),
            new ApiEnumConverter<string, Migrations::MigrationCancelResponseStatus>(),
            new ApiEnumConverter<string, ModelsMigrations::MigrationSubscriptionStatus>(),
            new ApiEnumConverter<string, ModelsMigrations::UnionMember2>(),
            new ApiEnumConverter<string, ModelsMigrations::MigrationCreateResponseStatus>(),
            new ApiEnumConverter<
                string,
                ModelsMigrations::MigrationRetrieveResponseEffectiveTimeUnionMember2
            >(),
            new ApiEnumConverter<string, ModelsMigrations::MigrationRetrieveResponseStatus>(),
            new ApiEnumConverter<
                string,
                ModelsMigrations::MigrationListResponseEffectiveTimeUnionMember2
            >(),
            new ApiEnumConverter<string, ModelsMigrations::MigrationListResponseStatus>(),
            new ApiEnumConverter<
                string,
                ModelsMigrations::MigrationCancelResponseEffectiveTimeUnionMember2
            >(),
            new ApiEnumConverter<string, ModelsMigrations::MigrationCancelResponseStatus>(),
            new ApiEnumConverter<string, ModelsMigrations::EffectiveTime>(),
            new ApiEnumConverter<string, ModelsMigrations::Status>(),
            new ApiEnumConverter<string, Subscriptions::Status>(),
            new ApiEnumConverter<string, Prices::Cadence>(),
            new ApiEnumConverter<string, Prices::GroupedTieredMatrixCadence>(),
            new ApiEnumConverter<string, Prices::TieredMatrixWithAllocationCadence>(),
            new ApiEnumConverter<string, Prices::MatrixWithThresholdDiscountsCadence>(),
            new ApiEnumConverter<string, Prices::GroupedWithMinMaxThresholdsCadence>(),
            new ApiEnumConverter<string, Prices::CumulativeGroupedAllocationCadence>(),
            new ApiEnumConverter<string, Prices::DailyCreditAllowanceCadence>(),
            new ApiEnumConverter<string, Prices::MeteredAllowanceCadence>(),
            new ApiEnumConverter<string, Prices::PercentCadence>(),
            new ApiEnumConverter<string, Prices::EventOutputCadence>(),
            new ApiEnumConverter<string, Prices::UnitWithMultiplierCadence>(),
            new ApiEnumConverter<string, Prices::PriceBulkWithFiltersCadence>(),
            new ApiEnumConverter<string, Prices::PriceGroupedTieredMatrixCadence>(),
            new ApiEnumConverter<string, Prices::PriceTieredMatrixWithAllocationCadence>(),
            new ApiEnumConverter<string, Prices::PriceMatrixWithThresholdDiscountsCadence>(),
            new ApiEnumConverter<string, Prices::PriceGroupedWithMinMaxThresholdsCadence>(),
            new ApiEnumConverter<string, Prices::PriceCumulativeGroupedAllocationCadence>(),
            new ApiEnumConverter<string, Prices::PriceDailyCreditAllowanceCadence>(),
            new ApiEnumConverter<string, Prices::PriceMeteredAllowanceCadence>(),
            new ApiEnumConverter<string, Prices::PricePercentCadence>(),
            new ApiEnumConverter<string, Prices::PriceEventOutputCadence>(),
            new ApiEnumConverter<string, Prices::PriceUnitWithMultiplierCadence>(),
            new ApiEnumConverter<
                string,
                Prices::PriceEvaluatePreviewEventsParamsPriceEvaluationPriceBulkWithFiltersCadence
            >(),
            new ApiEnumConverter<
                string,
                Prices::PriceEvaluatePreviewEventsParamsPriceEvaluationPriceGroupedTieredMatrixCadence
            >(),
            new ApiEnumConverter<
                string,
                Prices::PriceEvaluatePreviewEventsParamsPriceEvaluationPriceTieredMatrixWithAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                Prices::PriceEvaluatePreviewEventsParamsPriceEvaluationPriceMatrixWithThresholdDiscountsCadence
            >(),
            new ApiEnumConverter<
                string,
                Prices::PriceEvaluatePreviewEventsParamsPriceEvaluationPriceGroupedWithMinMaxThresholdsCadence
            >(),
            new ApiEnumConverter<
                string,
                Prices::PriceEvaluatePreviewEventsParamsPriceEvaluationPriceCumulativeGroupedAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                Prices::PriceEvaluatePreviewEventsParamsPriceEvaluationPriceDailyCreditAllowanceCadence
            >(),
            new ApiEnumConverter<
                string,
                Prices::PriceEvaluatePreviewEventsParamsPriceEvaluationPriceMeteredAllowanceCadence
            >(),
            new ApiEnumConverter<
                string,
                Prices::PriceEvaluatePreviewEventsParamsPriceEvaluationPricePercentCadence
            >(),
            new ApiEnumConverter<
                string,
                Prices::PriceEvaluatePreviewEventsParamsPriceEvaluationPriceEventOutputCadence
            >(),
            new ApiEnumConverter<
                string,
                Prices::PriceEvaluatePreviewEventsParamsPriceEvaluationPriceUnitWithMultiplierCadence
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::DiscountType>(),
            new ApiEnumConverter<string, ModelsSubscriptions::NewSubscriptionBulkPriceCadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::ModelType>(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionBulkWithProrationPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionBulkWithProrationPriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionCumulativeGroupedBulkPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionCumulativeGroupedBulkPriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionGroupedAllocationPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionGroupedAllocationPriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionGroupedTieredPackagePriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionGroupedTieredPackagePriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionGroupedTieredPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionGroupedTieredPriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionGroupedWithMeteredMinimumPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionGroupedWithMeteredMinimumPriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionGroupedWithProratedMinimumPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionGroupedWithProratedMinimumPriceModelType
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::NewSubscriptionMatrixPriceCadence>(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionMatrixPriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionMatrixWithAllocationPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionMatrixWithAllocationPriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionMatrixWithDisplayNamePriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionMatrixWithDisplayNamePriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionMaxGroupTieredPackagePriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionMaxGroupTieredPackagePriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionMinimumCompositePriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionMinimumCompositePriceModelType
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::NewSubscriptionPackagePriceCadence>(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionPackagePriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionPackageWithAllocationPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionPackageWithAllocationPriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionScalableMatrixWithTieredPricingPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionScalableMatrixWithTieredPricingPriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionScalableMatrixWithUnitPricingPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionScalableMatrixWithUnitPricingPriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionThresholdTotalAmountPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionThresholdTotalAmountPriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionTieredPackagePriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionTieredPackagePriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionTieredPackageWithMinimumPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionTieredPackageWithMinimumPriceModelType
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::NewSubscriptionTieredPriceCadence>(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionTieredPriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionTieredWithMinimumPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionTieredWithMinimumPriceModelType
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::NewSubscriptionUnitPriceCadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::NewSubscriptionUnitPriceModelType>(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionUnitWithPercentPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionUnitWithPercentPriceModelType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionUnitWithProrationPriceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::NewSubscriptionUnitWithProrationPriceModelType
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::TieredPercentageFilterField>(),
            new ApiEnumConverter<string, ModelsSubscriptions::TieredPercentageFilterOperator>(),
            new ApiEnumConverter<string, ModelsSubscriptions::SubscriptionStatus>(),
            new ApiEnumConverter<string, ModelsSubscriptions::SubscriptionStatusFilter>(),
            new ApiEnumConverter<string, ModelsSubscriptions::DataViewMode>(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::GroupedSubscriptionUsageDataViewMode
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionListSummaryResponseStatus
            >(),
            new ApiEnumConverter<bool, ModelsSubscriptions::AppliesToAll>(),
            new ApiEnumConverter<string, ModelsSubscriptions::Field>(),
            new ApiEnumConverter<string, ModelsSubscriptions::Operator>(),
            new ApiEnumConverter<string, ModelsSubscriptions::PriceType>(),
            new ApiEnumConverter<string, ModelsSubscriptions::Cadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::GroupedTieredMatrixCadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::TieredMatrixWithAllocationCadence>(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::MatrixWithThresholdDiscountsCadence
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::TieredWithProrationCadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::GroupedWithMinMaxThresholdsCadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::CumulativeGroupedAllocationCadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::DailyCreditAllowanceCadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::MeteredAllowanceCadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::PercentCadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::EventOutputCadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::UnitWithMultiplierCadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::ExternalMarketplace>(),
            new ApiEnumConverter<
                bool,
                ModelsSubscriptions::ReplaceAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplaceAdjustmentAdjustmentTieredPercentageDiscountFilterField
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplaceAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplaceAdjustmentAdjustmentTieredPercentageDiscountPriceType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplacePricePriceBulkWithFiltersCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplacePricePriceGroupedTieredMatrixCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplacePricePriceTieredMatrixWithAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplacePricePriceMatrixWithThresholdDiscountsCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplacePricePriceTieredWithProrationCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplacePricePriceGroupedWithMinMaxThresholdsCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplacePricePriceCumulativeGroupedAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplacePricePriceDailyCreditAllowanceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplacePricePriceMeteredAllowanceCadence
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::ReplacePricePricePercentCadence>(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplacePricePriceEventOutputCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::ReplacePricePriceUnitWithMultiplierCadence
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::CancelOption>(),
            new ApiEnumConverter<string, ModelsSubscriptions::ViewMode>(),
            new ApiEnumConverter<string, ModelsSubscriptions::Granularity>(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionFetchUsageParamsViewMode
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::PriceModelBulkWithFiltersCadence>(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::PriceModelGroupedTieredMatrixCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::PriceModelTieredMatrixWithAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::PriceModelMatrixWithThresholdDiscountsCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::PriceModelGroupedWithMinMaxThresholdsCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::PriceModelCumulativeGroupedAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::PriceModelDailyCreditAllowanceCadence
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::PriceModelMeteredAllowanceCadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::PriceModelPercentCadence>(),
            new ApiEnumConverter<string, ModelsSubscriptions::PriceModelEventOutputCadence>(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::PriceModelUnitWithMultiplierCadence
            >(),
            new ApiEnumConverter<
                bool,
                ModelsSubscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionPriceIntervalsParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::ChangeOption>(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsChangeOption
            >(),
            new ApiEnumConverter<
                bool,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterField
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddAdjustmentAdjustmentTieredPercentageDiscountPriceType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddPricePriceBulkWithFiltersCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddPricePriceGroupedTieredMatrixCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddPricePriceTieredMatrixWithAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddPricePriceMatrixWithThresholdDiscountsCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddPricePriceTieredWithProrationCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddPricePriceGroupedWithMinMaxThresholdsCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddPricePriceCumulativeGroupedAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddPricePriceDailyCreditAllowanceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddPricePriceMeteredAllowanceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddPricePricePercentCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddPricePriceEventOutputCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsAddPricePriceUnitWithMultiplierCadence
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::BillingCycleAlignment>(),
            new ApiEnumConverter<
                bool,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplaceAdjustmentAdjustmentTieredPercentageDiscountAppliesToAll
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplaceAdjustmentAdjustmentTieredPercentageDiscountFilterField
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplaceAdjustmentAdjustmentTieredPercentageDiscountFilterOperator
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplaceAdjustmentAdjustmentTieredPercentageDiscountPriceType
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplacePricePriceBulkWithFiltersCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplacePricePriceGroupedTieredMatrixCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplacePricePriceTieredMatrixWithAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplacePricePriceMatrixWithThresholdDiscountsCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplacePricePriceTieredWithProrationCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplacePricePriceGroupedWithMinMaxThresholdsCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplacePricePriceCumulativeGroupedAllocationCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplacePricePriceDailyCreditAllowanceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplacePricePriceMeteredAllowanceCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplacePricePricePercentCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplacePricePriceEventOutputCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionSchedulePlanChangeParamsReplacePricePriceUnitWithMultiplierCadence
            >(),
            new ApiEnumConverter<
                string,
                ModelsSubscriptions::SubscriptionUpdateFixedFeeQuantityParamsChangeOption
            >(),
            new ApiEnumConverter<string, ModelsSubscriptions::UnionMember1>(),
            new ApiEnumConverter<string, Alerts::AlertType>(),
            new ApiEnumConverter<string, Alerts::AlertPriceFilterField>(),
            new ApiEnumConverter<string, Alerts::AlertPriceFilterOperator>(),
            new ApiEnumConverter<string, Alerts::Field>(),
            new ApiEnumConverter<string, Alerts::Operator>(),
            new ApiEnumConverter<string, Alerts::Type>(),
            new ApiEnumConverter<string, Alerts::AlertCreateForExternalCustomerParamsType>(),
            new ApiEnumConverter<string, Alerts::AlertCreateForPlanParamsType>(),
            new ApiEnumConverter<string, Alerts::AlertCreateForPlanParamsPriceFilterField>(),
            new ApiEnumConverter<string, Alerts::AlertCreateForPlanParamsPriceFilterOperator>(),
            new ApiEnumConverter<string, Alerts::AlertCreateForSubscriptionParamsType>(),
            new ApiEnumConverter<
                string,
                Alerts::AlertCreateForSubscriptionParamsPriceFilterField
            >(),
            new ApiEnumConverter<
                string,
                Alerts::AlertCreateForSubscriptionParamsPriceFilterOperator
            >(),
            new ApiEnumConverter<string, DimensionalPriceGroupsPrices::Cadence>(),
            new ApiEnumConverter<string, DimensionalPriceGroupsPrices::ModelType>(),
            new ApiEnumConverter<string, DimensionalPriceGroupsPrices::Status>(),
            new ApiEnumConverter<string, SubscriptionChanges::Field>(),
            new ApiEnumConverter<string, SubscriptionChanges::Operator>(),
            new ApiEnumConverter<string, SubscriptionChanges::MutatedSubscriptionStatus>(),
            new ApiEnumConverter<
                string,
                SubscriptionChanges::SubscriptionChangeRetrieveResponseStatus
            >(),
            new ApiEnumConverter<
                string,
                SubscriptionChanges::SubscriptionChangeListResponseStatus
            >(),
            new ApiEnumConverter<
                string,
                SubscriptionChanges::SubscriptionChangeApplyResponseStatus
            >(),
            new ApiEnumConverter<
                string,
                SubscriptionChanges::SubscriptionChangeCancelResponseStatus
            >(),
            new ApiEnumConverter<string, SubscriptionChanges::Status>(),
            new ApiEnumConverter<string, CreditBlocks::CreditBlockSource>(),
            new ApiEnumConverter<string, CreditBlocks::Field>(),
            new ApiEnumConverter<string, CreditBlocks::Operator>(),
            new ApiEnumConverter<string, CreditBlocks::Status>(),
            new ApiEnumConverter<string, CreditBlocks::CreditAllocationFilterField>(),
            new ApiEnumConverter<string, CreditBlocks::CreditAllocationFilterOperator>(),
            new ApiEnumConverter<
                string,
                CreditBlocks::CreditBlockUpdateResponseCreditBlockSource
            >(),
            new ApiEnumConverter<string, CreditBlocks::CreditBlockUpdateResponseFilterField>(),
            new ApiEnumConverter<string, CreditBlocks::CreditBlockUpdateResponseFilterOperator>(),
            new ApiEnumConverter<string, CreditBlocks::CreditBlockUpdateResponseStatus>(),
            new ApiEnumConverter<
                string,
                CreditBlocks::CreditBlockUpdateResponseCreditAllocationFilterField
            >(),
            new ApiEnumConverter<
                string,
                CreditBlocks::CreditBlockUpdateResponseCreditAllocationFilterOperator
            >(),
            new ApiEnumConverter<string, CreditBlocks::BlockCreditBlockSource>(),
            new ApiEnumConverter<string, CreditBlocks::BlockFilterField>(),
            new ApiEnumConverter<string, CreditBlocks::BlockFilterOperator>(),
            new ApiEnumConverter<string, CreditBlocks::BlockStatus>(),
            new ApiEnumConverter<string, CreditBlocks::BlockCreditAllocationFilterField>(),
            new ApiEnumConverter<string, CreditBlocks::BlockCreditAllocationFilterOperator>(),
            new ApiEnumConverter<string, CreditBlocks::InvoiceStatus>(),
            new ApiEnumConverter<string, Licenses::LicenseCreateResponseStatus>(),
            new ApiEnumConverter<string, Licenses::LicenseRetrieveResponseStatus>(),
            new ApiEnumConverter<string, Licenses::LicenseListResponseStatus>(),
            new ApiEnumConverter<string, Licenses::LicenseStatus>(),
            new ApiEnumConverter<string, Licenses::Result>(),
            new ApiEnumConverter<string, Licenses::LicenseDeactivateResponseStatus>(),
            new ApiEnumConverter<string, Licenses::LicenseRetrieveByExternalIDResponseStatus>(),
            new ApiEnumConverter<string, Licenses::Status>(),
        },
    };

    internal static readonly JsonSerializerOptions ToStringSerializerOptions = new(
        SerializerOptions
    )
    {
        WriteIndented = true,
    };

    /// <summary>
    /// Validates that all required fields are set and that each field's value is of the expected type.
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public abstract void Validate();
}
