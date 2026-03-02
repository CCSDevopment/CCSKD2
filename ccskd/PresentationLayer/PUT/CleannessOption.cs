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
    public partial class CleannessOption : UserControl
    {
        public class VehicleCleannessEventArgs : EventArgs
        {
            public VehicleCleannessEventArgs(VehicleCleanness cleanness)
            {
                this.vehicleCleanness = cleanness;
            }

            public VehicleCleanness vehicleCleanness;
        }

        public delegate void VehicleCleannessEventHandler(object sender, VehicleCleannessEventArgs args);
        public event VehicleCleannessEventHandler VehicleCleannessSelected;

        public CleannessOption()
        {
            InitializeComponent();
    
        }

        protected void FireVehicleCleanness(VehicleCleanness cleanness)
        {
            if (VehicleCleannessSelected != null)
                VehicleCleannessSelected(this, new VehicleCleannessEventArgs(cleanness));
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            FireVehicleCleanness(VehicleCleanness.CLEAN);
        }

        private void btnDirtyIn_Click(object sender, EventArgs e)
        {
            FireVehicleCleanness(VehicleCleanness.DIRTY_IN);
        }

        private void btnDirtyOut_Click(object sender, EventArgs e)
        {
            FireVehicleCleanness(VehicleCleanness.DIRTY_OUT);
        }

        private void btnDirty_Click(object sender, EventArgs e)
        {
            FireVehicleCleanness(VehicleCleanness.DIRTY);
        }
    }
}
