using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Orb.Core;

namespace Orb.Models.Events;

/// <summary>
/// This endpoint is used to amend a single usage event with a given `event_id`.
/// `event_id` refers to the `idempotency_key` passed in during ingestion. The event
/// will maintain its existing `event_id` after the amendment.
///
/// <para>This endpoint will mark the existing event as ignored, and Orb will only
/// use the new event passed in the body of this request as the source of truth for
/// that `event_id`. Note that a single event can be amended any number of times,
/// so the same event can be overwritten in subsequent calls to this endpoint. Only
/// a single event with a given `event_id` will be considered the source of truth
/// at any given time.</para>
///
/// <para>This is a powerful and audit-safe mechanism to retroactively update a single
/// event in cases where you need to: * update an event with new metadata as you
/// iterate on your pricing model * update an event based on the result of an external
/// API call (e.g. call to a payment gateway succeeded or failed)</para>
///
/// <para>This amendment API is always audit-safe. The process will still retain the
/// original event, though it will be ignored for billing calculations. For auditing
/// and data fidelity purposes, Orb never overwrites or permanently deletes ingested
/// usage data.</para>
///
/// <para>## Request validation * The `timestamp` of the new event must match the
/// `timestamp` of the existing event already ingested. As with   ingestion, all
/// timestamps must be sent in ISO8601 format with UTC timezone offset. * The `customer_id`
/// or `external_customer_id` of the new event must match the `customer_id` or   `external_customer_id`
/// of the existing event already ingested. Exactly one of `customer_id` and   `external_customer_id`
/// should be specified, and similar to ingestion, the ID must identify a Customer
/// resource   within Orb. Unlike ingestion, for event amendment, we strictly enforce
/// that the Customer must be in the Orb   system, even during the initial integration
/// period. We do not allow updating the `Customer` an event is   associated with.
/// * Orb does not accept an `idempotency_key` with the event in this endpoint, since
/// this request is by design   idempotent. On retryable errors, you should retry
/// the request and assume the amendment operation has not   succeeded until receipt
/// of a 2xx. * The event's `timestamp` must fall within the customer's current subscription's
/// billing period, or within the   grace period of the customer's current subscription's
/// previous billing period. * By default, no more than 100 events can be amended
/// for a single customer in a 100 day period. For higher volume   updates, consider
/// using the [event backfill](create-backfill) endpoint.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class EventUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? EventID { get; init; }

    /// <summary>
    /// A name to meaningfully identify the action or event type.
    /// </summary>
    public required string EventName
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("event_name");
        }
        init { this._rawBodyData.Set("event_name", value); }
    }

    /// <summary>
    /// A dictionary of custom properties. Values in this dictionary must be numeric,
    /// boolean, or strings. Nested dictionaries are disallowed.
    /// </summary>
    public required IReadOnlyDictionary<string, JsonElement> Properties
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<FrozenDictionary<string, JsonElement>>(
                "properties"
            );
        }
        init
        {
            this._rawBodyData.Set<FrozenDictionary<string, JsonElement>>(
                "properties",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// An ISO 8601 format date with no timezone offset (i.e. UTC). This should represent
    /// the time that usage was recorded, and is particularly important to attribute
    /// usage to a given billing period.
    /// </summary>
    public required DateTimeOffset Timestamp
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullStruct<DateTimeOffset>("timestamp");
        }
        init { this._rawBodyData.Set("timestamp", value); }
    }

    /// <summary>
    /// The Orb Customer identifier
    /// </summary>
    public string? CustomerID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("customer_id");
        }
        init { this._rawBodyData.Set("customer_id", value); }
    }

    /// <summary>
    /// An alias for the Orb customer, whose mapping is specified when creating the customer
    /// </summary>
    public string? ExternalCustomerID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("external_customer_id");
        }
        init { this._rawBodyData.Set("external_customer_id", value); }
    }

    public EventUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public EventUpdateParams(EventUpdateParams eventUpdateParams)
        : base(eventUpdateParams)
    {
        this.EventID = eventUpdateParams.EventID;

        this._rawBodyData = new(eventUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public EventUpdateParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    EventUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string eventID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.EventID = eventID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static EventUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string eventID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            eventID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["EventID"] = JsonSerializer.SerializeToElement(this.EventID),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(EventUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.EventID?.Equals(other.EventID) ?? other.EventID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/events/{0}", ParamsBase.EscapePathParam(this.EventID))
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        );
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}
