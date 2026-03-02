using Rebex.Net;

namespace tmsitalia.ccs.webcall
{
    internal sealed class TimeoutSocketFactory : ISocketFactory
    {
        private readonly int m_timeoutMs;

        public TimeoutSocketFactory(int timeoutMs)
        {
            m_timeoutMs = timeoutMs;
        }

        public ISocket CreateSocket()
        {
            ProxySocket socket = new ProxySocket();
            socket.Timeout = m_timeoutMs;
            return socket;
        }
    }
}
