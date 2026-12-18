using Checkout.Common;

namespace Checkout.Payments.Request.Source
{
    /// <summary>
    /// A network token payment source.
    /// </summary>
    public class RequestNetworkTokenSource : AbstractRequestSource
    {
        /// <summary>
        /// Initializes a new instance of the RequestNetworkTokenSource class.
        /// </summary>
        public RequestNetworkTokenSource() : base(PaymentSourceType.NetworkToken)
        {
        }

        /// <summary>
        /// The network token PAN.
        /// [Required]
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// The expiry month of the token.
        /// [Required]
        /// max 2 characters
        /// min 1 characters
        /// min 1
        /// </summary>
        public int? ExpiryMonth { get; set; }

        /// <summary>
        /// The expiry year of the token.
        /// [Required]
        /// max 4 characters
        /// min 4 characters
        /// </summary>
        public int? ExpiryYear { get; set; }

        /// <summary>
        /// The type of token.
        /// [Required]
        /// </summary>
        public NetworkTokenType? TokenType { get; set; }

        /// <summary>
        /// The Base64 encoded cryptographic identifier (TAVV) used by card schemes to validate the token verification
        /// result. Optional if previous_payment_id is specified and 3ds.enabled is false.
        /// [Required]
        /// max 100 characters
        /// </summary>
        public string Cryptogram { get; set; }

        /// <summary>
        /// The Electronic Commerce Indicator (ECI) security level associated with the token. Optional if
        /// previous_payment_id is specified and 3ds.enabled is false.
        /// [Required]
        /// max 2 characters
        /// </summary>
        public string Eci { get; set; }

        /// <summary>
        /// Indicates whether this card is being submitted from your own stored card-on-file system, rather than being
        /// entered by the customer at the time of payment. Set to true when you provide card details that you already
        /// have on file for the customer.
        /// [Optional]
        /// </summary>
        public bool? Stored { get; set; }

        /// <summary>
        /// This must be set to true if you intend to reuse the payment credentials in subsequent payments. Setting the
        /// field as false will mean that a payment instrument will not be included in the payment response.
        /// [Optional]
        /// </summary>
        public bool? StoreForFutureUse { get; set; }

        /// <summary>
        /// The customer's name.
        /// [Optional]
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The card verification value/code. 3 digits, except for American Express (4 digits).
        /// [Optional]
        /// max 4 characters
        /// min 3 characters
        /// </summary>
        public string Cvv { get; set; }

        /// <summary>
        /// The customer's billing address.
        /// [Optional]
        /// </summary>
        public Address BillingAddress { get; set; }

        /// <summary>
        /// The customer's phone number.
        /// [Optional]
        /// </summary>
        public Phone Phone { get; set; }

        /// <summary>
        /// Information about the account holder of the card.
        /// The API reads type, and first_name, last_name and middle_name for an individual, or company_name for a
        /// corporate or government account holder. Set AccountNameInquiry to true to request an Account Name Inquiry
        /// (ANI) check with the scheme (Visa or MasterCard); the result is in the payment response. The other members
        /// of AccountHolder are not part of this request.
        /// [Optional]
        /// </summary>
        public AccountHolder AccountHolder { get; set; }
    }
}