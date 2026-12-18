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
/// Issued when a customer accounting sync succeeds.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerAccountingSyncSucceededWebhookEvent,
        CustomerAccountingSyncSucceededWebhookEventFromRaw
    >)
)]
public sealed record class CustomerAccountingSyncSucceededWebhookEvent : JsonModel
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

    public required CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord AccountingSyncRecord
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord>(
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
        CustomerAccountingSyncSucceededWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required CustomerAccountingSyncSucceededWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerAccountingSyncSucceededWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerAccountingSyncSucceededWebhookEventType>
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

    public CustomerAccountingSyncSucceededWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerAccountingSyncSucceededWebhookEvent(
        CustomerAccountingSyncSucceededWebhookEvent customerAccountingSyncSucceededWebhookEvent
    )
        : base(customerAccountingSyncSucceededWebhookEvent) { }
#pragma warning restore CS8618

    public CustomerAccountingSyncSucceededWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerAccountingSyncSucceededWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerAccountingSyncSucceededWebhookEventFromRaw.FromRawUnchecked"/>
    public static CustomerAccountingSyncSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerAccountingSyncSucceededWebhookEventFromRaw
    : IFromRawJson<CustomerAccountingSyncSucceededWebhookEvent>
{
    /// <inheritdoc/>
    public CustomerAccountingSyncSucceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerAccountingSyncSucceededWebhookEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord,
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw
    >)
)]
public sealed record class CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord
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
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
    > RecordType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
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

    public CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord customerAccountingSyncSucceededWebhookEventAccountingSyncRecord
    )
        : base(customerAccountingSyncSucceededWebhookEventAccountingSyncRecord) { }
#pragma warning restore CS8618

    public CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw.FromRawUnchecked"/>
    public static CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordFromRaw
    : IFromRawJson<CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord>
{
    /// <inheritdoc/>
    public CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecord.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeConverter)
)]
public enum CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType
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

sealed class CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordTypeConverter
    : JsonConverter<CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType>
{
    public override CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer" =>
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer,
            "invoice" =>
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice,
            "transaction" =>
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction,
            "customer_balance_transaction" =>
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction,
            "credit_note" =>
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote,
            "subscription" =>
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription,
            "sales_order" =>
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder,
            "block" =>
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block,
            _ => (CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Customer =>
                    "customer",
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Invoice =>
                    "invoice",
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Transaction =>
                    "transaction",
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CustomerBalanceTransaction =>
                    "customer_balance_transaction",
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.CreditNote =>
                    "credit_note",
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Subscription =>
                    "subscription",
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.SalesOrder =>
                    "sales_order",
                CustomerAccountingSyncSucceededWebhookEventAccountingSyncRecordRecordType.Block =>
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
[JsonConverter(typeof(CustomerAccountingSyncSucceededWebhookEventPayloadStyleConverter))]
public enum CustomerAccountingSyncSucceededWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class CustomerAccountingSyncSucceededWebhookEventPayloadStyleConverter
    : JsonConverter<CustomerAccountingSyncSucceededWebhookEventPayloadStyle>
{
    public override CustomerAccountingSyncSucceededWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Expanded,
            "standard" => CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Standard,
            _ => (CustomerAccountingSyncSucceededWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerAccountingSyncSucceededWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Expanded => "expanded",
                CustomerAccountingSyncSucceededWebhookEventPayloadStyle.Standard => "standard",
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
        CustomerAccountingSyncSucceededWebhookEventProperties,
        CustomerAccountingSyncSucceededWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class CustomerAccountingSyncSucceededWebhookEventProperties : JsonModel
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

    public CustomerAccountingSyncSucceededWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerAccountingSyncSucceededWebhookEventProperties(
        CustomerAccountingSyncSucceededWebhookEventProperties customerAccountingSyncSucceededWebhookEventProperties
    )
        : base(customerAccountingSyncSucceededWebhookEventProperties) { }
#pragma warning restore CS8618

    public CustomerAccountingSyncSucceededWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerAccountingSyncSucceededWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerAccountingSyncSucceededWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static CustomerAccountingSyncSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerAccountingSyncSucceededWebhookEventProperties(string connectionType)
        : this()
    {
        this.ConnectionType = connectionType;
    }
}

class CustomerAccountingSyncSucceededWebhookEventPropertiesFromRaw
    : IFromRawJson<CustomerAccountingSyncSucceededWebhookEventProperties>
{
    /// <inheritdoc/>
    public CustomerAccountingSyncSucceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerAccountingSyncSucceededWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(CustomerAccountingSyncSucceededWebhookEventTypeConverter))]
public enum CustomerAccountingSyncSucceededWebhookEventType
{
    CustomerAccountingSyncSucceeded,
}

sealed class CustomerAccountingSyncSucceededWebhookEventTypeConverter
    : JsonConverter<CustomerAccountingSyncSucceededWebhookEventType>
{
    public override CustomerAccountingSyncSucceededWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer.accounting_sync_succeeded" =>
                CustomerAccountingSyncSucceededWebhookEventType.CustomerAccountingSyncSucceeded,
            _ => (CustomerAccountingSyncSucceededWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerAccountingSyncSucceededWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerAccountingSyncSucceededWebhookEventType.CustomerAccountingSyncSucceeded =>
                    "customer.accounting_sync_succeeded",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
