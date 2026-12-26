using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Orb.Core;

namespace Orb.Models.Subscriptions;

/// <summary>
/// This endpoint can be used to unschedule any pending plan changes on an existing
/// subscription. When called, all upcoming plan changes will be unscheduled; it is
/// not possible to unschedule a single plan change if multiple are scheduled.
///
/// <para>Note: unscheduling a plan change is a lossy operation, with the same semantics
/// as [unscheduling a cancellation](/api-reference/subscription/unschedule-subscription-cancellation).
/// Prices and adjustments on the current plan that were scheduled to end at the plan
/// change time are extended to infinity (original end dates are lost), and anything
/// scheduled to start after the plan change time is permanently deleted. Coupons
/// redeemed as part of an unscheduled plan change are released and can be redeemed again.</para>
///
/// <para>A scheduled cancellation is not affected by this operation: if the subscription
/// has both a pending plan change and a scheduled cancellation, unscheduling the
/// plan change leaves the cancellation in place.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class SubscriptionUnschedulePendingPlanChangesParams : ParamsBase
{
    public string? SubscriptionID { get; init; }

    public SubscriptionUnschedulePendingPlanChangesParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionUnschedulePendingPlanChangesParams(
        SubscriptionUnschedulePendingPlanChangesParams subscriptionUnschedulePendingPlanChangesParams
    )
        : base(subscriptionUnschedulePendingPlanChangesParams)
    {
        this.SubscriptionID = subscriptionUnschedulePendingPlanChangesParams.SubscriptionID;
    }
#pragma warning restore CS8618

    public SubscriptionUnschedulePendingPlanChangesParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionUnschedulePendingPlanChangesParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string subscriptionID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.SubscriptionID = subscriptionID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static SubscriptionUnschedulePendingPlanChangesParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string subscriptionID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            subscriptionID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["SubscriptionID"] = JsonSerializer.SerializeToElement(this.SubscriptionID),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(SubscriptionUnschedulePendingPlanChangesParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.SubscriptionID?.Equals(other.SubscriptionID) ?? other.SubscriptionID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/subscriptions/{0}/unschedule_pending_plan_changes",
                    ParamsBase.EscapePathParam(this.SubscriptionID)
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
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
