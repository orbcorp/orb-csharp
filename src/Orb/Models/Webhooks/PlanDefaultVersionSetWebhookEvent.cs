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
/// Issued when a plan's default version is set.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        PlanDefaultVersionSetWebhookEvent,
        PlanDefaultVersionSetWebhookEventFromRaw
    >)
)]
public sealed record class PlanDefaultVersionSetWebhookEvent : JsonModel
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
    public required ApiEnum<string, PlanDefaultVersionSetWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PlanDefaultVersionSetWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required PlanDefaultVersionSetWebhookEventPlan Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PlanDefaultVersionSetWebhookEventPlan>("plan");
        }
        init { this._rawData.Set("plan", value); }
    }

    public required PlanDefaultVersionSetWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PlanDefaultVersionSetWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, PlanDefaultVersionSetWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PlanDefaultVersionSetWebhookEventType>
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
        this.Plan.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public PlanDefaultVersionSetWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PlanDefaultVersionSetWebhookEvent(
        PlanDefaultVersionSetWebhookEvent planDefaultVersionSetWebhookEvent
    )
        : base(planDefaultVersionSetWebhookEvent) { }
#pragma warning restore CS8618

    public PlanDefaultVersionSetWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PlanDefaultVersionSetWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PlanDefaultVersionSetWebhookEventFromRaw.FromRawUnchecked"/>
    public static PlanDefaultVersionSetWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PlanDefaultVersionSetWebhookEventFromRaw : IFromRawJson<PlanDefaultVersionSetWebhookEvent>
{
    /// <inheritdoc/>
    public PlanDefaultVersionSetWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PlanDefaultVersionSetWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(PlanDefaultVersionSetWebhookEventPayloadStyleConverter))]
public enum PlanDefaultVersionSetWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class PlanDefaultVersionSetWebhookEventPayloadStyleConverter
    : JsonConverter<PlanDefaultVersionSetWebhookEventPayloadStyle>
{
    public override PlanDefaultVersionSetWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => PlanDefaultVersionSetWebhookEventPayloadStyle.Expanded,
            "standard" => PlanDefaultVersionSetWebhookEventPayloadStyle.Standard,
            _ => (PlanDefaultVersionSetWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PlanDefaultVersionSetWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PlanDefaultVersionSetWebhookEventPayloadStyle.Expanded => "expanded",
                PlanDefaultVersionSetWebhookEventPayloadStyle.Standard => "standard",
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
        PlanDefaultVersionSetWebhookEventPlan,
        PlanDefaultVersionSetWebhookEventPlanFromRaw
    >)
)]
public sealed record class PlanDefaultVersionSetWebhookEventPlan : JsonModel
{
    public required string? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// An optional user-defined ID for this plan resource, used throughout the system
    /// as an alias for this Plan. Use this field to identify a plan by an existing
    /// identifier in your system.
    /// </summary>
    public required string? ExternalPlanID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("external_plan_id");
        }
        init { this._rawData.Set("external_plan_id", value); }
    }

    public required string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The id of the default billing entity of this plan.
    /// </summary>
    public string? BillingEntityID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("billing_entity_id");
        }
        init { this._rawData.Set("billing_entity_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.ExternalPlanID;
        _ = this.Name;
        _ = this.BillingEntityID;
    }

    public PlanDefaultVersionSetWebhookEventPlan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PlanDefaultVersionSetWebhookEventPlan(
        PlanDefaultVersionSetWebhookEventPlan planDefaultVersionSetWebhookEventPlan
    )
        : base(planDefaultVersionSetWebhookEventPlan) { }
#pragma warning restore CS8618

    public PlanDefaultVersionSetWebhookEventPlan(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PlanDefaultVersionSetWebhookEventPlan(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PlanDefaultVersionSetWebhookEventPlanFromRaw.FromRawUnchecked"/>
    public static PlanDefaultVersionSetWebhookEventPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PlanDefaultVersionSetWebhookEventPlanFromRaw
    : IFromRawJson<PlanDefaultVersionSetWebhookEventPlan>
{
    /// <inheritdoc/>
    public PlanDefaultVersionSetWebhookEventPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PlanDefaultVersionSetWebhookEventPlan.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        PlanDefaultVersionSetWebhookEventProperties,
        PlanDefaultVersionSetWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class PlanDefaultVersionSetWebhookEventProperties : JsonModel
{
    public required long NewDefaultVersionNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("new_default_version_number");
        }
        init { this._rawData.Set("new_default_version_number", value); }
    }

    public required long PreviousDefaultVersionNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("previous_default_version_number");
        }
        init { this._rawData.Set("previous_default_version_number", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.NewDefaultVersionNumber;
        _ = this.PreviousDefaultVersionNumber;
    }

    public PlanDefaultVersionSetWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PlanDefaultVersionSetWebhookEventProperties(
        PlanDefaultVersionSetWebhookEventProperties planDefaultVersionSetWebhookEventProperties
    )
        : base(planDefaultVersionSetWebhookEventProperties) { }
#pragma warning restore CS8618

    public PlanDefaultVersionSetWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PlanDefaultVersionSetWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PlanDefaultVersionSetWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static PlanDefaultVersionSetWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PlanDefaultVersionSetWebhookEventPropertiesFromRaw
    : IFromRawJson<PlanDefaultVersionSetWebhookEventProperties>
{
    /// <inheritdoc/>
    public PlanDefaultVersionSetWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PlanDefaultVersionSetWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(PlanDefaultVersionSetWebhookEventTypeConverter))]
public enum PlanDefaultVersionSetWebhookEventType
{
    PlanDefaultVersionSet,
}

sealed class PlanDefaultVersionSetWebhookEventTypeConverter
    : JsonConverter<PlanDefaultVersionSetWebhookEventType>
{
    public override PlanDefaultVersionSetWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "plan.default_version_set" =>
                PlanDefaultVersionSetWebhookEventType.PlanDefaultVersionSet,
            _ => (PlanDefaultVersionSetWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PlanDefaultVersionSetWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PlanDefaultVersionSetWebhookEventType.PlanDefaultVersionSet =>
                    "plan.default_version_set",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
