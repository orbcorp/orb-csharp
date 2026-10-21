using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a collections-automation schedule step is executed for an invoice.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceAutomationScheduleStepExecutedWebhookEvent,
        InvoiceAutomationScheduleStepExecutedWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceAutomationScheduleStepExecutedWebhookEvent : JsonModel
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
    /// The invoice fields a consumer needs to run their own notification flows without
    /// a follow-up API call, mirroring the variables Orb's own automation emails
    /// render against.
    /// </summary>
    public required Invoice Invoice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Invoice>("invoice");
        }
        init { this._rawData.Set("invoice", value); }
    }

    /// <summary>
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<
        string,
        InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceAutomationScheduleStepExecutedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceAutomationScheduleStepExecutedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.Invoice.Validate();
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public InvoiceAutomationScheduleStepExecutedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceAutomationScheduleStepExecutedWebhookEvent(
        InvoiceAutomationScheduleStepExecutedWebhookEvent invoiceAutomationScheduleStepExecutedWebhookEvent
    )
        : base(invoiceAutomationScheduleStepExecutedWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceAutomationScheduleStepExecutedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceAutomationScheduleStepExecutedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceAutomationScheduleStepExecutedWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceAutomationScheduleStepExecutedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceAutomationScheduleStepExecutedWebhookEventFromRaw
    : IFromRawJson<InvoiceAutomationScheduleStepExecutedWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceAutomationScheduleStepExecutedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceAutomationScheduleStepExecutedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The invoice fields a consumer needs to run their own notification flows without
/// a follow-up API call, mirroring the variables Orb's own automation emails render against.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Invoice, InvoiceFromRaw>))]
public sealed record class Invoice : JsonModel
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

    public required string AmountDue
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("amount_due");
        }
        init { this._rawData.Set("amount_due", value); }
    }

    public required string Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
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

    public required string CustomerName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_name");
        }
        init { this._rawData.Set("customer_name", value); }
    }

    public required string? DueDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("due_date");
        }
        init { this._rawData.Set("due_date", value); }
    }

    public required string? ExternalCustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("external_customer_id");
        }
        init { this._rawData.Set("external_customer_id", value); }
    }

    public required string? HostedInvoiceUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("hosted_invoice_url");
        }
        init { this._rawData.Set("hosted_invoice_url", value); }
    }

    public required System::DateTimeOffset InvoiceDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("invoice_date");
        }
        init { this._rawData.Set("invoice_date", value); }
    }

    public required string InvoiceNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("invoice_number");
        }
        init { this._rawData.Set("invoice_number", value); }
    }

    public required System::DateTimeOffset? IssuedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("issued_at");
        }
        init { this._rawData.Set("issued_at", value); }
    }

    public required string? Memo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("memo");
        }
        init { this._rawData.Set("memo", value); }
    }

    public required string? PaymentMethodLastFourDigits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_method_last_four_digits");
        }
        init { this._rawData.Set("payment_method_last_four_digits", value); }
    }

    public required string Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public required string? SubscriptionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subscription_id");
        }
        init { this._rawData.Set("subscription_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.AmountDue;
        _ = this.Currency;
        _ = this.CustomerID;
        _ = this.CustomerName;
        _ = this.DueDate;
        _ = this.ExternalCustomerID;
        _ = this.HostedInvoiceUrl;
        _ = this.InvoiceDate;
        _ = this.InvoiceNumber;
        _ = this.IssuedAt;
        _ = this.Memo;
        _ = this.PaymentMethodLastFourDigits;
        _ = this.Status;
        _ = this.SubscriptionID;
    }

    public Invoice() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Invoice(Invoice invoice)
        : base(invoice) { }
#pragma warning restore CS8618

    public Invoice(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Invoice(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceFromRaw.FromRawUnchecked"/>
    public static Invoice FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceFromRaw : IFromRawJson<Invoice>
{
    /// <inheritdoc/>
    public Invoice FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Invoice.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyleConverter))]
public enum InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle>
{
    public override InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Standard,
            _ => (InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Expanded =>
                    "expanded",
                InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Standard =>
                    "standard",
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
        InvoiceAutomationScheduleStepExecutedWebhookEventProperties,
        InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceAutomationScheduleStepExecutedWebhookEventProperties : JsonModel
{
    public required IReadOnlyList<InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction> Actions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction>
            >("actions");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction>
            >("actions", ImmutableArray.ToImmutableArray(value));
        }
    }

    public required string? AutomationScheduleTemplateID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("automation_schedule_template_id");
        }
        init { this._rawData.Set("automation_schedule_template_id", value); }
    }

    public required string? AutomationScheduleTemplateName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("automation_schedule_template_name");
        }
        init { this._rawData.Set("automation_schedule_template_name", value); }
    }

    public required System::DateTimeOffset ExecutedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("executed_at");
        }
        init { this._rawData.Set("executed_at", value); }
    }

    public required string Label
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("label");
        }
        init { this._rawData.Set("label", value); }
    }

    public required System::DateTimeOffset ScheduledAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("scheduled_at");
        }
        init { this._rawData.Set("scheduled_at", value); }
    }

    public required string StepID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("step_id");
        }
        init { this._rawData.Set("step_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Actions)
        {
            item.Validate();
        }
        _ = this.AutomationScheduleTemplateID;
        _ = this.AutomationScheduleTemplateName;
        _ = this.ExecutedAt;
        _ = this.Label;
        _ = this.ScheduledAt;
        _ = this.StepID;
    }

    public InvoiceAutomationScheduleStepExecutedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceAutomationScheduleStepExecutedWebhookEventProperties(
        InvoiceAutomationScheduleStepExecutedWebhookEventProperties invoiceAutomationScheduleStepExecutedWebhookEventProperties
    )
        : base(invoiceAutomationScheduleStepExecutedWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceAutomationScheduleStepExecutedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceAutomationScheduleStepExecutedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceAutomationScheduleStepExecutedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceAutomationScheduleStepExecutedWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceAutomationScheduleStepExecutedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceAutomationScheduleStepExecutedWebhookEventProperties.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesActionConverter))]
