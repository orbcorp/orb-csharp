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
/// Issued when an invoice is marked as void.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceManuallyMarkedAsVoidWebhookEvent,
        InvoiceManuallyMarkedAsVoidWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceManuallyMarkedAsVoidWebhookEvent : JsonModel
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
        InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required JsonElement Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotAbsentElement("properties");
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceManuallyMarkedAsVoidWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceManuallyMarkedAsVoidWebhookEventType>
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
        _ = this.Properties;
        this.Type.Validate();
    }

    public InvoiceManuallyMarkedAsVoidWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceManuallyMarkedAsVoidWebhookEvent(
        InvoiceManuallyMarkedAsVoidWebhookEvent invoiceManuallyMarkedAsVoidWebhookEvent
    )
        : base(invoiceManuallyMarkedAsVoidWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceManuallyMarkedAsVoidWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceManuallyMarkedAsVoidWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceManuallyMarkedAsVoidWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceManuallyMarkedAsVoidWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceManuallyMarkedAsVoidWebhookEventFromRaw
    : IFromRawJson<InvoiceManuallyMarkedAsVoidWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceManuallyMarkedAsVoidWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceManuallyMarkedAsVoidWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyleConverter))]
public enum InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyle>
{
    public override InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyle.Standard,
            _ => (InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceManuallyMarkedAsVoidWebhookEventPayloadStyle.Standard => "standard",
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
[JsonConverter(typeof(InvoiceManuallyMarkedAsVoidWebhookEventTypeConverter))]
public enum InvoiceManuallyMarkedAsVoidWebhookEventType
{
    InvoiceManuallyMarkedAsVoid,
}

sealed class InvoiceManuallyMarkedAsVoidWebhookEventTypeConverter
    : JsonConverter<InvoiceManuallyMarkedAsVoidWebhookEventType>
{
    public override InvoiceManuallyMarkedAsVoidWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.manually_marked_as_void" =>
                InvoiceManuallyMarkedAsVoidWebhookEventType.InvoiceManuallyMarkedAsVoid,
            _ => (InvoiceManuallyMarkedAsVoidWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceManuallyMarkedAsVoidWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceManuallyMarkedAsVoidWebhookEventType.InvoiceManuallyMarkedAsVoid =>
                    "invoice.manually_marked_as_void",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
