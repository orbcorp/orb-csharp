using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a transaction accounting sync succeeds.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TransactionAccountingSyncSucceededWebhookEvent,
        TransactionAccountingSyncSucceededWebhookEventFromRaw
    >)
)]
public sealed record class TransactionAccountingSyncSucceededWebhookEvent : JsonModel
{
    /// <summary>
    /// The ID of this webhook event.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    public required TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord AccountingSyncRecord
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord>(
                "accounting_sync_record"
            );
        }
        init { this._rawData.Set("accounting_sync_record", value); }
    }

    /// <summary>
    /// The time at which this event was created, to the second.
    /// </summary>
    public required System::DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<
        string,
        TransactionAccountingSyncSucceededWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required TransactionAccountingSyncSucceededWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TransactionAccountingSyncSucceededWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    public required TransactionAccountingSyncSucceededWebhookEventTransaction Transaction
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TransactionAccountingSyncSucceededWebhookEventTransaction>(
                "transaction"
            );
        }
        init { this._rawData.Set("transaction", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TransactionAccountingSyncSucceededWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.AccountingSyncRecord.Validate();
        _ = this.CreatedAt;
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Transaction.Validate();
        this.Type.Validate();
    }

    public TransactionAccountingSyncSucceededWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TransactionAccountingSyncSucceededWebhookEvent(
        TransactionAccountingSyncSucceededWebhookEvent transactionAccountingSyncSucceededWebhookEvent
    )
        : base(transactionAccountingSyncSucceededWebhookEvent) { }
#pragma warning restore CS8618

    public TransactionAccountingSyncSucceededWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TransactionAccountingSyncSucceededWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TransactionAccountingSyncSucceededWebhookEventFromRaw.FromRawUnchecked"/>
    public static TransactionAccountingSyncSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TransactionAccountingSyncSucceededWebhookEventFromRaw
    : IFromRawJson<TransactionAccountingSyncSucceededWebhookEvent>
{
    /// <inheritdoc/>
    public TransactionAccountingSyncSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TransactionAccountingSyncSucceededWebhookEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord,
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw
    >)
)]
public sealed record class TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord
    : JsonModel
{
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    public required ApiEnum<
        string,
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
    > RecordType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
                >
            >("record_type");
        }
        init { this._rawData.Set("record_type", value); }
    }

    public IReadOnlyDictionary<string, JsonElement>? ErrorDetails
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, JsonElement>>(
                "error_details"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, JsonElement>?>(
                "error_details",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public string? ProviderCustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("provider_customer_id");
        }
        init { this._rawData.Set("provider_customer_id", value); }
    }

    public string? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public string? SyncAction
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("sync_action");
        }
        init { this._rawData.Set("sync_action", value); }
    }

    public string? TransactionRecordID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("transaction_record_id");
        }
        init { this._rawData.Set("transaction_record_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CustomerID;
        this.RecordType.Validate();
        _ = this.ErrorDetails;
        _ = this.ProviderCustomerID;
        _ = this.Status;
        _ = this.SyncAction;
        _ = this.TransactionRecordID;
    }

    public TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord transactionAccountingSyncSucceededWebhookEventAccountingSyncRecord
    )
        : base(transactionAccountingSyncSucceededWebhookEventAccountingSyncRecord) { }
#pragma warning restore CS8618

    public TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw.FromRawUnchecked"/>
    public static TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw
    : IFromRawJson<TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord>
{
    /// <inheritdoc/>
    public TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecord.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeConverter)
)]
public enum TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
{
    Customer,
    Invoice,
    Transaction,
    CustomerBalanceTransaction,
    CreditNote,
    Subscription,
    SalesOrder,
    Block,
}

sealed class TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeConverter
    : JsonConverter<TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType>
{
    public override TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer" =>
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            "invoice" =>
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice,
            "transaction" =>
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction,
            "customer_balance_transaction" =>
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction,
            "credit_note" =>
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote,
            "subscription" =>
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription,
            "sales_order" =>
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder,
            "block" =>
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block,
            _ => (TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer =>
                    "customer",
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice =>
                    "invoice",
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction =>
                    "transaction",
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction =>
                    "customer_balance_transaction",
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote =>
                    "credit_note",
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription =>
                    "subscription",
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder =>
                    "sales_order",
                TransactionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block =>
                    "block",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(TransactionAccountingSyncSucceededWebhookEventPayloadStyleConverter))]
public enum TransactionAccountingSyncSucceededWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class TransactionAccountingSyncSucceededWebhookEventPayloadStyleConverter
    : JsonConverter<TransactionAccountingSyncSucceededWebhookEventPayloadStyle>
{
    public override TransactionAccountingSyncSucceededWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            "standard" => TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Standard,
            _ => (TransactionAccountingSyncSucceededWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TransactionAccountingSyncSucceededWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Expanded => "expanded",
                TransactionAccountingSyncSucceededWebhookEventPayloadStyle.Standard => "standard",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        TransactionAccountingSyncSucceededWebhookEventProperties,
        TransactionAccountingSyncSucceededWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class TransactionAccountingSyncSucceededWebhookEventProperties : JsonModel
{
    public required string ConnectionType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("connection_type");
        }
        init { this._rawData.Set("connection_type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ConnectionType;
    }

    public TransactionAccountingSyncSucceededWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TransactionAccountingSyncSucceededWebhookEventProperties(
        TransactionAccountingSyncSucceededWebhookEventProperties transactionAccountingSyncSucceededWebhookEventProperties
    )
        : base(transactionAccountingSyncSucceededWebhookEventProperties) { }
#pragma warning restore CS8618

    public TransactionAccountingSyncSucceededWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TransactionAccountingSyncSucceededWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TransactionAccountingSyncSucceededWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static TransactionAccountingSyncSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public TransactionAccountingSyncSucceededWebhookEventProperties(string connectionType)
        : this()
    {
        this.ConnectionType = connectionType;
    }
}

class TransactionAccountingSyncSucceededWebhookEventPropertiesFromRaw
    : IFromRawJson<TransactionAccountingSyncSucceededWebhookEventProperties>
{
    /// <inheritdoc/>
    public TransactionAccountingSyncSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TransactionAccountingSyncSucceededWebhookEventProperties.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TransactionAccountingSyncSucceededWebhookEventTransaction,
        TransactionAccountingSyncSucceededWebhookEventTransactionFromRaw
    >)
)]
public sealed record class TransactionAccountingSyncSucceededWebhookEventTransaction : JsonModel
{
    /// <summary>
    /// The ID of the payment attempt.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// The amount of the payment attempt.
    /// </summary>
    public required string Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// The time at which the payment attempt was created.
    /// </summary>
    public required System::DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// The payment provider that attempted to collect the payment.
    /// </summary>
    public required ApiEnum<
        string,
        TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider
    >? PaymentProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<
                    string,
                    TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider
                >
            >("payment_provider");
        }
        init { this._rawData.Set("payment_provider", value); }
    }

    /// <summary>
    /// The ID of the payment attempt in the payment provider.
    /// </summary>
    public required string? PaymentProviderID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_provider_id");
        }
        init { this._rawData.Set("payment_provider_id", value); }
    }

    /// <summary>
    /// URL to the downloadable PDF version of the receipt. This field will be `null`
    /// for payment attempts that did not succeed.
    /// </summary>
    public required string? ReceiptPdf
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("receipt_pdf");
        }
        init { this._rawData.Set("receipt_pdf", value); }
    }

    /// <summary>
    /// Whether the payment attempt succeeded.
    /// </summary>
    public required bool Succeeded
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("succeeded");
        }
        init { this._rawData.Set("succeeded", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Amount;
        _ = this.CreatedAt;
        this.PaymentProvider?.Validate();
        _ = this.PaymentProviderID;
        _ = this.ReceiptPdf;
        _ = this.Succeeded;
    }

    public TransactionAccountingSyncSucceededWebhookEventTransaction() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TransactionAccountingSyncSucceededWebhookEventTransaction(
        TransactionAccountingSyncSucceededWebhookEventTransaction transactionAccountingSyncSucceededWebhookEventTransaction
    )
        : base(transactionAccountingSyncSucceededWebhookEventTransaction) { }
#pragma warning restore CS8618

    public TransactionAccountingSyncSucceededWebhookEventTransaction(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TransactionAccountingSyncSucceededWebhookEventTransaction(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TransactionAccountingSyncSucceededWebhookEventTransactionFromRaw.FromRawUnchecked"/>
    public static TransactionAccountingSyncSucceededWebhookEventTransaction FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TransactionAccountingSyncSucceededWebhookEventTransactionFromRaw
    : IFromRawJson<TransactionAccountingSyncSucceededWebhookEventTransaction>
{
    /// <inheritdoc/>
    public TransactionAccountingSyncSucceededWebhookEventTransaction FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TransactionAccountingSyncSucceededWebhookEventTransaction.FromRawUnchecked(rawData);
}

/// <summary>
/// The payment provider that attempted to collect the payment.
/// </summary>
[JsonConverter(
    typeof(TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProviderConverter)
)]
public enum TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider
{
    Stripe,
    Adyen,
}

sealed class TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProviderConverter
    : JsonConverter<TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider>
{
    public override TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "stripe" =>
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe,
            "adyen" =>
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Adyen,
            _ => (TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Stripe =>
                    "stripe",
                TransactionAccountingSyncSucceededWebhookEventTransactionPaymentProvider.Adyen =>
                    "adyen",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(TransactionAccountingSyncSucceededWebhookEventTypeConverter))]
public enum TransactionAccountingSyncSucceededWebhookEventType
{
    TransactionAccountingSyncSucceeded,
}

sealed class TransactionAccountingSyncSucceededWebhookEventTypeConverter
    : JsonConverter<TransactionAccountingSyncSucceededWebhookEventType>
{
    public override TransactionAccountingSyncSucceededWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "transaction.accounting_sync_succeeded" =>
                TransactionAccountingSyncSucceededWebhookEventType.TransactionAccountingSyncSucceeded,
            _ => (TransactionAccountingSyncSucceededWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TransactionAccountingSyncSucceededWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TransactionAccountingSyncSucceededWebhookEventType.TransactionAccountingSyncSucceeded =>
                    "transaction.accounting_sync_succeeded",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
