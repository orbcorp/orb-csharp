using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class TransactionAccountingSyncSucceededWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
                TransactionRecordID = "transaction_record_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Transaction = new()
            {
                ID = "id",
                Amount = "amount",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentProvider =
                    TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe,
                PaymentProviderID = "payment_provider_id",
                ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                Succeeded = true,
            },
            Type =
                TransactionAccountingSyncSucceededWebhookEventType.TransactionAccountingSyncSucceeded,
        };

        string expectedID = "id";
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord expectedAccountingSyncRecord =
            new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
                TransactionRecordID = "transaction_record_id",
            };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            TransactionAccountingSyncSucceededWebhookEventPayloadStyle
        > expectedPayloadStyle =
            TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Expanded;
        TransactionAccountingSyncSucceededWebhookEventProperties expectedProperties = new(
            "connection_type"
        );
        TransactionAccountingSyncSucceededWebhookEventTransaction expectedTransaction = new()
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider =
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };
        ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventType> expectedType =
            TransactionAccountingSyncSucceededWebhookEventType.TransactionAccountingSyncSucceeded;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAccountingSyncRecord, model.AccountingSyncRecord);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedTransaction, model.Transaction);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
                TransactionRecordID = "transaction_record_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Transaction = new()
            {
                ID = "id",
                Amount = "amount",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentProvider =
                    TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe,
                PaymentProviderID = "payment_provider_id",
                ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                Succeeded = true,
            },
            Type =
                TransactionAccountingSyncSucceededWebhookEventType.TransactionAccountingSyncSucceeded,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TransactionAccountingSyncSucceededWebhookEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
                TransactionRecordID = "transaction_record_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Transaction = new()
            {
                ID = "id",
                Amount = "amount",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentProvider =
                    TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe,
                PaymentProviderID = "payment_provider_id",
                ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                Succeeded = true,
            },
            Type =
                TransactionAccountingSyncSucceededWebhookEventType.TransactionAccountingSyncSucceeded,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TransactionAccountingSyncSucceededWebhookEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord expectedAccountingSyncRecord =
            new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
                TransactionRecordID = "transaction_record_id",
            };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            TransactionAccountingSyncSucceededWebhookEventPayloadStyle
        > expectedPayloadStyle =
            TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Expanded;
        TransactionAccountingSyncSucceededWebhookEventProperties expectedProperties = new(
            "connection_type"
        );
        TransactionAccountingSyncSucceededWebhookEventTransaction expectedTransaction = new()
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider =
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };
        ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventType> expectedType =
            TransactionAccountingSyncSucceededWebhookEventType.TransactionAccountingSyncSucceeded;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAccountingSyncRecord, deserialized.AccountingSyncRecord);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedTransaction, deserialized.Transaction);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
                TransactionRecordID = "transaction_record_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Transaction = new()
            {
                ID = "id",
                Amount = "amount",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentProvider =
                    TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe,
                PaymentProviderID = "payment_provider_id",
                ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                Succeeded = true,
            },
            Type =
                TransactionAccountingSyncSucceededWebhookEventType.TransactionAccountingSyncSucceeded,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
                ErrorDetails = new Dictionary<string, JsonElement>()
                {
                    { "foo", JsonSerializer.SerializeToElement("bar") },
                },
                ProviderCustomerID = "provider_customer_id",
                Status = "status",
                SyncAction = "sync_action",
                TransactionRecordID = "transaction_record_id",
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            Properties = new("connection_type"),
            Transaction = new()
            {
                ID = "id",
                Amount = "amount",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentProvider =
                    TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe,
                PaymentProviderID = "payment_provider_id",
                ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                Succeeded = true,
            },
            Type =
                TransactionAccountingSyncSucceededWebhookEventType.TransactionAccountingSyncSucceeded,
        };

        TransactionAccountingSyncSucceededWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
            TransactionRecordID = "transaction_record_id",
        };

        string expectedID = "id";
        string expectedCustomerID = "customer_id";
        ApiEnum<
            string,
            TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > expectedRecordType =
            TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer;
        Dictionary<string, JsonElement> expectedErrorDetails = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        string expectedProviderCustomerID = "provider_customer_id";
        string expectedStatus = "status";
        string expectedSyncAction = "sync_action";
        string expectedTransactionRecordID = "transaction_record_id";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedRecordType, model.RecordType);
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
        Assert.Equal(expectedTransactionRecordID, model.TransactionRecordID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
            TransactionRecordID = "transaction_record_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
            TransactionRecordID = "transaction_record_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedCustomerID = "customer_id";
        ApiEnum<
            string,
            TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > expectedRecordType =
            TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer;
        Dictionary<string, JsonElement> expectedErrorDetails = new()
        {
            { "foo", JsonSerializer.SerializeToElement("bar") },
        };
        string expectedProviderCustomerID = "provider_customer_id";
        string expectedStatus = "status";
        string expectedSyncAction = "sync_action";
        string expectedTransactionRecordID = "transaction_record_id";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedRecordType, deserialized.RecordType);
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
        Assert.Equal(expectedTransactionRecordID, deserialized.TransactionRecordID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
            TransactionRecordID = "transaction_record_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
        };

        Assert.Null(model.ErrorDetails);
        Assert.False(model.RawData.ContainsKey("error_details"));
        Assert.Null(model.ProviderCustomerID);
        Assert.False(model.RawData.ContainsKey("provider_customer_id"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
        Assert.Null(model.SyncAction);
        Assert.False(model.RawData.ContainsKey("sync_action"));
        Assert.Null(model.TransactionRecordID);
        Assert.False(model.RawData.ContainsKey("transaction_record_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,

            ErrorDetails = null,
            ProviderCustomerID = null,
            Status = null,
            SyncAction = null,
            TransactionRecordID = null,
        };

        Assert.Null(model.ErrorDetails);
        Assert.True(model.RawData.ContainsKey("error_details"));
        Assert.Null(model.ProviderCustomerID);
        Assert.True(model.RawData.ContainsKey("provider_customer_id"));
        Assert.Null(model.Status);
        Assert.True(model.RawData.ContainsKey("status"));
        Assert.Null(model.SyncAction);
        Assert.True(model.RawData.ContainsKey("sync_action"));
        Assert.Null(model.TransactionRecordID);
        Assert.True(model.RawData.ContainsKey("transaction_record_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,

            ErrorDetails = null,
            ProviderCustomerID = null,
            Status = null,
            SyncAction = null,
            TransactionRecordID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
            TransactionRecordID = "transaction_record_id",
        };

        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeTest
    : TestBase
{
    [Theory]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer
    )]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice
    )]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction
    )]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction
    )]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote
    )]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription
    )]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder
    )]
    [InlineData(TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block)]
    public void Validation_Works(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer
    )]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice
    )]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction
    )]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction
    )]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote
    )]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription
    )]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder
    )]
    [InlineData(TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block)]
    public void SerializationRoundtrip_Works(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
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
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TransactionAccountingSyncSucceededWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Expanded)]
    [InlineData(TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(
        TransactionAccountingSyncSucceededWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventPayloadStyle> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Expanded)]
    [InlineData(TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        TransactionAccountingSyncSucceededWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventPayloadStyle> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TransactionAccountingSyncSucceededWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        string expectedConnectionType = "connection_type";

        Assert.Equal(expectedConnectionType, model.ConnectionType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TransactionAccountingSyncSucceededWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TransactionAccountingSyncSucceededWebhookEventProperties>(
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
        var model = new TransactionAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventProperties
        {
            ConnectionType = "connection_type",
        };

        TransactionAccountingSyncSucceededWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TransactionAccountingSyncSucceededWebhookEventTransactionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventTransaction
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider =
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };

        string expectedID = "id";
        string expectedAmount = "amount";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider
        > expectedPaymentProvider =
            TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe;
        string expectedPaymentProviderID = "payment_provider_id";
        string expectedReceiptPdf =
            "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb";
        bool expectedSucceeded = true;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPaymentProvider, model.PaymentProvider);
        Assert.Equal(expectedPaymentProviderID, model.PaymentProviderID);
        Assert.Equal(expectedReceiptPdf, model.ReceiptPdf);
        Assert.Equal(expectedSucceeded, model.Succeeded);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventTransaction
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider =
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TransactionAccountingSyncSucceededWebhookEventTransaction>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventTransaction
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider =
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TransactionAccountingSyncSucceededWebhookEventTransaction>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedAmount = "amount";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<
            string,
            TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider
        > expectedPaymentProvider =
            TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe;
        string expectedPaymentProviderID = "payment_provider_id";
        string expectedReceiptPdf =
            "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb";
        bool expectedSucceeded = true;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPaymentProvider, deserialized.PaymentProvider);
        Assert.Equal(expectedPaymentProviderID, deserialized.PaymentProviderID);
        Assert.Equal(expectedReceiptPdf, deserialized.ReceiptPdf);
        Assert.Equal(expectedSucceeded, deserialized.Succeeded);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventTransaction
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider =
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TransactionAccountingSyncSucceededWebhookEventTransaction
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider =
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };

        TransactionAccountingSyncSucceededWebhookEventTransaction copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProviderTest : TestBase
{
    [Theory]
    [InlineData(TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe)]
    [InlineData(TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Adyen)]
    public void Validation_Works(
        TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe)]
    [InlineData(TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Adyen)]
    public void SerializationRoundtrip_Works(
        TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider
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
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TransactionAccountingSyncSucceededWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventType.TransactionAccountingSyncSucceeded
    )]
    public void Validation_Works(TransactionAccountingSyncSucceededWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        TransactionAccountingSyncSucceededWebhookEventType.TransactionAccountingSyncSucceeded
    )]
    public void SerializationRoundtrip_Works(
        TransactionAccountingSyncSucceededWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
