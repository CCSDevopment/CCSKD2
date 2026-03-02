using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using emate.efc.xml;
using tmsitalia.ccskd.Xml;

namespace tmsitalia.ccskd
{
    public class PM
    {
        #region Singleton Pattern

        private class CCSKDType : emate.efc.xml.XmlType
        {
            internal static readonly CCSKDType Instance = new CCSKDType();

            string m_exitCode;
            public string ExitCode
            {
                get { return m_exitCode; }
            }

            string m_rebootCode;
            public string RebootCode
            {
                get { return m_rebootCode; }
            }

            string m_faultCode;
            public string FaultCode
            {
                get { return m_faultCode; }
            }

            string m_url;
            public string Url
            {
                get { return m_url; }
            }

            string m_auth;
            public string Auth
            {
                get { return m_auth; }
            }

            string m_proxyUrl;
            public string ProxyUrl
            {
                get { return m_proxyUrl; }
            }

            string m_proxyUser;
            public string ProxyUser
            {
                get { return m_proxyUser; }
            }

            string m_proxyPwd;
            public string ProxyPwd
            {
                get { return m_proxyPwd; }
            }

            int m_pollingTimeout;
            public int PollingTimeout
            {
                get { return m_pollingTimeout; }
            }

            int m_pingTimeout;
            public int PingTimeout
            {
                get { return m_pingTimeout; }
            }

            int m_syncTimePollingCycle;
            public int SyncTimePollingCycle
            {
                get { return m_syncTimePollingCycle; }
            }

            int m_alertOfflineThreshold;
            public int AlertOfflineThreshold
            {
                get { return m_alertOfflineThreshold; }
            }

            int m_rebootOfflineThreshold;
            public int RebootOfflineThreshold
            {
                get { return m_rebootOfflineThreshold; }
            }

            byte m_safetyIfobSeconds;
            public byte SafetyIfobSeconds
            {
                get { return m_safetyIfobSeconds; }
            }

            byte m_safetyDoorSeconds;
            public byte SafetyDoorSeconds
            {
                get { return m_safetyDoorSeconds; }
            }

            int m_safetyDoorSoundSeconds;
            public int SafetyDoorSoundSeconds
            {
                get { return m_safetyDoorSoundSeconds; }
            }

            int m_safetyDoorNotifySeconds;
            public int SafetyDoorNotifySeconds
            {
                get { return m_safetyDoorNotifySeconds; }
            }

            FuncKeysType m_funcKeys;
            public FuncKeysType FuncKeys
            {
                get { return m_funcKeys; }
            }

            public override void Load(XmlNode root, XmlNamespaceManager nsmgr)
            {
                XmlAttribute attr;

                m_efc = App.AppContext.Profile;

                ////////////////////////////////////////////////////////
                // root SECTION
                ////////////////////////////////////////////////////////

                // Maintenance exist code
                attr = root.Attributes["exitCode"];
                m_exitCode = attr.Value;

                // Maintenance reboot code
                attr = root.Attributes["rebootCode"];
                m_rebootCode = attr.Value;

                // Maintenance fault code
                attr = root.Attributes["faultCode"];
                m_faultCode = attr.Value;

                // CCS web service url
                attr = root.Attributes["url"];
                m_url = attr.Value;

                // CCS web service header authorization secret
                attr = root.Attributes["auth"];
                m_auth = attr.Value;

                // CCS web proxy url
                attr = root.Attributes["proxyUrl"];
                if (attr != null)
                    m_proxyUrl = attr.Value;

                // CCS web proxy user
                attr = root.Attributes["proxyUser"];
                if (attr != null)
                    m_proxyUser = attr.Value;

                // CCS web proxy password
                attr = root.Attributes["proxyPwd"];
                if (attr != null)
                    m_proxyPwd = attr.Value;

                // CCS web service polling timeout
                m_pollingTimeout = 0;
                attr = root.Attributes["pollingTimeout"];
                if (attr != null)
                    m_pollingTimeout = int.Parse(attr.Value);

                // CCS web service ping timeout
                m_pingTimeout = 0;
                attr = root.Attributes["pingTimeout"];
                if (attr != null)
                    m_pingTimeout = int.Parse(attr.Value);

                // Alert system after alertOfflineThreshold minutes when offline
                m_alertOfflineThreshold = 0;
                attr = root.Attributes["alertOfflineThreshold"];
                if (attr != null)
                    m_alertOfflineThreshold = int.Parse(attr.Value);

                // Reboot system after rebootOfflineThreshold minutes when offline
                m_rebootOfflineThreshold = 0;
                attr = root.Attributes["rebootOfflineThreshold"];
                if (attr != null)
                    m_rebootOfflineThreshold = int.Parse(attr.Value);

                // CCS web service polling timeout
                m_syncTimePollingCycle = 0;
                attr = root.Attributes["syncTimePollingCycle"];
                if (attr != null)
                    m_syncTimePollingCycle = int.Parse(attr.Value);

                // KD get/put ifob seconds 
                m_safetyIfobSeconds = 0;
                attr = root.Attributes["safetyIfobSeconds"];
                if (attr != null)
                    m_safetyIfobSeconds = byte.Parse(attr.Value);

                // KD close door seconds 
                m_safetyDoorSeconds = 0;
                attr = root.Attributes["safetyDoorSeconds"];
                if (attr != null)
                    m_safetyDoorSeconds = byte.Parse(attr.Value);

                // KD play sound seconds leaving door open
                m_safetyDoorSoundSeconds = 0;
                attr = root.Attributes["safetyDoorSoundSeconds"];
                if (attr != null)
                    m_safetyDoorSoundSeconds = int.Parse(attr.Value);

                // KD CCS notify seconds leaving door open
                m_safetyDoorNotifySeconds = 0;
                attr = root.Attributes["safetyDoorNotifySeconds"];
                if (attr != null)
                    m_safetyDoorNotifySeconds = int.Parse(attr.Value);

                ////////////////////////////////////////////////////////
                // FuncKeys SECTION
                ////////////////////////////////////////////////////////

                m_funcKeys = new FuncKeysType(this);
                m_funcKeys.Load(root, nsmgr);
            }
        }

