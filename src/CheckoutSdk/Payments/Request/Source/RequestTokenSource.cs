using System;
using Checkout.Common;

namespace Checkout.Payments.Request.Source
{
    /// <summary>
    /// A Checkout.com token payment source.
    /// </summary>
    public class RequestTokenSource : AbstractRequestSource
    {
        /// <summary>
        /// Initializes a new instance of the RequestTokenSource class.
        /// </summary>
        public RequestTokenSource() : base(PaymentSourceType.Token)
        {
        }

        /// <summary>
        /// The Checkout.com token (for example, a card token).
        /// [Optional]
        /// ^(tok)_(\w{26})$
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// The customer's billing address. This will override the billing address specified during tokenization.
        /// [Optional]
        /// </summary>
        public Address BillingAddress { get; set; }

        /// <summary>
        /// The customer's phone number. This will override the phone number specified during tokenization.
        /// [Optional]
        /// </summary>
        public Phone Phone { get; set; }

        /// <summary>
        /// Not part of the token source request in the API specification.
        /// [Optional]
        /// </summary>
        [Obsolete("Not part of the API specification for a token source. No replacement: stop setting it. This " +
                  "property will be removed in the next major version.", false)]
        public bool? Stored { get; set; }

        /// <summary>
        /// This must be set to true if you intend to reuse the payment credentials in subsequent payments. Setting the
        /// field as false will mean that a payment instrument will not be included in the payment response.
        /// [Optional]
        /// </summary>
        public bool? StoreForFutureUse { get; set; }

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