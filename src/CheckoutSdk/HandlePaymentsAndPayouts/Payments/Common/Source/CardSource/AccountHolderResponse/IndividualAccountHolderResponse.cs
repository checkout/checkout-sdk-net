using Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder;
using AccountNameInquiryDetails = Checkout.Common.AccountNameInquiryDetails;
using AccountNameInquiryType = Checkout.Common.AccountNameInquiryType;

namespace Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolderResponse
{
    /// <summary>
    /// Information about the individual account holder of the card, returned in a payment response.
    /// </summary>
    public class IndividualAccountHolderResponse : AbstractAccountHolderResponse
    {
        /// <summary>
        /// Initializes a new instance of the IndividualAccountHolderResponse class.
        /// </summary>
        public IndividualAccountHolderResponse() : base(AccountHolderType.Individual)
        {
        }

        /// <summary>
        /// The card account holder's first name.
        /// A valid and legal name must be populated in this field. The populated value cannot be only one character or
        /// all non-alphabet.
        /// [Required]
        /// max 35 characters
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// The card account holder's middle name.
        /// Conditional: required when the card metadata issuer_country is ZA (South Africa).
        /// [Optional]
        /// max 35 characters
        /// </summary>
        public string MiddleName { get; set; }

        /// <summary>
        /// The card account holder's last name.
        /// A valid and legal name must be populated in this field. The populated value cannot be only one character or
        /// all non-alphabet.
        /// [Required]
        /// max 35 characters
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// The result of the Account Name Inquiry check.
        /// [Required]
        /// </summary>
        public AccountNameInquiryType? AccountNameInquiry { get; set; }

        /// <summary>
        /// Details of the Account Name Inquiry check.
        /// [Optional]
        /// </summary>
        public AccountNameInquiryDetails AccountNameInquiryDetails { get; set; }
    }
}
