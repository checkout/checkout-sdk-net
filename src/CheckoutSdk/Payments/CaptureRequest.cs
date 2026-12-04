using Checkout.Common;
using Checkout.Payments.Request;
using System;
using System.Collections.Generic;
using Product = Checkout.Payments.Request.Product;

namespace Checkout.Payments
{
    public class CaptureRequest
    {
        /// <summary>
        /// The amount to capture. If not specified, the full payment amount will be captured.
        /// [Optional]
        /// Format: int64
        /// min 0
        /// max 9999999999
        /// </summary>
        public long? Amount { get; set; }

        /// <summary>
        /// The type of capture. If set to Final, the remaining available-to-capture balance will be voided.
        /// [Optional]
        /// </summary>
        public CaptureType? CaptureType { get; set; }

        /// <summary>
        /// A reference you can later use to identify this capture request.
        /// For Amex, the string limit is 30 characters.
        /// [Optional]
        /// max 80 characters
        /// </summary>
        public string Reference { get; set; }

        /// <summary>
        /// The customer's details. Required if source.type is tamara.
        /// [Optional]
        /// </summary>
        public PaymentCustomerRequest Customer { get; set; }

        /// <summary>
        /// A description of the payment.
        /// [Optional]
        /// max 100 characters
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// An optional description that is displayed on the customer's statement identifying a purchase.
        /// [Optional]
        /// </summary>
        public BillingDescriptor BillingDescriptor { get; set; }

        /// <summary>
        /// The shipping details.
        /// [Optional]
        /// </summary>
        public ShippingDetails Shipping { get; set; }

        /// <summary>
        /// The order's line items.
        /// [Optional]
        /// </summary>
        public IList<Product> Items { get; set; }

        /// <summary>
        /// Former marketplace object. Not part of the API specification; use AmountAllocations.
        /// [Optional]
        /// </summary>
        [Obsolete("Not part of the API specification. Use AmountAllocations instead. This property will be removed in the next major version.", false)]
        public MarketplaceData Marketplace { get; set; }

        /// <summary>
        /// The sub-entities that the payment is being processed on behalf of.
        /// [Optional]
        /// </summary>
        public IList<AmountAllocations> AmountAllocations { get; set; }

        /// <summary>
        /// Use the processing object to influence or override the data sent during card processing.
        /// [Optional]
        /// </summary>
        public ProcessingSettings Processing { get; set; }

        /// <summary>
        /// A set of key-value pairs to attach to the authorization request. You can use this to store
        /// additional information in a structured format. The metadata object only supports primitive
        /// data types. Objects and arrays are not supported.
        /// [Optional]
        /// </summary>
        public IDictionary<string, object> Metadata { get; set; } = new Dictionary<string, object>();
    }
}