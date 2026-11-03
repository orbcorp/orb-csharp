using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Metrics;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a billable metric is edited.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BillableMetricEditedWebhookEvent,
        BillableMetricEditedWebhookEventFromRaw
    >)
)]
public sealed record class BillableMetricEditedWebhookEvent : JsonModel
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
    /// The Metric resource represents a calculation of a quantity based on events.
    /// Metrics are defined by the query that transforms raw usage events into meaningful
    /// values for your customers.
    /// </summary>
    public required BillableMetric BillableMetric
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BillableMetric>("billable_metric");
        }
        init { this._rawData.Set("billable_metric", value); }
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
    public required ApiEnum<string, BillableMetricEditedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, BillableMetricEditedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required Properties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Properties>("properties");
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, BillableMetricEditedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, BillableMetricEditedWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.BillableMetric.Validate();
        _ = this.CreatedAt;
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public BillableMetricEditedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillableMetricEditedWebhookEvent(
        BillableMetricEditedWebhookEvent billableMetricEditedWebhookEvent
    )
        : base(billableMetricEditedWebhookEvent) { }
#pragma warning restore CS8618

    public BillableMetricEditedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillableMetricEditedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillableMetricEditedWebhookEventFromRaw.FromRawUnchecked"/>
    public static BillableMetricEditedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillableMetricEditedWebhookEventFromRaw : IFromRawJson<BillableMetricEditedWebhookEvent>
{
    /// <inheritdoc/>
    public BillableMetricEditedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BillableMetricEditedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(BillableMetricEditedWebhookEventPayloadStyleConverter))]
public enum BillableMetricEditedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class BillableMetricEditedWebhookEventPayloadStyleConverter
    : JsonConverter<BillableMetricEditedWebhookEventPayloadStyle>
{
    public override BillableMetricEditedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => BillableMetricEditedWebhookEventPayloadStyle.Expanded,
            "standard" => BillableMetricEditedWebhookEventPayloadStyle.Standard,
            _ => (BillableMetricEditedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BillableMetricEditedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BillableMetricEditedWebhookEventPayloadStyle.Expanded => "expanded",
                BillableMetricEditedWebhookEventPayloadStyle.Standard => "standard",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<Properties, PropertiesFromRaw>))]
public sealed record class Properties : JsonModel
{
    /// <summary>
    /// metadata values are non-null on the wire, as on the price event.
    /// </summary>
    public required PreviousAttributes PreviousAttributes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PreviousAttributes>("previous_attributes");
        }
        init { this._rawData.Set("previous_attributes", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.PreviousAttributes.Validate();
    }

    public Properties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Properties(Properties properties)
        : base(properties) { }
#pragma warning restore CS8618

    public Properties(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Properties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PropertiesFromRaw.FromRawUnchecked"/>
    public static Properties FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Properties(PreviousAttributes previousAttributes)
        : this()
    {
        this.PreviousAttributes = previousAttributes;
    }
}

class PropertiesFromRaw : IFromRawJson<Properties>
{
    /// <inheritdoc/>
    public Properties FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Properties.FromRawUnchecked(rawData);
}

/// <summary>
/// metadata values are non-null on the wire, as on the price event.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<PreviousAttributes, PreviousAttributesFromRaw>))]
public sealed record class PreviousAttributes : JsonModel
{
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    public string? ItemID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("item_id");
        }
        init { this._rawData.Set("item_id", value); }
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

    public string? Sql
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("sql");
        }
        init { this._rawData.Set("sql", value); }
    }

    public ApiEnum<string, PreviousAttributesStatus>? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, PreviousAttributesStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Description;
        _ = this.ItemID;
        _ = this.Metadata;
        _ = this.Name;
        _ = this.Sql;
        this.Status?.Validate();
    }

    public PreviousAttributes() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PreviousAttributes(PreviousAttributes previousAttributes)
        : base(previousAttributes) { }
#pragma warning restore CS8618

    public PreviousAttributes(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PreviousAttributes(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PreviousAttributesFromRaw.FromRawUnchecked"/>
    public static PreviousAttributes FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PreviousAttributesFromRaw : IFromRawJson<PreviousAttributes>
{
    /// <inheritdoc/>
    public PreviousAttributes FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PreviousAttributes.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(PreviousAttributesStatusConverter))]
public enum PreviousAttributesStatus
{
    Active,
    Archived,
    Draft,
}

sealed class PreviousAttributesStatusConverter : JsonConverter<PreviousAttributesStatus>
{
    public override PreviousAttributesStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => PreviousAttributesStatus.Active,
            "archived" => PreviousAttributesStatus.Archived,
            "draft" => PreviousAttributesStatus.Draft,
            _ => (PreviousAttributesStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PreviousAttributesStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PreviousAttributesStatus.Active => "active",
                PreviousAttributesStatus.Archived => "archived",
                PreviousAttributesStatus.Draft => "draft",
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
[JsonConverter(typeof(BillableMetricEditedWebhookEventTypeConverter))]
public enum BillableMetricEditedWebhookEventType
{
    BillableMetricEdited,
}

sealed class BillableMetricEditedWebhookEventTypeConverter
    : JsonConverter<BillableMetricEditedWebhookEventType>
{
    public override BillableMetricEditedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "billable_metric.edited" => BillableMetricEditedWebhookEventType.BillableMetricEdited,
            _ => (BillableMetricEditedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BillableMetricEditedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BillableMetricEditedWebhookEventType.BillableMetricEdited =>
                    "billable_metric.edited",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
