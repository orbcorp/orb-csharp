using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when ingestion events reference unmatched customer IDs.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        IngestionUnmatchedCustomerIdsWebhookEvent,
        IngestionUnmatchedCustomerIdsWebhookEventFromRaw
    >)
)]
public sealed record class IngestionUnmatchedCustomerIdsWebhookEvent : JsonModel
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
    public required ApiEnum<
        string,
        IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required IngestionUnmatchedCustomerIdsWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<IngestionUnmatchedCustomerIdsWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, IngestionUnmatchedCustomerIdsWebhookEventType>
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

    public IngestionUnmatchedCustomerIdsWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public IngestionUnmatchedCustomerIdsWebhookEvent(
        IngestionUnmatchedCustomerIdsWebhookEvent ingestionUnmatchedCustomerIdsWebhookEvent
    )
        : base(ingestionUnmatchedCustomerIdsWebhookEvent) { }
#pragma warning restore CS8618

    public IngestionUnmatchedCustomerIdsWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    IngestionUnmatchedCustomerIdsWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IngestionUnmatchedCustomerIdsWebhookEventFromRaw.FromRawUnchecked"/>
    public static IngestionUnmatchedCustomerIdsWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class IngestionUnmatchedCustomerIdsWebhookEventFromRaw
    : IFromRawJson<IngestionUnmatchedCustomerIdsWebhookEvent>
{
    /// <inheritdoc/>
    public IngestionUnmatchedCustomerIdsWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => IngestionUnmatchedCustomerIdsWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(IngestionUnmatchedCustomerIdsWebhookEventPayloadStyleConverter))]
public enum IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class IngestionUnmatchedCustomerIdsWebhookEventPayloadStyleConverter
    : JsonConverter<IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle>
{
    public override IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Expanded,
            "standard" => IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Standard,
            _ => (IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Expanded => "expanded",
                IngestionUnmatchedCustomerIdsWebhookEventPayloadStyle.Standard => "standard",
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
        IngestionUnmatchedCustomerIdsWebhookEventProperties,
        IngestionUnmatchedCustomerIdsWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class IngestionUnmatchedCustomerIdsWebhookEventProperties : JsonModel
{
    public required IReadOnlyList<string> ExternalCustomerIds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("external_customer_ids");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "external_customer_ids",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ExternalCustomerIds;
    }

    public IngestionUnmatchedCustomerIdsWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public IngestionUnmatchedCustomerIdsWebhookEventProperties(
        IngestionUnmatchedCustomerIdsWebhookEventProperties ingestionUnmatchedCustomerIdsWebhookEventProperties
    )
        : base(ingestionUnmatchedCustomerIdsWebhookEventProperties) { }
#pragma warning restore CS8618

    public IngestionUnmatchedCustomerIdsWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    IngestionUnmatchedCustomerIdsWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IngestionUnmatchedCustomerIdsWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static IngestionUnmatchedCustomerIdsWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public IngestionUnmatchedCustomerIdsWebhookEventProperties(
        IReadOnlyList<string> externalCustomerIds
    )
        : this()
    {
        this.ExternalCustomerIds = externalCustomerIds;
    }
}

class IngestionUnmatchedCustomerIdsWebhookEventPropertiesFromRaw
    : IFromRawJson<IngestionUnmatchedCustomerIdsWebhookEventProperties>
{
    /// <inheritdoc/>
    public IngestionUnmatchedCustomerIdsWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => IngestionUnmatchedCustomerIdsWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(IngestionUnmatchedCustomerIdsWebhookEventTypeConverter))]
public enum IngestionUnmatchedCustomerIdsWebhookEventType
{
    IngestionUnmatchedCustomerIds,
}

sealed class IngestionUnmatchedCustomerIdsWebhookEventTypeConverter
    : JsonConverter<IngestionUnmatchedCustomerIdsWebhookEventType>
{
    public override IngestionUnmatchedCustomerIdsWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "ingestion.unmatched_customer_ids" =>
                IngestionUnmatchedCustomerIdsWebhookEventType.IngestionUnmatchedCustomerIds,
            _ => (IngestionUnmatchedCustomerIdsWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        IngestionUnmatchedCustomerIdsWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                IngestionUnmatchedCustomerIdsWebhookEventType.IngestionUnmatchedCustomerIds =>
                    "ingestion.unmatched_customer_ids",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
