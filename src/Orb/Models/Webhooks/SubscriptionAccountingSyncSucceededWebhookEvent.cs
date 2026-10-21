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
/// Issued when a subscription accounting sync succeeds.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionAccountingSyncSucceededWebhookEvent,
        SubscriptionAccountingSyncSucceededWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionAccountingSyncSucceededWebhookEvent : JsonModel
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

    public required SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord AccountingSyncRecord
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord>(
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
        SubscriptionAccountingSyncSucceededWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionAccountingSyncSucceededWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SubscriptionAccountingSyncSucceededWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionAccountingSyncSucceededWebhookEventProperties>(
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
    public required ApiEnum<string, SubscriptionAccountingSyncSucceededWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionAccountingSyncSucceededWebhookEventType>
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

    public SubscriptionAccountingSyncSucceededWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionAccountingSyncSucceededWebhookEvent(
        SubscriptionAccountingSyncSucceededWebhookEvent subscriptionAccountingSyncSucceededWebhookEvent
    )
        : base(subscriptionAccountingSyncSucceededWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionAccountingSyncSucceededWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionAccountingSyncSucceededWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionAccountingSyncSucceededWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionAccountingSyncSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionAccountingSyncSucceededWebhookEventFromRaw
    : IFromRawJson<SubscriptionAccountingSyncSucceededWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionAccountingSyncSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionAccountingSyncSucceededWebhookEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord,
        SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw
    >)
)]
public sealed record class SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord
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
        SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
    > RecordType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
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

    public SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord subscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord
    )
        : base(subscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord) { }
#pragma warning restore CS8618

    public SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw.FromRawUnchecked"/>
    public static SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw
    : IFromRawJson<SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord>
{
    /// <inheritdoc/>
    public SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecord.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeConverter)
)]
public enum SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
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

sealed class SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeConverter
    : JsonConverter<SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType>
{
    public override SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer" =>
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            "invoice" =>
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice,
            "transaction" =>
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction,
            "customer_balance_transaction" =>
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction,
            "credit_note" =>
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote,
            "subscription" =>
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription,
            "sales_order" =>
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder,
            "block" =>
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block,
            _ => (SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType)(
                -1
            ),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer =>
                    "customer",
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice =>
                    "invoice",
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction =>
                    "transaction",
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction =>
                    "customer_balance_transaction",
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote =>
                    "credit_note",
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription =>
                    "subscription",
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder =>
                    "sales_order",
                SubscriptionAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block =>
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
[JsonConverter(typeof(SubscriptionAccountingSyncSucceededWebhookEventPayloadStyleConverter))]
public enum SubscriptionAccountingSyncSucceededWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionAccountingSyncSucceededWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionAccountingSyncSucceededWebhookEventPayloadStyle>
{
    public override SubscriptionAccountingSyncSucceededWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionAccountingSyncSucceededWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionAccountingSyncSucceededWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionAccountingSyncSucceededWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionAccountingSyncSucceededWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionAccountingSyncSucceededWebhookEventPayloadStyle.Standard => "standard",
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
        SubscriptionAccountingSyncSucceededWebhookEventProperties,
        SubscriptionAccountingSyncSucceededWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionAccountingSyncSucceededWebhookEventProperties : JsonModel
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

    public SubscriptionAccountingSyncSucceededWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionAccountingSyncSucceededWebhookEventProperties(
        SubscriptionAccountingSyncSucceededWebhookEventProperties subscriptionAccountingSyncSucceededWebhookEventProperties
    )
        : base(subscriptionAccountingSyncSucceededWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionAccountingSyncSucceededWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionAccountingSyncSucceededWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionAccountingSyncSucceededWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionAccountingSyncSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SubscriptionAccountingSyncSucceededWebhookEventProperties(string connectionType)
        : this()
    {
        this.ConnectionType = connectionType;
    }
}

class SubscriptionAccountingSyncSucceededWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionAccountingSyncSucceededWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionAccountingSyncSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionAccountingSyncSucceededWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionAccountingSyncSucceededWebhookEventTypeConverter))]
public enum SubscriptionAccountingSyncSucceededWebhookEventType
{
    SubscriptionAccountingSyncSucceeded,
}

sealed class SubscriptionAccountingSyncSucceededWebhookEventTypeConverter
    : JsonConverter<SubscriptionAccountingSyncSucceededWebhookEventType>
{
    public override SubscriptionAccountingSyncSucceededWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.accounting_sync_succeeded" =>
                SubscriptionAccountingSyncSucceededWebhookEventType.SubscriptionAccountingSyncSucceeded,
            _ => (SubscriptionAccountingSyncSucceededWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionAccountingSyncSucceededWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionAccountingSyncSucceededWebhookEventType.SubscriptionAccountingSyncSucceeded =>
                    "subscription.accounting_sync_succeeded",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
