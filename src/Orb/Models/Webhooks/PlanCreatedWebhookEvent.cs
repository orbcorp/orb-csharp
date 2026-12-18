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
/// Issued when a plan is created, or when a draft plan is published.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<PlanCreatedWebhookEvent, PlanCreatedWebhookEventFromRaw>))]
public sealed record class PlanCreatedWebhookEvent : JsonModel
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
    public required ApiEnum<string, PlanCreatedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PlanCreatedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required PlanCreatedWebhookEventPlan Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PlanCreatedWebhookEventPlan>("plan");
        }
        init { this._rawData.Set("plan", value); }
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
    public required ApiEnum<string, PlanCreatedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, PlanCreatedWebhookEventType>>(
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
        this.PayloadStyle.Validate();
        this.Plan.Validate();
        _ = this.Properties;
        this.Type.Validate();
    }

    public PlanCreatedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PlanCreatedWebhookEvent(PlanCreatedWebhookEvent planCreatedWebhookEvent)
        : base(planCreatedWebhookEvent) { }
#pragma warning restore CS8618

    public PlanCreatedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PlanCreatedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PlanCreatedWebhookEventFromRaw.FromRawUnchecked"/>
    public static PlanCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PlanCreatedWebhookEventFromRaw : IFromRawJson<PlanCreatedWebhookEvent>
{
    /// <inheritdoc/>
    public PlanCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PlanCreatedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(PlanCreatedWebhookEventPayloadStyleConverter))]
public enum PlanCreatedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class PlanCreatedWebhookEventPayloadStyleConverter
    : JsonConverter<PlanCreatedWebhookEventPayloadStyle>
{
    public override PlanCreatedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => PlanCreatedWebhookEventPayloadStyle.Expanded,
            "standard" => PlanCreatedWebhookEventPayloadStyle.Standard,
            _ => (PlanCreatedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PlanCreatedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PlanCreatedWebhookEventPayloadStyle.Expanded => "expanded",
                PlanCreatedWebhookEventPayloadStyle.Standard => "standard",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<PlanCreatedWebhookEventPlan, PlanCreatedWebhookEventPlanFromRaw>)
)]
public sealed record class PlanCreatedWebhookEventPlan : JsonModel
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

    public PlanCreatedWebhookEventPlan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PlanCreatedWebhookEventPlan(PlanCreatedWebhookEventPlan planCreatedWebhookEventPlan)
        : base(planCreatedWebhookEventPlan) { }
#pragma warning restore CS8618

    public PlanCreatedWebhookEventPlan(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PlanCreatedWebhookEventPlan(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PlanCreatedWebhookEventPlanFromRaw.FromRawUnchecked"/>
    public static PlanCreatedWebhookEventPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PlanCreatedWebhookEventPlanFromRaw : IFromRawJson<PlanCreatedWebhookEventPlan>
{
    /// <inheritdoc/>
    public PlanCreatedWebhookEventPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PlanCreatedWebhookEventPlan.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(PlanCreatedWebhookEventTypeConverter))]
public enum PlanCreatedWebhookEventType
{
    PlanCreated,
}

sealed class PlanCreatedWebhookEventTypeConverter : JsonConverter<PlanCreatedWebhookEventType>
{
    public override PlanCreatedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "plan.created" => PlanCreatedWebhookEventType.PlanCreated,
            _ => (PlanCreatedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PlanCreatedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PlanCreatedWebhookEventType.PlanCreated => "plan.created",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
