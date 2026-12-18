using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class CreditBlockAccountingSyncSucceededWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                BlockID = "block_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                InvoiceID = "invoice_id",
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
            Block = new()
            {
                ID = "id",
                Balance = "balance",
                CreditBlockSource =
                    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                MaximumInitialBalance = "maximum_initial_balance",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
                Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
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
                                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                            Operator =
                                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    LicenseTypeID = "license_type_id",
                },
                CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type =
                CreditBlockAccountingSyncSucceededWebhookEventType.CreditBlockAccountingSyncSucceeded,
        };

        string expectedID = "id";
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord expectedAccountingSyncRecord =
            new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                BlockID = "block_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                InvoiceID = "invoice_id",
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            };
        CreditBlockAccountingSyncSucceededWebhookEventBlock expectedBlock = new()
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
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
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle
        > expectedPayloadStyle =
            CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Expanded;
        CreditBlockAccountingSyncSucceededWebhookEventProperties expectedProperties = new(
            "connection_type"
        );
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventType> expectedType =
            CreditBlockAccountingSyncSucceededWebhookEventType.CreditBlockAccountingSyncSucceeded;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAccountingSyncRecord, model.AccountingSyncRecord);
        Assert.Equal(expectedBlock, model.Block);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                BlockID = "block_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                InvoiceID = "invoice_id",
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
            Block = new()
            {
                ID = "id",
                Balance = "balance",
                CreditBlockSource =
                    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                MaximumInitialBalance = "maximum_initial_balance",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
                Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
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
                                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                            Operator =
                                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    LicenseTypeID = "license_type_id",
                },
                CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type =
                CreditBlockAccountingSyncSucceededWebhookEventType.CreditBlockAccountingSyncSucceeded,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                BlockID = "block_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                InvoiceID = "invoice_id",
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
            Block = new()
            {
                ID = "id",
                Balance = "balance",
                CreditBlockSource =
                    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                MaximumInitialBalance = "maximum_initial_balance",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
                Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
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
                                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                            Operator =
                                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    LicenseTypeID = "license_type_id",
                },
                CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type =
                CreditBlockAccountingSyncSucceededWebhookEventType.CreditBlockAccountingSyncSucceeded,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord expectedAccountingSyncRecord =
            new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                BlockID = "block_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                InvoiceID = "invoice_id",
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            };
        CreditBlockAccountingSyncSucceededWebhookEventBlock expectedBlock = new()
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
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
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle
        > expectedPayloadStyle =
            CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Expanded;
        CreditBlockAccountingSyncSucceededWebhookEventProperties expectedProperties = new(
            "connection_type"
        );
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventType> expectedType =
            CreditBlockAccountingSyncSucceededWebhookEventType.CreditBlockAccountingSyncSucceeded;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAccountingSyncRecord, deserialized.AccountingSyncRecord);
        Assert.Equal(expectedBlock, deserialized.Block);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                BlockID = "block_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                InvoiceID = "invoice_id",
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
            Block = new()
            {
                ID = "id",
                Balance = "balance",
                CreditBlockSource =
                    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                MaximumInitialBalance = "maximum_initial_balance",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
                Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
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
                                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                            Operator =
                                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    LicenseTypeID = "license_type_id",
                },
                CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type =
                CreditBlockAccountingSyncSucceededWebhookEventType.CreditBlockAccountingSyncSucceeded,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                BlockID = "block_id",
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                InvoiceID = "invoice_id",
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
            },
            Block = new()
            {
                ID = "id",
                Balance = "balance",
                CreditBlockSource =
                    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
                EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Filters =
                [
                    new()
                    {
                        Field =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                MaximumInitialBalance = "maximum_initial_balance",
                Metadata = new Dictionary<string, string>() { { "foo", "string" } },
                PerUnitCostBasis = "per_unit_cost_basis",
                Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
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
                                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                            Operator =
                                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                            Values = ["string"],
                        },
                    ],
                    LicenseTypeID = "license_type_id",
                },
                CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Type =
                CreditBlockAccountingSyncSucceededWebhookEventType.CreditBlockAccountingSyncSucceeded,
        };

        CreditBlockAccountingSyncSucceededWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            BlockID = "block_id",
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            InvoiceID = "invoice_id",
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
        };

        string expectedID = "id";
        string expectedCustomerID = "customer_id";
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > expectedRecordType =
            CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer;
        string expectedBlockID = "block_id";
        Dictionary<string, JsonElement> expectedErrorDetails = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        string expectedInvoiceID = "invoice_id";
        string expectedProviderCustomerID = "provider_customer_id";
        string expectedStatus = "status";
        string expectedSyncAction = "sync_action";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedRecordType, model.RecordType);
        Assert.Equal(expectedBlockID, model.BlockID);
        Assert.NotNull(model.ErrorDetails);
        Assert.Equal(expectedErrorDetails.Count, model.ErrorDetails.Count);
        foreach (var item in expectedErrorDetails)
        {
            Assert.True(model.ErrorDetails.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, model.ErrorDetails[item.Key]));
        }
        Assert.Equal(expectedInvoiceID, model.InvoiceID);
        Assert.Equal(expectedProviderCustomerID, model.ProviderCustomerID);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSyncAction, model.SyncAction);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            BlockID = "block_id",
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            InvoiceID = "invoice_id",
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            BlockID = "block_id",
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            InvoiceID = "invoice_id",
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedCustomerID = "customer_id";
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > expectedRecordType =
            CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer;
        string expectedBlockID = "block_id";
        Dictionary<string, JsonElement> expectedErrorDetails = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        string expectedInvoiceID = "invoice_id";
        string expectedProviderCustomerID = "provider_customer_id";
        string expectedStatus = "status";
        string expectedSyncAction = "sync_action";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedRecordType, deserialized.RecordType);
        Assert.Equal(expectedBlockID, deserialized.BlockID);
        Assert.NotNull(deserialized.ErrorDetails);
        Assert.Equal(expectedErrorDetails.Count, deserialized.ErrorDetails.Count);
        foreach (var item in expectedErrorDetails)
        {
            Assert.True(deserialized.ErrorDetails.TryGetValue(item.Key, out var value));

            Assert.True(JsonElement.DeepEquals(value, deserialized.ErrorDetails[item.Key]));
        }
        Assert.Equal(expectedInvoiceID, deserialized.InvoiceID);
        Assert.Equal(expectedProviderCustomerID, deserialized.ProviderCustomerID);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSyncAction, deserialized.SyncAction);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            BlockID = "block_id",
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            InvoiceID = "invoice_id",
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
        };

        Assert.Null(model.BlockID);
        Assert.False(model.RawData.ContainsKey("block_id"));
        Assert.Null(model.ErrorDetails);
        Assert.False(model.RawData.ContainsKey("error_details"));
        Assert.Null(model.InvoiceID);
        Assert.False(model.RawData.ContainsKey("invoice_id"));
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,

            BlockID = null,
            ErrorDetails = null,
            InvoiceID = null,
            ProviderCustomerID = null,
            Status = null,
            SyncAction = null,
        };

        Assert.Null(model.BlockID);
        Assert.True(model.RawData.ContainsKey("block_id"));
        Assert.Null(model.ErrorDetails);
        Assert.True(model.RawData.ContainsKey("error_details"));
        Assert.Null(model.InvoiceID);
        Assert.True(model.RawData.ContainsKey("invoice_id"));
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,

            BlockID = null,
            ErrorDetails = null,
            InvoiceID = null,
            ProviderCustomerID = null,
            Status = null,
            SyncAction = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            BlockID = "block_id",
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            InvoiceID = "invoice_id",
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
        };

        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecord copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeTest
    : TestBase
{
    [Theory]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder
    )]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block)]
    public void Validation_Works(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder
    )]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block)]
    public void SerializationRoundtrip_Works(
        CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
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
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CreditBlockAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventBlockTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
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
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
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
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource
        > expectedCreditBlockSource =
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation;
        DateTimeOffset expectedEffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<CreditBlockAccountingSyncSucceededWebhookEventBlockFilter> expectedFilters =
        [
            new()
            {
                Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                Operator =
                    CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        string expectedMaximumInitialBalance = "maximum_initial_balance";
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedPerUnitCostBasis = "per_unit_cost_basis";
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockStatus> expectedStatus =
            CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active;
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation expectedCreditAllocation =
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
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            };
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment expectedCreditCommitment =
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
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
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventBlock>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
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
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventBlock>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedBalance = "balance";
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource
        > expectedCreditBlockSource =
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation;
        DateTimeOffset expectedEffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<CreditBlockAccountingSyncSucceededWebhookEventBlockFilter> expectedFilters =
        [
            new()
            {
                Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                Operator =
                    CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                Values = ["string"],
            },
        ];
        string expectedMaximumInitialBalance = "maximum_initial_balance";
        Dictionary<string, string> expectedMetadata = new() { { "foo", "string" } };
        string expectedPerUnitCostBasis = "per_unit_cost_basis";
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockStatus> expectedStatus =
            CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active;
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation expectedCreditAllocation =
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
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            };
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment expectedCreditCommitment =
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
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
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
        };

        Assert.Null(model.CreditAllocation);
        Assert.False(model.RawData.ContainsKey("credit_allocation"));
        Assert.Null(model.CreditCommitment);
        Assert.False(model.RawData.ContainsKey("credit_commitment"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,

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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,

            CreditAllocation = null,
            CreditCommitment = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlock
        {
            ID = "id",
            Balance = "balance",
            CreditBlockSource =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation,
            EffectiveDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Filters =
            [
                new()
                {
                    Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            MaximumInitialBalance = "maximum_initial_balance",
            Metadata = new Dictionary<string, string>() { { "foo", "string" } },
            PerUnitCostBasis = "per_unit_cost_basis",
            Status = CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active,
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
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                        Operator =
                            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                        Values = ["string"],
                    },
                ],
                LicenseTypeID = "license_type_id",
            },
            CreditCommitment = new() { ID = "id", SubscriptionID = "subscription_id" },
        };

        CreditBlockAccountingSyncSucceededWebhookEventBlock copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSourceTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.TopUp)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Commitment)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Manual)]
    public void Validation_Works(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Allocation)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.TopUp)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Commitment)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource.Manual)]
    public void SerializationRoundtrip_Works(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockCreditBlockSource>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventBlockFilterTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockFilter
        {
            Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
            Operator = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
            Values = ["string"],
        };

        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField
        > expectedField = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID;
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator
        > expectedOperator =
            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes;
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockFilter
        {
            Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
            Operator = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
            Values = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventBlockFilter>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockFilter
        {
            Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
            Operator = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
            Values = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventBlockFilter>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField
        > expectedField = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID;
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator
        > expectedOperator =
            CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes;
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockFilter
        {
            Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
            Operator = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
            Values = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockFilter
        {
            Field = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID,
            Operator = CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes,
            Values = ["string"],
        };

        CreditBlockAccountingSyncSucceededWebhookEventBlockFilter copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventBlockFilterFieldTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.ItemID)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceType)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.Currency)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PricingUnitID)]
    public void Validation_Works(
        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceID)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.ItemID)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PriceType)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.Currency)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField.PricingUnitID)]
    public void SerializationRoundtrip_Works(
        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterField>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperatorTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Excludes)]
    public void Validation_Works(
        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Includes)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator.Excludes)]
    public void SerializationRoundtrip_Works(
        CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockFilterOperator>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventBlockStatusTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.PendingPayment)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Deleted)]
    public void Validation_Works(CreditBlockAccountingSyncSucceededWebhookEventBlockStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Active)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.PendingPayment)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventBlockStatus.Deleted)]
    public void SerializationRoundtrip_Works(
        CreditBlockAccountingSyncSucceededWebhookEventBlockStatus rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventBlockStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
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
        List<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter> expectedFilters =
        [
            new()
            {
                Field =
                    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                Operator =
                    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation>(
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
        List<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter> expectedFilters =
        [
            new()
            {
                Field =
                    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                Operator =
                    CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation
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
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
                    Operator =
                        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
            LicenseTypeID = "license_type_id",
        };

        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocation copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterTest
    : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter
        {
            Field =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
            Operator =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
            Values = ["string"],
        };

        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField
        > expectedField =
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID;
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator
        > expectedOperator =
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes;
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter
        {
            Field =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
            Operator =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
            Values = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter
        {
            Field =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
            Operator =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
            Values = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField
        > expectedField =
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID;
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator
        > expectedOperator =
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes;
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter
        {
            Field =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
            Operator =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
            Values = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter
        {
            Field =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID,
            Operator =
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes,
            Values = ["string"],
        };

        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilter copied = new(
            model
        );

        Assert.Equal(model, copied);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterFieldTest
    : TestBase
{
    [Theory]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.ItemID
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceType
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.Currency
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PricingUnitID
    )]
    public void Validation_Works(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceID
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.ItemID
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PriceType
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.Currency
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField.PricingUnitID
    )]
    public void SerializationRoundtrip_Works(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField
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
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterField
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperatorTest
    : TestBase
{
    [Theory]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Excludes
    )]
    public void Validation_Works(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Includes
    )]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator.Excludes
    )]
    public void SerializationRoundtrip_Works(
        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator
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
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                CreditBlockAccountingSyncSucceededWebhookEventBlockCreditAllocationFilterOperator
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitmentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment>(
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment
        {
            ID = "id",
        };

        Assert.Null(model.SubscriptionID);
        Assert.False(model.RawData.ContainsKey("subscription_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment
        {
            ID = "id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment
        {
            ID = "id",

            SubscriptionID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment
        {
            ID = "id",
            SubscriptionID = "subscription_id",
        };

        CreditBlockAccountingSyncSucceededWebhookEventBlockCreditCommitment copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Expanded)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(
        CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Expanded)]
    [InlineData(CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        string expectedConnectionType = "connection_type";

        Assert.Equal(expectedConnectionType, model.ConnectionType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEventProperties>(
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
        var model = new CreditBlockAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBlockAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        CreditBlockAccountingSyncSucceededWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBlockAccountingSyncSucceededWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventType.CreditBlockAccountingSyncSucceeded
    )]
    public void Validation_Works(CreditBlockAccountingSyncSucceededWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        CreditBlockAccountingSyncSucceededWebhookEventType.CreditBlockAccountingSyncSucceeded
    )]
    public void SerializationRoundtrip_Works(
        CreditBlockAccountingSyncSucceededWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CreditBlockAccountingSyncSucceededWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
