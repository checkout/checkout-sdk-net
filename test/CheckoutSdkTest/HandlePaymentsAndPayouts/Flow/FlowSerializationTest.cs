using Checkout.Common;
using Checkout.HandlePaymentsAndPayouts.Flow.Entities;
using Checkout.HandlePaymentsAndPayouts.Flow.Requests;
using Checkout.HandlePaymentsAndPayouts.Flow.Responses;
using Checkout.Payments.Contexts;
using Checkout.Payments.Request;
using Checkout.Payments.Sender;
using Checkout.Payments;
using PaymentInstruction = Checkout.Payments.PaymentInstruction;
using PaymentMethodConfiguration = Checkout.HandlePaymentsAndPayouts.Flow.Entities.PaymentMethodConfiguration;
using Checkout.HandlePaymentsAndPayouts.Common;
using Newtonsoft.Json.Linq;
using Shouldly;
using System.Collections.Generic;
using System;
using System.Linq;
using Xunit;

namespace Checkout.HandlePaymentsAndPayouts.Flow
{
    /// <summary>
    /// Schema validation tests for Checkout.HandlePaymentsAndPayouts.Flow.
    /// Grouped by domain; each section below covers one subject.
    /// </summary>
    public class FlowSerializationTest : JsonTestFixture
    {
        private static readonly JsonSerializer Serializer = new JsonSerializer();

        // ------------------------------------------------------------------------
        // PaymentSessionCreateRequest
        // ------------------------------------------------------------------------

        [Fact]
        public void ShouldSerializeWithPaymentPlanAndAuthorizationType()
        {
            var request = new PaymentSessionCreateRequest
            {
                AuthorizationType = AuthorizationType.Estimated,
                PaymentPlan = new PaymentPlan
                {
                    AmountVariability = AmountVariabilityType.Variable,
                    Amount = 1234L,
                    DaysBetweenPayments = 28,
                    TotalNumberOfPayments = 5,
                    Name = "Subscription 1234"
                }
            };

            Should.NotThrow(() => Serializer.Serialize(request));
        }

        [Fact]
        public void ShouldRoundTripSerializeAuthorizationTypeAndPaymentPlan()
        {
            var original = new PaymentSessionCreateRequest
            {
                AuthorizationType = AuthorizationType.Estimated,
                PaymentPlan = new PaymentPlan
                {
                    AmountVariability = AmountVariabilityType.Variable,
                    Amount = 1234L,
                    Name = "Subscription 1234"
                }
            };

            var json = Serializer.Serialize(original);
            var deserialized = (PaymentSessionCreateRequest)Serializer.Deserialize(json, typeof(PaymentSessionCreateRequest));

            json.ShouldContain("\"authorization_type\":\"Estimated\"");
            json.ShouldContain("\"payment_plan\":");
            deserialized.AuthorizationType.ShouldBe(AuthorizationType.Estimated);
            deserialized.PaymentPlan.ShouldNotBeNull();
            deserialized.PaymentPlan.AmountVariability.ShouldBe(AmountVariabilityType.Variable);
            deserialized.PaymentPlan.Amount.ShouldBe(1234L);
            deserialized.PaymentPlan.Name.ShouldBe("Subscription 1234");
        }

        [Fact]
        public void ShouldDeserializeAuthorizationTypeAndPaymentPlan()
        {
            const string json = @"{
                ""authorization_type"": ""Final"",
                ""payment_plan"": {
                    ""amount_variability"": ""Fixed"",
                    ""amount"": 500,
                    ""total_number_of_payments"": 6
                }
            }";

            var result = (PaymentSessionCreateRequest)Serializer.Deserialize(json, typeof(PaymentSessionCreateRequest));

            result.ShouldNotBeNull();
            result.AuthorizationType.ShouldBe(AuthorizationType.Final);
            result.PaymentPlan.ShouldNotBeNull();
            result.PaymentPlan.AmountVariability.ShouldBe(AmountVariabilityType.Fixed);
            result.PaymentPlan.Amount.ShouldBe(500L);
            result.PaymentPlan.TotalNumberOfPayments.ShouldBe(6);
        }

        [Fact]
        public void ShouldSerializeBlikAndSwishInEnabledAndDisabledPaymentMethods()
        {
            var request = new PaymentSessionCreateRequest
            {
                EnabledPaymentMethods = new List<PaymentMethod> { PaymentMethod.Blik, PaymentMethod.Swish },
                DisabledPaymentMethods = new List<PaymentMethod> { PaymentMethod.Swish, PaymentMethod.Blik }
            };

            var json = Serializer.Serialize(request);

            json.ShouldContain("\"enabled_payment_methods\":[\"blik\",\"swish\"]");
            json.ShouldContain("\"disabled_payment_methods\":[\"swish\",\"blik\"]");
        }

        [Fact]
        public void ShouldDeserializeBlikAndSwishInEnabledAndDisabledPaymentMethods()
        {
            const string json =
                "{\"enabled_payment_methods\":[\"blik\",\"swish\"],\"disabled_payment_methods\":[\"swish\",\"blik\"]}";

            var result = (PaymentSessionCreateRequest)Serializer.Deserialize(json, typeof(PaymentSessionCreateRequest));

            result.EnabledPaymentMethods.ShouldBe(new List<PaymentMethod> { PaymentMethod.Blik, PaymentMethod.Swish });
            result.DisabledPaymentMethods.ShouldBe(new List<PaymentMethod> { PaymentMethod.Swish, PaymentMethod.Blik });
        }

        [Fact]
        public void ShouldDeserializeSwaggerExampleOfEnabledAndDisabledPaymentMethods()
        {
            const string json =
                "{\"enabled_payment_methods\":[\"card\",\"applepay\",\"googlepay\"],\"disabled_payment_methods\":[\"eps\",\"ideal\",\"knet\"]}";

            var result = (PaymentSessionCreateRequest)Serializer.Deserialize(json, typeof(PaymentSessionCreateRequest));

            result.EnabledPaymentMethods.ShouldBe(new List<PaymentMethod>
                { PaymentMethod.Card, PaymentMethod.ApplePay, PaymentMethod.GooglePay });
            result.DisabledPaymentMethods.ShouldBe(new List<PaymentMethod>
                { PaymentMethod.Eps, PaymentMethod.Ideal, PaymentMethod.Knet });
        }

