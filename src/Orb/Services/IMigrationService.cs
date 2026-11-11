using System;
using Orb.Core;
using Migrations = Orb.Services.Migrations;

namespace Orb.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IMigrationService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IMigrationServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IMigrationService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Migrations::ISubscriptionService Subscriptions { get; }
}

/// <summary>
/// A view of <see cref="IMigrationService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IMigrationServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IMigrationServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Migrations::ISubscriptionServiceWithRawResponse Subscriptions { get; }
}
