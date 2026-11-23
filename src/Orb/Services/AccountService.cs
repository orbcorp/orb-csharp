using System;
using Orb.Core;
using Orb.Services.Account;

namespace Orb.Services;

/// <inheritdoc/>
public sealed class AccountService : IAccountService
{
    readonly Lazy<IAccountServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IAccountServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IOrbClient _client;

    /// <inheritdoc/>
    public IAccountService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new AccountService(this._client.WithOptions(modifier));
    }

    public AccountService(IOrbClient client)
    {
        _client = client;

        _withRawResponse = new(() => new AccountServiceWithRawResponse(client.WithRawResponse));
        _billingEntities = new(() => new BillingEntityService(client));
        _paymentGatewayConnections = new(() => new PaymentGatewayConnectionService(client));
    }

    readonly Lazy<IBillingEntityService> _billingEntities;
    public IBillingEntityService BillingEntities
    {
        get { return _billingEntities.Value; }
    }

    readonly Lazy<IPaymentGatewayConnectionService> _paymentGatewayConnections;
    public IPaymentGatewayConnectionService PaymentGatewayConnections
    {
        get { return _paymentGatewayConnections.Value; }
    }
}

/// <inheritdoc/>
public sealed class AccountServiceWithRawResponse : IAccountServiceWithRawResponse
{
    readonly IOrbClientWithRawResponse _client;

    /// <inheritdoc/>
    public IAccountServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new AccountServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public AccountServiceWithRawResponse(IOrbClientWithRawResponse client)
    {
        _client = client;

        _billingEntities = new(() => new BillingEntityServiceWithRawResponse(client));
        _paymentGatewayConnections = new(() =>
            new PaymentGatewayConnectionServiceWithRawResponse(client)
        );
    }

    readonly Lazy<IBillingEntityServiceWithRawResponse> _billingEntities;
    public IBillingEntityServiceWithRawResponse BillingEntities
    {
        get { return _billingEntities.Value; }
    }

    readonly Lazy<IPaymentGatewayConnectionServiceWithRawResponse> _paymentGatewayConnections;
    public IPaymentGatewayConnectionServiceWithRawResponse PaymentGatewayConnections
    {
        get { return _paymentGatewayConnections.Value; }
    }
}
