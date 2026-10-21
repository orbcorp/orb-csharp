using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class PaymentMethodDeletedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PaymentMethodDeletedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PaymentMethodDeletedWebhookEventPayloadStyle.Expanded,
            PaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType =
                    PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = PaymentMethodDeletedWebhookEventType.PaymentMethodDeleted,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, PaymentMethodDeletedWebhookEventPayloadStyle> expectedPayloadStyle =
            PaymentMethodDeletedWebhookEventPayloadStyle.Expanded;
        PaymentMethodDeletedWebhookEventPaymentMethod expectedPaymentMethod = new()
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card,
            ProviderType = "provider_type",
        };
        JsonElement expectedProperties = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, PaymentMethodDeletedWebhookEventType> expectedType =
            PaymentMethodDeletedWebhookEventType.PaymentMethodDeleted;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedPaymentMethod, model.PaymentMethod);
        Assert.True(JsonElement.DeepEquals(expectedProperties, model.Properties));
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PaymentMethodDeletedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PaymentMethodDeletedWebhookEventPayloadStyle.Expanded,
            PaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType =
                    PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = PaymentMethodDeletedWebhookEventType.PaymentMethodDeleted,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentMethodDeletedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PaymentMethodDeletedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PaymentMethodDeletedWebhookEventPayloadStyle.Expanded,
            PaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType =
                    PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = PaymentMethodDeletedWebhookEventType.PaymentMethodDeleted,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentMethodDeletedWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, PaymentMethodDeletedWebhookEventPayloadStyle> expectedPayloadStyle =
            PaymentMethodDeletedWebhookEventPayloadStyle.Expanded;
        PaymentMethodDeletedWebhookEventPaymentMethod expectedPaymentMethod = new()
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card,
            ProviderType = "provider_type",
        };
        JsonElement expectedProperties = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, PaymentMethodDeletedWebhookEventType> expectedType =
            PaymentMethodDeletedWebhookEventType.PaymentMethodDeleted;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedPaymentMethod, deserialized.PaymentMethod);
        Assert.True(JsonElement.DeepEquals(expectedProperties, deserialized.Properties));
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PaymentMethodDeletedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PaymentMethodDeletedWebhookEventPayloadStyle.Expanded,
            PaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType =
                    PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = PaymentMethodDeletedWebhookEventType.PaymentMethodDeleted,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PaymentMethodDeletedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PaymentMethodDeletedWebhookEventPayloadStyle.Expanded,
            PaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType =
                    PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = PaymentMethodDeletedWebhookEventType.PaymentMethodDeleted,
        };

        PaymentMethodDeletedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PaymentMethodDeletedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(PaymentMethodDeletedWebhookEventPayloadStyle.Expanded)]
    [InlineData(PaymentMethodDeletedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(PaymentMethodDeletedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodDeletedWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodDeletedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PaymentMethodDeletedWebhookEventPayloadStyle.Expanded)]
    [InlineData(PaymentMethodDeletedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(PaymentMethodDeletedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodDeletedWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodDeletedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodDeletedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodDeletedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PaymentMethodDeletedWebhookEventPaymentMethodTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PaymentMethodDeletedWebhookEventPaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        bool expectedDefault = true;
        string expectedExternalPaymentMethodID = "external_payment_method_id";
        ApiEnum<
            string,
            PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType
        > expectedPaymentMethodType =
            PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card;
        string expectedProviderType = "provider_type";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedDefault, model.Default);
        Assert.Equal(expectedExternalPaymentMethodID, model.ExternalPaymentMethodID);
        Assert.Equal(expectedPaymentMethodType, model.PaymentMethodType);
        Assert.Equal(expectedProviderType, model.ProviderType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PaymentMethodDeletedWebhookEventPaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<PaymentMethodDeletedWebhookEventPaymentMethod>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PaymentMethodDeletedWebhookEventPaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<PaymentMethodDeletedWebhookEventPaymentMethod>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        bool expectedDefault = true;
        string expectedExternalPaymentMethodID = "external_payment_method_id";
        ApiEnum<
            string,
            PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType
        > expectedPaymentMethodType =
            PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card;
        string expectedProviderType = "provider_type";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedDefault, deserialized.Default);
        Assert.Equal(expectedExternalPaymentMethodID, deserialized.ExternalPaymentMethodID);
        Assert.Equal(expectedPaymentMethodType, deserialized.PaymentMethodType);
        Assert.Equal(expectedProviderType, deserialized.ProviderType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PaymentMethodDeletedWebhookEventPaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PaymentMethodDeletedWebhookEventPaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        PaymentMethodDeletedWebhookEventPaymentMethod copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodTypeTest : TestBase
{
    [Theory]
    [InlineData(PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card)]
    [InlineData(PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.UsBankAccount)]
    [InlineData(PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Link)]
    [InlineData(PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.AmazonPay)]
    [InlineData(PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Crypto)]
    public void Validation_Works(
        PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Card)]
    [InlineData(PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.UsBankAccount)]
    [InlineData(PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Link)]
    [InlineData(PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.AmazonPay)]
    [InlineData(PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType.Crypto)]
    public void SerializationRoundtrip_Works(
        PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodDeletedWebhookEventPaymentMethodPaymentMethodType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PaymentMethodDeletedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(PaymentMethodDeletedWebhookEventType.PaymentMethodDeleted)]
    public void Validation_Works(PaymentMethodDeletedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodDeletedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodDeletedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PaymentMethodDeletedWebhookEventType.PaymentMethodDeleted)]
    public void SerializationRoundtrip_Works(PaymentMethodDeletedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodDeletedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodDeletedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodDeletedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodDeletedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
