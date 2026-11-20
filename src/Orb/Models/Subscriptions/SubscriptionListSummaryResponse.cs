using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Subscriptions;

/// <summary>
/// A subscription's own fields, with its plan and customer as references, as listed
/// by List subscription summaries and carried in standard webhook payloads. Fetch
/// the subscription for its price intervals, billing periods, plan phases and other
/// derived fields.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionListSummaryResponse,
        SubscriptionListSummaryResponseFromRaw
    >)
)]
public sealed record class SubscriptionListSummaryResponse : JsonModel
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

    public required System::DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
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

    /// <summary>
    /// The date Orb stops billing for this subscription.
    /// </summary>
    public required System::DateTimeOffset? EndDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("end_date");
        }
        init { this._rawData.Set("end_date", value); }
    }

    /// <summary>
    /// User specified key-value pairs for the resource. If not present, this defaults
    /// to an empty dictionary. Individual keys can be removed by setting the value
    /// to `null`, and the entire metadata mapping can be cleared by setting `metadata`
    /// to `null`.
    /// </summary>
    public required IReadOnlyDictionary<string, string> Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, string>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string>>(
                "metadata",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// The name of the subscription.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    public required SubscriptionListSummaryResponsePlan? Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionListSummaryResponsePlan>("plan");
        }
        init { this._rawData.Set("plan", value); }
    }

    /// <summary>
    /// The date Orb starts billing for this subscription.
    /// </summary>
    public required System::DateTimeOffset StartDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("start_date");
        }
        init { this._rawData.Set("start_date", value); }
    }

    public required ApiEnum<string, SubscriptionListSummaryResponseStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionListSummaryResponseStatus>
            >("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.Customer.Validate();
        _ = this.EndDate;
        _ = this.Metadata;
        _ = this.Name;
        this.Plan?.Validate();
        _ = this.StartDate;
        this.Status.Validate();
    }

    public SubscriptionListSummaryResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionListSummaryResponse(
        SubscriptionListSummaryResponse subscriptionListSummaryResponse
    )
        : base(subscriptionListSummaryResponse) { }
#pragma warning restore CS8618

    public SubscriptionListSummaryResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionListSummaryResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionListSummaryResponseFromRaw.FromRawUnchecked"/>
    public static SubscriptionListSummaryResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionListSummaryResponseFromRaw : IFromRawJson<SubscriptionListSummaryResponse>
{
    /// <inheritdoc/>
    public SubscriptionListSummaryResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionListSummaryResponse.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionListSummaryResponsePlan,
        SubscriptionListSummaryResponsePlanFromRaw
    >)
)]
public sealed record class SubscriptionListSummaryResponsePlan : JsonModel
{
    public required string? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// An optional user-defined ID for this plan resource, used throughout the system
    /// as an alias for this Plan. Use this field to identify a plan by an existing
    /// identifier in your system.
    /// </summary>
    public required string? ExternalPlanID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("external_plan_id");
        }
        init { this._rawData.Set("external_plan_id", value); }
    }

    public required string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The id of the default billing entity of this plan.
    /// </summary>
    public string? BillingEntityID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("billing_entity_id");
        }
        init { this._rawData.Set("billing_entity_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.ExternalPlanID;
        _ = this.Name;
        _ = this.BillingEntityID;
    }

    public SubscriptionListSummaryResponsePlan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionListSummaryResponsePlan(
        SubscriptionListSummaryResponsePlan subscriptionListSummaryResponsePlan
    )
        : base(subscriptionListSummaryResponsePlan) { }
#pragma warning restore CS8618

    public SubscriptionListSummaryResponsePlan(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionListSummaryResponsePlan(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionListSummaryResponsePlanFromRaw.FromRawUnchecked"/>
    public static SubscriptionListSummaryResponsePlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionListSummaryResponsePlanFromRaw : IFromRawJson<SubscriptionListSummaryResponsePlan>
{
    /// <inheritdoc/>
    public SubscriptionListSummaryResponsePlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionListSummaryResponsePlan.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(SubscriptionListSummaryResponseStatusConverter))]
public enum SubscriptionListSummaryResponseStatus
{
    Active,
    Ended,
    Upcoming,
}

sealed class SubscriptionListSummaryResponseStatusConverter
    : JsonConverter<SubscriptionListSummaryResponseStatus>
{
    public override SubscriptionListSummaryResponseStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => SubscriptionListSummaryResponseStatus.Active,
            "ended" => SubscriptionListSummaryResponseStatus.Ended,
            "upcoming" => SubscriptionListSummaryResponseStatus.Upcoming,
            _ => (SubscriptionListSummaryResponseStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionListSummaryResponseStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionListSummaryResponseStatus.Active => "active",
                SubscriptionListSummaryResponseStatus.Ended => "ended",
                SubscriptionListSummaryResponseStatus.Upcoming => "upcoming",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
