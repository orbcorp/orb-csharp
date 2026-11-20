using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class PlanDefaultVersionSetWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PlanDefaultVersionSetWebhookEventPayloadStyle.Expanded,
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            Properties = new() { NewDefaultVersionNumber = 0, PreviousDefaultVersionNumber = 0 },
            Type = PlanDefaultVersionSetWebhookEventType.PlanDefaultVersionSet,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, PlanDefaultVersionSetWebhookEventPayloadStyle> expectedPayloadStyle =
            PlanDefaultVersionSetWebhookEventPayloadStyle.Expanded;
        PlanDefaultVersionSetWebhookEventPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        PlanDefaultVersionSetWebhookEventProperties expectedProperties = new()
        {
            NewDefaultVersionNumber = 0,
            PreviousDefaultVersionNumber = 0,
        };
        ApiEnum<string, PlanDefaultVersionSetWebhookEventType> expectedType =
            PlanDefaultVersionSetWebhookEventType.PlanDefaultVersionSet;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedPlan, model.Plan);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PlanDefaultVersionSetWebhookEventPayloadStyle.Expanded,
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            Properties = new() { NewDefaultVersionNumber = 0, PreviousDefaultVersionNumber = 0 },
            Type = PlanDefaultVersionSetWebhookEventType.PlanDefaultVersionSet,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanDefaultVersionSetWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PlanDefaultVersionSetWebhookEventPayloadStyle.Expanded,
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            Properties = new() { NewDefaultVersionNumber = 0, PreviousDefaultVersionNumber = 0 },
            Type = PlanDefaultVersionSetWebhookEventType.PlanDefaultVersionSet,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanDefaultVersionSetWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, PlanDefaultVersionSetWebhookEventPayloadStyle> expectedPayloadStyle =
            PlanDefaultVersionSetWebhookEventPayloadStyle.Expanded;
        PlanDefaultVersionSetWebhookEventPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        PlanDefaultVersionSetWebhookEventProperties expectedProperties = new()
        {
            NewDefaultVersionNumber = 0,
            PreviousDefaultVersionNumber = 0,
        };
        ApiEnum<string, PlanDefaultVersionSetWebhookEventType> expectedType =
            PlanDefaultVersionSetWebhookEventType.PlanDefaultVersionSet;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedPlan, deserialized.Plan);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PlanDefaultVersionSetWebhookEventPayloadStyle.Expanded,
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            Properties = new() { NewDefaultVersionNumber = 0, PreviousDefaultVersionNumber = 0 },
            Type = PlanDefaultVersionSetWebhookEventType.PlanDefaultVersionSet,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PlanDefaultVersionSetWebhookEventPayloadStyle.Expanded,
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            Properties = new() { NewDefaultVersionNumber = 0, PreviousDefaultVersionNumber = 0 },
            Type = PlanDefaultVersionSetWebhookEventType.PlanDefaultVersionSet,
        };

        PlanDefaultVersionSetWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PlanDefaultVersionSetWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(PlanDefaultVersionSetWebhookEventPayloadStyle.Expanded)]
    [InlineData(PlanDefaultVersionSetWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(PlanDefaultVersionSetWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PlanDefaultVersionSetWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PlanDefaultVersionSetWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PlanDefaultVersionSetWebhookEventPayloadStyle.Expanded)]
    [InlineData(PlanDefaultVersionSetWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(PlanDefaultVersionSetWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PlanDefaultVersionSetWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PlanDefaultVersionSetWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PlanDefaultVersionSetWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PlanDefaultVersionSetWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PlanDefaultVersionSetWebhookEventPlanTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string expectedID = "m2t5akQeh2obwxeU";
        string expectedExternalPlanID = "m2t5akQeh2obwxeU";
        string expectedName = "Example plan";
        string expectedBillingEntityID = "billing_entity_id";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedExternalPlanID, model.ExternalPlanID);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedBillingEntityID, model.BillingEntityID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanDefaultVersionSetWebhookEventPlan>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanDefaultVersionSetWebhookEventPlan>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "m2t5akQeh2obwxeU";
        string expectedExternalPlanID = "m2t5akQeh2obwxeU";
        string expectedName = "Example plan";
        string expectedBillingEntityID = "billing_entity_id";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedExternalPlanID, deserialized.ExternalPlanID);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedBillingEntityID, deserialized.BillingEntityID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
        };

        Assert.Null(model.BillingEntityID);
        Assert.False(model.RawData.ContainsKey("billing_entity_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",

            BillingEntityID = null,
        };

        Assert.Null(model.BillingEntityID);
        Assert.True(model.RawData.ContainsKey("billing_entity_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",

            BillingEntityID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        PlanDefaultVersionSetWebhookEventPlan copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PlanDefaultVersionSetWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventProperties
        {
            NewDefaultVersionNumber = 0,
            PreviousDefaultVersionNumber = 0,
        };

        long expectedNewDefaultVersionNumber = 0;
        long expectedPreviousDefaultVersionNumber = 0;

        Assert.Equal(expectedNewDefaultVersionNumber, model.NewDefaultVersionNumber);
        Assert.Equal(expectedPreviousDefaultVersionNumber, model.PreviousDefaultVersionNumber);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventProperties
        {
            NewDefaultVersionNumber = 0,
            PreviousDefaultVersionNumber = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanDefaultVersionSetWebhookEventProperties>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventProperties
        {
            NewDefaultVersionNumber = 0,
            PreviousDefaultVersionNumber = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanDefaultVersionSetWebhookEventProperties>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        long expectedNewDefaultVersionNumber = 0;
        long expectedPreviousDefaultVersionNumber = 0;

        Assert.Equal(expectedNewDefaultVersionNumber, deserialized.NewDefaultVersionNumber);
        Assert.Equal(
            expectedPreviousDefaultVersionNumber,
            deserialized.PreviousDefaultVersionNumber
        );
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventProperties
        {
            NewDefaultVersionNumber = 0,
            PreviousDefaultVersionNumber = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PlanDefaultVersionSetWebhookEventProperties
        {
            NewDefaultVersionNumber = 0,
            PreviousDefaultVersionNumber = 0,
        };

        PlanDefaultVersionSetWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PlanDefaultVersionSetWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(PlanDefaultVersionSetWebhookEventType.PlanDefaultVersionSet)]
    public void Validation_Works(PlanDefaultVersionSetWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PlanDefaultVersionSetWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PlanDefaultVersionSetWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PlanDefaultVersionSetWebhookEventType.PlanDefaultVersionSet)]
    public void SerializationRoundtrip_Works(PlanDefaultVersionSetWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PlanDefaultVersionSetWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PlanDefaultVersionSetWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PlanDefaultVersionSetWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PlanDefaultVersionSetWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
