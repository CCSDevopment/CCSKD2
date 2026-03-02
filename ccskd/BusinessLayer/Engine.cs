using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Data.SqlServerCe;

using tmsitalia.ccs.kd;
using tmsitalia.ccs.webcall;
using tmsitalia.ccskd.DataLayer;
using tmsitalia.ccskd.PresentationLayer;
using tmsitalia.ccskd.PresentationLayer.PNR;
using tmsitalia.ccskd.PresentationLayer.GET;
using tmsitalia.ccskd.PresentationLayer.PUT;

using log4net;
using emate.efc.utils;
using Ionic.Zip;
using System.IO;
using tmsitalia.ccskd.it.ccsitalia;
using tmsitalia.ccskd.services;
using System.Net;
using System.Net.Sockets;
using tmsitalia.ccskd.Services;
using System.Diagnostics;

namespace tmsitalia.ccskd.BusinessLayer
{
    class Engine
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Engine));

        public const int DEF_POLLING_TIMEOUT_SECONDS = 60;
        public const int DEF_SYNC_TIME_POLLING_CYCLE = 15;
        public const int DEF_INITIAL_NETWORK_WARMUP_SECONDS = 20;

        private Object m_lockDB = new Object();
        private Object m_lockSyncTime = new Object();
        private Object m_lockSignalException = new Object();
        private Object m_lockNetworkBackoff = new Object();
        private AutoResetEvent m_eventIdle = new AutoResetEvent(true);
        private WebProxy m_proxy;

        private bool m_polling;
        private bool m_pollNow;
        private bool m_pushNow;
        private int m_uiPingInProgress;
        private bool m_syncTimeInProgress;
        private Thread m_pollingThread;
        private int m_pollingTimeout;
        private int m_pingTimeout;
        private int m_alertOfflineThreshold;
        private int m_rebootOfflineThreshold;
        private bool m_rebootBecauseOffline;
        private int m_syncTimePollingCycles;
        private DateTime m_lastSignalExceptionAt = DateTime.MinValue;
        private DateTime m_networkBackoffUntil = DateTime.MinValue;
        private int m_networkFailureCount;
        private DateTime m_lastNetworkDiagAt = DateTime.MinValue;
        private DateTime m_initialNetworkWarmupUntil = DateTime.MinValue;

        private bool m_timing;
        private Thread m_timingThread;
        private event EventHandler OnTiming;
        private int m_timingUiDispatchPending;

        private bool m_upgrading;
        private Thread m_upgradingThread;
        private AutoResetEvent m_upgradingEvent = new AutoResetEvent(false);
        private Upgrade m_upgrade;
        private bool m_isUpgradeTime = false;
        private bool m_upgradeCheckTime = true;
        private int m_upgradeCheckDay = 0;
        private DateTime m_upgradeTimeFrom;
        private DateTime m_upgradeTimeTo;
        private DateTime m_lastOnlineUptime;

        private KDInterface m_kd;
        private kdMaintenance m_kdm;

        private AppContext m_context;
        private String m_url;
        private String m_auth;
        private String m_proxyUrl;
        private String m_proxyUser;
        private String m_proxyPwd;
        private CCSInterface m_ccs;

        private String m_keybeepSound;
        private String m_opendoorSound;

        private AppForm m_appForm;
        private HomeBody m_homeBody;
        private PnrBody m_pnrBody;
        private SummaryBody m_summaryBody;
        private GettingKeyBody m_gettingKeyBody;
        private PuttingKeyBody m_puttingKeyBody;
        private GotKeyBody m_gotKeyBody;
        private PutinKeyBody m_putinKeyBody;
        private KmBody m_kmBody;
        private FuelBody m_fuelBody;
        private OverallBody m_overallBody;
        private CleannessBody m_cleannessBody;
        private SlotBody m_slotBody;
        private ReportBody m_reportBody;
        private UpgradeBody m_upgradeBody;

        private int m_homeDelay = 2;
        private int m_keyNotFoundDelay = 5;
        private int m_tooSoonDelay = 10;
        private int m_tooLateDelay = 10;
        private int m_byeDelay = 5;
        private int m_putIntroDelay = 3;
        private int m_abortTimeout = 15;
        private int m_safetyDoorSoundCount;
        private int m_safetyDoorNotifyCount;

        private int m_kmSelected;
        private FuelQuantity m_fuelSelected;
        private VehicleStatus m_overallSelected;
        private VehicleCleanness m_cleannessSelected;
        private String m_slotSelected;

        private BookingDAO m_bookingDao;
        private EventDAO m_eventDao;
        private CarDAO m_carDao;
        
        private class PendingEvent
        {
            public string Operation;
            public string Pnr;
            public string Ifob;
            public DateTime Dtime;
            public bool DoorClosed;
            public int Mile;
            public string Fuel;
            public string Status;
            public string Cleanness;
            public string Slot;
        }

        delegate void AsyncRefreshHandler();
        AsyncRefreshHandler AsyncShowHome;
        AsyncRefreshHandler AsyncEnterExitCode;
        AsyncRefreshHandler AsyncBadgeTouchFailed;

        delegate void AsyncGetProblems(DateTime now, DateTime dt);
        AsyncGetProblems AsyncBadgeTouchTooSoon;
        AsyncGetProblems AsyncBadgeTouchTooLate;

        delegate void AsyncBooking(BookingRowCols booking);
        AsyncBooking AsyncBadgeTouchGetBooking;
        AsyncBooking AsyncBadgeTouchPutBooking;

        delegate void AsyncCloseHandler();
        AsyncCloseHandler AsyncClose;

        public Engine(AppContext context, String url, String auth, String proxyUrl, String proxyUser, String proxyPwd,
            int pollingTimeout, int pingTimeout, int alertOfflineThreshold, int rebootOfflineThreshold)
        {
            Stopwatch startupWatch = Stopwatch.StartNew();
            log.Info("Initialize engine...");
            this.m_context = context;
            this.m_url = url;
            this.m_auth = auth;
            this.m_proxyUrl = proxyUrl;
            this.m_proxyUser = proxyUser;
            this.m_proxyPwd = proxyPwd;

            this.m_pollingTimeout = pollingTimeout > 0 ? (pollingTimeout * 1000) : (DEF_POLLING_TIMEOUT_SECONDS * 1000);
            log.Info(String.Format("PollingTimeout: {0} seconds", (m_pollingTimeout / 1000)));
            this.m_pingTimeout = pingTimeout > 0 ? (pingTimeout * 1000) : 0;
            log.Info(String.Format("PingTimeout: {0} seconds", (m_pingTimeout / 1000)));
            this.m_alertOfflineThreshold = alertOfflineThreshold;
            log.Info(String.Format("AlertOfflineThreshold: {0} minutes", m_alertOfflineThreshold));
            this.m_rebootOfflineThreshold = rebootOfflineThreshold;
            log.Info(String.Format("RebootOfflineThreshold: {0} minutes", m_rebootOfflineThreshold));
            m_syncTimePollingCycles = PM.SyncTimePollingCycle > 0 ? PM.SyncTimePollingCycle : DEF_SYNC_TIME_POLLING_CYCLE;
            log.Info(String.Format("SyncTimePollingCycle: {0} cycles", m_syncTimePollingCycles));
            m_initialNetworkWarmupUntil = DateTime.Now.AddSeconds(DEF_INITIAL_NETWORK_WARMUP_SECONDS);
            log.Info(String.Format("InitialNetworkWarmup: {0} seconds", DEF_INITIAL_NETWORK_WARMUP_SECONDS));

            // Initialize proxy
            if (this.m_proxyUrl != null)
            {
                m_proxy = new WebProxy();
                m_proxy.Address = new Uri(m_proxyUrl);
                m_proxy.Credentials = new NetworkCredential(m_proxyUser, proxyPwd);
                log.Info(String.Format("ProxyUrl: {0} ProxyUser: {1}", m_proxyUrl, m_proxyUser));
            }

            // Power state
            //bool powerPluggedIn = SystemPower.ACPowerPluggedIn();

            // Create DAO instance
            m_bookingDao = new BookingDAO(m_context.DB.GetCommand());
            m_eventDao = new EventDAO(m_context.DB.GetCommand());
            m_carDao = new CarDAO(m_context.DB.GetCommand());

            // Create instance to key distributor interface
            m_kd = KDLib.GetInstance();

            m_kd.OnKeyNotFound += new KDEventHandler(m_kd_OnKeyNotFound);
            m_kd.OnGetKey += new KDEventHandler(m_kd_OnGetKey);
            m_kd.OnGotKey += new KDEventHandler(m_kd_OnGotKey);
            m_kd.OnGettingKey += new KDWaitEventHandler(m_kd_OnGettingKey);
            m_kd.OnGetWaitingDoor += new KDWaitEventHandler(m_kd_OnGetWaitingDoor);
            m_kd.OnAbortGetKey += new KDEventHandler(m_kd_OnAbortGetKey);
            m_kd.OnCommitGetKey += new KDEventHandler(m_kd_OnCommitGetKey);
            m_kd.OnKeyAlreadyPresent += new KDEventHandler(m_kd_OnKeyAlreadyPresent);
            m_kd.OnPutKey += new KDEventHandler(m_kd_OnPutKey);
            m_kd.OnPutinKey += new KDEventHandler(m_kd_OnPutinKey);
            m_kd.OnPuttingKey += new KDWaitEventHandler(m_kd_OnPuttingKey);
            m_kd.OnPutWaitingDoor += new KDWaitEventHandler(m_kd_OnPutWaitingDoor);
            m_kd.OnAbortPutKey += new KDEventHandler(m_kd_OnAbortPutKey);
            m_kd.OnCommitPutKey += new KDEventHandler(m_kd_OnCommitPutKey);
            m_kd.OnDoorClosed += new EventHandler(m_kd_OnDoorClosed);

            m_kd.OnReader += new KDReaderEventHandler(m_kd_OnReader);

            m_kd.OnPowerState += new KDPowerStateEventHandler(m_kd_OnPowerState);
            m_kd.OnBatteryState += new KDBatteryStateEventHandler(m_kd_OnBatteryState);
            if (!m_kd.Initialize(PM.SafetyIfobSeconds, PM.SafetyDoorSeconds))
            {
                String msg = "Cannot read key distributor basic info";
                log.Fatal(msg);
                throw new Exception(msg);
            }
            log.Info(String.Format("KD initialize done. ElapsedMs: {0}", startupWatch.ElapsedMilliseconds));
            context.m_kdid = m_kd.GetDeviceId();
            log.Info("KDID: " + context.m_kdid);

            // Create instance to KDMaintenance web service
            m_kdm = new kdMaintenance();
            m_kdm.Proxy = m_proxy;

            // Create instance to CCS web service interface
            m_ccs = new CCSInterface(m_url, m_auth, this.m_proxy);
            log.Info(String.Format("CCSUrl: {0}", m_url));

            // Create instance to presentation
            long uiBootstrapStartedMs = startupWatch.ElapsedMilliseconds;
            m_appForm = new AppForm();
            m_appForm.Closing += new System.ComponentModel.CancelEventHandler(m_appForm_Closing);
            m_appForm.Culture = context.Culture;
            m_pnrBody = new PnrBody();
            m_pnrBody.AbortTimeout = m_abortTimeout;
            m_pnrBody.PnrEntered += new PnrBody.PnrEventHandler(pnrBody_PnrEntered);
            m_pnrBody.PnrAborted += new EventHandler(m_pnrBody_PnrAborted);
            m_homeBody = new HomeBody();
            m_homeBody.HomePressed += new EventHandler(homeBody_HomePressed);
            m_homeBody.OnCultureSelected += new HomeBody.CultureEventHandler(m_homeBody_OnCultureSelected);
            m_summaryBody = new SummaryBody();
            m_summaryBody.AbortTimeout = m_abortTimeout;
            m_summaryBody.OnProceed += new EventHandler(m_summaryBody_OnProceed);
            m_summaryBody.OnReset += new EventHandler(m_summaryBody_OnReset);
            m_summaryBody.OnAborted += new EventHandler(m_summaryBody_OnAborted);
            m_gettingKeyBody = new GettingKeyBody();
            m_puttingKeyBody = new PuttingKeyBody();
            m_gotKeyBody = new GotKeyBody();
            m_putinKeyBody = new PutinKeyBody();
            m_kmBody = new KmBody();
            m_kmBody.AbortTimeout = m_abortTimeout;
            m_kmBody.KmEntered += new KmBody.KmEventHandler(m_kmBody_KmEntered);
            m_kmBody.KmAborted += new EventHandler(m_kmBody_KmAborted);
            m_fuelBody = new FuelBody();
            m_fuelBody.AbortTimeout = m_abortTimeout;
            m_fuelBody.FuelEntered += new FuelBody.FuelEventHandler(m_fuelBody_FuelEntered);
            m_fuelBody.FuelAborted += new EventHandler(m_fuelBody_FuelAborted);
            m_overallBody = new OverallBody();
            m_overallBody.AbortTimeout = m_abortTimeout;
            m_overallBody.OverallEntered += new OverallBody.OverallEventHandler(m_overallBody_OverallEntered);
            m_overallBody.OverallAborted += new EventHandler(m_overallBody_OverallAborted);
            m_cleannessBody = new CleannessBody();
            m_cleannessBody.AbortTimeout = m_abortTimeout;
            m_cleannessBody.CleannessEntered += new CleannessBody.CleannessEventHandler(m_cleannessBody_CleannessEntered);
            m_cleannessBody.CleannessAborted += new EventHandler(m_cleannessBody_CleannessAborted);
            m_slotBody = new SlotBody();
            m_slotBody.AbortTimeout = m_abortTimeout;
            m_slotBody.SlotEntered += new SlotBody.SlotEventHandler(m_slotBody_SlotEntered);
            m_slotBody.SlotAborted += new EventHandler(m_slotBody_SlotAborted);
            m_reportBody = new ReportBody();
            m_reportBody.AbortTimeout = m_abortTimeout;
            m_reportBody.OnProceed += new EventHandler(m_reportBody_OnProceed);
            m_reportBody.OnReset += new EventHandler(m_reportBody_OnReset);
            m_reportBody.OnAborted += new EventHandler(m_reportBody_OnAborted);
            log.Info(String.Format("UI bootstrap done. ElapsedMs: {0}", startupWatch.ElapsedMilliseconds - uiBootstrapStartedMs));

            AsyncShowHome = new AsyncRefreshHandler(ShowHome);
            AsyncEnterExitCode = new AsyncRefreshHandler(EnterExitCode);
            AsyncBadgeTouchFailed = new AsyncRefreshHandler(BadgeTouchFailed);
            AsyncBadgeTouchTooSoon = new AsyncGetProblems(BadgeTouchGetTooSoon);
            AsyncBadgeTouchTooLate = new AsyncGetProblems(BadgeTouchGetTooLate);
            AsyncBadgeTouchGetBooking = new AsyncBooking(BadgeTouchGetBooking);
            AsyncBadgeTouchPutBooking = new AsyncBooking(BadgeTouchPutBooking);

            AsyncClose = new AsyncCloseHandler(Close);

            // Sounds
            m_keybeepSound = Util.BuildPath(App.AppContext.AppDir, PM.Sounds.Folder, PM.Sounds.Items["keybeep"].FileName);
            m_pnrBody.KeybeepSound = m_keybeepSound;
            m_kmBody.KeybeepSound = m_keybeepSound;
            m_slotBody.KeybeepSound = m_keybeepSound;

            m_opendoorSound = Util.BuildPath(App.AppContext.AppDir, PM.Sounds.Folder, PM.Sounds.Items["opendoor"].FileName);

            // Synchronize system time in background after initial warmup: required, but must not block startup/UI.
            QueueInitialSyncSystemTime();

            // Initialize lastUptime check
            m_lastOnlineUptime = DateTime.Now;

            // Start polling thread to retrieve data from CCS backend
            StartPolling();

            // Start timing thread to update datetime
            OnTiming += new EventHandler(Engine_UpdateTime);
            StartTiming();

            // Initialize upgrade context
            if (context.Profile.Upgrade != null && context.Profile.Upgrade.Enabled)
            {
                m_upgrade = new Upgrade(m_kdm,
                    context.UpgradeFolder,
                    context.Props.UpgradeUrl,
                    context.Profile.Upgrade.Service.Timeout);

                m_upgradeBody = new UpgradeBody();
                m_upgrade.BeforeDownload += new Upgrade.BeforeDownloadHandler(m_upgrade_BeforeDownload);
                m_upgrade.AfterDownload += new Upgrade.AfterDownloadHandler(m_upgrade_AfterDownload);
                m_upgrade.WhileDownload += new Upgrade.WhileDownloadHandler(m_upgrade_WhileDownload);

                m_upgradeTimeFrom = context.Profile.Upgrade.StartAt;
                if (m_upgradeTimeFrom != DateTime.MinValue)
                {
                    Random rnd = new Random();
                    int minutes = rnd.Next(0, context.Profile.Upgrade.StartWithinMinutes / 2);
                    m_upgradeTimeTo = m_upgradeTimeFrom.AddMinutes(context.Profile.Upgrade.StartWithinMinutes);
                    m_upgradeTimeFrom = m_upgradeTimeFrom.AddMinutes(minutes);
                }
                log.Info(String.Format("Upgrade start everydays from {0} to {1}", m_upgradeTimeFrom.ToShortTimeString(), m_upgradeTimeTo.ToShortTimeString()));
                StartUpgrading();
            }

            log.Info(String.Format("Engine initialize done. TotalElapsedMs: {0}", startupWatch.ElapsedMilliseconds));
        }

        void Close()
        {
            m_appForm.Close();
        }

        void m_appForm_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Stop();
        }

        public void Run()
        {
            log.Info("Engine running");
            ShowHome();
            m_appForm.ShowDialog();
        }

        public void Stop()
        {
            log.Info("Engine stopping");
            StopPolling();
            StopTiming();
            StopUpgrading();
            m_kd.Uninitialize();
            log.Info("Engine stopped");
        }

        void SyncSystemTime()
        {
            if (IsNetworkBackoffActive())
                return;

            lock (m_lockSyncTime)
            {
                if (m_syncTimeInProgress)
                    return;
                m_syncTimeInProgress = true;
            }
            try
            {
                log.Info("SyncSystemTime");
                int startedTick = Environment.TickCount;
                DateTime dtime = m_ccs.GetServerTime();
                SystemInfo.SetSystemTime(dtime);
                int elapsedMs = Environment.TickCount - startedTick;
                if (elapsedMs < 0)
                    elapsedMs = 0;

                // Avoid false "offline reboot" after large clock jumps due to time synchronization.
                m_lastOnlineUptime = DateTime.Now;
                m_rebootBecauseOffline = false;

                log.Info(String.Format("SyncSystemTime done. ServerTime: {0} ElapsedMs: {1}", dtime, elapsedMs));
                UpdateOnlineState(true);
                RegisterNetworkSuccess();
            }
            catch (Exception ex)
            {
                String str = String.Format("Failed to synchronize system time");
                if (IsConnectivityFailure(ex))
                {
                    log.Warn(str + " (connectivity)");
                    RegisterNetworkFailure();
                    LogNetworkDiagnostics(ex);
                }
                else
                    log.Warn(str, ex);
                UpdateOnlineState(false);
                SignalException(ex, str);
            }
            finally
            {
                lock (m_lockSyncTime)
                {
                    m_syncTimeInProgress = false;
                }
            }
        }

        void QueueInitialSyncSystemTime()
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                int waitMs = GetInitialWarmupRemainingMs();
                if (waitMs > 0)
                    Thread.Sleep(waitMs);

                SyncSystemTime();
            });
        }

        void UpdateOnlineState(bool isOnline)
        {
            SafeBeginInvoke((AsyncRefreshHandler)delegate
            {
                m_appForm.UpdateOnlineState(isOnline);
            });
        }

        private void SafeBeginInvoke(AsyncRefreshHandler action)
        {
            try
            {
                if (m_appForm == null || m_appForm.IsDisposed)
                    return;

                if (m_appForm.InvokeRequired)
                    m_appForm.BeginInvoke(action);
                else
                    action();
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void SafeBeginInvoke(Delegate action, params object[] args)
        {
            try
            {
                if (m_appForm == null || m_appForm.IsDisposed)
                    return;

                if (m_appForm.InvokeRequired)
                    m_appForm.BeginInvoke(action, args);
                else
                    action.DynamicInvoke(args);
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        void SendLog()
        {
            string[] names = Directory.GetFiles(m_context.AppDir, "ccskd.log.*");
            if (names.Length == 0)
                return;

            string[] fns = new string[Math.Min(names.Length, 5)];
            for (int i = 0; i < fns.Length; i++)
                fns[i] = names[i];

            try
            {
                foreach (string fn in fns)
                {
                    try
                    {
                        using (ZipFile zip = new ZipFile())
                        {
                            zip.AddFile(fn);
                            using (MemoryStream ms = new MemoryStream())
                            {
                                zip.Save(ms);
                                byte[] data = ms.ToArray();
                                if (m_kdm.UploadLog(data,
                                    Path.ChangeExtension(Path.GetFileName(fn).Replace('.', '-'), "zip"),
                                    m_context.Profile.Info.Client,
                                    m_context.m_kdid,
                                    m_context.AppMajorVersion,
                                    m_context.AppMinorVersion))

                                //commento per eliminazione log in qualunque caso
                                {
                                    //    File.Delete(fn);
                                }
                            }
                        }
                        File.Delete(fn);
                    }
                    catch (Exception ex)
                    {
                        //Delete log on error
                        try
                        {
                            DateTime dtNow = DateTime.Now;

                            string logTd = "ccskd.log." + dtNow.ToString("yyyy-MM-dd");
                            string logYd = "ccskd.log." + dtNow.AddDays(-1).ToString("yyyy-MM-dd");
                            string logYd1 = "ccskd.log." + dtNow.AddDays(-2).ToString("yyyy-MM-dd");

                            string logName = Path.GetFileName(fn);

                            if (!logName.Equals(logTd) && !logName.Equals(logYd) && !logName.Equals(logYd1))
                            {
                                File.Delete(fn);
                                log.Error(String.Format("Delete Log ", fn));
                            }
                            else
                            {
                                log.Error("Log " + logName + " non elimino");
                            }
                        }
                        catch
                        {
                            File.Delete(fn);
                            log.Error(String.Format("SendLog error for file {0}", fn), ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("SendLog error for file " + ex);
            }
        }

        void SendPing()
        {
            if (IsNetworkBackoffActive())
                return;

            try
            {
                m_ccs.Ping();
                UpdateOnlineState(true);
                RegisterNetworkSuccess();
            }
            catch (Exception ex)
            {
                UpdateOnlineState(false);
                if (IsConnectivityFailure(ex))
                {
                    log.Warn("Ping failed (connectivity)");
                    RegisterNetworkFailure();
                    LogNetworkDiagnostics(ex);
                }
                else
                    log.Warn("Ping failed", ex);
            }
        }

        void SendPingFromUiNonBlocking()
        {
            if (Interlocked.CompareExchange(ref m_uiPingInProgress, 1, 0) != 0)
                return;

            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    SendPing();
                }
                finally
                {
                    Interlocked.Exchange(ref m_uiPingInProgress, 0);
                }
            });
        }

        void UpdateLastOnlineUptime()
        {
            int backoffSeconds = GetNetworkBackoffRemainingSeconds();
            if (backoffSeconds > 0)
            {
                string msg = String.Format("Rete non disponibile, nuovo tentativo tra {0}s", backoffSeconds);
                SafeBeginInvoke((AsyncRefreshHandler)delegate
                {
                    m_appForm.UpdateLastUptime(true, msg);
                });
                return;
            }

            TimeSpan diff = DateTime.Now.Subtract(m_lastOnlineUptime);
            if (diff.TotalMinutes < 0 || diff.TotalDays > 1)
            {
                m_lastOnlineUptime = DateTime.Now;
                diff = TimeSpan.Zero;
            }

            // reboot offline threshold
            m_rebootBecauseOffline = m_rebootOfflineThreshold > 0 && diff.TotalMinutes > m_rebootOfflineThreshold ? true : false;

            // alert offline threshold
            if (m_alertOfflineThreshold > 0)
            {
                bool showAlert = false;
                string message = String.Empty;
                if (diff.TotalMinutes > m_alertOfflineThreshold)
                {
                    showAlert = true;
                    if (diff.Days > 1)
                        message = ResMan.GetString("LastUptimeDays", (int)diff.TotalDays);
                    else if (diff.Days == 1)
                        message = ResMan.GetString("LastUptimeOneDay");
                    else if (diff.Hours >= 2)
                        message = ResMan.GetString("LastUptimeHours", (int)diff.TotalHours);
                    else
                        message = ResMan.GetString("LastUptimeMinutes", (int)diff.TotalMinutes);
                }
                SafeBeginInvoke((AsyncRefreshHandler)delegate
                {
                    m_appForm.UpdateLastUptime(showAlert, message);
                });
            }
        }

        void SignalException(Exception ex, String msg)
        {
            if (IsConnectivityFailure(ex))
            {
                log.Warn(String.Format("Skip SignalException due to connectivity failure: {0}", msg));
                return;
            }

            lock (m_lockSignalException)
            {
                TimeSpan elapsed = DateTime.Now - m_lastSignalExceptionAt;
                if (elapsed.TotalSeconds < 60)
                    return;
                m_lastSignalExceptionAt = DateTime.Now;
            }

            try
            {
                m_ccs.SignalException(m_context.m_kdid, DateTime.Now, ex.GetType().ToString(), msg);
            }
            catch (Exception)
            {
                log.Warn(String.Format("Cannot signal exception: {0}", msg));
            }
        }

        private static bool IsConnectivityFailure(Exception ex)
        {
            Exception curr = ex;
            while (curr != null)
            {
                if (curr is WebException || curr is SocketException)
                    return true;

                if (!String.IsNullOrEmpty(curr.Message) &&
                    (curr.Message.IndexOf("ProxySocketException", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     curr.Message.IndexOf("WSACancelBlockingCall", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     curr.Message.IndexOf("Socket error 10004", StringComparison.OrdinalIgnoreCase) >= 0))
                    return true;

                curr = curr.InnerException;
            }

            return false;
        }

        private bool IsNetworkBackoffActive()
        {
            lock (m_lockNetworkBackoff)
            {
                return DateTime.Now < m_networkBackoffUntil;
            }
        }

        private bool IsInitialNetworkWarmupActive()
        {
            return DateTime.Now < m_initialNetworkWarmupUntil;
        }

        private int GetInitialWarmupRemainingMs()
        {
            if (!IsInitialNetworkWarmupActive())
                return 0;

            TimeSpan remaining = m_initialNetworkWarmupUntil - DateTime.Now;
            int ms = (int)remaining.TotalMilliseconds;
            return ms > 0 ? ms : 0;
        }

        private int GetNetworkBackoffRemainingSeconds()
        {
            lock (m_lockNetworkBackoff)
            {
                if (DateTime.Now >= m_networkBackoffUntil)
                    return 0;

                TimeSpan remaining = m_networkBackoffUntil - DateTime.Now;
                int seconds = (int)Math.Ceiling(remaining.TotalSeconds);
                return seconds > 0 ? seconds : 0;
            }
        }

        private void RegisterNetworkFailure()
        {
            lock (m_lockNetworkBackoff)
            {
                m_networkFailureCount++;

                int backoffSeconds = 15;
                if (m_networkFailureCount >= 3)
                    backoffSeconds = 30;
                if (m_networkFailureCount >= 6)
                    backoffSeconds = 60;
                if (m_networkFailureCount >= 10)
                    backoffSeconds = 120;

                m_networkBackoffUntil = DateTime.Now.AddSeconds(backoffSeconds);
            }
            UpdateLastOnlineUptime();
        }

        private void RegisterNetworkSuccess()
        {
            lock (m_lockNetworkBackoff)
            {
                m_networkFailureCount = 0;
                m_networkBackoffUntil = DateTime.MinValue;
            }
            UpdateLastOnlineUptime();
        }

        private void LogNetworkDiagnostics(Exception ex)
        {
            lock (m_lockNetworkBackoff)
            {
                if ((DateTime.Now - m_lastNetworkDiagAt).TotalSeconds < 120)
                    return;
                m_lastNetworkDiagAt = DateTime.Now;
            }

            try
            {
                Uri uri = new Uri(m_url);
                string proxyInfo = (m_proxy != null && m_proxy.Address != null) ? m_proxy.Address.ToString() : "none";
                log.Warn(String.Format("Network diag: host={0}, port={1}, proxy={2}, err={3}",
                    uri.Host, uri.Port > 0 ? uri.Port.ToString() : "443", proxyInfo, ex.Message));

                try
                {
                    IPHostEntry he = Dns.GetHostEntry(uri.Host);
                    string ipList = String.Empty;
                    if (he != null && he.AddressList != null)
                    {
                        for (int i = 0; i < he.AddressList.Length && i < 3; i++)
                        {
                            if (i > 0) ipList += ",";
                            ipList += he.AddressList[i].ToString();
                        }
                    }
                    log.Warn("Network diag DNS: " + (String.IsNullOrEmpty(ipList) ? "no-address" : ipList));
                }
                catch (Exception dex)
                {
                    log.Warn("Network diag DNS failed: " + dex.Message);
                }
            }
            catch
            {
            }
        }

        void ShowHome()
        {
            if (m_rebootBecauseOffline)
            {
                log.Info("Reboot because offline");
                m_context.RebootAfterExit = true;
                m_isUpgradeTime = false;
                m_eventIdle.Set();
                m_appForm.Close();
                return;
            }

            m_kd.OnTamper -= new KDTamperEventHandler(m_kd_OnTamper);
            m_kd.OnTamper += new KDTamperEventHandler(m_kd_OnTamper);
            m_kd.OnReader -= new KDReaderEventHandler(m_kd_OnReader);
            m_kd.OnReader += new KDReaderEventHandler(m_kd_OnReader);
            m_eventIdle.Set();
            // from now reboot when fatal error
            m_context.Profile.OnError = emate.efc.xml.efcType.ONERROR.REBOOT;
            m_appForm.SetBody(m_homeBody);
            SendPingFromUiNonBlocking();
        }

        void Engine_PnrTick(object sender, EventArgs e)
        {
            m_pnrBody.OneTick();
        }

        void Engine_UpdateTime(object sender, EventArgs e)
        {
            m_appForm.BeginInvoke((AsyncRefreshHandler)delegate
            {
                m_appForm.UpdateTime();
            });
        }

        void Engine_SafetyDoorSound(object sender, EventArgs e)
        {
            m_safetyDoorSoundCount++;
            if (PM.SafetyDoorSoundSeconds > 0 && m_safetyDoorSoundCount > PM.SafetyDoorSoundSeconds)
                return;
            Sound.PlayFilenameSound(m_opendoorSound);
        }

        void m_homeBody_OnCultureSelected(object sender, HomeBody.CultureEventArgs args)
        {
            m_context.ChangeCulture(args.Culture);
        }

        void homeBody_HomePressed(object sender, EventArgs e)
        {
            m_kd.OnTamper -= new KDTamperEventHandler(m_kd_OnTamper);
            m_homeBody.HomePressed -= new EventHandler(homeBody_HomePressed);
            m_kd.OnReader -= new KDReaderEventHandler(m_kd_OnReader);

            if (m_eventIdle.WaitOne())
            {
                PollNow();

                Cursor.Current = Cursors.WaitCursor;
                m_appForm.Wait(m_homeDelay);
                Cursor.Current = Cursors.Default;

                m_pnrBody.PnrEnter();
                m_appForm.SetBody(m_pnrBody);
                OnTiming += new EventHandler(Engine_PnrTick);
            }

            m_kd.OnReader += new KDReaderEventHandler(m_kd_OnReader);
            m_homeBody.HomePressed += new EventHandler(homeBody_HomePressed);
        }

        void m_pnrBody_PnrAborted(object sender, EventArgs e)
        {
            OnTiming -= new EventHandler(Engine_PnrTick);
            SafeBeginInvoke(AsyncShowHome);
        }

        void pnrBody_PnrEntered(object sender, PnrBody.PnrEventArgs args)
        {
            if (args.State == PnrBody.PnrState.PASSWORD)
            {
                if (args.PNR.Equals(PM.ExitCode))
                {
                    log.Info("System after exit");
                    m_isUpgradeTime = false;
                    m_eventIdle.Set();
                    m_appForm.Close();
                }
                else if (args.PNR.Equals(PM.RebootCode))
                {
                    log.Info("Reboot after exit");
                    m_context.RebootAfterExit = true;
                    m_isUpgradeTime = false;
                    m_eventIdle.Set();
                    m_appForm.Close();
                }
                else if (args.PNR.Equals(PM.FaultCode))
                {
                    log.Info("Fault before exit");
                    m_isUpgradeTime = false;
                    m_kd.UnlockFaultSlots();
                    m_eventIdle.Set();
                }
                return;
            }

            OnTiming -= new EventHandler(Engine_PnrTick);
            BookingRowCols bookingRow = null;
            lock (m_lockDB)
            {
                bookingRow = m_bookingDao.SelectByPnr(args.PNR);
            }
            if (bookingRow == null)
            {
                string pnrCall = "PNR";
                m_pnrBody.PnrFailed(pnrCall);
                OnTiming += new EventHandler(Engine_PnrTick);
            }
            else
            {
                Booking.OPERATION op = (Booking.OPERATION)Enum.Parse(typeof(Booking.OPERATION), bookingRow.Operation.AsString, true);
                if (op == Booking.OPERATION.GET)
                {
                    DateTime now = DateTime.Now;
                    if (now < bookingRow.DtFrom.AsDateTime)
                        GetTooSoon(now, bookingRow.DtFrom.AsDateTime);
                    else if (now > bookingRow.DtTo.AsDateTime)
                        GetTooLate(now, bookingRow.DtTo.AsDateTime);
                    else
                    {
                        m_kd.OnReader -= new KDReaderEventHandler(m_kd_OnReader);
                        GetCar(bookingRow);
                    }
                }
                else if (op == Booking.OPERATION.PUT)
                {
                    m_kd.OnReader -= new KDReaderEventHandler(m_kd_OnReader);
                    PutCar(bookingRow);
                }
                else
                {
                    m_pnrBody.PnrEnter();
                    OnTiming += new EventHandler(Engine_PnrTick);
                }
            }
        }

        void m_kd_OnDoorClosed(object sender, EventArgs e)
        {
            OnTiming -= new EventHandler(Engine_SafetyDoorSound);

            // removing NotifyUnclosedDoor EventHandler is a little bit complicated 
            // because anonymous delegate 
            foreach (Delegate d in OnTiming.GetInvocationList())
            {
                if (d.Method.Name.Contains("<NotifyUnclosedDoor>"))
                    OnTiming -= (EventHandler)(d);
            }

            SafeBeginInvoke(AsyncShowHome);
        }

        void m_kd_OnReader(object sender, string idbadge)
        {
            if (!string.IsNullOrEmpty(idbadge))
            {
                try
                {
                    OnTiming -= new EventHandler(Engine_PnrTick);
                    m_kd.OnTamper -= new KDTamperEventHandler(m_kd_OnTamper);
                    m_homeBody.HomePressed -= new EventHandler(homeBody_HomePressed);
                    m_kd.OnReader -= new KDReaderEventHandler(m_kd_OnReader);

                    BookingRowCols bookingRow = null;
                    bookingRow = m_bookingDao.SelectByIdBadge(idbadge);

                    if (bookingRow == null)
                    {
                        log.Debug("m_kd_OnReader - bookingRow == null");

                        SafeBeginInvoke(AsyncBadgeTouchFailed);
                        OnTiming += new EventHandler(Engine_PnrTick);
                        m_kd.OnReader += new KDReaderEventHandler(m_kd_OnReader);
                    }
                    else
                    {
                        Booking.OPERATION op = (Booking.OPERATION)Enum.Parse(typeof(Booking.OPERATION), bookingRow.Operation.AsString, true);
                        if (op == Booking.OPERATION.GET)
                        {
                            log.Debug("m_kd_OnReader - op == Booking.OPERATION.GET");

                            DateTime now = DateTime.Now;
                            if (now < bookingRow.DtFrom.AsDateTime)
                                SafeBeginInvoke(AsyncBadgeTouchTooSoon, new object[] { now, bookingRow.DtFrom.AsDateTime });
                            //GetTooSoon(now, bookingRow.DtFrom.AsDateTime);
                            else if (now > bookingRow.DtTo.AsDateTime)
                                SafeBeginInvoke(AsyncBadgeTouchTooLate, new object[] { now, bookingRow.DtFrom.AsDateTime });
                            //GetTooLate(now, bookingRow.DtTo.AsDateTime);
                            else
                                SafeBeginInvoke(AsyncBadgeTouchGetBooking, new object[] { bookingRow });
                            //GetCar(bookingRow);
                        }
                        else if (op == Booking.OPERATION.PUT)
                        {
                            log.Debug("m_kd_OnReader - op == Booking.OPERATION.PUT");

                            SafeBeginInvoke(AsyncBadgeTouchPutBooking, new object[] { bookingRow });
                            //PutCar(bookingRow);
                        }
                        else
                        {
                            m_pnrBody.PnrEnter();
                            OnTiming += new EventHandler(Engine_PnrTick);
                            m_kd.OnReader += new KDReaderEventHandler(m_kd_OnReader);
                        }
                    }

                    m_homeBody.HomePressed += new EventHandler(homeBody_HomePressed);
                }
                catch (Exception ex)
                {
                    String msg = "m_kd_OnReader failed.";
                    log.Error(msg, ex);

                    m_homeBody.HomePressed += new EventHandler(homeBody_HomePressed);
                    m_kd.OnReader += new KDReaderEventHandler(m_kd_OnReader);
                }
            }
        }

        void m_kd_OnBatteryState(object sender, KDBatteryStateEventArgs args)
        {
            m_appForm.BeginInvoke((AsyncRefreshHandler)delegate
            {
                m_appForm.UpdateBatteryState(args.State);
            });
        }

        void m_kd_OnPowerState(object sender, KDPowerStateEventArgs args)
        {
            m_appForm.BeginInvoke((AsyncRefreshHandler)delegate
            {
                m_appForm.UpdatePowerState(args.State);
            });
        }

        void m_kd_OnTamper(object sender, KDTamperEventArgs args)
        {
            if (args.State == KDTamperState.Open)
            {
                m_kd.OnTamper -= new KDTamperEventHandler(m_kd_OnTamper);
                SafeBeginInvoke(AsyncEnterExitCode);
            }
        }

        void BadgeTouchFailed()
        {
            OnTiming -= new EventHandler(Engine_PnrTick);

            m_pnrBody.PnrFailed("");
            m_appForm.SetBody(m_pnrBody);
            OnTiming += new EventHandler(Engine_PnrTick);
        }

        void BadgeTouchGetTooSoon(DateTime now, DateTime dtime)
        {
            TooSoonBody tooSoonBody = new TooSoonBody(now, dtime, m_context.Culture);
            Cursor.Current = Cursors.Default;
            m_appForm.SetBody(tooSoonBody);
            m_appForm.Wait(m_tooSoonDelay);
            ShowHome();
        }

        void BadgeTouchGetTooLate(DateTime now, DateTime dtime)
        {
            TooLateBody tooLateBody = new TooLateBody(now, dtime, m_context.Culture);
            Cursor.Current = Cursors.Default;
            m_appForm.SetBody(tooLateBody);
            m_appForm.Wait(m_tooLateDelay);
            ShowHome();
        }

        void BadgeTouchGetBooking(BookingRowCols bookingRow)
        {
            try
            {
                CarRowCols carRow = null;
                lock (m_lockDB)
                {
                    log.Info(String.Format("GetCar: {0}", bookingRow.Plate.AsString));
                    carRow = m_carDao.Get(bookingRow.Plate.AsString);
                }
                if (carRow != null)
                {
                    m_summaryBody.SetKm(carRow.Mile.AsInt);
                    m_summaryBody.SetFuelQuantity((FuelQuantity)Enum.Parse(typeof(FuelQuantity), carRow.Fuel.AsString, true));
                    m_summaryBody.SetOverall((VehicleStatus)Enum.Parse(typeof(VehicleStatus), carRow.Status.AsString, true));
                    m_summaryBody.SetCleanness((VehicleCleanness)Enum.Parse(typeof(VehicleCleanness), carRow.Cleanness.AsString, true));
                    m_summaryBody.SetSlot(carRow.Slot.AsString);
                    m_appForm.Tag = bookingRow;
                    m_appForm.SetBody(m_summaryBody);
                    OnTiming += new EventHandler(Engine_SummaryTick);
                }
                else
                {
                    WaitingBody waitingBody = new WaitingBody();
                    m_appForm.SetBody(waitingBody);
                    Cursor.Current = Cursors.WaitCursor;

                    m_kd.GetKey(bookingRow.Ifob.AsString, bookingRow);
                }
            }
            catch (Exception ex)
            {
                String msg = "GetCar failed.";
                log.Error(msg, ex);
                SignalException(ex, msg);
            }
        }

        void BadgeTouchPutBooking(BookingRowCols bookingRow)
        {
            try
            {
                PutIntroBody putIntroBody = new PutIntroBody();
                m_appForm.SetBody(putIntroBody);
                m_appForm.Wait(m_putIntroDelay);
                m_appForm.Tag = bookingRow;
                ShowKm();
            }
            catch (Exception ex)
            {
                String msg = "PutCar failed.";
                log.Error(msg, ex);
                SignalException(ex, msg);
            }
        }

        void EnterExitCode()
        {
            OnTiming -= new EventHandler(Engine_PnrTick);
            m_pnrBody.PnrPassword();
            m_appForm.SetBody(m_pnrBody);
            OnTiming += new EventHandler(Engine_PnrTick);
        }

        void GetTooSoon(DateTime now, DateTime dtime)
        {
            TooSoonBody tooSoonBody = new TooSoonBody(now, dtime, m_context.Culture);
            Cursor.Current = Cursors.Default;
            m_appForm.SetBody(tooSoonBody);
            m_appForm.Wait(m_tooSoonDelay);
            ShowHome();
        }

        void GetTooLate(DateTime now, DateTime dtime)
        {
            TooLateBody tooLateBody = new TooLateBody(now, dtime, m_context.Culture);
            Cursor.Current = Cursors.Default;
            m_appForm.SetBody(tooLateBody);
            m_appForm.Wait(m_tooLateDelay);
            ShowHome();
        }

        void SafetyDoorSound()
        {
            OnTiming -= new EventHandler(Engine_SafetyDoorSound);
            m_safetyDoorSoundCount = 0;
            OnTiming += new EventHandler(Engine_SafetyDoorSound);
        }

        void NotifyUnclosedDoor(BookingRowCols bookingRow)
        {
            if (PM.SafetyDoorNotifySeconds <= 0)
                return;

            EventHandler handler = null;

            m_safetyDoorNotifyCount = 0;
            OnTiming += handler = delegate(System.Object o, System.EventArgs e)
            {
                m_safetyDoorNotifyCount++;
                if (PM.SafetyDoorNotifySeconds > 0 && m_safetyDoorNotifyCount > PM.SafetyDoorNotifySeconds)
                {
                    ThreadPool.QueueUserWorkItem(delegate
                    {
                        try
                        {
                            m_ccs.Anomalies(String.Empty, bookingRow.Pnr.AsString, DateTime.Now, m_context.m_kdid, AnomalyType.UNCLOSEDDOOR);
                        }
                        catch (Exception ex)
                        {
                            String str = String.Format("Failed to notify unclosed door");
                            log.Warn(str, ex);
                            SignalException(ex, str);
                        }
                    });
                    OnTiming -= handler;
                }
            };
        }

        #region GetCar

        void GetCarCommit(BookingRowCols bookingRow, bool doorClosed)
        {
            DateTime dtime = DateTime.Now;

            lock (m_lockDB)
            {
                if (!m_bookingDao.PickupCar(bookingRow, dtime, doorClosed))
                {
                    // TODO: ???
                }
            }
            PushNow();

            if (doorClosed)
            {
                CommitGetBody commitGetBody = new CommitGetBody();
                m_appForm.SetBody(commitGetBody);
                m_appForm.Wait(m_byeDelay);
                ShowHome();
            }
            else
            {
                DoorUnclosedBody doorUnclosedBody = new DoorUnclosedBody();
                m_appForm.SetBody(doorUnclosedBody);
                // waiting for OnDoorClosed event
                SafetyDoorSound();
                NotifyUnclosedDoor(bookingRow);
            }
        }

        void GetCarAbort(BookingRowCols bookingRow, bool doorClosed)
        {
            if (doorClosed)
            {
                AbortGetBody abortGetBody = new AbortGetBody();
                m_appForm.SetBody(abortGetBody);
                m_appForm.Wait(m_byeDelay);
                ShowHome();
            }
            else
            {
                DoorUnclosedBody doorUnclosedBody = new DoorUnclosedBody();
                m_appForm.SetBody(doorUnclosedBody);
                // waiting for OnDoorClosed event
                SafetyDoorSound();
                NotifyUnclosedDoor(bookingRow);
            }
        }

        void m_kd_OnKeyNotFound(object sender, KDEventArgs args)
        {
            KeyNotFoundBody keyNotFoundBody = new KeyNotFoundBody();
            Cursor.Current = Cursors.Default;
            m_appForm.SetBody(keyNotFoundBody);
            m_appForm.Wait(m_keyNotFoundDelay);
            ShowHome();
        }

        void m_kd_OnAbortGetKey(object sender, KDEventArgs args)
        {
            GetCarAbort((BookingRowCols)args.Closure, args.DoorClosed);
        }

        void m_kd_OnCommitGetKey(object sender, KDEventArgs args)
        {
            GetCarCommit((BookingRowCols)args.Closure, args.DoorClosed);
        }

        void m_kd_OnGetWaitingDoor(object sender, KDWaitEventArgs args)
        {
            if (args.Milli % 1000 == 0)
                m_gotKeyBody.UpdateWait((args.Milli / 1000).ToString());
            m_appForm.DoEvents();
        }

        void m_kd_OnGotKey(object sender, KDEventArgs args)
        {
            m_appForm.SetBody(m_gotKeyBody);
        }

        void m_kd_OnGettingKey(object sender, KDWaitEventArgs args)
        {
            if (args.Milli % 1000 == 0)
                m_gettingKeyBody.UpdateWait((args.Milli / 1000).ToString());
            m_appForm.DoEvents();
        }

        void m_kd_OnGetKey(object sender, KDEventArgs args)
        {
            Cursor.Current = Cursors.Default;
            m_appForm.SetBody(m_gettingKeyBody);
        }

        void m_summaryBody_OnProceed(object sender, EventArgs e)
        {
            OnTiming -= new EventHandler(Engine_SummaryTick);

            WaitingBody waitingBody = new WaitingBody();
            m_appForm.SetBody(waitingBody);
            Cursor.Current = Cursors.WaitCursor;

            BookingRowCols bookingRow = (BookingRowCols)m_appForm.Tag;
            m_kd.GetKey(bookingRow.Ifob.AsString, bookingRow);
        }

        void m_summaryBody_OnReset(object sender, EventArgs e)
        {
            OnTiming -= new EventHandler(Engine_SummaryTick);
            SafeBeginInvoke(AsyncShowHome);
        }

        void m_summaryBody_OnAborted(object sender, EventArgs e)
        {
            OnTiming -= new EventHandler(Engine_SummaryTick);
            SafeBeginInvoke(AsyncShowHome);
        }

        void Engine_SummaryTick(object sender, EventArgs e)
        {
            m_summaryBody.OneTick();
        }

        void GetCar(BookingRowCols bookingRow)
        {
            try
            {
                CarRowCols carRow = null;
                lock (m_lockDB)
                {
                    log.Info(String.Format("GetCar: {0}", bookingRow.Plate.AsString));
                    carRow = m_carDao.Get(bookingRow.Plate.AsString);
                }
                if (carRow != null)
                {
                    m_summaryBody.SetKm(carRow.Mile.AsInt);
                    m_summaryBody.SetFuelQuantity((FuelQuantity)Enum.Parse(typeof(FuelQuantity), carRow.Fuel.AsString, true));
                    m_summaryBody.SetOverall((VehicleStatus)Enum.Parse(typeof(VehicleStatus), carRow.Status.AsString, true));
                    m_summaryBody.SetCleanness((VehicleCleanness)Enum.Parse(typeof(VehicleCleanness), carRow.Cleanness.AsString, true));
                    m_summaryBody.SetSlot(carRow.Slot.AsString);
                    m_appForm.Tag = bookingRow;
                    m_appForm.SetBody(m_summaryBody);
                    OnTiming += new EventHandler(Engine_SummaryTick);
                }
                else
                {
                    WaitingBody waitingBody = new WaitingBody();
                    m_appForm.SetBody(waitingBody);
                    Cursor.Current = Cursors.WaitCursor;

                    m_kd.GetKey(bookingRow.Ifob.AsString, bookingRow);
                }
            }
            catch (Exception ex)
            {
                String msg = "GetCar failed.";
                log.Error(msg, ex);
                SignalException(ex, msg);
            }
        }

        #endregion

        #region PutCar

        void PutCarCommit(BookingRowCols bookingRow, bool doorClosed)
        {
            DateTime dtime = DateTime.Now;

            lock (m_lockDB)
            {
                if (!m_bookingDao.ReturnCar(bookingRow, m_kmSelected, m_fuelSelected, m_overallSelected,
                    m_cleannessSelected, m_slotSelected, dtime, doorClosed))
                {
                    String str = String.Format("Failed commit ReturnCar. PNR: {0}", bookingRow.Pnr.AsString);
                    log.Warn(str);
                    SignalException(new ApplicationException(str), str);
                }
            }
            PushNow();

            // try to update car info
            try
            {
                lock (m_lockDB)
                {
                    m_carDao.Upsert(bookingRow.Plate.AsString, m_kmSelected, m_fuelSelected, m_overallSelected, m_cleannessSelected, m_slotSelected);
                }
            }
            catch (Exception ex)
            {
                String str = String.Format("Failed update car info. PLATE: {0}", bookingRow.Plate.AsString);
                log.Warn(str, ex);
                SignalException(ex, str);
            }

            if (doorClosed)
            {
                CommitGetBody commitGetBody = new CommitGetBody();
                m_appForm.SetBody(commitGetBody);
                m_appForm.Wait(m_byeDelay);
                ShowHome();
            }
            else
            {
                DoorUnclosedBody doorUnclosedBody = new DoorUnclosedBody();
                m_appForm.SetBody(doorUnclosedBody);
                // waiting for OnDoorClosed event
                SafetyDoorSound();
                NotifyUnclosedDoor(bookingRow);
            }
        }

        void PutCarAbort(BookingRowCols bookingRow, bool doorClosed)
        {
            if (doorClosed)
            {
                AbortPutBody abortPutBody = new AbortPutBody();
                m_appForm.SetBody(abortPutBody);
                m_appForm.Wait(m_byeDelay);
                ShowHome();
            }
            else
            {
                DoorUnclosedBody doorUnclosedBody = new DoorUnclosedBody();
                m_appForm.SetBody(doorUnclosedBody);
                // waiting for OnDoorClosed event
                SafetyDoorSound();
                NotifyUnclosedDoor(bookingRow);
            }
        }

        void m_kd_OnKeyAlreadyPresent(object sender, KDEventArgs args)
        {
            Cursor.Current = Cursors.Default;
            PutCarCommit((BookingRowCols)args.Closure, args.DoorClosed);
        }

        void m_kd_OnAbortPutKey(object sender, KDEventArgs args)
        {
            PutCarAbort((BookingRowCols)args.Closure, args.DoorClosed);
        }

        void m_kd_OnCommitPutKey(object sender, KDEventArgs args)
        {
            PutCarCommit((BookingRowCols)args.Closure, args.DoorClosed);
        }

        void m_kd_OnPutWaitingDoor(object sender, KDWaitEventArgs args)
        {
            if (args.Milli % 1000 == 0)
                m_putinKeyBody.UpdateWait((args.Milli / 1000).ToString());
            m_appForm.DoEvents();
        }

        void m_kd_OnPutinKey(object sender, KDEventArgs args)
        {
            m_appForm.SetBody(m_putinKeyBody);
        }

        void m_kd_OnPuttingKey(object sender, KDWaitEventArgs args)
        {
            if (args.Milli % 1000 == 0)
                m_puttingKeyBody.UpdateWait((args.Milli / 1000).ToString());
            m_appForm.DoEvents();
        }

        void m_kd_OnPutKey(object sender, KDEventArgs args)
        {
            Cursor.Current = Cursors.Default;
            m_appForm.SetBody(m_puttingKeyBody);
        }

        void m_reportBody_OnProceed(object sender, EventArgs e)
        {
            OnTiming -= new EventHandler(Engine_ReportTick);

            WaitingBody waitingBody = new WaitingBody();
            m_appForm.SetBody(waitingBody);
            Cursor.Current = Cursors.WaitCursor;

            BookingRowCols bookingRow = (BookingRowCols)m_appForm.Tag;
            m_kd.PutKey(bookingRow.Ifob.AsString, bookingRow);
        }

        void m_reportBody_OnReset(object sender, EventArgs e)
        {
            OnTiming -= new EventHandler(Engine_ReportTick);
            ShowKm();
        }

        void m_reportBody_OnAborted(object sender, EventArgs e)
        {
            OnTiming -= new EventHandler(Engine_ReportTick);
            SafeBeginInvoke(AsyncShowHome);
        }

        void Engine_ReportTick(object sender, EventArgs e)
        {
            m_reportBody.OneTick();
        }

        void m_slotBody_SlotEntered(object sender, SlotBody.SlotEventArgs args)
        {
            OnTiming -= new EventHandler(Engine_SlotTick);
            m_slotSelected = args.slot;

            m_reportBody.SetKm(m_kmSelected);
            m_reportBody.SetFuelQuantity(m_fuelSelected);
            m_reportBody.SetOverall(m_overallSelected);
            m_reportBody.SetCleanness(m_cleannessSelected);
            m_reportBody.SetSlot(m_slotSelected);
            m_appForm.SetBody(m_reportBody);
            OnTiming += new EventHandler(Engine_ReportTick);
        }

        void m_slotBody_SlotAborted(object sender, EventArgs e)
        {
            OnTiming -= new EventHandler(Engine_SlotTick);
            SafeBeginInvoke(AsyncShowHome);
        }

        void Engine_SlotTick(object sender, EventArgs e)
        {
            m_slotBody.OneTick();
        }

        void m_cleannessBody_CleannessEntered(object sender, CleannessOption.VehicleCleannessEventArgs args)
        {
            OnTiming -= new EventHandler(Engine_CleannessTick);
            m_cleannessSelected = args.vehicleCleanness;
            m_slotBody.SlotEnter();
            m_appForm.SetBody(m_slotBody);
            OnTiming += new EventHandler(Engine_SlotTick);
        }

        void m_cleannessBody_CleannessAborted(object sender, EventArgs e)
        {
            OnTiming -= new EventHandler(Engine_CleannessTick);
            SafeBeginInvoke(AsyncShowHome);
        }

        void Engine_CleannessTick(object sender, EventArgs e)
        {
            m_cleannessBody.OneTick();
        }

        void m_overallBody_OverallEntered(object sender, OverallOption.VehicleStatusEventArgs args)
        {
            OnTiming -= new EventHandler(Engine_OverallTick);
            m_overallSelected = args.vehicleStatus;
            m_appForm.SetBody(m_cleannessBody);
            OnTiming += new EventHandler(Engine_CleannessTick);
        }

        void m_overallBody_OverallAborted(object sender, EventArgs e)
        {
            OnTiming -= new EventHandler(Engine_OverallTick);
            SafeBeginInvoke(AsyncShowHome);
        }

        void Engine_OverallTick(object sender, EventArgs e)
        {
            m_overallBody.OneTick();
        }

        void m_fuelBody_FuelEntered(object sender, FuelOption.FuelQuantityEventArgs args)
        {
            OnTiming -= new EventHandler(Engine_FuelTick);
            m_fuelSelected = args.fuelQuantity;
            m_appForm.SetBody(m_overallBody);
            OnTiming += new EventHandler(Engine_OverallTick);
        }

        void m_fuelBody_FuelAborted(object sender, EventArgs e)
        {
            OnTiming -= new EventHandler(Engine_FuelTick);
            SafeBeginInvoke(AsyncShowHome);
        }

        void Engine_FuelTick(object sender, EventArgs e)
        {
            m_fuelBody.OneTick();
        }

        void m_kmBody_KmEntered(object sender, KmBody.KmEventArgs args)
        {
            OnTiming -= new EventHandler(Engine_KmTick);
            m_kmSelected = args.km;
            m_appForm.SetBody(m_fuelBody);
            OnTiming += new EventHandler(Engine_FuelTick);
        }

        void m_kmBody_KmAborted(object sender, EventArgs e)
        {
            OnTiming -= new EventHandler(Engine_KmTick);
            SafeBeginInvoke(AsyncShowHome);
        }

        void Engine_KmTick(object sender, EventArgs e)
        {
            m_kmBody.OneTick();
        }

        void ShowKm()
        {
            m_kmBody.KmEnter();
            m_appForm.SetBody(m_kmBody);
            OnTiming += new EventHandler(Engine_KmTick);
        }

        void PutCar(BookingRowCols bookingRow)
        {
            try
            {
                PutIntroBody putIntroBody = new PutIntroBody();
                m_appForm.SetBody(putIntroBody);
                m_appForm.Wait(m_putIntroDelay);
                m_appForm.Tag = bookingRow;
                ShowKm();
            }
            catch (Exception ex)
            {
                String msg = "PutCar failed.";
                log.Error(msg, ex);
                SignalException(ex, msg);
            }
        }

        #endregion

        #region PollingThread

        private void StartPolling()
        {
            if (m_pollingThread == null)
            {
                log.Info("Starting polling thread...");
                m_pollingThread = new Thread(PollingWork);
                m_pollingThread.Name = "PollingThread";
                m_polling = true;
                m_pollNow = false;
                m_pushNow = false;
                m_pollingThread.Start();
                log.Info("Polling thread started");
            }
        }

        private void StopPolling()
        {
            if (m_pollingThread != null)
            {
                log.Info("Stopping polling thread...");
                m_polling = false;
                m_pollingThread.Join();
                m_pollingThread = null;
                log.Info("Polling thread stopped");
            }
        }

        private void PollNow()
        {
            m_pollNow = true;
        }

        private void PushNow()
        {
            m_pushNow = true;
        }

        private void PollingWork()
        {
            log.Info("Enter PollingWork");
            int timeout = m_pollingTimeout;
            int ping = m_pingTimeout;
            int syncTimeCycles = m_syncTimePollingCycles;

            while (m_polling)
            {
                if (timeout <= 0 || m_pollNow || m_pushNow)
                {
                    if (IsInitialNetworkWarmupActive() && !m_pollNow && !m_pushNow)
                    {
                        Thread.Sleep(1000);
                        timeout -= 1000;
                        ping -= 1000;
                        continue;
                    }

                    if (IsNetworkBackoffActive())
                    {
                        Thread.Sleep(1000);
                        timeout -= 1000;
                        ping -= 1000;
                        continue;
                    }

                    try
                    {
                        timeout = m_pollingTimeout;

                        if (!m_pollNow)
                        {
                            log.Info("Pushing");
                            m_pushNow = false;

                            List<PendingEvent> pendingEvents = new List<PendingEvent>();
                            lock (m_lockDB)
                            {
                                SqlCeDataReader reader = m_eventDao.SelectAll();
                                EventRowCols eventRow;
                                while ((eventRow = (EventRowCols)m_eventDao.NextRowFromReader(reader)) != null)
                                {
                                    pendingEvents.Add(new PendingEvent
                                    {
                                        Operation = eventRow.Operation.AsString,
                                        Pnr = eventRow.Pnr.AsString,
                                        Ifob = eventRow.Ifob.AsString,
                                        Dtime = eventRow.DTime.AsDateTime,
                                        DoorClosed = eventRow.DoorClosed.AsBool,
                                        Mile = eventRow.Mile.AsInt,
                                        Fuel = eventRow.Fuel.AsString,
                                        Status = eventRow.Status.AsString,
                                        Cleanness = eventRow.Cleanness.AsString,
                                        Slot = eventRow.Slot.AsString
                                    });
                                }
                                reader.Close();
                            }

                            foreach (PendingEvent pendingEvent in pendingEvents)
                            {
                                try
                                {
                                    Booking.OPERATION op = (Booking.OPERATION)Enum.Parse(typeof(Booking.OPERATION), pendingEvent.Operation, true);

                                    if (op == Booking.OPERATION.GET)
                                    {
                                        if (m_ccs.PickupCar(pendingEvent.Pnr, pendingEvent.Ifob, pendingEvent.Dtime, pendingEvent.DoorClosed))
                                        {
                                            log.Info(String.Format("PickupCar ok for PNR: {0}", pendingEvent.Pnr));
                                            lock (m_lockDB)
                                            {
                                                m_eventDao.Delete(pendingEvent.Pnr, op);
                                            }
                                        }
                                        else
                                            log.Warn(String.Format("PickupCar failed for PNR: {0}", pendingEvent.Pnr));
                                    }
                                    else if (op == Booking.OPERATION.PUT)
                                    {
                                        FuelQuantity fuel = (FuelQuantity)Enum.Parse(typeof(FuelQuantity), pendingEvent.Fuel, true);
                                        VehicleStatus status = (VehicleStatus)Enum.Parse(typeof(VehicleStatus), pendingEvent.Status, true);
                                        VehicleCleanness cleanness = (VehicleCleanness)Enum.Parse(typeof(VehicleCleanness), pendingEvent.Cleanness, true);

                                        if (m_ccs.ReturnCar(pendingEvent.Pnr, pendingEvent.Ifob, pendingEvent.Dtime, pendingEvent.Mile, fuel, status, cleanness, pendingEvent.Slot, pendingEvent.DoorClosed))
                                        {
                                            log.Info(String.Format("ReturnCar ok for PNR: {0}", pendingEvent.Pnr));
                                            lock (m_lockDB)
                                            {
                                                m_eventDao.Delete(pendingEvent.Pnr, op);
                                            }
                                        }
                                        else
                                            log.Warn(String.Format("ReturnCar failed for PNR: {0}", pendingEvent.Pnr));
                                    }
                                    UpdateOnlineState(true);
                                }
                                catch (Exception ex)
                                {
                                    UpdateOnlineState(false);
                                    String str = String.Format("Push failed. Operation: {0}, PNR: {1}", pendingEvent.Operation, pendingEvent.Pnr);
                                    log.Warn(str, ex);
                                    SignalException(ex, str);
                                }
                            }
                        }

                        if (!m_pushNow)
                        {
                            log.Info("Polling");
                            m_pollNow = false;
                            if (--syncTimeCycles <= 0)
                            {
                                syncTimeCycles = m_syncTimePollingCycles;
                                SyncSystemTime();
                            }

                            DateTime uptime;
                            lock (m_lockDB)
                            {
                                uptime = m_bookingDao.SelectLastUptime();
                            }

                            log.Info(String.Format("Booking UPTIME {0}", uptime));
                            List<Booking> books = m_ccs.GetBooking(m_context.m_kdid, uptime);
                            foreach (Booking book in books)
                            {
                                try
                                {
                                    if (String.IsNullOrEmpty(book.Pnr) || book.Pnr.Length <= 2)
                                    {
                                        String str = String.Format("Invalid PNR: {0}", book.Pnr);
                                        log.Warn(str);
                                        SignalException(new ArgumentException(str), str);
                                    }
                                    else
                                    {
                                        log.Info(String.Format("Booking {0} {1}", book.Operation, book.Pnr));
                                        lock (m_lockDB)
                                        {
                                            if (book.Operation == Booking.OPERATION.DEL)
                                                m_bookingDao.DeleteGetOperation(book.Pnr);
                                            else if (book.Operation == Booking.OPERATION.DROP)
                                                m_bookingDao.DropOperation(book.Pnr);
                                            else
                                                m_bookingDao.Upsert(book);
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    String str = String.Format("Poll failed. PNR: {0}", book.Pnr);
                                    log.Warn(str, ex);
                                    SignalException(ex, str);
                                }

                                try
                                {
                                    log.Info(String.Format("Update CAR INFO. Plate:{0}", book.Plate));
                                    lock (m_lockDB)
                                    {
                                        m_carDao.Upsert(book);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    String str = String.Format("Failed update CAR INFO. Plate:{0}", book.Plate);
                                    log.Warn(str, ex);
                                    SignalException(ex, str);
                                }
                            }
                            m_lastOnlineUptime = DateTime.Now;
                            UpdateOnlineState(true);
                            UpdateLastOnlineUptime();
                        }
                    }
                    catch (Exception ex)
                    {
                        UpdateOnlineState(false);
                        UpdateLastOnlineUptime();
                        String str = String.Format("Push/Poll failed.");
                        if (IsConnectivityFailure(ex))
                        {
                            log.Warn(str + " (connectivity)");
                            RegisterNetworkFailure();
                            LogNetworkDiagnostics(ex);
                        }
                        else
                            log.Warn(str, ex);
                        SignalException(ex, str);
                    }
                }
                else if (ping <= 0)
                {
                    ping = m_pingTimeout;
                    SendPing();
                }
                Thread.Sleep(1000);
                timeout -= 1000;
                ping -= 1000;
            }
            log.Info("Leave PollingWork");
        }

        #endregion

        #region TimingThread

        private void StartTiming()
        {
            if (m_timingThread == null)
            {
                log.Info("Starting timing thread...");
                m_timingThread = new Thread(TimingWork);
                m_timingThread.Name = "TimingThread";
                m_timing = true;
                m_timingThread.Start();
                log.Info("Timing thread started");
            }
        }

        private void StopTiming()
        {
            if (m_timingThread != null)
            {
                log.Info("Stopping timing thread...");
                m_timing = false;
                if (!m_timingThread.Join(3000))
                    log.Warn("Timing thread did not stop in time");
                m_timingThread = null;
                log.Info("Timing thread stopped");
            }
        }

        private void TimingWork()
        {
            log.Info("Enter TimingWork");

            while (m_timing)
            {
                EventHandler handler = OnTiming;
                if (handler != null)
                {
                    if (Interlocked.CompareExchange(ref m_timingUiDispatchPending, 1, 0) == 0)
                    {
                        try
                        {
                            m_appForm.BeginInvoke((AsyncRefreshHandler)delegate
                            {
                                try
                                {
                                    EventHandler uiHandler = OnTiming;
                                    if (uiHandler != null)
                                        uiHandler(this, EventArgs.Empty);
                                }
                                finally
                                {
                                    Interlocked.Exchange(ref m_timingUiDispatchPending, 0);
                                }
                            });
                        }
                        catch
                        {
                            Interlocked.Exchange(ref m_timingUiDispatchPending, 0);
                        }
                    }
                }

                Thread.Sleep(1000);
            }

            log.Info("Leave TimingWork");
        }

        #endregion

        #region UpgradingThread

        private void StartUpgrading()
        {
            if (m_upgradingThread == null)
            {
                log.Info("Starting upgrading thread...");
                m_upgradingThread = new Thread(UpgradingWork);
                m_upgradingThread.Name = "UpgradingThread";
                m_upgrading = true;
                m_upgradingEvent.Reset();
                m_upgradingThread.Start();
                log.Info("Upgrading thread started");
            }
        }

        private void StopUpgrading()
        {
            if (m_upgradingThread != null)
            {
                log.Info("Stopping upgrading thread...");
                m_upgrading = false;
                m_upgradingEvent.Set();
                m_upgradingThread.Join();
                m_upgradingThread = null;
                log.Info("Upgrading thread stopped");
            }
        }

        private void UpgradingWork()
        {
            log.Info("Enter UpgradingWork");

            while (m_upgrading)
            {
                m_upgradingEvent.WaitOne(20000, false);
                DateTime now = DateTime.Now;

                if (m_upgradeCheckTime)
                {
                    if ((m_upgradeTimeFrom == DateTime.MinValue) ||
                        ((now.Hour > m_upgradeTimeFrom.Hour || (now.Hour == m_upgradeTimeFrom.Hour && now.Minute >= m_upgradeTimeFrom.Minute)) &&
                        (now.Hour < m_upgradeTimeTo.Hour || (now.Hour == m_upgradeTimeTo.Hour && now.Minute <= m_upgradeTimeTo.Minute))))
                    {
                        m_isUpgradeTime = true;
                        m_upgradeCheckTime = false;
                        m_upgradeCheckDay = now.Day;
                    }
                }
                else if (m_upgradeCheckDay != now.Day)
                {
                    m_upgradeCheckTime = true;
                }

                if (m_isUpgradeTime) // work here without bloking main thread
                {
                    SendLog();

                    DownloadInfo downloadInfo = null;
                    try
                    {
                        log.Info("Checking for upgrade");
                        downloadInfo = m_upgrade.GetDownloadInfo(
                                m_context.m_kdid,
                                m_context.Profile.Info.Client,
                                m_context.AppName,
                                m_context.AppMajorVersion,
                                m_context.AppMinorVersion,
                                m_context.AppRevisionVersion);

                        if (downloadInfo == null || downloadInfo.MajorVersion < App.AppContext.AppMajorVersion || (
                            downloadInfo.MajorVersion == App.AppContext.AppMajorVersion && downloadInfo.MinorVersion <= App.AppContext.AppMinorVersion))
                        {
                            m_isUpgradeTime = false;
                            continue;
                        }

                        log.Info(String.Format("New version {0}.{1} available", downloadInfo.MajorVersion, downloadInfo.MinorVersion));
                    }
                    catch (Exception ex)
                    {
                        log.Error("Error checking for upgrade", ex);
                        //change true -> false for errore comunication
                        m_isUpgradeTime = false;
                        continue;
                    }

                    if (m_eventIdle.WaitOne() && m_isUpgradeTime) // work here while blocking main thread
                    {
                        m_homeBody.HomePressed -= new EventHandler(homeBody_HomePressed);
                        log.Info("Downloading for upgrade");
                        Cursor.Current = Cursors.WaitCursor;
                        try
                        {
                            m_appForm.Invoke((AsyncRefreshHandler)delegate
                            {
                                m_appForm.SetBody(m_upgradeBody);
                            });

                            if (m_upgrade.Download(downloadInfo))
                            {
                                string originalName = Path.Combine(m_upgrade.Folder, downloadInfo.FileName);
                                string cabinetName = Path.ChangeExtension(Path.Combine(m_upgrade.Folder, m_context.AppName), "cab");
                                File.Delete(cabinetName);
                                File.Move(originalName, cabinetName);
                                log.Info(String.Format("Upgrading to {0}.{1}", downloadInfo.MajorVersion, downloadInfo.MinorVersion));
                                m_upgrading = false;
                                m_upgradingThread = null;
                                m_context.AppUpgrade = true;
                                m_appForm.Invoke(AsyncClose);
                                break;
                            }
                        }
                        catch (Exception ex)
                        {
                            log.Error("Error downloading for upgrade", ex);
                        }
                        Cursor.Current = Cursors.Default;
                        m_eventIdle.Set();
                        m_isUpgradeTime = true;
                        m_appForm.Invoke(AsyncShowHome);
                        m_homeBody.HomePressed += new EventHandler(homeBody_HomePressed);
                    }
                }
            }

            log.Info("Leave UpgradingWork");
        }

        void m_upgrade_BeforeDownload(object sender, UpgradeFileArgs args)
        {
            m_appForm.BeginInvoke((AsyncRefreshHandler)delegate
            {
                m_upgradeBody.ProgressBar.Minimum = 0;
                m_upgradeBody.ProgressBar.Maximum = 100;
            });
        }

        bool m_upgrade_WhileDownload(object sender, UpgradeFileArgs args)
        {
            m_appForm.BeginInvoke((AsyncRefreshHandler)delegate
            {
                m_upgradeBody.ProgressBar.Value = (Convert.ToInt32(args.Offset) * 100) / args.Info.Size;
            });
            return true;
        }

        void m_upgrade_AfterDownload(object sender, UpgradeFileArgs args)
        {
        }

        #endregion
    }
}
