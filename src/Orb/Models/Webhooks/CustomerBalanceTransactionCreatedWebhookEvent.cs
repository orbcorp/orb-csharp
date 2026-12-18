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
/// Issued when a customer balance transaction is created.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CustomerBalanceTransactionCreatedWebhookEvent,
        CustomerBalanceTransactionCreatedWebhookEventFromRaw
    >)
)]
public sealed record class CustomerBalanceTransactionCreatedWebhookEvent : JsonModel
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
        CustomerBalanceTransactionCreatedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerBalanceTransactionCreatedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required CustomerBalanceTransactionCreatedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerBalanceTransactionCreatedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, CustomerBalanceTransactionCreatedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CustomerBalanceTransactionCreatedWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.Customer.Validate();
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public CustomerBalanceTransactionCreatedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerBalanceTransactionCreatedWebhookEvent(
        CustomerBalanceTransactionCreatedWebhookEvent customerBalanceTransactionCreatedWebhookEvent
    )
        : base(customerBalanceTransactionCreatedWebhookEvent) { }
#pragma warning restore CS8618

    public CustomerBalanceTransactionCreatedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerBalanceTransactionCreatedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerBalanceTransactionCreatedWebhookEventFromRaw.FromRawUnchecked"/>
    public static CustomerBalanceTransactionCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerBalanceTransactionCreatedWebhookEventFromRaw
    : IFromRawJson<CustomerBalanceTransactionCreatedWebhookEvent>
{
    /// <inheritdoc/>
    public CustomerBalanceTransactionCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerBalanceTransactionCreatedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(CustomerBalanceTransactionCreatedWebhookEventPayloadStyleConverter))]
public enum CustomerBalanceTransactionCreatedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class CustomerBalanceTransactionCreatedWebhookEventPayloadStyleConverter
    : JsonConverter<CustomerBalanceTransactionCreatedWebhookEventPayloadStyle>
{
    public override CustomerBalanceTransactionCreatedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => CustomerBalanceTransactionCreatedWebhookEventPayloadStyle.Expanded,
            "standard" => CustomerBalanceTransactionCreatedWebhookEventPayloadStyle.Standard,
            _ => (CustomerBalanceTransactionCreatedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerBalanceTransactionCreatedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerBalanceTransactionCreatedWebhookEventPayloadStyle.Expanded => "expanded",
                CustomerBalanceTransactionCreatedWebhookEventPayloadStyle.Standard => "standard",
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
        CustomerBalanceTransactionCreatedWebhookEventProperties,
        CustomerBalanceTransactionCreatedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class CustomerBalanceTransactionCreatedWebhookEventProperties : JsonModel
{
    public required BalanceTransaction BalanceTransaction
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BalanceTransaction>("balance_transaction");
        }
        init { this._rawData.Set("balance_transaction", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.BalanceTransaction.Validate();
    }

    public CustomerBalanceTransactionCreatedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerBalanceTransactionCreatedWebhookEventProperties(
        CustomerBalanceTransactionCreatedWebhookEventProperties customerBalanceTransactionCreatedWebhookEventProperties
    )
        : base(customerBalanceTransactionCreatedWebhookEventProperties) { }
#pragma warning restore CS8618

    public CustomerBalanceTransactionCreatedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerBalanceTransactionCreatedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerBalanceTransactionCreatedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static CustomerBalanceTransactionCreatedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerBalanceTransactionCreatedWebhookEventProperties(
        BalanceTransaction balanceTransaction
    )
        : this()
    {
        this.BalanceTransaction = balanceTransaction;
    }
}

class CustomerBalanceTransactionCreatedWebhookEventPropertiesFromRaw
    : IFromRawJson<CustomerBalanceTransactionCreatedWebhookEventProperties>
{
    /// <inheritdoc/>
    public CustomerBalanceTransactionCreatedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerBalanceTransactionCreatedWebhookEventProperties.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<BalanceTransaction, BalanceTransactionFromRaw>))]
public sealed record class BalanceTransaction : JsonModel
{
    /// <summary>
    /// A unique id for this transaction.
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

