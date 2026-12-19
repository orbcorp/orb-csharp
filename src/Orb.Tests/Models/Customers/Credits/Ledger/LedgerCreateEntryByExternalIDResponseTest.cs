using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models;
using Ledger = Orb.Models.Customers.Credits.Ledger;

namespace Orb.Tests.Models.Customers.Credits.Ledger;

public class LedgerCreateEntryByExternalIDResponseTest : TestBase
{
    [Fact]
    public void IncrementLedgerEntryValidationWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value = new Ledger::IncrementLedgerEntry()
        {
            ID = "id",
            Actor = new Ledger::IncrementLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::IncrementLedgerEntryActorLedgerEntryUserActorType.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::IncrementLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::IncrementLedgerEntryEntryType.Increment,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
            CreatedInvoices =
            [
                new()
                {
                    ID = "id",
                    AmountDue = "8.00",
                    AutoCollection = new()
                    {
                        Enabled = true,
                        NextAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        NumAttempts = 0,
                        PreviouslyAttemptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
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
                    CreatedAt = DateTimeOffset.Parse("2022-05-01T07:01:31+00:00"),
                    CreditNotes =
                    [
                        new()
                        {
                            ID = "id",
                            CreditNoteNumber = "credit_note_number",
                            Memo = "memo",
                            Reason = "reason",
                            Total = "total",
                            Type = "type",
                            VoidedAt = DateTimeOffset.Parse("2022-05-01T07:01:31+00:00"),
                        },
                    ],
                    Currency = "USD",
                    Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                    CustomerBalanceTransactions =
                    [
                        new()
                        {
                            ID = "cgZa3SXcsPTVyC4Y",
                            Action = InvoiceCustomerBalanceTransactionAction.AppliedToInvoice,
                            Amount = "11.00",
                            CreatedAt = DateTimeOffset.Parse("2022-05-01T07:01:31+00:00"),
                            CreditNote = new("id"),
                            Description = "An optional description",
                            EndingBalance = "22.00",
                            Invoice = new("gXcsPTVyC4YZa3Sc"),
                            StartingBalance = "33.00",
                            Type = InvoiceCustomerBalanceTransactionType.Increment,
                        },
                    ],
                    CustomerTaxID = new()
                    {
                        Country = Country.Ad,
                        Type = CustomerTaxIDType.AdNrt,
                        Value = "value",
                    },
                    CustomerTaxIds =
                    [
                        new()
                        {
                            Country = Country.Ad,
                            Type = CustomerTaxIDType.AdNrt,
                            Value = "value",
                        },
                    ],
                    Discount = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Discounts =
                    [
                        new PercentageDiscount()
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
                    ],
                    DueDate = DateTimeOffset.Parse("2022-05-30T07:00:00+00:00"),
                    EligibleToIssueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    HiddenLineItemCount = 0,
                    HostedInvoiceUrl = "hosted_invoice_url",
                    InvoiceDate = DateTimeOffset.Parse("2022-05-01T07:00:00+00:00"),
                    InvoiceNumber = "JYEFHK-00001",
                    InvoicePdf =
                        "https://assets.withorb.com/invoice/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                    InvoiceSource = InvoiceInvoiceSource.Subscription,
                    IssueFailedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LineItems =
                    [
                        new()
                        {
                            ID = "id",
                            AdjustedSubtotal = "5.00",
                            Adjustments =
                            [
                                new MonetaryUsageDiscountAdjustment()
                                {
                                    ID = "id",
                                    AdjustmentType =
                                        MonetaryUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                                    Amount = "amount",
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field =
                                                MonetaryUsageDiscountAdjustmentFilterField.PriceID,
                                            Operator =
                                                MonetaryUsageDiscountAdjustmentFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    IsInvoiceLevel = true,
                                    Reason = "reason",
                                    ReplacesAdjustmentID = "replaces_adjustment_id",
                                    UsageDiscount = 0,
                                },
                            ],
                            Amount = "7.00",
                            CreditsApplied = "6.00",
                            EndDate = DateTimeOffset.Parse("2022-02-01T08:00:00+00:00"),
                            Filter = "filter",
                            Grouping = "grouping",
                            Name = "Fixed Fee",
                            PartiallyInvoicedAmount = "4.00",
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
                            Quantity = 1,
                            StartDate = DateTimeOffset.Parse("2022-02-01T08:00:00+00:00"),
                            SubLineItems =
                            [
                                new MatrixSubLineItem()
                                {
                                    Amount = "9.00",
                                    Grouping = new() { Key = "region", Value = "west" },
                                    MatrixConfig = new(["string"]),
                                    Name = "Tier One",
                                    Quantity = 5,
                                    Type = MatrixSubLineItemType.Matrix,
                                    ScaledQuantity = 0,
                                },
                            ],
                            Subtotal = "9.00",
                            TaxAmounts =
                            [
                                new()
                                {
                                    Amount = "amount",
                                    TaxRateDescription = "tax_rate_description",
                                    TaxRatePercentage = "tax_rate_percentage",
                                    TaxReason = TaxReason.Taxed,
                                },
                            ],
                            UsageCustomerIds = ["string"],
                        },
                    ],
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
                    Memo = "memo",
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
                    PaidAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentAttempts =
                    [
                        new()
                        {
                            ID = "id",
                            Amount = "amount",
                            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            PaymentProvider = InvoicePaymentAttemptPaymentProvider.Stripe,
                            PaymentProviderID = "payment_provider_id",
                            ReceiptPdf =
                                "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                            Succeeded = true,
                        },
                    ],
                    PaymentFailedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentReceivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ScheduledIssueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ServicePeriodEnd = DateTimeOffset.Parse("2022-06-01T07:00:00+00:00"),
                    ServicePeriodStart = DateTimeOffset.Parse("2022-05-01T07:00:00+00:00"),
                    ShippingAddress = new()
                    {
                        City = "city",
                        Country = "country",
                        Line1 = "line1",
                        Line2 = "line2",
                        PostalCode = "postal_code",
                        State = "state",
                    },
                    Status = InvoiceStatus.Issued,
                    Subscription = new("VDGsT23osdLb84KD"),
                    Subtotal = "8.00",
                    SyncFailedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Total = "8.00",
                    VoidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    WillAutoIssue = true,
                    TaxDate = "2026-12-01",
                },
            ],
        };
        value.Validate();
    }

