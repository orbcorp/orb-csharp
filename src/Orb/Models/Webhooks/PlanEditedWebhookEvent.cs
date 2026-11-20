using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Plans = Orb.Models.Plans;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a plan's name, description, external plan ID, metadata or status
/// is edited.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<PlanEditedWebhookEvent, PlanEditedWebhookEventFromRaw>))]
public sealed record class PlanEditedWebhookEvent : JsonModel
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
    public required ApiEnum<string, PlanEditedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PlanEditedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    /// <summary>
    /// The [Plan](/core-concepts#plan-and-price) resource represents a plan that
    /// can be subscribed to by a customer. Plans define the billing behavior of
    /// the subscription. You can see more about how to configure prices in the [Price resource](/reference/price).
    /// </summary>
    public required Plans::Plan Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Plans::Plan>("plan");
        }
        init { this._rawData.Set("plan", value); }
    }

    public required PlanEditedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PlanEditedWebhookEventProperties>("properties");
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, PlanEditedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, PlanEditedWebhookEventType>>(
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
        this.Properties.Validate();
        this.Type.Validate();
    }

    public PlanEditedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PlanEditedWebhookEvent(PlanEditedWebhookEvent planEditedWebhookEvent)
        : base(planEditedWebhookEvent) { }
#pragma warning restore CS8618

    public PlanEditedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PlanEditedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PlanEditedWebhookEventFromRaw.FromRawUnchecked"/>
    public static PlanEditedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PlanEditedWebhookEventFromRaw : IFromRawJson<PlanEditedWebhookEvent>
{
    /// <inheritdoc/>
    public PlanEditedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PlanEditedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(PlanEditedWebhookEventPayloadStyleConverter))]
public enum PlanEditedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class PlanEditedWebhookEventPayloadStyleConverter
    : JsonConverter<PlanEditedWebhookEventPayloadStyle>
{
    public override PlanEditedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => PlanEditedWebhookEventPayloadStyle.Expanded,
            "standard" => PlanEditedWebhookEventPayloadStyle.Standard,
            _ => (PlanEditedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PlanEditedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PlanEditedWebhookEventPayloadStyle.Expanded => "expanded",
                PlanEditedWebhookEventPayloadStyle.Standard => "standard",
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
        PlanEditedWebhookEventProperties,
        PlanEditedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class PlanEditedWebhookEventProperties : JsonModel
{
    /// <summary>
    /// metadata values are non-null on the wire, as on the price event.
    /// </summary>
    public required PlanEditedWebhookEventPropertiesPreviousAttributes PreviousAttributes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PlanEditedWebhookEventPropertiesPreviousAttributes>(
                "previous_attributes"
            );
        }
        init { this._rawData.Set("previous_attributes", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.PreviousAttributes.Validate();
    }

    public PlanEditedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PlanEditedWebhookEventProperties(
        PlanEditedWebhookEventProperties planEditedWebhookEventProperties
    )
        : base(planEditedWebhookEventProperties) { }
#pragma warning restore CS8618

    public PlanEditedWebhookEventProperties(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PlanEditedWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PlanEditedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static PlanEditedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public PlanEditedWebhookEventProperties(
        PlanEditedWebhookEventPropertiesPreviousAttributes previousAttributes
    )
        : this()
    {
        this.PreviousAttributes = previousAttributes;
    }
}

class PlanEditedWebhookEventPropertiesFromRaw : IFromRawJson<PlanEditedWebhookEventProperties>
{
    /// <inheritdoc/>
    public PlanEditedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PlanEditedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// metadata values are non-null on the wire, as on the price event.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        PlanEditedWebhookEventPropertiesPreviousAttributes,
        PlanEditedWebhookEventPropertiesPreviousAttributesFromRaw
    >)
)]
public sealed record class PlanEditedWebhookEventPropertiesPreviousAttributes : JsonModel
{
    public string? BillingEntityID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("billing_entity_id");
        }
        init { this._rawData.Set("billing_entity_id", value); }
    }

    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    public string? ExternalPlanID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("external_plan_id");
        }
        init { this._rawData.Set("external_plan_id", value); }
    }

    public IReadOnlyDictionary<string, string>? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, string>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    public ApiEnum<string, PlanEditedWebhookEventPropertiesPreviousAttributesStatus>? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, PlanEditedWebhookEventPropertiesPreviousAttributesStatus>
            >("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BillingEntityID;
        _ = this.Description;
        _ = this.ExternalPlanID;
        _ = this.Metadata;
        _ = this.Name;
        this.Status?.Validate();
    }

    public PlanEditedWebhookEventPropertiesPreviousAttributes() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PlanEditedWebhookEventPropertiesPreviousAttributes(
        PlanEditedWebhookEventPropertiesPreviousAttributes planEditedWebhookEventPropertiesPreviousAttributes
    )
        : base(planEditedWebhookEventPropertiesPreviousAttributes) { }
#pragma warning restore CS8618

    public PlanEditedWebhookEventPropertiesPreviousAttributes(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PlanEditedWebhookEventPropertiesPreviousAttributes(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PlanEditedWebhookEventPropertiesPreviousAttributesFromRaw.FromRawUnchecked"/>
    public static PlanEditedWebhookEventPropertiesPreviousAttributes FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PlanEditedWebhookEventPropertiesPreviousAttributesFromRaw
    : IFromRawJson<PlanEditedWebhookEventPropertiesPreviousAttributes>
{
    /// <inheritdoc/>
    public PlanEditedWebhookEventPropertiesPreviousAttributes FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PlanEditedWebhookEventPropertiesPreviousAttributes.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(PlanEditedWebhookEventPropertiesPreviousAttributesStatusConverter))]
public enum PlanEditedWebhookEventPropertiesPreviousAttributesStatus
{
    Active,
    Archived,
    Draft,
}

sealed class PlanEditedWebhookEventPropertiesPreviousAttributesStatusConverter
    : JsonConverter<PlanEditedWebhookEventPropertiesPreviousAttributesStatus>
{
    public override PlanEditedWebhookEventPropertiesPreviousAttributesStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => PlanEditedWebhookEventPropertiesPreviousAttributesStatus.Active,
            "archived" => PlanEditedWebhookEventPropertiesPreviousAttributesStatus.Archived,
            "draft" => PlanEditedWebhookEventPropertiesPreviousAttributesStatus.Draft,
            _ => (PlanEditedWebhookEventPropertiesPreviousAttributesStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PlanEditedWebhookEventPropertiesPreviousAttributesStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PlanEditedWebhookEventPropertiesPreviousAttributesStatus.Active => "active",
                PlanEditedWebhookEventPropertiesPreviousAttributesStatus.Archived => "archived",
                PlanEditedWebhookEventPropertiesPreviousAttributesStatus.Draft => "draft",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(PlanEditedWebhookEventTypeConverter))]
public enum PlanEditedWebhookEventType
{
    PlanEdited,
}

sealed class PlanEditedWebhookEventTypeConverter : JsonConverter<PlanEditedWebhookEventType>
{
    public override PlanEditedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "plan.edited" => PlanEditedWebhookEventType.PlanEdited,
            _ => (PlanEditedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PlanEditedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PlanEditedWebhookEventType.PlanEdited => "plan.edited",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
