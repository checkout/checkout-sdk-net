using Checkout.Common;
using Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder;

namespace Checkout.Payments.Request.Source
{
    /// <summary>
    /// A card payment source: the full card details.
    /// </summary>
    public class RequestCardSource : AbstractRequestSource
    {
        /// <summary>
        /// Initializes a new instance of the RequestCardSource class.
        /// </summary>
        public RequestCardSource() : base(PaymentSourceType.Card)
        {
        }

        /// <summary>
        /// The card number (without separators).
        /// You can encrypt this field by using the Cko-Encryption-Key-Id and Cko-Encrypted-Properties headers.
        /// [Required]
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// The expiry month of the card.
        /// [Required]
        /// min 1
        /// max 12
        /// </summary>
        public int? ExpiryMonth { get; set; }

        /// <summary>
        /// 4-digit expiry year of the card.
        /// [Required]
        /// </summary>
        public int? ExpiryYear { get; set; }

        /// <summary>
        /// The name of the cardholder.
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
        /// The billing address of the cardholder.
        /// [Optional]
        /// </summary>
        public Address BillingAddress { get; set; }

        /// <summary>
        /// The phone number of the cardholder.
        /// [Optional]
        /// </summary>
        public Phone Phone { get; set; }

        /// <summary>
        /// Specifies whether to use the Real-Time Account Updater to update the card information.
        /// [Optional]
        /// </summary>
        public bool? AllowUpdate { get; set; }

        /// <summary>
        /// Information about the account holder of the card.
        /// Use IndividualAccountHolder (first_name, last_name, middle_name), CorporateAccountHolder (company_name) or
        /// GovernmentAccountHolder (company_name). Set AccountNameInquiry to true to request an Account Name Inquiry
        /// (ANI) check with the scheme (Visa or MasterCard); the result is in the payment response.
        /// [Optional]
        /// </summary>
        public AbstractAccountHolder AccountHolder { get; set; }
    }
}