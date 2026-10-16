using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.WebhookEndpoints;

namespace Orb.Services;

/// <inheritdoc/>
public sealed class WebhookEndpointService : IWebhookEndpointService
{
    readonly Lazy<IWebhookEndpointServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IWebhookEndpointServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IOrbClient _client;

    /// <inheritdoc/>
    public IWebhookEndpointService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new WebhookEndpointService(this._client.WithOptions(modifier));
    }

    public WebhookEndpointService(IOrbClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new WebhookEndpointServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<WebhookEndpointWithSecret> Create(
        WebhookEndpointCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<WebhookEndpoint> Retrieve(
        WebhookEndpointRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Retrieve(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<WebhookEndpoint> Retrieve(
        string webhookEndpointID,
        WebhookEndpointRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                WebhookEndpointID = webhookEndpointID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<WebhookEndpoint> Update(
        WebhookEndpointUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Update(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<WebhookEndpoint> Update(
        string webhookEndpointID,
        WebhookEndpointUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(
            parameters with
            {
                WebhookEndpointID = webhookEndpointID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<WebhookEndpointListPage> List(
        WebhookEndpointListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task Delete(
        WebhookEndpointDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.WithRawResponse.Delete(parameters, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task Delete(
        string webhookEndpointID,
        WebhookEndpointDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        await this.Delete(
                parameters with
                {
                    WebhookEndpointID = webhookEndpointID,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<WebhookEndpoint> Disable(
        WebhookEndpointDisableParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Disable(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<WebhookEndpoint> Disable(
        string webhookEndpointID,
        WebhookEndpointDisableParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Disable(
            parameters with
            {
                WebhookEndpointID = webhookEndpointID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<WebhookEndpoint> Enable(
        WebhookEndpointEnableParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Enable(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<WebhookEndpoint> Enable(
        string webhookEndpointID,
        WebhookEndpointEnableParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Enable(
            parameters with
            {
                WebhookEndpointID = webhookEndpointID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class WebhookEndpointServiceWithRawResponse : IWebhookEndpointServiceWithRawResponse
{
    readonly IOrbClientWithRawResponse _client;

    /// <inheritdoc/>
    public IWebhookEndpointServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new WebhookEndpointServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public WebhookEndpointServiceWithRawResponse(IOrbClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<WebhookEndpointWithSecret>> Create(
        WebhookEndpointCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        HttpRequest<WebhookEndpointCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var webhookEndpointWithSecret = await response
                    .Deserialize<WebhookEndpointWithSecret>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    webhookEndpointWithSecret.Validate();
                }
                return webhookEndpointWithSecret;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<WebhookEndpoint>> Retrieve(
        WebhookEndpointRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.WebhookEndpointID == null)
        {
            throw new OrbInvalidDataException("'parameters.WebhookEndpointID' cannot be null");
        }

        HttpRequest<WebhookEndpointRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var webhookEndpoint = await response
                    .Deserialize<WebhookEndpoint>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    webhookEndpoint.Validate();
                }
                return webhookEndpoint;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<WebhookEndpoint>> Retrieve(
        string webhookEndpointID,
        WebhookEndpointRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                WebhookEndpointID = webhookEndpointID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<WebhookEndpoint>> Update(
        WebhookEndpointUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.WebhookEndpointID == null)
        {
            throw new OrbInvalidDataException("'parameters.WebhookEndpointID' cannot be null");
        }

        HttpRequest<WebhookEndpointUpdateParams> request = new()
        {
            Method = HttpMethod.Put,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var webhookEndpoint = await response
                    .Deserialize<WebhookEndpoint>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    webhookEndpoint.Validate();
                }
                return webhookEndpoint;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<WebhookEndpoint>> Update(
        string webhookEndpointID,
        WebhookEndpointUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Update(
            parameters with
            {
                WebhookEndpointID = webhookEndpointID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<WebhookEndpointListPage>> List(
        WebhookEndpointListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<WebhookEndpointListParams> request = new()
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
                    .Deserialize<WebhookEndpointListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new WebhookEndpointListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Delete(
        WebhookEndpointDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.WebhookEndpointID == null)
        {
            throw new OrbInvalidDataException("'parameters.WebhookEndpointID' cannot be null");
        }

        HttpRequest<WebhookEndpointDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
        };
        return this._client.Execute(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Delete(
        string webhookEndpointID,
        WebhookEndpointDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Delete(
            parameters with
            {
                WebhookEndpointID = webhookEndpointID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<WebhookEndpoint>> Disable(
        WebhookEndpointDisableParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.WebhookEndpointID == null)
        {
            throw new OrbInvalidDataException("'parameters.WebhookEndpointID' cannot be null");
        }

        HttpRequest<WebhookEndpointDisableParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var webhookEndpoint = await response
                    .Deserialize<WebhookEndpoint>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    webhookEndpoint.Validate();
                }
                return webhookEndpoint;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<WebhookEndpoint>> Disable(
        string webhookEndpointID,
        WebhookEndpointDisableParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Disable(
            parameters with
            {
                WebhookEndpointID = webhookEndpointID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<WebhookEndpoint>> Enable(
        WebhookEndpointEnableParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.WebhookEndpointID == null)
        {
            throw new OrbInvalidDataException("'parameters.WebhookEndpointID' cannot be null");
        }

        HttpRequest<WebhookEndpointEnableParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var webhookEndpoint = await response
                    .Deserialize<WebhookEndpoint>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    webhookEndpoint.Validate();
                }
                return webhookEndpoint;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<WebhookEndpoint>> Enable(
        string webhookEndpointID,
        WebhookEndpointEnableParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Enable(
            parameters with
            {
                WebhookEndpointID = webhookEndpointID,
            },
            cancellationToken
        );
    }
}
