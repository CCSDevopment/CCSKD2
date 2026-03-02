using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    public partial class OverallBody : UserControl
    {
        public delegate void OverallEventHandler(object sender, OverallOption.VehicleStatusEventArgs args);
        public event OverallEventHandler OverallEntered;
        public event EventHandler OverallAborted;

        private int m_ticks;

        public OverallBody()
        {
            InitializeComponent();

            AbortTimeout = 10; // Default timeout seconds
            overallOption.VehicleStatusSelected += new OverallOption.VehicleStatusEventHandler(overallOption_VehicleStatusSelected);
        }

        public int AbortTimeout { get; set; }

        public void OneTick()
        {
            if (m_ticks++ >= AbortTimeout)
                FireOverallAborted();
        }

        protected void FireOverallAborted()
        {
            m_ticks = 0;
            if (OverallAborted != null)
                OverallAborted(this, new EventArgs());
        }

        void overallOption_VehicleStatusSelected(object sender, OverallOption.VehicleStatusEventArgs args)
        {
            m_ticks = 0;
            if (OverallEntered != null)
                OverallEntered(sender, args);
        }
    }
}
