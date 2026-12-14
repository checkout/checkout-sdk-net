using Checkout.HandlePaymentsAndPayouts.Flow.Entities;

using System;
using System.Collections.Generic;

namespace Checkout.HandlePaymentsAndPayouts.Flow.Requests
{
    /// <summary>
    /// Request to create a payment session.
    /// </summary>
    public class PaymentSessionCreateRequest : PaymentSessionCreateBase
    {
        /// <summary>
        /// A timestamp specifying when the PaymentSession should expire, as an ISO 8601 code. If no value is
        /// provided, expiry is set to 24 hours after the PaymentSession is created. You cannot set the session
        /// expiry to more than 60 days after the PaymentSession is created.
        /// [Optional]
        /// Format: date-time
        /// </summary>
        public DateTime? ExpiresOn { get; set; }

        /// <summary>
        /// Specifies which payment method options to present to the customer. The values in this field override
        /// any equivalent values in disabled_payment_methods.
        /// [Optional]
        /// </summary>
        public IList<PaymentMethod> EnabledPaymentMethods { get; set; }

        /// <summary>
        /// Specifies which payment method options to not present to the customer. If you specify the same payment
        /// method in this field and in enabled_payment_methods, the disabled_payment_methods value will be
        /// overridden. Any payment method options not explicitly specified in this field will be presented to the
        /// customer by default.
        /// [Optional]
        /// </summary>
        public IList<PaymentMethod> DisabledPaymentMethods { get; set; }

        /// <summary>
        /// Configurations for payment method-specific settings.
        /// [Optional]
        /// </summary>
        public PaymentMethodConfiguration PaymentMethodConfiguration { get; set; }

        /// <summary>
        /// Configuration for asynchronous retries.
        /// [Optional]
        /// </summary>
        public CustomerRetry CustomerRetry { get; set; }

        /// <summary>
        /// The Customer's IP address. Only IPv4 and IPv6 addresses are accepted.
        /// [Optional]
        /// Format: ipv4
        /// max 45 characters
        /// Deprecated: no replacement.
        /// </summary>
        [Obsolete("This property is deprecated in the API and has no replacement. It will be removed in the next major version.", false)]
        public string IpAddress { get; set; }
    }
}