        #endregion

        static efcType m_efc;

        public const int MATCODE_SIZE = 18;

        public static string Pda
        {
            get 
            { 
                string hostname = System.Net.Dns.GetHostName();
                return hostname.Substring(0, Math.Min(hostname.Length, 3)); 
            }
        }

        public static string ExitCode
        {
            get { return CCSKDType.Instance.ExitCode; }
        }

        public static string RebootCode
        {
            get { return CCSKDType.Instance.RebootCode; }
        }

        public static string FaultCode
        {
            get { return CCSKDType.Instance.FaultCode; }
        }

        public static string Url
        {
            get { return CCSKDType.Instance.Url; }
        }

        public static string Auth
        {
            get { return CCSKDType.Instance.Auth; }
        }

        public static string ProxyUrl
        {
            get { return CCSKDType.Instance.ProxyUrl; }
        }

        public static string ProxyUser
        {
            get { return CCSKDType.Instance.ProxyUser; }
        }

        public static string ProxyPwd
        {
            get { return CCSKDType.Instance.ProxyPwd; }
        }

        public static int PollingTimeout
        {
            get { return CCSKDType.Instance.PollingTimeout; }
        }

        public static int PingTimeout
        {
            get { return CCSKDType.Instance.PingTimeout; }
        }

        public static int AlertOfflineThreshold
        {
            get { return CCSKDType.Instance.AlertOfflineThreshold; }
        }

        public static int RebootOfflineThreshold
        {
            get { return CCSKDType.Instance.RebootOfflineThreshold; }
        }

        public static int SyncTimePollingCycle
        {
            get { return CCSKDType.Instance.SyncTimePollingCycle; }
        }

        public static byte SafetyIfobSeconds
        {
            get { return CCSKDType.Instance.SafetyIfobSeconds; }
        }

        public static byte SafetyDoorSeconds
        {
            get { return CCSKDType.Instance.SafetyDoorSeconds; }
        }

        public static int SafetyDoorSoundSeconds
        {
            get { return CCSKDType.Instance.SafetyDoorSoundSeconds; }
        }

        public static int SafetyDoorNotifySeconds
        {
            get { return CCSKDType.Instance.SafetyDoorNotifySeconds; }
        }

        public static FuncKeysType FuncKeys
        {
            get { return CCSKDType.Instance.FuncKeys; }
        }

        public static efcType efc
        {
            get { return m_efc; }
        }

        public static emate.efc.xml.InfoType Info
        {
            get { return efc.Info; }
        }

        public static emate.efc.xml.StylesType Styles
        {
            get { return efc.Styles; }
        }

        public static emate.efc.menu.MenusType Menus
        {
            get { return efc.Menus; }
        }

        public static emate.efc.mvc.ModelType Model
        {
            get { return efc.Model; }
        }

        public static emate.efc.mvc.ControllerType Controller
        {
            get { return efc.Controller; }
        }

        public static ReportsType Reports
        {
            get { return efc.Reports; }
        }

        public static SoundsType Sounds
        {
            get { return efc.Sounds; }
        }

        public static void Load(XmlDocument xmlPro, XmlNamespaceManager nsmgr)
        {
            CCSKDType.Instance.Load(xmlPro.DocumentElement, nsmgr);
        }
    }
}
