using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models;
using Orb.Models.Account.BillingEntities;

namespace Orb.Tests.Models.Account.BillingEntities;

public class BillingEntityListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BillingEntityListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    Address = new()
                    {
                        City = "city",
                        Country = "country",
                        Line1 = "line1",
                        Line2 = "line2",
                        PostalCode = "postal_code",
                        State = "state",
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
                    ExternalBillingEntityID = "external_billing_entity_id",
                    InvoiceSettings = new()
                    {
                        AutoCollection = true,
                        AutomaticTaxEnabled = true,
                        EmailDelivery = true,
                        ManualIssuance = true,
                        Memo = "memo",
                        NetTerms = 0,
                    },
                    IsDefault = true,
                    LegalName = "legal_name",
                    Name = "name",
                    PaymentGatewayConnections =
                    [
                        new()
                        {
                            IsDefault = true,
                            PaymentGatewayConnectionID = "payment_gateway_connection_id",
                            PaymentProviderType =
                                BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
                        },
                    ],
                    Status = BillingEntityStatus.Active,
                    TaxRegistrations =
                    [
                        new()
                        {
                            AppliesTo = "applies_to",
                            Code = "code",
                            Value = "value",
                        },
                    ],
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        List<BillingEntity> expectedData =
        [
            new()
            {
                ID = "id",
                Address = new()
                {
                    City = "city",
                    Country = "country",
                    Line1 = "line1",
                    Line2 = "line2",
                    PostalCode = "postal_code",
                    State = "state",
                },
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
                ExternalBillingEntityID = "external_billing_entity_id",
                InvoiceSettings = new()
                {
                    AutoCollection = true,
                    AutomaticTaxEnabled = true,
                    EmailDelivery = true,
                    ManualIssuance = true,
                    Memo = "memo",
                    NetTerms = 0,
                },
                IsDefault = true,
                LegalName = "legal_name",
                Name = "name",
                PaymentGatewayConnections =
                [
                    new()
                    {
                        IsDefault = true,
                        PaymentGatewayConnectionID = "payment_gateway_connection_id",
                        PaymentProviderType =
                            BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
                    },
                ],
                Status = BillingEntityStatus.Active,
                TaxRegistrations =
                [
                    new()
                    {
                        AppliesTo = "applies_to",
                        Code = "code",
                        Value = "value",
                    },
                ],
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
        var model = new BillingEntityListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    Address = new()
                    {
                        City = "city",
                        Country = "country",
                        Line1 = "line1",
                        Line2 = "line2",
                        PostalCode = "postal_code",
                        State = "state",
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
                    ExternalBillingEntityID = "external_billing_entity_id",
                    InvoiceSettings = new()
                    {
                        AutoCollection = true,
                        AutomaticTaxEnabled = true,
                        EmailDelivery = true,
                        ManualIssuance = true,
                        Memo = "memo",
                        NetTerms = 0,
                    },
                    IsDefault = true,
                    LegalName = "legal_name",
                    Name = "name",
                    PaymentGatewayConnections =
                    [
                        new()
                        {
                            IsDefault = true,
                            PaymentGatewayConnectionID = "payment_gateway_connection_id",
                            PaymentProviderType =
                                BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
                        },
                    ],
                    Status = BillingEntityStatus.Active,
                    TaxRegistrations =
                    [
                        new()
                        {
                            AppliesTo = "applies_to",
                            Code = "code",
                            Value = "value",
                        },
                    ],
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingEntityListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BillingEntityListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    Address = new()
                    {
                        City = "city",
                        Country = "country",
                        Line1 = "line1",
                        Line2 = "line2",
                        PostalCode = "postal_code",
                        State = "state",
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
                    ExternalBillingEntityID = "external_billing_entity_id",
                    InvoiceSettings = new()
                    {
                        AutoCollection = true,
                        AutomaticTaxEnabled = true,
                        EmailDelivery = true,
                        ManualIssuance = true,
                        Memo = "memo",
                        NetTerms = 0,
                    },
                    IsDefault = true,
                    LegalName = "legal_name",
                    Name = "name",
                    PaymentGatewayConnections =
                    [
                        new()
                        {
                            IsDefault = true,
                            PaymentGatewayConnectionID = "payment_gateway_connection_id",
                            PaymentProviderType =
                                BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
                        },
                    ],
                    Status = BillingEntityStatus.Active,
                    TaxRegistrations =
                    [
                        new()
                        {
                            AppliesTo = "applies_to",
                            Code = "code",
                            Value = "value",
                        },
                    ],
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingEntityListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<BillingEntity> expectedData =
        [
            new()
            {
                ID = "id",
                Address = new()
                {
                    City = "city",
                    Country = "country",
                    Line1 = "line1",
                    Line2 = "line2",
                    PostalCode = "postal_code",
                    State = "state",
                },
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
                ExternalBillingEntityID = "external_billing_entity_id",
                InvoiceSettings = new()
                {
                    AutoCollection = true,
                    AutomaticTaxEnabled = true,
                    EmailDelivery = true,
                    ManualIssuance = true,
                    Memo = "memo",
                    NetTerms = 0,
                },
                IsDefault = true,
                LegalName = "legal_name",
                Name = "name",
                PaymentGatewayConnections =
                [
                    new()
                    {
                        IsDefault = true,
                        PaymentGatewayConnectionID = "payment_gateway_connection_id",
                        PaymentProviderType =
                            BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
                    },
                ],
                Status = BillingEntityStatus.Active,
                TaxRegistrations =
                [
                    new()
                    {
                        AppliesTo = "applies_to",
                        Code = "code",
                        Value = "value",
                    },
                ],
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
        var model = new BillingEntityListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    Address = new()
                    {
                        City = "city",
                        Country = "country",
                        Line1 = "line1",
                        Line2 = "line2",
                        PostalCode = "postal_code",
                        State = "state",
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
                    ExternalBillingEntityID = "external_billing_entity_id",
                    InvoiceSettings = new()
                    {
                        AutoCollection = true,
                        AutomaticTaxEnabled = true,
                        EmailDelivery = true,
                        ManualIssuance = true,
                        Memo = "memo",
                        NetTerms = 0,
                    },
                    IsDefault = true,
                    LegalName = "legal_name",
                    Name = "name",
                    PaymentGatewayConnections =
                    [
                        new()
                        {
                            IsDefault = true,
                            PaymentGatewayConnectionID = "payment_gateway_connection_id",
                            PaymentProviderType =
                                BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
                        },
                    ],
                    Status = BillingEntityStatus.Active,
                    TaxRegistrations =
                    [
                        new()
                        {
                            AppliesTo = "applies_to",
                            Code = "code",
                            Value = "value",
                        },
                    ],
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BillingEntityListPageResponse
        {
            Data =
            [
                new()
                {
                    ID = "id",
                    Address = new()
                    {
                        City = "city",
                        Country = "country",
                        Line1 = "line1",
                        Line2 = "line2",
                        PostalCode = "postal_code",
                        State = "state",
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DefaultPaymentGatewayConnectionID = "default_payment_gateway_connection_id",
                    ExternalBillingEntityID = "external_billing_entity_id",
                    InvoiceSettings = new()
                    {
                        AutoCollection = true,
                        AutomaticTaxEnabled = true,
                        EmailDelivery = true,
                        ManualIssuance = true,
                        Memo = "memo",
                        NetTerms = 0,
                    },
                    IsDefault = true,
                    LegalName = "legal_name",
                    Name = "name",
                    PaymentGatewayConnections =
                    [
                        new()
                        {
                            IsDefault = true,
                            PaymentGatewayConnectionID = "payment_gateway_connection_id",
                            PaymentProviderType =
                                BillingEntityPaymentGatewayConnectionPaymentProviderType.Stripe,
                        },
                    ],
                    Status = BillingEntityStatus.Active,
                    TaxRegistrations =
                    [
                        new()
                        {
                            AppliesTo = "applies_to",
                            Code = "code",
                            Value = "value",
                        },
                    ],
                },
            ],
            PaginationMetadata = new() { HasMore = true, NextCursor = "next_cursor" },
        };

        BillingEntityListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