        private static readonly List<string> SpecPaymentMethodValues = new List<string>
        {
            // Spec enum PaymentInterfacesPaymentMethodEnum, plus remember_me, which the API supports
            // but the public specification does not list.
            "alipay_cn", "alipay_hk", "alma", "applepay", "bancontact", "benefit", "bizum", "blik", "card",
            "dana", "eps", "gcash", "googlepay", "ideal", "kakaopay", "klarna", "knet", "mbway", "mobilepay",
            "multibanco", "octopus", "p24", "paynow", "paypal", "plaid", "qpay", "remember_me", "sepa",
            "stcpay", "stored_card", "swish", "tabby", "tamara", "tng", "truemoney", "twint", "vipps",
            "wechatpay"
        };

        [Fact]
        public void ShouldMapEveryPaymentMethodToTheSpecValues()
        {
            var serialized = new HashSet<string>();
            foreach (PaymentMethod member in Enum.GetValues(typeof(PaymentMethod)))
            {
                var json = Serializer.Serialize(new PaymentSessionCreateRequest
                    { EnabledPaymentMethods = new List<PaymentMethod> { member } });
                var values = (JArray)JObject.Parse(json)["enabled_payment_methods"];
                values.Count.ShouldBe(1);
                serialized.Add(values[0].Value<string>()).ShouldBeTrue();
            }

            serialized.SetEquals(SpecPaymentMethodValues).ShouldBeTrue(
                "Missing in SDK: " + string.Join(",", SpecPaymentMethodValues.FindAll(v => !serialized.Contains(v))) +
                "; not in spec: " + string.Join(",", new List<string>(serialized).FindAll(v => !SpecPaymentMethodValues.Contains(v))));

            foreach (var value in SpecPaymentMethodValues)
            {
                var result = (PaymentSessionCreateRequest)Serializer.Deserialize(
                    "{\"disabled_payment_methods\":[\"" + value + "\"]}", typeof(PaymentSessionCreateRequest));
                result.DisabledPaymentMethods.Count.ShouldBe(1);
                Serializer.Serialize(new PaymentSessionCreateRequest { DisabledPaymentMethods = result.DisabledPaymentMethods })
                    .ShouldContain("\"disabled_payment_methods\":[\"" + value + "\"]");
            }
        }

        [Fact]
        public void ShouldSerializeRequiredPropertiesOnlyForPaymentSessionCreateRequest()
        {
            var request = new PaymentSessionCreateRequest
            {
                Amount = 1000,
                Currency = Currency.GBP,
                Billing = new BillingInformation { Address = new Address { Country = CountryCode.GB } },
                SuccessUrl = "https://example.com/payments/success",
                FailureUrl = "https://example.com/payments/failure",
                // The SDK defaults capture, payment_type and locale; clear them to send the spec required set only.
                Capture = null,
                PaymentType = null,
                Locale = null
            };

            var json = JObject.Parse(Serializer.Serialize(request));

            json.Properties().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ShouldBe(new[]
                { "amount", "billing", "currency", "failure_url", "success_url" });
            json["amount"].Value<long>().ShouldBe(1000L);
            json["currency"].Value<string>().ShouldBe("GBP");
            json["billing"]["address"]["country"].Value<string>().ShouldBe("GB");
            json["success_url"].Value<string>().ShouldBe("https://example.com/payments/success");
            json["failure_url"].Value<string>().ShouldBe("https://example.com/payments/failure");
        }

        [Fact]
        public void ShouldSerializeSdkDefaultsWithRequiredPropertiesForPaymentSessionCreateRequest()
        {
            var request = new PaymentSessionCreateRequest
            {
                Amount = 1000,
                Currency = Currency.GBP,
                Billing = new BillingInformation { Address = new Address { Country = CountryCode.GB } },
                SuccessUrl = "https://example.com/payments/success",
                FailureUrl = "https://example.com/payments/failure"
            };

            var json = JObject.Parse(Serializer.Serialize(request));

            json.Properties().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ShouldBe(new[]
                { "amount", "billing", "capture", "currency", "failure_url", "locale", "payment_type", "success_url" });
            json["capture"].Value<bool>().ShouldBeTrue();
            json["locale"].Value<string>().ShouldBe("en-GB");
            json["payment_type"].Value<string>().ShouldBe("Regular");
        }

