using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.DimensionalPriceGroups.Prices;

namespace Orb.Services.DimensionalPriceGroups;

/// <inheritdoc/>
public sealed class PriceService : IPriceService
{
    readonly Lazy<IPriceServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IPriceServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IOrbClient _client;

    /// <inheritdoc/>
    public IPriceService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new PriceService(this._client.WithOptions(modifier));
    }

    public PriceService(IOrbClient client)
    {
        _client = client;

        _withRawResponse = new(() => new PriceServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<PriceCreateResponse> Create(
        PriceCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<PriceCreateResponse> Create(
        string dimensionalPriceGroupID,
        PriceCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(
            parameters with
            {
                DimensionalPriceGroupID = dimensionalPriceGroupID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<PriceListPage> List(
        PriceListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<PriceListPage> List(
        string dimensionalPriceGroupID,
        PriceListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(
            parameters with
            {
                DimensionalPriceGroupID = dimensionalPriceGroupID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class PriceServiceWithRawResponse : IPriceServiceWithRawResponse
{
    readonly IOrbClientWithRawResponse _client;

    /// <inheritdoc/>
    public IPriceServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new PriceServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public PriceServiceWithRawResponse(IOrbClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<PriceCreateResponse>> Create(
        PriceCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.DimensionalPriceGroupID == null)
        {
            throw new OrbInvalidDataException(
                "'parameters.DimensionalPriceGroupID' cannot be null"
            );
        }

        HttpRequest<PriceCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var price = await response
                    .Deserialize<PriceCreateResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    price.Validate();
                }
                return price;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<PriceCreateResponse>> Create(
        string dimensionalPriceGroupID,
        PriceCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(
            parameters with
            {
                DimensionalPriceGroupID = dimensionalPriceGroupID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<PriceListPage>> List(
        PriceListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.DimensionalPriceGroupID == null)
        {
            throw new OrbInvalidDataException(
                "'parameters.DimensionalPriceGroupID' cannot be null"
            );
        }

        HttpRequest<PriceListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var page = await response
                    .Deserialize<PriceListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new PriceListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<PriceListPage>> List(
        string dimensionalPriceGroupID,
        PriceListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(
            parameters with
            {
                DimensionalPriceGroupID = dimensionalPriceGroupID,
            },
            cancellationToken
        );
    }
}
