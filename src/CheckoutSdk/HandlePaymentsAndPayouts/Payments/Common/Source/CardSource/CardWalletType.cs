using System.Runtime.Serialization;

namespace Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.
    CardSource
{
    /// <summary>
    /// The card wallet type.
    /// </summary>
    public enum CardWalletType
    {
        [EnumMember(Value = "applepay")]
        Applepay,

        [EnumMember(Value = "googlepay")]
        Googlepay,

        [EnumMember(Value = "samsungpay")]
        Samsungpay,
    }
}