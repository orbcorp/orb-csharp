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
/// Issued when a credit note is marked as void.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CreditNoteMarkedAsVoidWebhookEvent,
        CreditNoteMarkedAsVoidWebhookEventFromRaw
    >)
)]
public sealed record class CreditNoteMarkedAsVoidWebhookEvent : JsonModel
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
    public required ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventPayloadStyle>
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
    public required ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditNoteMarkedAsVoidWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.CreditNote.Validate();
        this.PayloadStyle.Validate();
        _ = this.Properties;
        this.Type.Validate();
    }

    public CreditNoteMarkedAsVoidWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditNoteMarkedAsVoidWebhookEvent(
        CreditNoteMarkedAsVoidWebhookEvent creditNoteMarkedAsVoidWebhookEvent
    )
        : base(creditNoteMarkedAsVoidWebhookEvent) { }
#pragma warning restore CS8618

    public CreditNoteMarkedAsVoidWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditNoteMarkedAsVoidWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditNoteMarkedAsVoidWebhookEventFromRaw.FromRawUnchecked"/>
    public static CreditNoteMarkedAsVoidWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditNoteMarkedAsVoidWebhookEventFromRaw : IFromRawJson<CreditNoteMarkedAsVoidWebhookEvent>
{
    /// <inheritdoc/>
    public CreditNoteMarkedAsVoidWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditNoteMarkedAsVoidWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(CreditNoteMarkedAsVoidWebhookEventPayloadStyleConverter))]
public enum CreditNoteMarkedAsVoidWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class CreditNoteMarkedAsVoidWebhookEventPayloadStyleConverter
    : JsonConverter<CreditNoteMarkedAsVoidWebhookEventPayloadStyle>
{
    public override CreditNoteMarkedAsVoidWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Expanded,
            "standard" => CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Standard,
            _ => (CreditNoteMarkedAsVoidWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditNoteMarkedAsVoidWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Expanded => "expanded",
                CreditNoteMarkedAsVoidWebhookEventPayloadStyle.Standard => "standard",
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
[JsonConverter(typeof(CreditNoteMarkedAsVoidWebhookEventTypeConverter))]
public enum CreditNoteMarkedAsVoidWebhookEventType
{
    CreditNoteMarkedAsVoid,
}

sealed class CreditNoteMarkedAsVoidWebhookEventTypeConverter
    : JsonConverter<CreditNoteMarkedAsVoidWebhookEventType>
{
    public override CreditNoteMarkedAsVoidWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "credit_note.marked_as_void" =>
                CreditNoteMarkedAsVoidWebhookEventType.CreditNoteMarkedAsVoid,
            _ => (CreditNoteMarkedAsVoidWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditNoteMarkedAsVoidWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditNoteMarkedAsVoidWebhookEventType.CreditNoteMarkedAsVoid =>
                    "credit_note.marked_as_void",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