        [Fact]
        public void ShouldRoundTripSerializeAllPropertiesForPaymentSessionCreateRequest()
        {
#pragma warning disable CS0618
            var original = new PaymentSessionCreateRequest
            {
                Amount = 1000,
                Reference = "ORD-5023-4E89",
                Items = new List<Checkout.Payments.Request.Product>
                {
                    new Checkout.Payments.Request.Product
                    {
                        Reference = "858818ac",
                        CommodityCode = "22",
                        UnitOfMeasure = "metres",
                        TotalAmount = 1000,
                        TaxAmount = 100,
                        DiscountAmount = 10,
                        Url = "https://example.com/products/necklace",
                        ImageUrl = "https://example.com/products/necklace.jpg",
                        Name = "Gold Necklace",
                        Quantity = 1,
                        UnitPrice = 1000
                    }
                },
                ThreeDS = new ThreeDsRequest
                {
                    Enabled = true,
                    ChallengeIndicator = ChallengeIndicatorType.NoPreference,
                    Eci = "05",
                    Cryptogram = "AAABAVIREQAAAAAAAAAAAAAAAAA=",
                    Xid = "MDAwMDAwMDAwMDAwMDAwMzIyNzY=",
                    Version = "2.0.1",
                    Exemption = Exemption.LowValue
                },
                Currency = Currency.PLN,
                Billing = new BillingInformation
                {
                    Address = new Address
                    {
                        AddressLine1 = "ul. Marszalkowska 1",
                        AddressLine2 = "lok. 2",
                        City = "Warszawa",
                        State = "MZ",
                        Zip = "00-001",
                        Country = CountryCode.PL
                    },
                    Phone = new Phone { CountryCode = "+48", Number = "500600700" }
                },
                SuccessUrl = "https://example.com/payments/success",
                FailureUrl = "https://example.com/payments/failure",
                BillingDescriptor = new BillingDescriptor { Name = "SUPERHEROES.COM", City = "GTR", Reference = "BD-REF-1" },
                Customer = new Payments.POSTPayments.Responses.RequestAPaymentOrPayoutResponseCreated.Customer.Customer
                {
                    Id = "cus_y3oqhf46pyzuxjbcn2giaqnb44",
                    Email = "jia.tsang@example.com",
                    Name = "Jia Tsang",
                    Phone = new Payments.POSTPayments.Responses.RequestAPaymentOrPayoutResponseCreated.Customer.Phone.Phone
                        { CountryCode = "+1", Number = "415 555 2671" },
                    TaxNumber = "1350693505279",
                    Summary = new Payments.POSTPayments.Responses.RequestAPaymentOrPayoutResponseCreated.Customer.Summary.Summary
                    {
                        RegistrationDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                        FirstTransactionDate = new DateTime(2023, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                        LastPaymentDate = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc),
                        TotalOrderCount = 12,
                        LastPaymentAmount = 5500,
                        IsPremiumCustomer = true,
                        IsReturningCustomer = true,
                        LifetimeValue = 125000
                    }
                },
                Shipping = new ShippingDetails
                {
                    Address = new Address
                    {
                        AddressLine1 = "Drottninggatan 1",
                        AddressLine2 = "Floor 3",
                        City = "Stockholm",
                        State = "AB",
                        Zip = "111 51",
                        Country = CountryCode.SE
                    },
                    Phone = new Phone { CountryCode = "+46", Number = "701234567" }
                },
                Recipient = new PaymentRecipient
                {
                    DateOfBirth = "1985-05-15",
                    AccountNumber = "5555554444",
                    Address = new Address
                    {
                        AddressLine1 = "1 Main St",
                        AddressLine2 = "Flat 4",
                        City = "London",
                        State = "LND",
                        Zip = "SW1A 1AA",
                        Country = CountryCode.GB
                    },
                    FirstName = "John",
                    LastName = "Jones"
                },
                Processing = new ProcessingSettings
                {
                    AccommodationData = new List<AccommodationData>
                    {
                        new AccommodationData
                        {
                            Name = "Hotel Example",
                            BookingReference = "BR-1",
                            CheckInDate = new DateTime(2026, 12, 20),
                            CheckOutDate = new DateTime(2026, 12, 23),
                            Address = new Address { AddressLine1 = "Plac Defilad 1", Zip = "00-901" },
                            State = "MZ",
                            Country = "PL",
                            City = "Warszawa",
                            NumberOfRooms = 2,
                            Guests = new List<PaymentContextsGuests>
                                { new PaymentContextsGuests { FirstName = "Jia", LastName = "Tsang", DateOfBirth = new DateTime(1990, 3, 4) } },
                            Room = new List<PaymentContextsAccommodationRoom>
                                { new PaymentContextsAccommodationRoom { Rate = "42.30", NumberOfNightsAtRoomRate = "3" } }
                        }
                    },
                    AffiliateId = "AF-1",
                    AffiliateUrl = "https://example.com/affiliate",
                    Aft = true,
                    Aggregator = new ProcessingAggregator
                        { SubMerchantId = "SM-1", AggregatorIdVisa = "AGG-VISA-1", AggregatorIdMc = "AGG-MC-1" },
                    AirlineData = new List<AirlineData>
                    {
                        new AirlineData
                        {
                            Ticket = new Ticket
                            {
                                Number = "045-21351455613",
                                IssueDate = new DateTime(2026, 12, 1),
                                IssuingCarrierCode = "AI",
                                TravelPackageIndicator = "B",
                                TravelAgencyName = "World Tours",
                                TravelAgencyCode = "01"
                            },
                            Passenger = new List<Passenger>
                            {
                                new Passenger
                                {
                                    FirstName = "John",
                                    LastName = "Jones",
                                    DateOfBirth = new DateTime(1985, 5, 15),
                                    Address = new PassengerAddress { Country = CountryCode.GB }
                                }
                            },
                            FlightLegDetails = new List<FlightLegDetails>
                            {
                                new FlightLegDetails
                                {
                                    FlightNumber = "101",
                                    CarrierCode = "BA",
                                    ClassOfTravelling = "J",
                                    DepartureAirport = "LHR",
                                    DepartureDate = new DateTime(2026, 12, 20),
                                    DepartureTime = "18:30",
                                    ArrivalAirport = "WAW",
                                    StopOverCode = "x",
                                    FareBasisCode = "SPRSVR"
                                }
                            }
                        }
                    },
                    BrandName = "Acme",
                    CampaignId = 1234,
                    CustomPaymentMethodIds = new List<string> { "cpm_1" },
                    DiscountAmount = 1.5m,
                    DutyAmount = 2.5m,
                    InvoiceId = "INV-001",
                    LineOfBusiness = "Flights",
                    Locale = "en-US",
                    MerchantCallbackUrl = "https://example.com/callback",
                    MerchantInitiatedReason = MerchantInitiatedReason.DelayedCharge,
                    OrderId = "ORD-1",
                    OriginalOrderAmount = 10.5m,
                    PanPreference = PanProcessedType.DPAN,
                    PartnerCustomerRiskData = new PartnerCustomerRiskData { Key = "k", Value = "v" },
                    ProvisionNetworkToken = true,
                    PurchaseCountry = CountryCode.PL,
                    ReceiptId = "RCPT-1",
                    ReconciliationId = "REC-1",
                    ShippingAmount = 3.5m,
                    ShippingTaxAmount = 0.5m,
                    SurchargeAmount = 200,
                    TaxAmount = 4.5m
                },
                Instruction = new PaymentInstruction { Purpose = PaymentPurposeType.FinancialServices },
                ProcessingChannelId = "pc_q4laqzbdu2uerpha4xeneqbe2q",
                AmountAllocations = new List<AmountAllocations>
                {
                    new AmountAllocations
                    {
                        Id = "ent_w4jelhppmfiufdnatam37wrfc4",
                        Amount = 1000,
                        Reference = "ORD-5023-4E89",
                        Commission = new Commission { Amount = 100, Percentage = 1.125 }
                    }
                },
                Metadata = new Dictionary<string, object> { { "coupon_code", "NY2018" } },
                Sender = new PaymentIndividualSender
                {
                    Reference = "8285282045818",
                    FirstName = "John",
                    LastName = "Jones",
                    DateOfBirth = "1985-05-15",
                    Address = new Address
                    {
                        AddressLine1 = "1 Main St",
                        AddressLine2 = "Flat 4",
                        City = "London",
                        State = "LND",
                        Zip = "SW1A 1AA",
                        Country = CountryCode.GB
                    },
                    AccountHolderIdentification = new AccountHolderIdentification
                        { Type = AccountHolderIdentificationType.DrivingLicence, Number = "1234", IssuingCountry = CountryCode.GT }
                },
                CaptureOn = new DateTime(2026, 12, 11, 9, 0, 0, DateTimeKind.Utc),
                Capture = false,
                PaymentType = PaymentType.Recurring,
                Locale = LocaleType.EnGb,
                AuthorizationType = AuthorizationType.Final,
                Description = "Set of 3 masks",
                DisplayName = "Company Test",
                PaymentPlan = new PaymentPlan
                {
                    AmountVariability = AmountVariabilityType.Fixed,
                    Amount = 1000,
                    DaysBetweenPayments = 28,
                    TotalNumberOfPayments = 5,
                    CurrentPaymentNumber = 1,
                    Expiry = "2027-12-31",
                    Name = "Subscription 1234",
                    StartDate = "2026-12-11"
                },
                Risk = new RiskRequest { Enabled = false },
                ExpiresOn = new DateTime(2026, 12, 12, 9, 0, 0, DateTimeKind.Utc),
                EnabledPaymentMethods = new List<PaymentMethod> { PaymentMethod.Blik, PaymentMethod.Card },
                DisabledPaymentMethods = new List<PaymentMethod> { PaymentMethod.Swish },
                PaymentMethodConfiguration = new PaymentMethodConfiguration
                {
                    ApplePay = new ApplePayConfiguration
                    {
                        StorePaymentDetails = StorePaymentDetailsType.Enabled,
                        AccountHolder = IndividualAccountHolder("Apple"),
                        TotalType = TotalType.Pending
                    },
                    Card = new CardConfiguration
                    {
                        StorePaymentDetails = StorePaymentDetailsType.CollectConsent,
                        AccountHolder = IndividualAccountHolder("Card")
                    },
                    GooglePay = new GooglePayConfiguration
                    {
                        StorePaymentDetails = StorePaymentDetailsType.Enabled,
                        AccountHolder = IndividualAccountHolder("Google"),
                        TotalPriceStatus = TotalPriceStatus.Estimated
                    },
                    StoredCard = new StoredCardConfiguration
                    {
                        CustomerId = "cus_y3oqhf46pyzuxjbcn2giaqnb44",
                        InstrumentIds = new List<string> { "src_wmlfc3zyhqzehihu7giusaaawu", "src_ubfj2q76miwundwlk72vxt2i7q" },
                        DefaultInstrumentId = "src_wmlfc3zyhqzehihu7giusaaawu"
                    }
                },
                CustomerRetry = new CustomerRetry { MaxAttempts = 2 },
                IpAddress = "90.197.169.245"
            };

            var json = Serializer.Serialize(original);
            var wire = JObject.Parse(json);
            var result = (PaymentSessionCreateRequest)Serializer.Deserialize(json, typeof(PaymentSessionCreateRequest));

            wire.Properties().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ShouldBe(new[]
            {
                "3ds", "amount", "amount_allocations", "authorization_type", "billing", "billing_descriptor", "capture",
                "capture_on", "currency", "customer", "customer_retry", "description", "disabled_payment_methods",
                "display_name", "enabled_payment_methods", "expires_on", "failure_url", "instruction", "ip_address",
                "items", "locale", "metadata", "payment_method_configuration", "payment_plan", "payment_type",
                "processing", "processing_channel_id", "recipient", "reference", "risk", "sender", "shipping", "success_url"
            });
            json.ShouldContain("\"capture_on\":\"2026-12-11T09:00:00Z\"");
            json.ShouldContain("\"expires_on\":\"2026-12-12T09:00:00Z\"");
            json.ShouldContain("\"enabled_payment_methods\":[\"blik\",\"card\"]");
            json.ShouldContain("\"disabled_payment_methods\":[\"swish\"]");
            var methods = wire["payment_method_configuration"];
            KeysOf(methods).ShouldBe(new[] { "applepay", "card", "googlepay", "stored_card" });
            KeysOf(methods["applepay"]).ShouldBe(new[] { "account_holder", "store_payment_details", "total_type" });
            KeysOf(methods["card"]).ShouldBe(new[] { "account_holder", "store_payment_details" });
            KeysOf(methods["googlepay"]).ShouldBe(new[] { "account_holder", "store_payment_details", "total_price_status" });
            KeysOf(methods["stored_card"]).ShouldBe(new[] { "customer_id", "default_instrument_id", "instrument_ids" });
            methods["applepay"]["store_payment_details"].Value<string>().ShouldBe("enabled");
            methods["applepay"]["total_type"].Value<string>().ShouldBe("pending");
            methods["card"]["store_payment_details"].Value<string>().ShouldBe("collect_consent");
            methods["googlepay"]["store_payment_details"].Value<string>().ShouldBe("enabled");
            methods["googlepay"]["total_price_status"].Value<string>().ShouldBe("estimated");
            foreach (var (method, name) in new[] { ("applepay", "Apple"), ("card", "Card"), ("googlepay", "Google") })
            {
                var holder = methods[method]["account_holder"];
                KeysOf(holder).ShouldBe(new[] { "account_name_inquiry", "first_name", "last_name", "middle_name", "type" });
                holder["type"].Value<string>().ShouldBe("individual");
                holder["first_name"].Value<string>().ShouldBe(name);
                holder["middle_name"].Value<string>().ShouldBe("Q");
                holder["last_name"].Value<string>().ShouldBe("Holder");
                holder["account_name_inquiry"].Value<bool>().ShouldBeTrue();
            }
            // The request property is typed PaymentSender, so the individual sender members are checked on
            // the wire; deserializing back into the base type keeps only type and reference.
            var sender = wire["sender"];
            sender.Cast<JProperty>().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ShouldBe(new[]
                { "address", "date_of_birth", "first_name", "identification", "last_name", "reference", "type" });
            sender["type"].Value<string>().ShouldBe("individual");
            sender["reference"].Value<string>().ShouldBe("8285282045818");
            sender["first_name"].Value<string>().ShouldBe("John");
            sender["last_name"].Value<string>().ShouldBe("Jones");
            sender["date_of_birth"].Value<string>().ShouldBe("1985-05-15");
            sender["address"]["address_line1"].Value<string>().ShouldBe("1 Main St");
            sender["address"]["address_line2"].Value<string>().ShouldBe("Flat 4");
            sender["address"]["city"].Value<string>().ShouldBe("London");
            sender["address"]["state"].Value<string>().ShouldBe("LND");
            sender["address"]["zip"].Value<string>().ShouldBe("SW1A 1AA");
            sender["address"]["country"].Value<string>().ShouldBe("GB");
            sender["identification"]["type"].Value<string>().ShouldBe("driving_licence");
            sender["identification"]["number"].Value<string>().ShouldBe("1234");
            sender["identification"]["issuing_country"].Value<string>().ShouldBe("GT");
            wire["recipient"].Cast<JProperty>().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ShouldBe(new[]
                { "account_number", "address", "dob", "first_name", "last_name" });
            var airline = wire["processing"]["airline_data"][0];
            airline["ticket"]["issue_date"].Value<string>().ShouldBe("2026-12-01");
            // One passenger is sent as an object (the spec passenger is oneOf object or array).
            airline["passenger"].Type.ShouldBe(JTokenType.Object);
            airline["passenger"]["date_of_birth"].Value<string>().ShouldBe("1985-05-15");
            airline["flight_leg_details"][0]["departure_date"].Value<string>().ShouldBe("2026-12-20");
            var accommodation = wire["processing"]["accommodation_data"][0];
            accommodation.Cast<JProperty>().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ShouldBe(new[]
            {
                "address", "booking_reference", "check_in_date", "check_out_date", "city", "country", "guests", "name",
                "number_of_rooms", "room", "state"
            });
            accommodation["check_in_date"].Value<string>().ShouldBe("2026-12-20");
            accommodation["check_out_date"].Value<string>().ShouldBe("2026-12-23");
            accommodation["guests"][0]["date_of_birth"].Value<string>().ShouldBe("1990-03-04");
            wire["recipient"]["dob"].Value<string>().ShouldBe("1985-05-15");

            result.Amount.ShouldBe(1000L);
            result.Reference.ShouldBe("ORD-5023-4E89");
            result.Items.Count.ShouldBe(1);
            var item = result.Items[0];
            item.Reference.ShouldBe("858818ac");
            item.CommodityCode.ShouldBe("22");
            item.UnitOfMeasure.ShouldBe("metres");
            item.TotalAmount.ShouldBe(1000L);
            item.TaxAmount.ShouldBe(100L);
            item.DiscountAmount.ShouldBe(10L);
            item.Url.ShouldBe("https://example.com/products/necklace");
            item.ImageUrl.ShouldBe("https://example.com/products/necklace.jpg");
            item.Name.ShouldBe("Gold Necklace");
            item.Quantity.ShouldBe(1L);
            item.UnitPrice.ShouldBe(1000L);

            result.ThreeDS.Enabled.ShouldBe(true);
            result.ThreeDS.ChallengeIndicator.ShouldBe(ChallengeIndicatorType.NoPreference);
            result.ThreeDS.Eci.ShouldBe("05");
            result.ThreeDS.Cryptogram.ShouldBe("AAABAVIREQAAAAAAAAAAAAAAAAA=");
            result.ThreeDS.Xid.ShouldBe("MDAwMDAwMDAwMDAwMDAwMzIyNzY=");
            result.ThreeDS.Version.ShouldBe("2.0.1");
            result.ThreeDS.Exemption.ShouldBe(Exemption.LowValue);

            result.Currency.ShouldBe(Currency.PLN);
            result.Billing.Address.AddressLine1.ShouldBe("ul. Marszalkowska 1");
            result.Billing.Address.AddressLine2.ShouldBe("lok. 2");
            result.Billing.Address.City.ShouldBe("Warszawa");
            result.Billing.Address.State.ShouldBe("MZ");
            result.Billing.Address.Zip.ShouldBe("00-001");
            result.Billing.Address.Country.ShouldBe(CountryCode.PL);
            result.Billing.Phone.CountryCode.ShouldBe("+48");
            result.Billing.Phone.Number.ShouldBe("500600700");
            result.SuccessUrl.ShouldBe("https://example.com/payments/success");
            result.FailureUrl.ShouldBe("https://example.com/payments/failure");
            result.BillingDescriptor.Name.ShouldBe("SUPERHEROES.COM");
            result.BillingDescriptor.City.ShouldBe("GTR");
            result.BillingDescriptor.Reference.ShouldBe("BD-REF-1");

            result.Customer.Id.ShouldBe("cus_y3oqhf46pyzuxjbcn2giaqnb44");
            result.Customer.Email.ShouldBe("jia.tsang@example.com");
            result.Customer.Name.ShouldBe("Jia Tsang");
            result.Customer.Phone.CountryCode.ShouldBe("+1");
            result.Customer.Phone.Number.ShouldBe("415 555 2671");
            result.Customer.TaxNumber.ShouldBe("1350693505279");
            result.Customer.Summary.RegistrationDate.ShouldBe(new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc));
            result.Customer.Summary.FirstTransactionDate.ShouldBe(new DateTime(2023, 2, 1, 0, 0, 0, DateTimeKind.Utc));
            result.Customer.Summary.LastPaymentDate.ShouldBe(new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc));
            result.Customer.Summary.TotalOrderCount.ShouldBe(12);
            result.Customer.Summary.LastPaymentAmount.ShouldBe(5500L);
            result.Customer.Summary.IsPremiumCustomer.ShouldBe(true);
            result.Customer.Summary.IsReturningCustomer.ShouldBe(true);
            result.Customer.Summary.LifetimeValue.ShouldBe(125000L);

            result.Shipping.Address.AddressLine1.ShouldBe("Drottninggatan 1");
            result.Shipping.Address.AddressLine2.ShouldBe("Floor 3");
            result.Shipping.Address.City.ShouldBe("Stockholm");
            result.Shipping.Address.State.ShouldBe("AB");
            result.Shipping.Address.Zip.ShouldBe("111 51");
            result.Shipping.Address.Country.ShouldBe(CountryCode.SE);
            result.Shipping.Phone.CountryCode.ShouldBe("+46");
            result.Shipping.Phone.Number.ShouldBe("701234567");

            result.Recipient.DateOfBirth.ShouldBe("1985-05-15");
            result.Recipient.AccountNumber.ShouldBe("5555554444");
            result.Recipient.Address.AddressLine1.ShouldBe("1 Main St");
            result.Recipient.Address.AddressLine2.ShouldBe("Flat 4");
            result.Recipient.Address.City.ShouldBe("London");
            result.Recipient.Address.State.ShouldBe("LND");
            result.Recipient.Address.Zip.ShouldBe("SW1A 1AA");
            result.Recipient.Address.Country.ShouldBe(CountryCode.GB);
            result.Recipient.FirstName.ShouldBe("John");
            result.Recipient.LastName.ShouldBe("Jones");

            var processing = result.Processing;
            processing.AccommodationData.Count.ShouldBe(1);
            var stay = processing.AccommodationData[0];
            stay.Name.ShouldBe("Hotel Example");
            stay.BookingReference.ShouldBe("BR-1");
            stay.CheckInDate.ShouldBe(new DateTime(2026, 12, 20));
            stay.CheckOutDate.ShouldBe(new DateTime(2026, 12, 23));
            stay.Address.AddressLine1.ShouldBe("Plac Defilad 1");
            stay.Address.Zip.ShouldBe("00-901");
            stay.State.ShouldBe("MZ");
            stay.Country.ShouldBe("PL");
            stay.City.ShouldBe("Warszawa");
            stay.NumberOfRooms.ShouldBe(2);
            stay.Guests.Count.ShouldBe(1);
            stay.Guests[0].FirstName.ShouldBe("Jia");
            stay.Guests[0].LastName.ShouldBe("Tsang");
            stay.Guests[0].DateOfBirth.ShouldBe(new DateTime(1990, 3, 4));
            stay.Room.Count.ShouldBe(1);
            stay.Room[0].Rate.ShouldBe("42.30");
            stay.Room[0].NumberOfNightsAtRoomRate.ShouldBe("3");
            processing.AffiliateId.ShouldBe("AF-1");
            processing.AffiliateUrl.ShouldBe("https://example.com/affiliate");
            processing.Aft.ShouldBe(true);
            processing.Aggregator.SubMerchantId.ShouldBe("SM-1");
            processing.Aggregator.AggregatorIdVisa.ShouldBe("AGG-VISA-1");
            processing.Aggregator.AggregatorIdMc.ShouldBe("AGG-MC-1");
            processing.AirlineData.Count.ShouldBe(1);
            var flight = processing.AirlineData[0];
            flight.Ticket.Number.ShouldBe("045-21351455613");
            flight.Ticket.IssueDate.ShouldBe(new DateTime(2026, 12, 1));
            flight.Ticket.IssuingCarrierCode.ShouldBe("AI");
            flight.Ticket.TravelPackageIndicator.ShouldBe("B");
            flight.Ticket.TravelAgencyName.ShouldBe("World Tours");
            flight.Ticket.TravelAgencyCode.ShouldBe("01");
            flight.Passenger.Count.ShouldBe(1);
            flight.Passenger[0].FirstName.ShouldBe("John");
            flight.Passenger[0].LastName.ShouldBe("Jones");
            flight.Passenger[0].DateOfBirth.ShouldBe(new DateTime(1985, 5, 15));
            flight.Passenger[0].Address.Country.ShouldBe(CountryCode.GB);
            flight.FlightLegDetails.Count.ShouldBe(1);
            var leg = flight.FlightLegDetails[0];
            leg.FlightNumber.ShouldBe("101");
            leg.CarrierCode.ShouldBe("BA");
            leg.ClassOfTravelling.ShouldBe("J");
            leg.DepartureAirport.ShouldBe("LHR");
            leg.DepartureDate.ShouldBe(new DateTime(2026, 12, 20));
            leg.DepartureTime.ShouldBe("18:30");
            leg.ArrivalAirport.ShouldBe("WAW");
            leg.StopOverCode.ShouldBe("x");
            leg.FareBasisCode.ShouldBe("SPRSVR");
            processing.BrandName.ShouldBe("Acme");
            processing.CampaignId.ShouldBe(1234L);
            processing.CustomPaymentMethodIds.ShouldBe(new List<string> { "cpm_1" });
            processing.DiscountAmount.ShouldBe(1.5m);
            processing.DutyAmount.ShouldBe(2.5m);
            processing.InvoiceId.ShouldBe("INV-001");
            processing.LineOfBusiness.ShouldBe("Flights");
            processing.Locale.ShouldBe("en-US");
            processing.MerchantCallbackUrl.ShouldBe("https://example.com/callback");
            processing.MerchantInitiatedReason.ShouldBe(MerchantInitiatedReason.DelayedCharge);
            processing.OrderId.ShouldBe("ORD-1");
            processing.OriginalOrderAmount.ShouldBe(10.5m);
            processing.PanPreference.ShouldBe(PanProcessedType.DPAN);
            processing.PartnerCustomerRiskData.Key.ShouldBe("k");
            processing.PartnerCustomerRiskData.Value.ShouldBe("v");
            processing.ProvisionNetworkToken.ShouldBe(true);
            processing.PurchaseCountry.ShouldBe(CountryCode.PL);
            processing.ReceiptId.ShouldBe("RCPT-1");
            processing.ReconciliationId.ShouldBe("REC-1");
            processing.ShippingAmount.ShouldBe(3.5m);
            processing.ShippingTaxAmount.ShouldBe(0.5m);
            processing.SurchargeAmount.ShouldBe(200L);
            processing.TaxAmount.ShouldBe(4.5m);

            result.Instruction.Purpose.ShouldBe(PaymentPurposeType.FinancialServices);
            result.ProcessingChannelId.ShouldBe("pc_q4laqzbdu2uerpha4xeneqbe2q");
            result.AmountAllocations.Count.ShouldBe(1);
            result.AmountAllocations[0].Id.ShouldBe("ent_w4jelhppmfiufdnatam37wrfc4");
            result.AmountAllocations[0].Amount.ShouldBe(1000L);
            result.AmountAllocations[0].Reference.ShouldBe("ORD-5023-4E89");
            result.AmountAllocations[0].Commission.Amount.ShouldBe(100L);
            result.AmountAllocations[0].Commission.Percentage.ShouldBe(1.125);
            result.Metadata["coupon_code"].ToString().ShouldBe("NY2018");
            result.Sender.Type.ShouldBe(PaymentSenderType.Individual);
            result.Sender.Reference.ShouldBe("8285282045818");
            result.CaptureOn.ShouldBe(new DateTime(2026, 12, 11, 9, 0, 0, DateTimeKind.Utc));
            result.Capture.ShouldBe(false);
            result.PaymentType.ShouldBe(PaymentType.Recurring);
            result.Locale.ShouldBe(LocaleType.EnGb);
            result.AuthorizationType.ShouldBe(AuthorizationType.Final);
            result.Description.ShouldBe("Set of 3 masks");
            result.DisplayName.ShouldBe("Company Test");

            result.PaymentPlan.AmountVariability.ShouldBe(AmountVariabilityType.Fixed);
            result.PaymentPlan.Amount.ShouldBe(1000L);
            result.PaymentPlan.DaysBetweenPayments.ShouldBe(28);
            result.PaymentPlan.TotalNumberOfPayments.ShouldBe(5);
            result.PaymentPlan.CurrentPaymentNumber.ShouldBe(1);
            result.PaymentPlan.Expiry.ShouldBe("2027-12-31");
            result.PaymentPlan.Name.ShouldBe("Subscription 1234");
            result.PaymentPlan.StartDate.ShouldBe("2026-12-11");

            result.Risk.Enabled.ShouldBe(false);
            result.ExpiresOn.ShouldBe(new DateTime(2026, 12, 12, 9, 0, 0, DateTimeKind.Utc));
            result.EnabledPaymentMethods.ShouldBe(new List<PaymentMethod> { PaymentMethod.Blik, PaymentMethod.Card });
            result.DisabledPaymentMethods.ShouldBe(new List<PaymentMethod> { PaymentMethod.Swish });

            var configuration = result.PaymentMethodConfiguration;
            configuration.ApplePay.StorePaymentDetails.ShouldBe(StorePaymentDetailsType.Enabled);
            configuration.ApplePay.TotalType.ShouldBe(TotalType.Pending);
            configuration.Card.StorePaymentDetails.ShouldBe(StorePaymentDetailsType.CollectConsent);
            configuration.GooglePay.StorePaymentDetails.ShouldBe(StorePaymentDetailsType.Enabled);
            configuration.GooglePay.TotalPriceStatus.ShouldBe(TotalPriceStatus.Estimated);
            configuration.StoredCard.CustomerId.ShouldBe("cus_y3oqhf46pyzuxjbcn2giaqnb44");
            configuration.StoredCard.InstrumentIds.ShouldBe(new List<string> { "src_wmlfc3zyhqzehihu7giusaaawu", "src_ubfj2q76miwundwlk72vxt2i7q" });
            configuration.StoredCard.DefaultInstrumentId.ShouldBe("src_wmlfc3zyhqzehihu7giusaaawu");
            AssertIndividualAccountHolder(configuration.ApplePay.AccountHolder, "Apple");
            AssertIndividualAccountHolder(configuration.Card.AccountHolder, "Card");
            AssertIndividualAccountHolder(configuration.GooglePay.AccountHolder, "Google");

            result.CustomerRetry.MaxAttempts.ShouldBe(2);
            result.IpAddress.ShouldBe("90.197.169.245");
