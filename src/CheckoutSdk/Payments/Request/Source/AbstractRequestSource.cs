using Checkout.Common;

namespace Checkout.Payments.Request.Source
{
    /// <summary>
    /// The source of a payment request.
    /// </summary>
    public abstract class AbstractRequestSource
    {
        /// <summary>
        /// The payment source type, set by the subclass.
        /// [Required]
        /// </summary>
        public PaymentSourceType? Type { get; set; }

        /// <summary>
        /// Initializes a new instance of the payment request source with its type.
        /// </summary>
        /// <param name="type">The payment source type.</param>
        protected AbstractRequestSource(PaymentSourceType type)
        {
            Type = type;
        }
    }
}