public record class InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction(
        SendEmail value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction(
        RetryPayment value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SendEmail"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSendEmail(out var value)) {
    ///     // `value` is of type `SendEmail`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSendEmail([NotNullWhen(true)] out SendEmail? value)
    {
        value = this.Value as SendEmail;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RetryPayment"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRetryPayment(out var value)) {
    ///     // `value` is of type `RetryPayment`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRetryPayment([NotNullWhen(true)] out RetryPayment? value)
    {
        value = this.Value as RetryPayment;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (SendEmail value) =&gt; {...},
    ///     (RetryPayment value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<SendEmail> sendEmail,
        System::Action<RetryPayment> retryPayment
    )
    {
        switch (this.Value)
        {
            case SendEmail value:
                sendEmail(value);
                break;
            case RetryPayment value:
                retryPayment(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (SendEmail value) =&gt; {...},
    ///     (RetryPayment value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<SendEmail, T> sendEmail,
        System::Func<RetryPayment, T> retryPayment
    )
    {
        return this.Value switch
        {
            SendEmail value => sendEmail(value),
            RetryPayment value => retryPayment(value),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction"
            ),
        };
    }

    public static implicit operator InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction(
        SendEmail value
    ) => new(value);

    public static implicit operator InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction(
        RetryPayment value
    ) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new OrbInvalidDataException(
                "Data did not match any variant of InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction"
            );
        }
        this.Switch((sendEmail) => sendEmail.Validate(), (retryPayment) => retryPayment.Validate());
    }

    public virtual bool Equals(
        InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction? other
    ) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            SendEmail _ => 0,
            RetryPayment _ => 1,
            _ => -1,
        };
    }
}

sealed class InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesActionConverter
    : JsonConverter<InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction>
{
    public override InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? actionType;
        try
        {
            actionType = element.GetProperty("action_type").GetString();
        }
        catch
        {
            actionType = null;
        }

        switch (actionType)
        {
            case "send_email":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<SendEmail>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "retry_payment":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RetryPayment>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction(
                    element
                );
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(typeof(JsonModelConverter<SendEmail, SendEmailFromRaw>))]
public sealed record class SendEmail : JsonModel
{
    public required string? Recipient
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("recipient");
        }
        init { this._rawData.Set("recipient", value); }
    }

    public required bool Sent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("sent");
        }
        init { this._rawData.Set("sent", value); }
    }

    public ApiEnum<string, ActionType>? ActionType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ActionType>>("action_type");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("action_type", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Recipient;
        _ = this.Sent;
        this.ActionType?.Validate();
    }

    public SendEmail() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SendEmail(SendEmail sendEmail)
        : base(sendEmail) { }
