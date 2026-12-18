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
/// Issued when invoice cost data is exported.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceCostDataExportedWebhookEvent,
        InvoiceCostDataExportedWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceCostDataExportedWebhookEvent : JsonModel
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

    public required string Invoice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("invoice");
        }
        init { this._rawData.Set("invoice", value); }
    }

    /// <summary>
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<string, InvoiceCostDataExportedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceCostDataExportedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceCostDataExportedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceCostDataExportedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceCostDataExportedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceCostDataExportedWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.Invoice;
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public InvoiceCostDataExportedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceCostDataExportedWebhookEvent(
        InvoiceCostDataExportedWebhookEvent invoiceCostDataExportedWebhookEvent
    )
        : base(invoiceCostDataExportedWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceCostDataExportedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceCostDataExportedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceCostDataExportedWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceCostDataExportedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceCostDataExportedWebhookEventFromRaw : IFromRawJson<InvoiceCostDataExportedWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceCostDataExportedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceCostDataExportedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoiceCostDataExportedWebhookEventPayloadStyleConverter))]
public enum InvoiceCostDataExportedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceCostDataExportedWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceCostDataExportedWebhookEventPayloadStyle>
{
    public override InvoiceCostDataExportedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceCostDataExportedWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceCostDataExportedWebhookEventPayloadStyle.Standard,
            _ => (InvoiceCostDataExportedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceCostDataExportedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceCostDataExportedWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceCostDataExportedWebhookEventPayloadStyle.Standard => "standard",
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
        InvoiceCostDataExportedWebhookEventProperties,
        InvoiceCostDataExportedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceCostDataExportedWebhookEventProperties : JsonModel
{
    public required System::DateTimeOffset ExportedDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("exported_date");
        }
        init { this._rawData.Set("exported_date", value); }
    }

    public required string S3Bucket
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("s3_bucket");
        }
        init { this._rawData.Set("s3_bucket", value); }
    }

    public required string S3Key
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("s3_key");
        }
        init { this._rawData.Set("s3_key", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ExportedDate;
        _ = this.S3Bucket;
        _ = this.S3Key;
    }

    public InvoiceCostDataExportedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceCostDataExportedWebhookEventProperties(
        InvoiceCostDataExportedWebhookEventProperties invoiceCostDataExportedWebhookEventProperties
    )
        : base(invoiceCostDataExportedWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceCostDataExportedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceCostDataExportedWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceCostDataExportedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceCostDataExportedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceCostDataExportedWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceCostDataExportedWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceCostDataExportedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceCostDataExportedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceCostDataExportedWebhookEventTypeConverter))]
public enum InvoiceCostDataExportedWebhookEventType
{
    InvoiceCostDataExported,
}

sealed class InvoiceCostDataExportedWebhookEventTypeConverter
    : JsonConverter<InvoiceCostDataExportedWebhookEventType>
{
    public override InvoiceCostDataExportedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.cost_data_exported" =>
                InvoiceCostDataExportedWebhookEventType.InvoiceCostDataExported,
            _ => (InvoiceCostDataExportedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceCostDataExportedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceCostDataExportedWebhookEventType.InvoiceCostDataExported =>
                    "invoice.cost_data_exported",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
