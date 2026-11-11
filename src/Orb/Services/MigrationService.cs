using System;
using Orb.Core;
using Migrations = Orb.Services.Migrations;

namespace Orb.Services;

/// <inheritdoc/>
public sealed class MigrationService : IMigrationService
{
    readonly Lazy<IMigrationServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IMigrationServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IOrbClient _client;

    /// <inheritdoc/>
    public IMigrationService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new MigrationService(this._client.WithOptions(modifier));
    }

    public MigrationService(IOrbClient client)
    {
        _client = client;

        _withRawResponse = new(() => new MigrationServiceWithRawResponse(client.WithRawResponse));
        _subscriptions = new(() => new Migrations::SubscriptionService(client));
    }

    readonly Lazy<Migrations::ISubscriptionService> _subscriptions;
    public Migrations::ISubscriptionService Subscriptions
    {
        get { return _subscriptions.Value; }
    }
}

/// <inheritdoc/>
public sealed class MigrationServiceWithRawResponse : IMigrationServiceWithRawResponse
{
    readonly IOrbClientWithRawResponse _client;

    /// <inheritdoc/>
    public IMigrationServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new MigrationServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public MigrationServiceWithRawResponse(IOrbClientWithRawResponse client)
    {
        _client = client;

        _subscriptions = new(() => new Migrations::SubscriptionServiceWithRawResponse(client));
    }

    readonly Lazy<Migrations::ISubscriptionServiceWithRawResponse> _subscriptions;
    public Migrations::ISubscriptionServiceWithRawResponse Subscriptions
    {
        get { return _subscriptions.Value; }
    }
}
