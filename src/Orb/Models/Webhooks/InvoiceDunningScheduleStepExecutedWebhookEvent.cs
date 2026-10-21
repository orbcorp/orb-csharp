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
/// Issued when a dunning schedule step is executed.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceDunningScheduleStepExecutedWebhookEvent,
        InvoiceDunningScheduleStepExecutedWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceDunningScheduleStepExecutedWebhookEvent : JsonModel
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
        InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceDunningScheduleStepExecutedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceDunningScheduleStepExecutedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceDunningScheduleStepExecutedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceDunningScheduleStepExecutedWebhookEventType>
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

    public InvoiceDunningScheduleStepExecutedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDunningScheduleStepExecutedWebhookEvent(
        InvoiceDunningScheduleStepExecutedWebhookEvent invoiceDunningScheduleStepExecutedWebhookEvent
    )
        : base(invoiceDunningScheduleStepExecutedWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceDunningScheduleStepExecutedWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDunningScheduleStepExecutedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDunningScheduleStepExecutedWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceDunningScheduleStepExecutedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDunningScheduleStepExecutedWebhookEventFromRaw
    : IFromRawJson<InvoiceDunningScheduleStepExecutedWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceDunningScheduleStepExecutedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDunningScheduleStepExecutedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyleConverter))]
public enum InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyle>
{
    public override InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyle.Standard,
            _ => (InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceDunningScheduleStepExecutedWebhookEventPayloadStyle.Standard => "standard",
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
        InvoiceDunningScheduleStepExecutedWebhookEventProperties,
        InvoiceDunningScheduleStepExecutedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceDunningScheduleStepExecutedWebhookEventProperties : JsonModel
{
    public required InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep DunningStep
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep>(
                "dunning_step"
            );
        }
        init { this._rawData.Set("dunning_step", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.DunningStep.Validate();
    }

    public InvoiceDunningScheduleStepExecutedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDunningScheduleStepExecutedWebhookEventProperties(
        InvoiceDunningScheduleStepExecutedWebhookEventProperties invoiceDunningScheduleStepExecutedWebhookEventProperties
    )
        : base(invoiceDunningScheduleStepExecutedWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceDunningScheduleStepExecutedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDunningScheduleStepExecutedWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDunningScheduleStepExecutedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceDunningScheduleStepExecutedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public InvoiceDunningScheduleStepExecutedWebhookEventProperties(
        InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep dunningStep
    )
        : this()
    {
        this.DunningStep = dunningStep;
    }
}

class InvoiceDunningScheduleStepExecutedWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceDunningScheduleStepExecutedWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceDunningScheduleStepExecutedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceDunningScheduleStepExecutedWebhookEventProperties.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep,
        InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStepFromRaw
    >)
)]
public sealed record class InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep
    : JsonModel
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

    public InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep(
        InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep invoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep
    )
        : base(invoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep) { }
#pragma warning restore CS8618

    public InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStepFromRaw.FromRawUnchecked"/>
    public static InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStepFromRaw
    : IFromRawJson<InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep>
{
    /// <inheritdoc/>
    public InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        InvoiceDunningScheduleStepExecutedWebhookEventPropertiesDunningStep.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceDunningScheduleStepExecutedWebhookEventTypeConverter))]
public enum InvoiceDunningScheduleStepExecutedWebhookEventType
{
    InvoiceDunningScheduleStepExecuted,
}

sealed class InvoiceDunningScheduleStepExecutedWebhookEventTypeConverter
    : JsonConverter<InvoiceDunningScheduleStepExecutedWebhookEventType>
{
    public override InvoiceDunningScheduleStepExecutedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.dunning_schedule_step_executed" =>
                InvoiceDunningScheduleStepExecutedWebhookEventType.InvoiceDunningScheduleStepExecuted,
            _ => (InvoiceDunningScheduleStepExecutedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceDunningScheduleStepExecutedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceDunningScheduleStepExecutedWebhookEventType.InvoiceDunningScheduleStepExecuted =>
                    "invoice.dunning_schedule_step_executed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
