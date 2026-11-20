using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Customers;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a backfill is closed and its events are reflected into usage.
/// </summary>
[JsonConverter(typeof(UnwrapWebhookEventConverter))]
public record class UnwrapWebhookEvent : ModelBase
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

    public string ID
    {
        get
        {
            return Match(
                backfillReflected: (x) => x.ID,
                backfillReverted: (x) => x.ID,
                billableMetricEdited: (x) => x.ID,
                creditBlockAccountingSyncFailed: (x) => x.ID,
                creditBlockAccountingSyncSucceeded: (x) => x.ID,
                creditNoteAccountingSyncFailed: (x) => x.ID,
                creditNoteAccountingSyncSucceeded: (x) => x.ID,
                creditNoteIssued: (x) => x.ID,
                creditNoteMarkedAsVoid: (x) => x.ID,
                customerAccountingSyncFailed: (x) => x.ID,
                customerAccountingSyncSucceeded: (x) => x.ID,
                customerBalanceTransactionCreated: (x) => x.ID,
                customerCreated: (x) => x.ID,
                customerCreditBalanceDepleted: (x) => x.ID,
                customerCreditBalanceDropped: (x) => x.ID,
                customerCreditBalanceRecovered: (x) => x.ID,
                customerCreditLedgerIncremented: (x) => x.ID,
                customerEdited: (x) => x.ID,
                dataExportsTransferError: (x) => x.ID,
                dataExportsTransferSuccess: (x) => x.ID,
                eventUnmatchedEvent: (x) => x.ID,
                ingestionUnmatchedCustomerIds: (x) => x.ID,
                invoiceAccountingSyncFailed: (x) => x.ID,
                invoiceAccountingSyncSucceeded: (x) => x.ID,
                invoiceAutomationScheduleStepExecuted: (x) => x.ID,
                invoiceCostDataExported: (x) => x.ID,
                invoiceDunningScheduleCreated: (x) => x.ID,
                invoiceDunningScheduleEnded: (x) => x.ID,
                invoiceDunningScheduleReset: (x) => x.ID,
                invoiceDunningScheduleStepExecuted: (x) => x.ID,
                invoiceEdited: (x) => x.ID,
                invoiceInvoiceDateElapsed: (x) => x.ID,
                invoiceIssueFailed: (x) => x.ID,
                invoiceIssued: (x) => x.ID,
                invoiceIssuedSummary: (x) => x.ID,
                invoiceManuallyMarkedAsPaid: (x) => x.ID,
                invoiceManuallyMarkedAsVoid: (x) => x.ID,
                invoicePaymentFailed: (x) => x.ID,
                invoicePaymentProcessing: (x) => x.ID,
                invoicePaymentSucceeded: (x) => x.ID,
                invoiceSyncFailed: (x) => x.ID,
                invoiceSyncSucceeded: (x) => x.ID,
                invoiceUndoMarkAsPaid: (x) => x.ID,
                invoiceDueDateRecalculationCanceled: (x) => x.ID,
                invoiceDueDateRecalculationCompleted: (x) => x.ID,
                invoiceDueDateRecalculationStarted: (x) => x.ID,
                metricEventsDroppedByWatermark: (x) => x.ID,
                paymentMethodCreated: (x) => x.ID,
                paymentMethodDeleted: (x) => x.ID,
                planCreated: (x) => x.ID,
                planDefaultVersionSet: (x) => x.ID,
                planEdited: (x) => x.ID,
                planVersionCreated: (x) => x.ID,
                priceEdited: (x) => x.ID,
                resourceEventTest: (x) => x.ID,
                salesOrderAccountingSyncFailed: (x) => x.ID,
                salesOrderAccountingSyncSucceeded: (x) => x.ID,
                subscriptionAccountingSyncFailed: (x) => x.ID,
                subscriptionAccountingSyncSucceeded: (x) => x.ID,
                subscriptionAlertDisabled: (x) => x.ID,
                subscriptionCancellationScheduled: (x) => x.ID,
                subscriptionCancellationUnscheduled: (x) => x.ID,
                subscriptionCostExceeded: (x) => x.ID,
                subscriptionCreated: (x) => x.ID,
                subscriptionEdited: (x) => x.ID,
                subscriptionEnded: (x) => x.ID,
                subscriptionFixedFeeQuantityUpdated: (x) => x.ID,
                subscriptionGroupedCostExceeded: (x) => x.ID,
                subscriptionInvoicingThresholdExceeded: (x) => x.ID,
                subscriptionLicenseAllocationReset: (x) => x.ID,
                subscriptionLicenseBalanceThresholdReached: (x) => x.ID,
                subscriptionPlanChangeScheduled: (x) => x.ID,
                subscriptionPlanChanged: (x) => x.ID,
                subscriptionPlanVersionChangeScheduled: (x) => x.ID,
                subscriptionPlanVersionChanged: (x) => x.ID,
                subscriptionSpendExceeded: (x) => x.ID,
                subscriptionStarted: (x) => x.ID,
                subscriptionTrialEnded: (x) => x.ID,
                subscriptionUsageExceeded: (x) => x.ID,
                transactionAccountingSyncFailed: (x) => x.ID,
                transactionAccountingSyncSucceeded: (x) => x.ID
            );
        }
    }

    public System::DateTimeOffset CreatedAt
    {
        get
        {
            return Match(
                backfillReflected: (x) => x.CreatedAt,
                backfillReverted: (x) => x.CreatedAt,
                billableMetricEdited: (x) => x.CreatedAt,
                creditBlockAccountingSyncFailed: (x) => x.CreatedAt,
                creditBlockAccountingSyncSucceeded: (x) => x.CreatedAt,
                creditNoteAccountingSyncFailed: (x) => x.CreatedAt,
                creditNoteAccountingSyncSucceeded: (x) => x.CreatedAt,
                creditNoteIssued: (x) => x.CreatedAt,
                creditNoteMarkedAsVoid: (x) => x.CreatedAt,
                customerAccountingSyncFailed: (x) => x.CreatedAt,
                customerAccountingSyncSucceeded: (x) => x.CreatedAt,
                customerBalanceTransactionCreated: (x) => x.CreatedAt,
                customerCreated: (x) => x.CreatedAt,
                customerCreditBalanceDepleted: (x) => x.CreatedAt,
                customerCreditBalanceDropped: (x) => x.CreatedAt,
                customerCreditBalanceRecovered: (x) => x.CreatedAt,
                customerCreditLedgerIncremented: (x) => x.CreatedAt,
                customerEdited: (x) => x.CreatedAt,
                dataExportsTransferError: (x) => x.CreatedAt,
                dataExportsTransferSuccess: (x) => x.CreatedAt,
                eventUnmatchedEvent: (x) => x.CreatedAt,
                ingestionUnmatchedCustomerIds: (x) => x.CreatedAt,
                invoiceAccountingSyncFailed: (x) => x.CreatedAt,
                invoiceAccountingSyncSucceeded: (x) => x.CreatedAt,
                invoiceAutomationScheduleStepExecuted: (x) => x.CreatedAt,
                invoiceCostDataExported: (x) => x.CreatedAt,
                invoiceDunningScheduleCreated: (x) => x.CreatedAt,
                invoiceDunningScheduleEnded: (x) => x.CreatedAt,
                invoiceDunningScheduleReset: (x) => x.CreatedAt,
                invoiceDunningScheduleStepExecuted: (x) => x.CreatedAt,
                invoiceEdited: (x) => x.CreatedAt,
                invoiceInvoiceDateElapsed: (x) => x.CreatedAt,
                invoiceIssueFailed: (x) => x.CreatedAt,
                invoiceIssued: (x) => x.CreatedAt,
                invoiceIssuedSummary: (x) => x.CreatedAt,
                invoiceManuallyMarkedAsPaid: (x) => x.CreatedAt,
                invoiceManuallyMarkedAsVoid: (x) => x.CreatedAt,
                invoicePaymentFailed: (x) => x.CreatedAt,
                invoicePaymentProcessing: (x) => x.CreatedAt,
                invoicePaymentSucceeded: (x) => x.CreatedAt,
                invoiceSyncFailed: (x) => x.CreatedAt,
                invoiceSyncSucceeded: (x) => x.CreatedAt,
                invoiceUndoMarkAsPaid: (x) => x.CreatedAt,
                invoiceDueDateRecalculationCanceled: (x) => x.CreatedAt,
                invoiceDueDateRecalculationCompleted: (x) => x.CreatedAt,
                invoiceDueDateRecalculationStarted: (x) => x.CreatedAt,
                metricEventsDroppedByWatermark: (x) => x.CreatedAt,
                paymentMethodCreated: (x) => x.CreatedAt,
                paymentMethodDeleted: (x) => x.CreatedAt,
                planCreated: (x) => x.CreatedAt,
                planDefaultVersionSet: (x) => x.CreatedAt,
                planEdited: (x) => x.CreatedAt,
                planVersionCreated: (x) => x.CreatedAt,
                priceEdited: (x) => x.CreatedAt,
                resourceEventTest: (x) => x.CreatedAt,
                salesOrderAccountingSyncFailed: (x) => x.CreatedAt,
                salesOrderAccountingSyncSucceeded: (x) => x.CreatedAt,
                subscriptionAccountingSyncFailed: (x) => x.CreatedAt,
                subscriptionAccountingSyncSucceeded: (x) => x.CreatedAt,
                subscriptionAlertDisabled: (x) => x.CreatedAt,
                subscriptionCancellationScheduled: (x) => x.CreatedAt,
                subscriptionCancellationUnscheduled: (x) => x.CreatedAt,
                subscriptionCostExceeded: (x) => x.CreatedAt,
                subscriptionCreated: (x) => x.CreatedAt,
                subscriptionEdited: (x) => x.CreatedAt,
                subscriptionEnded: (x) => x.CreatedAt,
                subscriptionFixedFeeQuantityUpdated: (x) => x.CreatedAt,
                subscriptionGroupedCostExceeded: (x) => x.CreatedAt,
                subscriptionInvoicingThresholdExceeded: (x) => x.CreatedAt,
                subscriptionLicenseAllocationReset: (x) => x.CreatedAt,
                subscriptionLicenseBalanceThresholdReached: (x) => x.CreatedAt,
                subscriptionPlanChangeScheduled: (x) => x.CreatedAt,
                subscriptionPlanChanged: (x) => x.CreatedAt,
                subscriptionPlanVersionChangeScheduled: (x) => x.CreatedAt,
                subscriptionPlanVersionChanged: (x) => x.CreatedAt,
                subscriptionSpendExceeded: (x) => x.CreatedAt,
                subscriptionStarted: (x) => x.CreatedAt,
                subscriptionTrialEnded: (x) => x.CreatedAt,
                subscriptionUsageExceeded: (x) => x.CreatedAt,
                transactionAccountingSyncFailed: (x) => x.CreatedAt,
                transactionAccountingSyncSucceeded: (x) => x.CreatedAt
            );
        }
    }

    public SharedCreditNote? CreditNote
    {
        get
        {
            return Match<SharedCreditNote?>(
                backfillReflected: (_) => null,
                backfillReverted: (_) => null,
                billableMetricEdited: (_) => null,
                creditBlockAccountingSyncFailed: (_) => null,
                creditBlockAccountingSyncSucceeded: (_) => null,
                creditNoteAccountingSyncFailed: (x) => x.CreditNote,
                creditNoteAccountingSyncSucceeded: (x) => x.CreditNote,
                creditNoteIssued: (x) => x.CreditNote,
                creditNoteMarkedAsVoid: (x) => x.CreditNote,
                customerAccountingSyncFailed: (_) => null,
                customerAccountingSyncSucceeded: (_) => null,
                customerBalanceTransactionCreated: (_) => null,
                customerCreated: (_) => null,
                customerCreditBalanceDepleted: (_) => null,
                customerCreditBalanceDropped: (_) => null,
                customerCreditBalanceRecovered: (_) => null,
                customerCreditLedgerIncremented: (_) => null,
                customerEdited: (_) => null,
                dataExportsTransferError: (_) => null,
                dataExportsTransferSuccess: (_) => null,
                eventUnmatchedEvent: (_) => null,
                ingestionUnmatchedCustomerIds: (_) => null,
                invoiceAccountingSyncFailed: (_) => null,
                invoiceAccountingSyncSucceeded: (_) => null,
                invoiceAutomationScheduleStepExecuted: (_) => null,
                invoiceCostDataExported: (_) => null,
                invoiceDunningScheduleCreated: (_) => null,
                invoiceDunningScheduleEnded: (_) => null,
                invoiceDunningScheduleReset: (_) => null,
                invoiceDunningScheduleStepExecuted: (_) => null,
                invoiceEdited: (_) => null,
                invoiceInvoiceDateElapsed: (_) => null,
                invoiceIssueFailed: (_) => null,
                invoiceIssued: (_) => null,
                invoiceIssuedSummary: (_) => null,
                invoiceManuallyMarkedAsPaid: (_) => null,
                invoiceManuallyMarkedAsVoid: (_) => null,
                invoicePaymentFailed: (_) => null,
                invoicePaymentProcessing: (_) => null,
                invoicePaymentSucceeded: (_) => null,
                invoiceSyncFailed: (_) => null,
                invoiceSyncSucceeded: (_) => null,
                invoiceUndoMarkAsPaid: (_) => null,
                invoiceDueDateRecalculationCanceled: (_) => null,
                invoiceDueDateRecalculationCompleted: (_) => null,
                invoiceDueDateRecalculationStarted: (_) => null,
                metricEventsDroppedByWatermark: (_) => null,
                paymentMethodCreated: (_) => null,
                paymentMethodDeleted: (_) => null,
                planCreated: (_) => null,
                planDefaultVersionSet: (_) => null,
                planEdited: (_) => null,
                planVersionCreated: (_) => null,
                priceEdited: (_) => null,
                resourceEventTest: (_) => null,
                salesOrderAccountingSyncFailed: (_) => null,
                salesOrderAccountingSyncSucceeded: (_) => null,
                subscriptionAccountingSyncFailed: (_) => null,
                subscriptionAccountingSyncSucceeded: (_) => null,
                subscriptionAlertDisabled: (_) => null,
                subscriptionCancellationScheduled: (_) => null,
                subscriptionCancellationUnscheduled: (_) => null,
                subscriptionCostExceeded: (_) => null,
                subscriptionCreated: (_) => null,
                subscriptionEdited: (_) => null,
                subscriptionEnded: (_) => null,
                subscriptionFixedFeeQuantityUpdated: (_) => null,
                subscriptionGroupedCostExceeded: (_) => null,
                subscriptionInvoicingThresholdExceeded: (_) => null,
                subscriptionLicenseAllocationReset: (_) => null,
                subscriptionLicenseBalanceThresholdReached: (_) => null,
                subscriptionPlanChangeScheduled: (_) => null,
                subscriptionPlanChanged: (_) => null,
                subscriptionPlanVersionChangeScheduled: (_) => null,
                subscriptionPlanVersionChanged: (_) => null,
                subscriptionSpendExceeded: (_) => null,
                subscriptionStarted: (_) => null,
                subscriptionTrialEnded: (_) => null,
                subscriptionUsageExceeded: (_) => null,
                transactionAccountingSyncFailed: (_) => null,
                transactionAccountingSyncSucceeded: (_) => null
            );
        }
    }

    public Customer? Customer
    {
        get
        {
            return Match<Customer?>(
                backfillReflected: (_) => null,
                backfillReverted: (_) => null,
                billableMetricEdited: (_) => null,
                creditBlockAccountingSyncFailed: (_) => null,
                creditBlockAccountingSyncSucceeded: (_) => null,
                creditNoteAccountingSyncFailed: (_) => null,
                creditNoteAccountingSyncSucceeded: (_) => null,
                creditNoteIssued: (_) => null,
                creditNoteMarkedAsVoid: (_) => null,
                customerAccountingSyncFailed: (x) => x.Customer,
                customerAccountingSyncSucceeded: (x) => x.Customer,
                customerBalanceTransactionCreated: (x) => x.Customer,
                customerCreated: (x) => x.Customer,
                customerCreditBalanceDepleted: (x) => x.Customer,
                customerCreditBalanceDropped: (x) => x.Customer,
                customerCreditBalanceRecovered: (x) => x.Customer,
                customerCreditLedgerIncremented: (x) => x.Customer,
                customerEdited: (x) => x.Customer,
                dataExportsTransferError: (_) => null,
                dataExportsTransferSuccess: (_) => null,
                eventUnmatchedEvent: (_) => null,
                ingestionUnmatchedCustomerIds: (_) => null,
                invoiceAccountingSyncFailed: (_) => null,
                invoiceAccountingSyncSucceeded: (_) => null,
                invoiceAutomationScheduleStepExecuted: (_) => null,
                invoiceCostDataExported: (_) => null,
                invoiceDunningScheduleCreated: (_) => null,
                invoiceDunningScheduleEnded: (_) => null,
                invoiceDunningScheduleReset: (_) => null,
                invoiceDunningScheduleStepExecuted: (_) => null,
                invoiceEdited: (_) => null,
                invoiceInvoiceDateElapsed: (_) => null,
                invoiceIssueFailed: (_) => null,
                invoiceIssued: (_) => null,
                invoiceIssuedSummary: (_) => null,
                invoiceManuallyMarkedAsPaid: (_) => null,
                invoiceManuallyMarkedAsVoid: (_) => null,
                invoicePaymentFailed: (_) => null,
                invoicePaymentProcessing: (_) => null,
                invoicePaymentSucceeded: (_) => null,
                invoiceSyncFailed: (_) => null,
                invoiceSyncSucceeded: (_) => null,
                invoiceUndoMarkAsPaid: (_) => null,
                invoiceDueDateRecalculationCanceled: (_) => null,
                invoiceDueDateRecalculationCompleted: (_) => null,
                invoiceDueDateRecalculationStarted: (_) => null,
                metricEventsDroppedByWatermark: (_) => null,
                paymentMethodCreated: (_) => null,
                paymentMethodDeleted: (_) => null,
                planCreated: (_) => null,
                planDefaultVersionSet: (_) => null,
                planEdited: (_) => null,
                planVersionCreated: (_) => null,
                priceEdited: (_) => null,
                resourceEventTest: (_) => null,
                salesOrderAccountingSyncFailed: (_) => null,
                salesOrderAccountingSyncSucceeded: (_) => null,
                subscriptionAccountingSyncFailed: (_) => null,
                subscriptionAccountingSyncSucceeded: (_) => null,
                subscriptionAlertDisabled: (_) => null,
                subscriptionCancellationScheduled: (_) => null,
                subscriptionCancellationUnscheduled: (_) => null,
                subscriptionCostExceeded: (_) => null,
                subscriptionCreated: (_) => null,
                subscriptionEdited: (_) => null,
                subscriptionEnded: (_) => null,
                subscriptionFixedFeeQuantityUpdated: (_) => null,
                subscriptionGroupedCostExceeded: (_) => null,
                subscriptionInvoicingThresholdExceeded: (_) => null,
                subscriptionLicenseAllocationReset: (_) => null,
                subscriptionLicenseBalanceThresholdReached: (_) => null,
                subscriptionPlanChangeScheduled: (_) => null,
                subscriptionPlanChanged: (_) => null,
                subscriptionPlanVersionChangeScheduled: (_) => null,
                subscriptionPlanVersionChanged: (_) => null,
                subscriptionSpendExceeded: (_) => null,
                subscriptionStarted: (_) => null,
                subscriptionTrialEnded: (_) => null,
                subscriptionUsageExceeded: (_) => null,
                transactionAccountingSyncFailed: (_) => null,
                transactionAccountingSyncSucceeded: (_) => null
            );
        }
    }

    public UnwrapWebhookEvent(BackfillReflectedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(BackfillRevertedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(BillableMetricEditedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        CreditBlockAccountingSyncFailedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        CreditBlockAccountingSyncSucceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        CreditNoteAccountingSyncFailedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        CreditNoteAccountingSyncSucceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(CreditNoteIssuedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(CreditNoteMarkedAsVoidWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        CustomerAccountingSyncFailedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        CustomerAccountingSyncSucceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        CustomerBalanceTransactionCreatedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(CustomerCreatedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        CustomerCreditBalanceDepletedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        CustomerCreditBalanceDroppedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        CustomerCreditBalanceRecoveredWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        CustomerCreditLedgerIncrementedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(CustomerEditedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        DataExportsTransferErrorWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        DataExportsTransferSuccessWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(EventUnmatchedEventWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        IngestionUnmatchedCustomerIdsWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceAccountingSyncFailedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceAccountingSyncSucceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceAutomationScheduleStepExecutedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceCostDataExportedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceDunningScheduleCreatedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceDunningScheduleEndedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceDunningScheduleResetWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceDunningScheduleStepExecutedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(InvoiceEditedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceInvoiceDateElapsedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(InvoiceIssueFailedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(InvoiceIssuedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(InvoiceIssuedSummaryWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceManuallyMarkedAsPaidWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceManuallyMarkedAsVoidWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(InvoicePaymentFailedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoicePaymentProcessingWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoicePaymentSucceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(InvoiceSyncFailedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(InvoiceSyncSucceededWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(InvoiceUndoMarkAsPaidWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceDueDateRecalculationCanceledWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceDueDateRecalculationCompletedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        InvoiceDueDateRecalculationStartedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        MetricEventsDroppedByWatermarkWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(PaymentMethodCreatedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(PaymentMethodDeletedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(PlanCreatedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(PlanDefaultVersionSetWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(PlanEditedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(PlanVersionCreatedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(PriceEditedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(ResourceEventTestWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SalesOrderAccountingSyncFailedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SalesOrderAccountingSyncSucceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionAccountingSyncFailedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionAccountingSyncSucceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionAlertDisabledWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionCancellationScheduledWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionCancellationUnscheduledWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionCostExceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(SubscriptionCreatedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(SubscriptionEditedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(SubscriptionEndedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionFixedFeeQuantityUpdatedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionGroupedCostExceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionInvoicingThresholdExceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionLicenseAllocationResetWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionLicenseBalanceThresholdReachedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionPlanChangeScheduledWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionPlanChangedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionPlanVersionChangeScheduledWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionPlanVersionChangedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionSpendExceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(SubscriptionStartedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(SubscriptionTrialEndedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        SubscriptionUsageExceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        TransactionAccountingSyncFailedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(
        TransactionAccountingSyncSucceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnwrapWebhookEvent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BackfillReflectedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBackfillReflected(out var value)) {
    ///     // `value` is of type `BackfillReflectedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBackfillReflected(
        [NotNullWhen(true)] out BackfillReflectedWebhookEvent? value
    )
    {
        value = this.Value as BackfillReflectedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BackfillRevertedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBackfillReverted(out var value)) {
    ///     // `value` is of type `BackfillRevertedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBackfillReverted([NotNullWhen(true)] out BackfillRevertedWebhookEvent? value)
    {
        value = this.Value as BackfillRevertedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="BillableMetricEditedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBillableMetricEdited(out var value)) {
    ///     // `value` is of type `BillableMetricEditedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBillableMetricEdited(
        [NotNullWhen(true)] out BillableMetricEditedWebhookEvent? value
    )
    {
        value = this.Value as BillableMetricEditedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditBlockAccountingSyncFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditBlockAccountingSyncFailed(out var value)) {
    ///     // `value` is of type `CreditBlockAccountingSyncFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditBlockAccountingSyncFailed(
        [NotNullWhen(true)] out CreditBlockAccountingSyncFailedWebhookEvent? value
    )
    {
        value = this.Value as CreditBlockAccountingSyncFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditBlockAccountingSyncSucceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditBlockAccountingSyncSucceeded(out var value)) {
    ///     // `value` is of type `CreditBlockAccountingSyncSucceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditBlockAccountingSyncSucceeded(
        [NotNullWhen(true)] out CreditBlockAccountingSyncSucceededWebhookEvent? value
    )
    {
        value = this.Value as CreditBlockAccountingSyncSucceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditNoteAccountingSyncFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditNoteAccountingSyncFailed(out var value)) {
    ///     // `value` is of type `CreditNoteAccountingSyncFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditNoteAccountingSyncFailed(
        [NotNullWhen(true)] out CreditNoteAccountingSyncFailedWebhookEvent? value
    )
    {
        value = this.Value as CreditNoteAccountingSyncFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditNoteAccountingSyncSucceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditNoteAccountingSyncSucceeded(out var value)) {
    ///     // `value` is of type `CreditNoteAccountingSyncSucceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditNoteAccountingSyncSucceeded(
        [NotNullWhen(true)] out CreditNoteAccountingSyncSucceededWebhookEvent? value
    )
    {
        value = this.Value as CreditNoteAccountingSyncSucceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditNoteIssuedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditNoteIssued(out var value)) {
    ///     // `value` is of type `CreditNoteIssuedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditNoteIssued([NotNullWhen(true)] out CreditNoteIssuedWebhookEvent? value)
    {
        value = this.Value as CreditNoteIssuedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditNoteMarkedAsVoidWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditNoteMarkedAsVoid(out var value)) {
    ///     // `value` is of type `CreditNoteMarkedAsVoidWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditNoteMarkedAsVoid(
        [NotNullWhen(true)] out CreditNoteMarkedAsVoidWebhookEvent? value
    )
    {
        value = this.Value as CreditNoteMarkedAsVoidWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerAccountingSyncFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustomerAccountingSyncFailed(out var value)) {
    ///     // `value` is of type `CustomerAccountingSyncFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustomerAccountingSyncFailed(
        [NotNullWhen(true)] out CustomerAccountingSyncFailedWebhookEvent? value
    )
    {
        value = this.Value as CustomerAccountingSyncFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerAccountingSyncSucceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustomerAccountingSyncSucceeded(out var value)) {
    ///     // `value` is of type `CustomerAccountingSyncSucceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustomerAccountingSyncSucceeded(
        [NotNullWhen(true)] out CustomerAccountingSyncSucceededWebhookEvent? value
    )
    {
        value = this.Value as CustomerAccountingSyncSucceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerBalanceTransactionCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustomerBalanceTransactionCreated(out var value)) {
    ///     // `value` is of type `CustomerBalanceTransactionCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustomerBalanceTransactionCreated(
        [NotNullWhen(true)] out CustomerBalanceTransactionCreatedWebhookEvent? value
    )
    {
        value = this.Value as CustomerBalanceTransactionCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustomerCreated(out var value)) {
    ///     // `value` is of type `CustomerCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustomerCreated([NotNullWhen(true)] out CustomerCreatedWebhookEvent? value)
    {
        value = this.Value as CustomerCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerCreditBalanceDepletedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustomerCreditBalanceDepleted(out var value)) {
    ///     // `value` is of type `CustomerCreditBalanceDepletedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustomerCreditBalanceDepleted(
        [NotNullWhen(true)] out CustomerCreditBalanceDepletedWebhookEvent? value
    )
    {
        value = this.Value as CustomerCreditBalanceDepletedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerCreditBalanceDroppedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustomerCreditBalanceDropped(out var value)) {
    ///     // `value` is of type `CustomerCreditBalanceDroppedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustomerCreditBalanceDropped(
        [NotNullWhen(true)] out CustomerCreditBalanceDroppedWebhookEvent? value
    )
    {
        value = this.Value as CustomerCreditBalanceDroppedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerCreditBalanceRecoveredWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustomerCreditBalanceRecovered(out var value)) {
    ///     // `value` is of type `CustomerCreditBalanceRecoveredWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustomerCreditBalanceRecovered(
        [NotNullWhen(true)] out CustomerCreditBalanceRecoveredWebhookEvent? value
    )
    {
        value = this.Value as CustomerCreditBalanceRecoveredWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerCreditLedgerIncrementedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustomerCreditLedgerIncremented(out var value)) {
    ///     // `value` is of type `CustomerCreditLedgerIncrementedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustomerCreditLedgerIncremented(
        [NotNullWhen(true)] out CustomerCreditLedgerIncrementedWebhookEvent? value
    )
    {
        value = this.Value as CustomerCreditLedgerIncrementedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerEditedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustomerEdited(out var value)) {
    ///     // `value` is of type `CustomerEditedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustomerEdited([NotNullWhen(true)] out CustomerEditedWebhookEvent? value)
    {
        value = this.Value as CustomerEditedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DataExportsTransferErrorWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDataExportsTransferError(out var value)) {
    ///     // `value` is of type `DataExportsTransferErrorWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDataExportsTransferError(
        [NotNullWhen(true)] out DataExportsTransferErrorWebhookEvent? value
    )
    {
        value = this.Value as DataExportsTransferErrorWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DataExportsTransferSuccessWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDataExportsTransferSuccess(out var value)) {
    ///     // `value` is of type `DataExportsTransferSuccessWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDataExportsTransferSuccess(
        [NotNullWhen(true)] out DataExportsTransferSuccessWebhookEvent? value
    )
    {
        value = this.Value as DataExportsTransferSuccessWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="EventUnmatchedEventWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEventUnmatchedEvent(out var value)) {
    ///     // `value` is of type `EventUnmatchedEventWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEventUnmatchedEvent(
        [NotNullWhen(true)] out EventUnmatchedEventWebhookEvent? value
    )
    {
        value = this.Value as EventUnmatchedEventWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="IngestionUnmatchedCustomerIdsWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickIngestionUnmatchedCustomerIds(out var value)) {
    ///     // `value` is of type `IngestionUnmatchedCustomerIdsWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickIngestionUnmatchedCustomerIds(
        [NotNullWhen(true)] out IngestionUnmatchedCustomerIdsWebhookEvent? value
    )
    {
        value = this.Value as IngestionUnmatchedCustomerIdsWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceAccountingSyncFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceAccountingSyncFailed(out var value)) {
    ///     // `value` is of type `InvoiceAccountingSyncFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceAccountingSyncFailed(
        [NotNullWhen(true)] out InvoiceAccountingSyncFailedWebhookEvent? value
    )
    {
        value = this.Value as InvoiceAccountingSyncFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceAccountingSyncSucceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceAccountingSyncSucceeded(out var value)) {
    ///     // `value` is of type `InvoiceAccountingSyncSucceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceAccountingSyncSucceeded(
        [NotNullWhen(true)] out InvoiceAccountingSyncSucceededWebhookEvent? value
    )
    {
        value = this.Value as InvoiceAccountingSyncSucceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceAutomationScheduleStepExecutedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceAutomationScheduleStepExecuted(out var value)) {
    ///     // `value` is of type `InvoiceAutomationScheduleStepExecutedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceAutomationScheduleStepExecuted(
        [NotNullWhen(true)] out InvoiceAutomationScheduleStepExecutedWebhookEvent? value
    )
    {
        value = this.Value as InvoiceAutomationScheduleStepExecutedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceCostDataExportedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceCostDataExported(out var value)) {
    ///     // `value` is of type `InvoiceCostDataExportedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceCostDataExported(
        [NotNullWhen(true)] out InvoiceCostDataExportedWebhookEvent? value
    )
    {
        value = this.Value as InvoiceCostDataExportedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceDunningScheduleCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceDunningScheduleCreated(out var value)) {
    ///     // `value` is of type `InvoiceDunningScheduleCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceDunningScheduleCreated(
        [NotNullWhen(true)] out InvoiceDunningScheduleCreatedWebhookEvent? value
    )
    {
        value = this.Value as InvoiceDunningScheduleCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceDunningScheduleEndedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceDunningScheduleEnded(out var value)) {
    ///     // `value` is of type `InvoiceDunningScheduleEndedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceDunningScheduleEnded(
        [NotNullWhen(true)] out InvoiceDunningScheduleEndedWebhookEvent? value
    )
    {
        value = this.Value as InvoiceDunningScheduleEndedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceDunningScheduleResetWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceDunningScheduleReset(out var value)) {
    ///     // `value` is of type `InvoiceDunningScheduleResetWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceDunningScheduleReset(
        [NotNullWhen(true)] out InvoiceDunningScheduleResetWebhookEvent? value
    )
    {
        value = this.Value as InvoiceDunningScheduleResetWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceDunningScheduleStepExecutedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceDunningScheduleStepExecuted(out var value)) {
    ///     // `value` is of type `InvoiceDunningScheduleStepExecutedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceDunningScheduleStepExecuted(
        [NotNullWhen(true)] out InvoiceDunningScheduleStepExecutedWebhookEvent? value
    )
    {
        value = this.Value as InvoiceDunningScheduleStepExecutedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceEditedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceEdited(out var value)) {
    ///     // `value` is of type `InvoiceEditedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceEdited([NotNullWhen(true)] out InvoiceEditedWebhookEvent? value)
    {
        value = this.Value as InvoiceEditedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceInvoiceDateElapsedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceInvoiceDateElapsed(out var value)) {
    ///     // `value` is of type `InvoiceInvoiceDateElapsedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceInvoiceDateElapsed(
        [NotNullWhen(true)] out InvoiceInvoiceDateElapsedWebhookEvent? value
    )
    {
        value = this.Value as InvoiceInvoiceDateElapsedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceIssueFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceIssueFailed(out var value)) {
    ///     // `value` is of type `InvoiceIssueFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceIssueFailed(
        [NotNullWhen(true)] out InvoiceIssueFailedWebhookEvent? value
    )
    {
        value = this.Value as InvoiceIssueFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceIssuedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceIssued(out var value)) {
    ///     // `value` is of type `InvoiceIssuedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceIssued([NotNullWhen(true)] out InvoiceIssuedWebhookEvent? value)
    {
        value = this.Value as InvoiceIssuedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceIssuedSummaryWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceIssuedSummary(out var value)) {
    ///     // `value` is of type `InvoiceIssuedSummaryWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceIssuedSummary(
        [NotNullWhen(true)] out InvoiceIssuedSummaryWebhookEvent? value
    )
    {
        value = this.Value as InvoiceIssuedSummaryWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceManuallyMarkedAsPaidWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceManuallyMarkedAsPaid(out var value)) {
    ///     // `value` is of type `InvoiceManuallyMarkedAsPaidWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceManuallyMarkedAsPaid(
        [NotNullWhen(true)] out InvoiceManuallyMarkedAsPaidWebhookEvent? value
    )
    {
        value = this.Value as InvoiceManuallyMarkedAsPaidWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceManuallyMarkedAsVoidWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceManuallyMarkedAsVoid(out var value)) {
    ///     // `value` is of type `InvoiceManuallyMarkedAsVoidWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceManuallyMarkedAsVoid(
        [NotNullWhen(true)] out InvoiceManuallyMarkedAsVoidWebhookEvent? value
    )
    {
        value = this.Value as InvoiceManuallyMarkedAsVoidWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoicePaymentFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoicePaymentFailed(out var value)) {
    ///     // `value` is of type `InvoicePaymentFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoicePaymentFailed(
        [NotNullWhen(true)] out InvoicePaymentFailedWebhookEvent? value
    )
    {
        value = this.Value as InvoicePaymentFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoicePaymentProcessingWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoicePaymentProcessing(out var value)) {
    ///     // `value` is of type `InvoicePaymentProcessingWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoicePaymentProcessing(
        [NotNullWhen(true)] out InvoicePaymentProcessingWebhookEvent? value
    )
    {
        value = this.Value as InvoicePaymentProcessingWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoicePaymentSucceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoicePaymentSucceeded(out var value)) {
    ///     // `value` is of type `InvoicePaymentSucceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoicePaymentSucceeded(
        [NotNullWhen(true)] out InvoicePaymentSucceededWebhookEvent? value
    )
    {
        value = this.Value as InvoicePaymentSucceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceSyncFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceSyncFailed(out var value)) {
    ///     // `value` is of type `InvoiceSyncFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceSyncFailed(
        [NotNullWhen(true)] out InvoiceSyncFailedWebhookEvent? value
    )
    {
        value = this.Value as InvoiceSyncFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceSyncSucceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceSyncSucceeded(out var value)) {
    ///     // `value` is of type `InvoiceSyncSucceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceSyncSucceeded(
        [NotNullWhen(true)] out InvoiceSyncSucceededWebhookEvent? value
    )
    {
        value = this.Value as InvoiceSyncSucceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceUndoMarkAsPaidWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceUndoMarkAsPaid(out var value)) {
    ///     // `value` is of type `InvoiceUndoMarkAsPaidWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceUndoMarkAsPaid(
        [NotNullWhen(true)] out InvoiceUndoMarkAsPaidWebhookEvent? value
    )
    {
        value = this.Value as InvoiceUndoMarkAsPaidWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceDueDateRecalculationCanceledWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceDueDateRecalculationCanceled(out var value)) {
    ///     // `value` is of type `InvoiceDueDateRecalculationCanceledWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceDueDateRecalculationCanceled(
        [NotNullWhen(true)] out InvoiceDueDateRecalculationCanceledWebhookEvent? value
    )
    {
        value = this.Value as InvoiceDueDateRecalculationCanceledWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceDueDateRecalculationCompletedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceDueDateRecalculationCompleted(out var value)) {
    ///     // `value` is of type `InvoiceDueDateRecalculationCompletedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceDueDateRecalculationCompleted(
        [NotNullWhen(true)] out InvoiceDueDateRecalculationCompletedWebhookEvent? value
    )
    {
        value = this.Value as InvoiceDueDateRecalculationCompletedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceDueDateRecalculationStartedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceDueDateRecalculationStarted(out var value)) {
    ///     // `value` is of type `InvoiceDueDateRecalculationStartedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceDueDateRecalculationStarted(
        [NotNullWhen(true)] out InvoiceDueDateRecalculationStartedWebhookEvent? value
    )
    {
        value = this.Value as InvoiceDueDateRecalculationStartedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="MetricEventsDroppedByWatermarkWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMetricEventsDroppedByWatermark(out var value)) {
    ///     // `value` is of type `MetricEventsDroppedByWatermarkWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMetricEventsDroppedByWatermark(
        [NotNullWhen(true)] out MetricEventsDroppedByWatermarkWebhookEvent? value
    )
    {
        value = this.Value as MetricEventsDroppedByWatermarkWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PaymentMethodCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPaymentMethodCreated(out var value)) {
    ///     // `value` is of type `PaymentMethodCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPaymentMethodCreated(
        [NotNullWhen(true)] out PaymentMethodCreatedWebhookEvent? value
    )
    {
        value = this.Value as PaymentMethodCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PaymentMethodDeletedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPaymentMethodDeleted(out var value)) {
    ///     // `value` is of type `PaymentMethodDeletedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPaymentMethodDeleted(
        [NotNullWhen(true)] out PaymentMethodDeletedWebhookEvent? value
    )
    {
        value = this.Value as PaymentMethodDeletedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PlanCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPlanCreated(out var value)) {
    ///     // `value` is of type `PlanCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPlanCreated([NotNullWhen(true)] out PlanCreatedWebhookEvent? value)
    {
        value = this.Value as PlanCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PlanDefaultVersionSetWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPlanDefaultVersionSet(out var value)) {
    ///     // `value` is of type `PlanDefaultVersionSetWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPlanDefaultVersionSet(
        [NotNullWhen(true)] out PlanDefaultVersionSetWebhookEvent? value
    )
    {
        value = this.Value as PlanDefaultVersionSetWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PlanEditedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPlanEdited(out var value)) {
    ///     // `value` is of type `PlanEditedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPlanEdited([NotNullWhen(true)] out PlanEditedWebhookEvent? value)
    {
        value = this.Value as PlanEditedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PlanVersionCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPlanVersionCreated(out var value)) {
    ///     // `value` is of type `PlanVersionCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPlanVersionCreated(
        [NotNullWhen(true)] out PlanVersionCreatedWebhookEvent? value
    )
    {
        value = this.Value as PlanVersionCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PriceEditedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPriceEdited(out var value)) {
    ///     // `value` is of type `PriceEditedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPriceEdited([NotNullWhen(true)] out PriceEditedWebhookEvent? value)
    {
        value = this.Value as PriceEditedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ResourceEventTestWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickResourceEventTest(out var value)) {
    ///     // `value` is of type `ResourceEventTestWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickResourceEventTest(
        [NotNullWhen(true)] out ResourceEventTestWebhookEvent? value
    )
    {
        value = this.Value as ResourceEventTestWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SalesOrderAccountingSyncFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSalesOrderAccountingSyncFailed(out var value)) {
    ///     // `value` is of type `SalesOrderAccountingSyncFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSalesOrderAccountingSyncFailed(
        [NotNullWhen(true)] out SalesOrderAccountingSyncFailedWebhookEvent? value
    )
    {
        value = this.Value as SalesOrderAccountingSyncFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SalesOrderAccountingSyncSucceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSalesOrderAccountingSyncSucceeded(out var value)) {
    ///     // `value` is of type `SalesOrderAccountingSyncSucceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSalesOrderAccountingSyncSucceeded(
        [NotNullWhen(true)] out SalesOrderAccountingSyncSucceededWebhookEvent? value
    )
    {
        value = this.Value as SalesOrderAccountingSyncSucceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionAccountingSyncFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionAccountingSyncFailed(out var value)) {
    ///     // `value` is of type `SubscriptionAccountingSyncFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionAccountingSyncFailed(
        [NotNullWhen(true)] out SubscriptionAccountingSyncFailedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionAccountingSyncFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionAccountingSyncSucceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionAccountingSyncSucceeded(out var value)) {
    ///     // `value` is of type `SubscriptionAccountingSyncSucceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionAccountingSyncSucceeded(
        [NotNullWhen(true)] out SubscriptionAccountingSyncSucceededWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionAccountingSyncSucceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionAlertDisabledWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionAlertDisabled(out var value)) {
    ///     // `value` is of type `SubscriptionAlertDisabledWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionAlertDisabled(
        [NotNullWhen(true)] out SubscriptionAlertDisabledWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionAlertDisabledWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionCancellationScheduledWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionCancellationScheduled(out var value)) {
    ///     // `value` is of type `SubscriptionCancellationScheduledWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionCancellationScheduled(
        [NotNullWhen(true)] out SubscriptionCancellationScheduledWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionCancellationScheduledWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionCancellationUnscheduledWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionCancellationUnscheduled(out var value)) {
    ///     // `value` is of type `SubscriptionCancellationUnscheduledWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionCancellationUnscheduled(
        [NotNullWhen(true)] out SubscriptionCancellationUnscheduledWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionCancellationUnscheduledWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionCostExceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionCostExceeded(out var value)) {
    ///     // `value` is of type `SubscriptionCostExceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionCostExceeded(
        [NotNullWhen(true)] out SubscriptionCostExceededWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionCostExceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionCreated(out var value)) {
    ///     // `value` is of type `SubscriptionCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionCreated(
        [NotNullWhen(true)] out SubscriptionCreatedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionEditedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionEdited(out var value)) {
    ///     // `value` is of type `SubscriptionEditedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionEdited(
        [NotNullWhen(true)] out SubscriptionEditedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionEditedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionEndedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionEnded(out var value)) {
    ///     // `value` is of type `SubscriptionEndedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionEnded(
        [NotNullWhen(true)] out SubscriptionEndedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionEndedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionFixedFeeQuantityUpdatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionFixedFeeQuantityUpdated(out var value)) {
    ///     // `value` is of type `SubscriptionFixedFeeQuantityUpdatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionFixedFeeQuantityUpdated(
        [NotNullWhen(true)] out SubscriptionFixedFeeQuantityUpdatedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionFixedFeeQuantityUpdatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionGroupedCostExceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionGroupedCostExceeded(out var value)) {
    ///     // `value` is of type `SubscriptionGroupedCostExceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionGroupedCostExceeded(
        [NotNullWhen(true)] out SubscriptionGroupedCostExceededWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionGroupedCostExceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionInvoicingThresholdExceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionInvoicingThresholdExceeded(out var value)) {
    ///     // `value` is of type `SubscriptionInvoicingThresholdExceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionInvoicingThresholdExceeded(
        [NotNullWhen(true)] out SubscriptionInvoicingThresholdExceededWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionInvoicingThresholdExceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionLicenseAllocationResetWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionLicenseAllocationReset(out var value)) {
    ///     // `value` is of type `SubscriptionLicenseAllocationResetWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionLicenseAllocationReset(
        [NotNullWhen(true)] out SubscriptionLicenseAllocationResetWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionLicenseAllocationResetWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionLicenseBalanceThresholdReachedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionLicenseBalanceThresholdReached(out var value)) {
    ///     // `value` is of type `SubscriptionLicenseBalanceThresholdReachedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionLicenseBalanceThresholdReached(
        [NotNullWhen(true)] out SubscriptionLicenseBalanceThresholdReachedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionLicenseBalanceThresholdReachedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionPlanChangeScheduledWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionPlanChangeScheduled(out var value)) {
    ///     // `value` is of type `SubscriptionPlanChangeScheduledWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionPlanChangeScheduled(
        [NotNullWhen(true)] out SubscriptionPlanChangeScheduledWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionPlanChangeScheduledWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionPlanChangedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionPlanChanged(out var value)) {
    ///     // `value` is of type `SubscriptionPlanChangedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionPlanChanged(
        [NotNullWhen(true)] out SubscriptionPlanChangedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionPlanChangedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionPlanVersionChangeScheduledWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionPlanVersionChangeScheduled(out var value)) {
    ///     // `value` is of type `SubscriptionPlanVersionChangeScheduledWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionPlanVersionChangeScheduled(
        [NotNullWhen(true)] out SubscriptionPlanVersionChangeScheduledWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionPlanVersionChangeScheduledWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionPlanVersionChangedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionPlanVersionChanged(out var value)) {
    ///     // `value` is of type `SubscriptionPlanVersionChangedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionPlanVersionChanged(
        [NotNullWhen(true)] out SubscriptionPlanVersionChangedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionPlanVersionChangedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionSpendExceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionSpendExceeded(out var value)) {
    ///     // `value` is of type `SubscriptionSpendExceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionSpendExceeded(
        [NotNullWhen(true)] out SubscriptionSpendExceededWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionSpendExceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionStartedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionStarted(out var value)) {
    ///     // `value` is of type `SubscriptionStartedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionStarted(
        [NotNullWhen(true)] out SubscriptionStartedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionStartedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionTrialEndedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionTrialEnded(out var value)) {
    ///     // `value` is of type `SubscriptionTrialEndedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionTrialEnded(
        [NotNullWhen(true)] out SubscriptionTrialEndedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionTrialEndedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionUsageExceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionUsageExceeded(out var value)) {
    ///     // `value` is of type `SubscriptionUsageExceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionUsageExceeded(
        [NotNullWhen(true)] out SubscriptionUsageExceededWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionUsageExceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TransactionAccountingSyncFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTransactionAccountingSyncFailed(out var value)) {
    ///     // `value` is of type `TransactionAccountingSyncFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTransactionAccountingSyncFailed(
        [NotNullWhen(true)] out TransactionAccountingSyncFailedWebhookEvent? value
    )
    {
        value = this.Value as TransactionAccountingSyncFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TransactionAccountingSyncSucceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTransactionAccountingSyncSucceeded(out var value)) {
    ///     // `value` is of type `TransactionAccountingSyncSucceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTransactionAccountingSyncSucceeded(
        [NotNullWhen(true)] out TransactionAccountingSyncSucceededWebhookEvent? value
    )
    {
        value = this.Value as TransactionAccountingSyncSucceededWebhookEvent;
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
    ///     (BackfillReflectedWebhookEvent value) =&gt; {...},
    ///     (BackfillRevertedWebhookEvent value) =&gt; {...},
    ///     (BillableMetricEditedWebhookEvent value) =&gt; {...},
    ///     (CreditBlockAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (CreditBlockAccountingSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (CreditNoteAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (CreditNoteAccountingSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (CreditNoteIssuedWebhookEvent value) =&gt; {...},
    ///     (CreditNoteMarkedAsVoidWebhookEvent value) =&gt; {...},
    ///     (CustomerAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (CustomerAccountingSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (CustomerBalanceTransactionCreatedWebhookEvent value) =&gt; {...},
    ///     (CustomerCreatedWebhookEvent value) =&gt; {...},
    ///     (CustomerCreditBalanceDepletedWebhookEvent value) =&gt; {...},
    ///     (CustomerCreditBalanceDroppedWebhookEvent value) =&gt; {...},
    ///     (CustomerCreditBalanceRecoveredWebhookEvent value) =&gt; {...},
    ///     (CustomerCreditLedgerIncrementedWebhookEvent value) =&gt; {...},
    ///     (CustomerEditedWebhookEvent value) =&gt; {...},
    ///     (DataExportsTransferErrorWebhookEvent value) =&gt; {...},
    ///     (DataExportsTransferSuccessWebhookEvent value) =&gt; {...},
    ///     (EventUnmatchedEventWebhookEvent value) =&gt; {...},
    ///     (IngestionUnmatchedCustomerIdsWebhookEvent value) =&gt; {...},
    ///     (InvoiceAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (InvoiceAccountingSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (InvoiceAutomationScheduleStepExecutedWebhookEvent value) =&gt; {...},
    ///     (InvoiceCostDataExportedWebhookEvent value) =&gt; {...},
    ///     (InvoiceDunningScheduleCreatedWebhookEvent value) =&gt; {...},
    ///     (InvoiceDunningScheduleEndedWebhookEvent value) =&gt; {...},
    ///     (InvoiceDunningScheduleResetWebhookEvent value) =&gt; {...},
    ///     (InvoiceDunningScheduleStepExecutedWebhookEvent value) =&gt; {...},
    ///     (InvoiceEditedWebhookEvent value) =&gt; {...},
    ///     (InvoiceInvoiceDateElapsedWebhookEvent value) =&gt; {...},
    ///     (InvoiceIssueFailedWebhookEvent value) =&gt; {...},
    ///     (InvoiceIssuedWebhookEvent value) =&gt; {...},
    ///     (InvoiceIssuedSummaryWebhookEvent value) =&gt; {...},
    ///     (InvoiceManuallyMarkedAsPaidWebhookEvent value) =&gt; {...},
    ///     (InvoiceManuallyMarkedAsVoidWebhookEvent value) =&gt; {...},
    ///     (InvoicePaymentFailedWebhookEvent value) =&gt; {...},
    ///     (InvoicePaymentProcessingWebhookEvent value) =&gt; {...},
    ///     (InvoicePaymentSucceededWebhookEvent value) =&gt; {...},
    ///     (InvoiceSyncFailedWebhookEvent value) =&gt; {...},
    ///     (InvoiceSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (InvoiceUndoMarkAsPaidWebhookEvent value) =&gt; {...},
    ///     (InvoiceDueDateRecalculationCanceledWebhookEvent value) =&gt; {...},
    ///     (InvoiceDueDateRecalculationCompletedWebhookEvent value) =&gt; {...},
    ///     (InvoiceDueDateRecalculationStartedWebhookEvent value) =&gt; {...},
    ///     (MetricEventsDroppedByWatermarkWebhookEvent value) =&gt; {...},
    ///     (PaymentMethodCreatedWebhookEvent value) =&gt; {...},
    ///     (PaymentMethodDeletedWebhookEvent value) =&gt; {...},
    ///     (PlanCreatedWebhookEvent value) =&gt; {...},
    ///     (PlanDefaultVersionSetWebhookEvent value) =&gt; {...},
    ///     (PlanEditedWebhookEvent value) =&gt; {...},
    ///     (PlanVersionCreatedWebhookEvent value) =&gt; {...},
    ///     (PriceEditedWebhookEvent value) =&gt; {...},
    ///     (ResourceEventTestWebhookEvent value) =&gt; {...},
    ///     (SalesOrderAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (SalesOrderAccountingSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionAccountingSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionAlertDisabledWebhookEvent value) =&gt; {...},
    ///     (SubscriptionCancellationScheduledWebhookEvent value) =&gt; {...},
    ///     (SubscriptionCancellationUnscheduledWebhookEvent value) =&gt; {...},
    ///     (SubscriptionCostExceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionCreatedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionEditedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionEndedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionFixedFeeQuantityUpdatedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionGroupedCostExceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionInvoicingThresholdExceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionLicenseAllocationResetWebhookEvent value) =&gt; {...},
    ///     (SubscriptionLicenseBalanceThresholdReachedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPlanChangeScheduledWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPlanChangedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPlanVersionChangeScheduledWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPlanVersionChangedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionSpendExceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionStartedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionTrialEndedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionUsageExceededWebhookEvent value) =&gt; {...},
    ///     (TransactionAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (TransactionAccountingSyncSucceededWebhookEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<BackfillReflectedWebhookEvent> backfillReflected,
        System::Action<BackfillRevertedWebhookEvent> backfillReverted,
        System::Action<BillableMetricEditedWebhookEvent> billableMetricEdited,
        System::Action<CreditBlockAccountingSyncFailedWebhookEvent> creditBlockAccountingSyncFailed,
        System::Action<CreditBlockAccountingSyncSucceededWebhookEvent> creditBlockAccountingSyncSucceeded,
        System::Action<CreditNoteAccountingSyncFailedWebhookEvent> creditNoteAccountingSyncFailed,
        System::Action<CreditNoteAccountingSyncSucceededWebhookEvent> creditNoteAccountingSyncSucceeded,
        System::Action<CreditNoteIssuedWebhookEvent> creditNoteIssued,
        System::Action<CreditNoteMarkedAsVoidWebhookEvent> creditNoteMarkedAsVoid,
        System::Action<CustomerAccountingSyncFailedWebhookEvent> customerAccountingSyncFailed,
        System::Action<CustomerAccountingSyncSucceededWebhookEvent> customerAccountingSyncSucceeded,
        System::Action<CustomerBalanceTransactionCreatedWebhookEvent> customerBalanceTransactionCreated,
        System::Action<CustomerCreatedWebhookEvent> customerCreated,
        System::Action<CustomerCreditBalanceDepletedWebhookEvent> customerCreditBalanceDepleted,
        System::Action<CustomerCreditBalanceDroppedWebhookEvent> customerCreditBalanceDropped,
        System::Action<CustomerCreditBalanceRecoveredWebhookEvent> customerCreditBalanceRecovered,
        System::Action<CustomerCreditLedgerIncrementedWebhookEvent> customerCreditLedgerIncremented,
        System::Action<CustomerEditedWebhookEvent> customerEdited,
        System::Action<DataExportsTransferErrorWebhookEvent> dataExportsTransferError,
        System::Action<DataExportsTransferSuccessWebhookEvent> dataExportsTransferSuccess,
        System::Action<EventUnmatchedEventWebhookEvent> eventUnmatchedEvent,
        System::Action<IngestionUnmatchedCustomerIdsWebhookEvent> ingestionUnmatchedCustomerIds,
        System::Action<InvoiceAccountingSyncFailedWebhookEvent> invoiceAccountingSyncFailed,
        System::Action<InvoiceAccountingSyncSucceededWebhookEvent> invoiceAccountingSyncSucceeded,
        System::Action<InvoiceAutomationScheduleStepExecutedWebhookEvent> invoiceAutomationScheduleStepExecuted,
        System::Action<InvoiceCostDataExportedWebhookEvent> invoiceCostDataExported,
        System::Action<InvoiceDunningScheduleCreatedWebhookEvent> invoiceDunningScheduleCreated,
        System::Action<InvoiceDunningScheduleEndedWebhookEvent> invoiceDunningScheduleEnded,
        System::Action<InvoiceDunningScheduleResetWebhookEvent> invoiceDunningScheduleReset,
        System::Action<InvoiceDunningScheduleStepExecutedWebhookEvent> invoiceDunningScheduleStepExecuted,
        System::Action<InvoiceEditedWebhookEvent> invoiceEdited,
        System::Action<InvoiceInvoiceDateElapsedWebhookEvent> invoiceInvoiceDateElapsed,
        System::Action<InvoiceIssueFailedWebhookEvent> invoiceIssueFailed,
        System::Action<InvoiceIssuedWebhookEvent> invoiceIssued,
        System::Action<InvoiceIssuedSummaryWebhookEvent> invoiceIssuedSummary,
        System::Action<InvoiceManuallyMarkedAsPaidWebhookEvent> invoiceManuallyMarkedAsPaid,
        System::Action<InvoiceManuallyMarkedAsVoidWebhookEvent> invoiceManuallyMarkedAsVoid,
        System::Action<InvoicePaymentFailedWebhookEvent> invoicePaymentFailed,
        System::Action<InvoicePaymentProcessingWebhookEvent> invoicePaymentProcessing,
        System::Action<InvoicePaymentSucceededWebhookEvent> invoicePaymentSucceeded,
        System::Action<InvoiceSyncFailedWebhookEvent> invoiceSyncFailed,
        System::Action<InvoiceSyncSucceededWebhookEvent> invoiceSyncSucceeded,
        System::Action<InvoiceUndoMarkAsPaidWebhookEvent> invoiceUndoMarkAsPaid,
        System::Action<InvoiceDueDateRecalculationCanceledWebhookEvent> invoiceDueDateRecalculationCanceled,
        System::Action<InvoiceDueDateRecalculationCompletedWebhookEvent> invoiceDueDateRecalculationCompleted,
        System::Action<InvoiceDueDateRecalculationStartedWebhookEvent> invoiceDueDateRecalculationStarted,
        System::Action<MetricEventsDroppedByWatermarkWebhookEvent> metricEventsDroppedByWatermark,
        System::Action<PaymentMethodCreatedWebhookEvent> paymentMethodCreated,
        System::Action<PaymentMethodDeletedWebhookEvent> paymentMethodDeleted,
        System::Action<PlanCreatedWebhookEvent> planCreated,
        System::Action<PlanDefaultVersionSetWebhookEvent> planDefaultVersionSet,
        System::Action<PlanEditedWebhookEvent> planEdited,
        System::Action<PlanVersionCreatedWebhookEvent> planVersionCreated,
        System::Action<PriceEditedWebhookEvent> priceEdited,
        System::Action<ResourceEventTestWebhookEvent> resourceEventTest,
        System::Action<SalesOrderAccountingSyncFailedWebhookEvent> salesOrderAccountingSyncFailed,
        System::Action<SalesOrderAccountingSyncSucceededWebhookEvent> salesOrderAccountingSyncSucceeded,
        System::Action<SubscriptionAccountingSyncFailedWebhookEvent> subscriptionAccountingSyncFailed,
        System::Action<SubscriptionAccountingSyncSucceededWebhookEvent> subscriptionAccountingSyncSucceeded,
        System::Action<SubscriptionAlertDisabledWebhookEvent> subscriptionAlertDisabled,
        System::Action<SubscriptionCancellationScheduledWebhookEvent> subscriptionCancellationScheduled,
        System::Action<SubscriptionCancellationUnscheduledWebhookEvent> subscriptionCancellationUnscheduled,
        System::Action<SubscriptionCostExceededWebhookEvent> subscriptionCostExceeded,
        System::Action<SubscriptionCreatedWebhookEvent> subscriptionCreated,
        System::Action<SubscriptionEditedWebhookEvent> subscriptionEdited,
        System::Action<SubscriptionEndedWebhookEvent> subscriptionEnded,
        System::Action<SubscriptionFixedFeeQuantityUpdatedWebhookEvent> subscriptionFixedFeeQuantityUpdated,
        System::Action<SubscriptionGroupedCostExceededWebhookEvent> subscriptionGroupedCostExceeded,
        System::Action<SubscriptionInvoicingThresholdExceededWebhookEvent> subscriptionInvoicingThresholdExceeded,
        System::Action<SubscriptionLicenseAllocationResetWebhookEvent> subscriptionLicenseAllocationReset,
        System::Action<SubscriptionLicenseBalanceThresholdReachedWebhookEvent> subscriptionLicenseBalanceThresholdReached,
        System::Action<SubscriptionPlanChangeScheduledWebhookEvent> subscriptionPlanChangeScheduled,
        System::Action<SubscriptionPlanChangedWebhookEvent> subscriptionPlanChanged,
        System::Action<SubscriptionPlanVersionChangeScheduledWebhookEvent> subscriptionPlanVersionChangeScheduled,
        System::Action<SubscriptionPlanVersionChangedWebhookEvent> subscriptionPlanVersionChanged,
        System::Action<SubscriptionSpendExceededWebhookEvent> subscriptionSpendExceeded,
        System::Action<SubscriptionStartedWebhookEvent> subscriptionStarted,
        System::Action<SubscriptionTrialEndedWebhookEvent> subscriptionTrialEnded,
        System::Action<SubscriptionUsageExceededWebhookEvent> subscriptionUsageExceeded,
        System::Action<TransactionAccountingSyncFailedWebhookEvent> transactionAccountingSyncFailed,
        System::Action<TransactionAccountingSyncSucceededWebhookEvent> transactionAccountingSyncSucceeded
    )
    {
        switch (this.Value)
        {
            case BackfillReflectedWebhookEvent value:
                backfillReflected(value);
                break;
            case BackfillRevertedWebhookEvent value:
                backfillReverted(value);
                break;
            case BillableMetricEditedWebhookEvent value:
                billableMetricEdited(value);
                break;
            case CreditBlockAccountingSyncFailedWebhookEvent value:
                creditBlockAccountingSyncFailed(value);
                break;
            case CreditBlockAccountingSyncSucceededWebhookEvent value:
                creditBlockAccountingSyncSucceeded(value);
                break;
            case CreditNoteAccountingSyncFailedWebhookEvent value:
                creditNoteAccountingSyncFailed(value);
                break;
            case CreditNoteAccountingSyncSucceededWebhookEvent value:
                creditNoteAccountingSyncSucceeded(value);
                break;
            case CreditNoteIssuedWebhookEvent value:
                creditNoteIssued(value);
                break;
            case CreditNoteMarkedAsVoidWebhookEvent value:
                creditNoteMarkedAsVoid(value);
                break;
            case CustomerAccountingSyncFailedWebhookEvent value:
                customerAccountingSyncFailed(value);
                break;
            case CustomerAccountingSyncSucceededWebhookEvent value:
                customerAccountingSyncSucceeded(value);
                break;
            case CustomerBalanceTransactionCreatedWebhookEvent value:
                customerBalanceTransactionCreated(value);
                break;
            case CustomerCreatedWebhookEvent value:
                customerCreated(value);
                break;
            case CustomerCreditBalanceDepletedWebhookEvent value:
                customerCreditBalanceDepleted(value);
                break;
            case CustomerCreditBalanceDroppedWebhookEvent value:
                customerCreditBalanceDropped(value);
                break;
            case CustomerCreditBalanceRecoveredWebhookEvent value:
                customerCreditBalanceRecovered(value);
                break;
            case CustomerCreditLedgerIncrementedWebhookEvent value:
                customerCreditLedgerIncremented(value);
                break;
            case CustomerEditedWebhookEvent value:
                customerEdited(value);
                break;
            case DataExportsTransferErrorWebhookEvent value:
                dataExportsTransferError(value);
                break;
            case DataExportsTransferSuccessWebhookEvent value:
                dataExportsTransferSuccess(value);
                break;
            case EventUnmatchedEventWebhookEvent value:
                eventUnmatchedEvent(value);
                break;
            case IngestionUnmatchedCustomerIdsWebhookEvent value:
                ingestionUnmatchedCustomerIds(value);
                break;
            case InvoiceAccountingSyncFailedWebhookEvent value:
                invoiceAccountingSyncFailed(value);
                break;
            case InvoiceAccountingSyncSucceededWebhookEvent value:
                invoiceAccountingSyncSucceeded(value);
                break;
            case InvoiceAutomationScheduleStepExecutedWebhookEvent value:
                invoiceAutomationScheduleStepExecuted(value);
                break;
            case InvoiceCostDataExportedWebhookEvent value:
                invoiceCostDataExported(value);
                break;
            case InvoiceDunningScheduleCreatedWebhookEvent value:
                invoiceDunningScheduleCreated(value);
                break;
            case InvoiceDunningScheduleEndedWebhookEvent value:
                invoiceDunningScheduleEnded(value);
                break;
            case InvoiceDunningScheduleResetWebhookEvent value:
                invoiceDunningScheduleReset(value);
                break;
            case InvoiceDunningScheduleStepExecutedWebhookEvent value:
                invoiceDunningScheduleStepExecuted(value);
                break;
            case InvoiceEditedWebhookEvent value:
                invoiceEdited(value);
                break;
            case InvoiceInvoiceDateElapsedWebhookEvent value:
                invoiceInvoiceDateElapsed(value);
                break;
            case InvoiceIssueFailedWebhookEvent value:
                invoiceIssueFailed(value);
                break;
            case InvoiceIssuedWebhookEvent value:
                invoiceIssued(value);
                break;
            case InvoiceIssuedSummaryWebhookEvent value:
                invoiceIssuedSummary(value);
                break;
            case InvoiceManuallyMarkedAsPaidWebhookEvent value:
                invoiceManuallyMarkedAsPaid(value);
                break;
            case InvoiceManuallyMarkedAsVoidWebhookEvent value:
                invoiceManuallyMarkedAsVoid(value);
                break;
            case InvoicePaymentFailedWebhookEvent value:
                invoicePaymentFailed(value);
                break;
            case InvoicePaymentProcessingWebhookEvent value:
                invoicePaymentProcessing(value);
                break;
            case InvoicePaymentSucceededWebhookEvent value:
                invoicePaymentSucceeded(value);
                break;
            case InvoiceSyncFailedWebhookEvent value:
                invoiceSyncFailed(value);
                break;
            case InvoiceSyncSucceededWebhookEvent value:
                invoiceSyncSucceeded(value);
                break;
            case InvoiceUndoMarkAsPaidWebhookEvent value:
                invoiceUndoMarkAsPaid(value);
                break;
            case InvoiceDueDateRecalculationCanceledWebhookEvent value:
                invoiceDueDateRecalculationCanceled(value);
                break;
            case InvoiceDueDateRecalculationCompletedWebhookEvent value:
                invoiceDueDateRecalculationCompleted(value);
                break;
            case InvoiceDueDateRecalculationStartedWebhookEvent value:
                invoiceDueDateRecalculationStarted(value);
                break;
            case MetricEventsDroppedByWatermarkWebhookEvent value:
                metricEventsDroppedByWatermark(value);
                break;
            case PaymentMethodCreatedWebhookEvent value:
                paymentMethodCreated(value);
                break;
            case PaymentMethodDeletedWebhookEvent value:
                paymentMethodDeleted(value);
                break;
            case PlanCreatedWebhookEvent value:
                planCreated(value);
                break;
            case PlanDefaultVersionSetWebhookEvent value:
                planDefaultVersionSet(value);
                break;
            case PlanEditedWebhookEvent value:
                planEdited(value);
                break;
            case PlanVersionCreatedWebhookEvent value:
                planVersionCreated(value);
                break;
            case PriceEditedWebhookEvent value:
                priceEdited(value);
                break;
            case ResourceEventTestWebhookEvent value:
                resourceEventTest(value);
                break;
            case SalesOrderAccountingSyncFailedWebhookEvent value:
                salesOrderAccountingSyncFailed(value);
                break;
            case SalesOrderAccountingSyncSucceededWebhookEvent value:
                salesOrderAccountingSyncSucceeded(value);
                break;
            case SubscriptionAccountingSyncFailedWebhookEvent value:
                subscriptionAccountingSyncFailed(value);
                break;
            case SubscriptionAccountingSyncSucceededWebhookEvent value:
                subscriptionAccountingSyncSucceeded(value);
                break;
            case SubscriptionAlertDisabledWebhookEvent value:
                subscriptionAlertDisabled(value);
                break;
            case SubscriptionCancellationScheduledWebhookEvent value:
                subscriptionCancellationScheduled(value);
                break;
            case SubscriptionCancellationUnscheduledWebhookEvent value:
                subscriptionCancellationUnscheduled(value);
                break;
            case SubscriptionCostExceededWebhookEvent value:
                subscriptionCostExceeded(value);
                break;
            case SubscriptionCreatedWebhookEvent value:
                subscriptionCreated(value);
                break;
            case SubscriptionEditedWebhookEvent value:
                subscriptionEdited(value);
                break;
            case SubscriptionEndedWebhookEvent value:
                subscriptionEnded(value);
                break;
            case SubscriptionFixedFeeQuantityUpdatedWebhookEvent value:
                subscriptionFixedFeeQuantityUpdated(value);
                break;
            case SubscriptionGroupedCostExceededWebhookEvent value:
                subscriptionGroupedCostExceeded(value);
                break;
            case SubscriptionInvoicingThresholdExceededWebhookEvent value:
                subscriptionInvoicingThresholdExceeded(value);
                break;
            case SubscriptionLicenseAllocationResetWebhookEvent value:
                subscriptionLicenseAllocationReset(value);
                break;
            case SubscriptionLicenseBalanceThresholdReachedWebhookEvent value:
                subscriptionLicenseBalanceThresholdReached(value);
                break;
            case SubscriptionPlanChangeScheduledWebhookEvent value:
                subscriptionPlanChangeScheduled(value);
                break;
            case SubscriptionPlanChangedWebhookEvent value:
                subscriptionPlanChanged(value);
                break;
            case SubscriptionPlanVersionChangeScheduledWebhookEvent value:
                subscriptionPlanVersionChangeScheduled(value);
                break;
            case SubscriptionPlanVersionChangedWebhookEvent value:
                subscriptionPlanVersionChanged(value);
                break;
            case SubscriptionSpendExceededWebhookEvent value:
                subscriptionSpendExceeded(value);
                break;
            case SubscriptionStartedWebhookEvent value:
                subscriptionStarted(value);
                break;
            case SubscriptionTrialEndedWebhookEvent value:
                subscriptionTrialEnded(value);
                break;
            case SubscriptionUsageExceededWebhookEvent value:
                subscriptionUsageExceeded(value);
                break;
            case TransactionAccountingSyncFailedWebhookEvent value:
                transactionAccountingSyncFailed(value);
                break;
            case TransactionAccountingSyncSucceededWebhookEvent value:
                transactionAccountingSyncSucceeded(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of UnwrapWebhookEvent"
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
    ///     (BackfillReflectedWebhookEvent value) =&gt; {...},
    ///     (BackfillRevertedWebhookEvent value) =&gt; {...},
    ///     (BillableMetricEditedWebhookEvent value) =&gt; {...},
    ///     (CreditBlockAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (CreditBlockAccountingSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (CreditNoteAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (CreditNoteAccountingSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (CreditNoteIssuedWebhookEvent value) =&gt; {...},
    ///     (CreditNoteMarkedAsVoidWebhookEvent value) =&gt; {...},
    ///     (CustomerAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (CustomerAccountingSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (CustomerBalanceTransactionCreatedWebhookEvent value) =&gt; {...},
    ///     (CustomerCreatedWebhookEvent value) =&gt; {...},
    ///     (CustomerCreditBalanceDepletedWebhookEvent value) =&gt; {...},
    ///     (CustomerCreditBalanceDroppedWebhookEvent value) =&gt; {...},
    ///     (CustomerCreditBalanceRecoveredWebhookEvent value) =&gt; {...},
    ///     (CustomerCreditLedgerIncrementedWebhookEvent value) =&gt; {...},
    ///     (CustomerEditedWebhookEvent value) =&gt; {...},
    ///     (DataExportsTransferErrorWebhookEvent value) =&gt; {...},
    ///     (DataExportsTransferSuccessWebhookEvent value) =&gt; {...},
    ///     (EventUnmatchedEventWebhookEvent value) =&gt; {...},
    ///     (IngestionUnmatchedCustomerIdsWebhookEvent value) =&gt; {...},
    ///     (InvoiceAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (InvoiceAccountingSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (InvoiceAutomationScheduleStepExecutedWebhookEvent value) =&gt; {...},
    ///     (InvoiceCostDataExportedWebhookEvent value) =&gt; {...},
    ///     (InvoiceDunningScheduleCreatedWebhookEvent value) =&gt; {...},
    ///     (InvoiceDunningScheduleEndedWebhookEvent value) =&gt; {...},
    ///     (InvoiceDunningScheduleResetWebhookEvent value) =&gt; {...},
    ///     (InvoiceDunningScheduleStepExecutedWebhookEvent value) =&gt; {...},
    ///     (InvoiceEditedWebhookEvent value) =&gt; {...},
    ///     (InvoiceInvoiceDateElapsedWebhookEvent value) =&gt; {...},
    ///     (InvoiceIssueFailedWebhookEvent value) =&gt; {...},
    ///     (InvoiceIssuedWebhookEvent value) =&gt; {...},
    ///     (InvoiceIssuedSummaryWebhookEvent value) =&gt; {...},
    ///     (InvoiceManuallyMarkedAsPaidWebhookEvent value) =&gt; {...},
    ///     (InvoiceManuallyMarkedAsVoidWebhookEvent value) =&gt; {...},
    ///     (InvoicePaymentFailedWebhookEvent value) =&gt; {...},
    ///     (InvoicePaymentProcessingWebhookEvent value) =&gt; {...},
    ///     (InvoicePaymentSucceededWebhookEvent value) =&gt; {...},
    ///     (InvoiceSyncFailedWebhookEvent value) =&gt; {...},
    ///     (InvoiceSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (InvoiceUndoMarkAsPaidWebhookEvent value) =&gt; {...},
    ///     (InvoiceDueDateRecalculationCanceledWebhookEvent value) =&gt; {...},
    ///     (InvoiceDueDateRecalculationCompletedWebhookEvent value) =&gt; {...},
    ///     (InvoiceDueDateRecalculationStartedWebhookEvent value) =&gt; {...},
    ///     (MetricEventsDroppedByWatermarkWebhookEvent value) =&gt; {...},
    ///     (PaymentMethodCreatedWebhookEvent value) =&gt; {...},
    ///     (PaymentMethodDeletedWebhookEvent value) =&gt; {...},
    ///     (PlanCreatedWebhookEvent value) =&gt; {...},
    ///     (PlanDefaultVersionSetWebhookEvent value) =&gt; {...},
    ///     (PlanEditedWebhookEvent value) =&gt; {...},
    ///     (PlanVersionCreatedWebhookEvent value) =&gt; {...},
    ///     (PriceEditedWebhookEvent value) =&gt; {...},
    ///     (ResourceEventTestWebhookEvent value) =&gt; {...},
    ///     (SalesOrderAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (SalesOrderAccountingSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionAccountingSyncSucceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionAlertDisabledWebhookEvent value) =&gt; {...},
    ///     (SubscriptionCancellationScheduledWebhookEvent value) =&gt; {...},
    ///     (SubscriptionCancellationUnscheduledWebhookEvent value) =&gt; {...},
    ///     (SubscriptionCostExceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionCreatedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionEditedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionEndedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionFixedFeeQuantityUpdatedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionGroupedCostExceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionInvoicingThresholdExceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionLicenseAllocationResetWebhookEvent value) =&gt; {...},
    ///     (SubscriptionLicenseBalanceThresholdReachedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPlanChangeScheduledWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPlanChangedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPlanVersionChangeScheduledWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPlanVersionChangedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionSpendExceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionStartedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionTrialEndedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionUsageExceededWebhookEvent value) =&gt; {...},
    ///     (TransactionAccountingSyncFailedWebhookEvent value) =&gt; {...},
    ///     (TransactionAccountingSyncSucceededWebhookEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<BackfillReflectedWebhookEvent, T> backfillReflected,
        System::Func<BackfillRevertedWebhookEvent, T> backfillReverted,
        System::Func<BillableMetricEditedWebhookEvent, T> billableMetricEdited,
        System::Func<
            CreditBlockAccountingSyncFailedWebhookEvent,
            T
        > creditBlockAccountingSyncFailed,
        System::Func<
            CreditBlockAccountingSyncSucceededWebhookEvent,
            T
        > creditBlockAccountingSyncSucceeded,
        System::Func<CreditNoteAccountingSyncFailedWebhookEvent, T> creditNoteAccountingSyncFailed,
        System::Func<
            CreditNoteAccountingSyncSucceededWebhookEvent,
            T
        > creditNoteAccountingSyncSucceeded,
        System::Func<CreditNoteIssuedWebhookEvent, T> creditNoteIssued,
        System::Func<CreditNoteMarkedAsVoidWebhookEvent, T> creditNoteMarkedAsVoid,
        System::Func<CustomerAccountingSyncFailedWebhookEvent, T> customerAccountingSyncFailed,
        System::Func<
            CustomerAccountingSyncSucceededWebhookEvent,
            T
        > customerAccountingSyncSucceeded,
        System::Func<
            CustomerBalanceTransactionCreatedWebhookEvent,
            T
        > customerBalanceTransactionCreated,
        System::Func<CustomerCreatedWebhookEvent, T> customerCreated,
        System::Func<CustomerCreditBalanceDepletedWebhookEvent, T> customerCreditBalanceDepleted,
        System::Func<CustomerCreditBalanceDroppedWebhookEvent, T> customerCreditBalanceDropped,
        System::Func<CustomerCreditBalanceRecoveredWebhookEvent, T> customerCreditBalanceRecovered,
        System::Func<
            CustomerCreditLedgerIncrementedWebhookEvent,
            T
        > customerCreditLedgerIncremented,
        System::Func<CustomerEditedWebhookEvent, T> customerEdited,
        System::Func<DataExportsTransferErrorWebhookEvent, T> dataExportsTransferError,
        System::Func<DataExportsTransferSuccessWebhookEvent, T> dataExportsTransferSuccess,
        System::Func<EventUnmatchedEventWebhookEvent, T> eventUnmatchedEvent,
        System::Func<IngestionUnmatchedCustomerIdsWebhookEvent, T> ingestionUnmatchedCustomerIds,
        System::Func<InvoiceAccountingSyncFailedWebhookEvent, T> invoiceAccountingSyncFailed,
        System::Func<InvoiceAccountingSyncSucceededWebhookEvent, T> invoiceAccountingSyncSucceeded,
        System::Func<
            InvoiceAutomationScheduleStepExecutedWebhookEvent,
            T
        > invoiceAutomationScheduleStepExecuted,
        System::Func<InvoiceCostDataExportedWebhookEvent, T> invoiceCostDataExported,
        System::Func<InvoiceDunningScheduleCreatedWebhookEvent, T> invoiceDunningScheduleCreated,
        System::Func<InvoiceDunningScheduleEndedWebhookEvent, T> invoiceDunningScheduleEnded,
        System::Func<InvoiceDunningScheduleResetWebhookEvent, T> invoiceDunningScheduleReset,
        System::Func<
            InvoiceDunningScheduleStepExecutedWebhookEvent,
            T
        > invoiceDunningScheduleStepExecuted,
        System::Func<InvoiceEditedWebhookEvent, T> invoiceEdited,
        System::Func<InvoiceInvoiceDateElapsedWebhookEvent, T> invoiceInvoiceDateElapsed,
        System::Func<InvoiceIssueFailedWebhookEvent, T> invoiceIssueFailed,
        System::Func<InvoiceIssuedWebhookEvent, T> invoiceIssued,
        System::Func<InvoiceIssuedSummaryWebhookEvent, T> invoiceIssuedSummary,
        System::Func<InvoiceManuallyMarkedAsPaidWebhookEvent, T> invoiceManuallyMarkedAsPaid,
        System::Func<InvoiceManuallyMarkedAsVoidWebhookEvent, T> invoiceManuallyMarkedAsVoid,
        System::Func<InvoicePaymentFailedWebhookEvent, T> invoicePaymentFailed,
        System::Func<InvoicePaymentProcessingWebhookEvent, T> invoicePaymentProcessing,
        System::Func<InvoicePaymentSucceededWebhookEvent, T> invoicePaymentSucceeded,
        System::Func<InvoiceSyncFailedWebhookEvent, T> invoiceSyncFailed,
        System::Func<InvoiceSyncSucceededWebhookEvent, T> invoiceSyncSucceeded,
        System::Func<InvoiceUndoMarkAsPaidWebhookEvent, T> invoiceUndoMarkAsPaid,
        System::Func<
            InvoiceDueDateRecalculationCanceledWebhookEvent,
            T
        > invoiceDueDateRecalculationCanceled,
        System::Func<
            InvoiceDueDateRecalculationCompletedWebhookEvent,
            T
        > invoiceDueDateRecalculationCompleted,
        System::Func<
            InvoiceDueDateRecalculationStartedWebhookEvent,
            T
        > invoiceDueDateRecalculationStarted,
        System::Func<MetricEventsDroppedByWatermarkWebhookEvent, T> metricEventsDroppedByWatermark,
        System::Func<PaymentMethodCreatedWebhookEvent, T> paymentMethodCreated,
        System::Func<PaymentMethodDeletedWebhookEvent, T> paymentMethodDeleted,
        System::Func<PlanCreatedWebhookEvent, T> planCreated,
        System::Func<PlanDefaultVersionSetWebhookEvent, T> planDefaultVersionSet,
        System::Func<PlanEditedWebhookEvent, T> planEdited,
        System::Func<PlanVersionCreatedWebhookEvent, T> planVersionCreated,
        System::Func<PriceEditedWebhookEvent, T> priceEdited,
        System::Func<ResourceEventTestWebhookEvent, T> resourceEventTest,
        System::Func<SalesOrderAccountingSyncFailedWebhookEvent, T> salesOrderAccountingSyncFailed,
        System::Func<
            SalesOrderAccountingSyncSucceededWebhookEvent,
            T
        > salesOrderAccountingSyncSucceeded,
        System::Func<
            SubscriptionAccountingSyncFailedWebhookEvent,
            T
        > subscriptionAccountingSyncFailed,
        System::Func<
            SubscriptionAccountingSyncSucceededWebhookEvent,
            T
        > subscriptionAccountingSyncSucceeded,
        System::Func<SubscriptionAlertDisabledWebhookEvent, T> subscriptionAlertDisabled,
        System::Func<
            SubscriptionCancellationScheduledWebhookEvent,
            T
        > subscriptionCancellationScheduled,
        System::Func<
            SubscriptionCancellationUnscheduledWebhookEvent,
            T
        > subscriptionCancellationUnscheduled,
        System::Func<SubscriptionCostExceededWebhookEvent, T> subscriptionCostExceeded,
        System::Func<SubscriptionCreatedWebhookEvent, T> subscriptionCreated,
        System::Func<SubscriptionEditedWebhookEvent, T> subscriptionEdited,
        System::Func<SubscriptionEndedWebhookEvent, T> subscriptionEnded,
        System::Func<
            SubscriptionFixedFeeQuantityUpdatedWebhookEvent,
            T
        > subscriptionFixedFeeQuantityUpdated,
        System::Func<
            SubscriptionGroupedCostExceededWebhookEvent,
            T
        > subscriptionGroupedCostExceeded,
        System::Func<
            SubscriptionInvoicingThresholdExceededWebhookEvent,
            T
        > subscriptionInvoicingThresholdExceeded,
        System::Func<
            SubscriptionLicenseAllocationResetWebhookEvent,
            T
        > subscriptionLicenseAllocationReset,
        System::Func<
            SubscriptionLicenseBalanceThresholdReachedWebhookEvent,
            T
        > subscriptionLicenseBalanceThresholdReached,
        System::Func<
            SubscriptionPlanChangeScheduledWebhookEvent,
            T
        > subscriptionPlanChangeScheduled,
        System::Func<SubscriptionPlanChangedWebhookEvent, T> subscriptionPlanChanged,
        System::Func<
            SubscriptionPlanVersionChangeScheduledWebhookEvent,
            T
        > subscriptionPlanVersionChangeScheduled,
        System::Func<SubscriptionPlanVersionChangedWebhookEvent, T> subscriptionPlanVersionChanged,
        System::Func<SubscriptionSpendExceededWebhookEvent, T> subscriptionSpendExceeded,
        System::Func<SubscriptionStartedWebhookEvent, T> subscriptionStarted,
        System::Func<SubscriptionTrialEndedWebhookEvent, T> subscriptionTrialEnded,
        System::Func<SubscriptionUsageExceededWebhookEvent, T> subscriptionUsageExceeded,
        System::Func<
            TransactionAccountingSyncFailedWebhookEvent,
            T
        > transactionAccountingSyncFailed,
        System::Func<
            TransactionAccountingSyncSucceededWebhookEvent,
            T
        > transactionAccountingSyncSucceeded
    )
    {
        return this.Value switch
        {
            BackfillReflectedWebhookEvent value => backfillReflected(value),
            BackfillRevertedWebhookEvent value => backfillReverted(value),
            BillableMetricEditedWebhookEvent value => billableMetricEdited(value),
            CreditBlockAccountingSyncFailedWebhookEvent value => creditBlockAccountingSyncFailed(
                value
            ),
            CreditBlockAccountingSyncSucceededWebhookEvent value =>
                creditBlockAccountingSyncSucceeded(value),
            CreditNoteAccountingSyncFailedWebhookEvent value => creditNoteAccountingSyncFailed(
                value
            ),
            CreditNoteAccountingSyncSucceededWebhookEvent value =>
                creditNoteAccountingSyncSucceeded(value),
            CreditNoteIssuedWebhookEvent value => creditNoteIssued(value),
            CreditNoteMarkedAsVoidWebhookEvent value => creditNoteMarkedAsVoid(value),
            CustomerAccountingSyncFailedWebhookEvent value => customerAccountingSyncFailed(value),
            CustomerAccountingSyncSucceededWebhookEvent value => customerAccountingSyncSucceeded(
                value
            ),
            CustomerBalanceTransactionCreatedWebhookEvent value =>
                customerBalanceTransactionCreated(value),
            CustomerCreatedWebhookEvent value => customerCreated(value),
            CustomerCreditBalanceDepletedWebhookEvent value => customerCreditBalanceDepleted(value),
            CustomerCreditBalanceDroppedWebhookEvent value => customerCreditBalanceDropped(value),
            CustomerCreditBalanceRecoveredWebhookEvent value => customerCreditBalanceRecovered(
                value
            ),
            CustomerCreditLedgerIncrementedWebhookEvent value => customerCreditLedgerIncremented(
                value
            ),
            CustomerEditedWebhookEvent value => customerEdited(value),
            DataExportsTransferErrorWebhookEvent value => dataExportsTransferError(value),
            DataExportsTransferSuccessWebhookEvent value => dataExportsTransferSuccess(value),
            EventUnmatchedEventWebhookEvent value => eventUnmatchedEvent(value),
            IngestionUnmatchedCustomerIdsWebhookEvent value => ingestionUnmatchedCustomerIds(value),
            InvoiceAccountingSyncFailedWebhookEvent value => invoiceAccountingSyncFailed(value),
            InvoiceAccountingSyncSucceededWebhookEvent value => invoiceAccountingSyncSucceeded(
                value
            ),
            InvoiceAutomationScheduleStepExecutedWebhookEvent value =>
                invoiceAutomationScheduleStepExecuted(value),
            InvoiceCostDataExportedWebhookEvent value => invoiceCostDataExported(value),
            InvoiceDunningScheduleCreatedWebhookEvent value => invoiceDunningScheduleCreated(value),
            InvoiceDunningScheduleEndedWebhookEvent value => invoiceDunningScheduleEnded(value),
            InvoiceDunningScheduleResetWebhookEvent value => invoiceDunningScheduleReset(value),
            InvoiceDunningScheduleStepExecutedWebhookEvent value =>
                invoiceDunningScheduleStepExecuted(value),
            InvoiceEditedWebhookEvent value => invoiceEdited(value),
            InvoiceInvoiceDateElapsedWebhookEvent value => invoiceInvoiceDateElapsed(value),
            InvoiceIssueFailedWebhookEvent value => invoiceIssueFailed(value),
            InvoiceIssuedWebhookEvent value => invoiceIssued(value),
            InvoiceIssuedSummaryWebhookEvent value => invoiceIssuedSummary(value),
            InvoiceManuallyMarkedAsPaidWebhookEvent value => invoiceManuallyMarkedAsPaid(value),
            InvoiceManuallyMarkedAsVoidWebhookEvent value => invoiceManuallyMarkedAsVoid(value),
            InvoicePaymentFailedWebhookEvent value => invoicePaymentFailed(value),
            InvoicePaymentProcessingWebhookEvent value => invoicePaymentProcessing(value),
            InvoicePaymentSucceededWebhookEvent value => invoicePaymentSucceeded(value),
            InvoiceSyncFailedWebhookEvent value => invoiceSyncFailed(value),
            InvoiceSyncSucceededWebhookEvent value => invoiceSyncSucceeded(value),
            InvoiceUndoMarkAsPaidWebhookEvent value => invoiceUndoMarkAsPaid(value),
            InvoiceDueDateRecalculationCanceledWebhookEvent value =>
                invoiceDueDateRecalculationCanceled(value),
            InvoiceDueDateRecalculationCompletedWebhookEvent value =>
                invoiceDueDateRecalculationCompleted(value),
            InvoiceDueDateRecalculationStartedWebhookEvent value =>
                invoiceDueDateRecalculationStarted(value),
            MetricEventsDroppedByWatermarkWebhookEvent value => metricEventsDroppedByWatermark(
                value
            ),
            PaymentMethodCreatedWebhookEvent value => paymentMethodCreated(value),
            PaymentMethodDeletedWebhookEvent value => paymentMethodDeleted(value),
            PlanCreatedWebhookEvent value => planCreated(value),
            PlanDefaultVersionSetWebhookEvent value => planDefaultVersionSet(value),
            PlanEditedWebhookEvent value => planEdited(value),
            PlanVersionCreatedWebhookEvent value => planVersionCreated(value),
            PriceEditedWebhookEvent value => priceEdited(value),
            ResourceEventTestWebhookEvent value => resourceEventTest(value),
            SalesOrderAccountingSyncFailedWebhookEvent value => salesOrderAccountingSyncFailed(
                value
            ),
            SalesOrderAccountingSyncSucceededWebhookEvent value =>
                salesOrderAccountingSyncSucceeded(value),
            SubscriptionAccountingSyncFailedWebhookEvent value => subscriptionAccountingSyncFailed(
                value
            ),
            SubscriptionAccountingSyncSucceededWebhookEvent value =>
                subscriptionAccountingSyncSucceeded(value),
            SubscriptionAlertDisabledWebhookEvent value => subscriptionAlertDisabled(value),
            SubscriptionCancellationScheduledWebhookEvent value =>
                subscriptionCancellationScheduled(value),
            SubscriptionCancellationUnscheduledWebhookEvent value =>
                subscriptionCancellationUnscheduled(value),
            SubscriptionCostExceededWebhookEvent value => subscriptionCostExceeded(value),
            SubscriptionCreatedWebhookEvent value => subscriptionCreated(value),
            SubscriptionEditedWebhookEvent value => subscriptionEdited(value),
            SubscriptionEndedWebhookEvent value => subscriptionEnded(value),
            SubscriptionFixedFeeQuantityUpdatedWebhookEvent value =>
                subscriptionFixedFeeQuantityUpdated(value),
            SubscriptionGroupedCostExceededWebhookEvent value => subscriptionGroupedCostExceeded(
                value
            ),
            SubscriptionInvoicingThresholdExceededWebhookEvent value =>
                subscriptionInvoicingThresholdExceeded(value),
            SubscriptionLicenseAllocationResetWebhookEvent value =>
                subscriptionLicenseAllocationReset(value),
            SubscriptionLicenseBalanceThresholdReachedWebhookEvent value =>
                subscriptionLicenseBalanceThresholdReached(value),
            SubscriptionPlanChangeScheduledWebhookEvent value => subscriptionPlanChangeScheduled(
                value
            ),
            SubscriptionPlanChangedWebhookEvent value => subscriptionPlanChanged(value),
            SubscriptionPlanVersionChangeScheduledWebhookEvent value =>
                subscriptionPlanVersionChangeScheduled(value),
            SubscriptionPlanVersionChangedWebhookEvent value => subscriptionPlanVersionChanged(
                value
            ),
            SubscriptionSpendExceededWebhookEvent value => subscriptionSpendExceeded(value),
            SubscriptionStartedWebhookEvent value => subscriptionStarted(value),
            SubscriptionTrialEndedWebhookEvent value => subscriptionTrialEnded(value),
            SubscriptionUsageExceededWebhookEvent value => subscriptionUsageExceeded(value),
            TransactionAccountingSyncFailedWebhookEvent value => transactionAccountingSyncFailed(
                value
            ),
            TransactionAccountingSyncSucceededWebhookEvent value =>
                transactionAccountingSyncSucceeded(value),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of UnwrapWebhookEvent"
            ),
        };
    }

    public static implicit operator UnwrapWebhookEvent(BackfillReflectedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(BackfillRevertedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(BillableMetricEditedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        CreditBlockAccountingSyncFailedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        CreditBlockAccountingSyncSucceededWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        CreditNoteAccountingSyncFailedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        CreditNoteAccountingSyncSucceededWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(CreditNoteIssuedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(CreditNoteMarkedAsVoidWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        CustomerAccountingSyncFailedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        CustomerAccountingSyncSucceededWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        CustomerBalanceTransactionCreatedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(CustomerCreatedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        CustomerCreditBalanceDepletedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        CustomerCreditBalanceDroppedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        CustomerCreditBalanceRecoveredWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        CustomerCreditLedgerIncrementedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(CustomerEditedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        DataExportsTransferErrorWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        DataExportsTransferSuccessWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(EventUnmatchedEventWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        IngestionUnmatchedCustomerIdsWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoiceAccountingSyncFailedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoiceAccountingSyncSucceededWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoiceAutomationScheduleStepExecutedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(InvoiceCostDataExportedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoiceDunningScheduleCreatedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoiceDunningScheduleEndedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoiceDunningScheduleResetWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoiceDunningScheduleStepExecutedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(InvoiceEditedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoiceInvoiceDateElapsedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(InvoiceIssueFailedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(InvoiceIssuedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(InvoiceIssuedSummaryWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoiceManuallyMarkedAsPaidWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoiceManuallyMarkedAsVoidWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(InvoicePaymentFailedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoicePaymentProcessingWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(InvoicePaymentSucceededWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(InvoiceSyncFailedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(InvoiceSyncSucceededWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(InvoiceUndoMarkAsPaidWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoiceDueDateRecalculationCanceledWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoiceDueDateRecalculationCompletedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        InvoiceDueDateRecalculationStartedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        MetricEventsDroppedByWatermarkWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(PaymentMethodCreatedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(PaymentMethodDeletedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(PlanCreatedWebhookEvent value) => new(value);

    public static implicit operator UnwrapWebhookEvent(PlanDefaultVersionSetWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(PlanEditedWebhookEvent value) => new(value);

    public static implicit operator UnwrapWebhookEvent(PlanVersionCreatedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(PriceEditedWebhookEvent value) => new(value);

    public static implicit operator UnwrapWebhookEvent(ResourceEventTestWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        SalesOrderAccountingSyncFailedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SalesOrderAccountingSyncSucceededWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionAccountingSyncFailedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionAccountingSyncSucceededWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionAlertDisabledWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionCancellationScheduledWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionCancellationUnscheduledWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionCostExceededWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(SubscriptionCreatedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(SubscriptionEditedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(SubscriptionEndedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionFixedFeeQuantityUpdatedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionGroupedCostExceededWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionInvoicingThresholdExceededWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionLicenseAllocationResetWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionLicenseBalanceThresholdReachedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionPlanChangeScheduledWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(SubscriptionPlanChangedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionPlanVersionChangeScheduledWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionPlanVersionChangedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionSpendExceededWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(SubscriptionStartedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(SubscriptionTrialEndedWebhookEvent value) =>
        new(value);

    public static implicit operator UnwrapWebhookEvent(
        SubscriptionUsageExceededWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        TransactionAccountingSyncFailedWebhookEvent value
    ) => new(value);

    public static implicit operator UnwrapWebhookEvent(
        TransactionAccountingSyncSucceededWebhookEvent value
    ) => new(value);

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
                "Data did not match any variant of UnwrapWebhookEvent"
            );
        }
        this.Switch(
            (backfillReflected) => backfillReflected.Validate(),
            (backfillReverted) => backfillReverted.Validate(),
            (billableMetricEdited) => billableMetricEdited.Validate(),
            (creditBlockAccountingSyncFailed) => creditBlockAccountingSyncFailed.Validate(),
            (creditBlockAccountingSyncSucceeded) => creditBlockAccountingSyncSucceeded.Validate(),
            (creditNoteAccountingSyncFailed) => creditNoteAccountingSyncFailed.Validate(),
            (creditNoteAccountingSyncSucceeded) => creditNoteAccountingSyncSucceeded.Validate(),
            (creditNoteIssued) => creditNoteIssued.Validate(),
            (creditNoteMarkedAsVoid) => creditNoteMarkedAsVoid.Validate(),
            (customerAccountingSyncFailed) => customerAccountingSyncFailed.Validate(),
            (customerAccountingSyncSucceeded) => customerAccountingSyncSucceeded.Validate(),
            (customerBalanceTransactionCreated) => customerBalanceTransactionCreated.Validate(),
            (customerCreated) => customerCreated.Validate(),
            (customerCreditBalanceDepleted) => customerCreditBalanceDepleted.Validate(),
            (customerCreditBalanceDropped) => customerCreditBalanceDropped.Validate(),
            (customerCreditBalanceRecovered) => customerCreditBalanceRecovered.Validate(),
            (customerCreditLedgerIncremented) => customerCreditLedgerIncremented.Validate(),
            (customerEdited) => customerEdited.Validate(),
            (dataExportsTransferError) => dataExportsTransferError.Validate(),
            (dataExportsTransferSuccess) => dataExportsTransferSuccess.Validate(),
            (eventUnmatchedEvent) => eventUnmatchedEvent.Validate(),
            (ingestionUnmatchedCustomerIds) => ingestionUnmatchedCustomerIds.Validate(),
            (invoiceAccountingSyncFailed) => invoiceAccountingSyncFailed.Validate(),
            (invoiceAccountingSyncSucceeded) => invoiceAccountingSyncSucceeded.Validate(),
            (invoiceAutomationScheduleStepExecuted) =>
                invoiceAutomationScheduleStepExecuted.Validate(),
            (invoiceCostDataExported) => invoiceCostDataExported.Validate(),
            (invoiceDunningScheduleCreated) => invoiceDunningScheduleCreated.Validate(),
            (invoiceDunningScheduleEnded) => invoiceDunningScheduleEnded.Validate(),
            (invoiceDunningScheduleReset) => invoiceDunningScheduleReset.Validate(),
            (invoiceDunningScheduleStepExecuted) => invoiceDunningScheduleStepExecuted.Validate(),
            (invoiceEdited) => invoiceEdited.Validate(),
            (invoiceInvoiceDateElapsed) => invoiceInvoiceDateElapsed.Validate(),
            (invoiceIssueFailed) => invoiceIssueFailed.Validate(),
            (invoiceIssued) => invoiceIssued.Validate(),
            (invoiceIssuedSummary) => invoiceIssuedSummary.Validate(),
            (invoiceManuallyMarkedAsPaid) => invoiceManuallyMarkedAsPaid.Validate(),
            (invoiceManuallyMarkedAsVoid) => invoiceManuallyMarkedAsVoid.Validate(),
            (invoicePaymentFailed) => invoicePaymentFailed.Validate(),
            (invoicePaymentProcessing) => invoicePaymentProcessing.Validate(),
            (invoicePaymentSucceeded) => invoicePaymentSucceeded.Validate(),
            (invoiceSyncFailed) => invoiceSyncFailed.Validate(),
            (invoiceSyncSucceeded) => invoiceSyncSucceeded.Validate(),
            (invoiceUndoMarkAsPaid) => invoiceUndoMarkAsPaid.Validate(),
            (invoiceDueDateRecalculationCanceled) => invoiceDueDateRecalculationCanceled.Validate(),
            (invoiceDueDateRecalculationCompleted) =>
                invoiceDueDateRecalculationCompleted.Validate(),
            (invoiceDueDateRecalculationStarted) => invoiceDueDateRecalculationStarted.Validate(),
            (metricEventsDroppedByWatermark) => metricEventsDroppedByWatermark.Validate(),
            (paymentMethodCreated) => paymentMethodCreated.Validate(),
            (paymentMethodDeleted) => paymentMethodDeleted.Validate(),
            (planCreated) => planCreated.Validate(),
            (planDefaultVersionSet) => planDefaultVersionSet.Validate(),
            (planEdited) => planEdited.Validate(),
            (planVersionCreated) => planVersionCreated.Validate(),
            (priceEdited) => priceEdited.Validate(),
            (resourceEventTest) => resourceEventTest.Validate(),
            (salesOrderAccountingSyncFailed) => salesOrderAccountingSyncFailed.Validate(),
            (salesOrderAccountingSyncSucceeded) => salesOrderAccountingSyncSucceeded.Validate(),
            (subscriptionAccountingSyncFailed) => subscriptionAccountingSyncFailed.Validate(),
            (subscriptionAccountingSyncSucceeded) => subscriptionAccountingSyncSucceeded.Validate(),
            (subscriptionAlertDisabled) => subscriptionAlertDisabled.Validate(),
            (subscriptionCancellationScheduled) => subscriptionCancellationScheduled.Validate(),
            (subscriptionCancellationUnscheduled) => subscriptionCancellationUnscheduled.Validate(),
            (subscriptionCostExceeded) => subscriptionCostExceeded.Validate(),
            (subscriptionCreated) => subscriptionCreated.Validate(),
            (subscriptionEdited) => subscriptionEdited.Validate(),
            (subscriptionEnded) => subscriptionEnded.Validate(),
            (subscriptionFixedFeeQuantityUpdated) => subscriptionFixedFeeQuantityUpdated.Validate(),
            (subscriptionGroupedCostExceeded) => subscriptionGroupedCostExceeded.Validate(),
            (subscriptionInvoicingThresholdExceeded) =>
                subscriptionInvoicingThresholdExceeded.Validate(),
            (subscriptionLicenseAllocationReset) => subscriptionLicenseAllocationReset.Validate(),
            (subscriptionLicenseBalanceThresholdReached) =>
                subscriptionLicenseBalanceThresholdReached.Validate(),
            (subscriptionPlanChangeScheduled) => subscriptionPlanChangeScheduled.Validate(),
            (subscriptionPlanChanged) => subscriptionPlanChanged.Validate(),
            (subscriptionPlanVersionChangeScheduled) =>
                subscriptionPlanVersionChangeScheduled.Validate(),
            (subscriptionPlanVersionChanged) => subscriptionPlanVersionChanged.Validate(),
            (subscriptionSpendExceeded) => subscriptionSpendExceeded.Validate(),
            (subscriptionStarted) => subscriptionStarted.Validate(),
            (subscriptionTrialEnded) => subscriptionTrialEnded.Validate(),
            (subscriptionUsageExceeded) => subscriptionUsageExceeded.Validate(),
            (transactionAccountingSyncFailed) => transactionAccountingSyncFailed.Validate(),
            (transactionAccountingSyncSucceeded) => transactionAccountingSyncSucceeded.Validate()
        );
    }

    public virtual bool Equals(UnwrapWebhookEvent? other) =>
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
            BackfillReflectedWebhookEvent _ => 0,
            BackfillRevertedWebhookEvent _ => 1,
            BillableMetricEditedWebhookEvent _ => 2,
            CreditBlockAccountingSyncFailedWebhookEvent _ => 3,
            CreditBlockAccountingSyncSucceededWebhookEvent _ => 4,
            CreditNoteAccountingSyncFailedWebhookEvent _ => 5,
            CreditNoteAccountingSyncSucceededWebhookEvent _ => 6,
            CreditNoteIssuedWebhookEvent _ => 7,
            CreditNoteMarkedAsVoidWebhookEvent _ => 8,
            CustomerAccountingSyncFailedWebhookEvent _ => 9,
            CustomerAccountingSyncSucceededWebhookEvent _ => 10,
            CustomerBalanceTransactionCreatedWebhookEvent _ => 11,
            CustomerCreatedWebhookEvent _ => 12,
            CustomerCreditBalanceDepletedWebhookEvent _ => 13,
            CustomerCreditBalanceDroppedWebhookEvent _ => 14,
            CustomerCreditBalanceRecoveredWebhookEvent _ => 15,
            CustomerCreditLedgerIncrementedWebhookEvent _ => 16,
            CustomerEditedWebhookEvent _ => 17,
            DataExportsTransferErrorWebhookEvent _ => 18,
            DataExportsTransferSuccessWebhookEvent _ => 19,
            EventUnmatchedEventWebhookEvent _ => 20,
            IngestionUnmatchedCustomerIdsWebhookEvent _ => 21,
            InvoiceAccountingSyncFailedWebhookEvent _ => 22,
            InvoiceAccountingSyncSucceededWebhookEvent _ => 23,
            InvoiceAutomationScheduleStepExecutedWebhookEvent _ => 24,
            InvoiceCostDataExportedWebhookEvent _ => 25,
            InvoiceDunningScheduleCreatedWebhookEvent _ => 26,
            InvoiceDunningScheduleEndedWebhookEvent _ => 27,
            InvoiceDunningScheduleResetWebhookEvent _ => 28,
            InvoiceDunningScheduleStepExecutedWebhookEvent _ => 29,
            InvoiceEditedWebhookEvent _ => 30,
            InvoiceInvoiceDateElapsedWebhookEvent _ => 31,
            InvoiceIssueFailedWebhookEvent _ => 32,
            InvoiceIssuedWebhookEvent _ => 33,
            InvoiceIssuedSummaryWebhookEvent _ => 34,
            InvoiceManuallyMarkedAsPaidWebhookEvent _ => 35,
            InvoiceManuallyMarkedAsVoidWebhookEvent _ => 36,
            InvoicePaymentFailedWebhookEvent _ => 37,
            InvoicePaymentProcessingWebhookEvent _ => 38,
            InvoicePaymentSucceededWebhookEvent _ => 39,
            InvoiceSyncFailedWebhookEvent _ => 40,
            InvoiceSyncSucceededWebhookEvent _ => 41,
            InvoiceUndoMarkAsPaidWebhookEvent _ => 42,
            InvoiceDueDateRecalculationCanceledWebhookEvent _ => 43,
            InvoiceDueDateRecalculationCompletedWebhookEvent _ => 44,
            InvoiceDueDateRecalculationStartedWebhookEvent _ => 45,
            MetricEventsDroppedByWatermarkWebhookEvent _ => 46,
            PaymentMethodCreatedWebhookEvent _ => 47,
            PaymentMethodDeletedWebhookEvent _ => 48,
            PlanCreatedWebhookEvent _ => 49,
            PlanDefaultVersionSetWebhookEvent _ => 50,
            PlanEditedWebhookEvent _ => 51,
            PlanVersionCreatedWebhookEvent _ => 52,
            PriceEditedWebhookEvent _ => 53,
            ResourceEventTestWebhookEvent _ => 54,
            SalesOrderAccountingSyncFailedWebhookEvent _ => 55,
            SalesOrderAccountingSyncSucceededWebhookEvent _ => 56,
            SubscriptionAccountingSyncFailedWebhookEvent _ => 57,
            SubscriptionAccountingSyncSucceededWebhookEvent _ => 58,
            SubscriptionAlertDisabledWebhookEvent _ => 59,
            SubscriptionCancellationScheduledWebhookEvent _ => 60,
            SubscriptionCancellationUnscheduledWebhookEvent _ => 61,
            SubscriptionCostExceededWebhookEvent _ => 62,
            SubscriptionCreatedWebhookEvent _ => 63,
            SubscriptionEditedWebhookEvent _ => 64,
            SubscriptionEndedWebhookEvent _ => 65,
            SubscriptionFixedFeeQuantityUpdatedWebhookEvent _ => 66,
            SubscriptionGroupedCostExceededWebhookEvent _ => 67,
            SubscriptionInvoicingThresholdExceededWebhookEvent _ => 68,
            SubscriptionLicenseAllocationResetWebhookEvent _ => 69,
            SubscriptionLicenseBalanceThresholdReachedWebhookEvent _ => 70,
            SubscriptionPlanChangeScheduledWebhookEvent _ => 71,
            SubscriptionPlanChangedWebhookEvent _ => 72,
            SubscriptionPlanVersionChangeScheduledWebhookEvent _ => 73,
            SubscriptionPlanVersionChangedWebhookEvent _ => 74,
            SubscriptionSpendExceededWebhookEvent _ => 75,
            SubscriptionStartedWebhookEvent _ => 76,
            SubscriptionTrialEndedWebhookEvent _ => 77,
            SubscriptionUsageExceededWebhookEvent _ => 78,
            TransactionAccountingSyncFailedWebhookEvent _ => 79,
            TransactionAccountingSyncSucceededWebhookEvent _ => 80,
            _ => -1,
        };
    }
}

sealed class UnwrapWebhookEventConverter : JsonConverter<UnwrapWebhookEvent>
{
    public override UnwrapWebhookEvent? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<SubscriptionUsageExceededWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<SubscriptionCostExceededWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<SubscriptionSpendExceededWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SubscriptionAccountingSyncFailedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SubscriptionAccountingSyncSucceededWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SubscriptionFixedFeeQuantityUpdatedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SubscriptionPlanChangeScheduledWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SubscriptionPlanVersionChangeScheduledWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SubscriptionPlanVersionChangedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SubscriptionCancellationScheduledWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SubscriptionCancellationUnscheduledWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<SubscriptionEditedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<SubscriptionPlanChangedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<SubscriptionCreatedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<SubscriptionEndedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<SubscriptionStartedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<SubscriptionTrialEndedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<InvoiceDunningScheduleCreatedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceDunningScheduleEndedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceDunningScheduleResetWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<InvoiceDunningScheduleStepExecutedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceAccountingSyncFailedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SalesOrderAccountingSyncFailedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<InvoiceAccountingSyncSucceededWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SalesOrderAccountingSyncSucceededWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceManuallyMarkedAsPaidWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoicePaymentFailedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoicePaymentSucceededWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceSyncFailedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceSyncSucceededWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceEditedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceIssueFailedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceIssuedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoicePaymentProcessingWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceManuallyMarkedAsVoidWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceUndoMarkAsPaidWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceIssuedSummaryWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<PlanEditedWebhookEvent>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<CustomerCreditBalanceDroppedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<CustomerCreditBalanceDepletedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<CustomerCreditBalanceRecoveredWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<CustomerCreditLedgerIncrementedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<CustomerBalanceTransactionCreatedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<CustomerAccountingSyncFailedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<CustomerAccountingSyncSucceededWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<CreditNoteAccountingSyncFailedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<CreditNoteAccountingSyncSucceededWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SubscriptionGroupedCostExceededWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<CustomerEditedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SubscriptionLicenseBalanceThresholdReachedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<CustomerCreatedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<SubscriptionAlertDisabledWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<CreditNoteIssuedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<CreditNoteMarkedAsVoidWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<InvoiceAutomationScheduleStepExecutedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<CreditBlockAccountingSyncFailedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<CreditBlockAccountingSyncSucceededWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SubscriptionLicenseAllocationResetWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<BillableMetricEditedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<SubscriptionInvoicingThresholdExceededWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<TransactionAccountingSyncFailedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<TransactionAccountingSyncSucceededWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<BackfillReflectedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<BackfillRevertedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceInvoiceDateElapsedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<PaymentMethodCreatedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<PaymentMethodDeletedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<DataExportsTransferErrorWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<EventUnmatchedEventWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<DataExportsTransferSuccessWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<PlanDefaultVersionSetWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<PlanVersionCreatedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<MetricEventsDroppedByWatermarkWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<InvoiceCostDataExportedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<PlanCreatedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<InvoiceDueDateRecalculationCanceledWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<InvoiceDueDateRecalculationCompletedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<PriceEditedWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<IngestionUnmatchedCustomerIdsWebhookEvent>(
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
            var deserialized =
                JsonSerializer.Deserialize<InvoiceDueDateRecalculationStartedWebhookEvent>(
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
            var deserialized = JsonSerializer.Deserialize<ResourceEventTestWebhookEvent>(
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

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        UnwrapWebhookEvent value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}
