using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace tmsitalia.ccs.kd
{
    public interface KDInterface
    {
        event KDEventHandler OnGetKey;
        event KDEventHandler OnGotKey;
        event KDEventHandler OnKeyNotFound;
        event KDEventHandler OnAbortGetKey;
        event KDEventHandler OnCommitGetKey;
        event KDWaitEventHandler OnGettingKey;
        event KDWaitEventHandler OnGetWaitingDoor;

        event KDEventHandler OnPutKey;
        event KDEventHandler OnPutinKey;
        event KDEventHandler OnKeyAlreadyPresent;
        event EventHandler OnSlotFull;
        event KDEventHandler OnAbortPutKey;
        event KDEventHandler OnCommitPutKey;
        event KDWaitEventHandler OnPuttingKey;
        event KDWaitEventHandler OnPutWaitingDoor;

        event EventHandler OnDoorClosed;

        event KDReaderEventHandler OnReader;

        event KDTamperEventHandler OnTamper;
        event KDPowerStateEventHandler OnPowerState;
        event KDBatteryStateEventHandler OnBatteryState;

        bool Initialize(byte safetyIfobSeconds, byte safetyDoorSeconds);
        bool Uninitialize();

        String GetDeviceId();
        void PutKey(string ifobId, object closure);
        void GetKey(string ifobId, object closure);
        
        // maintenance
        void UnlockFaultSlots();
    }
}
