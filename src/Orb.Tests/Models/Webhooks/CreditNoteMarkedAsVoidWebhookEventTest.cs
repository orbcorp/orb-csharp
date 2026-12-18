using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;
using Models = Orb.Models;

namespace Orb.Tests.Models.Webhooks;

public class CreditNoteMarkedAsVoidWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditNoteMarkedAsVoidWebhookEvent
        {
            ID = "id",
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
            PayloadStyle = CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Expanded,
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = CreditNoteMarkedAsVoidWebhookEventType.CreditNoteMarkedAsVoid,
        };

        string expectedID = "id";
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
        ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventPayloadStyle> expectedPayloadStyle =
            CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Expanded;
        JsonElement expectedProperties = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventType> expectedType =
            CreditNoteMarkedAsVoidWebhookEventType.CreditNoteMarkedAsVoid;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreditNote, model.CreditNote);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.True(JsonElement.DeepEquals(expectedProperties, model.Properties));
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditNoteMarkedAsVoidWebhookEvent
        {
            ID = "id",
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
            PayloadStyle = CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Expanded,
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = CreditNoteMarkedAsVoidWebhookEventType.CreditNoteMarkedAsVoid,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditNoteMarkedAsVoidWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditNoteMarkedAsVoidWebhookEvent
        {
            ID = "id",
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
            PayloadStyle = CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Expanded,
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = CreditNoteMarkedAsVoidWebhookEventType.CreditNoteMarkedAsVoid,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditNoteMarkedAsVoidWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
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
        ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventPayloadStyle> expectedPayloadStyle =
            CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Expanded;
        JsonElement expectedProperties = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventType> expectedType =
            CreditNoteMarkedAsVoidWebhookEventType.CreditNoteMarkedAsVoid;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreditNote, deserialized.CreditNote);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.True(JsonElement.DeepEquals(expectedProperties, deserialized.Properties));
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditNoteMarkedAsVoidWebhookEvent
        {
            ID = "id",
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
            PayloadStyle = CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Expanded,
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = CreditNoteMarkedAsVoidWebhookEventType.CreditNoteMarkedAsVoid,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditNoteMarkedAsVoidWebhookEvent
        {
            ID = "id",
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
            PayloadStyle = CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Expanded,
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = CreditNoteMarkedAsVoidWebhookEventType.CreditNoteMarkedAsVoid,
        };

        CreditNoteMarkedAsVoidWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditNoteMarkedAsVoidWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Expanded)]
    [InlineData(CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(CreditNoteMarkedAsVoidWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Expanded)]
    [InlineData(CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        CreditNoteMarkedAsVoidWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditNoteMarkedAsVoidWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(CreditNoteMarkedAsVoidWebhookEventType.CreditNoteMarkedAsVoid)]
    public void Validation_Works(CreditNoteMarkedAsVoidWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditNoteMarkedAsVoidWebhookEventType.CreditNoteMarkedAsVoid)]
    public void SerializationRoundtrip_Works(CreditNoteMarkedAsVoidWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
