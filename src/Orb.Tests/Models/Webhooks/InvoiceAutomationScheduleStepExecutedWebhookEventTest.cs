using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class InvoiceAutomationScheduleStepExecutedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceAutomationScheduleStepExecutedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = new()
            {
                ID = "id",
                AmountDue = "amount_due",
                Currency = "currency",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                DueDate = "2019-12-27",
                ExternalCustomerID = "external_customer_id",
                HostedInvoiceUrl = "hosted_invoice_url",
                InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                InvoiceNumber = "invoice_number",
                IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Memo = "memo",
                PaymentMethodLastFourDigits = "payment_method_last_four_digits",
                Status = "status",
                SubscriptionID = "subscription_id",
            },
            PayloadStyle = InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Actions =
                [
                    new SendEmail()
                    {
                        Recipient = "recipient",
                        Sent = true,
                        ActionType = ActionType.SendEmail,
                    },
                ],
                AutomationScheduleTemplateID = "automation_schedule_template_id",
                AutomationScheduleTemplateName = "automation_schedule_template_name",
                ExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Label = "label",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StepID = "step_id",
            },
            Type =
                InvoiceAutomationScheduleStepExecutedWebhookEventType.InvoiceAutomationScheduleStepExecuted,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Invoice expectedInvoice = new()
        {
            ID = "id",
            AmountDue = "amount_due",
            Currency = "currency",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            DueDate = "2019-12-27",
            ExternalCustomerID = "external_customer_id",
            HostedInvoiceUrl = "hosted_invoice_url",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            InvoiceNumber = "invoice_number",
            IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Memo = "memo",
            PaymentMethodLastFourDigits = "payment_method_last_four_digits",
            Status = "status",
            SubscriptionID = "subscription_id",
        };
        ApiEnum<
            string,
            InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle
        > expectedPayloadStyle =
            InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Expanded;
        InvoiceAutomationScheduleStepExecutedWebhookEventProperties expectedProperties = new()
        {
            Actions =
            [
                new SendEmail()
                {
                    Recipient = "recipient",
                    Sent = true,
                    ActionType = ActionType.SendEmail,
                },
            ],
            AutomationScheduleTemplateID = "automation_schedule_template_id",
            AutomationScheduleTemplateName = "automation_schedule_template_name",
            ExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Label = "label",
            ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StepID = "step_id",
        };
        ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventType> expectedType =
            InvoiceAutomationScheduleStepExecutedWebhookEventType.InvoiceAutomationScheduleStepExecuted;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedInvoice, model.Invoice);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceAutomationScheduleStepExecutedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = new()
            {
                ID = "id",
                AmountDue = "amount_due",
                Currency = "currency",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                DueDate = "2019-12-27",
                ExternalCustomerID = "external_customer_id",
                HostedInvoiceUrl = "hosted_invoice_url",
                InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                InvoiceNumber = "invoice_number",
                IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Memo = "memo",
                PaymentMethodLastFourDigits = "payment_method_last_four_digits",
                Status = "status",
                SubscriptionID = "subscription_id",
            },
            PayloadStyle = InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Actions =
                [
                    new SendEmail()
                    {
                        Recipient = "recipient",
                        Sent = true,
                        ActionType = ActionType.SendEmail,
                    },
                ],
                AutomationScheduleTemplateID = "automation_schedule_template_id",
                AutomationScheduleTemplateName = "automation_schedule_template_name",
                ExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Label = "label",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StepID = "step_id",
            },
            Type =
                InvoiceAutomationScheduleStepExecutedWebhookEventType.InvoiceAutomationScheduleStepExecuted,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceAutomationScheduleStepExecutedWebhookEvent>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceAutomationScheduleStepExecutedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = new()
            {
                ID = "id",
                AmountDue = "amount_due",
                Currency = "currency",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                DueDate = "2019-12-27",
                ExternalCustomerID = "external_customer_id",
                HostedInvoiceUrl = "hosted_invoice_url",
                InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                InvoiceNumber = "invoice_number",
                IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Memo = "memo",
                PaymentMethodLastFourDigits = "payment_method_last_four_digits",
                Status = "status",
                SubscriptionID = "subscription_id",
            },
            PayloadStyle = InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Actions =
                [
                    new SendEmail()
                    {
                        Recipient = "recipient",
                        Sent = true,
                        ActionType = ActionType.SendEmail,
                    },
                ],
                AutomationScheduleTemplateID = "automation_schedule_template_id",
                AutomationScheduleTemplateName = "automation_schedule_template_name",
                ExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Label = "label",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StepID = "step_id",
            },
            Type =
                InvoiceAutomationScheduleStepExecutedWebhookEventType.InvoiceAutomationScheduleStepExecuted,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceAutomationScheduleStepExecutedWebhookEvent>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Invoice expectedInvoice = new()
        {
            ID = "id",
            AmountDue = "amount_due",
            Currency = "currency",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            DueDate = "2019-12-27",
            ExternalCustomerID = "external_customer_id",
            HostedInvoiceUrl = "hosted_invoice_url",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            InvoiceNumber = "invoice_number",
            IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Memo = "memo",
            PaymentMethodLastFourDigits = "payment_method_last_four_digits",
            Status = "status",
            SubscriptionID = "subscription_id",
        };
        ApiEnum<
            string,
            InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle
        > expectedPayloadStyle =
            InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Expanded;
        InvoiceAutomationScheduleStepExecutedWebhookEventProperties expectedProperties = new()
        {
            Actions =
            [
                new SendEmail()
                {
                    Recipient = "recipient",
                    Sent = true,
                    ActionType = ActionType.SendEmail,
                },
            ],
            AutomationScheduleTemplateID = "automation_schedule_template_id",
            AutomationScheduleTemplateName = "automation_schedule_template_name",
            ExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Label = "label",
            ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StepID = "step_id",
        };
        ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventType> expectedType =
            InvoiceAutomationScheduleStepExecutedWebhookEventType.InvoiceAutomationScheduleStepExecuted;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedInvoice, deserialized.Invoice);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceAutomationScheduleStepExecutedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = new()
            {
                ID = "id",
                AmountDue = "amount_due",
                Currency = "currency",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                DueDate = "2019-12-27",
                ExternalCustomerID = "external_customer_id",
                HostedInvoiceUrl = "hosted_invoice_url",
                InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                InvoiceNumber = "invoice_number",
                IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Memo = "memo",
                PaymentMethodLastFourDigits = "payment_method_last_four_digits",
                Status = "status",
                SubscriptionID = "subscription_id",
            },
            PayloadStyle = InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Actions =
                [
                    new SendEmail()
                    {
                        Recipient = "recipient",
                        Sent = true,
                        ActionType = ActionType.SendEmail,
                    },
                ],
                AutomationScheduleTemplateID = "automation_schedule_template_id",
                AutomationScheduleTemplateName = "automation_schedule_template_name",
                ExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Label = "label",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StepID = "step_id",
            },
            Type =
                InvoiceAutomationScheduleStepExecutedWebhookEventType.InvoiceAutomationScheduleStepExecuted,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceAutomationScheduleStepExecutedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Invoice = new()
            {
                ID = "id",
                AmountDue = "amount_due",
                Currency = "currency",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                DueDate = "2019-12-27",
                ExternalCustomerID = "external_customer_id",
                HostedInvoiceUrl = "hosted_invoice_url",
                InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                InvoiceNumber = "invoice_number",
                IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Memo = "memo",
                PaymentMethodLastFourDigits = "payment_method_last_four_digits",
                Status = "status",
                SubscriptionID = "subscription_id",
            },
            PayloadStyle = InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Expanded,
            Properties = new()
            {
                Actions =
                [
                    new SendEmail()
                    {
                        Recipient = "recipient",
                        Sent = true,
                        ActionType = ActionType.SendEmail,
                    },
                ],
                AutomationScheduleTemplateID = "automation_schedule_template_id",
                AutomationScheduleTemplateName = "automation_schedule_template_name",
                ExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Label = "label",
                ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                StepID = "step_id",
            },
            Type =
                InvoiceAutomationScheduleStepExecutedWebhookEventType.InvoiceAutomationScheduleStepExecuted,
        };

        InvoiceAutomationScheduleStepExecutedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Invoice
        {
            ID = "id",
            AmountDue = "amount_due",
            Currency = "currency",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            DueDate = "2019-12-27",
            ExternalCustomerID = "external_customer_id",
            HostedInvoiceUrl = "hosted_invoice_url",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            InvoiceNumber = "invoice_number",
            IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Memo = "memo",
            PaymentMethodLastFourDigits = "payment_method_last_four_digits",
            Status = "status",
            SubscriptionID = "subscription_id",
        };

        string expectedID = "id";
        string expectedAmountDue = "amount_due";
        string expectedCurrency = "currency";
        string expectedCustomerID = "customer_id";
        string expectedCustomerName = "customer_name";
        string expectedDueDate = "2019-12-27";
        string expectedExternalCustomerID = "external_customer_id";
        string expectedHostedInvoiceUrl = "hosted_invoice_url";
        DateTimeOffset expectedInvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedInvoiceNumber = "invoice_number";
        DateTimeOffset expectedIssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedMemo = "memo";
        string expectedPaymentMethodLastFourDigits = "payment_method_last_four_digits";
        string expectedStatus = "status";
        string expectedSubscriptionID = "subscription_id";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAmountDue, model.AmountDue);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedCustomerName, model.CustomerName);
        Assert.Equal(expectedDueDate, model.DueDate);
        Assert.Equal(expectedExternalCustomerID, model.ExternalCustomerID);
        Assert.Equal(expectedHostedInvoiceUrl, model.HostedInvoiceUrl);
        Assert.Equal(expectedInvoiceDate, model.InvoiceDate);
        Assert.Equal(expectedInvoiceNumber, model.InvoiceNumber);
        Assert.Equal(expectedIssuedAt, model.IssuedAt);
        Assert.Equal(expectedMemo, model.Memo);
        Assert.Equal(expectedPaymentMethodLastFourDigits, model.PaymentMethodLastFourDigits);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Invoice
        {
            ID = "id",
            AmountDue = "amount_due",
            Currency = "currency",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            DueDate = "2019-12-27",
            ExternalCustomerID = "external_customer_id",
            HostedInvoiceUrl = "hosted_invoice_url",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            InvoiceNumber = "invoice_number",
            IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Memo = "memo",
            PaymentMethodLastFourDigits = "payment_method_last_four_digits",
            Status = "status",
            SubscriptionID = "subscription_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Invoice>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Invoice
        {
            ID = "id",
            AmountDue = "amount_due",
            Currency = "currency",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            DueDate = "2019-12-27",
            ExternalCustomerID = "external_customer_id",
            HostedInvoiceUrl = "hosted_invoice_url",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            InvoiceNumber = "invoice_number",
            IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Memo = "memo",
            PaymentMethodLastFourDigits = "payment_method_last_four_digits",
            Status = "status",
            SubscriptionID = "subscription_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Invoice>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedAmountDue = "amount_due";
        string expectedCurrency = "currency";
        string expectedCustomerID = "customer_id";
        string expectedCustomerName = "customer_name";
        string expectedDueDate = "2019-12-27";
        string expectedExternalCustomerID = "external_customer_id";
        string expectedHostedInvoiceUrl = "hosted_invoice_url";
        DateTimeOffset expectedInvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedInvoiceNumber = "invoice_number";
        DateTimeOffset expectedIssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedMemo = "memo";
        string expectedPaymentMethodLastFourDigits = "payment_method_last_four_digits";
        string expectedStatus = "status";
        string expectedSubscriptionID = "subscription_id";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAmountDue, deserialized.AmountDue);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedCustomerName, deserialized.CustomerName);
        Assert.Equal(expectedDueDate, deserialized.DueDate);
        Assert.Equal(expectedExternalCustomerID, deserialized.ExternalCustomerID);
        Assert.Equal(expectedHostedInvoiceUrl, deserialized.HostedInvoiceUrl);
        Assert.Equal(expectedInvoiceDate, deserialized.InvoiceDate);
        Assert.Equal(expectedInvoiceNumber, deserialized.InvoiceNumber);
        Assert.Equal(expectedIssuedAt, deserialized.IssuedAt);
        Assert.Equal(expectedMemo, deserialized.Memo);
        Assert.Equal(expectedPaymentMethodLastFourDigits, deserialized.PaymentMethodLastFourDigits);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Invoice
        {
            ID = "id",
            AmountDue = "amount_due",
            Currency = "currency",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            DueDate = "2019-12-27",
            ExternalCustomerID = "external_customer_id",
            HostedInvoiceUrl = "hosted_invoice_url",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            InvoiceNumber = "invoice_number",
            IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Memo = "memo",
            PaymentMethodLastFourDigits = "payment_method_last_four_digits",
            Status = "status",
            SubscriptionID = "subscription_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Invoice
        {
            ID = "id",
            AmountDue = "amount_due",
            Currency = "currency",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            DueDate = "2019-12-27",
            ExternalCustomerID = "external_customer_id",
            HostedInvoiceUrl = "hosted_invoice_url",
            InvoiceDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            InvoiceNumber = "invoice_number",
            IssuedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Memo = "memo",
            PaymentMethodLastFourDigits = "payment_method_last_four_digits",
            Status = "status",
            SubscriptionID = "subscription_id",
        };

        Invoice copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Expanded)]
    [InlineData(InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(
        InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Expanded)]
    [InlineData(InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(
        InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new InvoiceAutomationScheduleStepExecutedWebhookEventProperties
        {
            Actions =
            [
                new SendEmail()
                {
                    Recipient = "recipient",
                    Sent = true,
                    ActionType = ActionType.SendEmail,
                },
            ],
            AutomationScheduleTemplateID = "automation_schedule_template_id",
            AutomationScheduleTemplateName = "automation_schedule_template_name",
            ExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Label = "label",
            ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StepID = "step_id",
        };

        List<InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction> expectedActions =
        [
            new SendEmail()
            {
                Recipient = "recipient",
                Sent = true,
                ActionType = ActionType.SendEmail,
            },
        ];
        string expectedAutomationScheduleTemplateID = "automation_schedule_template_id";
        string expectedAutomationScheduleTemplateName = "automation_schedule_template_name";
        DateTimeOffset expectedExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedLabel = "label";
        DateTimeOffset expectedScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedStepID = "step_id";

        Assert.Equal(expectedActions.Count, model.Actions.Count);
        for (int i = 0; i < expectedActions.Count; i++)
        {
            Assert.Equal(expectedActions[i], model.Actions[i]);
        }
        Assert.Equal(expectedAutomationScheduleTemplateID, model.AutomationScheduleTemplateID);
        Assert.Equal(expectedAutomationScheduleTemplateName, model.AutomationScheduleTemplateName);
        Assert.Equal(expectedExecutedAt, model.ExecutedAt);
        Assert.Equal(expectedLabel, model.Label);
        Assert.Equal(expectedScheduledAt, model.ScheduledAt);
        Assert.Equal(expectedStepID, model.StepID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new InvoiceAutomationScheduleStepExecutedWebhookEventProperties
        {
            Actions =
            [
                new SendEmail()
                {
                    Recipient = "recipient",
                    Sent = true,
                    ActionType = ActionType.SendEmail,
                },
            ],
            AutomationScheduleTemplateID = "automation_schedule_template_id",
            AutomationScheduleTemplateName = "automation_schedule_template_name",
            ExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Label = "label",
            ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StepID = "step_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceAutomationScheduleStepExecutedWebhookEventProperties>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new InvoiceAutomationScheduleStepExecutedWebhookEventProperties
        {
            Actions =
            [
                new SendEmail()
                {
                    Recipient = "recipient",
                    Sent = true,
                    ActionType = ActionType.SendEmail,
                },
            ],
            AutomationScheduleTemplateID = "automation_schedule_template_id",
            AutomationScheduleTemplateName = "automation_schedule_template_name",
            ExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Label = "label",
            ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StepID = "step_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceAutomationScheduleStepExecutedWebhookEventProperties>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        List<InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction> expectedActions =
        [
            new SendEmail()
            {
                Recipient = "recipient",
                Sent = true,
                ActionType = ActionType.SendEmail,
            },
        ];
        string expectedAutomationScheduleTemplateID = "automation_schedule_template_id";
        string expectedAutomationScheduleTemplateName = "automation_schedule_template_name";
        DateTimeOffset expectedExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedLabel = "label";
        DateTimeOffset expectedScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedStepID = "step_id";

        Assert.Equal(expectedActions.Count, deserialized.Actions.Count);
        for (int i = 0; i < expectedActions.Count; i++)
        {
            Assert.Equal(expectedActions[i], deserialized.Actions[i]);
        }
        Assert.Equal(
            expectedAutomationScheduleTemplateID,
            deserialized.AutomationScheduleTemplateID
        );
        Assert.Equal(
            expectedAutomationScheduleTemplateName,
            deserialized.AutomationScheduleTemplateName
        );
        Assert.Equal(expectedExecutedAt, deserialized.ExecutedAt);
        Assert.Equal(expectedLabel, deserialized.Label);
        Assert.Equal(expectedScheduledAt, deserialized.ScheduledAt);
        Assert.Equal(expectedStepID, deserialized.StepID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new InvoiceAutomationScheduleStepExecutedWebhookEventProperties
        {
            Actions =
            [
                new SendEmail()
                {
                    Recipient = "recipient",
                    Sent = true,
                    ActionType = ActionType.SendEmail,
                },
            ],
            AutomationScheduleTemplateID = "automation_schedule_template_id",
            AutomationScheduleTemplateName = "automation_schedule_template_name",
            ExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Label = "label",
            ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StepID = "step_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new InvoiceAutomationScheduleStepExecutedWebhookEventProperties
        {
            Actions =
            [
                new SendEmail()
                {
                    Recipient = "recipient",
                    Sent = true,
                    ActionType = ActionType.SendEmail,
                },
            ],
            AutomationScheduleTemplateID = "automation_schedule_template_id",
            AutomationScheduleTemplateName = "automation_schedule_template_name",
            ExecutedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Label = "label",
            ScheduledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            StepID = "step_id",
        };

        InvoiceAutomationScheduleStepExecutedWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesActionTest : TestBase
{
    [Fact]
    public void SendEmailValidationWorks()
    {
        InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction value = new SendEmail()
        {
            Recipient = "recipient",
            Sent = true,
            ActionType = ActionType.SendEmail,
        };
        value.Validate();
    }

    [Fact]
    public void RetryPaymentValidationWorks()
    {
        InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction value = new RetryPayment()
        {
            AmountAttempted = "amount_attempted",
            Currency = "currency",
            FailureReason = "failure_reason",
            Outcome = Outcome.Succeeded,
            PaymentProvider = "payment_provider",
            PaymentProviderTransactionID = "payment_provider_transaction_id",
            PaymentTransactionRecordID = "payment_transaction_record_id",
            ActionType = RetryPaymentActionType.RetryPayment,
        };
        value.Validate();
    }

    [Fact]
    public void SendEmailSerializationRoundtripWorks()
    {
        InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction value = new SendEmail()
        {
            Recipient = "recipient",
            Sent = true,
            ActionType = ActionType.SendEmail,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RetryPaymentSerializationRoundtripWorks()
    {
        InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction value = new RetryPayment()
        {
            AmountAttempted = "amount_attempted",
            Currency = "currency",
            FailureReason = "failure_reason",
            Outcome = Outcome.Succeeded,
            PaymentProvider = "payment_provider",
            PaymentProviderTransactionID = "payment_provider_transaction_id",
            PaymentTransactionRecordID = "payment_transaction_record_id",
            ActionType = RetryPaymentActionType.RetryPayment,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<InvoiceAutomationScheduleStepExecutedWebhookEventPropertiesAction>(
                element,
                ModelBase.SerializerOptions
            );

        Assert.Equal(value, deserialized);
    }
}

public class SendEmailTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SendEmail
        {
            Recipient = "recipient",
            Sent = true,
            ActionType = ActionType.SendEmail,
        };

        string expectedRecipient = "recipient";
        bool expectedSent = true;
        ApiEnum<string, ActionType> expectedActionType = ActionType.SendEmail;

        Assert.Equal(expectedRecipient, model.Recipient);
        Assert.Equal(expectedSent, model.Sent);
        Assert.Equal(expectedActionType, model.ActionType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SendEmail
        {
            Recipient = "recipient",
            Sent = true,
            ActionType = ActionType.SendEmail,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SendEmail>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SendEmail
        {
            Recipient = "recipient",
            Sent = true,
            ActionType = ActionType.SendEmail,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SendEmail>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedRecipient = "recipient";
        bool expectedSent = true;
        ApiEnum<string, ActionType> expectedActionType = ActionType.SendEmail;

        Assert.Equal(expectedRecipient, deserialized.Recipient);
        Assert.Equal(expectedSent, deserialized.Sent);
        Assert.Equal(expectedActionType, deserialized.ActionType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SendEmail
        {
            Recipient = "recipient",
            Sent = true,
            ActionType = ActionType.SendEmail,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SendEmail { Recipient = "recipient", Sent = true };

        Assert.Null(model.ActionType);
        Assert.False(model.RawData.ContainsKey("action_type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new SendEmail { Recipient = "recipient", Sent = true };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new SendEmail
        {
            Recipient = "recipient",
            Sent = true,

            // Null should be interpreted as omitted for these properties
            ActionType = null,
        };

        Assert.Null(model.ActionType);
        Assert.False(model.RawData.ContainsKey("action_type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SendEmail
        {
            Recipient = "recipient",
            Sent = true,

            // Null should be interpreted as omitted for these properties
            ActionType = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SendEmail
        {
            Recipient = "recipient",
            Sent = true,
            ActionType = ActionType.SendEmail,
        };

        SendEmail copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ActionTypeTest : TestBase
{
    [Theory]
    [InlineData(ActionType.SendEmail)]
    public void Validation_Works(ActionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ActionType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ActionType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ActionType.SendEmail)]
    public void SerializationRoundtrip_Works(ActionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ActionType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ActionType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ActionType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ActionType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class RetryPaymentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new RetryPayment
        {
            AmountAttempted = "amount_attempted",
            Currency = "currency",
            FailureReason = "failure_reason",
            Outcome = Outcome.Succeeded,
            PaymentProvider = "payment_provider",
            PaymentProviderTransactionID = "payment_provider_transaction_id",
            PaymentTransactionRecordID = "payment_transaction_record_id",
            ActionType = RetryPaymentActionType.RetryPayment,
        };

        string expectedAmountAttempted = "amount_attempted";
        string expectedCurrency = "currency";
        string expectedFailureReason = "failure_reason";
        ApiEnum<string, Outcome> expectedOutcome = Outcome.Succeeded;
        string expectedPaymentProvider = "payment_provider";
        string expectedPaymentProviderTransactionID = "payment_provider_transaction_id";
        string expectedPaymentTransactionRecordID = "payment_transaction_record_id";
        ApiEnum<string, RetryPaymentActionType> expectedActionType =
            RetryPaymentActionType.RetryPayment;

        Assert.Equal(expectedAmountAttempted, model.AmountAttempted);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedFailureReason, model.FailureReason);
        Assert.Equal(expectedOutcome, model.Outcome);
        Assert.Equal(expectedPaymentProvider, model.PaymentProvider);
        Assert.Equal(expectedPaymentProviderTransactionID, model.PaymentProviderTransactionID);
        Assert.Equal(expectedPaymentTransactionRecordID, model.PaymentTransactionRecordID);
        Assert.Equal(expectedActionType, model.ActionType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new RetryPayment
        {
            AmountAttempted = "amount_attempted",
            Currency = "currency",
            FailureReason = "failure_reason",
            Outcome = Outcome.Succeeded,
            PaymentProvider = "payment_provider",
            PaymentProviderTransactionID = "payment_provider_transaction_id",
            PaymentTransactionRecordID = "payment_transaction_record_id",
            ActionType = RetryPaymentActionType.RetryPayment,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RetryPayment>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new RetryPayment
        {
            AmountAttempted = "amount_attempted",
            Currency = "currency",
            FailureReason = "failure_reason",
            Outcome = Outcome.Succeeded,
            PaymentProvider = "payment_provider",
            PaymentProviderTransactionID = "payment_provider_transaction_id",
            PaymentTransactionRecordID = "payment_transaction_record_id",
            ActionType = RetryPaymentActionType.RetryPayment,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RetryPayment>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAmountAttempted = "amount_attempted";
        string expectedCurrency = "currency";
        string expectedFailureReason = "failure_reason";
        ApiEnum<string, Outcome> expectedOutcome = Outcome.Succeeded;
        string expectedPaymentProvider = "payment_provider";
        string expectedPaymentProviderTransactionID = "payment_provider_transaction_id";
        string expectedPaymentTransactionRecordID = "payment_transaction_record_id";
        ApiEnum<string, RetryPaymentActionType> expectedActionType =
            RetryPaymentActionType.RetryPayment;

        Assert.Equal(expectedAmountAttempted, deserialized.AmountAttempted);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedFailureReason, deserialized.FailureReason);
        Assert.Equal(expectedOutcome, deserialized.Outcome);
        Assert.Equal(expectedPaymentProvider, deserialized.PaymentProvider);
        Assert.Equal(
            expectedPaymentProviderTransactionID,
            deserialized.PaymentProviderTransactionID
        );
        Assert.Equal(expectedPaymentTransactionRecordID, deserialized.PaymentTransactionRecordID);
        Assert.Equal(expectedActionType, deserialized.ActionType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new RetryPayment
        {
            AmountAttempted = "amount_attempted",
            Currency = "currency",
            FailureReason = "failure_reason",
            Outcome = Outcome.Succeeded,
            PaymentProvider = "payment_provider",
            PaymentProviderTransactionID = "payment_provider_transaction_id",
            PaymentTransactionRecordID = "payment_transaction_record_id",
            ActionType = RetryPaymentActionType.RetryPayment,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new RetryPayment
        {
            AmountAttempted = "amount_attempted",
            Currency = "currency",
            FailureReason = "failure_reason",
            Outcome = Outcome.Succeeded,
            PaymentProvider = "payment_provider",
            PaymentProviderTransactionID = "payment_provider_transaction_id",
            PaymentTransactionRecordID = "payment_transaction_record_id",
        };

        Assert.Null(model.ActionType);
        Assert.False(model.RawData.ContainsKey("action_type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new RetryPayment
        {
            AmountAttempted = "amount_attempted",
            Currency = "currency",
            FailureReason = "failure_reason",
            Outcome = Outcome.Succeeded,
            PaymentProvider = "payment_provider",
            PaymentProviderTransactionID = "payment_provider_transaction_id",
            PaymentTransactionRecordID = "payment_transaction_record_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new RetryPayment
        {
            AmountAttempted = "amount_attempted",
            Currency = "currency",
            FailureReason = "failure_reason",
            Outcome = Outcome.Succeeded,
            PaymentProvider = "payment_provider",
            PaymentProviderTransactionID = "payment_provider_transaction_id",
            PaymentTransactionRecordID = "payment_transaction_record_id",

            // Null should be interpreted as omitted for these properties
            ActionType = null,
        };

        Assert.Null(model.ActionType);
        Assert.False(model.RawData.ContainsKey("action_type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new RetryPayment
        {
            AmountAttempted = "amount_attempted",
            Currency = "currency",
            FailureReason = "failure_reason",
            Outcome = Outcome.Succeeded,
            PaymentProvider = "payment_provider",
            PaymentProviderTransactionID = "payment_provider_transaction_id",
            PaymentTransactionRecordID = "payment_transaction_record_id",

            // Null should be interpreted as omitted for these properties
            ActionType = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new RetryPayment
        {
            AmountAttempted = "amount_attempted",
            Currency = "currency",
            FailureReason = "failure_reason",
            Outcome = Outcome.Succeeded,
            PaymentProvider = "payment_provider",
            PaymentProviderTransactionID = "payment_provider_transaction_id",
            PaymentTransactionRecordID = "payment_transaction_record_id",
            ActionType = RetryPaymentActionType.RetryPayment,
        };

        RetryPayment copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class OutcomeTest : TestBase
{
    [Theory]
    [InlineData(Outcome.Succeeded)]
    [InlineData(Outcome.Failed)]
    [InlineData(Outcome.Skipped)]
    public void Validation_Works(Outcome rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Outcome> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Outcome>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Outcome.Succeeded)]
    [InlineData(Outcome.Failed)]
    [InlineData(Outcome.Skipped)]
    public void SerializationRoundtrip_Works(Outcome rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Outcome> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Outcome>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Outcome>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Outcome>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class RetryPaymentActionTypeTest : TestBase
{
    [Theory]
    [InlineData(RetryPaymentActionType.RetryPayment)]
    public void Validation_Works(RetryPaymentActionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, RetryPaymentActionType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, RetryPaymentActionType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(RetryPaymentActionType.RetryPayment)]
    public void SerializationRoundtrip_Works(RetryPaymentActionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, RetryPaymentActionType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, RetryPaymentActionType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, RetryPaymentActionType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, RetryPaymentActionType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class InvoiceAutomationScheduleStepExecutedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(
        InvoiceAutomationScheduleStepExecutedWebhookEventType.InvoiceAutomationScheduleStepExecuted
    )]
    public void Validation_Works(InvoiceAutomationScheduleStepExecutedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(
        InvoiceAutomationScheduleStepExecutedWebhookEventType.InvoiceAutomationScheduleStepExecuted
    )]
    public void SerializationRoundtrip_Works(
        InvoiceAutomationScheduleStepExecutedWebhookEventType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, InvoiceAutomationScheduleStepExecutedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
