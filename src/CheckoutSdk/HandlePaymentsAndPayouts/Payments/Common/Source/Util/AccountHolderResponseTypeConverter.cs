using Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolder;
using Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.CardSource.AccountHolderResponse;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace Checkout.HandlePaymentsAndPayouts.Payments.Common.Source.Util
{
    /// <summary>
    /// Reads the account_holder of a card source in a payment response into the account holder type named by its
    /// type field. An unknown or missing type is read as an individual account holder, so the names are kept, and its
    /// Type is left null because the API did not send a known type.
    /// </summary>
    public class AccountHolderResponseTypeConverter : JsonConverter
    {
        /// <summary>
        /// This converter only reads.
        /// </summary>
        public override bool CanWrite => false;

        /// <summary>
        /// Whether the converter reads the given type.
        /// </summary>
        /// <param name="objectType">The type to read.</param>
        /// <returns>True for AbstractAccountHolderResponse only: a concrete subclass is read as itself.</returns>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(AbstractAccountHolderResponse);
        }

        /// <summary>
        /// Reads the account holder into the type named by its type field.
        /// </summary>
        /// <param name="reader">The JSON reader.</param>
        /// <param name="objectType">The type to read.</param>
        /// <param name="existingValue">The existing value, not used.</param>
        /// <param name="serializer">The calling serializer.</param>
        /// <returns>The account holder, or null when the JSON value is null.</returns>
        public override object ReadJson(
            JsonReader reader,
            Type objectType,
            object existingValue,
            Newtonsoft.Json.JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var jObject = JObject.Load(reader);
            var type = jObject.SelectToken(CheckoutUtils.Type)?.Value<string>()?.ToLowerInvariant();
            var target = Create(type);
            serializer.Populate(jObject.CreateReader(), target);
            if (!IsKnownType(type))
            {
                target.Type = null;
            }

            return target;
        }

        /// <summary>
        /// Not supported: this converter only reads.
        /// </summary>
        /// <param name="writer">The JSON writer.</param>
        /// <param name="value">The value to write.</param>
        /// <param name="serializer">The calling serializer.</param>
        public override void WriteJson(
            JsonWriter writer,
            object value,
            Newtonsoft.Json.JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        private static AbstractAccountHolderResponse Create(string type)
        {
            if (CheckoutUtils.GetEnumMemberValue(AccountHolderType.Corporate).Equals(type))
            {
                return new CorporateAccountHolderResponse();
            }

            if (CheckoutUtils.GetEnumMemberValue(AccountHolderType.Government).Equals(type))
            {
                return new GovernmentAccountHolderResponse();
            }

            return new IndividualAccountHolderResponse();
        }

        private static bool IsKnownType(string type)
        {
            return CheckoutUtils.GetEnumMemberValue(AccountHolderType.Individual).Equals(type)
                   || CheckoutUtils.GetEnumMemberValue(AccountHolderType.Corporate).Equals(type)
                   || CheckoutUtils.GetEnumMemberValue(AccountHolderType.Government).Equals(type);
        }
    }
}
