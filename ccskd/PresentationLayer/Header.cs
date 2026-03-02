using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using tmsitalia.ccs.kd;

namespace tmsitalia.ccskd.PresentationLayer
{
    public partial class Header : UserControl
    {
        public Header()
        {
            InitializeComponent();

            panelLastUptime.Visible = false;
        }

        public void UpdateTime(CultureInfo culture)
        {
            this.lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH':'mm':'ss", culture);
        }

        public void UpdateOnlineState(bool isOnline)
        {
            picOnline.Image = isOnline ? Properties.Resources.Online : Properties.Resources.Offline;
        }

        public void UpdatePowerState(KDPowerState state)
        {
            if (state == KDPowerState.MainsPowerFailed)
                picPowerState.Image = Properties.Resources.PowerOff;
            else if (state == KDPowerState.MainsPowerResumed)
                picPowerState.Image = Properties.Resources.PowerOn;
        }

        public void UpdateBatteryState(KDBatteryState state)
        {
            if (state == KDBatteryState.Normal)
                picBatteryState.Image = Properties.Resources.BatteryStateNormal;
            else if (state == KDBatteryState.Low)
                picBatteryState.Image = Properties.Resources.BatteryStateLow;
            else if (state == KDBatteryState.Critical)
                picBatteryState.Image = Properties.Resources.BatteryStateCritical;
        }

        public void UpdateLastUptime(bool showAlert, string message)
        {
            if (showAlert)
            {
                labLastUptime.Text = message;
                panelLastUptime.Visible = true;
            }
            else
            {
                panelLastUptime.Visible = false;
            }
        }
    }
}
