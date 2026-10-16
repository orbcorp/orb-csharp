using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;

namespace Orb.Models.WebhookEndpoints;

[JsonConverter(
    typeof(JsonModelConverter<
        WebhookEndpointListPageResponse,
        WebhookEndpointListPageResponseFromRaw
    >)
)]
public sealed record class WebhookEndpointListPageResponse : JsonModel
{
    public required IReadOnlyList<WebhookEndpoint> Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<WebhookEndpoint>>("data");
        }
        init
        {
            this._rawData.Set<ImmutableArray<WebhookEndpoint>>(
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

    public WebhookEndpointListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public WebhookEndpointListPageResponse(
        WebhookEndpointListPageResponse webhookEndpointListPageResponse
    )
        : base(webhookEndpointListPageResponse) { }
#pragma warning restore CS8618

    public WebhookEndpointListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    WebhookEndpointListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="WebhookEndpointListPageResponseFromRaw.FromRawUnchecked"/>
    public static WebhookEndpointListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class WebhookEndpointListPageResponseFromRaw : IFromRawJson<WebhookEndpointListPageResponse>
{
    /// <inheritdoc/>
    public WebhookEndpointListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => WebhookEndpointListPageResponse.FromRawUnchecked(rawData);
}
