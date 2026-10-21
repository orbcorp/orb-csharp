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
/// Issued when a dunning schedule is reset.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceDunningScheduleResetWebhookEvent,
        InvoiceDunningScheduleResetWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceDunningScheduleResetWebhookEvent : JsonModel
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
        InvoiceDunningScheduleResetWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceDunningScheduleResetWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceDunningScheduleResetWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceDunningScheduleResetWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceDunningScheduleResetWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceDunningScheduleResetWebhookEventType>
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

    public InvoiceDunningScheduleResetWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDunningScheduleResetWebhookEvent(
        InvoiceDunningScheduleResetWebhookEvent invoiceDunningScheduleResetWebhookEvent
    )
        : base(invoiceDunningScheduleResetWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceDunningScheduleResetWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDunningScheduleResetWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDunningScheduleResetWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceDunningScheduleResetWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDunningScheduleResetWebhookEventFromRaw
    : IFromRawJson<InvoiceDunningScheduleResetWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceDunningScheduleResetWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDunningScheduleResetWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoiceDunningScheduleResetWebhookEventPayloadStyleConverter))]
public enum InvoiceDunningScheduleResetWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceDunningScheduleResetWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceDunningScheduleResetWebhookEventPayloadStyle>
{
    public override InvoiceDunningScheduleResetWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceDunningScheduleResetWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceDunningScheduleResetWebhookEventPayloadStyle.Standard,
            _ => (InvoiceDunningScheduleResetWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceDunningScheduleResetWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceDunningScheduleResetWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceDunningScheduleResetWebhookEventPayloadStyle.Standard => "standard",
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
        InvoiceDunningScheduleResetWebhookEventProperties,
        InvoiceDunningScheduleResetWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceDunningScheduleResetWebhookEventProperties : JsonModel
{
    /// <summary>
    /// The schedule shape `DunningScheduleV2.external_serialization()` produces,
    /// which is narrower than the schedule's api resource.
    /// </summary>
    public required InvoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule DunningSchedule
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule>(
                "dunning_schedule"
            );
        }
        init { this._rawData.Set("dunning_schedule", value); }
    }

    /// <summary>
    /// The schedule shape `DunningScheduleV2.external_serialization()` produces,
    /// which is narrower than the schedule's api resource.
    /// </summary>
    public required PreviousSchedule PreviousSchedule
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PreviousSchedule>("previous_schedule");
        }
        init { this._rawData.Set("previous_schedule", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.DunningSchedule.Validate();
        this.PreviousSchedule.Validate();
    }

    public InvoiceDunningScheduleResetWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDunningScheduleResetWebhookEventProperties(
        InvoiceDunningScheduleResetWebhookEventProperties invoiceDunningScheduleResetWebhookEventProperties
    )
        : base(invoiceDunningScheduleResetWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceDunningScheduleResetWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDunningScheduleResetWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDunningScheduleResetWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceDunningScheduleResetWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDunningScheduleResetWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceDunningScheduleResetWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceDunningScheduleResetWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDunningScheduleResetWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The schedule shape `DunningScheduleV2.external_serialization()` produces, which
/// is narrower than the schedule's api resource.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule,
        InvoiceDunningScheduleResetWebhookEventPropertiesDunningScheduleFromRaw
    >)
)]
public sealed record class InvoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule
    : JsonModel
{
    public required System::DateTimeOffset? CompletionTime
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("completion_time");
        }
        init { this._rawData.Set("completion_time", value); }
    }

    public required System::DateTimeOffset? CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    public required string InvoiceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("invoice_id");
        }
        init { this._rawData.Set("invoice_id", value); }
    }

    public required System::DateTimeOffset? ModifiedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("modified_at");
        }
        init { this._rawData.Set("modified_at", value); }
    }

    public required System::DateTimeOffset? StartTime
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("start_time");
        }
        init { this._rawData.Set("start_time", value); }
    }

    public required string? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CompletionTime;
        _ = this.CreatedAt;
        _ = this.InvoiceID;
        _ = this.ModifiedAt;
        _ = this.StartTime;
        _ = this.Status;
    }

    public InvoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule(
        InvoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule invoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule
    )
        : base(invoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule) { }
#pragma warning restore CS8618

    public InvoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDunningScheduleResetWebhookEventPropertiesDunningScheduleFromRaw.FromRawUnchecked"/>
    public static InvoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDunningScheduleResetWebhookEventPropertiesDunningScheduleFromRaw
    : IFromRawJson<InvoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule>
{
    /// <inheritdoc/>
    public InvoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDunningScheduleResetWebhookEventPropertiesDunningSchedule.FromRawUnchecked(rawData);
}

/// <summary>
/// The schedule shape `DunningScheduleV2.external_serialization()` produces, which
/// is narrower than the schedule's api resource.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<PreviousSchedule, PreviousScheduleFromRaw>))]
public sealed record class PreviousSchedule : JsonModel
{
    public required System::DateTimeOffset? CompletionTime
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("completion_time");
        }
        init { this._rawData.Set("completion_time", value); }
    }

    public required System::DateTimeOffset? CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    public required string InvoiceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("invoice_id");
        }
        init { this._rawData.Set("invoice_id", value); }
    }

    public required System::DateTimeOffset? ModifiedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("modified_at");
        }
        init { this._rawData.Set("modified_at", value); }
    }

    public required System::DateTimeOffset? StartTime
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("start_time");
        }
        init { this._rawData.Set("start_time", value); }
    }

    public required string? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CompletionTime;
        _ = this.CreatedAt;
        _ = this.InvoiceID;
        _ = this.ModifiedAt;
        _ = this.StartTime;
        _ = this.Status;
    }

    public PreviousSchedule() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PreviousSchedule(PreviousSchedule previousSchedule)
        : base(previousSchedule) { }
#pragma warning restore CS8618

    public PreviousSchedule(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PreviousSchedule(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PreviousScheduleFromRaw.FromRawUnchecked"/>
    public static PreviousSchedule FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PreviousScheduleFromRaw : IFromRawJson<PreviousSchedule>
{
    /// <inheritdoc/>
    public PreviousSchedule FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PreviousSchedule.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceDunningScheduleResetWebhookEventTypeConverter))]
public enum InvoiceDunningScheduleResetWebhookEventType
{
    InvoiceDunningScheduleReset,
}

sealed class InvoiceDunningScheduleResetWebhookEventTypeConverter
    : JsonConverter<InvoiceDunningScheduleResetWebhookEventType>
{
    public override InvoiceDunningScheduleResetWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.dunning_schedule_reset" =>
                InvoiceDunningScheduleResetWebhookEventType.InvoiceDunningScheduleReset,
            _ => (InvoiceDunningScheduleResetWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceDunningScheduleResetWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceDunningScheduleResetWebhookEventType.InvoiceDunningScheduleReset =>
                    "invoice.dunning_schedule_reset",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
