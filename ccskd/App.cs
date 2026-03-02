using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using log4net;
using log4net.Config;

namespace tmsitalia.ccskd
{
    static class App
    {
        static readonly ILog log = LogManager.GetLogger(typeof(App));

        private static AppContext m_appContext;
        public static AppContext AppContext
        {
            get { return m_appContext; }
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [MTAThread]
        static void Main()
        {
            System.Threading.Thread.CurrentThread.Name = "CCSKDMainThread";

            // Uncomment the next line to enable log4net internal debugging
            // log4net.helpers.LogLog.InternalDebugging = true;

            // This will instruct log4net to look for a configuration file
            // called ccskd.exe.config in the application base
            // directory (i.e. the directory containing ccckd.exe)
            XmlConfigurator.Configure();

            string msg = String.Empty;
            msg += "\n" + "----------------------------------------------------";
            msg += "\n" + "-- CCSKD started";
            msg += "\n" + "----------------------------------------------------";
            log.Info(msg);

            m_appContext = new AppContext();
            
            emate.efc.App.AppMain(m_appContext);

            msg = String.Empty;
            msg += "\n" + "----------------------------------------------------";
            msg += "\n" + "-- CCSKD closed";
            msg += "\n" + "----------------------------------------------------";
            log.Info(msg);

            foreach (log4net.Appender.IAppender app in log.Logger.Repository.GetAppenders())
            {
                app.Close();
            }

            LogManager.Shutdown();

            if (m_appContext.RebootAfterExit)
            {
                emate.efc.App.Reboot();
            }
        }
    }
}