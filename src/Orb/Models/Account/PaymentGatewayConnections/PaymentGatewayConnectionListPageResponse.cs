using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;

namespace Orb.Models.Account.PaymentGatewayConnections;

[JsonConverter(
    typeof(JsonModelConverter<
        PaymentGatewayConnectionListPageResponse,
        PaymentGatewayConnectionListPageResponseFromRaw
    >)
)]
public sealed record class PaymentGatewayConnectionListPageResponse : JsonModel
{
    public required IReadOnlyList<PaymentGatewayConnection> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<PaymentGatewayConnection>>("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<PaymentGatewayConnection>>(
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

    public PaymentGatewayConnectionListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentGatewayConnectionListPageResponse(
        PaymentGatewayConnectionListPageResponse paymentGatewayConnectionListPageResponse
    )
        : base(paymentGatewayConnectionListPageResponse) { }
#pragma warning restore CS8618

    public PaymentGatewayConnectionListPageResponse(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentGatewayConnectionListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PaymentGatewayConnectionListPageResponseFromRaw.FromRawUnchecked"/>
    public static PaymentGatewayConnectionListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PaymentGatewayConnectionListPageResponseFromRaw
    : IFromRawJson<PaymentGatewayConnectionListPageResponse>
{
    /// <inheritdoc/>
    public PaymentGatewayConnectionListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PaymentGatewayConnectionListPageResponse.FromRawUnchecked(rawData);
}
