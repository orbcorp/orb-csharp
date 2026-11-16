using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Plans;
using Orb.Models.Plans.ExternalPlanID.Draft;
using Draft = Orb.Models.Plans.Draft;

namespace Orb.Services.Plans.ExternalPlanID;

/// <inheritdoc/>
public sealed class DraftService : IDraftService
{
    readonly Lazy<IDraftServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IDraftServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IOrbClient _client;

    /// <inheritdoc/>
    public IDraftService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new DraftService(this._client.WithOptions(modifier));
    }

    public DraftService(IOrbClient client)
    {
        _client = client;

        _withRawResponse = new(() => new DraftServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public Task Discard(
        DraftDiscardParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.WithRawResponse.Discard(parameters, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task Discard(
        string externalPlanID,
        DraftDiscardParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        await this.Discard(parameters with { ExternalPlanID = externalPlanID }, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<Draft::PlanVersionDraft> Fetch(
        DraftFetchParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Fetch(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<Draft::PlanVersionDraft> Fetch(
        string externalPlanID,
        DraftFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Fetch(parameters with { ExternalPlanID = externalPlanID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<PlanVersion> Publish(
        DraftPublishParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Publish(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<PlanVersion> Publish(
        string externalPlanID,
        DraftPublishParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Publish(parameters with { ExternalPlanID = externalPlanID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Draft::PlanVersionDraft> Save(
        DraftSaveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Save(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<Draft::PlanVersionDraft> Save(
        string externalPlanID,
        DraftSaveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Save(parameters with { ExternalPlanID = externalPlanID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class DraftServiceWithRawResponse : IDraftServiceWithRawResponse
{
    readonly IOrbClientWithRawResponse _client;

    /// <inheritdoc/>
    public IDraftServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new DraftServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public DraftServiceWithRawResponse(IOrbClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Discard(
        DraftDiscardParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ExternalPlanID == null)
        {
            throw new OrbInvalidDataException("'parameters.ExternalPlanID' cannot be null");
        }

        HttpRequest<DraftDiscardParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
        };
        return this._client.Execute(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Discard(
        string externalPlanID,
        DraftDiscardParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Discard(parameters with { ExternalPlanID = externalPlanID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Draft::PlanVersionDraft>> Fetch(
        DraftFetchParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ExternalPlanID == null)
        {
            throw new OrbInvalidDataException("'parameters.ExternalPlanID' cannot be null");
        }

        HttpRequest<DraftFetchParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var planVersionDraft = await response
                    .Deserialize<Draft::PlanVersionDraft>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    planVersionDraft.Validate();
                }
                return planVersionDraft;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<Draft::PlanVersionDraft>> Fetch(
        string externalPlanID,
        DraftFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Fetch(parameters with { ExternalPlanID = externalPlanID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<PlanVersion>> Publish(
        DraftPublishParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ExternalPlanID == null)
        {
            throw new OrbInvalidDataException("'parameters.ExternalPlanID' cannot be null");
        }

        HttpRequest<DraftPublishParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var planVersion = await response
                    .Deserialize<PlanVersion>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    planVersion.Validate();
                }
                return planVersion;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<PlanVersion>> Publish(
        string externalPlanID,
        DraftPublishParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Publish(parameters with { ExternalPlanID = externalPlanID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Draft::PlanVersionDraft>> Save(
        DraftSaveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ExternalPlanID == null)
        {
            throw new OrbInvalidDataException("'parameters.ExternalPlanID' cannot be null");
        }

        HttpRequest<DraftSaveParams> request = new()
        {
            Method = HttpMethod.Put,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var planVersionDraft = await response
                    .Deserialize<Draft::PlanVersionDraft>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    planVersionDraft.Validate();
                }
                return planVersionDraft;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<Draft::PlanVersionDraft>> Save(
        string externalPlanID,
        DraftSaveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Save(parameters with { ExternalPlanID = externalPlanID }, cancellationToken);
    }
}
