using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Invoices;

/// <summary>
/// This is a lighter-weight endpoint that returns a list of all [`Invoice`](/core-concepts#invoice)
/// summaries for an account in a list format.
///
/// <para>These invoice summaries do not include line item details, minimums, maximums,
/// and discounts, making this endpoint more efficient.</para>
///
/// <para>The list of invoices is ordered starting from the most recently issued
/// invoice date. The response also includes [`pagination_metadata`](/api-reference/pagination),
/// which lets the caller retrieve the next page of results if they exist.</para>
///
/// <para>By default, this only returns invoices that are `issued`, `paid`, or `synced`.</para>
///
/// <para>When fetching any `draft` invoices, this returns the last-computed invoice
/// values for each draft invoice, which may not always be up-to-date since Orb regularly
/// refreshes invoices asynchronously.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class InvoiceListSummaryParams : ParamsBase
{
    public string? Amount
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("amount");
        }
        init { this._rawQueryData.Set("amount", value); }
    }

    public string? AmountGt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("amount[gt]");
        }
        init { this._rawQueryData.Set("amount[gt]", value); }
    }

    public string? AmountLt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("amount[lt]");
        }
        init { this._rawQueryData.Set("amount[lt]", value); }
    }

    /// <summary>
    /// Filters to objects issued by this billing entity. Filtering on the account's
    /// default billing entity also matches objects created before the account had
    /// billing entities.
    /// </summary>
    public string? BillingEntityID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("billing_entity_id");
        }
        init { this._rawQueryData.Set("billing_entity_id", value); }
    }

    /// <summary>
    /// Cursor for pagination. This can be populated by the `next_cursor` value returned
    /// from the initial request.
    /// </summary>
    public string? Cursor
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("cursor");
        }
        init { this._rawQueryData.Set("cursor", value); }
    }

    public string? CustomerID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("customer_id");
        }
        init { this._rawQueryData.Set("customer_id", value); }
    }

    public ApiEnum<string, InvoiceListSummaryParamsDateType>? DateType
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<
                ApiEnum<string, InvoiceListSummaryParamsDateType>
            >("date_type");
        }
        init { this._rawQueryData.Set("date_type", value); }
    }

    public string? DueDate
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("due_date");
        }
        init { this._rawQueryData.Set("due_date", value); }
    }

    /// <summary>
    /// Filters invoices by their due dates within a specific time range in the past.
    /// Specify the range as a number followed by 'd' (days) or 'm' (months). For
    /// example, '7d' filters invoices due in the last 7 days, and '2m' filters those
    /// due in the last 2 months.
    /// </summary>
    public string? DueDateWindow
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("due_date_window");
        }
        init { this._rawQueryData.Set("due_date_window", value); }
    }

    public string? DueDateGt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("due_date[gt]");
        }
        init { this._rawQueryData.Set("due_date[gt]", value); }
    }

    public string? DueDateLt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("due_date[lt]");
        }
        init { this._rawQueryData.Set("due_date[lt]", value); }
    }

    public string? ExternalCustomerID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("external_customer_id");
        }
        init { this._rawQueryData.Set("external_customer_id", value); }
    }

    public System::DateTimeOffset? InvoiceDateGt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<System::DateTimeOffset>("invoice_date[gt]");
        }
        init { this._rawQueryData.Set("invoice_date[gt]", value); }
    }

    public System::DateTimeOffset? InvoiceDateGte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<System::DateTimeOffset>(
                "invoice_date[gte]"
            );
        }
        init { this._rawQueryData.Set("invoice_date[gte]", value); }
    }

    public System::DateTimeOffset? InvoiceDateLt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<System::DateTimeOffset>("invoice_date[lt]");
        }
        init { this._rawQueryData.Set("invoice_date[lt]", value); }
    }

    public System::DateTimeOffset? InvoiceDateLte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<System::DateTimeOffset>(
                "invoice_date[lte]"
            );
        }
        init { this._rawQueryData.Set("invoice_date[lte]", value); }
    }

    public bool? IsRecurring
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<bool>("is_recurring");
        }
        init { this._rawQueryData.Set("is_recurring", value); }
    }

    /// <summary>
    /// The number of items to fetch. Defaults to 20.
    /// </summary>
    public long? Limit
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<long>("limit");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("limit", value);
        }
    }

    public InvoiceListSummaryParamsStatus? Status
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<InvoiceListSummaryParamsStatus>("status");
        }
        init { this._rawQueryData.Set("status", value); }
    }

    public string? SubscriptionID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("subscription_id");
        }
        init { this._rawQueryData.Set("subscription_id", value); }
    }

    public InvoiceListSummaryParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceListSummaryParams(InvoiceListSummaryParams invoiceListSummaryParams)
        : base(invoiceListSummaryParams) { }
