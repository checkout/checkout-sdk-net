using System;
using Checkout.Common;
using Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder;

namespace Checkout.Payments.Request.Source
{
    /// <summary>
    /// An existing payment source, referenced by its identifier.
    /// </summary>
    public class RequestIdSource : AbstractRequestSource
    {
        /// <summary>
        /// Initializes a new instance of the RequestIdSource class.
        /// </summary>
        public RequestIdSource() : base(PaymentSourceType.Id)
        {
        }

        /// <summary>
        /// The payment source identifier (for example, a card source identifier).
        /// [Required]
        /// ^(src)_(\w{26})$
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// The card verification value (CVV) or code, if the source is a card. The expected format varies: for
        /// American Express cards, this should be a 4-digit code; for other cards, this should be a 3-digit code; for
        /// Checkout.com CVV tokens, this should be an ID value with the prefix tok_.
        /// [Optional]
        /// ^tok_(\w{26})$|^\d{3,4}$
        /// </summary>
        public string Cvv { get; set; }

        /// <summary>
        /// The payment method. Payment Method required for ACH payment.
        /// [Optional]
        /// </summary>
        public string PaymentMethod { get; set; }

        /// <summary>
        /// Not part of the ID source request in the API specification.
        /// [Optional]
        /// </summary>
        [Obsolete("Not part of the API specification for an ID source. No replacement: stop setting it. This " +
                  "property will be removed in the next major version.", false)]
        public bool? Stored { get; set; }

        /// <summary>
        /// Not part of the ID source request in the API specification.
        /// [Optional]
        /// </summary>
        [Obsolete("Not part of the API specification for an ID source. No replacement: stop setting it. This " +
                  "property will be removed in the next major version.", false)]
        public bool? StoreForFutureUse { get; set; }

        /// <summary>
        /// The cardholder's billing address.
        /// [Optional]
        /// </summary>
        public Address BillingAddress { get; set; }

        /// <summary>
        /// The cardholder's phone number.
        /// [Optional]
        /// </summary>
        public Phone Phone { get; set; }

        /// <summary>
        /// Specifies whether to use the Real-Time Account Updater to update the card information.
        /// [Optional]
        /// </summary>
        public bool? AllowUpdate { get; set; }

        /// <summary>
        /// Information about the account holder of the payment instrument.
        /// Use IndividualAccountHolder (first_name, last_name, middle_name), CorporateAccountHolder (company_name) or
        /// GovernmentAccountHolder (company_name). Set AccountNameInquiry to true to request an Account Name Inquiry
        /// (ANI) check with the scheme (Visa or MasterCard); the result is in the payment response.
        /// [Optional]
        /// </summary>
        public AbstractAccountHolder AccountHolder { get; set; }
    }
}