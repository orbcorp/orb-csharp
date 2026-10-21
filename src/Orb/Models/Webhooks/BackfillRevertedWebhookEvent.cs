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
/// Issued when a backfill is reverted, removing its events from usage.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<BackfillRevertedWebhookEvent, BackfillRevertedWebhookEventFromRaw>)
)]
public sealed record class BackfillRevertedWebhookEvent : JsonModel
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
    /// A backfill represents an update to historical usage data, adding or replacing
    /// events in a timeframe.
    /// </summary>
    public required BackfillRevertedWebhookEventBackfill Backfill
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BackfillRevertedWebhookEventBackfill>("backfill");
        }
        init { this._rawData.Set("backfill", value); }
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
    public required ApiEnum<string, BackfillRevertedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, BackfillRevertedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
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
    public required ApiEnum<string, BackfillRevertedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, BackfillRevertedWebhookEventType>>(
                "type"
            );
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Backfill.Validate();
        _ = this.CreatedAt;
        this.PayloadStyle.Validate();
        _ = this.Properties;
        this.Type.Validate();
    }

    public BackfillRevertedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BackfillRevertedWebhookEvent(BackfillRevertedWebhookEvent backfillRevertedWebhookEvent)
        : base(backfillRevertedWebhookEvent) { }
#pragma warning restore CS8618

    public BackfillRevertedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BackfillRevertedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BackfillRevertedWebhookEventFromRaw.FromRawUnchecked"/>
    public static BackfillRevertedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BackfillRevertedWebhookEventFromRaw : IFromRawJson<BackfillRevertedWebhookEvent>
{
    /// <inheritdoc/>
    public BackfillRevertedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BackfillRevertedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// A backfill represents an update to historical usage data, adding or replacing
/// events in a timeframe.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        BackfillRevertedWebhookEventBackfill,
        BackfillRevertedWebhookEventBackfillFromRaw
    >)
)]
public sealed record class BackfillRevertedWebhookEventBackfill : JsonModel
{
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
    /// If in the future, the time at which the backfill will automatically close.
    /// If in the past, the time at which the backfill was closed.
    /// </summary>
    public required System::DateTimeOffset? CloseTime
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("close_time");
        }
        init { this._rawData.Set("close_time", value); }
    }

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
    /// The Orb-generated ID of the customer to which this backfill is scoped. If
    /// `null`, this backfill is scoped to all customers.
    /// </summary>
    public required string? CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    /// <summary>
    /// The number of events ingested in this backfill.
    /// </summary>
    public required long EventsIngested
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("events_ingested");
        }
        init { this._rawData.Set("events_ingested", value); }
    }

    /// <summary>
    /// If `true`, existing events in the backfill's timeframe will be replaced with
    /// the newly ingested events associated with the backfill. If `false`, newly
    /// ingested events will be added to the existing events.
    /// </summary>
    public required bool ReplaceExistingEvents
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("replace_existing_events");
        }
        init { this._rawData.Set("replace_existing_events", value); }
    }

    /// <summary>
    /// The time at which this backfill was reverted.
    /// </summary>
    public required System::DateTimeOffset? RevertedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("reverted_at");
        }
        init { this._rawData.Set("reverted_at", value); }
    }

    /// <summary>
    /// The status of the backfill.
    /// </summary>
    public required ApiEnum<string, BackfillRevertedWebhookEventBackfillStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, BackfillRevertedWebhookEventBackfillStatus>
            >("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public required System::DateTimeOffset TimeframeEnd
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("timeframe_end");
        }
        init { this._rawData.Set("timeframe_end", value); }
    }

    public required System::DateTimeOffset TimeframeStart
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("timeframe_start");
        }
        init { this._rawData.Set("timeframe_start", value); }
    }

    /// <summary>
    /// A boolean [computed property](/extensibility/advanced-metrics#computed-properties)
    /// used to filter the set of events to deprecate
    /// </summary>
    public string? DeprecationFilter
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("deprecation_filter");
        }
        init { this._rawData.Set("deprecation_filter", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CloseTime;
        _ = this.CreatedAt;
        _ = this.CustomerID;
        _ = this.EventsIngested;
        _ = this.ReplaceExistingEvents;
        _ = this.RevertedAt;
        this.Status.Validate();
        _ = this.TimeframeEnd;
        _ = this.TimeframeStart;
        _ = this.DeprecationFilter;
    }

    public BackfillRevertedWebhookEventBackfill() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BackfillRevertedWebhookEventBackfill(
        BackfillRevertedWebhookEventBackfill backfillRevertedWebhookEventBackfill
    )
        : base(backfillRevertedWebhookEventBackfill) { }
#pragma warning restore CS8618

    public BackfillRevertedWebhookEventBackfill(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BackfillRevertedWebhookEventBackfill(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BackfillRevertedWebhookEventBackfillFromRaw.FromRawUnchecked"/>
    public static BackfillRevertedWebhookEventBackfill FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BackfillRevertedWebhookEventBackfillFromRaw
    : IFromRawJson<BackfillRevertedWebhookEventBackfill>
{
    /// <inheritdoc/>
    public BackfillRevertedWebhookEventBackfill FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BackfillRevertedWebhookEventBackfill.FromRawUnchecked(rawData);
}

/// <summary>
/// The status of the backfill.
/// </summary>
[JsonConverter(typeof(BackfillRevertedWebhookEventBackfillStatusConverter))]
public enum BackfillRevertedWebhookEventBackfillStatus
{
    Pending,
    Reflected,
    PendingRevert,
    Reverted,
}

sealed class BackfillRevertedWebhookEventBackfillStatusConverter
    : JsonConverter<BackfillRevertedWebhookEventBackfillStatus>
{
    public override BackfillRevertedWebhookEventBackfillStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "pending" => BackfillRevertedWebhookEventBackfillStatus.Pending,
            "reflected" => BackfillRevertedWebhookEventBackfillStatus.Reflected,
            "pending_revert" => BackfillRevertedWebhookEventBackfillStatus.PendingRevert,
            "reverted" => BackfillRevertedWebhookEventBackfillStatus.Reverted,
            _ => (BackfillRevertedWebhookEventBackfillStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BackfillRevertedWebhookEventBackfillStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BackfillRevertedWebhookEventBackfillStatus.Pending => "pending",
                BackfillRevertedWebhookEventBackfillStatus.Reflected => "reflected",
                BackfillRevertedWebhookEventBackfillStatus.PendingRevert => "pending_revert",
                BackfillRevertedWebhookEventBackfillStatus.Reverted => "reverted",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(BackfillRevertedWebhookEventPayloadStyleConverter))]
public enum BackfillRevertedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class BackfillRevertedWebhookEventPayloadStyleConverter
    : JsonConverter<BackfillRevertedWebhookEventPayloadStyle>
{
    public override BackfillRevertedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => BackfillRevertedWebhookEventPayloadStyle.Expanded,
            "standard" => BackfillRevertedWebhookEventPayloadStyle.Standard,
            _ => (BackfillRevertedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BackfillRevertedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BackfillRevertedWebhookEventPayloadStyle.Expanded => "expanded",
                BackfillRevertedWebhookEventPayloadStyle.Standard => "standard",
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
[JsonConverter(typeof(BackfillRevertedWebhookEventTypeConverter))]
public enum BackfillRevertedWebhookEventType
{
    BackfillReverted,
}

sealed class BackfillRevertedWebhookEventTypeConverter
    : JsonConverter<BackfillRevertedWebhookEventType>
{
    public override BackfillRevertedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "backfill.reverted" => BackfillRevertedWebhookEventType.BackfillReverted,
            _ => (BackfillRevertedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BackfillRevertedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BackfillRevertedWebhookEventType.BackfillReverted => "backfill.reverted",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
