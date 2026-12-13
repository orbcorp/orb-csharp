using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.WebhookEndpoints;

namespace Orb.Services;

/// <summary>
/// A webhook endpoint is an HTTPS URL that Orb sends [webhook events](/integrations-and-exports/webhooks) to.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface IWebhookEndpointService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IWebhookEndpointServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IWebhookEndpointService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// This endpoint creates a webhook endpoint and returns the secret used to sign its
    /// webhook events. The secret isn't returned by any other endpoint. An account can
    /// have at most 20 webhook endpoints by default.
    ///
    /// <para>If `enabled_event_types` is omitted or null, the endpoint is subscribed to
    /// every event type available to the account when it's created. Event types Orb
    /// adds later aren't sent to it until you add them with the update endpoint.</para>
    /// </summary>
    Task<WebhookEndpointWithSecret> Create(
        WebhookEndpointCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a webhook endpoint identified by its ID.
    /// </summary>
    Task<WebhookEndpoint> Retrieve(
        WebhookEndpointRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(WebhookEndpointRetrieveParams, CancellationToken)"/>
    Task<WebhookEndpoint> Retrieve(
        string webhookEndpointID,
        WebhookEndpointRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint updates a webhook endpoint's URL or the event types sent to it.
    /// </summary>
    Task<WebhookEndpoint> Update(
        WebhookEndpointUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(WebhookEndpointUpdateParams, CancellationToken)"/>
    Task<WebhookEndpoint> Update(
        string webhookEndpointID,
        WebhookEndpointUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns the account's webhook endpoints, ordered starting from the
    /// most recently created.
    /// </summary>
    Task<WebhookEndpointListPage> List(
        WebhookEndpointListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint deletes a webhook endpoint. Orb stops sending webhook events to it
    /// immediately.
    /// </summary>
    Task Delete(
        WebhookEndpointDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(WebhookEndpointDeleteParams, CancellationToken)"/>
    Task Delete(
        string webhookEndpointID,
        WebhookEndpointDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint disables a webhook endpoint, so Orb stops sending webhook events
    /// to it until it is enabled again.
    /// </summary>
    Task<WebhookEndpoint> Disable(
        WebhookEndpointDisableParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Disable(WebhookEndpointDisableParams, CancellationToken)"/>
    Task<WebhookEndpoint> Disable(
        string webhookEndpointID,
        WebhookEndpointDisableParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint enables a webhook endpoint, so Orb resumes sending webhook events
    /// to it.
    /// </summary>
    Task<WebhookEndpoint> Enable(
        WebhookEndpointEnableParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Enable(WebhookEndpointEnableParams, CancellationToken)"/>
    Task<WebhookEndpoint> Enable(
        string webhookEndpointID,
        WebhookEndpointEnableParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IWebhookEndpointService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IWebhookEndpointServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IWebhookEndpointServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /webhook_endpoints</c>, but is otherwise the
    /// same as <see cref="IWebhookEndpointService.Create(WebhookEndpointCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookEndpointWithSecret>> Create(
        WebhookEndpointCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /webhook_endpoints/{webhook_endpoint_id}</c>, but is otherwise the
    /// same as <see cref="IWebhookEndpointService.Retrieve(WebhookEndpointRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookEndpoint>> Retrieve(
        WebhookEndpointRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(WebhookEndpointRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<WebhookEndpoint>> Retrieve(
        string webhookEndpointID,
        WebhookEndpointRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /webhook_endpoints/{webhook_endpoint_id}</c>, but is otherwise the
    /// same as <see cref="IWebhookEndpointService.Update(WebhookEndpointUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookEndpoint>> Update(
        WebhookEndpointUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(WebhookEndpointUpdateParams, CancellationToken)"/>
    Task<HttpResponse<WebhookEndpoint>> Update(
        string webhookEndpointID,
        WebhookEndpointUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /webhook_endpoints</c>, but is otherwise the
    /// same as <see cref="IWebhookEndpointService.List(WebhookEndpointListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookEndpointListPage>> List(
        WebhookEndpointListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /webhook_endpoints/{webhook_endpoint_id}</c>, but is otherwise the
    /// same as <see cref="IWebhookEndpointService.Delete(WebhookEndpointDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Delete(
        WebhookEndpointDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(WebhookEndpointDeleteParams, CancellationToken)"/>
    Task<HttpResponse> Delete(
        string webhookEndpointID,
        WebhookEndpointDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /webhook_endpoints/{webhook_endpoint_id}/disable</c>, but is otherwise the
    /// same as <see cref="IWebhookEndpointService.Disable(WebhookEndpointDisableParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookEndpoint>> Disable(
        WebhookEndpointDisableParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Disable(WebhookEndpointDisableParams, CancellationToken)"/>
    Task<HttpResponse<WebhookEndpoint>> Disable(
        string webhookEndpointID,
        WebhookEndpointDisableParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /webhook_endpoints/{webhook_endpoint_id}/enable</c>, but is otherwise the
    /// same as <see cref="IWebhookEndpointService.Enable(WebhookEndpointEnableParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookEndpoint>> Enable(
        WebhookEndpointEnableParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Enable(WebhookEndpointEnableParams, CancellationToken)"/>
    Task<HttpResponse<WebhookEndpoint>> Enable(
        string webhookEndpointID,
        WebhookEndpointEnableParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
