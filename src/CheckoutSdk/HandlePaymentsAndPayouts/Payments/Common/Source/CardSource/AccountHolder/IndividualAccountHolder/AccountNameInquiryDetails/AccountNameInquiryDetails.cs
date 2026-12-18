using System;

namespace Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder.IndividualAccountHolder.AccountNameInquiryDetails
{
    /// <summary>
    /// account_name_inquiry_details
    /// Details of the Account Name Inquiry check. Response-only: the API ignores it in a request.
    /// </summary>
    [Obsolete("Response-only type, not part of the payment request. Use Checkout.Common.AccountNameInquiryDetails " +
              "from the payment response instead. This type will be removed in the next major version.", false)]
    public class AccountNameInquiryDetails
    {

        /// <summary>
        /// The result of the first name check.
        /// [Optional]
        /// </summary>
        public FirstNameType? FirstName { get; set; }

        /// <summary>
        /// The result of the middle name check.
        /// [Optional]
        /// </summary>
        public MiddleNameType? MiddleName { get; set; }

        /// <summary>
        /// The result of the last name check.
        /// [Optional]
        /// </summary>
        public LastNameType? LastName { get; set; }

    }
}
