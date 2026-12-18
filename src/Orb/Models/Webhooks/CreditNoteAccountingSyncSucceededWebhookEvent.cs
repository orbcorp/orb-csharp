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
/// Issued when a credit note accounting sync succeeds.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CreditNoteAccountingSyncSucceededWebhookEvent,
        CreditNoteAccountingSyncSucceededWebhookEventFromRaw
    >)
)]
public sealed record class CreditNoteAccountingSyncSucceededWebhookEvent : JsonModel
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

    public required CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord AccountingSyncRecord
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord>(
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
    /// The [Credit Note](/invoicing/credit-notes) resource represents a credit that
    /// has been applied to a particular invoice.
    /// </summary>
    public required SharedCreditNote CreditNote
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SharedCreditNote>("credit_note");
        }
        init { this._rawData.Set("credit_note", value); }
    }

    /// <summary>
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<
        string,
        CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required CreditNoteAccountingSyncSucceededWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CreditNoteAccountingSyncSucceededWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditNoteAccountingSyncSucceededWebhookEventType>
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
        this.CreditNote.Validate();
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public CreditNoteAccountingSyncSucceededWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditNoteAccountingSyncSucceededWebhookEvent(
        CreditNoteAccountingSyncSucceededWebhookEvent creditNoteAccountingSyncSucceededWebhookEvent
    )
        : base(creditNoteAccountingSyncSucceededWebhookEvent) { }
#pragma warning restore CS8618

    public CreditNoteAccountingSyncSucceededWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditNoteAccountingSyncSucceededWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditNoteAccountingSyncSucceededWebhookEventFromRaw.FromRawUnchecked"/>
    public static CreditNoteAccountingSyncSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditNoteAccountingSyncSucceededWebhookEventFromRaw
    : IFromRawJson<CreditNoteAccountingSyncSucceededWebhookEvent>
{
    /// <inheritdoc/>
    public CreditNoteAccountingSyncSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditNoteAccountingSyncSucceededWebhookEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord,
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw
    >)
)]
public sealed record class CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord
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
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
    > RecordType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
                >
            >("record_type");
        }
        init { this._rawData.Set("record_type", value); }
    }

    public string? CreditNoteID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("credit_note_id");
        }
        init { this._rawData.Set("credit_note_id", value); }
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CustomerID;
        this.RecordType.Validate();
        _ = this.CreditNoteID;
        _ = this.ErrorDetails;
        _ = this.ProviderCustomerID;
        _ = this.Status;
        _ = this.SyncAction;
    }

    public CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord creditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord
    )
        : base(creditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord) { }
#pragma warning restore CS8618

    public CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw.FromRawUnchecked"/>
    public static CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw
    : IFromRawJson<CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord>
{
    /// <inheritdoc/>
    public CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecord.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeConverter)
)]
public enum CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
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

sealed class CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeConverter
    : JsonConverter<CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType>
{
    public override CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer" =>
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            "invoice" =>
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice,
            "transaction" =>
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction,
            "customer_balance_transaction" =>
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction,
            "credit_note" =>
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote,
            "subscription" =>
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription,
            "sales_order" =>
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder,
            "block" =>
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block,
            _ => (CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer =>
                    "customer",
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice =>
                    "invoice",
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction =>
                    "transaction",
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction =>
                    "customer_balance_transaction",
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote =>
                    "credit_note",
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription =>
                    "subscription",
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder =>
                    "sales_order",
                CreditNoteAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block =>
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
[JsonConverter(typeof(CreditNoteAccountingSyncSucceededWebhookEventPayloadStyleConverter))]
public enum CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class CreditNoteAccountingSyncSucceededWebhookEventPayloadStyleConverter
    : JsonConverter<CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle>
{
    public override CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            "standard" => CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Standard,
            _ => (CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Expanded => "expanded",
                CreditNoteAccountingSyncSucceededWebhookEventPayloadStyle.Standard => "standard",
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
        CreditNoteAccountingSyncSucceededWebhookEventProperties,
        CreditNoteAccountingSyncSucceededWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class CreditNoteAccountingSyncSucceededWebhookEventProperties : JsonModel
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

    public CreditNoteAccountingSyncSucceededWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditNoteAccountingSyncSucceededWebhookEventProperties(
        CreditNoteAccountingSyncSucceededWebhookEventProperties creditNoteAccountingSyncSucceededWebhookEventProperties
    )
        : base(creditNoteAccountingSyncSucceededWebhookEventProperties) { }
#pragma warning restore CS8618

    public CreditNoteAccountingSyncSucceededWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditNoteAccountingSyncSucceededWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditNoteAccountingSyncSucceededWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static CreditNoteAccountingSyncSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CreditNoteAccountingSyncSucceededWebhookEventProperties(string connectionType)
        : this()
    {
        this.ConnectionType = connectionType;
    }
}

class CreditNoteAccountingSyncSucceededWebhookEventPropertiesFromRaw
    : IFromRawJson<CreditNoteAccountingSyncSucceededWebhookEventProperties>
{
    /// <inheritdoc/>
    public CreditNoteAccountingSyncSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditNoteAccountingSyncSucceededWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(CreditNoteAccountingSyncSucceededWebhookEventTypeConverter))]
public enum CreditNoteAccountingSyncSucceededWebhookEventType
{
    CreditNoteAccountingSyncSucceeded,
}

sealed class CreditNoteAccountingSyncSucceededWebhookEventTypeConverter
    : JsonConverter<CreditNoteAccountingSyncSucceededWebhookEventType>
{
    public override CreditNoteAccountingSyncSucceededWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "credit_note.accounting_sync_succeeded" =>
                CreditNoteAccountingSyncSucceededWebhookEventType.CreditNoteAccountingSyncSucceeded,
            _ => (CreditNoteAccountingSyncSucceededWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditNoteAccountingSyncSucceededWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditNoteAccountingSyncSucceededWebhookEventType.CreditNoteAccountingSyncSucceeded =>
                    "credit_note.accounting_sync_succeeded",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
