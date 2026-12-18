using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Subscriptions = Orb.Models.Subscriptions;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a subscription accounting sync fails.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionAccountingSyncFailedWebhookEvent,
        SubscriptionAccountingSyncFailedWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionAccountingSyncFailedWebhookEvent : JsonModel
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

    public required SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord AccountingSyncRecord
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord>(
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
        SubscriptionAccountingSyncFailedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionAccountingSyncFailedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SubscriptionAccountingSyncFailedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionAccountingSyncFailedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// A [subscription](/core-concepts#subscription) represents the purchase of
    /// a plan by a customer.
    ///
    /// <para>By default, subscriptions begin on the day that they're created and
    /// renew automatically for each billing cycle at the cadence that's configured
    /// in the plan definition.</para>
    ///
    /// <para>Subscriptions also default to **beginning of month alignment**, which
    /// means the first invoice issued for the subscription will have pro-rated charges
    /// between the `start_date` and the first of the following month. Subsequent
    /// billing periods will always start and end on a month boundary (e.g. subsequent
    /// month starts for monthly billing).</para>
    ///
    /// <para>Depending on the plan configuration, any _flat_ recurring fees will
    /// be billed either at the beginning (in-advance) or end (in-arrears) of each
    /// billing cycle. Plans default to **in-advance billing**. Usage-based fees are
    /// billed in arrears as usage is accumulated. In the normal course of events,
    /// you can expect an invoice to contain usage-based charges for the previous
    /// period, and a recurring fee for the following period.</para>
    /// </summary>
    public required Subscriptions::Subscription Subscription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Subscriptions::Subscription>("subscription");
        }
        init { this._rawData.Set("subscription", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, SubscriptionAccountingSyncFailedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionAccountingSyncFailedWebhookEventType>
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
        this.Subscription.Validate();
        this.Type.Validate();
    }

    public SubscriptionAccountingSyncFailedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionAccountingSyncFailedWebhookEvent(
        SubscriptionAccountingSyncFailedWebhookEvent subscriptionAccountingSyncFailedWebhookEvent
    )
        : base(subscriptionAccountingSyncFailedWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionAccountingSyncFailedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionAccountingSyncFailedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionAccountingSyncFailedWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionAccountingSyncFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionAccountingSyncFailedWebhookEventFromRaw
    : IFromRawJson<SubscriptionAccountingSyncFailedWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionAccountingSyncFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionAccountingSyncFailedWebhookEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord,
        SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw
    >)
)]
public sealed record class SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord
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
        SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
    > RecordType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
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

    public string? SubscriptionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subscription_id");
        }
        init { this._rawData.Set("subscription_id", value); }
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
        _ = this.ProviderCustomerID;
        _ = this.Status;
        _ = this.SubscriptionID;
        _ = this.SyncAction;
    }

    public SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord(
        SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord subscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord
    )
        : base(subscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord) { }
#pragma warning restore CS8618

    public SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw.FromRawUnchecked"/>
    public static SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw
    : IFromRawJson<SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord>
{
    /// <inheritdoc/>
    public SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecord.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordTypeConverter)
)]
public enum SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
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

sealed class SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordTypeConverter
    : JsonConverter<SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType>
{
    public override SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer" =>
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
            "invoice" =>
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Invoice,
            "transaction" =>
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Transaction,
            "customer_balance_transaction" =>
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction,
            "credit_note" =>
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CreditNote,
            "subscription" =>
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Subscription,
            "sales_order" =>
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.SalesOrder,
            "block" =>
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Block,
            _ => (SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer =>
                    "customer",
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Invoice =>
                    "invoice",
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Transaction =>
                    "transaction",
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction =>
                    "customer_balance_transaction",
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CreditNote =>
                    "credit_note",
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Subscription =>
                    "subscription",
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.SalesOrder =>
                    "sales_order",
                SubscriptionAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Block =>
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
[JsonConverter(typeof(SubscriptionAccountingSyncFailedWebhookEventPayloadStyleConverter))]
public enum SubscriptionAccountingSyncFailedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionAccountingSyncFailedWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionAccountingSyncFailedWebhookEventPayloadStyle>
{
    public override SubscriptionAccountingSyncFailedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionAccountingSyncFailedWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionAccountingSyncFailedWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionAccountingSyncFailedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionAccountingSyncFailedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionAccountingSyncFailedWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionAccountingSyncFailedWebhookEventPayloadStyle.Standard => "standard",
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
        SubscriptionAccountingSyncFailedWebhookEventProperties,
        SubscriptionAccountingSyncFailedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionAccountingSyncFailedWebhookEventProperties : JsonModel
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

    public SubscriptionAccountingSyncFailedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionAccountingSyncFailedWebhookEventProperties(
        SubscriptionAccountingSyncFailedWebhookEventProperties subscriptionAccountingSyncFailedWebhookEventProperties
    )
        : base(subscriptionAccountingSyncFailedWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionAccountingSyncFailedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionAccountingSyncFailedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionAccountingSyncFailedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionAccountingSyncFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionAccountingSyncFailedWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionAccountingSyncFailedWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionAccountingSyncFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionAccountingSyncFailedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionAccountingSyncFailedWebhookEventTypeConverter))]
public enum SubscriptionAccountingSyncFailedWebhookEventType
{
    SubscriptionAccountingSyncFailed,
}

sealed class SubscriptionAccountingSyncFailedWebhookEventTypeConverter
    : JsonConverter<SubscriptionAccountingSyncFailedWebhookEventType>
{
    public override SubscriptionAccountingSyncFailedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.accounting_sync_failed" =>
                SubscriptionAccountingSyncFailedWebhookEventType.SubscriptionAccountingSyncFailed,
            _ => (SubscriptionAccountingSyncFailedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionAccountingSyncFailedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionAccountingSyncFailedWebhookEventType.SubscriptionAccountingSyncFailed =>
                    "subscription.accounting_sync_failed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
