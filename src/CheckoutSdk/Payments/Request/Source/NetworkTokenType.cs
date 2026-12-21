using System.Runtime.Serialization;

namespace Checkout.Payments.Request.Source
{
    /// <summary>
    /// The type of network token.
    /// </summary>
    public enum NetworkTokenType
    {
        [EnumMember(Value = "vts")]
        Vts,
        [EnumMember(Value = "mdes")]
        Mdes,
        [EnumMember(Value = "applepay")]
        ApplePay,
        [EnumMember(Value = "googlepay")]
        GooglePay,
        [EnumMember(Value = "samsungpay")]
        SamsungPay
    }
}