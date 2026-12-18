using Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder;
using AccountNameInquiryType = Checkout.Common.AccountNameInquiryType;

namespace Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolderResponse
{
    /// <summary>
    /// Information about the government account holder of the card, returned in a payment response.
    /// </summary>
    public class GovernmentAccountHolderResponse : AbstractAccountHolderResponse
    {
        /// <summary>
        /// Initializes a new instance of the GovernmentAccountHolderResponse class.
        /// </summary>
        public GovernmentAccountHolderResponse() : base(AccountHolderType.Government)
        {
        }

        /// <summary>
        /// The card account holder's company name.
        /// A valid and legal name must be populated in this field. The populated value cannot be only one character or
        /// all non-alphabet.
        /// [Required]
        /// max 35 characters
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// The Account Name Inquiry check result.
        /// [Required]
        /// </summary>
        public AccountNameInquiryType? AccountNameInquiry { get; set; }
    }
}
