using Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder;

namespace Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolderResponse
{
    /// <summary>
    /// Information about the account holder of the card, returned in the source of a payment response.
    /// Deserialized as IndividualAccountHolderResponse, CorporateAccountHolderResponse or
    /// GovernmentAccountHolderResponse from its type.
    /// </summary>
    public abstract class AbstractAccountHolderResponse
    {
        /// <summary>
        /// The type of the card account holder.
        /// [Required]
        /// </summary>
        public AccountHolderType? Type { get; set; }

        /// <summary>
        /// Initializes a new instance of the account holder response with its type.
        /// </summary>
        /// <param name="type">The type of the card account holder.</param>
        protected AbstractAccountHolderResponse(AccountHolderType type)
        {
            Type = type;
        }
    }
}
