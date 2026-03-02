using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using Traka.Touch.API;
using Traka.Touch.API.Enums;
using Traka.Touch.API.APITypes;
using System.Diagnostics;
using Traka.Touch.API.Events;
using log4net;
using System.Runtime.InteropServices;

namespace tmsitalia.ccs.kd
{
    class Traka : KDInterface
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Traka));
        private static DeviceAPI m_device = new DeviceAPI(ProductMode.KeyControl);

        public const byte DEF_SAFETY_IFOB_SECONDS = 25;
        public const byte DEF_SAFETY_DOOR_SECONDS = 10;
        public const byte DEF_SAFETY_FAULT_SECONDS = 3;

        private enum OperationState { EMPTY, GET, PUT, UNLOCK_FAULT };

        private FirmwareInfo m_firwareInfo;
        private byte m_rows;
        private byte m_cols;
        private byte m_safetyIfobSeconds;
        private byte m_safetyDoorSeconds;
        private string m_ifobId;
        private OperationState m_operationState;
        private bool m_ifobPut;
        private bool m_ifobPulled;
        private bool m_ifobPushed;
        private bool m_doorClosed;
        private List<DeviceID> m_slotInvalid = new List<DeviceID>();

        private class IfobAlreadyPresentException : Exception
        {
            public IfobAlreadyPresentException(iFob ifob)
            {
                this.ifob = ifob;
            }

            public iFob ifob { get; set; }
        }

        [DllImport("CoreDll.dll")]
        public static extern void MessageBeep(uint code);

        public enum BeepAlert : uint
        {
            Simple = 0xFFFFFFFF,
            OK = 0x00,
            Hand = 0x10,
            Question = 0x20,
            Exclamation = 0x30,
            Asterisk = 0x40,
        }

        #region KDInterface Implementation

        public bool Initialize(byte safetyIfobSeconds, byte safetyDoorSeconds)
        {
            m_firwareInfo = m_device.ReadControlBoardFirmwareVersion();

            IList<DeviceInfo> deviceInfo = m_device.ReadDeviceType(0xFF, 3000);
            if (deviceInfo == null || deviceInfo.Count == 0)
                return false;

            m_rows = (byte)deviceInfo.Count;
            m_cols = (deviceInfo[0].DeviceType == DeviceType.LockerBoard10Way || deviceInfo[0].DeviceType == DeviceType.ReceptorStrip10Way) ? (byte)10 : (byte)5;
            m_safetyIfobSeconds = safetyIfobSeconds > 0 ? safetyIfobSeconds : DEF_SAFETY_IFOB_SECONDS;
            m_safetyDoorSeconds = m_safetyDoorSeconds > 0 ? m_safetyDoorSeconds : DEF_SAFETY_DOOR_SECONDS;
            m_operationState = OperationState.EMPTY;

            m_device.DoorStateChange += new EventHandler<DoorStateChangeEventArgs>(api_DoorStateChange);
            m_device.iFobStateChange += new EventHandler<iFobStateChangeEventArgs>(api_iFobStateChange);
            m_device.TamperStateChangeEvent += new EventHandler<TamperStateChangeEventArgs>(m_device_TamperStateChangeEvent);
            m_device.BatteryStateChangeEvent += new EventHandler<BatteryStateChangeEventArgs>(m_device_BatteryStateChangeEvent);
            m_device.PowerStateChangeEvent += new EventHandler<PowerStateChangeEventArgs>(m_device_PowerStateChangeEvent);

            m_device.ReaderDataEvent += new EventHandler<ReaderDataEventArgs>(api_ReaderDataEvent);

            return true;
        }

        public bool Uninitialize()
        {
            m_device.DoorStateChange -= new EventHandler<DoorStateChangeEventArgs>(api_DoorStateChange);
            m_device.iFobStateChange -= new EventHandler<iFobStateChangeEventArgs>(api_iFobStateChange);

            m_device.Dispose();
            m_device = null;

            return true;
        }

        public string GetDeviceId()
        {
            return m_device.ReadBoardSerialNumber();
        }

        public void GetKey(string ifobId, object closure)
        {
            m_operationState = OperationState.GET;
            m_ifobId = ifobId;
            m_ifobPut = false;

            iFob ifob = SearchIfob(ifobId);
            if (ifob == null)
            {
                FireKeyNotFound(new KDEventArgs(ifobId, closure));
                m_operationState = OperationState.EMPTY;
                return;
            }

            for (byte row = 0; row < m_rows; row++)
            {
                for (byte col = 0; col < m_cols; col++)
                {
                    if (row == ifob.DeviceID.Address && col == ifob.DeviceID.PeripheralIndex)
                    {
                        m_device.SetSingleReceptorLEDState(ifob.DeviceID, LEDState.FlashGreen);

                        // dopo m_safetySeconds secondi il kd blocca l'ifob se non viene estratto
                        m_device.FireReceptorSolenoid(ifob.DeviceID, FireMode.FireWhilePresent, (byte)(m_safetyIfobSeconds * 10));
                    }
                    else
                    {
                        m_device.SetSingleReceptorLEDState(row, col, LEDState.Red);
                    }
                }
            }

            // inizializza flag di stato ed apre la porta
            m_ifobPulled = false;
            m_doorClosed = false;
            m_device.FireMainDoor(DoorLockType.Traka, 10, DoorPolarity.HighInput);

            // porta aperta, prelievo in corso...
            KDEventArgs kdEvent = new KDEventArgs(ifob.SerialNumber, ifob.DeviceID.Address, ifob.DeviceID.PeripheralIndex, closure);
            FireGetKey(kdEvent);

            // se entro m_safetyIfobSeconds la chiave non viene prelevata notifico operazione annullata
            for (int count = 0; count < (m_safetyIfobSeconds * 4) && !m_ifobPulled && !m_doorClosed; count++)
            {
                FireGettingKey(new KDWaitEventArgs(((m_safetyIfobSeconds * 4) - count) * 250));
                System.Threading.Thread.Sleep(250);
            }

            if (!m_doorClosed)
                m_device.SetSingleReceptorLEDState(ifob.DeviceID, LEDState.Red);

            if (m_ifobPulled)
            {
                FireGotKey(kdEvent); // chiave prelevata

                // se entro m_safetyDoorSeconds la porta non viene chiusa segnala l'anomalia
                for (int count = 0; count < (m_safetyDoorSeconds * 4) && !m_doorClosed; count++)
                {
                    FireGetWaitingDoor(new KDWaitEventArgs(((m_safetyDoorSeconds * 4) - count) * 250));
                    System.Threading.Thread.Sleep(250);
                }

                kdEvent.DoorClosed = m_doorClosed;
                FireCommitGetKey(kdEvent); // operazione conclusa e chiave prelevata (porta chiusa o lasciata aperta)
            }
            else
            {
                kdEvent.DoorClosed = m_doorClosed;
                FireAbortGetKey(kdEvent); // operazione conclusa ma chiave non prelevata (porta chiusa o lasciata aperta)
            }

            m_operationState = OperationState.EMPTY;
        }

        public void PutKey(string ifobId, object closure)
        {
            m_operationState = OperationState.PUT;
            m_ifobId = ifobId;
            m_ifobPut = false;

            try
            {
                List<DeviceID> emptySlots = SearchEmptySlot(ifobId);

                if (emptySlots.Count > 0)
                {
                    for (byte row = 0; row < m_rows; row++)
                    {
                        for (byte col = 0; col < m_cols; col++)
                        {
                            DeviceID Slot = new DeviceID(row, col);
                            if (emptySlots.Contains(Slot))
                            {
                                m_device.SetSingleReceptorLEDState(Slot, LEDState.FlashGreen);
                            }
                            else
                            {
                                m_device.SetSingleReceptorLEDState(Slot, LEDState.Red);
                            }
                        }
                    }

                    // inizializza flag di stato ed apre la porta
                    m_ifobPushed = false;
                    m_doorClosed = false;
                    m_device.FireMainDoor(DoorLockType.Traka, 10, DoorPolarity.HighInput);

                    // porta aperta, consegna in corso...
                    KDEventArgs kdEvent = new KDEventArgs(ifobId, closure);
                    FirePutKey(kdEvent);

                    // se entro m_safetyIfobSeconds la chiave non viene consegnata notifico operazione annullata
                    for (int count = 0; count < (m_safetyIfobSeconds * 4) && !m_ifobPushed && !m_doorClosed; count++)
                    {
                        FirePuttingKey(new KDWaitEventArgs(((m_safetyIfobSeconds * 4) - count) * 250));
                        System.Threading.Thread.Sleep(250);
                    }

                    if (!m_doorClosed)
                    {
                        foreach (DeviceID deviceId in emptySlots)
                            m_device.SetSingleReceptorLEDState(deviceId, LEDState.Red);
                    }

                    if (m_ifobPushed)
                    {
                        FirePutinKey(kdEvent); // chiave consegnata

                        // se entro m_safetyDoorSeconds la porta non viene chiusa segnala l'anomalia
                        for (int count = 0; count < (m_safetyDoorSeconds * 4) && !m_doorClosed; count++)
                        {
                            FirePutWaitingDoor(new KDWaitEventArgs(((m_safetyDoorSeconds * 4) - count) * 250));
                            System.Threading.Thread.Sleep(250);
                        }

                        kdEvent.DoorClosed = m_doorClosed;
                        FireCommitPutKey(kdEvent); // operazione conclusa e chiave consegnata (porta chiusa o lasciata aperta)
                    }
                    else
                    {
                        kdEvent.DoorClosed = m_doorClosed;
                        FireAbortPutKey(kdEvent); // operazione conclusa ma chiave non consegnata (porta chiusa o lasciata aperta)
                    }
                }
                else
                {
                    FireSlotFull(new EventArgs());
                }
            }
            catch (IfobAlreadyPresentException ex)
            {
                KDEventArgs args = new KDEventArgs(ex.ifob.SerialNumber, ex.ifob.DeviceID.Address, ex.ifob.DeviceID.PeripheralIndex, closure);
                args.DoorClosed = true;
                FireKeyAlreadyPresent(args);
            }

            m_operationState = OperationState.EMPTY;
        }

        public void UnlockFaultSlots()
        {
            m_operationState = OperationState.UNLOCK_FAULT;
            m_doorClosed = false;
            m_device.FireMainDoor(DoorLockType.Traka, 10, DoorPolarity.HighInput);
            while (!m_doorClosed)
            {
                for (byte row = 0; row < m_rows && !m_doorClosed; row++)
                {
                    for (byte col = 0; col < m_cols && !m_doorClosed; col++)
                    {
                        bool isFault = false;
                        DeviceID slot = new DeviceID(row, col);
                        iFobStatus status = m_device.ReadiFobStatus(slot);
                        if (status.State == iFobState.Fault)
                        {
                            isFault = true;
                            m_device.SetSingleReceptorLEDState(slot, LEDState.FlashYellow);
                            m_device.FireReceptorSolenoid(slot, FireMode.FireUntilCleared, (byte)(DEF_SAFETY_FAULT_SECONDS * 10));
                        }
                        else if (status.State == iFobState.AbsentOrUndetectable)
                        {
                            isFault = true;
                            m_device.SetSingleReceptorLEDState(slot, LEDState.Yellow);
                            m_device.FireReceptorSolenoid(slot, FireMode.FireUntilCleared, (byte)(DEF_SAFETY_FAULT_SECONDS * 10));
                        }

                        if (isFault)
                        {
                            for (int count = 0; count < (DEF_SAFETY_FAULT_SECONDS * 4) && !m_doorClosed; count++)
                            {
                                System.Threading.Thread.Sleep(250);
                            }
                            m_device.SetSingleReceptorLEDState(slot, LEDState.Off);
                        }
                    }
                }
                // aspetta 5 secondi prima di nuovo ciclo e segnala porta aperta
                for (int count = 0; count < 5 && !m_doorClosed; count++)
                {
                    System.Threading.Thread.Sleep(1000);
                    MessageBeep((uint)BeepAlert.Exclamation);
                }
            }
        }

        #endregion

        private List<DeviceID> SearchEmptySlot(String ifobId)
        {
            List<DeviceID> result = new List<DeviceID>();

            for (byte row = 0; row < m_rows; row++)
            {
                for (byte col = 0; col < m_cols; col++)
                {
                    DeviceID slot = new DeviceID(row, col);
                    iFobStatus status = m_device.ReadiFobStatus(slot);
                    if (status.State == iFobState.Fault)
                        continue;
                    iFob ifob = m_device.ReadiFobSerialNumber(slot);
                    if (ifob == null) // retry
                        ifob = m_device.ReadiFobSerialNumber(slot);
                    if (ifob == null || ifob.State != iFobState.Present)
                        result.Add(slot);
                    else if (ifobId.Equals(ifob.SerialNumber))
                        throw new IfobAlreadyPresentException(ifob);
                }
            }

            return result;
        }

        private iFob SearchIfob(String ifobId)
        {
            for (byte row = 0; row < m_rows; row++)
            {
                for (byte col = 0; col < m_cols; col++)
                {
                    DeviceID m_selectedDevice = new DeviceID(row, col);
                    iFob ifob = m_device.ReadiFobSerialNumber(m_selectedDevice);
                    if (ifob == null) // retry
                        ifob = m_device.ReadiFobSerialNumber(m_selectedDevice);
                    if (ifob != null && ifobId.Equals(ifob.SerialNumber))
                        return ifob;
                }
            }

            return null;
        }

        protected void api_DoorStateChange(object sender, DoorStateChangeEventArgs e)
        {
            if (e.DoorStatus.State == DoorState.Closed)
            {
                if (m_firwareInfo.Version.Major == 1 && m_firwareInfo.Version.Minor <= 1)
                    m_device.FireMainDoor(DoorLockType.Traka, 10, DoorPolarity.HighInput);

                if (m_rows >= 3 && m_rows <= 6)
                    m_device.FireMainDoor(DoorLockType.Traka, 10, DoorPolarity.HighInput);

                m_device.ClearReceptorLEDs();
                //m_slotInvalid.Clear();
                if (m_operationState == OperationState.GET)
                    m_doorClosed = true;
                else if (m_operationState == OperationState.PUT)
                    m_doorClosed = true;
                else if (m_operationState == OperationState.UNLOCK_FAULT)
                    m_doorClosed = true;
                else
                    FireDoorClosed(new EventArgs());
            }
        }

        protected void api_iFobStateChange(object sender, iFobStateChangeEventArgs e)
        {
            // Verifico se l'operazione è una riconsegna
            if (m_operationState == OperationState.PUT)
            {
                // IFOB INSERITO
                if (e.iFob.State == iFobState.Present)
                {
                    if (m_ifobId.Equals(e.iFob.SerialNumber))
                        m_ifobPushed = true;
                    else
                    {
                        /*
                        // se non è uguale coloro il led di arancione lampeggiante
                        m_device.SetSingleReceptorLEDState(ifob.DeviceID, LEDState.FlashYellow);

                        // slobbo la porta
                        m_device.FireReceptorSolenoid(ifob.DeviceID, FireMode.FireWhilePresent, 250);

                        // aggiungo lo slot alla lista degli slot popolati in modo errato
                        m_slotInvalid.Add(ifob.DeviceID);
                        flag = false;*/
                    }
                }
                // IFOB ESTRATTO
                else if (e.iFob.State == iFobState.AbsentOrUndetectable)
                {
                    // verifico se la lista degli slot con ifob non validi non è null
                    if (m_slotInvalid != null)
                    {
                        // verifico se nella lista degli slot con ifob non validi c'è l'ifob appena ritirato
                        if (m_slotInvalid.Contains(e.iFob.DeviceID))
                        {
                            // verifico se l'ifob corretto è già stato inserito 
                            if (m_ifobPut)
                            {
                                // coloro di rosso il led dello slot
                                m_device.SetSingleReceptorLEDState(e.iFob.DeviceID, LEDState.Red);
                            }
                            // se l'ifob corretto non ancora stato inserito 
                            else
                            {
                                // coloro di verde lampeggiante il led dello slot
                                m_device.SetSingleReceptorLEDState(e.iFob.DeviceID, LEDState.FlashGreen);
                            }
                            // rimuovo l'ifob dalla lista degli slot popolati in modo errato
                            m_slotInvalid.Remove(e.iFob.DeviceID);
                        }
                    }
                }
            }
            else if (m_operationState == OperationState.GET)
            {
                // IFOB ESTRATTO
                if (e.iFob.State == iFobState.AbsentOrUndetectable)
                {
                    m_ifobPulled = true;
                }
                // IFOB INSERITO
                else if (e.iFob.State == iFobState.Present)
                {
                    if (e.iFob.SerialNumber == m_ifobId)
                    {
                        // se l'ifob è quello che ci aspettiamo coloro di rosso e blocco
                        m_device.SetSingleReceptorLEDState(e.iFob.DeviceID, LEDState.Red);
                    }
                    else
                    {
                        // se non è uguale coloro il led di arancione lampeggiante
                        m_device.SetSingleReceptorLEDState(e.iFob.DeviceID, LEDState.FlashYellow);
                        // sblocco ifob
                        m_device.FireReceptorSolenoid(e.iFob.DeviceID, FireMode.FireWhilePresent, 250);
                    }
                }
            }
            else if (m_operationState == OperationState.UNLOCK_FAULT)
            {
            }
        }

        void m_device_TamperStateChangeEvent(object sender, TamperStateChangeEventArgs e)
        {
            FireTamper(new KDTamperEventArgs(
                e.TamperStatus.State == TamperState.Open ? KDTamperState.Open :
                KDTamperState.Close));
        }

        void m_device_PowerStateChangeEvent(object sender, PowerStateChangeEventArgs e)
        {
            FirePowerState(new KDPowerStateEventArgs(
                e.PowerState == PowerState.MainsPowerResumed ? KDPowerState.MainsPowerResumed :
                e.PowerState == PowerState.MainsPowerFailed ? KDPowerState.MainsPowerFailed :
                KDPowerState.Unknown));
        }

        void m_device_BatteryStateChangeEvent(object sender, BatteryStateChangeEventArgs e)
        {
            FireBatteryState(new KDBatteryStateEventArgs(
                e.BatteryState == BatteryState.Normal ? KDBatteryState.Normal :
                e.BatteryState == BatteryState.Low ? KDBatteryState.Low :
                e.BatteryState == BatteryState.Critical ? KDBatteryState.Critical :
                KDBatteryState.Unknown));
        }

        protected void api_ReaderDataEvent(object sender, ReaderDataEventArgs e)
        {
            var decoded = string.Empty;

            try
            {
                //int arrayLength = e.ReaderData.Data.Length - 17;
                //decoded = System.Text.Encoding.Default.GetString(e.ReaderData.Data, 12, arrayLength);

                //int arrayLength = e.ReaderData.Data.Length - 12;
                decoded = System.Text.Encoding.Default.GetString(e.ReaderData.Data, 12, 8);

                String msg = "Badge Reading: " + decoded;
                log.Debug(msg);
            }
            catch (Exception exc)
            {
                log.Debug(decoded, exc);
                string a = exc.Message;
            }

            if (!string.IsNullOrEmpty(decoded))
            {
                ReaderRead(decoded);
            }
        }

        #region GetKey Events

        public event KDEventHandler OnKeyNotFound;
        protected void FireKeyNotFound(KDEventArgs e)
        {
            if (OnKeyNotFound != null)
                OnKeyNotFound(this, e);
        }

        public event KDEventHandler OnGetKey;
        protected void FireGetKey(KDEventArgs e)
        {
            if (OnGetKey != null)
                OnGetKey(this, e);
        }

        public event KDEventHandler OnGotKey;
        protected void FireGotKey(KDEventArgs e)
        {
            if (OnGotKey != null)
                OnGotKey(this, e);
        }

        public event KDWaitEventHandler OnGettingKey;
        protected void FireGettingKey(KDWaitEventArgs e)
        {
            if (OnGettingKey != null)
                OnGettingKey(this, e);
        }

        public event KDWaitEventHandler OnGetWaitingDoor;
        protected void FireGetWaitingDoor(KDWaitEventArgs e)
        {
            if (OnGetWaitingDoor != null)
                OnGetWaitingDoor(this, e);
        }

        public event KDEventHandler OnAbortGetKey;
        protected void FireAbortGetKey(KDEventArgs e)
        {
            if (OnAbortGetKey != null)
                OnAbortGetKey(this, e);
        }

        public event KDEventHandler OnCommitGetKey;
        protected void FireCommitGetKey(KDEventArgs e)
        {
            if (OnCommitGetKey != null)
                OnCommitGetKey(this, e);
        }

        #endregion

        #region PutKey Events

        public event KDEventHandler OnPutKey;
        protected void FirePutKey(KDEventArgs e)
        {
            if (OnPutKey != null)
                OnPutKey(this, e);
        }

        public event KDEventHandler OnPutinKey;
        protected void FirePutinKey(KDEventArgs e)
        {
            if (OnPutinKey != null)
                OnPutinKey(this, e);
        }

        public event KDWaitEventHandler OnPuttingKey;
        protected void FirePuttingKey(KDWaitEventArgs e)
        {
            if (OnPuttingKey != null)
                OnPuttingKey(this, e);
        }

        public event KDWaitEventHandler OnPutWaitingDoor;
        protected void FirePutWaitingDoor(KDWaitEventArgs e)
        {
            if (OnPutWaitingDoor != null)
                OnPutWaitingDoor(this, e);
        }

        public event EventHandler OnSlotFull;
        protected void FireSlotFull(EventArgs e)
        {
            if (OnSlotFull != null)
                OnSlotFull(this, e);
        }

        public event KDEventHandler OnKeyAlreadyPresent;
        protected void FireKeyAlreadyPresent(KDEventArgs e)
        {
            if (OnKeyAlreadyPresent != null)
                OnKeyAlreadyPresent(this, e);
        }

        public event KDEventHandler OnAbortPutKey;
        protected void FireAbortPutKey(KDEventArgs e)
        {
            if (OnAbortPutKey != null)
                OnAbortPutKey(this, e);
        }

        public event KDEventHandler OnCommitPutKey;
        protected void FireCommitPutKey(KDEventArgs e)
        {
            if (OnCommitPutKey != null)
                OnCommitPutKey(this, e);
        }

        #endregion

        #region Door Events

        public event EventHandler OnDoorClosed;
        protected void FireDoorClosed(EventArgs e)
        {
            if (OnDoorClosed != null)
                OnDoorClosed(this, e);
        }

        #endregion

        #region Reader Events

        public event KDReaderEventHandler OnReader;
        protected void ReaderRead(string idbadge)
        {
            if (OnReader != null)
                OnReader(this, idbadge);
        }

        #endregion

        #region Tamper Events

        public event KDTamperEventHandler OnTamper;
        protected void FireTamper(KDTamperEventArgs e)
        {
            if (OnTamper != null)
                OnTamper(this, e);
        }

        #endregion

        #region BatteryState Events

        public event KDBatteryStateEventHandler OnBatteryState;
        protected void FireBatteryState(KDBatteryStateEventArgs e)
        {
            if (OnBatteryState != null)
                OnBatteryState(this, e);
        }

        #endregion

        #region PowerState Events

        public event KDPowerStateEventHandler OnPowerState;
        protected void FirePowerState(KDPowerStateEventArgs e)
        {
            if (OnPowerState != null)
                OnPowerState(this, e);
        }

        #endregion
    }
}
