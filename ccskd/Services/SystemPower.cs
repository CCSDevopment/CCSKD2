using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;

namespace tmsitalia.ccskd.Services
{
    class SystemPower
    {
        [DllImport("coredll.dll", EntryPoint = "GetSystemPowerStatusEx2", SetLastError = true)]
        private static extern Boolean GetSystemPowerStatus(out SystemPowerStatus sps,
            [MarshalAs(UnmanagedType.U4), In] int dwLen, [MarshalAs(UnmanagedType.Bool), In] bool fUpdate);

        private enum ACLineStatus : byte
        {
            Offline = 0,
            Online = 1,
            Backup = 2,
            Unknown = 255
        }

        private enum BatteryFlag : byte
        {
            High = 1,
            Low = 2,
            Critical = 4,
            Charging = 8,
            NoSystemBattery = 128,
            Unknown = 255
        }

        private struct SystemPowerStatus
        {
            public ACLineStatus LineStatus;
            public BatteryFlag FlagBattery;
            public Byte BatteryLifePercent;
            public Byte Reserved1;
            public Int32 BatteryLifeTime;
            public Int32 BatteryFullLifeTime;
            public Byte Reserved2;
            public BatteryFlag FlagBackupBattery;
            public Byte BackupBatteryLifePercent;
            public Byte Reserved3;
            public Int32 BackupBatteryLifeTime;
            public Int32 BackupBatteryFullLifeTime;
            public Int32 BatteryVoltage;
            public Int32 BatteryCurrent;
            public Int32 BatteryAverageCurrent;
            public Int32 BatteryAverageInterval;
            public Int32 BatterymAHourConsumed;
            public Int32 BatteryTemperature;
            public Int32 BackupBatteryVoltage;
            public Byte BatteryChemistry;
        }

        /// <summary>
        /// Returns true if a an AC Power Line is detected
        /// </summary>
        public static Boolean ACPowerPluggedIn()
        {
            SystemPowerStatus SPS = new SystemPowerStatus();
            GetSystemPowerStatus(out SPS, Marshal.SizeOf(SPS), true);

            if (SPS.LineStatus == ACLineStatus.Online)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Returns an integer representing the percent of battery charge remaining.
        /// </summary>
        public static Int32 BatteryCharge()
        {
            SystemPowerStatus SPS = new SystemPowerStatus();
            GetSystemPowerStatus(out SPS, Marshal.SizeOf(SPS), true);

            return (Int32)SPS.BatteryLifePercent;
        }
    }
}
