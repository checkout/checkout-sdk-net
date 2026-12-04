using System;
using System.Collections.Generic;

namespace Checkout.Common
{
    /// <summary>
    /// Former marketplace object of the payments API. Not part of the API specification; use AmountAllocations.
    /// </summary>
    [Obsolete("Not part of the API specification. Use AmountAllocations instead. This type will be removed in the next major version.", false)]
    public class MarketplaceData
    {
        /// <summary>
        /// The identifier of the sub-entity the payment was processed on behalf of.
        /// [Optional]
        /// </summary>
        public string SubEntityId { get; set; }

        /// <summary>
        /// The sub-entities the payment was split across.
        /// [Optional]
        /// </summary>
        public IList<MarketplaceDataSubEntity> SubEntities { get; set; }
    }
}