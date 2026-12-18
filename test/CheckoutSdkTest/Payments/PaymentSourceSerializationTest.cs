using System;
using Checkout.HandlePaymentsAndPayouts.Payments.POSTPayments.Responses.RequestAPaymentOrPayoutResponseCreated;
using Checkout.HandlePaymentsAndPayouts.Payments.Common.Source;
using Checkout.Common;
using Checkout.Payments.Request.Source.Apm;
using Checkout.Payments.Request.Source;
using Checkout.Payments.Request;
using Checkout.Payments.Response.Source;
using Checkout.Payments.Response;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;
using RequestHolders = Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder;
using ResponseHolders = Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolderResponse;
using CardEligibilityType = Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.CardEligibility.CardEligibilityType;
using CardWalletType = Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.CardWalletType;
using IndividualAccountHolder = Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder.IndividualAccountHolder.IndividualAccountHolder;
using CorporateAccountHolder = Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder.CorporateAccountHolder.CorporateAccountHolder;
using GovernmentAccountHolder = Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder.GovernmentAccountHolder.GovernmentAccountHolder;
using HppCardSource = Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.CardSource;
using HppCard = Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource;

namespace Checkout.Payments
{
    /// <summary>
    /// Schema validation tests for Checkout.Payments.
    /// Grouped by domain; each section below covers one subject.
    /// </summary>
    public class PaymentSourceSerializationTest
    {
        private static readonly JsonSerializer Serializer = new JsonSerializer();

        // ------------------------------------------------------------------------
        // PaymentSourceType
        // Schema validation tests for PaymentSourceType, value by value in both directions.
        // ------------------------------------------------------------------------

        [Theory]
        [InlineData(PaymentSourceType.Card, "card")]
        [InlineData(PaymentSourceType.Id, "id")]
        [InlineData(PaymentSourceType.NetworkToken, "network_token")]
        [InlineData(PaymentSourceType.Token, "token")]
        [InlineData(PaymentSourceType.Ach, "ach")]
        [InlineData(PaymentSourceType.Customer, "customer")]
        [InlineData(PaymentSourceType.ProviderToken, "provider_token")]
        [InlineData(PaymentSourceType.DLocal, "dLocal")]
        [InlineData(PaymentSourceType.CurrencyAccount, "currency_account")]
        [InlineData(PaymentSourceType.Boleto, "boleto")]
        [InlineData(PaymentSourceType.Fawry, "fawry")]
        [InlineData(PaymentSourceType.Giropay, "giropay")]
        [InlineData(PaymentSourceType.Ideal, "ideal")]
        [InlineData(PaymentSourceType.Oxxo, "oxxo")]
        [InlineData(PaymentSourceType.PagoFacil, "pagofacil")]
        [InlineData(PaymentSourceType.RapiPago, "rapipago")]
        [InlineData(PaymentSourceType.Klarna, "klarna")]
        [InlineData(PaymentSourceType.Sofort, "sofort")]
        [InlineData(PaymentSourceType.Knet, "knet")]
        [InlineData(PaymentSourceType.QPay, "qpay")]
        [InlineData(PaymentSourceType.Alipay, "alipay")]
        [InlineData(PaymentSourceType.PayPal, "paypal")]
        [InlineData(PaymentSourceType.Multibanco, "multibanco")]
        [InlineData(PaymentSourceType.Octopus, "octopus")]
        [InlineData(PaymentSourceType.Plaid, "plaid")]
        [InlineData(PaymentSourceType.EPS, "eps")]
        [InlineData(PaymentSourceType.Illicado, "illicado")]
        [InlineData(PaymentSourceType.Poli, "poli")]
        [InlineData(PaymentSourceType.Przelewy24, "p24")]
        [InlineData(PaymentSourceType.BenefitPay, "benefitpay")]
        [InlineData(PaymentSourceType.Bizum, "bizum")]
        [InlineData(PaymentSourceType.Bancontact, "bancontact")]
        [InlineData(PaymentSourceType.Blik, "blik")]
        [InlineData(PaymentSourceType.Tamara, "tamara")]
        [InlineData(PaymentSourceType.BankAccount, "bank_account")]
        [InlineData(PaymentSourceType.AlipayHk, "alipay_hk")]
        [InlineData(PaymentSourceType.AlipayCn, "alipay_cn")]
        [InlineData(PaymentSourceType.AlipayPlus, "alipay_plus")]
        [InlineData(PaymentSourceType.Gcash, "gcash")]
        [InlineData(PaymentSourceType.Wechatpay, "wechatpay")]
        [InlineData(PaymentSourceType.Dana, "dana")]
        [InlineData(PaymentSourceType.Kakaopay, "kakaopay")]
        [InlineData(PaymentSourceType.Truemoney, "truemoney")]
        [InlineData(PaymentSourceType.Tng, "tng")]
        [InlineData(PaymentSourceType.Afterpay, "afterpay")]
        [InlineData(PaymentSourceType.Benefit, "benefit")]
        [InlineData(PaymentSourceType.Mbway, "mbway")]
        [InlineData(PaymentSourceType.Postfinance, "postfinance")]
        [InlineData(PaymentSourceType.Stcpay, "stcpay")]
        [InlineData(PaymentSourceType.Alma, "alma")]
        [InlineData(PaymentSourceType.Trustly, "trustly")]
        [InlineData(PaymentSourceType.Cvconnect, "cvconnect")]
        [InlineData(PaymentSourceType.Sepa, "sepa")]
        [InlineData(PaymentSourceType.Sequra, "sequra")]
        [InlineData(PaymentSourceType.Tabby, "tabby")]
        [InlineData(PaymentSourceType.Applepay, "applepay")]
        [InlineData(PaymentSourceType.Googlepay, "googlepay")]
        [InlineData(PaymentSourceType.Bacs, "bacs")]
        [InlineData(PaymentSourceType.Mobilepay, "mobilepay")]
        [InlineData(PaymentSourceType.Paynow, "paynow")]
        [InlineData(PaymentSourceType.Swish, "swish")]
        [InlineData(PaymentSourceType.Twint, "twint")]
        [InlineData(PaymentSourceType.Vipps, "vipps")]
        public void ShouldMapEveryPaymentSourceTypeToItsWireValue(
            PaymentSourceType sourceType,
            string wireValue)
        {
            CheckoutUtils.GetEnumMemberValue(sourceType).ShouldBe(wireValue);
            CheckoutUtils.GetEnumFromStringMemberValue<PaymentSourceType>(wireValue).ShouldBe(sourceType);
        }