#pragma warning restore CS0618
        }

        private static AccountHolder IndividualAccountHolder(string firstName)
        {
            return new AccountHolder
            {
                Type = AccountHolderType.Individual,
                FirstName = firstName,
                MiddleName = "Q",
                LastName = "Holder",
                AccountNameInquiry = true
            };
        }

        private static void AssertIndividualAccountHolder(AccountHolder holder, string firstName)
        {
            holder.Type.ShouldBe(AccountHolderType.Individual);
            holder.FirstName.ShouldBe(firstName);
            holder.MiddleName.ShouldBe("Q");
            holder.LastName.ShouldBe("Holder");
            holder.AccountNameInquiry.ShouldBeTrue();
        }

        private static IEnumerable<string> KeysOf(JToken token)
        {
            return token.Cast<JProperty>().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal);
        }

        [Fact]
        public void ShouldOmitNullPaymentMethodListsForPaymentSessionCreateRequest()
        {
            var json = Serializer.Serialize(new PaymentSessionCreateRequest());

            json.ShouldNotContain("enabled_payment_methods");
            json.ShouldNotContain("disabled_payment_methods");
        }

        // ------------------------------------------------------------------------
        // PaymentSessionSubmitRequest
        // ------------------------------------------------------------------------

        [Fact]
        public void ShouldSerializeWithRequiredPropertiesForPaymentSessionSubmitRequest()
        {
            var request = new PaymentSessionSubmitRequest
            {
                SessionData = "token_abc123"
            };

            Should.NotThrow(() => new JsonSerializer().Serialize(request));
        }

        [Fact]
        public void ShouldSerializeWithAllNewFields()
        {
            var request = new PaymentSessionSubmitRequest
            {
                SessionData = "token_abc123",
                Amount = 1000,
                Currency = Currency.GBP,
                Reference = "ORD-123",
                ProcessingChannelId = "pc_q4laqzbdu2uerpha4xeneqbe2q",
                Capture = true,
                CaptureOn = new DateTime(2026, 6, 1, 9, 0, 0, DateTimeKind.Utc),
                Billing = new BillingInformation
                {
                    Address = new Address
                    {
                        AddressLine1 = "123 High St.",
                        City = "London",
                        Zip = "SW1A 1AA",
                        Country = CountryCode.GB
                    }
                },
                Shipping = new ShippingDetails
                {
                    Address = new Address
                    {
                        AddressLine1 = "123 High St.",
                        City = "London",
                        Zip = "SW1A 1AA",
                        Country = CountryCode.GB
                    }
                },
                Customer = new Payments.POSTPayments.Responses.RequestAPaymentOrPayoutResponseCreated.Customer.Customer
                {
                    Email = "john.doe@example.com",
                    Name = "John Doe"
                },
                Sender = new PaymentSender(PaymentSenderType.Individual),
                Instruction = new PaymentInstruction
                {
                    Purpose = PaymentPurposeType.FinancialServices
                },
                Metadata = new Dictionary<string, object>
                {
                    { "order_id", "ord_001" },
                    { "campaign", "spring_sale" }
                },
                PaymentMethodConfiguration = new PaymentMethodConfiguration
                {
                    Card = new CardConfiguration()
                }
            };

            var json = new JsonSerializer().Serialize(request);

            json.ShouldNotBeNull();
            json.ShouldContain("session_data");
            json.ShouldContain("processing_channel_id");
            json.ShouldContain("capture_on");
            json.ShouldContain("metadata");
            json.ShouldContain("payment_method_configuration");
        }

        [Fact]
        public void ShouldRoundTripSerializeForPaymentSessionSubmitRequest()
        {
            var original = new PaymentSessionSubmitRequest
            {
                SessionData = "token_abc123",
                Amount = 2500,
                Currency = Currency.USD,
                Reference = "ORD-456",
                ProcessingChannelId = "pc_test",
                Capture = false,
                Metadata = new Dictionary<string, object> { { "key", "value" } }
            };

            var serializer = new JsonSerializer();
            var json = serializer.Serialize(original);
            var deserialized = (PaymentSessionSubmitRequest)serializer.Deserialize(json, typeof(PaymentSessionSubmitRequest));

            deserialized.SessionData.ShouldBe("token_abc123");
            deserialized.Amount.ShouldBe(2500L);
            deserialized.Currency.ShouldBe(Currency.USD);
            deserialized.Reference.ShouldBe("ORD-456");
            deserialized.ProcessingChannelId.ShouldBe("pc_test");
            deserialized.Capture.ShouldBe(false);
            deserialized.Metadata["key"].ToString().ShouldBe("value");
        }

        [Fact]
        public void ShouldSerializeSnakeCaseKeys()
        {
            var request = new PaymentSessionSubmitRequest
            {
                SessionData = "tok",
                ProcessingChannelId = "pc_test",
                CaptureOn = new DateTime(2026, 1, 1),
                PaymentMethodConfiguration = new PaymentMethodConfiguration()
            };

            var json = new JsonSerializer().Serialize(request);

            json.ShouldContain("\"session_data\"");
            json.ShouldContain("\"processing_channel_id\"");
            json.ShouldContain("\"capture_on\"");
            json.ShouldContain("\"payment_method_configuration\"");
        }

        // ------------------------------------------------------------------------
        // PaymentSubmissionResponse
        // ------------------------------------------------------------------------

        [Fact]
        public void ShouldSerializeWithRequiredPropertiesForPaymentSubmissionResponse()
        {
            var response = new PaymentSubmissionResponse();

            Should.NotThrow(() => Serializer.Serialize(response));
        }

        [Fact]
        public void ShouldSerializeWithAllOptionalProperties()
        {
            var response = new PaymentSubmissionResponse
            {
                Id = "pay_abc123",
                Status = "Approved",
                Type = PaymentMethod.Card,
                DeclineReason = "Insufficient funds",
                Action = new { type = "redirect", url = "https://example.com" },
                PaymentSessionId = "ps_xyz",
                PaymentSessionSecret = "secret_abc"
            };

            Should.NotThrow(() => Serializer.Serialize(response));
        }

        [Fact]
        public void ShouldDeserializeApprovedResponse()
        {
            const string json = @"{
                ""id"": ""pay_abc123"",
                ""status"": ""Approved"",
                ""type"": ""card"",
                ""payment_session_id"": ""ps_xyz"",
                ""payment_session_secret"": ""secret_abc""
            }";

            var response = (PaymentSubmissionResponse)Serializer.Deserialize(json, typeof(PaymentSubmissionResponse));

            response.ShouldNotBeNull();
            response.Id.ShouldBe("pay_abc123");
            response.Status.ShouldBe("Approved");
            response.PaymentSessionId.ShouldBe("ps_xyz");
            response.PaymentSessionSecret.ShouldBe("secret_abc");
        }

        [Theory]
        [InlineData("blik", PaymentMethod.Blik)]
        [InlineData("swish", PaymentMethod.Swish)]
        public void ShouldDeserializeBlikAndSwishAsPaymentSubmissionResponseType(string wire, PaymentMethod expected)
        {
            var json = "{\"id\":\"pay_abc123\",\"status\":\"Action Required\",\"type\":\"" + wire + "\"}";

            var response = (PaymentSubmissionResponse)Serializer.Deserialize(json, typeof(PaymentSubmissionResponse));

            response.Type.ShouldBe(expected);
        }

        [Fact]
        public void ShouldDeserializeDeclinedResponse()
        {
            const string json = @"{
                ""id"": ""pay_def456"",
                ""status"": ""Declined"",
                ""type"": ""card"",
                ""decline_reason"": ""Insufficient funds""
            }";

            var response = (PaymentSubmissionResponse)Serializer.Deserialize(json, typeof(PaymentSubmissionResponse));

            response.ShouldNotBeNull();
            response.Id.ShouldBe("pay_def456");
            response.Status.ShouldBe("Declined");
            response.DeclineReason.ShouldBe("Insufficient funds");
        }

        [Fact]
        public void ShouldDeserializeActionRequiredResponse()
        {
            const string json = @"{
                ""id"": ""pay_ghi789"",
                ""status"": ""Action Required"",
                ""type"": ""card"",
                ""action"": { ""type"": ""redirect"" }
            }";

            var response = (PaymentSubmissionResponse)Serializer.Deserialize(json, typeof(PaymentSubmissionResponse));

            response.ShouldNotBeNull();
            response.Id.ShouldBe("pay_ghi789");
            response.Status.ShouldBe("Action Required");
            response.Action.ShouldNotBeNull();
        }

        [Fact]
        public void ShouldRoundTripSerializeForPaymentSubmissionResponse()
        {
            var original = new PaymentSubmissionResponse
            {
                Id = "pay_abc123",
                Status = "Approved",
                Type = PaymentMethod.Card,
                PaymentSessionId = "ps_xyz",
                PaymentSessionSecret = "secret_abc",
                DeclineReason = null,
                Action = null
            };

            var json = Serializer.Serialize(original);
            var deserialized = (PaymentSubmissionResponse)Serializer.Deserialize(json, typeof(PaymentSubmissionResponse));

            deserialized.Id.ShouldBe(original.Id);
            deserialized.Status.ShouldBe(original.Status);
            deserialized.Type.ShouldBe(original.Type);
            deserialized.PaymentSessionId.ShouldBe(original.PaymentSessionId);
            deserialized.PaymentSessionSecret.ShouldBe(original.PaymentSessionSecret);
        }

        // ------------------------------------------------------------------------
        // CustomerRetry
        // ------------------------------------------------------------------------

        [Fact]
        public void ShouldSerializeCustomerRetryWithOnlyMaxAttempts()
        {
            Serializer.Serialize(new CustomerRetry { MaxAttempts = 2 }).ShouldBe("{\"max_attempts\":2}");
        }

        [Fact]
        public void ShouldRoundTripCustomerRetrySwaggerExample()
        {
            var result = (CustomerRetry)Serializer.Deserialize("{\"max_attempts\":2}", typeof(CustomerRetry));

            result.MaxAttempts.ShouldBe(2);
            Serializer.Serialize(result).ShouldBe("{\"max_attempts\":2}");
        }

        [Fact]
        public void ShouldSerializeCustomerRetryForPaymentSessionCreateRequest()
        {
            var json = Serializer.Serialize(new PaymentSessionCreateRequest
                { CustomerRetry = new CustomerRetry { MaxAttempts = 5 } });

            json.ShouldContain("\"customer_retry\":{\"max_attempts\":5}");
        }

#pragma warning disable CS0618
        [Fact]
        public void ShouldConvertPaymentRetryRequestToCustomerRetry()
        {
            var request = new PaymentSessionCreateRequest
                { CustomerRetry = new PaymentRetryRequest { MaxAttempts = 2 } };

            Serializer.Serialize(request.CustomerRetry).ShouldBe("{\"max_attempts\":2}");
        }

        [Fact]
        public void ShouldConvertNullPaymentRetryRequestAndNullMaxAttempts()
        {
            CustomerRetry fromNull = (PaymentRetryRequest)null;
            CustomerRetry fromEmpty = new PaymentRetryRequest();

            fromNull.ShouldBeNull();
            fromEmpty.MaxAttempts.ShouldBeNull();
            Serializer.Serialize(fromEmpty).ShouldBe("{}");
        }
#pragma warning restore CS0618
    }
}