    public required ApiEnum<string, Action> Action
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Action>>("action");
        }
        init { this._rawData.Set("action", value); }
    }

    /// <summary>
    /// The value of the amount changed in the transaction.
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
    /// The creation time of this transaction.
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

    public required CreditNoteTiny? CreditNote
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CreditNoteTiny>("credit_note");
        }
        init { this._rawData.Set("credit_note", value); }
    }

    /// <summary>
    /// An optional description provided for manual customer balance adjustments.
    /// </summary>
    public required string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// The new value of the customer's balance prior to the transaction, in the customer's currency.
    /// </summary>
    public required string EndingBalance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("ending_balance");
        }
        init { this._rawData.Set("ending_balance", value); }
    }

    public required InvoiceTiny? Invoice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<InvoiceTiny>("invoice");
        }
        init { this._rawData.Set("invoice", value); }
    }

    /// <summary>
    /// The original value of the customer's balance prior to the transaction, in
    /// the customer's currency.
    /// </summary>
    public required string StartingBalance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("starting_balance");
        }
        init { this._rawData.Set("starting_balance", value); }
    }

    public required ApiEnum<string, BalanceTransactionType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BalanceTransactionType>>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Action.Validate();
        _ = this.Amount;
        _ = this.CreatedAt;
        this.CreditNote?.Validate();
        _ = this.Description;
        _ = this.EndingBalance;
        this.Invoice?.Validate();
        _ = this.StartingBalance;
        this.Type.Validate();
    }

    public BalanceTransaction() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BalanceTransaction(BalanceTransaction balanceTransaction)
        : base(balanceTransaction) { }
#pragma warning restore CS8618

    public BalanceTransaction(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BalanceTransaction(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BalanceTransactionFromRaw.FromRawUnchecked"/>
    public static BalanceTransaction FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BalanceTransactionFromRaw : IFromRawJson<BalanceTransaction>
{
    /// <inheritdoc/>
    public BalanceTransaction FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BalanceTransaction.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ActionConverter))]
public enum Action
{
    AppliedToInvoice,
    ManualAdjustment,
    ProratedRefund,
    RevertProratedRefund,
    ReturnFromVoiding,
    CreditNoteApplied,
    CreditNoteVoided,
    OverpaymentRefund,
    ExternalPayment,
    SmallInvoiceCarryover,
    PrepaidCommitCancel,
}

sealed class ActionConverter : JsonConverter<Action>
{
    public override Action Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "applied_to_invoice" => Action.AppliedToInvoice,
            "manual_adjustment" => Action.ManualAdjustment,
            "prorated_refund" => Action.ProratedRefund,
            "revert_prorated_refund" => Action.RevertProratedRefund,
            "return_from_voiding" => Action.ReturnFromVoiding,
            "credit_note_applied" => Action.CreditNoteApplied,
            "credit_note_voided" => Action.CreditNoteVoided,
            "overpayment_refund" => Action.OverpaymentRefund,
            "external_payment" => Action.ExternalPayment,
            "small_invoice_carryover" => Action.SmallInvoiceCarryover,
            "prepaid_commit_cancel" => Action.PrepaidCommitCancel,
            _ => (Action)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Action value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Action.AppliedToInvoice => "applied_to_invoice",
                Action.ManualAdjustment => "manual_adjustment",
                Action.ProratedRefund => "prorated_refund",
                Action.RevertProratedRefund => "revert_prorated_refund",
                Action.ReturnFromVoiding => "return_from_voiding",
                Action.CreditNoteApplied => "credit_note_applied",
                Action.CreditNoteVoided => "credit_note_voided",
                Action.OverpaymentRefund => "overpayment_refund",
                Action.ExternalPayment => "external_payment",
                Action.SmallInvoiceCarryover => "small_invoice_carryover",
                Action.PrepaidCommitCancel => "prepaid_commit_cancel",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(BalanceTransactionTypeConverter))]
public enum BalanceTransactionType
{
    Increment,
    Decrement,
}

sealed class BalanceTransactionTypeConverter : JsonConverter<BalanceTransactionType>
{
    public override BalanceTransactionType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "increment" => BalanceTransactionType.Increment,
            "decrement" => BalanceTransactionType.Decrement,
            _ => (BalanceTransactionType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BalanceTransactionType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BalanceTransactionType.Increment => "increment",
                BalanceTransactionType.Decrement => "decrement",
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
[JsonConverter(typeof(CustomerBalanceTransactionCreatedWebhookEventTypeConverter))]
public enum CustomerBalanceTransactionCreatedWebhookEventType
{
    CustomerBalanceTransactionCreated,
}

sealed class CustomerBalanceTransactionCreatedWebhookEventTypeConverter
    : JsonConverter<CustomerBalanceTransactionCreatedWebhookEventType>
{
    public override CustomerBalanceTransactionCreatedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "customer.balance_transaction_created" =>
                CustomerBalanceTransactionCreatedWebhookEventType.CustomerBalanceTransactionCreated,
            _ => (CustomerBalanceTransactionCreatedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CustomerBalanceTransactionCreatedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CustomerBalanceTransactionCreatedWebhookEventType.CustomerBalanceTransactionCreated =>
                    "customer.balance_transaction_created",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
