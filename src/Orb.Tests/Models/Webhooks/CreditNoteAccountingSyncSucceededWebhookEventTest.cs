using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;
using Models = Orb.Models;

namespace Orb.Tests.Models.Webhooks;

public class CreditNoteAccountingSyncSucceededWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditNoteAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                CreditNoteID = "credit_note_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditNote = new()
            {
                ID = "id",
                BillingEntityID = "billing_entity_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditNoteNumber = "credit_note_number",
                CreditNotePdf = "credit_note_pdf",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                InvoiceID = "invoice_id",
                LineItems =
                [
                    new()
                    {
                        ID = "id",
                        Amount = "amount",
                        ItemID = "item_id",
                        Name = "name",
                        Quantity = 0,
                        Subtotal = "subtotal",
                        TaxAmounts =
                        [
                            new()
                            {
                                Amount = "amount",
                                TaxRateDescription = "tax_rate_description",
                                TaxRatePercentage = "tax_rate_percentage",
                                TaxReason = Models::TaxReason.Taxed,
                            },
                        ],
                        Discounts =
                        [
                            new()
                            {
                                ID = "id",
                                AmountApplied = "amount_applied",
                                AppliesToPriceIds = ["string"],
                                DiscountType = Models::DiscountDiscountType.Percentage,
                                PercentageDiscount = 0,
                                AmountDiscount = "amount_discount",
                                Reason = "reason",
                            },
                        ],
                        EndTimeExclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        StartTimeInclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                MaximumAmountAdjustment = new()
                {
                    AmountApplied = "amount_applied",
                    DiscountType = Models::MaximumAmountAdjustmentDiscountType.Percentage,
                    PercentageDiscount = 0,
                    AppliesToPrices = [new() { ID = "id", Name = "name" }],
                    Reason = "reason",
                },
                Memo = "memo",
                MinimumAmountRefunded = "minimum_amount_refunded",
                Reason = Models::Reason.Duplicate,
                Subtotal = "subtotal",
                Total = "total",
                Type = Models::SharedCreditNoteType.Refund,
                VoidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Discounts =
                [
                    new()
                    {
                        AmountApplied = "amount_applied",
                        DiscountType = Models::SharedCreditNoteDiscountDiscountType.Percentage,
                        PercentageDiscount = 0,
                        AppliesToPrices = [new() { ID = "id", Name = "name" }],
                        Reason = "reason",
                    },
                ],
            },
            PayloadStyle = CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type =
                CreditNoteAccountingSyncSucceededWebhookEventType.CreditNoteAccountingSyncSucceeded,
        };

        string expectedID = "id";
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord expectedAccountingSyncRecord =
            new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                CreditNoteID = "credit_note_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Models::SharedCreditNote expectedCreditNote = new()
        {
            ID = "id",
            BillingEntityID = "billing_entity_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditNoteNumber = "credit_note_number",
            CreditNotePdf = "credit_note_pdf",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            InvoiceID = "invoice_id",
            LineItems =
            [
                new()
                {
                    ID = "id",
                    Amount = "amount",
                    ItemID = "item_id",
                    Name = "name",
                    Quantity = 0,
                    Subtotal = "subtotal",
                    TaxAmounts =
                    [
                        new()
                        {
                            Amount = "amount",
                            TaxRateDescription = "tax_rate_description",
                            TaxRatePercentage = "tax_rate_percentage",
                            TaxReason = Models::TaxReason.Taxed,
                        },
                    ],
                    Discounts =
                    [
                        new()
                        {
                            ID = "id",
                            AmountApplied = "amount_applied",
                            AppliesToPriceIds = ["string"],
                            DiscountType = Models::DiscountDiscountType.Percentage,
                            PercentageDiscount = 0,
                            AmountDiscount = "amount_discount",
                            Reason = "reason",
                        },
                    ],
                    EndTimeExclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    StartTimeInclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            MaximumAmountAdjustment = new()
            {
                AmountApplied = "amount_applied",
                DiscountType = Models::MaximumAmountAdjustmentDiscountType.Percentage,
                PercentageDiscount = 0,
                AppliesToPrices = [new() { ID = "id", Name = "name" }],
                Reason = "reason",
            },
            Memo = "memo",
            MinimumAmountRefunded = "minimum_amount_refunded",
            Reason = Models::Reason.Duplicate,
            Subtotal = "subtotal",
            Total = "total",
            Type = Models::SharedCreditNoteType.Refund,
            VoidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Discounts =
            [
                new()
                {
                    AmountApplied = "amount_applied",
                    DiscountType = Models::SharedCreditNoteDiscountDiscountType.Percentage,
                    PercentageDiscount = 0,
                    AppliesToPrices = [new() { ID = "id", Name = "name" }],
                    Reason = "reason",
                },
            ],
        };
        ApiEnum<
            string,
            CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle
        > expectedPayloadStyle = CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Expanded;
        CreditNoteAccountingSyncSucceededWebhookEventProperties expectedProperties = new(
            "connection_type"
        );
        ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventType> expectedType =
            CreditNoteAccountingSyncSucceededWebhookEventType.CreditNoteAccountingSyncSucceeded;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAccountingSyncRecord, model.AccountingSyncRecord);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreditNote, model.CreditNote);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditNoteAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                CreditNoteID = "credit_note_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditNote = new()
            {
                ID = "id",
                BillingEntityID = "billing_entity_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditNoteNumber = "credit_note_number",
                CreditNotePdf = "credit_note_pdf",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                InvoiceID = "invoice_id",
                LineItems =
                [
                    new()
                    {
                        ID = "id",
                        Amount = "amount",
                        ItemID = "item_id",
                        Name = "name",
                        Quantity = 0,
                        Subtotal = "subtotal",
                        TaxAmounts =
                        [
                            new()
                            {
                                Amount = "amount",
                                TaxRateDescription = "tax_rate_description",
                                TaxRatePercentage = "tax_rate_percentage",
                                TaxReason = Models::TaxReason.Taxed,
                            },
                        ],
                        Discounts =
                        [
                            new()
                            {
                                ID = "id",
                                AmountApplied = "amount_applied",
                                AppliesToPriceIds = ["string"],
                                DiscountType = Models::DiscountDiscountType.Percentage,
                                PercentageDiscount = 0,
                                AmountDiscount = "amount_discount",
                                Reason = "reason",
                            },
                        ],
                        EndTimeExclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        StartTimeInclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                MaximumAmountAdjustment = new()
                {
                    AmountApplied = "amount_applied",
                    DiscountType = Models::MaximumAmountAdjustmentDiscountType.Percentage,
                    PercentageDiscount = 0,
                    AppliesToPrices = [new() { ID = "id", Name = "name" }],
                    Reason = "reason",
                },
                Memo = "memo",
                MinimumAmountRefunded = "minimum_amount_refunded",
                Reason = Models::Reason.Duplicate,
                Subtotal = "subtotal",
                Total = "total",
                Type = Models::SharedCreditNoteType.Refund,
                VoidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Discounts =
                [
                    new()
                    {
                        AmountApplied = "amount_applied",
                        DiscountType = Models::SharedCreditNoteDiscountDiscountType.Percentage,
                        PercentageDiscount = 0,
                        AppliesToPrices = [new() { ID = "id", Name = "name" }],
                        Reason = "reason",
                    },
                ],
            },
            PayloadStyle = CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type =
                CreditNoteAccountingSyncSucceededWebhookEventType.CreditNoteAccountingSyncSucceeded,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditNoteAccountingSyncSucceededWebhookEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditNoteAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                CreditNoteID = "credit_note_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditNote = new()
            {
                ID = "id",
                BillingEntityID = "billing_entity_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditNoteNumber = "credit_note_number",
                CreditNotePdf = "credit_note_pdf",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                InvoiceID = "invoice_id",
                LineItems =
                [
                    new()
                    {
                        ID = "id",
                        Amount = "amount",
                        ItemID = "item_id",
                        Name = "name",
                        Quantity = 0,
                        Subtotal = "subtotal",
                        TaxAmounts =
                        [
                            new()
                            {
                                Amount = "amount",
                                TaxRateDescription = "tax_rate_description",
                                TaxRatePercentage = "tax_rate_percentage",
                                TaxReason = Models::TaxReason.Taxed,
                            },
                        ],
                        Discounts =
                        [
                            new()
                            {
                                ID = "id",
                                AmountApplied = "amount_applied",
                                AppliesToPriceIds = ["string"],
                                DiscountType = Models::DiscountDiscountType.Percentage,
                                PercentageDiscount = 0,
                                AmountDiscount = "amount_discount",
                                Reason = "reason",
                            },
                        ],
                        EndTimeExclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        StartTimeInclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                MaximumAmountAdjustment = new()
                {
                    AmountApplied = "amount_applied",
                    DiscountType = Models::MaximumAmountAdjustmentDiscountType.Percentage,
                    PercentageDiscount = 0,
                    AppliesToPrices = [new() { ID = "id", Name = "name" }],
                    Reason = "reason",
                },
                Memo = "memo",
                MinimumAmountRefunded = "minimum_amount_refunded",
                Reason = Models::Reason.Duplicate,
                Subtotal = "subtotal",
                Total = "total",
                Type = Models::SharedCreditNoteType.Refund,
                VoidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Discounts =
                [
                    new()
                    {
                        AmountApplied = "amount_applied",
                        DiscountType = Models::SharedCreditNoteDiscountDiscountType.Percentage,
                        PercentageDiscount = 0,
                        AppliesToPrices = [new() { ID = "id", Name = "name" }],
                        Reason = "reason",
                    },
                ],
            },
            PayloadStyle = CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type =
                CreditNoteAccountingSyncSucceededWebhookEventType.CreditNoteAccountingSyncSucceeded,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditNoteAccountingSyncSucceededWebhookEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord expectedAccountingSyncRecord =
            new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                CreditNoteID = "credit_note_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Models::SharedCreditNote expectedCreditNote = new()
        {
            ID = "id",
            BillingEntityID = "billing_entity_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditNoteNumber = "credit_note_number",
            CreditNotePdf = "credit_note_pdf",
            Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
            InvoiceID = "invoice_id",
            LineItems =
            [
                new()
                {
                    ID = "id",
                    Amount = "amount",
                    ItemID = "item_id",
                    Name = "name",
                    Quantity = 0,
                    Subtotal = "subtotal",
                    TaxAmounts =
                    [
                        new()
                        {
                            Amount = "amount",
                            TaxRateDescription = "tax_rate_description",
                            TaxRatePercentage = "tax_rate_percentage",
                            TaxReason = Models::TaxReason.Taxed,
                        },
                    ],
                    Discounts =
                    [
                        new()
                        {
                            ID = "id",
                            AmountApplied = "amount_applied",
                            AppliesToPriceIds = ["string"],
                            DiscountType = Models::DiscountDiscountType.Percentage,
                            PercentageDiscount = 0,
                            AmountDiscount = "amount_discount",
                            Reason = "reason",
                        },
                    ],
                    EndTimeExclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    StartTimeInclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            MaximumAmountAdjustment = new()
            {
                AmountApplied = "amount_applied",
                DiscountType = Models::MaximumAmountAdjustmentDiscountType.Percentage,
                PercentageDiscount = 0,
                AppliesToPrices = [new() { ID = "id", Name = "name" }],
                Reason = "reason",
            },
            Memo = "memo",
            MinimumAmountRefunded = "minimum_amount_refunded",
            Reason = Models::Reason.Duplicate,
            Subtotal = "subtotal",
            Total = "total",
            Type = Models::SharedCreditNoteType.Refund,
            VoidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Discounts =
            [
                new()
                {
                    AmountApplied = "amount_applied",
                    DiscountType = Models::SharedCreditNoteDiscountDiscountType.Percentage,
                    PercentageDiscount = 0,
                    AppliesToPrices = [new() { ID = "id", Name = "name" }],
                    Reason = "reason",
                },
            ],
        };
        ApiEnum<
            string,
            CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle
        > expectedPayloadStyle = CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Expanded;
        CreditNoteAccountingSyncSucceededWebhookEventProperties expectedProperties = new(
            "connection_type"
        );
        ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventType> expectedType =
            CreditNoteAccountingSyncSucceededWebhookEventType.CreditNoteAccountingSyncSucceeded;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAccountingSyncRecord, deserialized.AccountingSyncRecord);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreditNote, deserialized.CreditNote);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditNoteAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                CreditNoteID = "credit_note_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditNote = new()
            {
                ID = "id",
                BillingEntityID = "billing_entity_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditNoteNumber = "credit_note_number",
                CreditNotePdf = "credit_note_pdf",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                InvoiceID = "invoice_id",
                LineItems =
                [
                    new()
                    {
                        ID = "id",
                        Amount = "amount",
                        ItemID = "item_id",
                        Name = "name",
                        Quantity = 0,
                        Subtotal = "subtotal",
                        TaxAmounts =
                        [
                            new()
                            {
                                Amount = "amount",
                                TaxRateDescription = "tax_rate_description",
                                TaxRatePercentage = "tax_rate_percentage",
                                TaxReason = Models::TaxReason.Taxed,
                            },
                        ],
                        Discounts =
                        [
                            new()
                            {
                                ID = "id",
                                AmountApplied = "amount_applied",
                                AppliesToPriceIds = ["string"],
                                DiscountType = Models::DiscountDiscountType.Percentage,
                                PercentageDiscount = 0,
                                AmountDiscount = "amount_discount",
                                Reason = "reason",
                            },
                        ],
                        EndTimeExclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        StartTimeInclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                MaximumAmountAdjustment = new()
                {
                    AmountApplied = "amount_applied",
                    DiscountType = Models::MaximumAmountAdjustmentDiscountType.Percentage,
                    PercentageDiscount = 0,
                    AppliesToPrices = [new() { ID = "id", Name = "name" }],
                    Reason = "reason",
                },
                Memo = "memo",
                MinimumAmountRefunded = "minimum_amount_refunded",
                Reason = Models::Reason.Duplicate,
                Subtotal = "subtotal",
                Total = "total",
                Type = Models::SharedCreditNoteType.Refund,
                VoidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Discounts =
                [
                    new()
                    {
                        AmountApplied = "amount_applied",
                        DiscountType = Models::SharedCreditNoteDiscountDiscountType.Percentage,
                        PercentageDiscount = 0,
                        AppliesToPrices = [new() { ID = "id", Name = "name" }],
                        Reason = "reason",
                    },
                ],
            },
            PayloadStyle = CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type =
                CreditNoteAccountingSyncSucceededWebhookEventType.CreditNoteAccountingSyncSucceeded,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditNoteAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                CreditNoteID = "credit_note_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditNote = new()
            {
                ID = "id",
                BillingEntityID = "billing_entity_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditNoteNumber = "credit_note_number",
                CreditNotePdf = "credit_note_pdf",
                Customer = new() { ID = "id", ExternalCustomerID = "external_customer_id" },
                InvoiceID = "invoice_id",
                LineItems =
                [
                    new()
                    {
                        ID = "id",
                        Amount = "amount",
                        ItemID = "item_id",
                        Name = "name",
                        Quantity = 0,
                        Subtotal = "subtotal",
                        TaxAmounts =
                        [
                            new()
                            {
                                Amount = "amount",
                                TaxRateDescription = "tax_rate_description",
                                TaxRatePercentage = "tax_rate_percentage",
                                TaxReason = Models::TaxReason.Taxed,
                            },
                        ],
                        Discounts =
                        [
                            new()
                            {
                                ID = "id",
                                AmountApplied = "amount_applied",
                                AppliesToPriceIds = ["string"],
                                DiscountType = Models::DiscountDiscountType.Percentage,
                                PercentageDiscount = 0,
                                AmountDiscount = "amount_discount",
                                Reason = "reason",
                            },
                        ],
                        EndTimeExclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        StartTimeInclusive = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    },
                ],
                MaximumAmountAdjustment = new()
                {
                    AmountApplied = "amount_applied",
                    DiscountType = Models::MaximumAmountAdjustmentDiscountType.Percentage,
                    PercentageDiscount = 0,
                    AppliesToPrices = [new() { ID = "id", Name = "name" }],
                    Reason = "reason",
                },
                Memo = "memo",
                MinimumAmountRefunded = "minimum_amount_refunded",
                Reason = Models::Reason.Duplicate,
                Subtotal = "subtotal",
                Total = "total",
                Type = Models::SharedCreditNoteType.Refund,
                VoidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Discounts =
                [
                    new()
                    {
                        AmountApplied = "amount_applied",
                        DiscountType = Models::SharedCreditNoteDiscountDiscountType.Percentage,
                        PercentageDiscount = 0,
                        AppliesToPrices = [new() { ID = "id", Name = "name" }],
                        Reason = "reason",
                    },
                ],
            },
            PayloadStyle = CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type =
                CreditNoteAccountingSyncSucceededWebhookEventType.CreditNoteAccountingSyncSucceeded,
        };

        CreditNoteAccountingSyncSucceededWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            CreditNoteID = "credit_note_id",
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
            CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > expectedRecordType =
            CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer;
        string expectedCreditNoteID = "credit_note_id";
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
        Assert.Equal(expectedCreditNoteID, model.CreditNoteID);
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
        var model = new CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            CreditNoteID = "credit_note_id",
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
            JsonSerializer.Deserialize<CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            CreditNoteID = "credit_note_id",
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
            JsonSerializer.Deserialize<CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedCustomerID = "customer_id";
        ApiEnum<
            string,
            CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > expectedRecordType =
            CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer;
        string expectedCreditNoteID = "credit_note_id";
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
        Assert.Equal(expectedCreditNoteID, deserialized.CreditNoteID);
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
        var model = new CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            CreditNoteID = "credit_note_id",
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
        var model = new CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
        };

        Assert.Null(model.CreditNoteID);
        Assert.False(model.RawData.ContainsKey("credit_note_id"));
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
        var model = new CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,

            CreditNoteID = null,
            ErrorDetails = null,
            ProviderCustomerID = null,
            Status = null,
            SyncAction = null,
        };

        Assert.Null(model.CreditNoteID);
        Assert.True(model.RawData.ContainsKey("credit_note_id"));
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
        var model = new CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,

            CreditNoteID = null,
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
        var model = new CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            CreditNoteID = "credit_note_id",
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
        };

        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeTest
    : TestBase
{
    [Theory]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer
    )]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice
    )]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction
    )]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction
    )]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote
    )]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription
    )]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder
    )]
    [InlineData(CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block)]
    public void Validation_Works(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer
    )]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice
    )]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction
    )]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction
    )]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote
    )]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription
    )]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder
    )]
    [InlineData(CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block)]
    public void SerializationRoundtrip_Works(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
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
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditNoteAccountingSyncSucceededWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Expanded)]
    [InlineData(CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Expanded)]
    [InlineData(CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditNoteAccountingSyncSucceededWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditNoteAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        string expectedConnectionType = "connection_type";

        Assert.Equal(expectedConnectionType, model.ConnectionType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditNoteAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditNoteAccountingSyncSucceededWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditNoteAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditNoteAccountingSyncSucceededWebhookEventProperties>(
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
        var model = new CreditNoteAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditNoteAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        CreditNoteAccountingSyncSucceededWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditNoteAccountingSyncSucceededWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventType.CreditNoteAccountingSyncSucceeded
    )]
    public void Validation_Works(CreditNoteAccountingSyncSucceededWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CreditNoteAccountingSyncSucceededWebhookEventType.CreditNoteAccountingSyncSucceeded
    )]
    public void SerializationRoundtrip_Works(
        CreditNoteAccountingSyncSucceededWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