    [Fact]
    public void DecrementLedgerEntryValidationWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value = new Ledger::DecrementLedgerEntry()
        {
            ID = "id",
            Actor = new Ledger::DecrementLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::DecrementLedgerEntryActorLedgerEntryUserActorType.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::DecrementLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::DecrementLedgerEntryEntryType.Decrement,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
            EventID = "event_id",
            InvoiceID = "invoice_id",
            PriceID = "price_id",
        };
        value.Validate();
    }

    [Fact]
    public void ExpirationChangeLedgerEntryValidationWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value =
            new Ledger::ExpirationChangeLedgerEntry()
            {
                ID = "id",
                Actor = new Ledger::ExpirationChangeLedgerEntryActorLedgerEntryUserActor()
                {
                    ID = "id",
                    Email = "email",
                    Name = "name",
                    Type = Ledger::ExpirationChangeLedgerEntryActorLedgerEntryUserActorType.User,
                },
                Amount = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditBlock = new()
                {
                    ID = "id",
                    ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Filters =
                    [
                        new()
                        {
                            Field = Ledger::AffectedBlockFilterField.PriceID,
                            Operator = Ledger::AffectedBlockFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    PerUnitCostBasis = "per_unit_cost_basis",
                },
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Description = "description",
                EndingBalance = 0,
                EntryStatus = Ledger::ExpirationChangeLedgerEntryEntryStatus.Committed,
                EntryType = Ledger::ExpirationChangeLedgerEntryEntryType.ExpirationChange,
                LedgerSequenceNumber = 0,
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                NewBlockExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StartingBalance = 0,
            };
        value.Validate();
    }

    [Fact]
    public void CreditBlockExpiryLedgerEntryValidationWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value =
            new Ledger::CreditBlockExpiryLedgerEntry()
            {
                ID = "id",
                Actor = new Ledger::CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor()
                {
                    ID = "id",
                    Email = "email",
                    Name = "name",
                    Type = Ledger::CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
                },
                Amount = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditBlock = new()
                {
                    ID = "id",
                    ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Filters =
                    [
                        new()
                        {
                            Field = Ledger::AffectedBlockFilterField.PriceID,
                            Operator = Ledger::AffectedBlockFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    PerUnitCostBasis = "per_unit_cost_basis",
                },
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Description = "description",
                EndingBalance = 0,
                EntryStatus = Ledger::CreditBlockExpiryLedgerEntryEntryStatus.Committed,
                EntryType = Ledger::CreditBlockExpiryLedgerEntryEntryType.CreditBlockExpiry,
                LedgerSequenceNumber = 0,
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                StartingBalance = 0,
            };
        value.Validate();
    }

    [Fact]
    public void VoidLedgerEntryValidationWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value = new Ledger::VoidLedgerEntry()
        {
            ID = "id",
            Actor = new Ledger::VoidLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::VoidLedgerEntryActorLedgerEntryUserActorType.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::VoidLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::VoidLedgerEntryEntryType.Void,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
            VoidAmount = 0,
            VoidReason = "void_reason",
        };
        value.Validate();
    }

    [Fact]
    public void VoidInitiatedLedgerEntryValidationWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value = new Ledger::VoidInitiatedLedgerEntry()
        {
            ID = "id",
            Actor = new Ledger::VoidInitiatedLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::VoidInitiatedLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::VoidInitiatedLedgerEntryEntryType.VoidInitiated,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            NewBlockExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartingBalance = 0,
            VoidAmount = 0,
            VoidReason = "void_reason",
        };
        value.Validate();
    }

    [Fact]
    public void AmendmentLedgerEntryValidationWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value = new Ledger::AmendmentLedgerEntry()
        {
            ID = "id",
            Actor = new Ledger::LedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::Type.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::AmendmentLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::AmendmentLedgerEntryEntryType.Amendment,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
        };
        value.Validate();
    }

    [Fact]
    public void IncrementLedgerEntrySerializationRoundtripWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value = new Ledger::IncrementLedgerEntry()
        {
            ID = "id",
            Actor = new Ledger::IncrementLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::IncrementLedgerEntryActorLedgerEntryUserActorType.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::IncrementLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::IncrementLedgerEntryEntryType.Increment,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
            CreatedInvoices =
            [
                new()
                {
                    ID = "id",
                    AmountDue = "8.00",
                    AutoCollection = new()
                    {
                        Enabled = true,
                        NextAttemptAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        NumAttempts = 0,
                        PreviouslyAttemptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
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
                    CreatedAt = DateTimeOffset.Parse("2022-05-01T07:01:31+00:00"),
                    CreditNotes =
                    [
                        new()
                        {
                            ID = "id",
                            CreditNoteNumber = "credit_note_number",
                            Memo = "memo",
                            Reason = "reason",
                            Total = "total",
                            Type = "type",
                            VoidedAt = DateTimeOffset.Parse("2022-05-01T07:01:31+00:00"),
                        },
                    ],
                    Currency = "USD",
                    Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                    CustomerBalanceTransactions =
                    [
                        new()
                        {
                            ID = "cgZa3SXcsPTVyC4Y",
                            Action = InvoiceCustomerBalanceTransactionAction.AppliedToInvoice,
                            Amount = "11.00",
                            CreatedAt = DateTimeOffset.Parse("2022-05-01T07:01:31+00:00"),
                            CreditNote = new("id"),
                            Description = "An optional description",
                            EndingBalance = "22.00",
                            Invoice = new("gXcsPTVyC4YZa3Sc"),
                            StartingBalance = "33.00",
                            Type = InvoiceCustomerBalanceTransactionType.Increment,
                        },
                    ],
                    CustomerTaxID = new()
                    {
                        Country = Country.Ad,
                        Type = CustomerTaxIDType.AdNrt,
                        Value = "value",
                    },
                    CustomerTaxIds =
                    [
                        new()
                        {
                            Country = Country.Ad,
                            Type = CustomerTaxIDType.AdNrt,
                            Value = "value",
                        },
                    ],
                    Discount = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Discounts =
                    [
                        new PercentageDiscount()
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
                    ],
                    DueDate = DateTimeOffset.Parse("2022-05-30T07:00:00+00:00"),
                    EligibleToIssueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    HiddenLineItemCount = 0,
                    HostedInvoiceUrl = "hosted_invoice_url",
                    InvoiceDate = DateTimeOffset.Parse("2022-05-01T07:00:00+00:00"),
                    InvoiceNumber = "JYEFHK-00001",
                    InvoicePdf =
                        "https://assets.withorb.com/invoice/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                    InvoiceSource = InvoiceInvoiceSource.Subscription,
                    IssueFailedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LineItems =
                    [
                        new()
                        {
                            ID = "id",
                            AdjustedSubtotal = "5.00",
                            Adjustments =
                            [
                                new MonetaryUsageDiscountAdjustment()
                                {
                                    ID = "id",
                                    AdjustmentType =
                                        MonetaryUsageDiscountAdjustmentAdjustmentType.UsageDiscount,
                                    Amount = "amount",
                                    AppliesToPriceIds = ["string"],
                                    Filters =
                                    [
                                        new()
                                        {
                                            Field =
                                                MonetaryUsageDiscountAdjustmentFilterField.PriceID,
                                            Operator =
                                                MonetaryUsageDiscountAdjustmentFilterOperator.Includes,
                                            Values = ["string"],
                                        },
                                    ],
                                    IsInvoiceLevel = true,
                                    Reason = "reason",
                                    ReplacesAdjustmentID = "replaces_adjustment_id",
                                    UsageDiscount = 0,
                                },
                            ],
                            Amount = "7.00",
                            CreditsApplied = "6.00",
                            EndDate = DateTimeOffset.Parse("2022-02-01T08:00:00+00:00"),
                            Filter = "filter",
                            Grouping = "grouping",
                            Name = "Fixed Fee",
                            PartiallyInvoicedAmount = "4.00",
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
                            Quantity = 1,
                            StartDate = DateTimeOffset.Parse("2022-02-01T08:00:00+00:00"),
                            SubLineItems =
                            [
                                new MatrixSubLineItem()
                                {
                                    Amount = "9.00",
                                    Grouping = new() { Key = "region", Value = "west" },
                                    MatrixConfig = new(["string"]),
                                    Name = "Tier One",
                                    Quantity = 5,
                                    Type = MatrixSubLineItemType.Matrix,
                                    ScaledQuantity = 0,
                                },
                            ],
                            Subtotal = "9.00",
                            TaxAmounts =
                            [
                                new()
                                {
                                    Amount = "amount",
                                    TaxRateDescription = "tax_rate_description",
                                    TaxRatePercentage = "tax_rate_percentage",
                                    TaxReason = TaxReason.Taxed,
                                },
                            ],
                            UsageCustomerIds = ["string"],
                        },
                    ],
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
                    Memo = "memo",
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
                    PaidAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentAttempts =
                    [
                        new()
                        {
                            ID = "id",
                            Amount = "amount",
                            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            PaymentProvider = InvoicePaymentAttemptPaymentProvider.Stripe,
                            PaymentProviderID = "payment_provider_id",
                            ReceiptPdf =
                                "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                            Succeeded = true,
                        },
                    ],
                    PaymentFailedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentReceivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ScheduledIssueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ServicePeriodEnd = DateTimeOffset.Parse("2022-06-01T07:00:00+00:00"),
                    ServicePeriodStart = DateTimeOffset.Parse("2022-05-01T07:00:00+00:00"),
                    ShippingAddress = new()
                    {
                        City = "city",
                        Country = "country",
                        Line1 = "line1",
                        Line2 = "line2",
                        PostalCode = "postal_code",
                        State = "state",
                    },
                    Status = InvoiceStatus.Issued,
                    Subscription = new("VDGsT23osdLb84KD"),
                    Subtotal = "8.00",
                    SyncFailedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Total = "8.00",
                    VoidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    WillAutoIssue = true,
                    TaxDate = "2026-12-01",
                },
            ],
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Ledger::LedgerCreateEntryByExternalIDResponse>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DecrementLedgerEntrySerializationRoundtripWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value = new Ledger::DecrementLedgerEntry()
        {
            ID = "id",
            Actor = new Ledger::DecrementLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::DecrementLedgerEntryActorLedgerEntryUserActorType.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::DecrementLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::DecrementLedgerEntryEntryType.Decrement,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
            EventID = "event_id",
            InvoiceID = "invoice_id",
            PriceID = "price_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Ledger::LedgerCreateEntryByExternalIDResponse>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ExpirationChangeLedgerEntrySerializationRoundtripWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value =
            new Ledger::ExpirationChangeLedgerEntry()
            {
                ID = "id",
                Actor = new Ledger::ExpirationChangeLedgerEntryActorLedgerEntryUserActor()
                {
                    ID = "id",
                    Email = "email",
                    Name = "name",
                    Type = Ledger::ExpirationChangeLedgerEntryActorLedgerEntryUserActorType.User,
                },
                Amount = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditBlock = new()
                {
                    ID = "id",
                    ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Filters =
                    [
                        new()
                        {
                            Field = Ledger::AffectedBlockFilterField.PriceID,
                            Operator = Ledger::AffectedBlockFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    PerUnitCostBasis = "per_unit_cost_basis",
                },
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Description = "description",
                EndingBalance = 0,
                EntryStatus = Ledger::ExpirationChangeLedgerEntryEntryStatus.Committed,
                EntryType = Ledger::ExpirationChangeLedgerEntryEntryType.ExpirationChange,
                LedgerSequenceNumber = 0,
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                NewBlockExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StartingBalance = 0,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Ledger::LedgerCreateEntryByExternalIDResponse>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditBlockExpiryLedgerEntrySerializationRoundtripWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value =
            new Ledger::CreditBlockExpiryLedgerEntry()
            {
                ID = "id",
                Actor = new Ledger::CreditBlockExpiryLedgerEntryActorLedgerEntryUserActor()
                {
                    ID = "id",
                    Email = "email",
                    Name = "name",
                    Type = Ledger::CreditBlockExpiryLedgerEntryActorLedgerEntryUserActorType.User,
                },
                Amount = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditBlock = new()
                {
                    ID = "id",
                    ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Filters =
                    [
                        new()
                        {
                            Field = Ledger::AffectedBlockFilterField.PriceID,
                            Operator = Ledger::AffectedBlockFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    PerUnitCostBasis = "per_unit_cost_basis",
                },
                Currency = "currency",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                Description = "description",
                EndingBalance = 0,
                EntryStatus = Ledger::CreditBlockExpiryLedgerEntryEntryStatus.Committed,
                EntryType = Ledger::CreditBlockExpiryLedgerEntryEntryType.CreditBlockExpiry,
                LedgerSequenceNumber = 0,
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                StartingBalance = 0,
            };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Ledger::LedgerCreateEntryByExternalIDResponse>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void VoidLedgerEntrySerializationRoundtripWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value = new Ledger::VoidLedgerEntry()
        {
            ID = "id",
            Actor = new Ledger::VoidLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::VoidLedgerEntryActorLedgerEntryUserActorType.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::VoidLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::VoidLedgerEntryEntryType.Void,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
            VoidAmount = 0,
            VoidReason = "void_reason",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Ledger::LedgerCreateEntryByExternalIDResponse>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void VoidInitiatedLedgerEntrySerializationRoundtripWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value = new Ledger::VoidInitiatedLedgerEntry()
        {
            ID = "id",
            Actor = new Ledger::VoidInitiatedLedgerEntryActorLedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::VoidInitiatedLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::VoidInitiatedLedgerEntryEntryType.VoidInitiated,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            NewBlockExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StartingBalance = 0,
            VoidAmount = 0,
            VoidReason = "void_reason",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Ledger::LedgerCreateEntryByExternalIDResponse>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AmendmentLedgerEntrySerializationRoundtripWorks()
    {
        Ledger::LedgerCreateEntryByExternalIDResponse value = new Ledger::AmendmentLedgerEntry()
        {
            ID = "id",
            Actor = new Ledger::LedgerEntryUserActor()
            {
                ID = "id",
                Email = "email",
                Name = "name",
                Type = Ledger::Type.User,
            },
            Amount = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditBlock = new()
            {
                ID = "id",
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field = Ledger::AffectedBlockFilterField.PriceID,
                        Operator = Ledger::AffectedBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                PerUnitCostBasis = "per_unit_cost_basis",
            },
            Currency = "currency",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            Description = "description",
            EndingBalance = 0,
            EntryStatus = Ledger::AmendmentLedgerEntryEntryStatus.Committed,
            EntryType = Ledger::AmendmentLedgerEntryEntryType.Amendment,
            LedgerSequenceNumber = 0,
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            StartingBalance = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Ledger::LedgerCreateEntryByExternalIDResponse>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}
