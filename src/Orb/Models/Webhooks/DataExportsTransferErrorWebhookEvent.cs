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
/// Issued when a data export transfer fails.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        DataExportsTransferErrorWebhookEvent,
        DataExportsTransferErrorWebhookEventFromRaw
    >)
)]
public sealed record class DataExportsTransferErrorWebhookEvent : JsonModel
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
    public required ApiEnum<string, DataExportsTransferErrorWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, DataExportsTransferErrorWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required DataExportsTransferErrorWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<DataExportsTransferErrorWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, DataExportsTransferErrorWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, DataExportsTransferErrorWebhookEventType>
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

    public DataExportsTransferErrorWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DataExportsTransferErrorWebhookEvent(
        DataExportsTransferErrorWebhookEvent dataExportsTransferErrorWebhookEvent
    )
        : base(dataExportsTransferErrorWebhookEvent) { }
#pragma warning restore CS8618

    public DataExportsTransferErrorWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DataExportsTransferErrorWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DataExportsTransferErrorWebhookEventFromRaw.FromRawUnchecked"/>
    public static DataExportsTransferErrorWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DataExportsTransferErrorWebhookEventFromRaw
    : IFromRawJson<DataExportsTransferErrorWebhookEvent>
{
    /// <inheritdoc/>
    public DataExportsTransferErrorWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DataExportsTransferErrorWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(DataExportsTransferErrorWebhookEventPayloadStyleConverter))]
public enum DataExportsTransferErrorWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class DataExportsTransferErrorWebhookEventPayloadStyleConverter
    : JsonConverter<DataExportsTransferErrorWebhookEventPayloadStyle>
{
    public override DataExportsTransferErrorWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => DataExportsTransferErrorWebhookEventPayloadStyle.Expanded,
            "standard" => DataExportsTransferErrorWebhookEventPayloadStyle.Standard,
            _ => (DataExportsTransferErrorWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        DataExportsTransferErrorWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                DataExportsTransferErrorWebhookEventPayloadStyle.Expanded => "expanded",
                DataExportsTransferErrorWebhookEventPayloadStyle.Standard => "standard",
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
        DataExportsTransferErrorWebhookEventProperties,
        DataExportsTransferErrorWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class DataExportsTransferErrorWebhookEventProperties : JsonModel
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

    public required string TransferBlamedParty
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("transfer_blamed_party");
        }
        init { this._rawData.Set("transfer_blamed_party", value); }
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
        _ = this.TransferBlamedParty;
        _ = this.TransferEndedAt;
        _ = this.TransferStartedAt;
    }

    public DataExportsTransferErrorWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DataExportsTransferErrorWebhookEventProperties(
        DataExportsTransferErrorWebhookEventProperties dataExportsTransferErrorWebhookEventProperties
    )
        : base(dataExportsTransferErrorWebhookEventProperties) { }
#pragma warning restore CS8618

    public DataExportsTransferErrorWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DataExportsTransferErrorWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DataExportsTransferErrorWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static DataExportsTransferErrorWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DataExportsTransferErrorWebhookEventPropertiesFromRaw
    : IFromRawJson<DataExportsTransferErrorWebhookEventProperties>
{
    /// <inheritdoc/>
    public DataExportsTransferErrorWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DataExportsTransferErrorWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(DataExportsTransferErrorWebhookEventTypeConverter))]
public enum DataExportsTransferErrorWebhookEventType
{
    DataExportsTransferError,
}

sealed class DataExportsTransferErrorWebhookEventTypeConverter
    : JsonConverter<DataExportsTransferErrorWebhookEventType>
{
    public override DataExportsTransferErrorWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "data_exports.transfer_error" =>
                DataExportsTransferErrorWebhookEventType.DataExportsTransferError,
            _ => (DataExportsTransferErrorWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        DataExportsTransferErrorWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                DataExportsTransferErrorWebhookEventType.DataExportsTransferError =>
                    "data_exports.transfer_error",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
