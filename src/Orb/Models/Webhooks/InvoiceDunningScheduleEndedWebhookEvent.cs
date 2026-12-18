using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Models = Orb.Models;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a dunning schedule ends.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceDunningScheduleEndedWebhookEvent,
        InvoiceDunningScheduleEndedWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceDunningScheduleEndedWebhookEvent : JsonModel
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
        InvoiceDunningScheduleEndedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceDunningScheduleEndedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceDunningScheduleEndedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceDunningScheduleEndedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceDunningScheduleEndedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceDunningScheduleEndedWebhookEventType>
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

    public InvoiceDunningScheduleEndedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDunningScheduleEndedWebhookEvent(
        InvoiceDunningScheduleEndedWebhookEvent invoiceDunningScheduleEndedWebhookEvent
    )
        : base(invoiceDunningScheduleEndedWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceDunningScheduleEndedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDunningScheduleEndedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDunningScheduleEndedWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceDunningScheduleEndedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDunningScheduleEndedWebhookEventFromRaw
    : IFromRawJson<InvoiceDunningScheduleEndedWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceDunningScheduleEndedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDunningScheduleEndedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoiceDunningScheduleEndedWebhookEventPayloadStyleConverter))]
public enum InvoiceDunningScheduleEndedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceDunningScheduleEndedWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceDunningScheduleEndedWebhookEventPayloadStyle>
{
    public override InvoiceDunningScheduleEndedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceDunningScheduleEndedWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceDunningScheduleEndedWebhookEventPayloadStyle.Standard,
            _ => (InvoiceDunningScheduleEndedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceDunningScheduleEndedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceDunningScheduleEndedWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceDunningScheduleEndedWebhookEventPayloadStyle.Standard => "standard",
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
        InvoiceDunningScheduleEndedWebhookEventProperties,
        InvoiceDunningScheduleEndedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceDunningScheduleEndedWebhookEventProperties : JsonModel
{
    public required InvoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule DunningSchedule
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule>(
                "dunning_schedule"
            );
        }
        init { this._rawData.Set("dunning_schedule", value); }
    }

    public required IReadOnlyList<InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep> DunningSteps
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep>
            >("dunning_steps");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep>
            >("dunning_steps", ImmutableArray.ToImmutableArray(value));
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.DunningSchedule.Validate();
        foreach (var item in this.DunningSteps)
        {
            item.Validate();
        }
    }

    public InvoiceDunningScheduleEndedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDunningScheduleEndedWebhookEventProperties(
        InvoiceDunningScheduleEndedWebhookEventProperties invoiceDunningScheduleEndedWebhookEventProperties
    )
        : base(invoiceDunningScheduleEndedWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceDunningScheduleEndedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDunningScheduleEndedWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDunningScheduleEndedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceDunningScheduleEndedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDunningScheduleEndedWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceDunningScheduleEndedWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceDunningScheduleEndedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDunningScheduleEndedWebhookEventProperties.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule,
        InvoiceDunningScheduleEndedWebhookEventPropertiesDunningScheduleFromRaw
    >)
)]
public sealed record class InvoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule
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

    public required string Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("status");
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

    public InvoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule(
        InvoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule invoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule
    )
        : base(invoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule) { }
#pragma warning restore CS8618

    public InvoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDunningScheduleEndedWebhookEventPropertiesDunningScheduleFromRaw.FromRawUnchecked"/>
    public static InvoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDunningScheduleEndedWebhookEventPropertiesDunningScheduleFromRaw
    : IFromRawJson<InvoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule>
{
    /// <inheritdoc/>
    public InvoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDunningScheduleEndedWebhookEventPropertiesDunningSchedule.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep,
        InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStepFromRaw
    >)
)]
public sealed record class InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep : JsonModel
{
    public required IReadOnlyList<string> Actions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("actions");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "actions",
                ImmutableArray.ToImmutableArray(value)
            );
        }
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

    public required System::DateTimeOffset? ExecutionTime
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("execution_time");
        }
        init { this._rawData.Set("execution_time", value); }
    }

    public required System::DateTimeOffset? ManuallyTriggeredAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("manually_triggered_at");
        }
        init { this._rawData.Set("manually_triggered_at", value); }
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

    public required string Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public required long? StepNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("step_number");
        }
        init { this._rawData.Set("step_number", value); }
    }

    public required System::DateTimeOffset? Timestamp
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("timestamp");
        }
        init { this._rawData.Set("timestamp", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Actions;
        _ = this.CreatedAt;
        _ = this.ExecutionTime;
        _ = this.ManuallyTriggeredAt;
        _ = this.ModifiedAt;
        _ = this.Status;
        _ = this.StepNumber;
        _ = this.Timestamp;
    }

    public InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep(
        InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep invoiceDunningScheduleEndedWebhookEventPropertiesDunningStep
    )
        : base(invoiceDunningScheduleEndedWebhookEventPropertiesDunningStep) { }
#pragma warning restore CS8618

    public InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStepFromRaw.FromRawUnchecked"/>
    public static InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStepFromRaw
    : IFromRawJson<InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep>
{
    /// <inheritdoc/>
    public InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDunningScheduleEndedWebhookEventPropertiesDunningStep.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceDunningScheduleEndedWebhookEventTypeConverter))]
public enum InvoiceDunningScheduleEndedWebhookEventType
{
    InvoiceDunningScheduleEnded,
}

sealed class InvoiceDunningScheduleEndedWebhookEventTypeConverter
    : JsonConverter<InvoiceDunningScheduleEndedWebhookEventType>
{
    public override InvoiceDunningScheduleEndedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.dunning_schedule_ended" =>
                InvoiceDunningScheduleEndedWebhookEventType.InvoiceDunningScheduleEnded,
            _ => (InvoiceDunningScheduleEndedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceDunningScheduleEndedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceDunningScheduleEndedWebhookEventType.InvoiceDunningScheduleEnded =>
                    "invoice.dunning_schedule_ended",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
