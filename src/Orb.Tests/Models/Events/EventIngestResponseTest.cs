using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models.Events;

namespace Orb.Tests.Models.Events;

public class EventIngestResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new EventIngestResponse
        {
            ValidationFailed =
            [
                new() { IdempotencyKey = "idempotency_key", ValidationErrors = ["string"] },
            ],
        };

        List<ValidationFailed> expectedValidationFailed =
        [
            new() { IdempotencyKey = "idempotency_key", ValidationErrors = ["string"] },
        ];

        Assert.Equal(expectedValidationFailed.Count, model.ValidationFailed.Count);
        for (int i = 0; i < expectedValidationFailed.Count; i++)
        {
            Assert.Equal(expectedValidationFailed[i], model.ValidationFailed[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new EventIngestResponse
        {
            ValidationFailed =
            [
                new() { IdempotencyKey = "idempotency_key", ValidationErrors = ["string"] },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EventIngestResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new EventIngestResponse
        {
            ValidationFailed =
            [
                new() { IdempotencyKey = "idempotency_key", ValidationErrors = ["string"] },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EventIngestResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<ValidationFailed> expectedValidationFailed =
        [
            new() { IdempotencyKey = "idempotency_key", ValidationErrors = ["string"] },
        ];

        Assert.Equal(expectedValidationFailed.Count, deserialized.ValidationFailed.Count);
        for (int i = 0; i < expectedValidationFailed.Count; i++)
        {
            Assert.Equal(expectedValidationFailed[i], deserialized.ValidationFailed[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new EventIngestResponse
        {
            ValidationFailed =
            [
                new() { IdempotencyKey = "idempotency_key", ValidationErrors = ["string"] },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new EventIngestResponse
        {
            ValidationFailed =
            [
                new() { IdempotencyKey = "idempotency_key", ValidationErrors = ["string"] },
            ],
        };

        EventIngestResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ValidationFailedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ValidationFailed
        {
            IdempotencyKey = "idempotency_key",
            ValidationErrors = ["string"],
        };

        string expectedIdempotencyKey = "idempotency_key";
        List<string> expectedValidationErrors = ["string"];

        Assert.Equal(expectedIdempotencyKey, model.IdempotencyKey);
        Assert.Equal(expectedValidationErrors.Count, model.ValidationErrors.Count);
        for (int i = 0; i < expectedValidationErrors.Count; i++)
        {
            Assert.Equal(expectedValidationErrors[i], model.ValidationErrors[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ValidationFailed
        {
            IdempotencyKey = "idempotency_key",
            ValidationErrors = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ValidationFailed>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ValidationFailed
        {
            IdempotencyKey = "idempotency_key",
            ValidationErrors = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ValidationFailed>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedIdempotencyKey = "idempotency_key";
        List<string> expectedValidationErrors = ["string"];

        Assert.Equal(expectedIdempotencyKey, deserialized.IdempotencyKey);
        Assert.Equal(expectedValidationErrors.Count, deserialized.ValidationErrors.Count);
        for (int i = 0; i < expectedValidationErrors.Count; i++)
        {
            Assert.Equal(expectedValidationErrors[i], deserialized.ValidationErrors[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ValidationFailed
        {
            IdempotencyKey = "idempotency_key",
            ValidationErrors = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ValidationFailed
        {
            IdempotencyKey = "idempotency_key",
            ValidationErrors = ["string"],
        };

        ValidationFailed copied = new(model);

        Assert.Equal(model, copied);
    }
}
