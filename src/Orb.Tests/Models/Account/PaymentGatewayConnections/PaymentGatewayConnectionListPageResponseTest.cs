using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models;
using Orb.Models.Account.PaymentGatewayConnections;

namespace Orb.Tests.Models.Account.PaymentGatewayConnections;

public class PaymentGatewayConnectionListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PaymentGatewayConnectionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalAccountID = "external_account_id",
                    IsDefault = true,
                    ProviderType = PaymentGatewayConnectionProviderType.Stripe,
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        List<PaymentGatewayConnection> expectedData =
        [
            new()
            {
                ID = "id",
                BillingEntityID = "billing_entity_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalAccountID = "external_account_id",
                IsDefault = true,
                ProviderType = PaymentGatewayConnectionProviderType.Stripe,
            },
        ];
        PaginationMetadata expectedPaginationMetadata = new()
        {
            HasMore = true,
            NextCursor = "next_cursor",
        };

        Assert.Equal(expectedData.Count, model.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], model.Data[i]);
        }
        Assert.Equal(expectedPaginationMetadata, model.PaginationMetadata);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PaymentGatewayConnectionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalAccountID = "external_account_id",
                    IsDefault = true,
                    ProviderType = PaymentGatewayConnectionProviderType.Stripe,
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentGatewayConnectionListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PaymentGatewayConnectionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalAccountID = "external_account_id",
                    IsDefault = true,
                    ProviderType = PaymentGatewayConnectionProviderType.Stripe,
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentGatewayConnectionListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<PaymentGatewayConnection> expectedData =
        [
            new()
            {
                ID = "id",
                BillingEntityID = "billing_entity_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalAccountID = "external_account_id",
                IsDefault = true,
                ProviderType = PaymentGatewayConnectionProviderType.Stripe,
            },
        ];
        PaginationMetadata expectedPaginationMetadata = new()
        {
            HasMore = true,
            NextCursor = "next_cursor",
        };

        Assert.Equal(expectedData.Count, deserialized.Data.Count);
        for (int i = 0; i < expectedData.Count; i++)
        {
            Assert.Equal(expectedData[i], deserialized.Data[i]);
        }
        Assert.Equal(expectedPaginationMetadata, deserialized.PaginationMetadata);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PaymentGatewayConnectionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalAccountID = "external_account_id",
                    IsDefault = true,
                    ProviderType = PaymentGatewayConnectionProviderType.Stripe,
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PaymentGatewayConnectionListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    BillingEntityID = "billing_entity_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalAccountID = "external_account_id",
                    IsDefault = true,
                    ProviderType = PaymentGatewayConnectionProviderType.Stripe,
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        PaymentGatewayConnectionListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
