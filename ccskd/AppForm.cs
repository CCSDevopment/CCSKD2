using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using emate.efc.forms;
using emate.efc.xml;
using System.Globalization;
using tmsitalia.ccs.kd;

namespace tmsitalia.ccskd
{
    public partial class AppForm : MForm
    {
        public AppForm()
        {
            InitializeComponent();

            this.FuncKeyMap = PM.FuncKeys.Map;
        }

        public CultureInfo Culture { get; set; }

        public void UpdateTime()
        {
            headerCCS.UpdateTime(Culture);
        }

        public void UpdateOnlineState(bool isOnline)
        {
            headerCCS.UpdateOnlineState(isOnline);
        }

        public void UpdatePowerState(KDPowerState state)
        {
            headerCCS.UpdatePowerState(state);
        }

        public void UpdateBatteryState(KDBatteryState state)
        {
            headerCCS.UpdateBatteryState(state);
        }

        public void UpdateLastUptime(bool showAlert, string message)
        {
            headerCCS.UpdateLastUptime(showAlert, message);
        }

        public void SetBody(UserControl ctrl)
        {
            if (ctrl == null || ctrl.IsDisposed || this.IsDisposed || BodyPanel.IsDisposed)
                return;

            if (BodyPanel.Controls.Count == 1 && Object.ReferenceEquals(BodyPanel.Controls[0], ctrl))
                return;

            BodyPanel.SuspendLayout();
            try
            {
                if (ctrl.Parent != null && !ctrl.Parent.IsDisposed && !Object.ReferenceEquals(ctrl.Parent, BodyPanel))
                    ctrl.Parent.Controls.Remove(ctrl);

                BodyPanel.Controls.Clear();

                if (!ctrl.IsDisposed)
                {
                    ctrl.Dock = DockStyle.Fill;
                    BodyPanel.Controls.Add(ctrl);
                }
            }
            finally
            {
                BodyPanel.ResumeLayout(false);
                BodyPanel.Refresh();
            }
        }

        public void Wait(int seconds)
        {
            for (int i = 0; i < seconds * 4; i++)
            {
                System.Threading.Thread.Sleep(250);
                DoEvents();
            }
        }

        protected override bool OnFunctionKey(emate.efc.xml.Func func)
        {
            base.OnFunctionKey(func);

            switch (func)
            {
                case Func.Down:
                    this.Close();
                    return true;
            }

            return false;
        }

        private void AppForm_Load(object sender, EventArgs e)
        {
            UpdateTime();
        }
    }
}
