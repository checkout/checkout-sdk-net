using System;

namespace Checkout.Common
{
    /// <summary>
    /// Sub-entity of the former marketplace object. Not part of the API specification; use AmountAllocations.
    /// </summary>
    [Obsolete("Not part of the API specification. Use AmountAllocations instead. This type will be removed in the next major version.", false)]
    public class MarketplaceDataSubEntity
    {
        /// <summary>
        /// The sub-entity identifier.
        /// [Optional]
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// The amount allocated to the sub-entity, in the minor currency unit.
        /// [Optional]
        /// </summary>
        public long? Amount { get; set; }

        /// <summary>
        /// A reference for the allocation.
        /// [Optional]
        /// </summary>
        public string Reference { get; set; }

        /// <summary>
        /// The commission applied to the sub-entity.
        /// [Optional]
        /// </summary>
        public MarketPlaceCommission Commission { get; set; }

        /// <summary>
        /// Commission of a sub-entity of the former marketplace object.
        /// </summary>
        public class MarketPlaceCommission
        {
            /// <summary>
            /// The fixed commission amount, in the minor currency unit.
            /// [Optional]
            /// </summary>
            public long? Amount { get; set; }

            /// <summary>
            /// The commission percentage.
            /// [Optional]
            /// </summary>
            public double Percentage { get; set; }
        }
    }
}