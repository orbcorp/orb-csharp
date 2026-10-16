using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Models = Orb.Models;

namespace Orb.Models.DimensionalPriceGroups.Prices;

[JsonConverter(typeof(JsonModelConverter<PriceCreateResponse, PriceCreateResponseFromRaw>))]
public sealed record class PriceCreateResponse : JsonModel
{
    /// <summary>
    /// The prices created by this request, in request order.
    /// </summary>
    public required IReadOnlyList<Models::Price> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Models::Price>>("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Models::Price>>(
                "data",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Data)
        {
            item.Validate();
        }
    }

    public PriceCreateResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PriceCreateResponse(PriceCreateResponse priceCreateResponse)
        : base(priceCreateResponse) { }
#pragma warning restore CS8618

    public PriceCreateResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PriceCreateResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PriceCreateResponseFromRaw.FromRawUnchecked"/>
    public static PriceCreateResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public PriceCreateResponse(IReadOnlyList<Models::Price> data)
        : this()
    {
        this.Data = data;
    }
}

class PriceCreateResponseFromRaw : IFromRawJson<PriceCreateResponse>
{
    /// <inheritdoc/>
    public PriceCreateResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PriceCreateResponse.FromRawUnchecked(rawData);
}
