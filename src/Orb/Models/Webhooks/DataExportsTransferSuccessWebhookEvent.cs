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
/// Issued when a data export transfer succeeds.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        DataExportsTransferSuccessWebhookEvent,
        DataExportsTransferSuccessWebhookEventFromRaw
    >)
)]
public sealed record class DataExportsTransferSuccessWebhookEvent : JsonModel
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
    public required ApiEnum<string, DataExportsTransferSuccessWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, DataExportsTransferSuccessWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required DataExportsTransferSuccessWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<DataExportsTransferSuccessWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, DataExportsTransferSuccessWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, DataExportsTransferSuccessWebhookEventType>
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

    public DataExportsTransferSuccessWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DataExportsTransferSuccessWebhookEvent(
        DataExportsTransferSuccessWebhookEvent dataExportsTransferSuccessWebhookEvent
    )
        : base(dataExportsTransferSuccessWebhookEvent) { }
#pragma warning restore CS8618

    public DataExportsTransferSuccessWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DataExportsTransferSuccessWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DataExportsTransferSuccessWebhookEventFromRaw.FromRawUnchecked"/>
    public static DataExportsTransferSuccessWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DataExportsTransferSuccessWebhookEventFromRaw
    : IFromRawJson<DataExportsTransferSuccessWebhookEvent>
{
    /// <inheritdoc/>
    public DataExportsTransferSuccessWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DataExportsTransferSuccessWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(DataExportsTransferSuccessWebhookEventPayloadStyleConverter))]
public enum DataExportsTransferSuccessWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class DataExportsTransferSuccessWebhookEventPayloadStyleConverter
    : JsonConverter<DataExportsTransferSuccessWebhookEventPayloadStyle>
{
    public override DataExportsTransferSuccessWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => DataExportsTransferSuccessWebhookEventPayloadStyle.Expanded,
            "standard" => DataExportsTransferSuccessWebhookEventPayloadStyle.Standard,
            _ => (DataExportsTransferSuccessWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        DataExportsTransferSuccessWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                DataExportsTransferSuccessWebhookEventPayloadStyle.Expanded => "expanded",
                DataExportsTransferSuccessWebhookEventPayloadStyle.Standard => "standard",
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
        DataExportsTransferSuccessWebhookEventProperties,
        DataExportsTransferSuccessWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class DataExportsTransferSuccessWebhookEventProperties : JsonModel
{
    public required string Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    public required string DestinationName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("destination_name");
        }
        init { this._rawData.Set("destination_name", value); }
    }

    public required IReadOnlyList<string> Resources
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("resources");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "resources",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required long RowsTransferred
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("rows_transferred");
        }
        init { this._rawData.Set("rows_transferred", value); }
    }

    public required System::DateTimeOffset TransferEndedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("transfer_ended_at");
        }
        init { this._rawData.Set("transfer_ended_at", value); }
    }

    public required System::DateTimeOffset TransferStartedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("transfer_started_at");
        }
        init { this._rawData.Set("transfer_started_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Description;
        _ = this.DestinationName;
        _ = this.Resources;
        _ = this.RowsTransferred;
        _ = this.TransferEndedAt;
        _ = this.TransferStartedAt;
    }

    public DataExportsTransferSuccessWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DataExportsTransferSuccessWebhookEventProperties(
        DataExportsTransferSuccessWebhookEventProperties dataExportsTransferSuccessWebhookEventProperties
    )
        : base(dataExportsTransferSuccessWebhookEventProperties) { }
#pragma warning restore CS8618

    public DataExportsTransferSuccessWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DataExportsTransferSuccessWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DataExportsTransferSuccessWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static DataExportsTransferSuccessWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DataExportsTransferSuccessWebhookEventPropertiesFromRaw
    : IFromRawJson<DataExportsTransferSuccessWebhookEventProperties>
{
    /// <inheritdoc/>
    public DataExportsTransferSuccessWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DataExportsTransferSuccessWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(DataExportsTransferSuccessWebhookEventTypeConverter))]
public enum DataExportsTransferSuccessWebhookEventType
{
    DataExportsTransferSuccess,
}

sealed class DataExportsTransferSuccessWebhookEventTypeConverter
    : JsonConverter<DataExportsTransferSuccessWebhookEventType>
{
    public override DataExportsTransferSuccessWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "data_exports.transfer_success" =>
                DataExportsTransferSuccessWebhookEventType.DataExportsTransferSuccess,
            _ => (DataExportsTransferSuccessWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        DataExportsTransferSuccessWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                DataExportsTransferSuccessWebhookEventType.DataExportsTransferSuccess =>
                    "data_exports.transfer_success",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