        // ------------------------------------------------------------------------
        // ApmRequestSource
        // Schema validation tests for the alternative payment method request sources added to close the
        // gap between PaymentSourceType and the typed request source classes.
        // ------------------------------------------------------------------------

        [Theory]
        [InlineData(typeof(RequestMobilePaySource), "mobilepay")]
        [InlineData(typeof(RequestPayNowSource), "paynow")]
        [InlineData(typeof(RequestTwintSource), "twint")]
        [InlineData(typeof(RequestVippsSource), "vipps")]
        public void ShouldSerializeTypeOnlySources(System.Type sourceType, string wireType)
        {
            var source = (AbstractRequestSource)System.Activator.CreateInstance(sourceType);

            var json = Serializer.Serialize(source);

            json.ShouldBe("{\"type\":\"" + wireType + "\"}");
        }

        [Fact]
        public void ShouldRoundTripSerializeSwishSource()
        {
            var original = new RequestSwishSource
            {
                PaymentCountry = CountryCode.SE,
                AccountHolder = new SwishAccountHolder
                {
                    FirstName = "Bruce",
                    LastName = "Wayne"
                },
                BillingDescriptor = new SwishBillingDescriptor { Name = "CKO Store" }
            };

            var json = Serializer.Serialize(original);
            var d = (RequestSwishSource)Serializer.Deserialize(json, typeof(RequestSwishSource));

            json.ShouldContain("\"type\":\"swish\"");
            json.ShouldContain("\"payment_country\":\"SE\"");
            d.Type.ShouldBe(PaymentSourceType.Swish);
            d.PaymentCountry.ShouldBe(CountryCode.SE);
            d.AccountHolder.FirstName.ShouldBe(original.AccountHolder.FirstName);
            d.AccountHolder.LastName.ShouldBe(original.AccountHolder.LastName);
            d.BillingDescriptor.Name.ShouldBe(original.BillingDescriptor.Name);
        }

        [Fact]
        public void ShouldDeserializeSwishSwaggerExample()
        {
            const string json = @"{
                ""type"": ""swish"",
                ""payment_country"": ""SE"",
                ""account_holder"": { ""first_name"": ""Bruce"", ""last_name"": ""Wayne"" },
                ""billing_descriptor"": { ""name"": ""CKO Store"" }
            }";

            var s = (RequestSwishSource)Serializer.Deserialize(json, typeof(RequestSwishSource));

            s.Type.ShouldBe(PaymentSourceType.Swish);
            s.PaymentCountry.ShouldBe(CountryCode.SE);
            s.AccountHolder.FirstName.ShouldBe("Bruce");
            s.AccountHolder.LastName.ShouldBe("Wayne");
            s.BillingDescriptor.Name.ShouldBe("CKO Store");
        }

        // ------------------------------------------------------------------------
        // BacsPaymentSource
        // Schema validation tests for the bacs payment source, covering both
        // PaymentRequestBacsSource and PaymentGetResponseBacsSource.
        // ------------------------------------------------------------------------

        [Fact]
        public void ShouldRoundTripSerializeRequestSource()
        {
            var original = new RequestBacsSource
            {
                Id = "src_wmlfc3zyhqzehihu7giusaaawu"
            };

            var json = Serializer.Serialize(original);
            var deserialized = (RequestBacsSource)Serializer
                .Deserialize(json, typeof(RequestBacsSource));

            json.ShouldContain("\"type\":\"bacs\"");
            json.ShouldContain("\"id\":\"src_wmlfc3zyhqzehihu7giusaaawu\"");
            deserialized.Type.ShouldBe(PaymentSourceType.Bacs);
            deserialized.Id.ShouldBe(original.Id);
        }

        [Fact]
        public void ShouldDeserializeResponseSourceToTypedClass()
        {
            const string json = @"{
                ""id"": ""pay_mbabizu24mvu3mela5njyhpit4"",
                ""source"": {
                    ""type"": ""bacs"",
                    ""id"": ""src_wmlfc3zyhqzehihu7giusaaawu""
                }
            }";

            var response = (GetPaymentResponse)Serializer.Deserialize(json, typeof(GetPaymentResponse));

