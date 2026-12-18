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
/// Issued when an invoice due date recalculation is canceled.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceDueDateRecalculationCanceledWebhookEvent,
        InvoiceDueDateRecalculationCanceledWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceDueDateRecalculationCanceledWebhookEvent : JsonModel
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
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<
        string,
        InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceDueDateRecalculationCanceledWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceDueDateRecalculationCanceledWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceDueDateRecalculationCanceledWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public InvoiceDueDateRecalculationCanceledWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDueDateRecalculationCanceledWebhookEvent(
        InvoiceDueDateRecalculationCanceledWebhookEvent invoiceDueDateRecalculationCanceledWebhookEvent
    )
        : base(invoiceDueDateRecalculationCanceledWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceDueDateRecalculationCanceledWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDueDateRecalculationCanceledWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDueDateRecalculationCanceledWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceDueDateRecalculationCanceledWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDueDateRecalculationCanceledWebhookEventFromRaw
    : IFromRawJson<InvoiceDueDateRecalculationCanceledWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceDueDateRecalculationCanceledWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDueDateRecalculationCanceledWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyleConverter))]
public enum InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle>
{
    public override InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Standard,
            _ => (InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceDueDateRecalculationCanceledWebhookEventPayloadStyle.Standard => "standard",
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
        InvoiceDueDateRecalculationCanceledWebhookEventProperties,
        InvoiceDueDateRecalculationCanceledWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceDueDateRecalculationCanceledWebhookEventProperties : JsonModel
{
    public required System::DateTimeOffset CanceledAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("canceled_at");
        }
        init { this._rawData.Set("canceled_at", value); }
    }

    public required System::DateTimeOffset StartedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("started_at");
        }
        init { this._rawData.Set("started_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CanceledAt;
        _ = this.StartedAt;
    }

    public InvoiceDueDateRecalculationCanceledWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDueDateRecalculationCanceledWebhookEventProperties(
        InvoiceDueDateRecalculationCanceledWebhookEventProperties invoiceDueDateRecalculationCanceledWebhookEventProperties
    )
        : base(invoiceDueDateRecalculationCanceledWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceDueDateRecalculationCanceledWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDueDateRecalculationCanceledWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDueDateRecalculationCanceledWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceDueDateRecalculationCanceledWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDueDateRecalculationCanceledWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceDueDateRecalculationCanceledWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceDueDateRecalculationCanceledWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDueDateRecalculationCanceledWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceDueDateRecalculationCanceledWebhookEventTypeConverter))]
public enum InvoiceDueDateRecalculationCanceledWebhookEventType
{
    InvoiceDueDateRecalculationCanceled,
}

sealed class InvoiceDueDateRecalculationCanceledWebhookEventTypeConverter
    : JsonConverter<InvoiceDueDateRecalculationCanceledWebhookEventType>
{
    public override InvoiceDueDateRecalculationCanceledWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice_due_date_recalculation.canceled" =>
                InvoiceDueDateRecalculationCanceledWebhookEventType.InvoiceDueDateRecalculationCanceled,
            _ => (InvoiceDueDateRecalculationCanceledWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceDueDateRecalculationCanceledWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceDueDateRecalculationCanceledWebhookEventType.InvoiceDueDateRecalculationCanceled =>
                    "invoice_due_date_recalculation.canceled",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
