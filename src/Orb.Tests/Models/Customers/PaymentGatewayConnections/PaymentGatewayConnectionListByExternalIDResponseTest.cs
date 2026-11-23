using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models.Customers.PaymentGatewayConnections;

namespace Orb.Tests.Models.Customers.PaymentGatewayConnections;

public class PaymentGatewayConnectionListByExternalIDResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PaymentGatewayConnectionListByExternalIDResponse
        {
            CustomerID = "customer_id",
            PaymentGatewayConnections =
            [
                new()
                {
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalAccountID = "external_account_id",
                    IsDefault = true,
                    PaymentGatewayConnectionID = "payment_gateway_connection_id",
                    ProviderCustomerID = "provider_customer_id",
                    ProviderType = ProviderType.Stripe,
                },
            ],
        };

        string expectedCustomerID = "customer_id";
        List<CustomerPaymentGatewayConnection> expectedPaymentGatewayConnections =
        [
            new()
            {
                BillingEntityID = "billing_entity_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalAccountID = "external_account_id",
                IsDefault = true,
                PaymentGatewayConnectionID = "payment_gateway_connection_id",
                ProviderCustomerID = "provider_customer_id",
                ProviderType = ProviderType.Stripe,
            },
        ];

        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(
            expectedPaymentGatewayConnections.Count,
            model.PaymentGatewayConnections.Count
        );
        for (int i = 0; i < expectedPaymentGatewayConnections.Count; i++)
        {
            Assert.Equal(expectedPaymentGatewayConnections[i], model.PaymentGatewayConnections[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PaymentGatewayConnectionListByExternalIDResponse
        {
            CustomerID = "customer_id",
            PaymentGatewayConnections =
            [
                new()
                {
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalAccountID = "external_account_id",
                    IsDefault = true,
                    PaymentGatewayConnectionID = "payment_gateway_connection_id",
                    ProviderCustomerID = "provider_customer_id",
                    ProviderType = ProviderType.Stripe,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<PaymentGatewayConnectionListByExternalIDResponse>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PaymentGatewayConnectionListByExternalIDResponse
        {
            CustomerID = "customer_id",
            PaymentGatewayConnections =
            [
                new()
                {
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalAccountID = "external_account_id",
                    IsDefault = true,
                    PaymentGatewayConnectionID = "payment_gateway_connection_id",
                    ProviderCustomerID = "provider_customer_id",
                    ProviderType = ProviderType.Stripe,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<PaymentGatewayConnectionListByExternalIDResponse>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedCustomerID = "customer_id";
        List<CustomerPaymentGatewayConnection> expectedPaymentGatewayConnections =
        [
            new()
            {
                BillingEntityID = "billing_entity_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalAccountID = "external_account_id",
                IsDefault = true,
                PaymentGatewayConnectionID = "payment_gateway_connection_id",
                ProviderCustomerID = "provider_customer_id",
                ProviderType = ProviderType.Stripe,
            },
        ];

        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(
            expectedPaymentGatewayConnections.Count,
            deserialized.PaymentGatewayConnections.Count
        );
        for (int i = 0; i < expectedPaymentGatewayConnections.Count; i++)
        {
            Assert.Equal(
                expectedPaymentGatewayConnections[i],
                deserialized.PaymentGatewayConnections[i]
            );
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PaymentGatewayConnectionListByExternalIDResponse
        {
            CustomerID = "customer_id",
            PaymentGatewayConnections =
            [
                new()
                {
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalAccountID = "external_account_id",
                    IsDefault = true,
                    PaymentGatewayConnectionID = "payment_gateway_connection_id",
                    ProviderCustomerID = "provider_customer_id",
                    ProviderType = ProviderType.Stripe,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PaymentGatewayConnectionListByExternalIDResponse
        {
            CustomerID = "customer_id",
            PaymentGatewayConnections =
            [
                new()
                {
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalAccountID = "external_account_id",
                    IsDefault = true,
                    PaymentGatewayConnectionID = "payment_gateway_connection_id",
                    ProviderCustomerID = "provider_customer_id",
                    ProviderType = ProviderType.Stripe,
                },
            ],
        };

        PaymentGatewayConnectionListByExternalIDResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
