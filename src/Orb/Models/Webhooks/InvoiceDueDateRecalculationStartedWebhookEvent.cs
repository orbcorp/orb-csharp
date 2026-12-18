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
/// Issued when an invoice due date recalculation is started.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceDueDateRecalculationStartedWebhookEvent,
        InvoiceDueDateRecalculationStartedWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceDueDateRecalculationStartedWebhookEvent : JsonModel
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
        InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceDueDateRecalculationStartedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceDueDateRecalculationStartedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceDueDateRecalculationStartedWebhookEventType>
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

    public InvoiceDueDateRecalculationStartedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDueDateRecalculationStartedWebhookEvent(
        InvoiceDueDateRecalculationStartedWebhookEvent invoiceDueDateRecalculationStartedWebhookEvent
    )
        : base(invoiceDueDateRecalculationStartedWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceDueDateRecalculationStartedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDueDateRecalculationStartedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDueDateRecalculationStartedWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceDueDateRecalculationStartedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDueDateRecalculationStartedWebhookEventFromRaw
    : IFromRawJson<InvoiceDueDateRecalculationStartedWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceDueDateRecalculationStartedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDueDateRecalculationStartedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoiceDueDateRecalculationStartedWebhookEventPayloadStyleConverter))]
public enum InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceDueDateRecalculationStartedWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle>
{
    public override InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Standard,
            _ => (InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceDueDateRecalculationStartedWebhookEventPayloadStyle.Standard => "standard",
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
        InvoiceDueDateRecalculationStartedWebhookEventProperties,
        InvoiceDueDateRecalculationStartedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceDueDateRecalculationStartedWebhookEventProperties : JsonModel
{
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
        _ = this.StartedAt;
    }

    public InvoiceDueDateRecalculationStartedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDueDateRecalculationStartedWebhookEventProperties(
        InvoiceDueDateRecalculationStartedWebhookEventProperties invoiceDueDateRecalculationStartedWebhookEventProperties
    )
        : base(invoiceDueDateRecalculationStartedWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceDueDateRecalculationStartedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDueDateRecalculationStartedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDueDateRecalculationStartedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceDueDateRecalculationStartedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public InvoiceDueDateRecalculationStartedWebhookEventProperties(
        System::DateTimeOffset startedAt
    )
        : this()
    {
        this.StartedAt = startedAt;
    }
}

class InvoiceDueDateRecalculationStartedWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceDueDateRecalculationStartedWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceDueDateRecalculationStartedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDueDateRecalculationStartedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceDueDateRecalculationStartedWebhookEventTypeConverter))]
public enum InvoiceDueDateRecalculationStartedWebhookEventType
{
    InvoiceDueDateRecalculationStarted,
}

sealed class InvoiceDueDateRecalculationStartedWebhookEventTypeConverter
    : JsonConverter<InvoiceDueDateRecalculationStartedWebhookEventType>
{
    public override InvoiceDueDateRecalculationStartedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice_due_date_recalculation.started" =>
                InvoiceDueDateRecalculationStartedWebhookEventType.InvoiceDueDateRecalculationStarted,
            _ => (InvoiceDueDateRecalculationStartedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceDueDateRecalculationStartedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceDueDateRecalculationStartedWebhookEventType.InvoiceDueDateRecalculationStarted =>
                    "invoice_due_date_recalculation.started",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
