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
/// Issued when a new plan version is created.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        PlanVersionCreatedWebhookEvent,
        PlanVersionCreatedWebhookEventFromRaw
    >)
)]
public sealed record class PlanVersionCreatedWebhookEvent : JsonModel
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
    public required ApiEnum<string, PlanVersionCreatedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PlanVersionCreatedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required PlanVersionCreatedWebhookEventPlan Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PlanVersionCreatedWebhookEventPlan>("plan");
        }
        init { this._rawData.Set("plan", value); }
    }

    public required PlanVersionCreatedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PlanVersionCreatedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, PlanVersionCreatedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PlanVersionCreatedWebhookEventType>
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

    public PlanVersionCreatedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PlanVersionCreatedWebhookEvent(
        PlanVersionCreatedWebhookEvent planVersionCreatedWebhookEvent
    )
        : base(planVersionCreatedWebhookEvent) { }
#pragma warning restore CS8618

    public PlanVersionCreatedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PlanVersionCreatedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PlanVersionCreatedWebhookEventFromRaw.FromRawUnchecked"/>
    public static PlanVersionCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PlanVersionCreatedWebhookEventFromRaw : IFromRawJson<PlanVersionCreatedWebhookEvent>
{
    /// <inheritdoc/>
    public PlanVersionCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PlanVersionCreatedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(PlanVersionCreatedWebhookEventPayloadStyleConverter))]
public enum PlanVersionCreatedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class PlanVersionCreatedWebhookEventPayloadStyleConverter
    : JsonConverter<PlanVersionCreatedWebhookEventPayloadStyle>
{
    public override PlanVersionCreatedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => PlanVersionCreatedWebhookEventPayloadStyle.Expanded,
            "standard" => PlanVersionCreatedWebhookEventPayloadStyle.Standard,
            _ => (PlanVersionCreatedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PlanVersionCreatedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PlanVersionCreatedWebhookEventPayloadStyle.Expanded => "expanded",
                PlanVersionCreatedWebhookEventPayloadStyle.Standard => "standard",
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
        PlanVersionCreatedWebhookEventPlan,
        PlanVersionCreatedWebhookEventPlanFromRaw
    >)
)]
public sealed record class PlanVersionCreatedWebhookEventPlan : JsonModel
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

    public PlanVersionCreatedWebhookEventPlan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PlanVersionCreatedWebhookEventPlan(
        PlanVersionCreatedWebhookEventPlan planVersionCreatedWebhookEventPlan
    )
        : base(planVersionCreatedWebhookEventPlan) { }
#pragma warning restore CS8618

    public PlanVersionCreatedWebhookEventPlan(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PlanVersionCreatedWebhookEventPlan(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PlanVersionCreatedWebhookEventPlanFromRaw.FromRawUnchecked"/>
    public static PlanVersionCreatedWebhookEventPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PlanVersionCreatedWebhookEventPlanFromRaw : IFromRawJson<PlanVersionCreatedWebhookEventPlan>
{
    /// <inheritdoc/>
    public PlanVersionCreatedWebhookEventPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PlanVersionCreatedWebhookEventPlan.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        PlanVersionCreatedWebhookEventProperties,
        PlanVersionCreatedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class PlanVersionCreatedWebhookEventProperties : JsonModel
{
    public required string? PlanVersionDescription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("plan_version_description");
        }
        init { this._rawData.Set("plan_version_description", value); }
    }

    public required long PlanVersionNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("plan_version_number");
        }
        init { this._rawData.Set("plan_version_number", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.PlanVersionDescription;
        _ = this.PlanVersionNumber;
    }

    public PlanVersionCreatedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PlanVersionCreatedWebhookEventProperties(
        PlanVersionCreatedWebhookEventProperties planVersionCreatedWebhookEventProperties
    )
        : base(planVersionCreatedWebhookEventProperties) { }
#pragma warning restore CS8618

    public PlanVersionCreatedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PlanVersionCreatedWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PlanVersionCreatedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static PlanVersionCreatedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PlanVersionCreatedWebhookEventPropertiesFromRaw
    : IFromRawJson<PlanVersionCreatedWebhookEventProperties>
{
    /// <inheritdoc/>
    public PlanVersionCreatedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PlanVersionCreatedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(PlanVersionCreatedWebhookEventTypeConverter))]
public enum PlanVersionCreatedWebhookEventType
{
    PlanVersionCreated,
}

sealed class PlanVersionCreatedWebhookEventTypeConverter
    : JsonConverter<PlanVersionCreatedWebhookEventType>
{
    public override PlanVersionCreatedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "plan.version_created" => PlanVersionCreatedWebhookEventType.PlanVersionCreated,
            _ => (PlanVersionCreatedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PlanVersionCreatedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PlanVersionCreatedWebhookEventType.PlanVersionCreated => "plan.version_created",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
