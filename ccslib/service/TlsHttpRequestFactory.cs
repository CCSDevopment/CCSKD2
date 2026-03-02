using System;
using System.Net;
using Rebex.Net;

namespace tmsitalia.ccs.webcall
{
    internal static class TlsHttpRequestFactory
    {
        private static readonly object SyncRoot = new object();
        private const int SocketTimeoutMs = 8000;
        private static HttpRequestCreator m_creator;
        private static readonly PinnedCertificateVerifier m_certificateVerifier = new PinnedCertificateVerifier();
        private static readonly TimeoutSocketFactory m_socketFactory = new TimeoutSocketFactory(SocketTimeoutMs);

        public static HttpRequest Create(string url, WebProxy proxy)
        {
            lock (SyncRoot)
            {
                if (m_creator == null)
                {
                    m_creator = new HttpRequestCreator();
                    m_creator.Settings.SslAllowedVersions = TlsVersion.TLS12;
                    m_creator.Settings.SslServerCertificateVerifier = m_certificateVerifier;
                    m_creator.SetSocketFactory(m_socketFactory);
                }

                Proxy rebexProxy = BuildProxy(proxy);
                m_creator.Proxy = rebexProxy;
                return m_creator.Create(url);
            }
        }

        private static Proxy BuildProxy(WebProxy proxy)
        {
            if (proxy == null || proxy.Address == null)
                return new Proxy();

            Proxy rebexProxy = new Proxy(ProxyType.HttpConnect, proxy.Address.Host, proxy.Address.Port);
            NetworkCredential credentials = proxy.Credentials as NetworkCredential;
            if (credentials != null)
                rebexProxy.Credentials = credentials;
            rebexProxy.SendRetryTimeout = SocketTimeoutMs;

            return rebexProxy;
        }
    }
}
