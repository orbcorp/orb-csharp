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
/// Issued when an invoice's invoice date has elapsed.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceInvoiceDateElapsedWebhookEvent,
        InvoiceInvoiceDateElapsedWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceInvoiceDateElapsedWebhookEvent : JsonModel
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

    public required InvoiceInvoiceDateElapsedWebhookEventInvoice Invoice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceInvoiceDateElapsedWebhookEventInvoice>(
                "invoice"
            );
        }
        init { this._rawData.Set("invoice", value); }
    }

    /// <summary>
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceInvoiceDateElapsedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceInvoiceDateElapsedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.Invoice.Validate();
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public InvoiceInvoiceDateElapsedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceInvoiceDateElapsedWebhookEvent(
        InvoiceInvoiceDateElapsedWebhookEvent invoiceInvoiceDateElapsedWebhookEvent
    )
        : base(invoiceInvoiceDateElapsedWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceInvoiceDateElapsedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceInvoiceDateElapsedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceInvoiceDateElapsedWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceInvoiceDateElapsedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceInvoiceDateElapsedWebhookEventFromRaw
    : IFromRawJson<InvoiceInvoiceDateElapsedWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceInvoiceDateElapsedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceInvoiceDateElapsedWebhookEvent.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceInvoiceDateElapsedWebhookEventInvoice,
        InvoiceInvoiceDateElapsedWebhookEventInvoiceFromRaw
    >)
)]
public sealed record class InvoiceInvoiceDateElapsedWebhookEventInvoice : JsonModel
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

    public required CustomerMinified Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerMinified>("customer");
        }
        init { this._rawData.Set("customer", value); }
    }

    public required string InvoiceNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("invoice_number");
        }
        init { this._rawData.Set("invoice_number", value); }
    }

    public required ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus>
            >("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public required SubscriptionMinified? Subscription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionMinified>("subscription");
        }
        init { this._rawData.Set("subscription", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Customer.Validate();
        _ = this.InvoiceNumber;
        this.Status.Validate();
        this.Subscription?.Validate();
    }

    public InvoiceInvoiceDateElapsedWebhookEventInvoice() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceInvoiceDateElapsedWebhookEventInvoice(
        InvoiceInvoiceDateElapsedWebhookEventInvoice invoiceInvoiceDateElapsedWebhookEventInvoice
    )
        : base(invoiceInvoiceDateElapsedWebhookEventInvoice) { }
#pragma warning restore CS8618

    public InvoiceInvoiceDateElapsedWebhookEventInvoice(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceInvoiceDateElapsedWebhookEventInvoice(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceInvoiceDateElapsedWebhookEventInvoiceFromRaw.FromRawUnchecked"/>
    public static InvoiceInvoiceDateElapsedWebhookEventInvoice FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceInvoiceDateElapsedWebhookEventInvoiceFromRaw
    : IFromRawJson<InvoiceInvoiceDateElapsedWebhookEventInvoice>
{
    /// <inheritdoc/>
    public InvoiceInvoiceDateElapsedWebhookEventInvoice FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceInvoiceDateElapsedWebhookEventInvoice.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(InvoiceInvoiceDateElapsedWebhookEventInvoiceStatusConverter))]
public enum InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus
{
    Issued,
    Paid,
    Synced,
    Void,
    Draft,
}

sealed class InvoiceInvoiceDateElapsedWebhookEventInvoiceStatusConverter
    : JsonConverter<InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus>
{
    public override InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "issued" => InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued,
            "paid" => InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Paid,
            "synced" => InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Synced,
            "void" => InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Void,
            "draft" => InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Draft,
            _ => (InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Issued => "issued",
                InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Paid => "paid",
                InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Synced => "synced",
                InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Void => "void",
                InvoiceInvoiceDateElapsedWebhookEventInvoiceStatus.Draft => "draft",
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
[JsonConverter(typeof(InvoiceInvoiceDateElapsedWebhookEventPayloadStyleConverter))]
public enum InvoiceInvoiceDateElapsedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceInvoiceDateElapsedWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceInvoiceDateElapsedWebhookEventPayloadStyle>
{
    public override InvoiceInvoiceDateElapsedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Standard,
            _ => (InvoiceInvoiceDateElapsedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceInvoiceDateElapsedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceInvoiceDateElapsedWebhookEventPayloadStyle.Standard => "standard",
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
        InvoiceInvoiceDateElapsedWebhookEventProperties,
        InvoiceInvoiceDateElapsedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceInvoiceDateElapsedWebhookEventProperties : JsonModel
{
    public required System::DateTimeOffset InvoiceDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("invoice_date");
        }
        init { this._rawData.Set("invoice_date", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.InvoiceDate;
    }

    public InvoiceInvoiceDateElapsedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceInvoiceDateElapsedWebhookEventProperties(
        InvoiceInvoiceDateElapsedWebhookEventProperties invoiceInvoiceDateElapsedWebhookEventProperties
    )
        : base(invoiceInvoiceDateElapsedWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceInvoiceDateElapsedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceInvoiceDateElapsedWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceInvoiceDateElapsedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceInvoiceDateElapsedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public InvoiceInvoiceDateElapsedWebhookEventProperties(System::DateTimeOffset invoiceDate)
        : this()
    {
        this.InvoiceDate = invoiceDate;
    }
}

class InvoiceInvoiceDateElapsedWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceInvoiceDateElapsedWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceInvoiceDateElapsedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceInvoiceDateElapsedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceInvoiceDateElapsedWebhookEventTypeConverter))]
public enum InvoiceInvoiceDateElapsedWebhookEventType
{
    InvoiceInvoiceDateElapsed,
}

sealed class InvoiceInvoiceDateElapsedWebhookEventTypeConverter
    : JsonConverter<InvoiceInvoiceDateElapsedWebhookEventType>
{
    public override InvoiceInvoiceDateElapsedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.invoice_date_elapsed" =>
                InvoiceInvoiceDateElapsedWebhookEventType.InvoiceInvoiceDateElapsed,
            _ => (InvoiceInvoiceDateElapsedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceInvoiceDateElapsedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceInvoiceDateElapsedWebhookEventType.InvoiceInvoiceDateElapsed =>
                    "invoice.invoice_date_elapsed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
