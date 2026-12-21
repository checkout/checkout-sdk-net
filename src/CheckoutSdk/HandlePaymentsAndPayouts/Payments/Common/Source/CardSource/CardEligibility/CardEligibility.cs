namespace Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.CardEligibility
{
    /// <summary>
    /// The card's eligibility for money transfer, non-money transfer and gambling transactions. Only returned if the
    /// card's eligibility is available.
    /// </summary>
    public class CardEligibility
    {
        /// <summary>
        /// Describes whether the card is eligible for domestic non-money transfer transactions.
        /// [Optional]
        /// </summary>
        public CardEligibilityType? DomesticNonMoneyTransfer { get; set; }

        /// <summary>
        /// Describes whether the card is eligible for cross-border non-money transfer transactions.
        /// [Optional]
        /// </summary>
        public CardEligibilityType? CrossBorderNonMoneyTransfer { get; set; }

        /// <summary>
        /// Describes whether the card is eligible for domestic gambling transactions.
        /// [Optional]
        /// </summary>
        public CardEligibilityType? DomesticGambling { get; set; }

        /// <summary>
        /// Describes whether the card is eligible for cross-border gambling transactions.
        /// [Optional]
        /// </summary>
        public CardEligibilityType? CrossBorderGambling { get; set; }

        /// <summary>
        /// Describes whether the card is eligible for domestic money transfer transactions.
        /// [Optional]
        /// </summary>
        public CardEligibilityType? DomesticMoneyTransfer { get; set; }

        /// <summary>
        /// Describes whether the card is eligible for cross-border money transfer transactions.
        /// [Optional]
        /// </summary>
        public CardEligibilityType? CrossBorderMoneyTransfer { get; set; }
    }
}
