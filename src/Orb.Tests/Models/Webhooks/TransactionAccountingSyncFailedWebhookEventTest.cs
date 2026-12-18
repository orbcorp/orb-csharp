using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class TransactionAccountingSyncFailedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TransactionAccountingSyncFailedWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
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
            PayloadStyle = TransactionAccountingSyncFailedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ConnectionType = "connection_type",
                FailureReason = "failure_reason",
            },
            Transaction = new()
            {
                ID = "id",
                Amount = "amount",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentProvider = TransactionPaymentProvider.Stripe,
                PaymentProviderID = "payment_provider_id",
                ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                Succeeded = true,
            },
            Type = TransactionAccountingSyncFailedWebhookEventType.TransactionAccountingSyncFailed,
        };

        string expectedID = "id";
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord expectedAccountingSyncRecord =
            new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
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
            TransactionAccountingSyncFailedWebhookEventPayloadStyle
        > expectedPayloadStyle = TransactionAccountingSyncFailedWebhookEventPayloadStyle.Expanded;
        TransactionAccountingSyncFailedWebhookEventProperties expectedProperties = new()
        {
            ConnectionType = "connection_type",
            FailureReason = "failure_reason",
        };
        Transaction expectedTransaction = new()
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider = TransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };
        ApiEnum<string, TransactionAccountingSyncFailedWebhookEventType> expectedType =
            TransactionAccountingSyncFailedWebhookEventType.TransactionAccountingSyncFailed;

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
        var model = new TransactionAccountingSyncFailedWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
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
            PayloadStyle = TransactionAccountingSyncFailedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ConnectionType = "connection_type",
                FailureReason = "failure_reason",
            },
            Transaction = new()
            {
                ID = "id",
                Amount = "amount",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentProvider = TransactionPaymentProvider.Stripe,
                PaymentProviderID = "payment_provider_id",
                ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                Succeeded = true,
            },
            Type = TransactionAccountingSyncFailedWebhookEventType.TransactionAccountingSyncFailed,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TransactionAccountingSyncFailedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TransactionAccountingSyncFailedWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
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
            PayloadStyle = TransactionAccountingSyncFailedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ConnectionType = "connection_type",
                FailureReason = "failure_reason",
            },
            Transaction = new()
            {
                ID = "id",
                Amount = "amount",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentProvider = TransactionPaymentProvider.Stripe,
                PaymentProviderID = "payment_provider_id",
                ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                Succeeded = true,
            },
            Type = TransactionAccountingSyncFailedWebhookEventType.TransactionAccountingSyncFailed,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TransactionAccountingSyncFailedWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord expectedAccountingSyncRecord =
            new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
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
            TransactionAccountingSyncFailedWebhookEventPayloadStyle
        > expectedPayloadStyle = TransactionAccountingSyncFailedWebhookEventPayloadStyle.Expanded;
        TransactionAccountingSyncFailedWebhookEventProperties expectedProperties = new()
        {
            ConnectionType = "connection_type",
            FailureReason = "failure_reason",
        };
        Transaction expectedTransaction = new()
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider = TransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };
        ApiEnum<string, TransactionAccountingSyncFailedWebhookEventType> expectedType =
            TransactionAccountingSyncFailedWebhookEventType.TransactionAccountingSyncFailed;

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
        var model = new TransactionAccountingSyncFailedWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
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
            PayloadStyle = TransactionAccountingSyncFailedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ConnectionType = "connection_type",
                FailureReason = "failure_reason",
            },
            Transaction = new()
            {
                ID = "id",
                Amount = "amount",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentProvider = TransactionPaymentProvider.Stripe,
                PaymentProviderID = "payment_provider_id",
                ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                Succeeded = true,
            },
            Type = TransactionAccountingSyncFailedWebhookEventType.TransactionAccountingSyncFailed,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TransactionAccountingSyncFailedWebhookEvent
        {
            ID = "id",
            AccountingSyncRecord = new()
            {
                ID = "id",
                CustomerID = "customer_id",
                RecordType =
                    TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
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
            PayloadStyle = TransactionAccountingSyncFailedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                ConnectionType = "connection_type",
                FailureReason = "failure_reason",
            },
            Transaction = new()
            {
                ID = "id",
                Amount = "amount",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentProvider = TransactionPaymentProvider.Stripe,
                PaymentProviderID = "payment_provider_id",
                ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
                Succeeded = true,
            },
            Type = TransactionAccountingSyncFailedWebhookEventType.TransactionAccountingSyncFailed,
        };

        TransactionAccountingSyncFailedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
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
            TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
        > expectedRecordType =
            TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer;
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
        var model = new TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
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
            JsonSerializer.Deserialize<TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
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
            JsonSerializer.Deserialize<TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedCustomerID = "customer_id";
        ApiEnum<
            string,
            TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
        > expectedRecordType =
            TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer;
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
        var model = new TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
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
        var model = new TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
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
        var model = new TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,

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
        var model = new TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,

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
        var model = new TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord
        {
            ID = "id",
            CustomerID = "customer_id",
            RecordType =
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
            ErrorDetails = new Dictionary<string, JsonElement>()
            {
                { "foo", JsonSerializer.SerializeToElement("bar") },
            },
            ProviderCustomerID = "provider_customer_id",
            Status = "status",
            SyncAction = "sync_action",
            TransactionRecordID = "transaction_record_id",
        };

        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordTypeTest
    : TestBase
{
    [Theory]
    [InlineData(TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer)]
    [InlineData(TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Invoice)]
    [InlineData(
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Transaction
    )]
    [InlineData(
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction
    )]
    [InlineData(
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CreditNote
    )]
    [InlineData(
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Subscription
    )]
    [InlineData(
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.SalesOrder
    )]
    [InlineData(TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Block)]
    public void Validation_Works(
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
        > value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer)]
    [InlineData(TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Invoice)]
    [InlineData(
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Transaction
    )]
    [InlineData(
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction
    )]
    [InlineData(
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CreditNote
    )]
    [InlineData(
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Subscription
    )]
    [InlineData(
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.SalesOrder
    )]
    [InlineData(TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Block)]
    public void SerializationRoundtrip_Works(
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<
            string,
            TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
        > value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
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
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
            >
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<
                string,
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
            >
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TransactionAccountingSyncFailedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(TransactionAccountingSyncFailedWebhookEventPayloadStyle.Expanded)]
    [InlineData(TransactionAccountingSyncFailedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(TransactionAccountingSyncFailedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TransactionAccountingSyncFailedWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncFailedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TransactionAccountingSyncFailedWebhookEventPayloadStyle.Expanded)]
    [InlineData(TransactionAccountingSyncFailedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        TransactionAccountingSyncFailedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TransactionAccountingSyncFailedWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncFailedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncFailedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncFailedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class TransactionAccountingSyncFailedWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TransactionAccountingSyncFailedWebhookEventProperties
        {
            ConnectionType = "connection_type",
            FailureReason = "failure_reason",
        };

        string expectedConnectionType = "connection_type";
        string expectedFailureReason = "failure_reason";

        Assert.Equal(expectedConnectionType, model.ConnectionType);
        Assert.Equal(expectedFailureReason, model.FailureReason);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TransactionAccountingSyncFailedWebhookEventProperties
        {
            ConnectionType = "connection_type",
            FailureReason = "failure_reason",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TransactionAccountingSyncFailedWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TransactionAccountingSyncFailedWebhookEventProperties
        {
            ConnectionType = "connection_type",
            FailureReason = "failure_reason",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<TransactionAccountingSyncFailedWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedConnectionType = "connection_type";
        string expectedFailureReason = "failure_reason";

        Assert.Equal(expectedConnectionType, deserialized.ConnectionType);
        Assert.Equal(expectedFailureReason, deserialized.FailureReason);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TransactionAccountingSyncFailedWebhookEventProperties
        {
            ConnectionType = "connection_type",
            FailureReason = "failure_reason",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TransactionAccountingSyncFailedWebhookEventProperties
        {
            ConnectionType = "connection_type",
            FailureReason = "failure_reason",
        };

        TransactionAccountingSyncFailedWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TransactionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Transaction
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider = TransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };

        string expectedID = "id";
        string expectedAmount = "amount";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, TransactionPaymentProvider> expectedPaymentProvider =
            TransactionPaymentProvider.Stripe;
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
        var model = new Transaction
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider = TransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Transaction>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Transaction
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider = TransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Transaction>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedAmount = "amount";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, TransactionPaymentProvider> expectedPaymentProvider =
            TransactionPaymentProvider.Stripe;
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
        var model = new Transaction
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider = TransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Transaction
        {
            ID = "id",
            Amount = "amount",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentProvider = TransactionPaymentProvider.Stripe,
            PaymentProviderID = "payment_provider_id",
            ReceiptPdf = "https://assets.withorb.com/receipt/rUHdhmg45vY45DX/qEAeuYePaphGMdFb",
            Succeeded = true,
        };

        Transaction copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TransactionPaymentProviderTest : TestBase
{
    [Theory]
    [InlineData(TransactionPaymentProvider.Stripe)]
    [InlineData(TransactionPaymentProvider.Adyen)]
    public void Validation_Works(TransactionPaymentProvider rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TransactionPaymentProvider> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TransactionPaymentProvider>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TransactionPaymentProvider.Stripe)]
    [InlineData(TransactionPaymentProvider.Adyen)]
    public void SerializationRoundtrip_Works(TransactionPaymentProvider rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TransactionPaymentProvider> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TransactionPaymentProvider>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TransactionPaymentProvider>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TransactionPaymentProvider>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class TransactionAccountingSyncFailedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(TransactionAccountingSyncFailedWebhookEventType.TransactionAccountingSyncFailed)]
    public void Validation_Works(TransactionAccountingSyncFailedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TransactionAccountingSyncFailedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncFailedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TransactionAccountingSyncFailedWebhookEventType.TransactionAccountingSyncFailed)]
    public void SerializationRoundtrip_Works(
        TransactionAccountingSyncFailedWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TransactionAccountingSyncFailedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncFailedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncFailedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, TransactionAccountingSyncFailedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
