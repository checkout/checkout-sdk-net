using Checkout.Common;
using Checkout.Payments.Response.Destination;
using Checkout.Payments.Response.Source;
using Checkout.Payments.Sender;
using Checkout.Payments.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using Product = Checkout.Common.Product;

namespace Checkout.Payments.Response
{
    public class GetPaymentResponse : Resource
    {
        /// <summary>
        /// Payment unique identifier.
        /// [Required]
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// The date/time the payment was requested.
        /// [Required]
        /// </summary>
        public DateTime? RequestedOn { get; set; }

        /// <summary>
        /// The date/time the payment was processed. Not part of the API specification.
        /// [Optional]
        /// </summary>
        public string ProcessedOn { get; set; }

        /// <summary>
        /// The source of the payment.
        /// [Optional]
        /// </summary>
        [JsonConverter(typeof(PaymentResponseSourceTypeConverter))]
        public IResponseSource Source { get; set; }

        /// <summary>
        /// The destination of the payment.
        /// [Optional]
        /// </summary>
        [JsonConverter(typeof(PaymentResponseDestinationTypeConverter))]
        public IPaymentResponseDestination Destination { get; set; }

        /// <summary>
        /// The original payment amount.
        /// [Required]
        /// </summary>
        public long? Amount { get; set; }

        /// <summary>
        /// The full amount from the original authorization, if a partial authorization was requested.
        /// [Optional]
        /// </summary>
        public long? AmountRequested { get; set; }

        /// <summary>
        /// Information about the sender of the payment's funds.
        /// [Optional]
        /// </summary>
        [JsonConverter(typeof(PaymentResponseSenderTypeConverter))]
        public ISender Sender { get; set; }

        /// <summary>
        /// The three-letter ISO currency code of the payment.
        /// [Required]
        /// min 3 characters
        /// max 3 characters
        /// </summary>
        public Currency? Currency { get; set; }

        /// <summary>
        /// This must be specified for card payments where the cardholder is not present
        /// (for example, recurring or mail order / telephone order).
        /// [Optional]
        /// </summary>
        public PaymentType? PaymentType { get; set; }

        /// <summary>
        /// The details of a recurring subscription or installment.
        /// [Optional]
        /// </summary>
        public PaymentPlan PaymentPlan { get; set; }

        /// <summary>
        /// Your reference for the payment.
        /// [Optional]
        /// </summary>
        public string Reference { get; set; }

        /// <summary>
        /// A description of the payment.
        /// [Optional]
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Whether the payment was successful.
        /// [Required]
        /// </summary>
        public bool? Approved { get; set; }

        /// <summary>
        /// The timestamp (ISO 8601 code) for when the authorization's validity period expires.
        /// [Optional]
        /// </summary>
        public DateTime? ExpiresOn { get; set; }

        /// <summary>
        /// The status of the payment.
        /// [Required]
        /// </summary>
        public PaymentStatus? Status { get; set; }

        /// <summary>
        /// The payment balances.
        /// [Optional]
        /// </summary>
        public PaymentResponseBalances Balances { get; set; }

        /// <summary>
        /// Provides information relating to the processing of 3D Secure payments.
        /// [Optional]
        /// </summary>
        [JsonProperty(PropertyName = "3ds")]
        public ThreeDsData ThreeDs { get; set; }

        /// <summary>
        /// Returns the payments risk assessment results.
        /// [Optional]
        /// </summary>
        public RiskAssessment Risk { get; set; }

        /// <summary>
        /// The customer to which this payment is linked.
        /// [Optional]
        /// </summary>
        public CustomerResponse Customer { get; set; }

        /// <summary>
        /// An optional description that is displayed on the customer's statement identifying a purchase.
        /// [Optional]
        /// </summary>
        public BillingDescriptor BillingDescriptor { get; set; }

        /// <summary>
        /// The payment shipping details.
        /// [Optional]
        /// </summary>
        public ShippingDetails Shipping { get; set; }

        /// <summary>
        /// The IP address used to make the payment. Used by Checkout.com's risk engine to check the
        /// customer's IP address. Only accepts IPv4 and IPv6 addresses.
        /// [Optional]
        /// </summary>
        public string PaymentIp { get; set; }

        /// <summary>
        /// Former marketplace object. Not part of the API specification; use AmountAllocations.
        /// [Optional]
        /// </summary>
        [Obsolete("Not part of the API specification. Use AmountAllocations instead. This property will be removed in the next major version.", false)]
        public MarketplaceData Marketplace { get; set; }

        /// <summary>
        /// The sub-entities that the payment is being processed on behalf of.
        /// [Optional]
        /// </summary>
        public IList<AmountAllocations> AmountAllocations { get; set; }

        /// <summary>
        /// Information about the recipient of the payment's funds. Relevant for Account Funding Transactions
        /// and VISA or Mastercard domestic UK transactions processed by financial institutions.
        /// [Optional]
        /// </summary>
        public PaymentRecipient Recipient { get; set; }

        /// <summary>
        /// Returns information related to the processing of the payment.
        /// [Optional]
        /// </summary>
        public ProcessingData Processing { get; set; }

        /// <summary>
        /// The order's line items.
        /// [Optional]
        /// </summary>
        public IList<Product> Items { get; set; }

        /// <summary>
        /// A set of key-value pairs that you can attach to a payment. It can be useful for storing
        /// additional information in a structured format.
        /// [Optional]
        /// </summary>
        public IDictionary<string, object> Metadata { get; set; }

        /// <summary>
        /// The final Electronic Commerce Indicator (ECI) security level used to authorize the payment.
        /// Applicable for 3D Secure and network token payments.
        /// [Optional]
        /// </summary>
        public string Eci { get; set; }

        /// <summary>
        /// The scheme transaction identifier.
        /// [Optional]
        /// </summary>
        public string SchemeId { get; set; }

        /// <summary>
        /// A summary of the payment's actions, returned when a session ID is used to get the payment details.
        /// [Optional]
        /// </summary>
        public IList<PaymentActionSummary> Actions { get; set; }

        /// <summary>
        /// Configuration relating to asynchronous retries.
        /// [Optional]
        /// </summary>
        public PaymentRetryResponse Retry { get; set; }

        /// <summary>
        /// The type of PAN processed for the payment. Not part of the API specification.
        /// [Optional]
        /// </summary>
        public PanProcessedType? PanTypeProcessed { get; set; }

        /// <summary>
        /// The flag indicating if Checkout Network Token was available for the payment.
        /// [Optional]
        /// </summary>
        public bool? CkoNetworkTokenAvailable { get; set; }

        /// <summary>
        /// Details about the payment instruction.
        /// [Optional]
        /// </summary>
        public PaymentInstruction Instruction { get; set; }
    }
}