using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Customers.PaymentGatewayConnections;

namespace Orb.Services.Customers;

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
    public async Task<CustomerPaymentGatewayConnection> Create(
        PaymentGatewayConnectionCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<CustomerPaymentGatewayConnection> Create(
        string customerID,
        PaymentGatewayConnectionCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { CustomerID = customerID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<CustomerPaymentGatewayConnection> Update(
        PaymentGatewayConnectionUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Update(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<CustomerPaymentGatewayConnection> Update(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(
            parameters with
            {
                PaymentGatewayConnectionID = paymentGatewayConnectionID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<PaymentGatewayConnectionListResponse> List(
        PaymentGatewayConnectionListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<PaymentGatewayConnectionListResponse> List(
        string customerID,
        PaymentGatewayConnectionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { CustomerID = customerID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<CustomerPaymentGatewayConnection> Delete(
        PaymentGatewayConnectionDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Delete(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<CustomerPaymentGatewayConnection> Delete(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Delete(
            parameters with
            {
                PaymentGatewayConnectionID = paymentGatewayConnectionID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<CustomerPaymentGatewayConnection> CreateByExternalID(
        PaymentGatewayConnectionCreateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.CreateByExternalID(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<CustomerPaymentGatewayConnection> CreateByExternalID(
        string externalCustomerID,
        PaymentGatewayConnectionCreateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.CreateByExternalID(
            parameters with
            {
                ExternalCustomerID = externalCustomerID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<CustomerPaymentGatewayConnection> DeleteByExternalID(
        PaymentGatewayConnectionDeleteByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.DeleteByExternalID(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<CustomerPaymentGatewayConnection> DeleteByExternalID(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionDeleteByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.DeleteByExternalID(
            parameters with
            {
                PaymentGatewayConnectionID = paymentGatewayConnectionID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<PaymentGatewayConnectionListByExternalIDResponse> ListByExternalID(
        PaymentGatewayConnectionListByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.ListByExternalID(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<PaymentGatewayConnectionListByExternalIDResponse> ListByExternalID(
        string externalCustomerID,
        PaymentGatewayConnectionListByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.ListByExternalID(
            parameters with
            {
                ExternalCustomerID = externalCustomerID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<CustomerPaymentGatewayConnection> UpdateByExternalID(
        PaymentGatewayConnectionUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.UpdateByExternalID(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<CustomerPaymentGatewayConnection> UpdateByExternalID(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.UpdateByExternalID(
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
    public async Task<HttpResponse<CustomerPaymentGatewayConnection>> Create(
        PaymentGatewayConnectionCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.CustomerID == null)
        {
            throw new OrbInvalidDataException("'parameters.CustomerID' cannot be null");
        }

        HttpRequest<PaymentGatewayConnectionCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var customerPaymentGatewayConnection = await response
                    .Deserialize<CustomerPaymentGatewayConnection>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    customerPaymentGatewayConnection.Validate();
                }
                return customerPaymentGatewayConnection;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<CustomerPaymentGatewayConnection>> Create(
        string customerID,
        PaymentGatewayConnectionCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Create(parameters with { CustomerID = customerID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<CustomerPaymentGatewayConnection>> Update(
        PaymentGatewayConnectionUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.PaymentGatewayConnectionID == null)
        {
            throw new OrbInvalidDataException(
                "'parameters.PaymentGatewayConnectionID' cannot be null"
            );
        }

        HttpRequest<PaymentGatewayConnectionUpdateParams> request = new()
        {
            Method = HttpMethod.Put,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var customerPaymentGatewayConnection = await response
                    .Deserialize<CustomerPaymentGatewayConnection>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    customerPaymentGatewayConnection.Validate();
                }
                return customerPaymentGatewayConnection;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<CustomerPaymentGatewayConnection>> Update(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(
            parameters with
            {
                PaymentGatewayConnectionID = paymentGatewayConnectionID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<PaymentGatewayConnectionListResponse>> List(
        PaymentGatewayConnectionListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.CustomerID == null)
        {
            throw new OrbInvalidDataException("'parameters.CustomerID' cannot be null");
        }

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
                var paymentGatewayConnections = await response
                    .Deserialize<PaymentGatewayConnectionListResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    paymentGatewayConnections.Validate();
                }
                return paymentGatewayConnections;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<PaymentGatewayConnectionListResponse>> List(
        string customerID,
        PaymentGatewayConnectionListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { CustomerID = customerID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<CustomerPaymentGatewayConnection>> Delete(
        PaymentGatewayConnectionDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.PaymentGatewayConnectionID == null)
        {
            throw new OrbInvalidDataException(
                "'parameters.PaymentGatewayConnectionID' cannot be null"
            );
        }

        HttpRequest<PaymentGatewayConnectionDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var customerPaymentGatewayConnection = await response
                    .Deserialize<CustomerPaymentGatewayConnection>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    customerPaymentGatewayConnection.Validate();
                }
                return customerPaymentGatewayConnection;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<CustomerPaymentGatewayConnection>> Delete(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionDeleteParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Delete(
            parameters with
            {
                PaymentGatewayConnectionID = paymentGatewayConnectionID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<CustomerPaymentGatewayConnection>> CreateByExternalID(
        PaymentGatewayConnectionCreateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ExternalCustomerID == null)
        {
            throw new OrbInvalidDataException("'parameters.ExternalCustomerID' cannot be null");
        }

        HttpRequest<PaymentGatewayConnectionCreateByExternalIDParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var customerPaymentGatewayConnection = await response
                    .Deserialize<CustomerPaymentGatewayConnection>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    customerPaymentGatewayConnection.Validate();
                }
                return customerPaymentGatewayConnection;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<CustomerPaymentGatewayConnection>> CreateByExternalID(
        string externalCustomerID,
        PaymentGatewayConnectionCreateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.CreateByExternalID(
            parameters with
            {
                ExternalCustomerID = externalCustomerID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<CustomerPaymentGatewayConnection>> DeleteByExternalID(
        PaymentGatewayConnectionDeleteByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.PaymentGatewayConnectionID == null)
        {
            throw new OrbInvalidDataException(
                "'parameters.PaymentGatewayConnectionID' cannot be null"
            );
        }

        HttpRequest<PaymentGatewayConnectionDeleteByExternalIDParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var customerPaymentGatewayConnection = await response
                    .Deserialize<CustomerPaymentGatewayConnection>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    customerPaymentGatewayConnection.Validate();
                }
                return customerPaymentGatewayConnection;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<CustomerPaymentGatewayConnection>> DeleteByExternalID(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionDeleteByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.DeleteByExternalID(
            parameters with
            {
                PaymentGatewayConnectionID = paymentGatewayConnectionID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<
        HttpResponse<PaymentGatewayConnectionListByExternalIDResponse>
    > ListByExternalID(
        PaymentGatewayConnectionListByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ExternalCustomerID == null)
        {
            throw new OrbInvalidDataException("'parameters.ExternalCustomerID' cannot be null");
        }

        HttpRequest<PaymentGatewayConnectionListByExternalIDParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var deserializedResponse = await response
                    .Deserialize<PaymentGatewayConnectionListByExternalIDResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    deserializedResponse.Validate();
                }
                return deserializedResponse;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<PaymentGatewayConnectionListByExternalIDResponse>> ListByExternalID(
        string externalCustomerID,
        PaymentGatewayConnectionListByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.ListByExternalID(
            parameters with
            {
                ExternalCustomerID = externalCustomerID,
            },
            cancellationToken
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<CustomerPaymentGatewayConnection>> UpdateByExternalID(
        PaymentGatewayConnectionUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.PaymentGatewayConnectionID == null)
        {
            throw new OrbInvalidDataException(
                "'parameters.PaymentGatewayConnectionID' cannot be null"
            );
        }

        HttpRequest<PaymentGatewayConnectionUpdateByExternalIDParams> request = new()
        {
            Method = HttpMethod.Put,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var customerPaymentGatewayConnection = await response
                    .Deserialize<CustomerPaymentGatewayConnection>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    customerPaymentGatewayConnection.Validate();
                }
                return customerPaymentGatewayConnection;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<CustomerPaymentGatewayConnection>> UpdateByExternalID(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.UpdateByExternalID(
            parameters with
            {
                PaymentGatewayConnectionID = paymentGatewayConnectionID,
            },
            cancellationToken
        );
    }
}
