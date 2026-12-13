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
/// Issued when an invoice transitions to the "issued" state.
///
/// <para>By default, Orb doesn't send this event for an invoice with no line items,
/// such as an invoice whose only usage prices had no usage in the period.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<InvoiceIssuedWebhookEvent, InvoiceIssuedWebhookEventFromRaw>)
)]
public sealed record class InvoiceIssuedWebhookEvent : JsonModel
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
    public required ApiEnum<string, InvoiceIssuedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceIssuedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceIssuedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceIssuedWebhookEventProperties>("properties");
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceIssuedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, InvoiceIssuedWebhookEventType>>(
                "type"
            );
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

    public InvoiceIssuedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceIssuedWebhookEvent(InvoiceIssuedWebhookEvent invoiceIssuedWebhookEvent)
        : base(invoiceIssuedWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceIssuedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceIssuedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceIssuedWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceIssuedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceIssuedWebhookEventFromRaw : IFromRawJson<InvoiceIssuedWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceIssuedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceIssuedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoiceIssuedWebhookEventPayloadStyleConverter))]
public enum InvoiceIssuedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceIssuedWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceIssuedWebhookEventPayloadStyle>
{
    public override InvoiceIssuedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceIssuedWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceIssuedWebhookEventPayloadStyle.Standard,
            _ => (InvoiceIssuedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceIssuedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceIssuedWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceIssuedWebhookEventPayloadStyle.Standard => "standard",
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
        InvoiceIssuedWebhookEventProperties,
        InvoiceIssuedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceIssuedWebhookEventProperties : JsonModel
{
    public required bool AutomaticallyMarkedAsPaid
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("automatically_marked_as_paid");
        }
        init { this._rawData.Set("automatically_marked_as_paid", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AutomaticallyMarkedAsPaid;
    }

    public InvoiceIssuedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceIssuedWebhookEventProperties(
        InvoiceIssuedWebhookEventProperties invoiceIssuedWebhookEventProperties
    )
        : base(invoiceIssuedWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceIssuedWebhookEventProperties(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceIssuedWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceIssuedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceIssuedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public InvoiceIssuedWebhookEventProperties(bool automaticallyMarkedAsPaid)
        : this()
    {
        this.AutomaticallyMarkedAsPaid = automaticallyMarkedAsPaid;
    }
}

class InvoiceIssuedWebhookEventPropertiesFromRaw : IFromRawJson<InvoiceIssuedWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceIssuedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceIssuedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceIssuedWebhookEventTypeConverter))]
public enum InvoiceIssuedWebhookEventType
{
    InvoiceIssued,
}

sealed class InvoiceIssuedWebhookEventTypeConverter : JsonConverter<InvoiceIssuedWebhookEventType>
{
    public override InvoiceIssuedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.issued" => InvoiceIssuedWebhookEventType.InvoiceIssued,
            _ => (InvoiceIssuedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceIssuedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceIssuedWebhookEventType.InvoiceIssued => "invoice.issued",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
