using System;

namespace Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder.IndividualAccountHolder
{
    /// <summary>
    /// Information about the individual account holder of the card, sent in the account_holder of a payment request
    /// source.
    /// </summary>
    public class IndividualAccountHolder : AbstractAccountHolder
    {
        /// <summary>
        /// Initializes a new instance of the IndividualAccountHolder class.
        /// </summary>
        public IndividualAccountHolder() : base(AccountHolderType.Individual)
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
        /// The card account holder's last name.
        /// A valid and legal name must be populated in this field. The populated value cannot be only one character or
        /// all non-alphabet.
        /// [Required]
        /// max 35 characters
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Whether the ANI (account name inquiry) check should be performed with the scheme (Visa or MasterCard).
        /// The result is returned in the payment response, in source.account_holder.account_name_inquiry.
        /// [Optional]
        /// </summary>
        public bool? AccountNameInquiry { get; set; }

        /// <summary>
        /// The card account holder's middle name.
        /// Conditional: required when the card metadata issuer_country is ZA (South Africa).
        /// [Optional]
        /// max 35 characters
        /// </summary>
        public string MiddleName { get; set; }

        /// <summary>
        /// Not part of the payment request: the API ignores it. The details of the Account Name Inquiry check are
        /// returned in the payment response.
        /// [Optional]
        /// </summary>
        [Obsolete("Not part of the API specification for the request, the API ignores it. Read the result from the " +
                  "payment response account holder AccountNameInquiryDetails instead. This property will be removed in " +
                  "the next major version.", false)]
        public AccountNameInquiryDetails.AccountNameInquiryDetails AccountNameInquiryDetails { get; set; }
    }
}