            var bacsSource = response.Source.ShouldBeOfType<BacsResponseSource>();
            bacsSource.SourceType.ShouldBe(PaymentSourceType.Bacs);
            bacsSource.Type().ShouldBe(PaymentSourceType.Bacs);
            bacsSource.Id.ShouldBe("src_wmlfc3zyhqzehihu7giusaaawu");
        }

        [Fact]
        public void ShouldRoundTripSerializeResponseSource()
        {
            var original = new BacsResponseSource
            {
                SourceType = PaymentSourceType.Bacs,
                Id = "src_wmlfc3zyhqzehihu7giusaaawu"
            };

            var json = Serializer.Serialize(original);
            var deserialized = (BacsResponseSource)Serializer
                .Deserialize(json, typeof(BacsResponseSource));

            json.ShouldContain("\"type\":\"bacs\"");
            json.ShouldContain("\"id\":\"src_wmlfc3zyhqzehihu7giusaaawu\"");
            deserialized.SourceType.ShouldBe(original.SourceType);
            deserialized.Id.ShouldBe(original.Id);
        }

        // ------------------------------------------------------------------------
        // PaymentRequestFallbackSource
        // ------------------------------------------------------------------------

        [Fact]
        public void ShouldSerializeFallbackSource()
        {
            var request = new PaymentRequest
            {
                FallbackSource = new RequestCardSource
                {
                    Number = "4543474002249996",
                    ExpiryMonth = 6,
                    ExpiryYear = 2030,
                    Cvv = "956"
                }
            };

            var json = Serializer.Serialize(request);

            json.ShouldContain("\"fallback_source\"");
            json.ShouldContain("4543474002249996");
        }

        [Fact]
        public void ShouldRoundTripSerializeFallbackSource()
        {
            var original = new PaymentRequest
            {
                FallbackSource = new RequestCardSource
                {
                    Number = "4543474002249996",
                    ExpiryMonth = 6,
                    ExpiryYear = 2030,
                    Cvv = "956",
                    Name = "Bruce Wayne"
                }
            };

            var json = Serializer.Serialize(original);
            var deserialized = (PaymentRequest)Serializer.Deserialize(json, typeof(PaymentRequest));

            deserialized.FallbackSource.ShouldNotBeNull();
            deserialized.FallbackSource.Number.ShouldBe("4543474002249996");
            deserialized.FallbackSource.ExpiryMonth.ShouldBe(6);
            deserialized.FallbackSource.ExpiryYear.ShouldBe(2030);
            deserialized.FallbackSource.Cvv.ShouldBe("956");
            deserialized.FallbackSource.Name.ShouldBe("Bruce Wayne");
        }

        [Fact]
        public void ShouldDeserializeSwaggerExample()
        {
            const string json = @"{
                ""fallback_source"": {
                    ""type"": ""card"",
                    ""number"": ""4543474002249996"",
                    ""expiry_month"": 6,
                    ""expiry_year"": 2030,
                    ""cvv"": ""956""
                }
            }";

            var request = (PaymentRequest)Serializer.Deserialize(json, typeof(PaymentRequest));

            request.FallbackSource.ShouldNotBeNull();
            request.FallbackSource.Number.ShouldBe("4543474002249996");
            request.FallbackSource.ExpiryMonth.ShouldBe(6);
            request.FallbackSource.ExpiryYear.ShouldBe(2030);
        }

        // ------------------------------------------------------------------------
        // PaymentCreateResponseSourceDispatch
        // Schema validation tests for the POST /payments 201 response source. PaymentResponseSource
        // maps card, ach, alipay_cn, bank_account, sepa and bacs. The converter throws
        // CheckoutApiException for a type it does not recognise, so every mapped type must resolve.
        // ------------------------------------------------------------------------

        [Theory]
        [InlineData("card")]
        [InlineData("ach")]
        [InlineData("alipay_cn")]
        [InlineData("bank_account")]
        [InlineData("sepa")]
        [InlineData("bacs")]
        public void ShouldResolveEveryMappedCreateResponseSourceType(string type)
        {
            var json = @"{""id"":""pay_mbabizu24mvu3mela5njyhpit4"",""source"":{""type"":""" +
                       type + @""",""id"":""src_wmlfc3zyhqzehihu7giusaaawu""}}";

            var response = (RequestAPaymentOrPayoutResponseCreated)Serializer
                .Deserialize(json, typeof(RequestAPaymentOrPayoutResponseCreated));

            response.Source.ShouldNotBeNull();
            response.Source.Type.ShouldNotBeNull();
            CheckoutUtils.GetEnumMemberValue(response.Source.Type.GetValueOrDefault()).ShouldBe(type);
        }

        // Every type that PaymentResponseSource maps to PaymentDeclinedSourceResponse must keep the
        // id, which that schema declares required alongside type.
        [Theory]
        [InlineData("ach", SourceType.Ach,
            typeof(HandlePaymentsAndPayouts.Payments.Common.Source.AchSource.AchSource))]
        [InlineData("alipay_cn", SourceType.AlipayCn,
            typeof(HandlePaymentsAndPayouts.Payments.Common.Source.AlipayCnSource.AlipayCnSource))]
        [InlineData("bank_account", SourceType.BankAccount,
            typeof(HandlePaymentsAndPayouts.Payments.Common.Source.BankAccountSource.BankAccountSource))]
        [InlineData("sepa", SourceType.Sepa,
            typeof(HandlePaymentsAndPayouts.Payments.Common.Source.SepaSource.SepaSource))]
        [InlineData("bacs", SourceType.Bacs,
            typeof(HandlePaymentsAndPayouts.Payments.Common.Source.BacsSource.BacsSource))]
        public void ShouldDeserializeTheIdOnEveryDeclinedCreateResponseSource(
            string wireType,
            SourceType expectedType,
            Type expectedSourceType)
        {
            var json = @"{
                ""id"": ""pay_mbabizu24mvu3mela5njyhpit4"",
                ""source"": { ""type"": """ + wireType + @""", ""id"": ""src_wmlfc3zyhqzehihu7giusaaawu"" }
            }";

            var response = (RequestAPaymentOrPayoutResponseCreated)Serializer
                .Deserialize(json, typeof(RequestAPaymentOrPayoutResponseCreated));

            var source = response.Source;
            source.ShouldBeOfType(expectedSourceType);
            source.Type.ShouldBe(expectedType);

            var id = expectedSourceType.GetProperty("Id");
            id.ShouldNotBeNull();
            id.GetValue(source).ShouldBe("src_wmlfc3zyhqzehihu7giusaaawu");
        }

        // ------------------------------------------------------------------------
        // ApmRequestSourceCoverage
        // Every wire value in the PaymentRequestSource discriminator must have a request-source
        // class, and each must serialize its own type.
        // ------------------------------------------------------------------------

        [Theory]
        [InlineData(typeof(RequestAlipayCnSource), "alipay_cn")]
        [InlineData(typeof(RequestAlipayHkSource), "alipay_hk")]
        [InlineData(typeof(RequestDanaSource), "dana")]
        [InlineData(typeof(RequestGcashSource), "gcash")]
        [InlineData(typeof(RequestKakaopaySource), "kakaopay")]
        [InlineData(typeof(RequestTngSource), "tng")]
        [InlineData(typeof(RequestTruemoneySource), "truemoney")]
        [InlineData(typeof(RequestBacsSource), "bacs")]
        [InlineData(typeof(RequestMobilePaySource), "mobilepay")]
        [InlineData(typeof(RequestPayNowSource), "paynow")]
        [InlineData(typeof(RequestSwishSource), "swish")]
        [InlineData(typeof(RequestTwintSource), "twint")]
        [InlineData(typeof(RequestVippsSource), "vipps")]
        public void ShouldSerializeEachApmRequestSourceWithItsOwnType(Type sourceType, string wire)
        {
            var source = (AbstractRequestSource)Activator.CreateInstance(sourceType);

            Serializer.Serialize(source).ShouldContain(@"""type"":""" + wire + @"""");
        }


        // ------------------------------------------------------------------------
        // RequestSepaSource
        // Schema validation tests for RequestSepaSource against PaymentRequestSEPAV4Source, which
        // declares type, country, account_number, currency, mandate_id, mandate_type,
        // date_of_signature and account_holder. mandate_type was previously absent from the SDK.
        // ------------------------------------------------------------------------

        [Fact]
        public void ShouldSerializeTheSepaSourceMandateType()
        {
            var source = new RequestSepaSource
            {
                Country = CountryCode.FR,
                AccountNumber = "FR7630006000011234567890189",
                Currency = Common.Currency.EUR,
                MandateId = "123456",
                MandateType = SepaMandateType.B2B,
                DateOfSignature = "2022-08-02"
            };

            var json = Serializer.Serialize(source);

            json.ShouldContain(@"""type"":""sepa""");
            json.ShouldContain(@"""country"":""FR""");
            json.ShouldContain(@"""account_number"":""FR7630006000011234567890189""");
            json.ShouldContain(@"""currency"":""EUR""");
            json.ShouldContain(@"""mandate_id"":""123456""");
            json.ShouldContain(@"""mandate_type"":""B2B""");
            json.ShouldContain(@"""date_of_signature"":""2022-08-02""");
        }

        [Theory]
        [InlineData(SepaMandateType.Core, "Core")]
        [InlineData(SepaMandateType.B2B, "B2B")]
        public void ShouldMapEverySepaMandateTypeToItsWireValue(SepaMandateType type, string wire)
        {
            CheckoutUtils.GetEnumMemberValue(type).ShouldBe(wire);
            CheckoutUtils.GetEnumFromStringMemberValue<SepaMandateType>(wire).ShouldBe(type);
        }

        [Fact]
        public void ShouldNotSendAMandateTypeThatWasNotSet()
        {
            var source = new RequestSepaSource { Country = CountryCode.FR };

            Serializer.Serialize(source).ShouldNotContain("mandate_type");
        }

        [Fact]
        public void ShouldKeepTheSepaMandateEnumsSeparate()
        {
            // The payments source enum and the instruments enum carry the same two values today but
            // belong to independent schemas. The previous platform's MandateType is a different set
            // entirely, which is why neither is shared.
            CheckoutUtils.GetEnumMemberValue(SepaMandateType.Core).ShouldBe("Core");
            CheckoutUtils.GetEnumMemberValue(Instruments.SepaMandateType.Core).ShouldBe("Core");
            CheckoutUtils.GetEnumMemberValue(Sources.Previous.MandateType.Single).ShouldBe("single");
            CheckoutUtils.GetEnumMemberValue(Sources.Previous.MandateType.Recurring).ShouldBe("recurring");
        }

        // ------------------------------------------------------------------------
        // RequestAchSource.AccountType
        // PaymentRequestAchSource is the only schema declaring savings / checking /
        // cash. It previously used Checkout.Common.AccountType, which declares
        // "current" instead of "checking", so a valid account type could not be sent
        // and an invalid one was offered.
        // ------------------------------------------------------------------------

        [Theory]
        [InlineData(AchSourceAccountType.Savings, "savings")]
        [InlineData(AchSourceAccountType.Checking, "checking")]
        [InlineData(AchSourceAccountType.Cash, "cash")]
        public void ShouldSerializeAchSourceAccountType(AchSourceAccountType accountType, string expected)
        {
            var source = new RequestAchSource { AccountType = accountType };

            var json = Serializer.Serialize(source);

            json.ShouldContain("\"account_type\":\"" + expected + "\"");
        }

        [Fact]
        public void ShouldDeclareExactlyTheThreeAchSourceAccountTypes()
        {
            var values = System.Enum.GetNames(typeof(AchSourceAccountType));

            values.Length.ShouldBe(3);
            values.ShouldContain("Savings");
            values.ShouldContain("Checking");
            values.ShouldContain("Cash");
        }

        [Fact]
        public void AchSourceAccountTypeShouldDifferFromTheSharedAccountType()
        {
            // The shared enum cannot express "checking" and offers "current", which
            // PaymentRequestAchSource rejects. If these two are ever unified, this fails.
            System.Enum.GetNames(typeof(AccountType)).ShouldContain("Current");
            System.Enum.GetNames(typeof(AccountType)).ShouldNotContain("Checking");
            System.Enum.GetNames(typeof(AchSourceAccountType)).ShouldNotContain("Current");
        }

        [Fact]
        public void ShouldRoundTripAchSourceWithCheckingAccountType()
        {
            var original = new RequestAchSource
            {
                AccountType = AchSourceAccountType.Checking,
                Country = CountryCode.US,
                AccountNumber = "136549956",
                BankCode = "021000021"
            };

            var json = Serializer.Serialize(original);

            json.ShouldContain("\"type\":\"ach\"");
            json.ShouldContain("\"account_type\":\"checking\"");
            json.ShouldContain("\"account_number\":\"136549956\"");
            json.ShouldContain("\"bank_code\":\"021000021\"");
        }

        // ------------------------------------------------------------------------
        // 01/02/03_RequestSources_AccountHolder
        // The account_holder of a card or id request source. account_name_inquiry is a boolean on the
        // request; the API rejects a result value such as "full_match" with request_body_malformed.
        // ------------------------------------------------------------------------

        [Fact]
        public void ShouldSendAccountNameInquiryAsBooleanOnAnIndividualCardSourceAccountHolder()
        {
            var request = new PaymentRequest
            {
                Source = new RequestCardSource
                {
                    Number = "4543474002249996",
                    ExpiryMonth = 6,
                    ExpiryYear = 2030,
                    Name = "John Smith",
                    Cvv = "956",
                    Stored = false,
                    StoreForFutureUse = true,
                    BillingAddress = new Address { AddressLine1 = "123 High St.", City = "London", Country = CountryCode.GB },
                    Phone = new Phone { CountryCode = "44", Number = "2071234567" },
                    AllowUpdate = true,
                    AccountHolder = new IndividualAccountHolder
                    {
                        FirstName = "John",
                        MiddleName = "Paul",
                        LastName = "Smith",
                        AccountNameInquiry = true
                    }
                }
            };

            var source = JObject.Parse(Serializer.Serialize(request))["source"];

            source["type"].Value<string>().ShouldBe("card");
            source["number"].Value<string>().ShouldBe("4543474002249996");
            source["expiry_month"].Value<int>().ShouldBe(6);
            source["expiry_year"].Value<int>().ShouldBe(2030);
            source["name"].Value<string>().ShouldBe("John Smith");
            source["cvv"].Value<string>().ShouldBe("956");
            source["stored"].Value<bool>().ShouldBeFalse();
            source["store_for_future_use"].Value<bool>().ShouldBeTrue();
            source["billing_address"]["address_line1"].Value<string>().ShouldBe("123 High St.");
            source["phone"]["number"].Value<string>().ShouldBe("2071234567");
            source["allow_update"].Value<bool>().ShouldBeTrue();
            JToken.DeepEquals(source["account_holder"], JObject.Parse(
                    @"{""type"":""individual"",""first_name"":""John"",""middle_name"":""Paul"",""last_name"":""Smith"",""account_name_inquiry"":true}"))
                .ShouldBeTrue(source["account_holder"].ToString());
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void ShouldRoundTripTheIndividualRequestAccountHolder(bool accountNameInquiry)
        {
            var original = new IndividualAccountHolder
            {
                FirstName = "John",
                MiddleName = "Paul",
                LastName = "Smith",
                AccountNameInquiry = accountNameInquiry
            };

            var json = Serializer.Serialize(original);
            var deserialized = (IndividualAccountHolder)Serializer.Deserialize(json, typeof(IndividualAccountHolder));

            json.ShouldContain("\"account_name_inquiry\":" + (accountNameInquiry ? "true" : "false"));
            deserialized.Type.ShouldBe(RequestHolders.AccountHolderType.Individual);
            deserialized.FirstName.ShouldBe("John");
            deserialized.MiddleName.ShouldBe("Paul");
            deserialized.LastName.ShouldBe("Smith");
            deserialized.AccountNameInquiry.ShouldBe(accountNameInquiry);
        }

        [Fact]
        public void ShouldSendAccountNameInquiryAsBooleanOnCorporateAndGovernmentAccountHolders()
        {
            var corporate = new CorporateAccountHolder { CompanyName = "Acme Ltd", AccountNameInquiry = true };
            var government = new GovernmentAccountHolder { CompanyName = "HM Treasury", AccountNameInquiry = false };

            Serializer.Serialize(corporate)
                .ShouldBe("{\"type\":\"corporate\",\"company_name\":\"Acme Ltd\",\"account_name_inquiry\":true}");
            Serializer.Serialize(government)
                .ShouldBe("{\"type\":\"government\",\"company_name\":\"HM Treasury\",\"account_name_inquiry\":false}");

            var corporateBack = (CorporateAccountHolder)Serializer.Deserialize(Serializer.Serialize(corporate),
                typeof(CorporateAccountHolder));
            corporateBack.Type.ShouldBe(RequestHolders.AccountHolderType.Corporate);
            corporateBack.CompanyName.ShouldBe("Acme Ltd");
            corporateBack.AccountNameInquiry.ShouldBe(true);
            var governmentBack = (GovernmentAccountHolder)Serializer.Deserialize(Serializer.Serialize(government),
                typeof(GovernmentAccountHolder));
            governmentBack.Type.ShouldBe(RequestHolders.AccountHolderType.Government);
            governmentBack.CompanyName.ShouldBe("HM Treasury");
            governmentBack.AccountNameInquiry.ShouldBe(false);
        }

        [Fact]
        public void ShouldNotSendAccountNameInquiryThatWasNotSet()
        {
            var json = Serializer.Serialize(new IndividualAccountHolder { FirstName = "John", LastName = "Smith" });

            json.ShouldBe("{\"type\":\"individual\",\"first_name\":\"John\",\"last_name\":\"Smith\"}");
        }

        [Fact]
        public void ShouldSendTheAccountHolderOfAnIdSource()
        {
            var request = new PaymentRequest
            {
                Source = new RequestIdSource
                {
                    Id = "src_wmlfc3zyhqzehihu7giusaaawu",
                    Cvv = "956",
                    PaymentMethod = "ach",
                    BillingAddress = new Address { City = "London", Country = CountryCode.GB },
                    Phone = new Phone { CountryCode = "44", Number = "2071234567" },
                    AllowUpdate = false,
                    AccountHolder = new CorporateAccountHolder { CompanyName = "Acme Ltd", AccountNameInquiry = true }
                }
            };

            var source = JObject.Parse(Serializer.Serialize(request))["source"];

            source["type"].Value<string>().ShouldBe("id");
            source["id"].Value<string>().ShouldBe("src_wmlfc3zyhqzehihu7giusaaawu");
            source["cvv"].Value<string>().ShouldBe("956");
            source["payment_method"].Value<string>().ShouldBe("ach");
            source["billing_address"]["city"].Value<string>().ShouldBe("London");
            source["phone"]["country_code"].Value<string>().ShouldBe("44");
            source["allow_update"].Value<bool>().ShouldBeFalse();
            source["stored"].ShouldBeNull();
            source["store_for_future_use"].ShouldBeNull();
            JToken.DeepEquals(source["account_holder"], JObject.Parse(
                    @"{""type"":""corporate"",""company_name"":""Acme Ltd"",""account_name_inquiry"":true}"))
                .ShouldBeTrue(source["account_holder"].ToString());
        }

#pragma warning disable CS0618
        [Fact]
        public void ShouldStillSendTheDeprecatedRequestMembers()
        {
            var holder = new IndividualAccountHolder
            {
                FirstName = "John",
                LastName = "Smith",
                AccountNameInquiryDetails = new RequestHolders.IndividualAccountHolder.AccountNameInquiryDetails
                    .AccountNameInquiryDetails
                    {
                        FirstName = RequestHolders.IndividualAccountHolder.AccountNameInquiryDetails.FirstNameType.FullMatch
                    }
            };
            var idSource = new RequestIdSource { Id = "src_wmlfc3zyhqzehihu7giusaaawu", Stored = true, StoreForFutureUse = false };
            var tokenSource = new RequestTokenSource { Token = "tok_ubfj2q76miwundwlk72vxt2i7q", Stored = true };

            Serializer.Serialize(holder).ShouldContain("\"account_name_inquiry_details\":{\"first_name\":\"full_match\"}");
            var idJson = Serializer.Serialize(idSource);
            idJson.ShouldContain("\"stored\":true");
            idJson.ShouldContain("\"store_for_future_use\":false");
            Serializer.Serialize(tokenSource).ShouldContain("\"stored\":true");
        }
#pragma warning restore CS0618

        // ------------------------------------------------------------------------
        // PaymentRequestTokenSource, PaymentRequestNetworkTokenSource, PaymentRequestCustomerSource
        // These keep Checkout.Common.AccountHolder; the API reads the same account_holder fields.
        // ------------------------------------------------------------------------

        [Fact]
        public void ShouldSendEveryCustomerSourceProperty()
        {
            var source = new RequestCustomerSource
            {
                Id = "cus_y3oqhf46pyzuxjocn2giaqnb44",
                BillingAddress = new Address { City = "London", Country = CountryCode.GB },
                Phone = new Phone { CountryCode = "44", Number = "2071234567" },
                AccountHolder = new AccountHolder
                {
                    Type = AccountHolderType.Individual, FirstName = "John", LastName = "Smith", AccountNameInquiry = true
                },
                AllowUpdate = true
            };

            var json = JObject.Parse(Serializer.Serialize(source));
            var deserialized = (RequestCustomerSource)Serializer.Deserialize(json.ToString(), typeof(RequestCustomerSource));

            json["type"].Value<string>().ShouldBe("customer");
            json["id"].Value<string>().ShouldBe("cus_y3oqhf46pyzuxjocn2giaqnb44");
            json["billing_address"]["city"].Value<string>().ShouldBe("London");
            json["phone"]["number"].Value<string>().ShouldBe("2071234567");
            json["account_holder"]["account_name_inquiry"].Value<bool>().ShouldBeTrue();
            json["allow_update"].Value<bool>().ShouldBeTrue();
            deserialized.Id.ShouldBe(source.Id);
            deserialized.BillingAddress.City.ShouldBe("London");
            deserialized.Phone.Number.ShouldBe("2071234567");
            deserialized.AccountHolder.FirstName.ShouldBe("John");
            deserialized.AccountHolder.AccountNameInquiry.ShouldBeTrue();
            deserialized.AllowUpdate.ShouldBe(true);
        }

        [Fact]
        public void ShouldSendEveryNetworkTokenSourceProperty()
        {
            var source = new RequestNetworkTokenSource
            {
                Token = "4543474002249996",
                ExpiryMonth = 6,
                ExpiryYear = 2030,
                TokenType = NetworkTokenType.SamsungPay,
                Cryptogram = "hv8mUFzPzRZoCAAAAAEQBDMAAAA=",
                Eci = "05",
                Stored = true,
                StoreForFutureUse = false,
                Name = "John Smith",
                Cvv = "956",
                BillingAddress = new Address { City = "London" },
                Phone = new Phone { Number = "2071234567" },
                AccountHolder = new AccountHolder
                {
                    Type = AccountHolderType.Corporate, CompanyName = "Acme Ltd", AccountNameInquiry = true
                }
            };

            var json = JObject.Parse(Serializer.Serialize(source));
            var deserialized = (RequestNetworkTokenSource)Serializer.Deserialize(json.ToString(),
                typeof(RequestNetworkTokenSource));

            json["type"].Value<string>().ShouldBe("network_token");
            json["token_type"].Value<string>().ShouldBe("samsungpay");
            json["cryptogram"].Value<string>().ShouldBe("hv8mUFzPzRZoCAAAAAEQBDMAAAA=");
            json["eci"].Value<string>().ShouldBe("05");
            json["account_holder"]["company_name"].Value<string>().ShouldBe("Acme Ltd");
            json["account_holder"]["account_name_inquiry"].Value<bool>().ShouldBeTrue();
            deserialized.Token.ShouldBe(source.Token);
            deserialized.ExpiryMonth.ShouldBe(6);
            deserialized.ExpiryYear.ShouldBe(2030);
            deserialized.TokenType.ShouldBe(NetworkTokenType.SamsungPay);
            deserialized.Cryptogram.ShouldBe(source.Cryptogram);
            deserialized.Eci.ShouldBe("05");
            deserialized.Stored.ShouldBe(true);
            deserialized.StoreForFutureUse.ShouldBe(false);
            deserialized.Name.ShouldBe("John Smith");
            deserialized.Cvv.ShouldBe("956");
            deserialized.BillingAddress.City.ShouldBe("London");
            deserialized.Phone.Number.ShouldBe("2071234567");
            deserialized.AccountHolder.Type.ShouldBe(AccountHolderType.Corporate);
        }

        [Fact]
        public void ShouldSendEveryTokenSourceProperty()
        {
            var source = new RequestTokenSource
            {
                Token = "tok_ubfj2q76miwundwlk72vxt2i7q",
                BillingAddress = new Address { City = "London" },
                Phone = new Phone { Number = "2071234567" },
                StoreForFutureUse = true,
                AccountHolder = new AccountHolder
                {
                    Type = AccountHolderType.Individual, FirstName = "John", LastName = "Smith", AccountNameInquiry = true
                }
            };

            var json = JObject.Parse(Serializer.Serialize(source));
            var deserialized = (RequestTokenSource)Serializer.Deserialize(json.ToString(), typeof(RequestTokenSource));

            json["type"].Value<string>().ShouldBe("token");
            json["token"].Value<string>().ShouldBe("tok_ubfj2q76miwundwlk72vxt2i7q");
            json["store_for_future_use"].Value<bool>().ShouldBeTrue();
            json["account_holder"]["account_name_inquiry"].Value<bool>().ShouldBeTrue();
            deserialized.Token.ShouldBe(source.Token);
            deserialized.BillingAddress.City.ShouldBe("London");
            deserialized.Phone.Number.ShouldBe("2071234567");
            deserialized.StoreForFutureUse.ShouldBe(true);
            deserialized.AccountHolder.LastName.ShouldBe("Smith");
        }

        // ------------------------------------------------------------------------
        // 01/02/03_ResponseSources_AccountHolder in PaymentResponseCardSource
        // The account_holder of a card source in a POST /payments 201 response, including the Account
        // Name Inquiry result.
        // ------------------------------------------------------------------------

        private static HppCardSource DeserializeCreatedCardSource(string accountHolderJson)
        {
            var json = @"{""id"":""pay_mbabizu24mvu3mela5njyhpit4"",""source"":{""type"":""card"",""expiry_month"":6," +
                       @"""expiry_year"":2030,""last4"":""9996"",""fingerprint"":""F639CAB2745BEE4140BF86DF6B6D6"",""bin"":""454347""," +
                       @"""account_holder"":" + accountHolderJson + "}}";
            var response = (RequestAPaymentOrPayoutResponseCreated)Serializer
                .Deserialize(json, typeof(RequestAPaymentOrPayoutResponseCreated));
            return response.Source.ShouldBeOfType<HppCardSource>();
        }

        [Fact]
        public void ShouldDeserializeTheIndividualAccountHolderWithTheAccountNameInquiryResult()
        {
            var source = DeserializeCreatedCardSource(
                @"{""type"":""individual"",""first_name"":""John"",""middle_name"":""Paul"",""last_name"":""Smith""," +
                @"""account_name_inquiry"":""partial_match"",""account_name_inquiry_details"":{""first_name"":""full_match""," +
                @"""middle_name"":""no_match"",""last_name"":""partial_match""}}");

            var holder = source.AccountHolder.ShouldBeOfType<ResponseHolders.IndividualAccountHolderResponse>();
            holder.Type.ShouldBe(RequestHolders.AccountHolderType.Individual);
            holder.FirstName.ShouldBe("John");
            holder.MiddleName.ShouldBe("Paul");
            holder.LastName.ShouldBe("Smith");
            holder.AccountNameInquiry.ShouldBe(AccountNameInquiryType.PartialMatch);
            holder.AccountNameInquiryDetails.FirstName.ShouldBe(NameCheckType.FullMatch);
            holder.AccountNameInquiryDetails.MiddleName.ShouldBe(NameCheckType.NoMatch);
            holder.AccountNameInquiryDetails.LastName.ShouldBe(NameCheckType.PartialMatch);
        }

        [Theory]
        [InlineData("corporate", "full_match", AccountNameInquiryType.FullMatch)]
        [InlineData("government", "not_supported", AccountNameInquiryType.NotSupported)]
        public void ShouldDeserializeCorporateAndGovernmentAccountHolders(string type, string result,
            AccountNameInquiryType expected)
        {
            var source = DeserializeCreatedCardSource(
                @"{""type"":""" + type + @""",""company_name"":""Acme Ltd"",""account_name_inquiry"":""" + result + @"""}");

            if (type == "corporate")
            {
                var holder = source.AccountHolder.ShouldBeOfType<ResponseHolders.CorporateAccountHolderResponse>();
                holder.Type.ShouldBe(RequestHolders.AccountHolderType.Corporate);
                holder.CompanyName.ShouldBe("Acme Ltd");
                holder.AccountNameInquiry.ShouldBe(expected);
            }
            else
            {
                var holder = source.AccountHolder.ShouldBeOfType<ResponseHolders.GovernmentAccountHolderResponse>();
                holder.Type.ShouldBe(RequestHolders.AccountHolderType.Government);
                holder.CompanyName.ShouldBe("Acme Ltd");
                holder.AccountNameInquiry.ShouldBe(expected);
            }
        }

        [Theory]
        [InlineData(@"{""type"":""sole_trader"",""first_name"":""John"",""last_name"":""Smith"",""account_name_inquiry"":""not_performed""}")]
        [InlineData(@"{""first_name"":""John"",""last_name"":""Smith"",""account_name_inquiry"":""not_performed""}")]
        public void ShouldReadAnAccountHolderWithAnUnknownOrMissingTypeAsIndividual(string accountHolderJson)
        {
            var source = DeserializeCreatedCardSource(accountHolderJson);

            var holder = source.AccountHolder.ShouldBeOfType<ResponseHolders.IndividualAccountHolderResponse>();
            holder.Type.ShouldBeNull();
            holder.FirstName.ShouldBe("John");
            holder.LastName.ShouldBe("Smith");
            holder.AccountNameInquiry.ShouldBe(AccountNameInquiryType.NotPerformed);
        }

        [Fact]
        public void ShouldReadAConcreteAccountHolderResponseAsItself()
        {
            const string json = @"{""type"":""corporate"",""first_name"":""John"",""account_name_inquiry"":""full_match""}";

            var holder = Serializer.Deserialize(json, typeof(ResponseHolders.IndividualAccountHolderResponse));

            var individual = holder.ShouldBeOfType<ResponseHolders.IndividualAccountHolderResponse>();
            individual.FirstName.ShouldBe("John");
            individual.AccountNameInquiry.ShouldBe(AccountNameInquiryType.FullMatch);
        }

#pragma warning disable CS0618
        [Fact]
        public void ShouldRoundTripEveryPropertyOfTheResponseCardSource()
        {
            var original = new HppCardSource
            {
                ExpiryMonth = 6,
                ExpiryYear = 2030,
                Last4 = "9996",
                Fingerprint = "F639CAB2745BEE4140BF86DF6B6D6",
                Bin = "45434720",
                Id = "src_wmlfc3zyhqzehihu7giusaaawu",
                BillingAddress = new HppCard.BillingAddress.BillingAddress
                {
                    AddressLine1 = "123 High St.", AddressLine2 = "Flat 456", City = "London", State = "GB",
                    Zip = "SW1A 1AA", Country = CountryCode.GB
                },
                Phone = new HppCard.Phone.Phone { CountryCode = "+1", Number = "415 555 2671" },
                Name = "John Smith",
                Scheme = "VISA",
                SchemeLocal = "cartes_bancaires",
                LocalSchemes = new[] { "cartes_bancaires", "visa" },
                CardType = HppCard.CardType.DEFERREDDEBIT,
                CardCategory = HppCard.CardCategoryType.COMMERCIAL,
                CardWalletType = CardWalletType.Samsungpay,
                Issuer = "STATE BANK OF MAURITIUS",
                IssuerCountry = "MU",
                ProductId = "F",
                ProductType = "CLASSIC",
                AvsCheck = "S",
                CvvCheck = "Y",
                PaymentAccountReference = "EUNIX9AX7THOOJIEJ2AP6OOFAHGH4",
                EncryptedCardNumber = "eyJ0eXAiOiJKV1QiLCJhbGciOiJSUz...",
                AccountUpdateStatus = HppCard.AccountUpdateStatusType.CardExpiryUpdated,
                AccountUpdateFailureCode = "VAU009",
                AccountHolder = new ResponseHolders.GovernmentAccountHolderResponse
                {
                    CompanyName = "HM Treasury", AccountNameInquiry = AccountNameInquiryType.NoMatch
                },
                CardEligibility = new HppCard.CardEligibility.CardEligibility
                {
                    DomesticNonMoneyTransfer = CardEligibilityType.Standard,
                    CrossBorderNonMoneyTransfer = CardEligibilityType.FastFunds,
                    DomesticGambling = CardEligibilityType.NotSupported,
                    CrossBorderGambling = CardEligibilityType.Unknown,
                    DomesticMoneyTransfer = CardEligibilityType.FastFunds,
                    CrossBorderMoneyTransfer = CardEligibilityType.Standard
                }
            };

            var json = Serializer.Serialize(original);
            var wire = JObject.Parse(json);
            var back = (HppCardSource)Serializer.Deserialize(json, typeof(HppCardSource));

            wire["type"].Value<string>().ShouldBe("card");
            wire["expiry_month"].Value<int>().ShouldBe(6);
            wire["last4"].Value<string>().ShouldBe("9996");
            wire["billing_address"]["address_line1"].Value<string>().ShouldBe("123 High St.");
            wire["phone"]["country_code"].Value<string>().ShouldBe("+1");
            wire["scheme_local"].Value<string>().ShouldBe("cartes_bancaires");
            wire["local_schemes"][1].Value<string>().ShouldBe("visa");
            wire["card_type"].Value<string>().ShouldBe("DEFERRED DEBIT");
            wire["card_category"].Value<string>().ShouldBe("COMMERCIAL");
            wire["card_wallet_type"].Value<string>().ShouldBe("samsungpay");
            wire["issuer_country"].Value<string>().ShouldBe("MU");
            wire["payment_account_reference"].Value<string>().ShouldBe("EUNIX9AX7THOOJIEJ2AP6OOFAHGH4");
            wire["encrypted_card_number"].Value<string>().ShouldBe("eyJ0eXAiOiJKV1QiLCJhbGciOiJSUz...");
            wire["account_update_status"].Value<string>().ShouldBe("card_expiry_updated");
            wire["account_update_failure_code"].Value<string>().ShouldBe("VAU009");
            wire["account_holder"]["type"].Value<string>().ShouldBe("government");
            wire["account_holder"]["account_name_inquiry"].Value<string>().ShouldBe("no_match");
            wire["card_eligibility"]["cross_border_gambling"].Value<string>().ShouldBe("unknown");

            back.Type.ShouldBe(original.Type);
            back.ExpiryMonth.ShouldBe(original.ExpiryMonth);
            back.ExpiryYear.ShouldBe(original.ExpiryYear);
            back.Last4.ShouldBe(original.Last4);
            back.Fingerprint.ShouldBe(original.Fingerprint);
            back.Bin.ShouldBe(original.Bin);
            back.Id.ShouldBe(original.Id);
            back.BillingAddress.AddressLine1.ShouldBe("123 High St.");
            back.BillingAddress.AddressLine2.ShouldBe("Flat 456");
            back.BillingAddress.City.ShouldBe("London");
            back.BillingAddress.State.ShouldBe("GB");
            back.BillingAddress.Zip.ShouldBe("SW1A 1AA");
            back.BillingAddress.Country.ShouldBe(CountryCode.GB);
            back.Phone.CountryCode.ShouldBe("+1");
            back.Phone.Number.ShouldBe("415 555 2671");
            back.Name.ShouldBe(original.Name);
            back.Scheme.ShouldBe(original.Scheme);
            back.SchemeLocal.ShouldBe(original.SchemeLocal);
            back.LocalSchemes.ShouldBe(original.LocalSchemes);
            back.CardType.ShouldBe(original.CardType);
            back.CardCategory.ShouldBe(original.CardCategory);
            back.CardWalletType.ShouldBe(original.CardWalletType);
            back.Issuer.ShouldBe(original.Issuer);
            back.IssuerCountry.ShouldBe(original.IssuerCountry);
            back.ProductId.ShouldBe(original.ProductId);
            back.ProductType.ShouldBe(original.ProductType);
            back.AvsCheck.ShouldBe(original.AvsCheck);
            back.CvvCheck.ShouldBe(original.CvvCheck);
            back.PaymentAccountReference.ShouldBe(original.PaymentAccountReference);
            back.EncryptedCardNumber.ShouldBe(original.EncryptedCardNumber);
            back.AccountUpdateStatus.ShouldBe(original.AccountUpdateStatus);
            back.AccountUpdateFailureCode.ShouldBe(original.AccountUpdateFailureCode);
            var holder = back.AccountHolder.ShouldBeOfType<ResponseHolders.GovernmentAccountHolderResponse>();
            holder.Type.ShouldBe(RequestHolders.AccountHolderType.Government);
            holder.CompanyName.ShouldBe("HM Treasury");
            holder.AccountNameInquiry.ShouldBe(AccountNameInquiryType.NoMatch);
            back.CardEligibility.DomesticNonMoneyTransfer.ShouldBe(CardEligibilityType.Standard);
            back.CardEligibility.CrossBorderNonMoneyTransfer.ShouldBe(CardEligibilityType.FastFunds);
            back.CardEligibility.DomesticGambling.ShouldBe(CardEligibilityType.NotSupported);
            back.CardEligibility.CrossBorderGambling.ShouldBe(CardEligibilityType.Unknown);
            back.CardEligibility.DomesticMoneyTransfer.ShouldBe(CardEligibilityType.FastFunds);
            back.CardEligibility.CrossBorderMoneyTransfer.ShouldBe(CardEligibilityType.Standard);
        }
#pragma warning restore CS0618

        [Fact]
        public void ShouldDeserializeANullAccountHolder()
        {
            DeserializeCreatedCardSource("null").AccountHolder.ShouldBeNull();
        }

        [Fact]
        public void ShouldDeserializeTheCardEligibilityAndSamsungPayWallet()
        {
            const string json = @"{""id"":""pay_mbabizu24mvu3mela5njyhpit4"",""source"":{""type"":""card"",
                ""card_wallet_type"":""samsungpay"",
                ""card_eligibility"":{""domestic_non_money_transfer"":""not_supported"",
                ""cross_border_non_money_transfer"":""standard"",""domestic_gambling"":""fast_funds"",
                ""cross_border_gambling"":""unknown"",""domestic_money_transfer"":""not_supported"",
                ""cross_border_money_transfer"":""not_supported""}}}";

            var response = (RequestAPaymentOrPayoutResponseCreated)Serializer
                .Deserialize(json, typeof(RequestAPaymentOrPayoutResponseCreated));

            var source = response.Source.ShouldBeOfType<HppCardSource>();
            source.CardWalletType.ShouldBe(CardWalletType.Samsungpay);
            source.CardEligibility.DomesticNonMoneyTransfer.ShouldBe(CardEligibilityType.NotSupported);
            source.CardEligibility.CrossBorderNonMoneyTransfer.ShouldBe(CardEligibilityType.Standard);
            source.CardEligibility.DomesticGambling.ShouldBe(CardEligibilityType.FastFunds);
            source.CardEligibility.CrossBorderGambling.ShouldBe(CardEligibilityType.Unknown);
            source.CardEligibility.DomesticMoneyTransfer.ShouldBe(CardEligibilityType.NotSupported);
            source.CardEligibility.CrossBorderMoneyTransfer.ShouldBe(CardEligibilityType.NotSupported);
        }

        [Fact]
        public void ShouldDeserializeTheAccountNameInquiryResultOnThePaymentResponse()
        {
            const string json = @"{""id"":""pay_mbabizu24mvu3mela5njyhpit4"",""source"":{""type"":""card"",
                ""account_holder"":{""type"":""individual"",""first_name"":""John"",""last_name"":""Smith"",
                ""account_name_inquiry"":""full_match"",""account_name_inquiry_details"":{""first_name"":""full_match"",
                ""last_name"":""no_match""}}}}";

            var response = (PaymentResponse)Serializer.Deserialize(json, typeof(PaymentResponse));

            var source = response.Source.ShouldBeOfType<CardResponseSource>();
            source.AccountHolder.AccountNameInquiry.ShouldBe(AccountNameInquiryType.FullMatch);
            source.AccountHolder.AccountNameInquiryDetails.FirstName.ShouldBe(NameCheckType.FullMatch);
            source.AccountHolder.AccountNameInquiryDetails.LastName.ShouldBe(NameCheckType.NoMatch);
        }
    }
}