#pragma warning restore CS8618

    public SendEmail(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SendEmail(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SendEmailFromRaw.FromRawUnchecked"/>
    public static SendEmail FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SendEmailFromRaw : IFromRawJson<SendEmail>
{
    /// <inheritdoc/>
    public SendEmail FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        SendEmail.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ActionTypeConverter))]
public enum ActionType
{
    SendEmail,
}

sealed class ActionTypeConverter : JsonConverter<ActionType>
{
    public override ActionType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "send_email" => ActionType.SendEmail,
            _ => (ActionType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ActionType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ActionType.SendEmail => "send_email",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<RetryPayment, RetryPaymentFromRaw>))]
public sealed record class RetryPayment : JsonModel
{
    public required string? AmountAttempted
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("amount_attempted");
        }
        init { this._rawData.Set("amount_attempted", value); }
    }

    public required string? Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    public required string? FailureReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("failure_reason");
        }
        init { this._rawData.Set("failure_reason", value); }
    }

    public required ApiEnum<string, Outcome> Outcome
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Outcome>>("outcome");
        }
        init { this._rawData.Set("outcome", value); }
    }

    public required string? PaymentProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_provider");
        }
        init { this._rawData.Set("payment_provider", value); }
    }

    public required string? PaymentProviderTransactionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_provider_transaction_id");
        }
        init { this._rawData.Set("payment_provider_transaction_id", value); }
    }

    public required string? PaymentTransactionRecordID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_transaction_record_id");
        }
        init { this._rawData.Set("payment_transaction_record_id", value); }
    }

    public ApiEnum<string, RetryPaymentActionType>? ActionType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, RetryPaymentActionType>>(
                "action_type"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("action_type", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AmountAttempted;
        _ = this.Currency;
        _ = this.FailureReason;
        this.Outcome.Validate();
        _ = this.PaymentProvider;
        _ = this.PaymentProviderTransactionID;
        _ = this.PaymentTransactionRecordID;
        this.ActionType?.Validate();
    }

    public RetryPayment() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public RetryPayment(RetryPayment retryPayment)
        : base(retryPayment) { }
#pragma warning restore CS8618

    public RetryPayment(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    RetryPayment(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RetryPaymentFromRaw.FromRawUnchecked"/>
    public static RetryPayment FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RetryPaymentFromRaw : IFromRawJson<RetryPayment>
{
    /// <inheritdoc/>
    public RetryPayment FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        RetryPayment.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(OutcomeConverter))]
public enum Outcome
{
    Succeeded,
    Failed,
    Skipped,
}

sealed class OutcomeConverter : JsonConverter<Outcome>
{
    public override Outcome Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "succeeded" => Outcome.Succeeded,
            "failed" => Outcome.Failed,
            "skipped" => Outcome.Skipped,
            _ => (Outcome)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Outcome value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Outcome.Succeeded => "succeeded",
                Outcome.Failed => "failed",
                Outcome.Skipped => "skipped",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(RetryPaymentActionTypeConverter))]
public enum RetryPaymentActionType
{
    RetryPayment,
}

sealed class RetryPaymentActionTypeConverter : JsonConverter<RetryPaymentActionType>
{
    public override RetryPaymentActionType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "retry_payment" => RetryPaymentActionType.RetryPayment,
            _ => (RetryPaymentActionType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        RetryPaymentActionType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                RetryPaymentActionType.RetryPayment => "retry_payment",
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
[JsonConverter(typeof(InvoiceAutomationScheduleStepExecutedWebhookEventTypeConverter))]
public enum InvoiceAutomationScheduleStepExecutedWebhookEventType
{
    InvoiceAutomationScheduleStepExecuted,
}

sealed class InvoiceAutomationScheduleStepExecutedWebhookEventTypeConverter
    : JsonConverter<InvoiceAutomationScheduleStepExecutedWebhookEventType>
{
    public override InvoiceAutomationScheduleStepExecutedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.automation_schedule_step_executed" =>
                InvoiceAutomationScheduleStepExecutedWebhookEventType.InvoiceAutomationScheduleStepExecuted,
            _ => (InvoiceAutomationScheduleStepExecutedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceAutomationScheduleStepExecutedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceAutomationScheduleStepExecutedWebhookEventType.InvoiceAutomationScheduleStepExecuted =>
                    "invoice.automation_schedule_step_executed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
