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
/// Issued when a sales order accounting sync fails.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SalesOrderAccountingSyncFailedWebhookEvent,
        SalesOrderAccountingSyncFailedWebhookEventFromRaw
    >)
)]
public sealed record class SalesOrderAccountingSyncFailedWebhookEvent : JsonModel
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

    public required SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord AccountingSyncRecord
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord>(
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
        SalesOrderAccountingSyncFailedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SalesOrderAccountingSyncFailedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SalesOrderAccountingSyncFailedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SalesOrderAccountingSyncFailedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, SalesOrderAccountingSyncFailedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SalesOrderAccountingSyncFailedWebhookEventType>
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

    public SalesOrderAccountingSyncFailedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SalesOrderAccountingSyncFailedWebhookEvent(
        SalesOrderAccountingSyncFailedWebhookEvent salesOrderAccountingSyncFailedWebhookEvent
    )
        : base(salesOrderAccountingSyncFailedWebhookEvent) { }
#pragma warning restore CS8618

    public SalesOrderAccountingSyncFailedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SalesOrderAccountingSyncFailedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SalesOrderAccountingSyncFailedWebhookEventFromRaw.FromRawUnchecked"/>
    public static SalesOrderAccountingSyncFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SalesOrderAccountingSyncFailedWebhookEventFromRaw
    : IFromRawJson<SalesOrderAccountingSyncFailedWebhookEvent>
{
    /// <inheritdoc/>
    public SalesOrderAccountingSyncFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SalesOrderAccountingSyncFailedWebhookEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord,
        SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw
    >)
)]
public sealed record class SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord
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
        SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
    > RecordType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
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

    public SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord(
        SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord salesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord
    )
        : base(salesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord) { }
#pragma warning restore CS8618

    public SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw.FromRawUnchecked"/>
    public static SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw
    : IFromRawJson<SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord>
{
    /// <inheritdoc/>
    public SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecord.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordTypeConverter)
)]
public enum SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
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

sealed class SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordTypeConverter
    : JsonConverter<SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType>
{
    public override SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer" =>
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
            "invoice" =>
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Invoice,
            "transaction" =>
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Transaction,
            "customer_balance_transaction" =>
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction,
            "credit_note" =>
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CreditNote,
            "subscription" =>
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Subscription,
            "sales_order" =>
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.SalesOrder,
            "block" =>
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Block,
            _ => (SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer =>
                    "customer",
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Invoice =>
                    "invoice",
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Transaction =>
                    "transaction",
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction =>
                    "customer_balance_transaction",
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CreditNote =>
                    "credit_note",
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Subscription =>
                    "subscription",
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.SalesOrder =>
                    "sales_order",
                SalesOrderAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Block =>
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
[JsonConverter(typeof(SalesOrderAccountingSyncFailedWebhookEventPayloadStyleConverter))]
public enum SalesOrderAccountingSyncFailedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SalesOrderAccountingSyncFailedWebhookEventPayloadStyleConverter
    : JsonConverter<SalesOrderAccountingSyncFailedWebhookEventPayloadStyle>
{
    public override SalesOrderAccountingSyncFailedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SalesOrderAccountingSyncFailedWebhookEventPayloadStyle.Expanded,
            "standard" => SalesOrderAccountingSyncFailedWebhookEventPayloadStyle.Standard,
            _ => (SalesOrderAccountingSyncFailedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SalesOrderAccountingSyncFailedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SalesOrderAccountingSyncFailedWebhookEventPayloadStyle.Expanded => "expanded",
                SalesOrderAccountingSyncFailedWebhookEventPayloadStyle.Standard => "standard",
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
        SalesOrderAccountingSyncFailedWebhookEventProperties,
        SalesOrderAccountingSyncFailedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SalesOrderAccountingSyncFailedWebhookEventProperties : JsonModel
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

    public SalesOrderAccountingSyncFailedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SalesOrderAccountingSyncFailedWebhookEventProperties(
        SalesOrderAccountingSyncFailedWebhookEventProperties salesOrderAccountingSyncFailedWebhookEventProperties
    )
        : base(salesOrderAccountingSyncFailedWebhookEventProperties) { }
#pragma warning restore CS8618

    public SalesOrderAccountingSyncFailedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SalesOrderAccountingSyncFailedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SalesOrderAccountingSyncFailedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SalesOrderAccountingSyncFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SalesOrderAccountingSyncFailedWebhookEventPropertiesFromRaw
    : IFromRawJson<SalesOrderAccountingSyncFailedWebhookEventProperties>
{
    /// <inheritdoc/>
    public SalesOrderAccountingSyncFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SalesOrderAccountingSyncFailedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SalesOrderAccountingSyncFailedWebhookEventTypeConverter))]
public enum SalesOrderAccountingSyncFailedWebhookEventType
{
    SalesOrderAccountingSyncFailed,
}

sealed class SalesOrderAccountingSyncFailedWebhookEventTypeConverter
    : JsonConverter<SalesOrderAccountingSyncFailedWebhookEventType>
{
    public override SalesOrderAccountingSyncFailedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "sales_order.accounting_sync_failed" =>
                SalesOrderAccountingSyncFailedWebhookEventType.SalesOrderAccountingSyncFailed,
            _ => (SalesOrderAccountingSyncFailedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SalesOrderAccountingSyncFailedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SalesOrderAccountingSyncFailedWebhookEventType.SalesOrderAccountingSyncFailed =>
                    "sales_order.accounting_sync_failed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
