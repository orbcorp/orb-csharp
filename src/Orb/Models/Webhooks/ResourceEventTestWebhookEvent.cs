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
/// Issued when a test webhook is sent.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ResourceEventTestWebhookEvent, ResourceEventTestWebhookEventFromRaw>)
)]
public sealed record class ResourceEventTestWebhookEvent : JsonModel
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
    public required ApiEnum<string, ResourceEventTestWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ResourceEventTestWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required ResourceEventTestWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ResourceEventTestWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, ResourceEventTestWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ResourceEventTestWebhookEventType>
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

    public ResourceEventTestWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ResourceEventTestWebhookEvent(
        ResourceEventTestWebhookEvent resourceEventTestWebhookEvent
    )
        : base(resourceEventTestWebhookEvent) { }
#pragma warning restore CS8618

    public ResourceEventTestWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ResourceEventTestWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ResourceEventTestWebhookEventFromRaw.FromRawUnchecked"/>
    public static ResourceEventTestWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ResourceEventTestWebhookEventFromRaw : IFromRawJson<ResourceEventTestWebhookEvent>
{
    /// <inheritdoc/>
    public ResourceEventTestWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ResourceEventTestWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(ResourceEventTestWebhookEventPayloadStyleConverter))]
public enum ResourceEventTestWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class ResourceEventTestWebhookEventPayloadStyleConverter
    : JsonConverter<ResourceEventTestWebhookEventPayloadStyle>
{
    public override ResourceEventTestWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => ResourceEventTestWebhookEventPayloadStyle.Expanded,
            "standard" => ResourceEventTestWebhookEventPayloadStyle.Standard,
            _ => (ResourceEventTestWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ResourceEventTestWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ResourceEventTestWebhookEventPayloadStyle.Expanded => "expanded",
                ResourceEventTestWebhookEventPayloadStyle.Standard => "standard",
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
        ResourceEventTestWebhookEventProperties,
        ResourceEventTestWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class ResourceEventTestWebhookEventProperties : JsonModel
{
    public string? Message
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("message");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("message", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Message;
    }

    public ResourceEventTestWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ResourceEventTestWebhookEventProperties(
        ResourceEventTestWebhookEventProperties resourceEventTestWebhookEventProperties
    )
        : base(resourceEventTestWebhookEventProperties) { }
#pragma warning restore CS8618

    public ResourceEventTestWebhookEventProperties(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ResourceEventTestWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ResourceEventTestWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static ResourceEventTestWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ResourceEventTestWebhookEventPropertiesFromRaw
    : IFromRawJson<ResourceEventTestWebhookEventProperties>
{
    /// <inheritdoc/>
    public ResourceEventTestWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ResourceEventTestWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(ResourceEventTestWebhookEventTypeConverter))]
public enum ResourceEventTestWebhookEventType
{
    ResourceEventTest,
}

sealed class ResourceEventTestWebhookEventTypeConverter
    : JsonConverter<ResourceEventTestWebhookEventType>
{
    public override ResourceEventTestWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "resource_event.test" => ResourceEventTestWebhookEventType.ResourceEventTest,
            _ => (ResourceEventTestWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ResourceEventTestWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ResourceEventTestWebhookEventType.ResourceEventTest => "resource_event.test",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
