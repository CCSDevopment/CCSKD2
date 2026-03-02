using System;
using Rebex.Net;
using Rebex.Security.Certificates;

namespace tmsitalia.ccs.webcall
{
    internal sealed class PinnedCertificateVerifier : ICertificateVerifier
    {
        private static readonly string[] AllowedPins =
        {
            "B5BD36A6700F6838752B8B2138788A2D0B9C171D" // *.tenforce.eu
        };

        // SHA-1 pins for CA/intermediate used by corporatecarsharing.
        private static readonly string[] CorporateAllowedChainPins =
        {
            "DD55B4520291E276588F0DD02FAFD83A7368E0FA",
            "AD98F9F3E47D753B65D482B3A45217BB6EF5E438"
        };

        public TlsCertificateAcceptance Verify(TlsSocket socket, string serverName, CertificateChain certificateChain)
        {
            if (certificateChain == null || certificateChain.Count == 0 || certificateChain.LeafCertificate == null)
                return TlsCertificateAcceptance.Bad;

            // Prefer standard certificate validation (uses platform trust chain where available).
            ValidationResult validation = certificateChain.Validate();
            if (validation != null && validation.Valid)
                return TlsCertificateAcceptance.Accept;

            string leafThumbprint = NormalizeThumbprint(certificateChain.LeafCertificate.Thumbprint);
            if (ContainsPin(AllowedPins, leafThumbprint))
                return TlsCertificateAcceptance.Accept;

            if (!string.IsNullOrEmpty(serverName) &&
                serverName.IndexOf("corporatecarsharing", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                foreach (Certificate cert in certificateChain)
                {
                    string chainThumbprint = NormalizeThumbprint(cert.Thumbprint);
                    if (ContainsPin(CorporateAllowedChainPins, chainThumbprint))
                        return TlsCertificateAcceptance.Accept;
                }
            }

            return TlsCertificateAcceptance.Bad;
        }

        private static string NormalizeThumbprint(string thumbprint)
        {
            if (string.IsNullOrEmpty(thumbprint))
                return string.Empty;

            char[] buf = new char[thumbprint.Length];
            int idx = 0;
            for (int i = 0; i < thumbprint.Length; i++)
            {
                char c = thumbprint[i];
                if (Uri.IsHexDigit(c))
                    buf[idx++] = c;
            }
            return new string(buf, 0, idx).ToUpper();
        }

        private static bool ContainsPin(string[] pins, string value)
        {
            if (pins == null || value == null)
                return false;

            for (int i = 0; i < pins.Length; i++)
            {
                if (string.Equals(pins[i], value, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }
    }
}
