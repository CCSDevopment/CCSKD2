using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;

namespace tmsitalia.ccs.kd
{
    public delegate void KDEventHandler(object sender, KDEventArgs args);

    public class KDEventArgs : EventArgs
    {
        public KDEventArgs(String key, object closure)
        {
            this.Key = key;
            this.Closure = closure;
        }

        public KDEventArgs(String key, int row, int col, object closure)
        {
            this.Key = key;
            this.Row = row;
            this.Col = col;
            this.Closure = closure;
        }

        public String Key { get; set; }
        public int Row { get; set; }
        public int Col { get; set; }
        public bool DoorClosed { get; set; }
        public object Closure { get; set; }
    }

    public delegate void KDWaitEventHandler(object sender, KDWaitEventArgs args);

    public class KDWaitEventArgs : EventArgs
    {
        public KDWaitEventArgs(int milli)
        {
            this.Milli = milli;
        }

        public int Milli;
    }

    #region Reader event

    public delegate void KDReaderEventHandler(object sender, string idbadge);

    public class KDReaderEventArgs : EventArgs
    {
        public KDReaderEventArgs(string idbadge)
        {
            this.idbadge = idbadge;
        }

        public string idbadge;
    }

    #endregion

    #region Tamper event

    public delegate void KDTamperEventHandler(object sender, KDTamperEventArgs args);

    public enum KDTamperState { Open, Close };

    public class KDTamperEventArgs : EventArgs
    {
        public KDTamperEventArgs(KDTamperState state)
        {
            this.State = state;
        }

        public KDTamperState State;
    }

    #endregion

    #region BatteryState event

    public delegate void KDBatteryStateEventHandler(object sender, KDBatteryStateEventArgs args);

    public enum KDBatteryState { Normal, Low, Critical, Unknown };

    public class KDBatteryStateEventArgs : EventArgs
    {
        public KDBatteryStateEventArgs(KDBatteryState state)
        {
            this.State = state;
        }

        public KDBatteryState State;
    }

    #endregion

    #region PowerState event

    public delegate void KDPowerStateEventHandler(object sender, KDPowerStateEventArgs args);

    public enum KDPowerState { MainsPowerResumed, MainsPowerFailed, Unknown };

    public class KDPowerStateEventArgs : EventArgs
    {
        public KDPowerStateEventArgs(KDPowerState state)
        {
            this.State = state;
        }

        public KDPowerState State;
    }

    #endregion

    public class KDLib
    {
        public static KDInterface GetInstance()
        {
            return new Traka();
        }
    }
}
