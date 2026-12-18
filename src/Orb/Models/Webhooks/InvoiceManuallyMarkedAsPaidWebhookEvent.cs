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
/// Issued when an invoice is manually marked as paid.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceManuallyMarkedAsPaidWebhookEvent,
        InvoiceManuallyMarkedAsPaidWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceManuallyMarkedAsPaidWebhookEvent : JsonModel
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
        InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceManuallyMarkedAsPaidWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceManuallyMarkedAsPaidWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceManuallyMarkedAsPaidWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceManuallyMarkedAsPaidWebhookEventType>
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

    public InvoiceManuallyMarkedAsPaidWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceManuallyMarkedAsPaidWebhookEvent(
        InvoiceManuallyMarkedAsPaidWebhookEvent invoiceManuallyMarkedAsPaidWebhookEvent
    )
        : base(invoiceManuallyMarkedAsPaidWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceManuallyMarkedAsPaidWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceManuallyMarkedAsPaidWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceManuallyMarkedAsPaidWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceManuallyMarkedAsPaidWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceManuallyMarkedAsPaidWebhookEventFromRaw
    : IFromRawJson<InvoiceManuallyMarkedAsPaidWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceManuallyMarkedAsPaidWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceManuallyMarkedAsPaidWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyleConverter))]
public enum InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyle>
{
    public override InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyle.Standard,
            _ => (InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceManuallyMarkedAsPaidWebhookEventPayloadStyle.Standard => "standard",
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
        InvoiceManuallyMarkedAsPaidWebhookEventProperties,
        InvoiceManuallyMarkedAsPaidWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceManuallyMarkedAsPaidWebhookEventProperties : JsonModel
{
    public required string? ExternalID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("external_id");
        }
        init { this._rawData.Set("external_id", value); }
    }

    public required string? Notes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("notes");
        }
        init { this._rawData.Set("notes", value); }
    }

    public required System::DateTimeOffset? PaymentReceivedDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("payment_received_date");
        }
        init { this._rawData.Set("payment_received_date", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ExternalID;
        _ = this.Notes;
        _ = this.PaymentReceivedDate;
    }

    public InvoiceManuallyMarkedAsPaidWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceManuallyMarkedAsPaidWebhookEventProperties(
        InvoiceManuallyMarkedAsPaidWebhookEventProperties invoiceManuallyMarkedAsPaidWebhookEventProperties
    )
        : base(invoiceManuallyMarkedAsPaidWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceManuallyMarkedAsPaidWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceManuallyMarkedAsPaidWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceManuallyMarkedAsPaidWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceManuallyMarkedAsPaidWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceManuallyMarkedAsPaidWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceManuallyMarkedAsPaidWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceManuallyMarkedAsPaidWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceManuallyMarkedAsPaidWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceManuallyMarkedAsPaidWebhookEventTypeConverter))]
public enum InvoiceManuallyMarkedAsPaidWebhookEventType
{
    InvoiceManuallyMarkedAsPaid,
}

sealed class InvoiceManuallyMarkedAsPaidWebhookEventTypeConverter
    : JsonConverter<InvoiceManuallyMarkedAsPaidWebhookEventType>
{
    public override InvoiceManuallyMarkedAsPaidWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.manually_marked_as_paid" =>
                InvoiceManuallyMarkedAsPaidWebhookEventType.InvoiceManuallyMarkedAsPaid,
            _ => (InvoiceManuallyMarkedAsPaidWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceManuallyMarkedAsPaidWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceManuallyMarkedAsPaidWebhookEventType.InvoiceManuallyMarkedAsPaid =>
                    "invoice.manually_marked_as_paid",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
