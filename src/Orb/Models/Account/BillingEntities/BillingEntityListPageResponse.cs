using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;

namespace Orb.Models.Account.BillingEntities;

[JsonConverter(
    typeof(JsonModelConverter<BillingEntityListPageResponse, BillingEntityListPageResponseFromRaw>)
)]
public sealed record class BillingEntityListPageResponse : JsonModel
{
    public required IReadOnlyList<BillingEntity> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<BillingEntity>>("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BillingEntity>>(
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

    public BillingEntityListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingEntityListPageResponse(
        BillingEntityListPageResponse billingEntityListPageResponse
    )
        : base(billingEntityListPageResponse) { }
#pragma warning restore CS8618

    public BillingEntityListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillingEntityListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillingEntityListPageResponseFromRaw.FromRawUnchecked"/>
    public static BillingEntityListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillingEntityListPageResponseFromRaw : IFromRawJson<BillingEntityListPageResponse>
{
    /// <inheritdoc/>
    public BillingEntityListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BillingEntityListPageResponse.FromRawUnchecked(rawData);
}