#pragma warning restore CS8618

    public InvoiceListSummaryParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceListSummaryParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static InvoiceListSummaryParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData)
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(InvoiceListSummaryParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/invoices/summary")
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

[JsonConverter(typeof(InvoiceListSummaryParamsDateTypeConverter))]
public enum InvoiceListSummaryParamsDateType
{
    DueDate,
    InvoiceDate,
}

sealed class InvoiceListSummaryParamsDateTypeConverter
    : JsonConverter<InvoiceListSummaryParamsDateType>
{
    public override InvoiceListSummaryParamsDateType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "due_date" => InvoiceListSummaryParamsDateType.DueDate,
            "invoice_date" => InvoiceListSummaryParamsDateType.InvoiceDate,
            _ => (InvoiceListSummaryParamsDateType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceListSummaryParamsDateType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceListSummaryParamsDateType.DueDate => "due_date",
                InvoiceListSummaryParamsDateType.InvoiceDate => "invoice_date",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(InvoiceListSummaryParamsStatusConverter))]
public record class InvoiceListSummaryParamsStatus : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public InvoiceListSummaryParamsStatus(
        ApiEnum<string, InvoiceStatusFilter> value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public InvoiceListSummaryParamsStatus(
        IReadOnlyList<ApiEnum<string, InvoiceStatusFilter>> value,
        JsonElement? element = null
    )
    {
        this.Value = ImmutableArray.ToImmutableArray(value);
        this._element = element;
    }

    public InvoiceListSummaryParamsStatus(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ApiEnum{TRaw, TEnum}"/> with a <c>TRaw</c> of <c>string</c> and a <c>TEnum</c> of InvoiceStatusFilter>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceStatusFilter(out var value)) {
    ///     // `value` is of type `ApiEnum&lt;string, InvoiceStatusFilter&gt;`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceStatusFilter(
        [NotNullWhen(true)] out ApiEnum<string, InvoiceStatusFilter>? value
    )
    {
        value = this.Value as ApiEnum<string, InvoiceStatusFilter>;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="List{T}"/> where <c>T</c> is a <c>ApiEnum&lt;string, InvoiceStatusFilter&gt;</c>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceStatusFilters(out var value)) {
    ///     // `value` is of type `IReadOnlyList&lt;ApiEnum&lt;string, InvoiceStatusFilter&gt;&gt;`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceStatusFilters(
        [NotNullWhen(true)] out IReadOnlyList<ApiEnum<string, InvoiceStatusFilter>>? value
    )
    {
        value = this.Value as IReadOnlyList<ApiEnum<string, InvoiceStatusFilter>>;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (ApiEnum&lt;string, InvoiceStatusFilter&gt; value) =&gt; {...},
    ///     (IReadOnlyList&lt;ApiEnum&lt;string, InvoiceStatusFilter&gt;&gt; value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<ApiEnum<string, InvoiceStatusFilter>> invoiceStatusFilter,
        System::Action<IReadOnlyList<ApiEnum<string, InvoiceStatusFilter>>> invoiceStatusFilters
    )
    {
        switch (this.Value)
        {
            case ApiEnum<string, InvoiceStatusFilter> value:
                invoiceStatusFilter(value);
                break;
            case IReadOnlyList<ApiEnum<string, InvoiceStatusFilter>> value:
                invoiceStatusFilters(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of InvoiceListSummaryParamsStatus"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (ApiEnum&lt;string, InvoiceStatusFilter&gt; value) =&gt; {...},
    ///     (IReadOnlyList&lt;ApiEnum&lt;string, InvoiceStatusFilter&gt;&gt; value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<ApiEnum<string, InvoiceStatusFilter>, T> invoiceStatusFilter,
        System::Func<IReadOnlyList<ApiEnum<string, InvoiceStatusFilter>>, T> invoiceStatusFilters
    )
    {
        return this.Value switch
        {
            ApiEnum<string, InvoiceStatusFilter> value => invoiceStatusFilter(value),
            IReadOnlyList<ApiEnum<string, InvoiceStatusFilter>> value => invoiceStatusFilters(
                value
            ),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of InvoiceListSummaryParamsStatus"
            ),
        };
    }

    public static implicit operator InvoiceListSummaryParamsStatus(
        ApiEnum<string, InvoiceStatusFilter> value
    ) => new(value);

    public static implicit operator InvoiceListSummaryParamsStatus(InvoiceStatusFilter value) =>
        new(value);

    public static implicit operator InvoiceListSummaryParamsStatus(
        List<ApiEnum<string, InvoiceStatusFilter>> value
    ) => new((IReadOnlyList<ApiEnum<string, InvoiceStatusFilter>>)value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new OrbInvalidDataException(
                "Data did not match any variant of InvoiceListSummaryParamsStatus"
            );
        }
        this.Switch(
            (invoiceStatusFilter) => invoiceStatusFilter.Validate(),
            (invoiceStatusFilters) =>
            {
                foreach (var item in invoiceStatusFilters)
                {
                    item.Validate();
                }
            }
        );
    }

    public virtual bool Equals(InvoiceListSummaryParamsStatus? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            ApiEnum<string, InvoiceStatusFilter> _ => 0,
            IReadOnlyList<ApiEnum<string, InvoiceStatusFilter>> _ => 1,
            _ => -1,
        };
    }
}

sealed class InvoiceListSummaryParamsStatusConverter
    : JsonConverter<InvoiceListSummaryParamsStatus?>
{
    public override InvoiceListSummaryParamsStatus? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<ApiEnum<string, InvoiceStatusFilter>>(
                element,
                options
            );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is OrbInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<
                List<ApiEnum<string, InvoiceStatusFilter>>
            >(element, options);
            if (deserialized != null)
            {
                foreach (var item in deserialized)
                {
                    item.Validate();
                }
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is OrbInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceListSummaryParamsStatus? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}
