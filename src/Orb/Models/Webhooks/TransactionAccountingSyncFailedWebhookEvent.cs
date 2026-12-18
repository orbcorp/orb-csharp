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
/// Issued when a transaction accounting sync fails.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TransactionAccountingSyncFailedWebhookEvent,
        TransactionAccountingSyncFailedWebhookEventFromRaw
    >)
)]
public sealed record class TransactionAccountingSyncFailedWebhookEvent : JsonModel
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

    public required TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord AccountingSyncRecord
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord>(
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
        TransactionAccountingSyncFailedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TransactionAccountingSyncFailedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required TransactionAccountingSyncFailedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TransactionAccountingSyncFailedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    public required Transaction Transaction
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Transaction>("transaction");
        }
        init { this._rawData.Set("transaction", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, TransactionAccountingSyncFailedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, TransactionAccountingSyncFailedWebhookEventType>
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

    public TransactionAccountingSyncFailedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TransactionAccountingSyncFailedWebhookEvent(
        TransactionAccountingSyncFailedWebhookEvent transactionAccountingSyncFailedWebhookEvent
    )
        : base(transactionAccountingSyncFailedWebhookEvent) { }
#pragma warning restore CS8618

    public TransactionAccountingSyncFailedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TransactionAccountingSyncFailedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TransactionAccountingSyncFailedWebhookEventFromRaw.FromRawUnchecked"/>
    public static TransactionAccountingSyncFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TransactionAccountingSyncFailedWebhookEventFromRaw
    : IFromRawJson<TransactionAccountingSyncFailedWebhookEvent>
{
    /// <inheritdoc/>
    public TransactionAccountingSyncFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TransactionAccountingSyncFailedWebhookEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord,
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw
    >)
)]
public sealed record class TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord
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
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
    > RecordType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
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

    public TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord(
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord transactionAccountingSyncFailedWebhookEventAccountingSyncRecord
    )
        : base(transactionAccountingSyncFailedWebhookEventAccountingSyncRecord) { }
#pragma warning restore CS8618

    public TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw.FromRawUnchecked"/>
    public static TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw
    : IFromRawJson<TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord>
{
    /// <inheritdoc/>
    public TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TransactionAccountingSyncFailedWebhookEventAccountingSyncRecord.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordTypeConverter)
)]
public enum TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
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

sealed class TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordTypeConverter
    : JsonConverter<TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType>
{
    public override TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer" =>
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
            "invoice" =>
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Invoice,
            "transaction" =>
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Transaction,
            "customer_balance_transaction" =>
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction,
            "credit_note" =>
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CreditNote,
            "subscription" =>
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Subscription,
            "sales_order" =>
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.SalesOrder,
            "block" =>
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Block,
            _ => (TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer =>
                    "customer",
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Invoice =>
                    "invoice",
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Transaction =>
                    "transaction",
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction =>
                    "customer_balance_transaction",
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CreditNote =>
                    "credit_note",
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Subscription =>
                    "subscription",
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.SalesOrder =>
                    "sales_order",
                TransactionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Block =>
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
[JsonConverter(typeof(TransactionAccountingSyncFailedWebhookEventPayloadStyleConverter))]
public enum TransactionAccountingSyncFailedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class TransactionAccountingSyncFailedWebhookEventPayloadStyleConverter
    : JsonConverter<TransactionAccountingSyncFailedWebhookEventPayloadStyle>
{
    public override TransactionAccountingSyncFailedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => TransactionAccountingSyncFailedWebhookEventPayloadStyle.Expanded,
            "standard" => TransactionAccountingSyncFailedWebhookEventPayloadStyle.Standard,
            _ => (TransactionAccountingSyncFailedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TransactionAccountingSyncFailedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TransactionAccountingSyncFailedWebhookEventPayloadStyle.Expanded => "expanded",
                TransactionAccountingSyncFailedWebhookEventPayloadStyle.Standard => "standard",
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
        TransactionAccountingSyncFailedWebhookEventProperties,
        TransactionAccountingSyncFailedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class TransactionAccountingSyncFailedWebhookEventProperties : JsonModel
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

    public required string FailureReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("failure_reason");
        }
        init { this._rawData.Set("failure_reason", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ConnectionType;
        _ = this.FailureReason;
    }

    public TransactionAccountingSyncFailedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TransactionAccountingSyncFailedWebhookEventProperties(
        TransactionAccountingSyncFailedWebhookEventProperties transactionAccountingSyncFailedWebhookEventProperties
    )
        : base(transactionAccountingSyncFailedWebhookEventProperties) { }
#pragma warning restore CS8618

    public TransactionAccountingSyncFailedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TransactionAccountingSyncFailedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TransactionAccountingSyncFailedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static TransactionAccountingSyncFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TransactionAccountingSyncFailedWebhookEventPropertiesFromRaw
    : IFromRawJson<TransactionAccountingSyncFailedWebhookEventProperties>
{
    /// <inheritdoc/>
    public TransactionAccountingSyncFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TransactionAccountingSyncFailedWebhookEventProperties.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Transaction, TransactionFromRaw>))]
public sealed record class Transaction : JsonModel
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
    public required ApiEnum<string, TransactionPaymentProvider>? PaymentProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, TransactionPaymentProvider>>(
                "payment_provider"
            );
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

    public Transaction() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Transaction(Transaction transaction)
        : base(transaction) { }
#pragma warning restore CS8618

    public Transaction(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Transaction(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TransactionFromRaw.FromRawUnchecked"/>
    public static Transaction FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TransactionFromRaw : IFromRawJson<Transaction>
{
    /// <inheritdoc/>
    public Transaction FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Transaction.FromRawUnchecked(rawData);
}

/// <summary>
/// The payment provider that attempted to collect the payment.
/// </summary>
[JsonConverter(typeof(TransactionPaymentProviderConverter))]
public enum TransactionPaymentProvider
{
    Stripe,
    Adyen,
}

sealed class TransactionPaymentProviderConverter : JsonConverter<TransactionPaymentProvider>
{
    public override TransactionPaymentProvider Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "stripe" => TransactionPaymentProvider.Stripe,
            "adyen" => TransactionPaymentProvider.Adyen,
            _ => (TransactionPaymentProvider)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TransactionPaymentProvider value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TransactionPaymentProvider.Stripe => "stripe",
                TransactionPaymentProvider.Adyen => "adyen",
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
[JsonConverter(typeof(TransactionAccountingSyncFailedWebhookEventTypeConverter))]
public enum TransactionAccountingSyncFailedWebhookEventType
{
    TransactionAccountingSyncFailed,
}

sealed class TransactionAccountingSyncFailedWebhookEventTypeConverter
    : JsonConverter<TransactionAccountingSyncFailedWebhookEventType>
{
    public override TransactionAccountingSyncFailedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "transaction.accounting_sync_failed" =>
                TransactionAccountingSyncFailedWebhookEventType.TransactionAccountingSyncFailed,
            _ => (TransactionAccountingSyncFailedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TransactionAccountingSyncFailedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TransactionAccountingSyncFailedWebhookEventType.TransactionAccountingSyncFailed =>
                    "transaction.accounting_sync_failed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
