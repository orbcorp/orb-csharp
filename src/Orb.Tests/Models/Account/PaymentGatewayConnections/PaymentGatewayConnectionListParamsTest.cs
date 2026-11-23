using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Account.PaymentGatewayConnections;

namespace Orb.Tests.Models.Account.PaymentGatewayConnections;

public class PaymentGatewayConnectionListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PaymentGatewayConnectionListParams
        {
            BillingEntityID = "billing_entity_id",
            Cursor = "cursor",
            Limit = 1,
            ProviderType = ProviderType.Stripe,
        };

        string expectedBillingEntityID = "billing_entity_id";
        string expectedCursor = "cursor";
        long expectedLimit = 1;
        ApiEnum<string, ProviderType> expectedProviderType = ProviderType.Stripe;

        Assert.Equal(expectedBillingEntityID, parameters.BillingEntityID);
        Assert.Equal(expectedCursor, parameters.Cursor);
        Assert.Equal(expectedLimit, parameters.Limit);
        Assert.Equal(expectedProviderType, parameters.ProviderType);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PaymentGatewayConnectionListParams
        {
            BillingEntityID = "billing_entity_id",
            Cursor = "cursor",
            ProviderType = ProviderType.Stripe,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new PaymentGatewayConnectionListParams
        {
            BillingEntityID = "billing_entity_id",
            Cursor = "cursor",
            ProviderType = ProviderType.Stripe,

            // Null should be interpreted as omitted for these properties
            Limit = null,
        };

        Assert.Null(parameters.Limit);
        Assert.False(parameters.RawQueryData.ContainsKey("limit"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PaymentGatewayConnectionListParams { Limit = 1 };

        Assert.Null(parameters.BillingEntityID);
        Assert.False(parameters.RawQueryData.ContainsKey("billing_entity_id"));
        Assert.Null(parameters.Cursor);
        Assert.False(parameters.RawQueryData.ContainsKey("cursor"));
        Assert.Null(parameters.ProviderType);
        Assert.False(parameters.RawQueryData.ContainsKey("provider_type"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new PaymentGatewayConnectionListParams
        {
            Limit = 1,

            BillingEntityID = null,
            Cursor = null,
            ProviderType = null,
        };

        Assert.Null(parameters.BillingEntityID);
        Assert.True(parameters.RawQueryData.ContainsKey("billing_entity_id"));
        Assert.Null(parameters.Cursor);
        Assert.True(parameters.RawQueryData.ContainsKey("cursor"));
        Assert.Null(parameters.ProviderType);
        Assert.True(parameters.RawQueryData.ContainsKey("provider_type"));
    }

    [Fact]
    public void Url_Works()
    {
        PaymentGatewayConnectionListParams parameters = new()
        {
            BillingEntityID = "billing_entity_id",
            Cursor = "cursor",
            Limit = 1,
            ProviderType = ProviderType.Stripe,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/account/payment_gateway_connections?billing_entity_id=billing_entity_id&cursor=cursor&limit=1&provider_type=stripe"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PaymentGatewayConnectionListParams
        {
            BillingEntityID = "billing_entity_id",
            Cursor = "cursor",
            Limit = 1,
            ProviderType = ProviderType.Stripe,
        };

        PaymentGatewayConnectionListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ProviderTypeTest : TestBase
{
    [Theory]
    [InlineData(ProviderType.Stripe)]
    [InlineData(ProviderType.Adyen)]
    public void Validation_Works(ProviderType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ProviderType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ProviderType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ProviderType.Stripe)]
    [InlineData(ProviderType.Adyen)]
    public void SerializationRoundtrip_Works(ProviderType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ProviderType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ProviderType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ProviderType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ProviderType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
