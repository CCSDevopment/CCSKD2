using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using System.IO;
using emate.efc.data;
using emate.efc.forms;
using tmsitalia.ccskd.DataLayer;
using log4net;
using System.Data.SqlServerCe;

namespace tmsitalia.ccskd
{
    public class ResMan
    {
        private static emate.efc.localization.ResourceManagerAssembly rsa =
            new emate.efc.localization.ResourceManagerAssembly(
                new emate.efc.localization.ResourceManager(typeof(Resources.Resource), typeof(ResMan).Assembly)
            );

        public static System.Globalization.CultureInfo Culture
        {
            #pragma warning disable 436
            set
            {
                rsa.Culture = value;
                System.ComponentModel.ComponentResourceManager.Culture = value;
            }
            #pragma warning restore 436
        }

        public static string GetString(string name, params object[] args)
        {
            return rsa.GetString(name, args);
        }
    }

    public class AppContext : emate.efc.AppContext
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(AppContext));

        public String m_kdid;

        public AppContext()
            : base()
        {
            m_dbPassword = "ccs" + ((20 * 100) + 15) + ".";
            m_company = "tmsitalia";
            m_sharedKey = "slsk:ccskd:{3C413903-5DB8-4888-9756-1E43F6414DFF}";
            m_appDbVersion = 1;
        }

        #region Properties

        public bool RebootAfterExit { get; set; }

        #endregion

        #region Methods

        #endregion

        #region Overridables

        public override bool Initialize()
        {
            bool result = base.Initialize();
            if (!result)
                return result;

            LogStartupConfiguration();
            ResMan.Culture = this.Culture;
            System.Net.ServicePointManager.CertificatePolicy = new TrustAllCertificatePolicy();
           
            return result;
        }

        private void LogStartupConfiguration()
        {
            string appVersion = String.Format("{0}.{1}.{2}.{3}",
                AppMajorVersion,
                AppMinorVersion,
                AppBuildVersion,
                AppRevisionVersion);

            log.Info(String.Format("{0} ver. {1}", AppDir, appVersion));
            log.Info(String.Format("DB: {0}", DBName));
            log.Info(String.Format("Storage Card folder: {0}", StorageCardFolder ?? String.Empty));
            log.Info(String.Format("Flash Disk folder: {0}", FlashDiskFolder ?? String.Empty));
            log.Info(String.Format("Profile: {0}", ProfileName ?? String.Empty));

            bool logStatEnabled = Profile != null && Profile.Stat;
            bool logParamsEnabled = Profile != null && Profile.LogParams;
            log.Info(String.Format("LogStatEnabled:{0} LogParamsEnabled:{1}", logStatEnabled, logParamsEnabled));
            log.Info(String.Format("Culture: {0}", Culture != null ? Culture.Name : String.Empty));
            log.Info(String.Format("DB version (current) {0} -> {1} (expected)", DbVersion, AppDbVersion));
            log.Info(String.Format("Document folder: {0}", DocFolder ?? String.Empty));
            log.Info(String.Format("Upgrade folder: {0}", UpgradeFolder ?? String.Empty));
        }

        public override void OnError(Exception ex)
        {
            base.OnError(ex);

            try
            {
                tmsitalia.ccs.webcall.CCSInterface ccs = new tmsitalia.ccs.webcall.CCSInterface(PM.Url, PM.Auth, PM.ProxyUrl, PM.ProxyUser, PM.ProxyPwd);
                ccs.SignalException(m_kdid, DateTime.Now, ex.GetType().ToString(), ex.Message);
            }
            catch (Exception)
            {
                log.Warn("Cannot signal exception");
            }
        }

        public override void CreateDataTables(SqlCeCommand cmd)
        {
            base.CreateDataTables(cmd);

            DataBase.CreateTable(cmd, TSI.Booking);
            DataBase.CreateTable(cmd, TSI.Event);
            DataBase.CreateTable(cmd, TSI.Car);
        }

        public override void UpgradeTables(SqlCeCommand cmd, int version)
        {
            base.UpgradeTables(cmd, version);

            switch (version)
            {
                default:
                    break;
            }
        }

        public override MDataTable GetTableInstance(string tableName)
        {
            MDataTable dataTable = base.GetTableInstance(tableName);
            if (dataTable != null)
                return dataTable;

            return TSI.GetTableInstance(tableName);
        }

        public override void ChangeCulture(System.Globalization.CultureInfo culture)
        {
            base.ChangeCulture(culture);

            tmsitalia.ccskd.ResMan.Culture = culture;
        }

        public override XmlNamespaceManager LoadProfile(System.Xml.XmlDocument xmlPro)
        {
            XmlNamespaceManager nsmgr = base.LoadProfile(xmlPro);
            nsmgr.AddNamespace("ccs", "http://www.tmsitalia.it/xsd/ccs");

            PM.Load(xmlPro, nsmgr);

            return nsmgr;
        }

        #endregion
    }
}
