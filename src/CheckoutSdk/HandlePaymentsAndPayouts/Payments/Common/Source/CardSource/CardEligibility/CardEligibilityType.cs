using System.Runtime.Serialization;

namespace Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.CardEligibility
{
    /// <summary>
    /// Whether the card is eligible for a kind of transaction, and how.
    /// </summary>
    public enum CardEligibilityType
    {
        [EnumMember(Value = "not_supported")]
        NotSupported,

        [EnumMember(Value = "standard")]
        Standard,

        [EnumMember(Value = "fast_funds")]
        FastFunds,

        [EnumMember(Value = "unknown")]
        Unknown,
    }
}
