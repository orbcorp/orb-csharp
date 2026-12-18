using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Customers;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a customer accounting sync fails.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerAccountingSyncFailedWebhookEvent,
        CustomerAccountingSyncFailedWebhookEventFromRaw
    >)
)]
public sealed record class CustomerAccountingSyncFailedWebhookEvent : JsonModel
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

    public required CustomerAccountingSyncFailedWebhookEventAccountingSyncRecord AccountingSyncRecord
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerAccountingSyncFailedWebhookEventAccountingSyncRecord>(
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
    /// A customer is a buyer of your products, and the other party to the billing relationship.
    ///
    /// <para>In Orb, customers are assigned system generated identifiers automatically,
    /// but it's often desirable to have these match existing identifiers in your
    /// system. To avoid having to denormalize Orb ID information, you can pass in
    /// an `external_customer_id` with your own identifier. See [Customer ID Aliases](/events-and-metrics/customer-aliases)
    /// for further information about how these aliases work in Orb.</para>
    ///
    /// <para>In addition to having an identifier in your system, a customer may
    /// exist in a payment provider solution like Stripe. Use the `payment_provider_id`
    /// and the `payment_provider` enum field to express this mapping.</para>
    ///
    /// <para>A customer also has a timezone (from the standard [IANA timezone database](https://www.iana.org/time-zones)),
    /// which defaults to your account's timezone. See [Timezone localization](/essentials/timezones)
    /// for information on what this timezone parameter influences within Orb.</para>
    /// </summary>
    public required Customer Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Customer>("customer");
        }
        init { this._rawData.Set("customer", value); }
    }

    /// <summary>
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<
        string,
        CustomerAccountingSyncFailedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerAccountingSyncFailedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required CustomerAccountingSyncFailedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerAccountingSyncFailedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, CustomerAccountingSyncFailedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerAccountingSyncFailedWebhookEventType>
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
        this.Customer.Validate();
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public CustomerAccountingSyncFailedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerAccountingSyncFailedWebhookEvent(
        CustomerAccountingSyncFailedWebhookEvent customerAccountingSyncFailedWebhookEvent
    )
        : base(customerAccountingSyncFailedWebhookEvent) { }
#pragma warning restore CS8618

    public CustomerAccountingSyncFailedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerAccountingSyncFailedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerAccountingSyncFailedWebhookEventFromRaw.FromRawUnchecked"/>
    public static CustomerAccountingSyncFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerAccountingSyncFailedWebhookEventFromRaw
    : IFromRawJson<CustomerAccountingSyncFailedWebhookEvent>
{
    /// <inheritdoc/>
    public CustomerAccountingSyncFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerAccountingSyncFailedWebhookEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CustomerAccountingSyncFailedWebhookEventAccountingSyncRecord,
        CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw
    >)
)]
public sealed record class CustomerAccountingSyncFailedWebhookEventAccountingSyncRecord : JsonModel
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
        CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
    > RecordType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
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
    }

    public CustomerAccountingSyncFailedWebhookEventAccountingSyncRecord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerAccountingSyncFailedWebhookEventAccountingSyncRecord(
        CustomerAccountingSyncFailedWebhookEventAccountingSyncRecord customerAccountingSyncFailedWebhookEventAccountingSyncRecord
    )
        : base(customerAccountingSyncFailedWebhookEventAccountingSyncRecord) { }
#pragma warning restore CS8618

    public CustomerAccountingSyncFailedWebhookEventAccountingSyncRecord(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerAccountingSyncFailedWebhookEventAccountingSyncRecord(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw.FromRawUnchecked"/>
    public static CustomerAccountingSyncFailedWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordFromRaw
    : IFromRawJson<CustomerAccountingSyncFailedWebhookEventAccountingSyncRecord>
{
    /// <inheritdoc/>
    public CustomerAccountingSyncFailedWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerAccountingSyncFailedWebhookEventAccountingSyncRecord.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordTypeConverter)
)]
public enum CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType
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

sealed class CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordTypeConverter
    : JsonConverter<CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType>
{
    public override CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer" =>
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer,
            "invoice" =>
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Invoice,
            "transaction" =>
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Transaction,
            "customer_balance_transaction" =>
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction,
            "credit_note" =>
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CreditNote,
            "subscription" =>
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Subscription,
            "sales_order" =>
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.SalesOrder,
            "block" => CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Block,
            _ => (CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Customer =>
                    "customer",
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Invoice =>
                    "invoice",
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Transaction =>
                    "transaction",
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction =>
                    "customer_balance_transaction",
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.CreditNote =>
                    "credit_note",
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Subscription =>
                    "subscription",
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.SalesOrder =>
                    "sales_order",
                CustomerAccountingSyncFailedWebhookEventAccountingSyncRecordRecordType.Block =>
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
[JsonConverter(typeof(CustomerAccountingSyncFailedWebhookEventPayloadStyleConverter))]
public enum CustomerAccountingSyncFailedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class CustomerAccountingSyncFailedWebhookEventPayloadStyleConverter
    : JsonConverter<CustomerAccountingSyncFailedWebhookEventPayloadStyle>
{
    public override CustomerAccountingSyncFailedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => CustomerAccountingSyncFailedWebhookEventPayloadStyle.Expanded,
            "standard" => CustomerAccountingSyncFailedWebhookEventPayloadStyle.Standard,
            _ => (CustomerAccountingSyncFailedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerAccountingSyncFailedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerAccountingSyncFailedWebhookEventPayloadStyle.Expanded => "expanded",
                CustomerAccountingSyncFailedWebhookEventPayloadStyle.Standard => "standard",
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
        CustomerAccountingSyncFailedWebhookEventProperties,
        CustomerAccountingSyncFailedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class CustomerAccountingSyncFailedWebhookEventProperties : JsonModel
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

    public CustomerAccountingSyncFailedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerAccountingSyncFailedWebhookEventProperties(
        CustomerAccountingSyncFailedWebhookEventProperties customerAccountingSyncFailedWebhookEventProperties
    )
        : base(customerAccountingSyncFailedWebhookEventProperties) { }
#pragma warning restore CS8618

    public CustomerAccountingSyncFailedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerAccountingSyncFailedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerAccountingSyncFailedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static CustomerAccountingSyncFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerAccountingSyncFailedWebhookEventPropertiesFromRaw
    : IFromRawJson<CustomerAccountingSyncFailedWebhookEventProperties>
{
    /// <inheritdoc/>
    public CustomerAccountingSyncFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerAccountingSyncFailedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(CustomerAccountingSyncFailedWebhookEventTypeConverter))]
public enum CustomerAccountingSyncFailedWebhookEventType
{
    CustomerAccountingSyncFailed,
}

sealed class CustomerAccountingSyncFailedWebhookEventTypeConverter
    : JsonConverter<CustomerAccountingSyncFailedWebhookEventType>
{
    public override CustomerAccountingSyncFailedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer.accounting_sync_failed" =>
                CustomerAccountingSyncFailedWebhookEventType.CustomerAccountingSyncFailed,
            _ => (CustomerAccountingSyncFailedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerAccountingSyncFailedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerAccountingSyncFailedWebhookEventType.CustomerAccountingSyncFailed =>
                    "customer.accounting_sync_failed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
