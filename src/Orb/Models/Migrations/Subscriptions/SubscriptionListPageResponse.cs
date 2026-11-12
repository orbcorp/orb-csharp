using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;

namespace Orb.Models.Migrations.Subscriptions;

[JsonConverter(
    typeof(JsonModelConverter<SubscriptionListPageResponse, SubscriptionListPageResponseFromRaw>)
)]
public sealed record class SubscriptionListPageResponse : JsonModel
{
    public required IReadOnlyList<MigrationSubscription> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<MigrationSubscription>>("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<MigrationSubscription>>(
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

    public SubscriptionListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionListPageResponse(SubscriptionListPageResponse subscriptionListPageResponse)
        : base(subscriptionListPageResponse) { }
#pragma warning restore CS8618

    public SubscriptionListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionListPageResponseFromRaw.FromRawUnchecked"/>
    public static SubscriptionListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionListPageResponseFromRaw : IFromRawJson<SubscriptionListPageResponse>
{
    /// <inheritdoc/>
    public SubscriptionListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionListPageResponse.FromRawUnchecked(rawData);
}
