using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using tmsitalia.ccs.webcall;

namespace tmsitalia.ccskd.PresentationLayer.GET
{
    public partial class SummaryBody : UserControl
    {
        public event EventHandler OnProceed;
        public event EventHandler OnReset;
        public event EventHandler OnAborted;

        private int m_ticks;

        public SummaryBody()
        {
            InitializeComponent();

            AbortTimeout = 10; // Default timeout seconds
        }

        public int AbortTimeout { get; set; }

        public void OneTick()
        {
            if (m_ticks++ >= AbortTimeout)
                FireAborted();
        }

        protected void FireAborted()
        {
            m_ticks = 0;
            if (OnAborted != null)
                OnAborted(this, new EventArgs());
        }

        protected void FireProceed(EventArgs e)
        {
            m_ticks = 0;
            if (OnProceed != null)
                OnProceed(this, e);
        }

        protected void FireReset(EventArgs e)
        {
            m_ticks = 0;
            if (OnReset != null)
                OnReset(this, e);
        }

        public void SetKm(int Km)
        {
            reportList.SetKm(Km);
        }

        public void SetFuelQuantity(FuelQuantity fuelQuantity)
        {
            reportList.SetFuelQuantity(fuelQuantity);
        }

        public void SetOverall(VehicleStatus Overall)
        {
            reportList.SetOverall(Overall);
        }

        public void SetCleanness(VehicleCleanness Cleanness)
        {
            reportList.SetCleanness(Cleanness);
        }

        public void SetSlot(string slot)
        {
            reportList.SetSlot(slot);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            FireReset(e);
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            FireProceed(e);
        }
    }
}
