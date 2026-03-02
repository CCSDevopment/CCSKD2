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
    public partial class CleannessBody : UserControl
    {
        public delegate void CleannessEventHandler(object sender, CleannessOption.VehicleCleannessEventArgs args);
        public event CleannessEventHandler CleannessEntered;
        public event EventHandler CleannessAborted;

        private int m_ticks;

        public CleannessBody()
        {
            InitializeComponent();

            AbortTimeout = 10; // Default timeout seconds
            cleanOption.VehicleCleannessSelected += new CleannessOption.VehicleCleannessEventHandler(cleanOption_VehicleCleannessSelected);
        }

        public int AbortTimeout { get; set; }

        public void OneTick()
        {
            if (m_ticks++ >= AbortTimeout)
                FireCleannessAborted();
        }

        protected void FireCleannessAborted()
        {
            m_ticks = 0;
            if (CleannessAborted != null)
                CleannessAborted(this, new EventArgs());
        }

        void cleanOption_VehicleCleannessSelected(object sender, CleannessOption.VehicleCleannessEventArgs args)
        {
            m_ticks = 0;
            if (CleannessEntered != null)
                CleannessEntered(sender, args);
        }
    }
}
