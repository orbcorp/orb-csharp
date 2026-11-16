using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Plans;
using Plans = Orb.Services.Plans;

namespace Orb.Services;

/// <inheritdoc/>
public sealed class PlanService : IPlanService
{
    readonly Lazy<IPlanServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IPlanServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IOrbClient _client;

    /// <inheritdoc/>
    public IPlanService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new PlanService(this._client.WithOptions(modifier));
    }

    public PlanService(IOrbClient client)
    {
        _client = client;

        _withRawResponse = new(() => new PlanServiceWithRawResponse(client.WithRawResponse));
        _externalPlanID = new(() => new Plans::ExternalPlanIDService(client));
        _draft = new(() => new Plans::DraftService(client));
        _migrations = new(() => new Plans::MigrationService(client));
    }

    readonly Lazy<Plans::IExternalPlanIDService> _externalPlanID;
    public Plans::IExternalPlanIDService ExternalPlanID
    {
        get { return _externalPlanID.Value; }
    }

    readonly Lazy<Plans::IDraftService> _draft;
    public Plans::IDraftService Draft
    {
        get { return _draft.Value; }
    }

    readonly Lazy<Plans::IMigrationService> _migrations;
    public Plans::IMigrationService Migrations
    {
        get { return _migrations.Value; }
    }

    /// <inheritdoc/>
    public async Task<Plan> Create(
        PlanCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<Plan> Update(
        PlanUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Update(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<Plan> Update(
        string planID,
        PlanUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { PlanID = planID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<PlanListPage> List(
        PlanListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<PlanVersion> CreatePlanVersion(
        PlanCreatePlanVersionParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.CreatePlanVersion(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<PlanVersion> CreatePlanVersion(
        string planID,
        PlanCreatePlanVersionParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.CreatePlanVersion(parameters with { PlanID = planID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Plan> Fetch(
        PlanFetchParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Fetch(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<Plan> Fetch(
        string planID,
        PlanFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Fetch(parameters with { PlanID = planID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<PlanVersion> FetchPlanVersion(
        PlanFetchPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.FetchPlanVersion(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<PlanVersion> FetchPlanVersion(
        string version,
        PlanFetchPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.FetchPlanVersion(parameters with { Version = version }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<Plan> SetDefaultPlanVersion(
        PlanSetDefaultPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.SetDefaultPlanVersion(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<Plan> SetDefaultPlanVersion(
        string planID,
        PlanSetDefaultPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.SetDefaultPlanVersion(parameters with { PlanID = planID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class PlanServiceWithRawResponse : IPlanServiceWithRawResponse
{
    readonly IOrbClientWithRawResponse _client;

    /// <inheritdoc/>
    public IPlanServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new PlanServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public PlanServiceWithRawResponse(IOrbClientWithRawResponse client)
    {
        _client = client;

        _externalPlanID = new(() => new Plans::ExternalPlanIDServiceWithRawResponse(client));
        _draft = new(() => new Plans::DraftServiceWithRawResponse(client));
        _migrations = new(() => new Plans::MigrationServiceWithRawResponse(client));
    }

    readonly Lazy<Plans::IExternalPlanIDServiceWithRawResponse> _externalPlanID;
    public Plans::IExternalPlanIDServiceWithRawResponse ExternalPlanID
    {
        get { return _externalPlanID.Value; }
    }

    readonly Lazy<Plans::IDraftServiceWithRawResponse> _draft;
    public Plans::IDraftServiceWithRawResponse Draft
    {
        get { return _draft.Value; }
    }

    readonly Lazy<Plans::IMigrationServiceWithRawResponse> _migrations;
    public Plans::IMigrationServiceWithRawResponse Migrations
    {
        get { return _migrations.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Plan>> Create(
        PlanCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        HttpRequest<PlanCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var plan = await response.Deserialize<Plan>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    plan.Validate();
                }
                return plan;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Plan>> Update(
        PlanUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.PlanID == null)
        {
            throw new OrbInvalidDataException("'parameters.PlanID' cannot be null");
        }

        HttpRequest<PlanUpdateParams> request = new()
        {
            Method = HttpMethod.Put,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var plan = await response.Deserialize<Plan>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    plan.Validate();
                }
                return plan;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<Plan>> Update(
        string planID,
        PlanUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(parameters with { PlanID = planID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<PlanListPage>> List(
        PlanListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<PlanListParams> request = new()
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
                    .Deserialize<PlanListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new PlanListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<PlanVersion>> CreatePlanVersion(
        PlanCreatePlanVersionParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.PlanID == null)
        {
            throw new OrbInvalidDataException("'parameters.PlanID' cannot be null");
        }

        HttpRequest<PlanCreatePlanVersionParams> request = new()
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
    public Task<HttpResponse<PlanVersion>> CreatePlanVersion(
        string planID,
        PlanCreatePlanVersionParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.CreatePlanVersion(parameters with { PlanID = planID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Plan>> Fetch(
        PlanFetchParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.PlanID == null)
        {
            throw new OrbInvalidDataException("'parameters.PlanID' cannot be null");
        }

        HttpRequest<PlanFetchParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var plan = await response.Deserialize<Plan>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    plan.Validate();
                }
                return plan;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<Plan>> Fetch(
        string planID,
        PlanFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Fetch(parameters with { PlanID = planID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<PlanVersion>> FetchPlanVersion(
        PlanFetchPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.Version == null)
        {
            throw new OrbInvalidDataException("'parameters.Version' cannot be null");
        }

        HttpRequest<PlanFetchPlanVersionParams> request = new()
        {
            Method = HttpMethod.Get,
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
    public Task<HttpResponse<PlanVersion>> FetchPlanVersion(
        string version,
        PlanFetchPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.FetchPlanVersion(parameters with { Version = version }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<Plan>> SetDefaultPlanVersion(
        PlanSetDefaultPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.PlanID == null)
        {
            throw new OrbInvalidDataException("'parameters.PlanID' cannot be null");
        }

        HttpRequest<PlanSetDefaultPlanVersionParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var plan = await response.Deserialize<Plan>(token).ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    plan.Validate();
                }
                return plan;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<Plan>> SetDefaultPlanVersion(
        string planID,
        PlanSetDefaultPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.SetDefaultPlanVersion(parameters with { PlanID = planID }, cancellationToken);
    }
}
