using Checkout.Common;
using System;
using System.Collections.Generic;

namespace Checkout.Payments
{
    public class PaymentAction : Resource
    {
        /// <summary>
        /// The unique identifier of the payment action.
        /// [Required]
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// The type of action.
        /// [Required]
        /// </summary>
        public ActionType? Type { get; set; }

        /// <summary>
        /// The date/time the action was processed.
        /// [Required]
        /// </summary>
        public DateTime? ProcessedOn { get; set; }

        /// <summary>
        /// The action amount.
        /// [Required]
        /// </summary>
        public long? Amount { get; set; }

        /// <summary>
        /// Whether the action was successful.
        /// [Optional]
        /// </summary>
        public bool? Approved { get; set; }

        /// <summary>
        /// The issuer authorization code for cards. Only applicable for payins.
        /// [Optional]
        /// </summary>
        public string AuthCode { get; set; }

        /// <summary>
        /// The Gateway response code.
        /// [Required]
        /// </summary>
        public string ResponseCode { get; set; }

        /// <summary>
        /// The Gateway response summary.
        /// [Optional]
        /// </summary>
        public string ResponseSummary { get; set; }

        /// <summary>
        /// The authorization type. Only applicable for payins.
        /// [Optional]
        /// </summary>
        public AuthorizationType? AuthorizationType { get; set; }

        /// <summary>
        /// Your reference for the action. Only applicable for payins.
        /// [Optional]
        /// </summary>
        public string Reference { get; set; }

        /// <summary>
        /// Former marketplace object. Not part of the API specification; use AmountAllocations.
        /// [Optional]
        /// </summary>
        [Obsolete("Not part of the API specification. Use AmountAllocations instead. This property will be removed in the next major version.", false)]
        public MarketplaceData Marketplace { get; set; }

        /// <summary>
        /// The sub-entities that the payment is being processed on behalf of. Only applicable for payins.
        /// [Optional]
        /// </summary>
        public IList<AmountAllocations> AmountAllocations { get; set; }

        /// <summary>
        /// Returns information related to the processing of the payment. Only applicable for payins.
        /// [Optional]
        /// </summary>
        public Processing Processing { get; set; }

        /// <summary>
        /// A set of key-value pairs that you can attach to an action. Only applicable for payins.
        /// [Optional]
        /// </summary>
        public IDictionary<string, object> Metadata { get; set; }
    }
}