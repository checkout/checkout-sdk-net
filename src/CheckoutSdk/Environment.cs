using System;
using System.Text.RegularExpressions;

namespace Checkout
{
    public enum Environment
    {
        [Environment("https://api.sandbox.checkout.com/",
            "https://access.sandbox.checkout.com/connect/token",
            "https://files.sandbox.checkout.com/",
            "https://transfers.sandbox.checkout.com/",
            "https://balances.sandbox.checkout.com/",
            "https://forward.sandbox.checkout.com/",
            "https://identity-verification.sandbox.checkout.com/")]
        Sandbox,

        [Environment("https://api.checkout.com/",
            "https://access.checkout.com/connect/token",
            "https://files.checkout.com/",
            "https://transfers.checkout.com/",
            "https://balances.checkout.com/",
            "https://forward.checkout.com/",
            "https://identity-verification.checkout.com/")]
        Production
    }

    /// <summary>
    /// The merchant-specific hosts derived from an environment and a merchant subdomain.
    /// A Private Link pl- prefix applies to the API host only; the token host always uses the
    /// subdomain without it. See https://api-reference.checkout.com/#section/Base-URLs
    /// </summary>
    public class EnvironmentSubdomain
    {
        private const string PrivateLinkPrefix = "pl-";

        /// <summary>
        /// The API base URI with the subdomain prepended as given, pl- prefix included.
        /// </summary>
        public Uri ApiUri { get; }

        /// <summary>
        /// The OAuth token endpoint with the subdomain prepended. A Private Link pl- prefix
        /// applies to the API host only, so it is left out of this host.
        /// </summary>
        public Uri AuthorizationUri { get; }

        /// <summary>
        /// Creates the merchant-specific hosts for the environment.
        /// </summary>
        /// <param name="environment">The environment whose hosts are prefixed.</param>
        /// <param name="subdomain">The merchant-specific subdomain, typically your client ID excluding the
        /// cli_ prefix; Private Link merchants keep their pl- prefix.</param>
        /// <exception cref="CheckoutArgumentException">Thrown when the subdomain is not a valid merchant-specific subdomain</exception>
        public EnvironmentSubdomain(Environment environment, string subdomain)
        {
            ApiUri = CreateUrlWithSubdomain(environment.GetAttribute<EnvironmentAttribute>().ApiUri, subdomain);
            AuthorizationUri = CreateUrlWithSubdomain(environment.GetAttribute<EnvironmentAttribute>().AuthorizationUri,
                subdomain, PrivateLinkPrefix);
        }

        private static readonly Regex SubdomainRegex =
            new Regex(@"\A(?:" + Regex.Escape(PrivateLinkPrefix) + @")?[a-z0-9]+\z", RegexOptions.None,
                TimeSpan.FromMilliseconds(100));

        /// <summary>
        /// Applies subdomain transformation to any given URI, prepending the subdomain to the host.
        /// </summary>
        /// <param name="originalUrl">The original URI to transform</param>
        /// <param name="subdomain">The subdomain to prepend</param>
        /// <param name="prefixToDrop">A leading prefix left out of the host, after the subdomain is validated as given</param>
        /// <returns>The transformed URI with subdomain</returns>
        /// <exception cref="CheckoutArgumentException">Thrown when the subdomain is not a valid merchant-specific subdomain</exception>
        private static Uri CreateUrlWithSubdomain(Uri originalUrl, string subdomain, string prefixToDrop = null)
        {
            if (subdomain == null || !SubdomainRegex.IsMatch(subdomain))
            {
                throw new CheckoutArgumentException(
                    "invalid environment subdomain - provide your merchant-specific subdomain, typically " +
                    "your client ID excluding the cli_ prefix (see " +
                    "https://api-reference.checkout.com/#section/Base-URLs)");
            }

            var hostPrefix = prefixToDrop != null && subdomain.StartsWith(prefixToDrop, StringComparison.Ordinal)
                ? subdomain.Substring(prefixToDrop.Length)
                : subdomain;

            UriBuilder merchantUrl = new UriBuilder(originalUrl);
            merchantUrl.Host = hostPrefix + "." + originalUrl.Host;
            merchantUrl.Scheme = originalUrl.Scheme;
            merchantUrl.Port = originalUrl.Port;

            return new Uri(merchantUrl.ToString());
        }
    }
}
