using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Account.PaymentGatewayConnections;

namespace Orb.Services.Account;

/// <inheritdoc/>
public sealed class PaymentGatewayConnectionService : IPaymentGatewayConnectionService
{
    readonly Lazy<IPaymentGatewayConnectionServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IPaymentGatewayConnectionServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IOrbClient _client;

    /// <inheritdoc/>
    public IPaymentGatewayConnectionService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new PaymentGatewayConnectionService(this._client.WithOptions(modifier));
    }

    public PaymentGatewayConnectionService(IOrbClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new PaymentGatewayConnectionServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<PaymentGatewayConnectionListPage> List(
        PaymentGatewayConnectionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<PaymentGatewayConnection> Fetch(
        PaymentGatewayConnectionFetchParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Fetch(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<PaymentGatewayConnection> Fetch(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Fetch(
            parameters with
            {
                PaymentGatewayConnectionID = paymentGatewayConnectionID,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class PaymentGatewayConnectionServiceWithRawResponse
    : IPaymentGatewayConnectionServiceWithRawResponse
{
    readonly IOrbClientWithRawResponse _client;

    /// <inheritdoc/>
    public IPaymentGatewayConnectionServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new PaymentGatewayConnectionServiceWithRawResponse(
            this._client.WithOptions(modifier)
        );
    }

    public PaymentGatewayConnectionServiceWithRawResponse(IOrbClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<PaymentGatewayConnectionListPage>> List(
        PaymentGatewayConnectionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<PaymentGatewayConnectionListParams> request = new()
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
                    .Deserialize<PaymentGatewayConnectionListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new PaymentGatewayConnectionListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<PaymentGatewayConnection>> Fetch(
        PaymentGatewayConnectionFetchParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.PaymentGatewayConnectionID == null)
        {
            throw new OrbInvalidDataException(
                "'parameters.PaymentGatewayConnectionID' cannot be null"
            );
        }

        HttpRequest<PaymentGatewayConnectionFetchParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var paymentGatewayConnection = await response
                    .Deserialize<PaymentGatewayConnection>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    paymentGatewayConnection.Validate();
                }
                return paymentGatewayConnection;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<PaymentGatewayConnection>> Fetch(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Fetch(
            parameters with
            {
                PaymentGatewayConnectionID = paymentGatewayConnectionID,
            },
            cancellationToken
        );
    }
}
