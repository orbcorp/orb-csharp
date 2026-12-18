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
/// Issued when a dunning schedule is created for an invoice.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceDunningScheduleCreatedWebhookEvent,
        InvoiceDunningScheduleCreatedWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceDunningScheduleCreatedWebhookEvent : JsonModel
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
        InvoiceDunningScheduleCreatedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceDunningScheduleCreatedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceDunningScheduleCreatedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceDunningScheduleCreatedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceDunningScheduleCreatedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceDunningScheduleCreatedWebhookEventType>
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

    public InvoiceDunningScheduleCreatedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDunningScheduleCreatedWebhookEvent(
        InvoiceDunningScheduleCreatedWebhookEvent invoiceDunningScheduleCreatedWebhookEvent
    )
        : base(invoiceDunningScheduleCreatedWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceDunningScheduleCreatedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDunningScheduleCreatedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDunningScheduleCreatedWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceDunningScheduleCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDunningScheduleCreatedWebhookEventFromRaw
    : IFromRawJson<InvoiceDunningScheduleCreatedWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceDunningScheduleCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDunningScheduleCreatedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoiceDunningScheduleCreatedWebhookEventPayloadStyleConverter))]
public enum InvoiceDunningScheduleCreatedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceDunningScheduleCreatedWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceDunningScheduleCreatedWebhookEventPayloadStyle>
{
    public override InvoiceDunningScheduleCreatedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceDunningScheduleCreatedWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceDunningScheduleCreatedWebhookEventPayloadStyle.Standard,
            _ => (InvoiceDunningScheduleCreatedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceDunningScheduleCreatedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceDunningScheduleCreatedWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceDunningScheduleCreatedWebhookEventPayloadStyle.Standard => "standard",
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
        InvoiceDunningScheduleCreatedWebhookEventProperties,
        InvoiceDunningScheduleCreatedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceDunningScheduleCreatedWebhookEventProperties : JsonModel
{
    public required DunningSchedule DunningSchedule
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<DunningSchedule>("dunning_schedule");
        }
        init { this._rawData.Set("dunning_schedule", value); }
    }

    public required IReadOnlyList<DunningStep> DunningSteps
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<DunningStep>>("dunning_steps");
        }
        init
        {
            this._rawData.Set<ImmutableArray<DunningStep>>(
                "dunning_steps",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required string Source
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("source");
        }
        init { this._rawData.Set("source", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.DunningSchedule.Validate();
        foreach (var item in this.DunningSteps)
        {
            item.Validate();
        }
        _ = this.Source;
    }

    public InvoiceDunningScheduleCreatedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDunningScheduleCreatedWebhookEventProperties(
        InvoiceDunningScheduleCreatedWebhookEventProperties invoiceDunningScheduleCreatedWebhookEventProperties
    )
        : base(invoiceDunningScheduleCreatedWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceDunningScheduleCreatedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDunningScheduleCreatedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDunningScheduleCreatedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceDunningScheduleCreatedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDunningScheduleCreatedWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceDunningScheduleCreatedWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceDunningScheduleCreatedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDunningScheduleCreatedWebhookEventProperties.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<DunningSchedule, DunningScheduleFromRaw>))]
public sealed record class DunningSchedule : JsonModel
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

    public DunningSchedule() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DunningSchedule(DunningSchedule dunningSchedule)
        : base(dunningSchedule) { }
#pragma warning restore CS8618

    public DunningSchedule(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DunningSchedule(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DunningScheduleFromRaw.FromRawUnchecked"/>
    public static DunningSchedule FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DunningScheduleFromRaw : IFromRawJson<DunningSchedule>
{
    /// <inheritdoc/>
    public DunningSchedule FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DunningSchedule.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<DunningStep, DunningStepFromRaw>))]
public sealed record class DunningStep : JsonModel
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

    public DunningStep() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DunningStep(DunningStep dunningStep)
        : base(dunningStep) { }
#pragma warning restore CS8618

    public DunningStep(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DunningStep(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DunningStepFromRaw.FromRawUnchecked"/>
    public static DunningStep FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DunningStepFromRaw : IFromRawJson<DunningStep>
{
    /// <inheritdoc/>
    public DunningStep FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DunningStep.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceDunningScheduleCreatedWebhookEventTypeConverter))]
public enum InvoiceDunningScheduleCreatedWebhookEventType
{
    InvoiceDunningScheduleCreated,
}

sealed class InvoiceDunningScheduleCreatedWebhookEventTypeConverter
    : JsonConverter<InvoiceDunningScheduleCreatedWebhookEventType>
{
    public override InvoiceDunningScheduleCreatedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.dunning_schedule_created" =>
                InvoiceDunningScheduleCreatedWebhookEventType.InvoiceDunningScheduleCreated,
            _ => (InvoiceDunningScheduleCreatedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceDunningScheduleCreatedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceDunningScheduleCreatedWebhookEventType.InvoiceDunningScheduleCreated =>
                    "invoice.dunning_schedule_created",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
