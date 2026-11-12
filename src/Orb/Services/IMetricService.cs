using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.Metrics;

namespace Orb.Services;

/// <summary>
/// The Metric resource represents a calculation of a quantity based on events. Metrics
/// are defined by the query that transforms raw usage events into meaningful values
/// for your customers.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface IMetricService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IMetricServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IMetricService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// This endpoint is used to create a [metric](/core-concepts###metric) using a SQL
    /// string. See [SQL support](/extensibility/advanced-metrics#sql-support) for a
    /// description of constructing SQL queries with examples.
    /// </summary>
    Task<BillableMetric> Create(
        MetricCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint allows you to update the `name`, `description`, `item_id`, and
    /// `metadata` properties on a metric. Fields left out of the request are not
    /// changed, and `name` cannot be empty. If you pass `null` for the metadata value,
    /// it will clear any existing metadata for that metric. Changing `item_id` applies
    /// to prices created on the metric afterwards; existing prices keep the item they
    /// were created with.
    ///
    /// <para>While a metric is in `draft` status, its `sql` can also be changed. Use
    /// [publish metric](/api-reference/metric/publish-metric) to make a draft metric
    /// active.</para>
    /// </summary>
    Task<BillableMetric> Update(
        MetricUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(MetricUpdateParams, CancellationToken)"/>
    Task<BillableMetric> Update(
        string metricID,
        MetricUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint is used to list [metrics](/core-concepts#metric). It returns
    /// information about the metrics including its name, description, and item.
    ///
    /// <para>Pass `status` to only return metrics with that status, e.g.
    /// `status=active` to leave out archived metrics.</para>
    /// </summary>
    Task<MetricListPage> List(
        MetricListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint archives a [metric](/core-concepts#metric). Archived metrics are
    /// left out of `GET /v1/metrics` when filtering with `status=active`, and can't be
    /// chosen when creating new plans in the Orb dashboard.
    ///
    /// <para>Archiving does not change existing prices, plans, or subscriptions that
    /// use the metric, and usage on those prices continues to be billed. A metric that
    /// is already archived cannot be archived again.</para>
    /// </summary>
    Task<BillableMetric> Archive(
        MetricArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(MetricArchiveParams, CancellationToken)"/>
    Task<BillableMetric> Archive(
        string metricID,
        MetricArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint is used to fetch [metric](/core-concepts#metric) details given a
    /// metric identifier. It returns information about the metrics including its name,
    /// description, and item.
    /// </summary>
    Task<BillableMetric> Fetch(
        MetricFetchParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Fetch(MetricFetchParams, CancellationToken)"/>
    Task<BillableMetric> Fetch(
        string metricID,
        MetricFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint publishes a [metric](/core-concepts#metric) in `draft` status,
    /// making it `active`. Only draft metrics can be published, and an active metric
    /// can't be moved back into `draft`, so its `sql` can no longer be changed.
    /// </summary>
    Task<BillableMetric> Publish(
        MetricPublishParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Publish(MetricPublishParams, CancellationToken)"/>
    Task<BillableMetric> Publish(
        string metricID,
        MetricPublishParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint restores an archived [metric](/core-concepts#metric) to `active`,
    /// so it can be chosen for new plans again. Only archived metrics can be
    /// unarchived.
    /// </summary>
    Task<BillableMetric> Unarchive(
        MetricUnarchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Unarchive(MetricUnarchiveParams, CancellationToken)"/>
    Task<BillableMetric> Unarchive(
        string metricID,
        MetricUnarchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IMetricService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IMetricServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IMetricServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /metrics</c>, but is otherwise the
    /// same as <see cref="IMetricService.Create(MetricCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillableMetric>> Create(
        MetricCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /metrics/{metric_id}</c>, but is otherwise the
    /// same as <see cref="IMetricService.Update(MetricUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillableMetric>> Update(
        MetricUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(MetricUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BillableMetric>> Update(
        string metricID,
        MetricUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /metrics</c>, but is otherwise the
    /// same as <see cref="IMetricService.List(MetricListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<MetricListPage>> List(
        MetricListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /metrics/{metric_id}/archive</c>, but is otherwise the
    /// same as <see cref="IMetricService.Archive(MetricArchiveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillableMetric>> Archive(
        MetricArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(MetricArchiveParams, CancellationToken)"/>
    Task<HttpResponse<BillableMetric>> Archive(
        string metricID,
        MetricArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /metrics/{metric_id}</c>, but is otherwise the
    /// same as <see cref="IMetricService.Fetch(MetricFetchParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillableMetric>> Fetch(
        MetricFetchParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Fetch(MetricFetchParams, CancellationToken)"/>
    Task<HttpResponse<BillableMetric>> Fetch(
        string metricID,
        MetricFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /metrics/{metric_id}/publish</c>, but is otherwise the
    /// same as <see cref="IMetricService.Publish(MetricPublishParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillableMetric>> Publish(
        MetricPublishParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Publish(MetricPublishParams, CancellationToken)"/>
    Task<HttpResponse<BillableMetric>> Publish(
        string metricID,
        MetricPublishParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /metrics/{metric_id}/unarchive</c>, but is otherwise the
    /// same as <see cref="IMetricService.Unarchive(MetricUnarchiveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillableMetric>> Unarchive(
        MetricUnarchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Unarchive(MetricUnarchiveParams, CancellationToken)"/>
    Task<HttpResponse<BillableMetric>> Unarchive(
        string metricID,
        MetricUnarchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
