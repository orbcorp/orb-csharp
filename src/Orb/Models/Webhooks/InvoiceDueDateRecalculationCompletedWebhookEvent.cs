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
/// Issued when an invoice due date recalculation is completed.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceDueDateRecalculationCompletedWebhookEvent,
        InvoiceDueDateRecalculationCompletedWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceDueDateRecalculationCompletedWebhookEvent : JsonModel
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

    public required InvoiceDueDateRecalculationCompletedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceDueDateRecalculationCompletedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceDueDateRecalculationCompletedWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.Properties.Validate();
        this.Type.Validate();
    }

    public InvoiceDueDateRecalculationCompletedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDueDateRecalculationCompletedWebhookEvent(
        InvoiceDueDateRecalculationCompletedWebhookEvent invoiceDueDateRecalculationCompletedWebhookEvent
    )
        : base(invoiceDueDateRecalculationCompletedWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceDueDateRecalculationCompletedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDueDateRecalculationCompletedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDueDateRecalculationCompletedWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceDueDateRecalculationCompletedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDueDateRecalculationCompletedWebhookEventFromRaw
    : IFromRawJson<InvoiceDueDateRecalculationCompletedWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceDueDateRecalculationCompletedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDueDateRecalculationCompletedWebhookEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceDueDateRecalculationCompletedWebhookEventProperties,
        InvoiceDueDateRecalculationCompletedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceDueDateRecalculationCompletedWebhookEventProperties : JsonModel
{
    public required System::DateTimeOffset CompletedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("completed_at");
        }
        init { this._rawData.Set("completed_at", value); }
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
        _ = this.CompletedAt;
        _ = this.StartedAt;
    }

    public InvoiceDueDateRecalculationCompletedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDueDateRecalculationCompletedWebhookEventProperties(
        InvoiceDueDateRecalculationCompletedWebhookEventProperties invoiceDueDateRecalculationCompletedWebhookEventProperties
    )
        : base(invoiceDueDateRecalculationCompletedWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceDueDateRecalculationCompletedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDueDateRecalculationCompletedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDueDateRecalculationCompletedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceDueDateRecalculationCompletedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDueDateRecalculationCompletedWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceDueDateRecalculationCompletedWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceDueDateRecalculationCompletedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDueDateRecalculationCompletedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceDueDateRecalculationCompletedWebhookEventTypeConverter))]
public enum InvoiceDueDateRecalculationCompletedWebhookEventType
{
    InvoiceDueDateRecalculationCompleted,
}

sealed class InvoiceDueDateRecalculationCompletedWebhookEventTypeConverter
    : JsonConverter<InvoiceDueDateRecalculationCompletedWebhookEventType>
{
    public override InvoiceDueDateRecalculationCompletedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice_due_date_recalculation.completed" =>
                InvoiceDueDateRecalculationCompletedWebhookEventType.InvoiceDueDateRecalculationCompleted,
            _ => (InvoiceDueDateRecalculationCompletedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceDueDateRecalculationCompletedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceDueDateRecalculationCompletedWebhookEventType.InvoiceDueDateRecalculationCompleted =>
                    "invoice_due_date_recalculation.completed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
