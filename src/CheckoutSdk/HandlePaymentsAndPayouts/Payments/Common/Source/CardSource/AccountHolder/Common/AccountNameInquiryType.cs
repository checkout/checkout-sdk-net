using System;
using System.Runtime.Serialization;

namespace Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder.Common
{
    /// <summary>
    /// Duplicate of Checkout.Common.AccountNameInquiryType, no longer used by any SDK type.
    /// </summary>
    [Obsolete("Duplicate type. Use Checkout.Common.AccountNameInquiryType instead. This type will be removed in the " +
              "next major version.", false)]
    public enum AccountNameInquiryType
    {
        [EnumMember(Value = "full_match")]
        FullMatch,

        [EnumMember(Value = "partial_match")]
        PartialMatch,

        [EnumMember(Value = "no_match")]
        NoMatch,

        [EnumMember(Value = "not_performed")]
        NotPerformed,

        [EnumMember(Value = "not_supported")]
        NotSupported,

    }
}
