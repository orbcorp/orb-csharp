using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Account.BillingEntities;

namespace Orb.Services.Account;

/// <inheritdoc/>
public sealed class BillingEntityService : IBillingEntityService
{
    readonly Lazy<IBillingEntityServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IBillingEntityServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IOrbClient _client;

    /// <inheritdoc/>
    public IBillingEntityService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new BillingEntityService(this._client.WithOptions(modifier));
    }

    public BillingEntityService(IOrbClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new BillingEntityServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<BillingEntity> Create(
        BillingEntityCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BillingEntity> Update(
        BillingEntityUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Update(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BillingEntity> Update(
        string billingEntityID,
        BillingEntityUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(
            parameters with
            {
                BillingEntityID = billingEntityID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<BillingEntityListPage> List(
        BillingEntityListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<BillingEntity> Archive(
        BillingEntityArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Archive(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BillingEntity> Archive(
        string billingEntityID,
        BillingEntityArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(
            parameters with
            {
                BillingEntityID = billingEntityID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<BillingEntity> ArchiveByExternalID(
        BillingEntityArchiveByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.ArchiveByExternalID(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BillingEntity> ArchiveByExternalID(
        string externalBillingEntityID,
        BillingEntityArchiveByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.ArchiveByExternalID(
            parameters with
            {
                ExternalBillingEntityID = externalBillingEntityID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<BillingEntity> Fetch(
        BillingEntityFetchParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Fetch(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BillingEntity> Fetch(
        string billingEntityID,
        BillingEntityFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Fetch(parameters with { BillingEntityID = billingEntityID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BillingEntity> FetchByExternalID(
        BillingEntityFetchByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.FetchByExternalID(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BillingEntity> FetchByExternalID(
        string externalBillingEntityID,
        BillingEntityFetchByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.FetchByExternalID(
            parameters with
            {
                ExternalBillingEntityID = externalBillingEntityID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<BillingEntity> Unarchive(
        BillingEntityUnarchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Unarchive(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BillingEntity> Unarchive(
        string billingEntityID,
        BillingEntityUnarchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Unarchive(
            parameters with
            {
                BillingEntityID = billingEntityID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<BillingEntity> UnarchiveByExternalID(
        BillingEntityUnarchiveByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.UnarchiveByExternalID(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BillingEntity> UnarchiveByExternalID(
        string externalBillingEntityID,
        BillingEntityUnarchiveByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.UnarchiveByExternalID(
            parameters with
            {
                ExternalBillingEntityID = externalBillingEntityID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<BillingEntity> UpdateByExternalID(
        BillingEntityUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.UpdateByExternalID(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BillingEntity> UpdateByExternalID(
        string externalBillingEntityID,
        BillingEntityUpdateByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.UpdateByExternalID(
            parameters with
            {
                ExternalBillingEntityID = externalBillingEntityID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class BillingEntityServiceWithRawResponse : IBillingEntityServiceWithRawResponse
{
    readonly IOrbClientWithRawResponse _client;

    /// <inheritdoc/>
    public IBillingEntityServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new BillingEntityServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public BillingEntityServiceWithRawResponse(IOrbClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BillingEntity>> Create(
        BillingEntityCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        HttpRequest<BillingEntityCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var billingEntity = await response
                    .Deserialize<BillingEntity>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    billingEntity.Validate();
                }
                return billingEntity;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BillingEntity>> Update(
        BillingEntityUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.BillingEntityID == null)
        {
            throw new OrbInvalidDataException("'parameters.BillingEntityID' cannot be null");
        }

        HttpRequest<BillingEntityUpdateParams> request = new()
        {
            Method = HttpMethod.Put,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var billingEntity = await response
                    .Deserialize<BillingEntity>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    billingEntity.Validate();
                }
                return billingEntity;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BillingEntity>> Update(
        string billingEntityID,
        BillingEntityUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(
            parameters with
            {
                BillingEntityID = billingEntityID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BillingEntityListPage>> List(
        BillingEntityListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<BillingEntityListParams> request = new()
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
                    .Deserialize<BillingEntityListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new BillingEntityListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BillingEntity>> Archive(
        BillingEntityArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.BillingEntityID == null)
        {
            throw new OrbInvalidDataException("'parameters.BillingEntityID' cannot be null");
        }

        HttpRequest<BillingEntityArchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var billingEntity = await response
                    .Deserialize<BillingEntity>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    billingEntity.Validate();
                }
                return billingEntity;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BillingEntity>> Archive(
        string billingEntityID,
        BillingEntityArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(
            parameters with
            {
                BillingEntityID = billingEntityID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BillingEntity>> ArchiveByExternalID(
        BillingEntityArchiveByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ExternalBillingEntityID == null)
        {
            throw new OrbInvalidDataException(
                "'parameters.ExternalBillingEntityID' cannot be null"
            );
        }

        HttpRequest<BillingEntityArchiveByExternalIDParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var billingEntity = await response
                    .Deserialize<BillingEntity>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    billingEntity.Validate();
                }
                return billingEntity;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BillingEntity>> ArchiveByExternalID(
        string externalBillingEntityID,
        BillingEntityArchiveByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.ArchiveByExternalID(
            parameters with
            {
                ExternalBillingEntityID = externalBillingEntityID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BillingEntity>> Fetch(
        BillingEntityFetchParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.BillingEntityID == null)
        {
            throw new OrbInvalidDataException("'parameters.BillingEntityID' cannot be null");
        }

        HttpRequest<BillingEntityFetchParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var billingEntity = await response
                    .Deserialize<BillingEntity>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    billingEntity.Validate();
                }
                return billingEntity;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BillingEntity>> Fetch(
        string billingEntityID,
        BillingEntityFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Fetch(parameters with { BillingEntityID = billingEntityID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BillingEntity>> FetchByExternalID(
        BillingEntityFetchByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ExternalBillingEntityID == null)
        {
            throw new OrbInvalidDataException(
                "'parameters.ExternalBillingEntityID' cannot be null"
            );
        }

        HttpRequest<BillingEntityFetchByExternalIDParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var billingEntity = await response
                    .Deserialize<BillingEntity>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    billingEntity.Validate();
                }
                return billingEntity;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BillingEntity>> FetchByExternalID(
        string externalBillingEntityID,
        BillingEntityFetchByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.FetchByExternalID(
            parameters with
            {
                ExternalBillingEntityID = externalBillingEntityID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BillingEntity>> Unarchive(
        BillingEntityUnarchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.BillingEntityID == null)
        {
            throw new OrbInvalidDataException("'parameters.BillingEntityID' cannot be null");
        }

        HttpRequest<BillingEntityUnarchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var billingEntity = await response
                    .Deserialize<BillingEntity>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    billingEntity.Validate();
                }
                return billingEntity;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BillingEntity>> Unarchive(
        string billingEntityID,
        BillingEntityUnarchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Unarchive(
            parameters with
            {
                BillingEntityID = billingEntityID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BillingEntity>> UnarchiveByExternalID(
        BillingEntityUnarchiveByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ExternalBillingEntityID == null)
        {
            throw new OrbInvalidDataException(
                "'parameters.ExternalBillingEntityID' cannot be null"
            );
        }

        HttpRequest<BillingEntityUnarchiveByExternalIDParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var billingEntity = await response
                    .Deserialize<BillingEntity>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    billingEntity.Validate();
                }
                return billingEntity;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BillingEntity>> UnarchiveByExternalID(
        string externalBillingEntityID,
        BillingEntityUnarchiveByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.UnarchiveByExternalID(
            parameters with
            {
                ExternalBillingEntityID = externalBillingEntityID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BillingEntity>> UpdateByExternalID(
        BillingEntityUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ExternalBillingEntityID == null)
        {
            throw new OrbInvalidDataException(
                "'parameters.ExternalBillingEntityID' cannot be null"
            );
        }

        HttpRequest<BillingEntityUpdateByExternalIDParams> request = new()
        {
            Method = HttpMethod.Put,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var billingEntity = await response
                    .Deserialize<BillingEntity>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    billingEntity.Validate();
                }
                return billingEntity;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BillingEntity>> UpdateByExternalID(
        string externalBillingEntityID,
        BillingEntityUpdateByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.UpdateByExternalID(
            parameters with
            {
                ExternalBillingEntityID = externalBillingEntityID,
            },
            cancellationToken
        );
    }
}
