using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Invoices;
using Models = Orb.Models;

namespace Orb.Tests.Models.Invoices;

public class InvoiceCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new InvoiceCreateParams
        {
            Currency = "USD",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new()
                {
                    EndDate = "2023-09-22",
                    ItemID = "4khy3nwzktxv7",
                    ModelType = ModelType.Unit,
                    Name = "Line Item Name",
                    Quantity = 1,
                    StartDate = "2023-09-22",
                    UnitConfig = new()
                    {
                        UnitAmount = "unit_amount",
                        Prorated = true,
                        ScalingFactor = 0,
                    },
                },
            ],
            AutoCollection = true,
            BillingEntityID = "billing_entity_id",
            CustomerID = "4khy3nwzktxv7",
            Discount = new Models::PercentageDiscount()
            {
                DiscountType = Models::PercentageDiscountDiscountType.Percentage,
                PercentageDiscountValue = 0.15,
                AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                Filters =
                [
                    new()
                    {
                        Field = Models::PercentageDiscountFilterField.PriceID,
                        Operator = Models::PercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                Reason = "reason",
            },
            DueDate = "2025-09-22",
            ExternalBillingEntityID = "external_billing_entity_id",
            ExternalCustomerID = "external-customer-id",
            Memo = "An optional memo for my invoice.",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            NetTerms = 0,
            TaxDate = "2026-12-01",
            WillAutoIssue = false,
        };

        string expectedCurrency = "USD";
        DateTimeOffset expectedInvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<LineItem> expectedLineItems =
        [
            new()
            {
                EndDate = "2023-09-22",
                ItemID = "4khy3nwzktxv7",
                ModelType = ModelType.Unit,
                Name = "Line Item Name",
                Quantity = 1,
                StartDate = "2023-09-22",
                UnitConfig = new()
                {
                    UnitAmount = "unit_amount",
                    Prorated = true,
                    ScalingFactor = 0,
                },
            },
        ];
        bool expectedAutoCollection = true;
        string expectedBillingEntityID = "billing_entity_id";
        string expectedCustomerID = "4khy3nwzktxv7";
        Models::SharedDiscount expectedDiscount = new Models::PercentageDiscount()
        {
            DiscountType = Models::PercentageDiscountDiscountType.Percentage,
            PercentageDiscountValue = 0.15,
            AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
            Filters =
            [
                new()
                {
                    Field = Models::PercentageDiscountFilterField.PriceID,
                    Operator = Models::PercentageDiscountFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            Reason = "reason",
        };
        DueDate expectedDueDate = "2025-09-22";
        string expectedExternalBillingEntityID = "external_billing_entity_id";
        string expectedExternalCustomerID = "external-customer-id";
        string expectedMemo = "An optional memo for my invoice.";
        Dictionary<string, string?> expectedMetadata = new() { { "foo", "string" } };
        long expectedNetTerms = 0;
        string expectedTaxDate = "2026-12-01";
        bool expectedWillAutoIssue = false;

        Assert.Equal(expectedCurrency, parameters.Currency);
        Assert.Equal(expectedInvoiceDate, parameters.InvoiceDate);
        Assert.Equal(expectedLineItems.Count, parameters.LineItems.Count);
        for (int i = 0; i < expectedLineItems.Count; i++)
        {
            Assert.Equal(expectedLineItems[i], parameters.LineItems[i]);
        }
        Assert.Equal(expectedAutoCollection, parameters.AutoCollection);
        Assert.Equal(expectedBillingEntityID, parameters.BillingEntityID);
        Assert.Equal(expectedCustomerID, parameters.CustomerID);
        Assert.Equal(expectedDiscount, parameters.Discount);
        Assert.Equal(expectedDueDate, parameters.DueDate);
        Assert.Equal(expectedExternalBillingEntityID, parameters.ExternalBillingEntityID);
        Assert.Equal(expectedExternalCustomerID, parameters.ExternalCustomerID);
        Assert.Equal(expectedMemo, parameters.Memo);
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedNetTerms, parameters.NetTerms);
        Assert.Equal(expectedTaxDate, parameters.TaxDate);
        Assert.Equal(expectedWillAutoIssue, parameters.WillAutoIssue);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new InvoiceCreateParams
        {
            Currency = "USD",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new()
                {
                    EndDate = "2023-09-22",
                    ItemID = "4khy3nwzktxv7",
                    ModelType = ModelType.Unit,
                    Name = "Line Item Name",
                    Quantity = 1,
                    StartDate = "2023-09-22",
                    UnitConfig = new()
                    {
                        UnitAmount = "unit_amount",
                        Prorated = true,
                        ScalingFactor = 0,
                    },
                },
            ],
            AutoCollection = true,
            BillingEntityID = "billing_entity_id",
            CustomerID = "4khy3nwzktxv7",
            Discount = new Models::PercentageDiscount()
            {
                DiscountType = Models::PercentageDiscountDiscountType.Percentage,
                PercentageDiscountValue = 0.15,
                AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                Filters =
                [
                    new()
                    {
                        Field = Models::PercentageDiscountFilterField.PriceID,
                        Operator = Models::PercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                Reason = "reason",
            },
            DueDate = "2025-09-22",
            ExternalBillingEntityID = "external_billing_entity_id",
            ExternalCustomerID = "external-customer-id",
            Memo = "An optional memo for my invoice.",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            NetTerms = 0,
            TaxDate = "2026-12-01",
        };

        Assert.Null(parameters.WillAutoIssue);
        Assert.False(parameters.RawBodyData.ContainsKey("will_auto_issue"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new InvoiceCreateParams
        {
            Currency = "USD",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new()
                {
                    EndDate = "2023-09-22",
                    ItemID = "4khy3nwzktxv7",
                    ModelType = ModelType.Unit,
                    Name = "Line Item Name",
                    Quantity = 1,
                    StartDate = "2023-09-22",
                    UnitConfig = new()
                    {
                        UnitAmount = "unit_amount",
                        Prorated = true,
                        ScalingFactor = 0,
                    },
                },
            ],
            AutoCollection = true,
            BillingEntityID = "billing_entity_id",
            CustomerID = "4khy3nwzktxv7",
            Discount = new Models::PercentageDiscount()
            {
                DiscountType = Models::PercentageDiscountDiscountType.Percentage,
                PercentageDiscountValue = 0.15,
                AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                Filters =
                [
                    new()
                    {
                        Field = Models::PercentageDiscountFilterField.PriceID,
                        Operator = Models::PercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                Reason = "reason",
            },
            DueDate = "2025-09-22",
            ExternalBillingEntityID = "external_billing_entity_id",
            ExternalCustomerID = "external-customer-id",
            Memo = "An optional memo for my invoice.",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            NetTerms = 0,
            TaxDate = "2026-12-01",

            // Null should be interpreted as omitted for these properties
            WillAutoIssue = null,
        };

        Assert.Null(parameters.WillAutoIssue);
        Assert.False(parameters.RawBodyData.ContainsKey("will_auto_issue"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new InvoiceCreateParams
        {
            Currency = "USD",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new()
                {
                    EndDate = "2023-09-22",
                    ItemID = "4khy3nwzktxv7",
                    ModelType = ModelType.Unit,
                    Name = "Line Item Name",
                    Quantity = 1,
                    StartDate = "2023-09-22",
                    UnitConfig = new()
                    {
                        UnitAmount = "unit_amount",
                        Prorated = true,
                        ScalingFactor = 0,
                    },
                },
            ],
            WillAutoIssue = false,
        };

        Assert.Null(parameters.AutoCollection);
        Assert.False(parameters.RawBodyData.ContainsKey("auto_collection"));
        Assert.Null(parameters.BillingEntityID);
        Assert.False(parameters.RawBodyData.ContainsKey("billing_entity_id"));
        Assert.Null(parameters.CustomerID);
        Assert.False(parameters.RawBodyData.ContainsKey("customer_id"));
        Assert.Null(parameters.Discount);
        Assert.False(parameters.RawBodyData.ContainsKey("discount"));
        Assert.Null(parameters.DueDate);
        Assert.False(parameters.RawBodyData.ContainsKey("due_date"));
        Assert.Null(parameters.ExternalBillingEntityID);
        Assert.False(parameters.RawBodyData.ContainsKey("external_billing_entity_id"));
        Assert.Null(parameters.ExternalCustomerID);
        Assert.False(parameters.RawBodyData.ContainsKey("external_customer_id"));
        Assert.Null(parameters.Memo);
        Assert.False(parameters.RawBodyData.ContainsKey("memo"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.NetTerms);
        Assert.False(parameters.RawBodyData.ContainsKey("net_terms"));
        Assert.Null(parameters.TaxDate);
        Assert.False(parameters.RawBodyData.ContainsKey("tax_date"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new InvoiceCreateParams
        {
            Currency = "USD",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new()
                {
                    EndDate = "2023-09-22",
                    ItemID = "4khy3nwzktxv7",
                    ModelType = ModelType.Unit,
                    Name = "Line Item Name",
                    Quantity = 1,
                    StartDate = "2023-09-22",
                    UnitConfig = new()
                    {
                        UnitAmount = "unit_amount",
                        Prorated = true,
                        ScalingFactor = 0,
                    },
                },
            ],
            WillAutoIssue = false,

            AutoCollection = null,
            BillingEntityID = null,
            CustomerID = null,
            Discount = null,
            DueDate = null,
            ExternalBillingEntityID = null,
            ExternalCustomerID = null,
            Memo = null,
            Metadata = null,
            NetTerms = null,
            TaxDate = null,
        };

        Assert.Null(parameters.AutoCollection);
        Assert.True(parameters.RawBodyData.ContainsKey("auto_collection"));
        Assert.Null(parameters.BillingEntityID);
        Assert.True(parameters.RawBodyData.ContainsKey("billing_entity_id"));
        Assert.Null(parameters.CustomerID);
        Assert.True(parameters.RawBodyData.ContainsKey("customer_id"));
        Assert.Null(parameters.Discount);
        Assert.True(parameters.RawBodyData.ContainsKey("discount"));
        Assert.Null(parameters.DueDate);
        Assert.True(parameters.RawBodyData.ContainsKey("due_date"));
        Assert.Null(parameters.ExternalBillingEntityID);
        Assert.True(parameters.RawBodyData.ContainsKey("external_billing_entity_id"));
        Assert.Null(parameters.ExternalCustomerID);
        Assert.True(parameters.RawBodyData.ContainsKey("external_customer_id"));
        Assert.Null(parameters.Memo);
        Assert.True(parameters.RawBodyData.ContainsKey("memo"));
        Assert.Null(parameters.Metadata);
        Assert.True(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.NetTerms);
        Assert.True(parameters.RawBodyData.ContainsKey("net_terms"));
        Assert.Null(parameters.TaxDate);
        Assert.True(parameters.RawBodyData.ContainsKey("tax_date"));
    }

    [Fact]
    public void Url_Works()
    {
        InvoiceCreateParams parameters = new()
        {
            Currency = "USD",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new()
                {
                    EndDate = "2023-09-22",
                    ItemID = "4khy3nwzktxv7",
                    ModelType = ModelType.Unit,
                    Name = "Line Item Name",
                    Quantity = 1,
                    StartDate = "2023-09-22",
                    UnitConfig = new()
                    {
                        UnitAmount = "unit_amount",
                        Prorated = true,
                        ScalingFactor = 0,
                    },
                },
            ],
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/invoices"), url));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new InvoiceCreateParams
        {
            Currency = "USD",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new()
                {
                    EndDate = "2023-09-22",
                    ItemID = "4khy3nwzktxv7",
                    ModelType = ModelType.Unit,
                    Name = "Line Item Name",
                    Quantity = 1,
                    StartDate = "2023-09-22",
                    UnitConfig = new()
                    {
                        UnitAmount = "unit_amount",
                        Prorated = true,
                        ScalingFactor = 0,
                    },
                },
            ],
            AutoCollection = true,
            BillingEntityID = "billing_entity_id",
            CustomerID = "4khy3nwzktxv7",
            Discount = new Models::PercentageDiscount()
            {
                DiscountType = Models::PercentageDiscountDiscountType.Percentage,
                PercentageDiscountValue = 0.15,
                AppliesToPriceIds = ["h74gfhdjvn7ujokd", "7hfgtgjnbvc3ujkl"],
                Filters =
                [
                    new()
                    {
                        Field = Models::PercentageDiscountFilterField.PriceID,
                        Operator = Models::PercentageDiscountFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                Reason = "reason",
            },
            DueDate = "2025-09-22",
            ExternalBillingEntityID = "external_billing_entity_id",
            ExternalCustomerID = "external-customer-id",
            Memo = "An optional memo for my invoice.",
            Metadata = new Dictionary<string, string?>() { { "foo", "string" } },
            NetTerms = 0,
            TaxDate = "2026-12-01",
            WillAutoIssue = false,
        };

        InvoiceCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class LineItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new LineItem
        {
            EndDate = "2023-09-22",
            ItemID = "4khy3nwzktxv7",
            ModelType = ModelType.Unit,
            Name = "Line Item Name",
            Quantity = 1,
            StartDate = "2023-09-22",
            UnitConfig = new()
            {
                UnitAmount = "unit_amount",
                Prorated = true,
                ScalingFactor = 0,
            },
        };

        string expectedEndDate = "2023-09-22";
        string expectedItemID = "4khy3nwzktxv7";
        ApiEnum<string, ModelType> expectedModelType = ModelType.Unit;
        string expectedName = "Line Item Name";
        double expectedQuantity = 1;
        string expectedStartDate = "2023-09-22";
        Models::UnitConfig expectedUnitConfig = new()
        {
            UnitAmount = "unit_amount",
            Prorated = true,
            ScalingFactor = 0,
        };

        Assert.Equal(expectedEndDate, model.EndDate);
        Assert.Equal(expectedItemID, model.ItemID);
        Assert.Equal(expectedModelType, model.ModelType);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedQuantity, model.Quantity);
        Assert.Equal(expectedStartDate, model.StartDate);
        Assert.Equal(expectedUnitConfig, model.UnitConfig);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new LineItem
        {
            EndDate = "2023-09-22",
            ItemID = "4khy3nwzktxv7",
            ModelType = ModelType.Unit,
            Name = "Line Item Name",
            Quantity = 1,
            StartDate = "2023-09-22",
            UnitConfig = new()
            {
                UnitAmount = "unit_amount",
                Prorated = true,
                ScalingFactor = 0,
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<LineItem>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new LineItem
        {
            EndDate = "2023-09-22",
            ItemID = "4khy3nwzktxv7",
            ModelType = ModelType.Unit,
            Name = "Line Item Name",
            Quantity = 1,
            StartDate = "2023-09-22",
            UnitConfig = new()
            {
                UnitAmount = "unit_amount",
                Prorated = true,
                ScalingFactor = 0,
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<LineItem>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedEndDate = "2023-09-22";
        string expectedItemID = "4khy3nwzktxv7";
        ApiEnum<string, ModelType> expectedModelType = ModelType.Unit;
        string expectedName = "Line Item Name";
        double expectedQuantity = 1;
        string expectedStartDate = "2023-09-22";
        Models::UnitConfig expectedUnitConfig = new()
        {
            UnitAmount = "unit_amount",
            Prorated = true,
            ScalingFactor = 0,
        };

        Assert.Equal(expectedEndDate, deserialized.EndDate);
        Assert.Equal(expectedItemID, deserialized.ItemID);
        Assert.Equal(expectedModelType, deserialized.ModelType);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedQuantity, deserialized.Quantity);
        Assert.Equal(expectedStartDate, deserialized.StartDate);
        Assert.Equal(expectedUnitConfig, deserialized.UnitConfig);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new LineItem
        {
            EndDate = "2023-09-22",
            ItemID = "4khy3nwzktxv7",
            ModelType = ModelType.Unit,
            Name = "Line Item Name",
            Quantity = 1,
            StartDate = "2023-09-22",
            UnitConfig = new()
            {
                UnitAmount = "unit_amount",
                Prorated = true,
                ScalingFactor = 0,
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new LineItem
        {
            EndDate = "2023-09-22",
            ItemID = "4khy3nwzktxv7",
            ModelType = ModelType.Unit,
            Name = "Line Item Name",
            Quantity = 1,
            StartDate = "2023-09-22",
            UnitConfig = new()
            {
                UnitAmount = "unit_amount",
                Prorated = true,
                ScalingFactor = 0,
            },
        };

        LineItem copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ModelTypeTest : TestBase
{
    [Theory]
    [InlineData(ModelType.Unit)]
    public void Validation_Works(ModelType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ModelType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ModelType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ModelType.Unit)]
    public void SerializationRoundtrip_Works(ModelType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ModelType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ModelType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ModelType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ModelType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class DueDateTest : TestBase
{
    [Fact]
    public void DateValidationWorks()
    {
        DueDate value = "2019-12-27";
        value.Validate();
    }

    [Fact]
    public void DateTimeValidationWorks()
    {
        DueDate value = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        value.Validate();
    }

    [Fact]
    public void DateSerializationRoundtripWorks()
    {
        DueDate value = "2019-12-27";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DueDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DateTimeSerializationRoundtripWorks()
    {
        DueDate value = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DueDate>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
