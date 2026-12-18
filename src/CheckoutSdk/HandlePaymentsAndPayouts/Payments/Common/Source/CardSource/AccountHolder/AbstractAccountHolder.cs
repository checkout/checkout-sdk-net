namespace Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder
{
    /// <summary>
    /// Information about the account holder of the card, sent in the account_holder of a payment request source.
    /// Use IndividualAccountHolder, CorporateAccountHolder or GovernmentAccountHolder.
    /// </summary>
    public abstract class AbstractAccountHolder
    {
        /// <summary>
        /// The card account holder type, set by the subclass.
        /// [Required]
        /// </summary>
        public AccountHolderType Type;

        /// <summary>
        /// Initializes a new instance of the account holder with its type.
        /// </summary>
        /// <param name="type">The card account holder type.</param>
        protected AbstractAccountHolder(AccountHolderType type)
        {
            Type = type;
        }
    }
}
