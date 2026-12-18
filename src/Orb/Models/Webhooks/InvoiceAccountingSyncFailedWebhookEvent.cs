using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Models = Orb.Models;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when an invoice accounting sync fails.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceAccountingSyncFailedWebhookEvent,
        InvoiceAccountingSyncFailedWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceAccountingSyncFailedWebhookEvent : JsonModel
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

    public required InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecord AccountingSyncRecord
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecord>(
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
    /// An [`Invoice`](/core-concepts#invoice) is a fundamental billing entity, representing
    /// the request for payment for a single subscription. This includes a set of
    /// line items, which correspond to prices in the subscription's plan and can
    /// represent fixed recurring fees or usage-based fees. They are generated at
    /// the end of a billing period, or as the result of an action, such as a cancellation.
    /// </summary>
    public required Models::Invoice Invoice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Models::Invoice>("invoice");
        }
        init { this._rawData.Set("invoice", value); }
    }

    /// <summary>
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<
        string,
        InvoiceAccountingSyncFailedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceAccountingSyncFailedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceAccountingSyncFailedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceAccountingSyncFailedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceAccountingSyncFailedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceAccountingSyncFailedWebhookEventType>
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
        this.Invoice.Validate();
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public InvoiceAccountingSyncFailedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceAccountingSyncFailedWebhookEvent(
        InvoiceAccountingSyncFailedWebhookEvent invoiceAccountingSyncFailedWebhookEvent
    )
        : base(invoiceAccountingSyncFailedWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceAccountingSyncFailedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceAccountingSyncFailedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceAccountingSyncFailedWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceAccountingSyncFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceAccountingSyncFailedWebhookEventFromRaw
    : IFromRawJson<InvoiceAccountingSyncFailedWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceAccountingSyncFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceAccountingSyncFailedWebhookEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecord,
        InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw
    >)
)]
public sealed record class InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecord : JsonModel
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
        InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
    > RecordType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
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

    public string? InvoiceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("invoice_id");
        }
        init { this._rawData.Set("invoice_id", value); }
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CustomerID;
        this.RecordType.Validate();
        _ = this.ErrorDetails;
        _ = this.InvoiceID;
        _ = this.ProviderCustomerID;
        _ = this.Status;
        _ = this.SyncAction;
    }

    public InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecord(
        InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecord invoiceAccountingSyncFailedWebhookEventAccountingSyncRecord
    )
        : base(invoiceAccountingSyncFailedWebhookEventAccountingSyncRecord) { }
#pragma warning restore CS8618

    public InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecord(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecord(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw.FromRawUnchecked"/>
    public static InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw
    : IFromRawJson<InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecord>
{
    /// <inheritdoc/>
    public InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecord.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordTypeConverter)
)]
public enum InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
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

sealed class InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordTypeConverter
    : JsonConverter<InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType>
{
    public override InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer" =>
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
            "invoice" =>
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Invoice,
            "transaction" =>
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Transaction,
            "customer_balance_transaction" =>
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction,
            "credit_note" =>
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CreditNote,
            "subscription" =>
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Subscription,
            "sales_order" =>
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.SalesOrder,
            "block" => InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Block,
            _ => (InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer =>
                    "customer",
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Invoice =>
                    "invoice",
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Transaction =>
                    "transaction",
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction =>
                    "customer_balance_transaction",
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CreditNote =>
                    "credit_note",
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Subscription =>
                    "subscription",
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.SalesOrder =>
                    "sales_order",
                InvoiceAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Block =>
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
[JsonConverter(typeof(InvoiceAccountingSyncFailedWebhookEventPayloadStyleConverter))]
public enum InvoiceAccountingSyncFailedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceAccountingSyncFailedWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceAccountingSyncFailedWebhookEventPayloadStyle>
{
    public override InvoiceAccountingSyncFailedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceAccountingSyncFailedWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceAccountingSyncFailedWebhookEventPayloadStyle.Standard,
            _ => (InvoiceAccountingSyncFailedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceAccountingSyncFailedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceAccountingSyncFailedWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceAccountingSyncFailedWebhookEventPayloadStyle.Standard => "standard",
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
        InvoiceAccountingSyncFailedWebhookEventProperties,
        InvoiceAccountingSyncFailedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceAccountingSyncFailedWebhookEventProperties : JsonModel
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

    public InvoiceAccountingSyncFailedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceAccountingSyncFailedWebhookEventProperties(
        InvoiceAccountingSyncFailedWebhookEventProperties invoiceAccountingSyncFailedWebhookEventProperties
    )
        : base(invoiceAccountingSyncFailedWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceAccountingSyncFailedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceAccountingSyncFailedWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceAccountingSyncFailedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceAccountingSyncFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceAccountingSyncFailedWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceAccountingSyncFailedWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceAccountingSyncFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceAccountingSyncFailedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceAccountingSyncFailedWebhookEventTypeConverter))]
public enum InvoiceAccountingSyncFailedWebhookEventType
{
    InvoiceAccountingSyncFailed,
}

sealed class InvoiceAccountingSyncFailedWebhookEventTypeConverter
    : JsonConverter<InvoiceAccountingSyncFailedWebhookEventType>
{
    public override InvoiceAccountingSyncFailedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.accounting_sync_failed" =>
                InvoiceAccountingSyncFailedWebhookEventType.InvoiceAccountingSyncFailed,
            _ => (InvoiceAccountingSyncFailedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceAccountingSyncFailedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceAccountingSyncFailedWebhookEventType.InvoiceAccountingSyncFailed =>
                    "invoice.accounting_sync_failed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
