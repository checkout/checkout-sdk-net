namespace Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder.CorporateAccountHolder
{
    /// <summary>
    /// Information about the corporate account holder of the card, sent in the account_holder of a payment request
    /// source.
    /// </summary>
    public class CorporateAccountHolder : AbstractAccountHolder
    {
        /// <summary>
        /// Initializes a new instance of the CorporateAccountHolder class.
        /// </summary>
        public CorporateAccountHolder() : base(AccountHolderType.Corporate)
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
        /// Whether the ANI (account name inquiry) check should be performed with the scheme (Visa or MasterCard).
        /// The result is returned in the payment response, in source.account_holder.account_name_inquiry.
        /// [Optional]
        /// </summary>
        public bool? AccountNameInquiry { get; set; }
    }
}
