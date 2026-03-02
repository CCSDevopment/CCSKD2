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
    public partial class FuelBody : UserControl
    {
        public delegate void FuelEventHandler(object sender, FuelOption.FuelQuantityEventArgs args);
        public event FuelEventHandler FuelEntered;
        public event EventHandler FuelAborted;

        private int m_ticks;

        public FuelBody()
        {
            InitializeComponent();

            AbortTimeout = 10; // Default timeout seconds
            fuelOption.FuelQuantitySelected += new FuelOption.FuelQuantityEventHandler(fuelOption_FuelQuantitySelected);
        }

        public int AbortTimeout { get; set; }

        public void OneTick()
        {
            if (m_ticks++ >= AbortTimeout)
                FireFuelAborted();
        }

        protected void FireFuelAborted()
        {
            m_ticks = 0;
            if (FuelAborted != null)
                FuelAborted(this, new EventArgs());
        }

        void fuelOption_FuelQuantitySelected(object sender, FuelOption.FuelQuantityEventArgs args)
        {
            m_ticks = 0;
            if (FuelEntered != null)
                FuelEntered(sender, args);
        }
    }
}
