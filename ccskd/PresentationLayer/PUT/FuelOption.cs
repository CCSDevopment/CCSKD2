using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using tmsitalia.ccs.webcall;

namespace tmsitalia.ccskd.PresentationLayer.PUT
{
    public partial class FuelOption : UserControl
    {
        public class FuelQuantityEventArgs : EventArgs
        {
            public FuelQuantityEventArgs(FuelQuantity fuel)
            {
                this.fuelQuantity = fuel;
            }

            public FuelQuantity fuelQuantity;
        }

        public delegate void FuelQuantityEventHandler(object sender, FuelQuantityEventArgs args);
        public event FuelQuantityEventHandler FuelQuantitySelected;

        public FuelOption()
        {
            InitializeComponent();
        }

        protected void FireFuelQuantity(FuelQuantity fuel)
        {
            if (FuelQuantitySelected != null)
                FuelQuantitySelected(this, new FuelQuantityEventArgs(fuel));
        }

        private void btnFull_Click(object sender, EventArgs e)
        {
            FireFuelQuantity(FuelQuantity.FULL);
        }

        private void btnAlmostFull_Click(object sender, EventArgs e)
        {
            FireFuelQuantity(FuelQuantity.ALMOST_FULL);
        }

        private void btnHalf_Click(object sender, EventArgs e)
        {
            FireFuelQuantity(FuelQuantity.HALF);
        }

        private void btnAlmostEmpty_Click(object sender, EventArgs e)
        {
            FireFuelQuantity(FuelQuantity.ALMOST_EMPTY);
        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            FireFuelQuantity(FuelQuantity.RESERVE);
        }
    }
}
