using Checkout.Common;

namespace Checkout.Payments.Request.Source
{
    /// <summary>
    /// A customer payment source: the customer's default payment instrument.
    /// </summary>
    public class RequestCustomerSource : AbstractRequestSource
    {
        /// <summary>
        /// Initializes a new instance of the RequestCustomerSource class.
        /// </summary>
        public RequestCustomerSource() : base(PaymentSourceType.Customer)
        {
        }

        /// <summary>
        /// The customer's identifier.
        /// [Required]
        /// ^(cus)_(\w{26})$
        /// </summary>
        public string Id { get; set; }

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
        /// Information about the account holder of the customer's default payment instrument.
        /// The API reads type, and first_name, last_name and middle_name for an individual, or company_name for a
        /// corporate or government account holder. Set AccountNameInquiry to true to request an Account Name Inquiry
        /// (ANI) check with the scheme (Visa or MasterCard); the result is in the payment response. The other members
        /// of AccountHolder are not part of this request.
        /// [Optional]
        /// </summary>
        public AccountHolder AccountHolder { get; set; }

        /// <summary>
        /// Specifies whether to use the Real-Time Account Updater to update the card information.
        /// [Optional]
        /// </summary>
        public bool? AllowUpdate { get; set; }
    }
}