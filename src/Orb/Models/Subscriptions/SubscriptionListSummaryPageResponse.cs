using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;

namespace Orb.Models.Subscriptions;

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionListSummaryPageResponse,
        SubscriptionListSummaryPageResponseFromRaw
    >)
)]
public sealed record class SubscriptionListSummaryPageResponse : JsonModel
{
    public required IReadOnlyList<SubscriptionListSummaryResponse> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<SubscriptionListSummaryResponse>>(
                "data"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionListSummaryResponse>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required PaginationMetadata PaginationMetadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<PaginationMetadata>("pagination_metadata");
        }
        init { this._rawData.Set("pagination_metadata", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Data)
        {
            item.Validate();
        }
        this.PaginationMetadata.Validate();
    }

    public SubscriptionListSummaryPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionListSummaryPageResponse(
        SubscriptionListSummaryPageResponse subscriptionListSummaryPageResponse
    )
        : base(subscriptionListSummaryPageResponse) { }
#pragma warning restore CS8618

    public SubscriptionListSummaryPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionListSummaryPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionListSummaryPageResponseFromRaw.FromRawUnchecked"/>
    public static SubscriptionListSummaryPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionListSummaryPageResponseFromRaw : IFromRawJson<SubscriptionListSummaryPageResponse>
{
    /// <inheritdoc/>
    public SubscriptionListSummaryPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionListSummaryPageResponse.FromRawUnchecked(rawData);
}
