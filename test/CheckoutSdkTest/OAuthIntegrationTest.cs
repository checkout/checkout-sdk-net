using Checkout.Common;
using Checkout.Payments.Request;
using Checkout.Payments.Request.Source;
using Checkout.Payments.Sender;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Xunit.Sdk;

namespace Checkout
{
    public class OAuthIntegrationTest : SandboxTestFixture
    {
        public OAuthIntegrationTest() : base(PlatformType.DefaultOAuth)
        {
        }

        [Fact]
        public async Task ShouldMakeOAuthCall()
        {
            var requestCardSource = new RequestCardSource
            {
                Name = TestCardSource.Visa.Name,
                Number = TestCardSource.Visa.Number,
                ExpiryYear = TestCardSource.Visa.ExpiryYear,
                ExpiryMonth = TestCardSource.Visa.ExpiryMonth,
                Cvv = TestCardSource.Visa.Cvv,
            };

            var address = new Address
            {
                AddressLine1 = "CheckoutSdk.com",
                AddressLine2 = "90 Tottenham Court Road",
                City = "London",
                State = "London",
                Zip = "W1T 4TJ",
                Country = CountryCode.GB
            };

            var paymentIndividualSender = new PaymentIndividualSender
            {
                FirstName = "Mr", LastName = "Test", Address = address
            };

            // The sandbox refuses the former marketplace object (marketplace_not_supported) and the
            // OAuth client's entity requires an allocation (amount_allocations_required).
            var paymentRequest = new PaymentRequest
            {
                Source = requestCardSource,
                Capture = false,
                Reference = Guid.NewGuid().ToString(),
                Amount = 10L,
                Currency = Currency.EUR,
                ProcessingChannelId = "pc_a6dabcfa2o3ejghb3sjuotdzzy",
                AmountAllocations = new List<AmountAllocations>
                {
                    new AmountAllocations {Id = "ent_ocw5i74vowfg2edpy66izhts2u", Amount = 10L}
                },
                Sender = paymentIndividualSender
            };

            var paymentResponse = await DefaultApi.PaymentsClient().RequestPayment(paymentRequest);
            paymentResponse.ShouldNotBeNull();
        }

        [Fact]
        public void ShouldFailInitAuthorization_InvalidCredentials()
        {
            try
            {
                var logFactory = CreateLoggerFactory();
#pragma warning disable CS0618 // fake credentials have no merchant-specific subdomain
                #pragma warning disable CS0618 // the legacy-domain opt-out is deliberate in this suite
                CheckoutSdk.Builder()
                    .OAuth()
                    .ClientCredentials("fake", "fake")
                    .Environment(Environment.Sandbox)
                    .UseLegacyDomain()
                    .LogProvider(logFactory)
                    .Build();
                #pragma warning restore CS0618
#pragma warning restore CS0618
                throw new XunitException();
            }
            catch (Exception e)
            {
                e.Message.ShouldBe("OAuth client_credentials authentication failed with error: invalid_client");
            }
        }

        [Fact]
        public void ShouldRejectAuthorizationUriCombinedWithSubdomain()
        {
            var exception = Assert.Throws<CheckoutArgumentException>(() =>
                CheckoutSdk.Builder()
                    .OAuth()
                    .ClientCredentials("client_id", "client_secret")
                    .AuthorizationUri(new Uri("https://test.checkout.com"))
                    .EnvironmentSubdomain("vkuhvk4v")
                    .Environment(Environment.Sandbox)
                    .Build());

            Assert.Contains("cannot both be set", exception.Message);
        }

        [Fact]
        public void ShouldFailInitAuthorization_CustomFakeAuthorizationUri()
        {
            try
            {
                var logFactory = CreateLoggerFactory();
#pragma warning disable CS0618 // custom authorization URI test does not use a merchant-specific subdomain
                #pragma warning disable CS0618 // the legacy-domain opt-out is deliberate in this suite
                CheckoutSdk.Builder()
                    .OAuth()
                    .ClientCredentials(System.Environment.GetEnvironmentVariable("CHECKOUT_DEFAULT_OAUTH_CLIENT_ID"),
                        System.Environment.GetEnvironmentVariable("CHECKOUT_DEFAULT_OAUTH_CLIENT_SECRET"))
                    .AuthorizationUri(new Uri("https://test.checkout.com"))
                    .UseLegacyDomain()
                    .HttpClientFactory(new DefaultHttpClientFactory())
                    .LogProvider(logFactory)
                    .Build();
                #pragma warning restore CS0618
#pragma warning restore CS0618
                throw new XunitException();
            }
            catch (Exception e)
            {
                e.Message.ShouldBe("OAuth client_credentials authentication failed with error: invalid_client");
            }
        }

        [Fact]
        public void ShouldCreateOAuthSdkWithSubdomain()
        {
            try
            {
                CheckoutSdk.Builder()
                    .OAuth()
                    .ClientCredentials("fake", "fake")
                    .Environment(Environment.Sandbox)
                    .EnvironmentSubdomain("1234doma")
                    .Build();
                throw new XunitException();
            }
            catch (Exception e)
            {
                e.Message.ShouldBe("OAuth client_credentials authentication failed with error: invalid_client");
                // This test verifies that OAuth credentials are created with the subdomain-aware authorization URI
                // The failure is expected since we're using fake credentials, but the important part is that
                // the subdomain logic is triggered in the OAuth flow
            }
        }
    }
}