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
/// Issued when a price is edited.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<PriceEditedWebhookEvent, PriceEditedWebhookEventFromRaw>))]
public sealed record class PriceEditedWebhookEvent : JsonModel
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
    public required ApiEnum<string, PriceEditedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PriceEditedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    /// <summary>
    /// The Price resource represents a price that can be billed on a subscription,
    /// resulting in a charge on an invoice in the form of an invoice line item.
    /// Prices take a quantity and determine an amount to bill.
    ///
    /// <para>Orb supports a few different pricing models out of the box. Each of
    /// these models is serialized differently in a given Price object. The model_type
    /// field determines the key for the configuration object that is present.</para>
    ///
    /// <para>For more on the types of prices, see [the core concepts documentation](/core-concepts#plan-and-price)</para>
    /// </summary>
    public required Price Price
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Price>("price");
        }
        init { this._rawData.Set("price", value); }
    }

    public required PriceEditedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PriceEditedWebhookEventProperties>("properties");
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, PriceEditedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, PriceEditedWebhookEventType>>(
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
        this.Price.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public PriceEditedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PriceEditedWebhookEvent(PriceEditedWebhookEvent priceEditedWebhookEvent)
        : base(priceEditedWebhookEvent) { }
#pragma warning restore CS8618

    public PriceEditedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PriceEditedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PriceEditedWebhookEventFromRaw.FromRawUnchecked"/>
    public static PriceEditedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PriceEditedWebhookEventFromRaw : IFromRawJson<PriceEditedWebhookEvent>
{
    /// <inheritdoc/>
    public PriceEditedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PriceEditedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(PriceEditedWebhookEventPayloadStyleConverter))]
public enum PriceEditedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class PriceEditedWebhookEventPayloadStyleConverter
    : JsonConverter<PriceEditedWebhookEventPayloadStyle>
{
    public override PriceEditedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => PriceEditedWebhookEventPayloadStyle.Expanded,
            "standard" => PriceEditedWebhookEventPayloadStyle.Standard,
            _ => (PriceEditedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PriceEditedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PriceEditedWebhookEventPayloadStyle.Expanded => "expanded",
                PriceEditedWebhookEventPayloadStyle.Standard => "standard",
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
        PriceEditedWebhookEventProperties,
        PriceEditedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class PriceEditedWebhookEventProperties : JsonModel
{
    /// <summary>
    /// metadata values are non-null on the wire (deleting a key removes it from storage);
    /// the Optional[str] values only exist on the new half of a metadata FieldChange.
    /// </summary>
    public required PriceEditedWebhookEventPropertiesPreviousAttributes PreviousAttributes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PriceEditedWebhookEventPropertiesPreviousAttributes>(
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

    public PriceEditedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PriceEditedWebhookEventProperties(
        PriceEditedWebhookEventProperties priceEditedWebhookEventProperties
    )
        : base(priceEditedWebhookEventProperties) { }
#pragma warning restore CS8618

    public PriceEditedWebhookEventProperties(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PriceEditedWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PriceEditedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static PriceEditedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public PriceEditedWebhookEventProperties(
        PriceEditedWebhookEventPropertiesPreviousAttributes previousAttributes
    )
        : this()
    {
        this.PreviousAttributes = previousAttributes;
    }
}

class PriceEditedWebhookEventPropertiesFromRaw : IFromRawJson<PriceEditedWebhookEventProperties>
{
    /// <inheritdoc/>
    public PriceEditedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PriceEditedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// metadata values are non-null on the wire (deleting a key removes it from storage);
/// the Optional[str] values only exist on the new half of a metadata FieldChange.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        PriceEditedWebhookEventPropertiesPreviousAttributes,
        PriceEditedWebhookEventPropertiesPreviousAttributesFromRaw
    >)
)]
public sealed record class PriceEditedWebhookEventPropertiesPreviousAttributes : JsonModel
{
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Metadata;
    }

    public PriceEditedWebhookEventPropertiesPreviousAttributes() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PriceEditedWebhookEventPropertiesPreviousAttributes(
        PriceEditedWebhookEventPropertiesPreviousAttributes priceEditedWebhookEventPropertiesPreviousAttributes
    )
        : base(priceEditedWebhookEventPropertiesPreviousAttributes) { }
#pragma warning restore CS8618

    public PriceEditedWebhookEventPropertiesPreviousAttributes(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PriceEditedWebhookEventPropertiesPreviousAttributes(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PriceEditedWebhookEventPropertiesPreviousAttributesFromRaw.FromRawUnchecked"/>
    public static PriceEditedWebhookEventPropertiesPreviousAttributes FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PriceEditedWebhookEventPropertiesPreviousAttributesFromRaw
    : IFromRawJson<PriceEditedWebhookEventPropertiesPreviousAttributes>
{
    /// <inheritdoc/>
    public PriceEditedWebhookEventPropertiesPreviousAttributes FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PriceEditedWebhookEventPropertiesPreviousAttributes.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(PriceEditedWebhookEventTypeConverter))]
public enum PriceEditedWebhookEventType
{
    PriceEdited,
}

sealed class PriceEditedWebhookEventTypeConverter : JsonConverter<PriceEditedWebhookEventType>
{
    public override PriceEditedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price.edited" => PriceEditedWebhookEventType.PriceEdited,
            _ => (PriceEditedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PriceEditedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PriceEditedWebhookEventType.PriceEdited => "price.edited",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
