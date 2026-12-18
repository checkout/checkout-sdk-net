using System;
using System.Runtime.Serialization;

namespace Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder.IndividualAccountHolder.AccountNameInquiryDetails
{
    /// <summary>
    /// The result of the middle name check of the Account Name Inquiry.
    /// </summary>
    [Obsolete("Response-only type, not part of the payment request. Use Checkout.Common.NameCheckType " +
              "from the payment response instead. This type will be removed in the next major version.", false)]
    public enum MiddleNameType
    {
        [EnumMember(Value = "full_match")]
        FullMatch,

        [EnumMember(Value = "partial_match")]
        PartialMatch,

        [EnumMember(Value = "no_match")]
        NoMatch,
    }
}