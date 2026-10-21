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
/// Issued when a credit note is created.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<CreditNoteIssuedWebhookEvent, CreditNoteIssuedWebhookEventFromRaw>)
)]
public sealed record class CreditNoteIssuedWebhookEvent : JsonModel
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
    public required ApiEnum<string, CreditNoteIssuedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CreditNoteIssuedWebhookEventPayloadStyle>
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
    public required ApiEnum<string, CreditNoteIssuedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, CreditNoteIssuedWebhookEventType>>(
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
        this.CreditNote.Validate();
        this.PayloadStyle.Validate();
        _ = this.Properties;
        this.Type.Validate();
    }

    public CreditNoteIssuedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditNoteIssuedWebhookEvent(CreditNoteIssuedWebhookEvent creditNoteIssuedWebhookEvent)
        : base(creditNoteIssuedWebhookEvent) { }
#pragma warning restore CS8618

    public CreditNoteIssuedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditNoteIssuedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditNoteIssuedWebhookEventFromRaw.FromRawUnchecked"/>
    public static CreditNoteIssuedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditNoteIssuedWebhookEventFromRaw : IFromRawJson<CreditNoteIssuedWebhookEvent>
{
    /// <inheritdoc/>
    public CreditNoteIssuedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditNoteIssuedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(CreditNoteIssuedWebhookEventPayloadStyleConverter))]
public enum CreditNoteIssuedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class CreditNoteIssuedWebhookEventPayloadStyleConverter
    : JsonConverter<CreditNoteIssuedWebhookEventPayloadStyle>
{
    public override CreditNoteIssuedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => CreditNoteIssuedWebhookEventPayloadStyle.Expanded,
            "standard" => CreditNoteIssuedWebhookEventPayloadStyle.Standard,
            _ => (CreditNoteIssuedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditNoteIssuedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditNoteIssuedWebhookEventPayloadStyle.Expanded => "expanded",
                CreditNoteIssuedWebhookEventPayloadStyle.Standard => "standard",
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
[JsonConverter(typeof(CreditNoteIssuedWebhookEventTypeConverter))]
public enum CreditNoteIssuedWebhookEventType
{
    CreditNoteIssued,
}

sealed class CreditNoteIssuedWebhookEventTypeConverter
    : JsonConverter<CreditNoteIssuedWebhookEventType>
{
    public override CreditNoteIssuedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "credit_note.issued" => CreditNoteIssuedWebhookEventType.CreditNoteIssued,
            _ => (CreditNoteIssuedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CreditNoteIssuedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CreditNoteIssuedWebhookEventType.CreditNoteIssued => "credit_note.issued",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
